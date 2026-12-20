using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace RuneSmash
{
    public class Sling : MonoBehaviour
    {
        // Scale simulation time uniformly. Every swept segment still covers the original arc.
        public const float FlightRate=1.5f, Step=.018f/FlightRate, Radius=.09f;
        public static readonly Vector3 Gravity = Vector3.down*(3.4f*FlightRate*FlightRate);
        internal TrailRenderer trail;
        Material wakePaint;
        void OnDestroy(){if(wakePaint)Destroy(wakePaint);}
        void Wake(Vector3 p){
            trail.transform.position=p;
            float depth=Vector3.Dot(p-view.transform.position,view.transform.forward);
            float width=2*Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f)*depth*19f/800f;
            trail.widthMultiplier=Mathf.Clamp(width,.21f,3.6f);
        }
        public const int Steps=216;
        public RuneFork rig;
        public Camera view;
        public float power;
        public float pitch {get; private set;}=Balance.DefaultPitch;
        public int breaches {get; private set;}
        public bool hitStructureBehind {get; private set;}
        public Vector3 tipPosition {get; private set;}
        public void AdjustPitch(float change){
            pitch=Mathf.Clamp(pitch+change,Balance.MinPitch,Balance.MaxPitch);
        }
        public Vector3 direction, start, velocity;
        public bool busy;
        public System.Action<RaycastHit,Vector3> onImpact;
        public Collider predicted, actual;
        internal Collider pin;
        public Vector3 forecast, impact;
        readonly List<Transform> dots=new List<Transform>();
        readonly List<Transform> marks=new List<Transform>();
        Transform guide, reticle, arrow;
        public void Setup(Camera camera)
        {
            view=camera;
            rig=new GameObject("Rune fork").AddComponent<RuneFork>();
            rig.transform.SetParent(transform);
            rig.Assemble();
            trail=new GameObject("Spear wake").AddComponent<TrailRenderer>();
            trail.transform.SetParent(transform);
            trail.emitting=false;
            wakePaint=new Material(Resources.Load<Shader>("SpearWake"));
            trail.sharedMaterial=wakePaint;
            trail.time=.34f;trail.minVertexDistance=.035f;
            trail.widthCurve=new AnimationCurve(new Keyframe(0,1),new Keyframe(.35f,.77f),new Keyframe(1,0));
            trail.startColor=Color.white;trail.endColor=new Color(1,1,1,.12f);
            trail.numCapVertices=4;trail.numCornerVertices=3;
            trail.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows=false;
            guide=new GameObject("Trajectory").transform;
            guide.SetParent(transform);
            for(int i=0;i<Steps;i++){
                var t=Art.Part(guide,"Dot",PrimitiveType.Sphere,"FFFCBE");
                var outline=Art.Part(t,"Dot",PrimitiveType.Sphere,"132137");
                outline.localScale=Vector3.one*1.66f;
                outline.localPosition=Vector3.forward*.74f;
                dots.Add(t);
            }
            reticle=new GameObject("First contact").transform;
            reticle.SetParent(guide);
            for(int i=0;i<4;i++){
                var t=Art.Part(reticle,"Crosshair",PrimitiveType.Cube,"4DFFED");
                t.localRotation=Quaternion.Euler(0,0,i*90);
                t.localPosition=t.localRotation*Vector3.right*.34f;
                t.localScale=new Vector3(.39f,.144f,.04f);
                var rim=Art.Part(reticle,"Crosshair",PrimitiveType.Cube,"112831");
                rim.localRotation=t.localRotation;rim.localPosition=t.localPosition+Vector3.forward*.055f;
                rim.localScale=new Vector3(.51f,.265f,.04f);
            }
            arrow=new GameObject("Power").transform;
            arrow.SetParent(guide);
            for(int i=0;i<3;i++)marks.Add(Art.Part(arrow,"Arrow",PrimitiveType.Cylinder,"F94737"));
            Cancel();
        }
        public void Cancel(){
            StopAllCoroutines();
            trail.emitting=false;trail.Clear();
            rig.gameObject.SetActive(false);
            guide.gameObject.SetActive(false);
            busy=false;
        }
        public void Place(Vector3 anchor){
            rig.gameObject.SetActive(true);
            rig.transform.position=anchor;
            pitch=Balance.DefaultPitch;
            Aim(-Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).normalized,0);
        }
        Vector3 At(float t)=>start+velocity*t+Gravity*(.5f*t*t);
        readonly RaycastHit[] contacts=new RaycastHit[24];
        bool Sweep(int i,out RaycastHit hit,int breachedWall=-1){
            Vector3 a=At(i*Step), d=At((i+1)*Step)-a;
            if(breachedWall<0)return Physics.SphereCast(a,Radius,d.normalized,out hit,d.magnitude,1,QueryTriggerInteraction.Ignore);
            // The spear outruns the loose plug of stone, but the next solid must still stop it.
            int count=Physics.SphereCastNonAlloc(a,Radius,d.normalized,contacts,d.magnitude,1,QueryTriggerInteraction.Ignore);
            hit=default;
            for(int j=0;j<count;j++){
                var b=contacts[j].collider.GetComponent<Block>();
                if(b && b.wall==breachedWall && b.falling)continue;
                if(!hit.collider || contacts[j].distance<hit.distance)hit=contacts[j];
            }
            return hit.collider!=null;
        }
        public void Aim(Vector3 pull,float fraction){
            power=Mathf.Clamp01(fraction);
            var forward=-Vector3.ProjectOnPlane(pull,Vector3.up).normalized;
            if(forward.sqrMagnitude<.1f) forward=Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).normalized;
            float angle=pitch*Mathf.Deg2Rad;
            direction=forward*Mathf.Cos(angle)+Vector3.up*Mathf.Sin(angle);
            rig.Load(power,direction);
            start=rig.Mouth;
            velocity=direction*(Mathf.Lerp(8,29,power)*FlightRate);
            guide.gameObject.SetActive(power>.01f);
            var side=rig.transform.right;
            Vector3 tail=start+Vector3.up*.42f;
            Vector3 tip=tail+direction*(power*4f);
            Art.Join(marks[0],tail,tip+direction*.001f,.14f);
            for(int k=1;k<=2;k++)Art.Join(marks[k],tip,tip-direction*.65f+side*(k==1?.39f:-.39f),.16f);
            predicted=null;
            int count=0;
            Vector3 last=start;
            for(int i=0;i<Steps;i++){
                if(Sweep(i,out var hit)){
                    predicted=hit.collider;
                    forecast=hit.point;
                    Vector3 sight=(view.transform.position-hit.point).normalized;
                    float size=Mathf.Clamp(Vector3.Distance(view.transform.position,hit.point)/38,.57f,4.1f);
                    reticle.localScale=Vector3.one*size;
                    reticle.SetPositionAndRotation(hit.point+sight*(size*.66f),Quaternion.LookRotation(-sight,view.transform.up));
                    break;
                }
                Vector3 pt=At((i+1)*Step);
                float gap=Mathf.Clamp(Vector3.Distance(view.transform.position,pt)*.011f,.5f,2.2f);
                if(Vector3.Distance(pt,last)>=gap){
                    var d=dots[count++];
                    d.gameObject.SetActive(true);d.SetPositionAndRotation(pt,view.transform.rotation);d.localScale=Vector3.one*gap*.32f;last=pt;
                }
            }
            for(int i=count;i<dots.Count;i++)if(dots[i].gameObject.activeSelf)dots[i].gameObject.SetActive(false);
            reticle.gameObject.SetActive(predicted!=null && (predicted==pin || predicted.GetComponent<Block>()));
        }
        public void Fire(){
            if(busy||power<=.01f){if(!busy)Cancel();return;}
            guide.gameObject.SetActive(false);
            actual=null;hitStructureBehind=false;breaches=0;busy=true;
            StartCoroutine(Release());
        }
        void Finish(){
            trail.emitting=false;busy=false;rig.gameObject.SetActive(false);
            StartCoroutine(FadeWake());
        }
        IEnumerator FadeWake(){
            yield return new WaitForSeconds(trail.time);
            if(!trail.emitting)trail.Clear();
        }
        IEnumerator Release(){
            Vector3 p=rig.pouch.position, rest=rig.Mouth-direction*.27f;
            for(float t=0;t<1;t+=Time.deltaTime/.09f){
                var q=Vector3.Lerp(p,rest,t*t);
                rig.Tension(q);rig.spear.position=q;
                yield return null;
            }
            rig.Tension(rest);
            Wake(rest);trail.Clear();trail.emitting=true;
            // The tip follows the same sampled path that was used by the sight.
            int next=0,wall=-1;
            tipPosition=start;
            for(float time=0;next<Steps;time+=Time.deltaTime){
                while(next<Steps && (next+1)*Step<=time){
                    Vector3 a=At(next*Step);
                    tipPosition=At((next+1)*Step);
                    if(!Sweep(next++,out var hit,wall))continue;
                    var part=hit.collider.GetComponent<Block>();
                    if(breaches==0){
                        actual=hit.collider;impact=hit.point;
                        if(part && !part.falling && part.wall>=0)wall=part.wall;
                    }else hitStructureBehind=part && part.wall<0;
                    // A glancing strike that still intersects this same wall cannot tunnel along it.
                    if(breaches==0 || !part || part.wall!=wall)
                        onImpact?.Invoke(hit,(tipPosition-a).normalized*power*(breaches==0?48:29));
                    if(breaches==0 && wall>=0){breaches++;continue;}
                    Finish();yield break;
                }
                var tangent=(velocity+Gravity*time).normalized;
                rig.spear.SetPositionAndRotation(At(time)+tangent*Mathf.Max(0,RuneFork.SpearLength-.27f-time*velocity.magnitude)-tangent*RuneFork.SpearLength, Quaternion.LookRotation(tangent));
                Wake(rig.spear.position+tangent*.38f);
                if(time<.25f)rig.Tension(rest+direction*(.24f*Mathf.Sin(time*70)*Mathf.Exp(-15*time)));
                yield return null;
            }
            Finish();
        }
    }
}
