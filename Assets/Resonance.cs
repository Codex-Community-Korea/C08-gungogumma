using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama {
    Material wavePaint;
    Transform trophy;
    Quaternion impactRotation;
    internal float screenUnit => Mathf.Max(.67f,cam.pixelHeight/800f);
    float UnitsForPixels(Vector3 at,float pixels){
        float z=Vector3.Dot(at-cam.transform.position,cam.transform.forward);
        return Mathf.Max(.1f,z)*2*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f)*pixels*screenUnit/Mathf.Max(1,cam.pixelHeight);
    }

    // Merge adjoining visible hits into one wave. Empty intervals never become cuts.
    void TraceWaves(List<(Block block,Vector3 p,int step)> trace,HashSet<Block> sliced){
        Vector3 a=default,b=default;
        var spans=new List<(Vector3 start,Vector3 end)>();
        int previous=-10;
        foreach(var sample in trace){
            if(!sliced.Contains(sample.block))continue;
            if(sample.step>previous+2){
                if(previous>=0)spans.Add((a,b));
                a=sample.p;
            }
            b=sample.p;previous=sample.step;
        }
        if(previous>=0)spans.Add((a,b));
        int longest=0;
        for(int i=1;i<spans.Count;i++)
            if((spans[i].end-spans[i].start).sqrMagnitude>(spans[longest].end-spans[longest].start).sqrMagnitude)longest=i;
        for(int i=0;i<spans.Count;i++)StartCoroutine(Resonance(spans[i].start,spans[i].end,false,i==longest));
    }
    internal int waves;
    IEnumerator Resonance(Vector3 a,Vector3 b,bool finish,bool primary=true){
        if(!wavePaint)wavePaint=new Material(Resources.Load<Shader>("Resonance"));
        var plane=Art.Part(transform,finish?"Crystal shock":"Seam wave",PrimitiveType.Quad,"4DFFED");
        var mr=plane.GetComponent<MeshRenderer>();mr.sharedMaterial=wavePaint;
        mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var props=new MaterialPropertyBlock();
        float begin=finish?winTime:Time.time;
        waves++;
        while(plane){
            float age=finish?(Time.unscaledTime-begin)*.86f+.174f:Time.time-begin;
            if(finish && trophy && age>=.50f){
                StartCoroutine(Shards());
                Destroy(trophy.gameObject);trophy=null;
            }
            if(age>=1.05f)break;
            Vector3 p=cam.WorldToScreenPoint(a),q=cam.WorldToScreenPoint(b);
            Vector2 line=(Vector2)(q-p);
            Vector3 center=(p+q)*.5f;
            mr.enabled=center.z>0 || finish;
            if(finish){
                center.x=Mathf.Clamp(center.x,cam.pixelWidth*.17f,cam.pixelWidth*.83f);
                center.y=Mathf.Clamp(center.y,cam.pixelHeight*.23f,cam.pixelHeight*.77f);
            }
            center.z=2;
            float half=finish?0:Mathf.Max(4,line.magnitude*.5f/screenUnit);
            float radius=finish?172:half+134;
            Vector3 at=cam.ScreenToWorldPoint(center);
            plane.SetPositionAndRotation(at,cam.transform.rotation*Quaternion.Euler(0,0,Mathf.Atan2(line.y,line.x)*Mathf.Rad2Deg));
            plane.localScale=Vector3.one*UnitsForPixels(at,2*radius);
            props.SetVector("_Stage",new Vector4(age,radius,half,finish?1:primary?0:-1));
            mr.SetPropertyBlock(props);
            if(finish && trophy){
                float s=Mathf.Clamp01(age/.5f);
                trophy.SetPositionAndRotation(at,Quaternion.AngleAxis((s-.348f)*100,Vector3.up)*impactRotation);
                trophy.localScale=Vector3.one*(UnitsForPixels(at,Mathf.Lerp(14,48,s*s))/gemSize);

            }
            yield return null;
        }
        waves--;
        if(plane)Destroy(plane.gameObject);
    }

    // Project the visible gem into clear space before separating the cut faces.
    void RevealGem(){
        impactRotation=gemFace.rotation;
        trophy=gemFace;trophy.SetParent(transform,true);
        foreach(var renderer in trophy.GetComponentsInChildren<Renderer>()){
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
        StartCoroutine(Resonance(goal,goal,true));
    }
    IEnumerator Shards(){
        Quaternion rotation=trophy.rotation;
        var pieces=new Transform[4];
        Vector3[] dirs={Vector3.up,Vector3.right,Vector3.down,Vector3.left};
        for(int i=0;i<pieces.Length;i++){
            var bit=new GameObject("Broken sapphire");
            bit.transform.SetParent(transform);pieces[i]=bit.transform;
            bit.AddComponent<MeshFilter>().sharedMesh=crystalQuarters[i];
            var renderer=bit.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=sapphire;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        for(float t=0;t<1;t+=Time.unscaledDeltaTime/.61f){
            Vector3 c=cam.WorldToScreenPoint(goal);
            c.x=Mathf.Clamp(c.x,cam.pixelWidth*.17f,cam.pixelWidth*.83f);
            c.y=Mathf.Clamp(c.y,cam.pixelHeight*.23f,cam.pixelHeight*.77f);c.z=2;
            Vector3 center=cam.ScreenToWorldPoint(c);
            float unit=UnitsForPixels(center,1);
            for(int i=0;i<pieces.Length;i++){
                var direction=rotation*dirs[i];
                var at=center+unit*(direction*(112*(1-Mathf.Pow(1-t,2)))-Vector3.up*74*t*t);
                var turn=Quaternion.AngleAxis(t*(120+31*i),Vector3.Cross(direction,cam.transform.forward));
                pieces[i].SetPositionAndRotation(at,turn*rotation);
                pieces[i].localScale=Vector3.one*(unit*48*(1-t*t)/gemSize);
            }
            yield return null;
        }
        foreach(var part in pieces)Destroy(part.gameObject);
    }
}
}
