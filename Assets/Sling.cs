using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace RuneSmash
{
    public class Sling : MonoBehaviour
    {
        public const float Step=.018f, Radius=.09f;
        public static readonly Vector3 Gravity = Vector3.down*3.4f;
        public const int Steps=216;
        public RuneFork rig;
        public Camera view;
        public float power;
        public float pitch {get; private set;}=Balance.DefaultPitch;
        public int breaches {get; private set;}
        public Collider beyond {get; private set;}
        public Vector3 tipPosition {get; private set;}
        public void AdjustPitch(float change){
            pitch=Mathf.Clamp(pitch+change,Balance.MinPitch,Balance.MaxPitch);
        }
        public Vector3 direction, start, velocity;
        public bool busy;
        public System.Action<RaycastHit,Vector3> onImpact;
        public Collider predicted, actual;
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
            guide=new GameObject("Trajectory").transform;
            guide.SetParent(transform);
            for(int i=0;i<Steps;i++){
                var t=Art.Part(guide,"Dot",PrimitiveType.Sphere,"FFC54A");
                t.localScale=Vector3.one*.15f;
                dots.Add(t);
            }
            reticle=new GameObject("First contact").transform;
            reticle.SetParent(guide);
            for(int i=0;i<4;i++){
                var t=Art.Part(reticle,"Crosshair",PrimitiveType.Cube,"4DFFED");
                t.localRotation=Quaternion.Euler(0,0,i*90);
                t.localPosition=t.localRotation*Vector3.right*.31f;
                t.localScale=new Vector3(.32f,.105f,.04f);
                var rim=Art.Part(reticle,"Crosshair",PrimitiveType.Cube,"112831");
                rim.localRotation=t.localRotation;rim.localPosition=t.localPosition+Vector3.forward*.055f;
                rim.localScale=new Vector3(.42f,.19f,.04f);
            }
            arrow=new GameObject("Power").transform;
            arrow.SetParent(guide);
            for(int i=0;i<3;i++)marks.Add(Art.Part(arrow,"Arrow",PrimitiveType.Cylinder,"FFC54A"));
            Cancel();
        }
        public void Cancel(){
            StopAllCoroutines();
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
        bool Sweep(int i,out RaycastHit hit){
            Vector3 a=At(i*Step), d=At((i+1)*Step)-a;
            return Physics.SphereCast(a,Radius,d.normalized,out hit,d.magnitude,1,QueryTriggerInteraction.Ignore);
        }
        public void Aim(Vector3 pull,float fraction){
            power=Mathf.Clamp01(fraction);
            var forward=-Vector3.ProjectOnPlane(pull,Vector3.up).normalized;
            if(forward.sqrMagnitude<.1f) forward=Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).normalized;
            float angle=pitch*Mathf.Deg2Rad;
            direction=forward*Mathf.Cos(angle)+Vector3.up*Mathf.Sin(angle);
            rig.Load(power,direction);
            start=rig.Mouth;
            velocity=direction*Mathf.Lerp(8,29,power);
            guide.gameObject.SetActive(power>.01f);
            var side=rig.transform.right;
            Vector3 tail=start+Vector3.up*.42f;
            Vector3 tip=tail+direction*(power*2.9f);
            Art.Join(marks[0],tail,tip+direction*.001f,.08f);
            for(int k=1;k<=2;k++)Art.Join(marks[k],tip,tip-direction*.42f+side*(k==1?.25f:-.25f),.09f);
            predicted=null;
            int count=0;
            Vector3 last=start;
            for(int i=0;i<Steps;i++){
                if(Sweep(i,out var hit)){
                    predicted=hit.collider;
                    forecast=hit.point;
                    Vector3 sight=(view.transform.position-hit.point).normalized;
                    float size=Mathf.Clamp(Vector3.Distance(view.transform.position,hit.point)/46,.42f,1.7f);
                    reticle.localScale=Vector3.one*size;
                    reticle.SetPositionAndRotation(hit.point+sight*(size*.66f),Quaternion.LookRotation(-sight,view.transform.up));
                    break;
                }
                Vector3 pt=At((i+1)*Step);
                if(Vector3.Distance(pt,last)>.49f){
                    var d=dots[count++];
                    d.gameObject.SetActive(true);d.position=pt;last=pt;
                }
            }
            for(int i=count;i<dots.Count;i++)if(dots[i].gameObject.activeSelf)dots[i].gameObject.SetActive(false);
            reticle.gameObject.SetActive(predicted!=null && predicted.GetComponent<Block>());
        }
        public void Fire(){
            if(busy||power<=.01f){if(!busy)Cancel();return;}
            guide.gameObject.SetActive(false);
            actual=null;beyond=null;breaches=0;busy=true;
            StartCoroutine(Release());
        }
        IEnumerator Release(){
            Vector3 p=rig.pouch.position, rest=rig.Mouth-direction*.27f;
            for(float t=0;t<1;t+=Time.deltaTime/.09f){
                var q=Vector3.Lerp(p,rest,t*t);
                rig.Tension(q);rig.spear.position=q;
                yield return null;
            }
            rig.Tension(rest);
            // The tip follows the same sampled path that was used by the sight.
            int next=0,wall=-1;
            tipPosition=start;
            for(float time=0;next<Steps;time+=Time.deltaTime){
                while(next<Steps && (next+1)*Step<=time){
                    Vector3 a=At(next*Step);
                    tipPosition=At((next+1)*Step);
                    if(!Sweep(next++,out var hit))continue;
                    var part=hit.collider.GetComponent<Block>();
                    if(breaches==0){
                        actual=hit.collider;impact=hit.point;
                        if(part && !part.falling && part.wall>=0)wall=part.wall;
                    }else beyond=hit.collider;
                    // A glancing strike that still intersects this same wall cannot tunnel along it.
                    if(breaches==0 || !part || part.wall!=wall)
                        onImpact?.Invoke(hit,(tipPosition-a).normalized*power*(breaches==0?48:29));
                    if(breaches==0 && wall>=0){breaches++;continue;}
                    busy=false;rig.gameObject.SetActive(false);yield break;
                }
                var tangent=(velocity+Gravity*time).normalized;
                rig.spear.SetPositionAndRotation(At(time)+tangent*Mathf.Max(0,RuneFork.SpearLength-.27f-time*velocity.magnitude)-tangent*RuneFork.SpearLength, Quaternion.LookRotation(tangent));
                if(time<.25f)rig.Tension(rest+direction*(.24f*Mathf.Sin(time*70)*Mathf.Exp(-15*time)));
                yield return null;
            }
            busy=false;rig.gameObject.SetActive(false);
        }
    }
}
