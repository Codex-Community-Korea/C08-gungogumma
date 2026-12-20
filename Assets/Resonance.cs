using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama {
    Material wavePaint;
    Transform trophy;
    internal float screenUnit => Mathf.Max(.67f,cam.pixelHeight/800f);
    float UnitsForPixels(Vector3 at,float pixels){
        float z=Vector3.Dot(at-cam.transform.position,cam.transform.forward);
        return Mathf.Max(.1f,z)*2*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f)*pixels*screenUnit/Mathf.Max(1,cam.pixelHeight);
    }

    // Merge adjoining visible hits into one wave. Empty intervals never become cuts.
    void TraceWaves(List<(Block block,Vector3 p,int step)> trace,HashSet<Block> sliced){
        Vector3 a=default,b=default;
        int previous=-10;
        foreach(var sample in trace){
            if(!sliced.Contains(sample.block))continue;
            if(sample.step>previous+2){
                if(previous>=0)StartCoroutine(Resonance(a,b,false));
                a=sample.p;
            }
            b=sample.p;previous=sample.step;
        }
        if(previous>=0)StartCoroutine(Resonance(a,b,false));
    }
    internal int waves;
    IEnumerator Resonance(Vector3 a,Vector3 b,bool finish){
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
            props.SetVector("_Stage",new Vector4(age,radius,half,finish?1:0));
            mr.SetPropertyBlock(props);
            if(finish && trophy){
                float s=Mathf.Clamp01(age/.5f);
                trophy.SetPositionAndRotation(at,cam.transform.rotation*Quaternion.Euler(0,0,-31+8*s));
                trophy.localScale=Vector3.one*(UnitsForPixels(at,Mathf.Lerp(14,37,s*s))/gemSize);

            }
            yield return null;
        }
        waves--;
        if(plane)Destroy(plane.gameObject);
    }

    // Project the visible gem into clear space before separating the cut faces.
    void RevealGem(){
        trophy=gemFace;trophy.SetParent(transform,true);
        foreach(var renderer in trophy.GetComponentsInChildren<Renderer>()){
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
        StartCoroutine(Resonance(goal,goal,true));
    }
    IEnumerator Shards(){
        var glass=gemFace.GetComponent<MeshRenderer>().sharedMaterials;
        var pieces=new Transform[22];
        var random=new System.Random(5489);
        var dirs=new Vector3[pieces.Length];
        var speeds=new float[pieces.Length];
        for(int i=0;i<pieces.Length;i++){
            float a=(i+(float)random.NextDouble()*.57f)*Mathf.PI*2/pieces.Length;
            dirs[i]=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
            speeds[i]=.46f+.54f*(float)random.NextDouble();
            var bit=new GameObject("Sapphire facet");
            bit.transform.SetParent(transform);pieces[i]=bit.transform;
            bit.AddComponent<MeshFilter>().sharedMesh=crystalMesh;
            var renderer=bit.AddComponent<MeshRenderer>();
            renderer.sharedMaterials=glass;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        for(float t=0;t<1;t+=Time.unscaledDeltaTime/.83f){
            Vector3 c=cam.WorldToScreenPoint(goal);
            c.x=Mathf.Clamp(c.x,cam.pixelWidth*.17f,cam.pixelWidth*.83f);
            c.y=Mathf.Clamp(c.y,cam.pixelHeight*.23f,cam.pixelHeight*.77f);c.z=2.15f;
            for(int i=0;i<pieces.Length;i++){
                Vector3 pos=c+(dirs[i]*(18+168*speeds[i]*(1-Mathf.Pow(1-t,3)))-Vector3.up*68*t*t)*screenUnit;
                var at=cam.ScreenToWorldPoint(pos);
                pieces[i].SetPositionAndRotation(at,cam.transform.rotation*Quaternion.Euler(t*210,i*45+t*390,i*16.4f-90));
                pieces[i].localScale=new Vector3(.49f,1,.66f)*(UnitsForPixels(at,13*speeds[i]*(1-t*t))/gemSize);
            }
            yield return null;
        }
        foreach(var part in pieces)Destroy(part.gameObject);
    }
}
}
