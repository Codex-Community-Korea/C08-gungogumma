using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace RuneSmash
{
    public class Sling : MonoBehaviour
    {
        public const float Step=.018f, Radius=.09f;
        public static readonly Vector3 Gravity = Vector3.down*3.4f;
        public const int Steps=154;
        public RuneFork rig;
        public Camera view;
        public float power;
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
                t.localScale=Vector3.one*.12f;
                dots.Add(t);
            }
            reticle=new GameObject("First contact").transform;
            reticle.SetParent(guide);
            for(int i=0;i<4;i++){
                var t=Art.Part(reticle,"Crosshair",PrimitiveType.Cube,"4DFFED");
                t.localRotation=Quaternion.Euler(0,0,i*90);
                t.localPosition=t.localRotation*Vector3.right*.24f;
                t.localScale=new Vector3(.27f,.065f,.04f);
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
            direction=(forward+Vector3.up*.095f).normalized;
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
                    reticle.SetPositionAndRotation(hit.point+hit.normal*.07f,view.transform.rotation);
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
            actual=null;busy=true;
            StartCoroutine(Release());
        }
        IEnumerator Release(){
            Vector3 p=rig.pouch.position, rest=rig.Mouth-rig.transform.forward*.27f;
            for(float t=0;t<1;t+=Time.deltaTime/.09f){
                var q=Vector3.Lerp(p,rest,t*t);
                rig.Tension(q);rig.spear.position=q;
                yield return null;
            }
            rig.Tension(rest);
            // The tip follows the same sampled path that was used by the sight.
            int next=0;
            for(float time=0;next<Steps;time+=Time.deltaTime){
                while(next<Steps && (next+1)*Step<=time){
                    if(Sweep(next++,out var hit)){
                        actual=hit.collider;
                        impact=hit.point;
                        onImpact?.Invoke(hit,direction*(power*48));
                        busy=false;rig.gameObject.SetActive(false);
                        yield break;
                    }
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
