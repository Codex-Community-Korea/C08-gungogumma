using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama {
    internal int movingStones;
    Material dustPaint;
    AudioClip rumble;
    Collider hillsideCollider;
    readonly Dictionary<Roller,List<Transform>> talus=new();
    void BankStones(Roller rock,int index){
        var rand=new System.Random(104+index);
        var pile=new List<Transform>();talus.Add(rock,pile);
        for(int j=0;j<28;j++){
            float r=(.15f+.82f*(float)rand.NextDouble())*(j<9?1:.53f);
            var t=new GameObject("Loose scree").transform;
            t.SetParent(transform);
            float x=-22.6f-(j%5)*1.17f-(float)rand.NextDouble()*.76f;
            float z=rock.transform.position.z+((float)rand.NextDouble()-.5f)*4.75f;
            t.position=new Vector3(x,GradeY(x)+r*.76f+(j<9?.3f:0),z);
            t.rotation=Quaternion.Euler(46*j,123*j,54*j);
            t.localScale=new Vector3(1.14f,1,.96f)*r;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=Roller.Granite(j+index*7);
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.Paint(j%3==0?"D69E6D":j%3==1?"BD865D":"9F6B4A");
            pile.Add(t);
        }
    }
    internal void ReleaseScree(Roller rock){
        if(!talus.TryGetValue(rock,out var pile))return;
        talus.Remove(rock);
        StartCoroutine(Avalanche(rock,pile));
    }
    AudioClip Rumble(){
        if(rumble)return rumble;
        const int rate=24000;
        float[] data=new float[rate*4];
        var rng=new System.Random(238);
        float sub=0,grain=0;
        for(int i=0;i<data.Length;i++){
            float t=(float)i/rate;
            float noise=(float)rng.NextDouble()*2-1;
            sub+=.016f*(noise-sub);grain+=.14f*(noise-grain);
            float beat=.47f+.18f*Mathf.Sin(t*18)+.14f*Mathf.Sin(t*39)+.12f*Mathf.Sin(t*6);
            float grit=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*37+Mathf.Sin(t*21))),12);
            data[i]=Mathf.Clamp((sub*3.55f+grain*(.33f+grit)+.13f*Mathf.Sin(t*305))*beat,-.82f,.82f)
                *Mathf.Clamp01(Mathf.Min(t,4-t)*10);
        }
        rumble=AudioClip.Create("Rolling shale",data.Length,1,rate,false);rumble.SetData(data,0);
        return rumble;
    }
    IEnumerator Avalanche(Roller rock,List<Transform> pile){
        // Only the original rigidbody deals damage. Secondary stones bounce off the
        // actual valley mesh and never redirect the puzzle boulder or block a spell.
        var source=rock.gameObject.AddComponent<AudioSource>();
        source.clip=Rumble();source.loop=true;source.playOnAwake=false;source.volume=0;source.Play();
        var rand=new System.Random(926+(int)(rock.transform.position.z*11));
        float R(float a,float b)=>Mathf.Lerp(a,b,(float)rand.NextDouble());
        var vel=new Vector3[pile.Count];var scale=new Vector3[pile.Count];
        for(int j=0;j<pile.Count;j++){
            vel[j]=new Vector3(R(1.2f,3.75f),R(.3f,2.2f),R(-1.13f,1.13f));
            scale[j]=pile[j].localScale;
        }
        movingStones+=pile.Count;
        float start=Time.time,lastPuff=0,nextClack=0;
        var step=new WaitForFixedUpdate();
        while(rock && Time.time-start<9.2f){
            float dt=Time.fixedDeltaTime,age=Time.time-start;
            float speed=rock.body.linearVelocity.magnitude;
            source.volume=muted?0:Mathf.Clamp01(speed*.13f)*.78f;
            source.pitch=.78f+Mathf.Min(1,speed*.08f)*.53f;
            if(age>nextClack && speed>1.7f){
                nextClack=age+R(.26f,.6f);
                Sound(impactSound,R(.085f,.21f));
            }
            if(age-lastPuff>.115f && speed>1){
                lastPuff=age;
                var dust=rock.transform.position+new Vector3(-1.3f,-1.58f,R(-1.65f,1.65f));
                StartCoroutine(Puff(dust,R(2.8f,5.3f),R(-1.2f,1.2f)));
            }
            for(int j=0;j<pile.Count;j++){
                var part=pile[j];
                float t=age-.038f*j;
                if(t<0)continue;
                Vector3 p=part.position;
                vel[j]+=Physics.gravity*dt;
                p+=vel[j]*dt;
                float r=scale[j].y;
                if(hillsideCollider.Raycast(new Ray(p+Vector3.up*4,Vector3.down),out var hit,8)){
                    float above=Vector3.Dot(p-hit.point,hit.normal)-r;
                    if(above<0){
                        p-=hit.normal*above;
                        float normal=Vector3.Dot(vel[j],hit.normal);
                        if(normal<0){
                            vel[j]-=hit.normal*normal*(normal< -1.7f?1.39f:1f);
                            if(normal< -2.1f && j%3==0)StartCoroutine(Puff(hit.point,1.6f+r,R(-1,1)));
                        }
                        vel[j]*=Mathf.Exp(-(p.x>9?3.4f:.116f)*dt);
                    }
                }
                if(p.x>11.5f+j%4*.49f && vel[j].x>0)vel[j]=new Vector3(-vel[j].x*.34f,R(1,3),R(-3,3));
                part.position=p;
                Vector3 axis=Vector3.Cross(Vector3.up,vel[j]);
                if(axis.sqrMagnitude>.01f)part.Rotate(axis.normalized,axis.magnitude*dt/r*Mathf.Rad2Deg,Space.World);
                if(age>8)part.localScale=scale[j]*Mathf.Clamp01((9.2f-age)/1.2f);
            }
            yield return step;
        }
        movingStones-=pile.Count;
        if(source){source.Stop();Destroy(source);}
        foreach(var part in pile)if(part)Destroy(part.gameObject);
    }
    IEnumerator Puff(Vector3 origin,float size,float drift){
        if(!dustPaint)dustPaint=new Material(Resources.Load<Shader>("Dust"));
        var cloud=Art.Part(transform,"Stone dust",PrimitiveType.Quad,"BD865D");
        var draw=cloud.GetComponent<Renderer>();draw.sharedMaterial=dustPaint;
        draw.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var props=new MaterialPropertyBlock();
        for(float t=0;t<1;t+=Time.deltaTime/1.21f){
            cloud.SetPositionAndRotation(origin+new Vector3(-.69f,1.78f,drift)*t,cam.transform.rotation*Quaternion.Euler(0,0,drift*55*t));
            cloud.localScale=Vector3.one*size*(.32f+.94f*Mathf.Sqrt(t));
            props.SetFloat("_Age",t);draw.SetPropertyBlock(props);
            yield return null;
        }
        Destroy(cloud.gameObject);
    }
}
}
