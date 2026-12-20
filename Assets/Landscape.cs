using UnityEngine;
using static UnityEngine.PrimitiveType;
namespace RuneSmash {
public partial class Diorama {
    Transform Prop(string id,float x,float y,float z,float w,float h,float d,string color, PrimitiveType shape=PrimitiveType.Cube){
        return Decor(id,shape,new Vector3(x,y,z),new Vector3(w,h,d),color);
    }
    void Leaf(float x,float y,float z,float width,float height,float depth,string color,int seed){
        var leaf=new GameObject("Foliage").transform;leaf.SetParent(transform);
        leaf.position=new Vector3(x,y,z);leaf.localScale=new Vector3(width,height,depth)*.5f;
        leaf.rotation=Quaternion.Euler(seed%19,seed*47,seed%14-7);
        leaf.gameObject.AddComponent<MeshFilter>().sharedMesh=Roller.Granite(seed);
        leaf.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.Paint(color);
    }
    void Tree(float x,float z,float scale,int kind){
        int seed=Mathf.RoundToInt(Mathf.Abs(x*79+z*11));
        Prop("Trunk",x,.78f*scale,z,.31f*scale,1.6f*scale,.31f*scale,"77432A");
        Prop("Shade",x,.014f,z,1.85f*scale,.012f,1.85f*scale,"558245",Cylinder);
        bool pine=kind%2==1;
        string low=pine?"22695C":kind==2?"739D33":"345F39";
        string high=pine?"268568":kind==2?"9BBE39":"60A041";
        Leaf(x,1.66f*scale,z,1.96f*scale,1.89f*scale,2.12f*scale,low,seed);
        for(int i=0;i<5;i++){
            float a=seed+i*2.4f,r=scale*(pine?.32f:.63f);
            float w=(pine?1.34f:1.58f)*scale;
            Leaf(x+r*Mathf.Cos(a),(1.75f+.164f*i)*scale,z+r*Mathf.Sin(a),
                w,w*(pine?1.31f:.9f),w*.94f,i<2?low:high,seed+i);
        }
        Leaf(x+.1f*scale,(pine?2.91f:2.64f)*scale,z,1.26f*scale,(pine?1.94f:1.17f)*scale,
            1.22f*scale,pine?"60B557":kind==2?"BBD34D":"739D33",seed+9);
    }
    // Terrain extends beyond the farthest orbit. Fade distant fields into the sky.
    const float Field=1600;
    void Surroundings(){
        cam.backgroundColor=level==4?new Color(.67f,.8f,.89f):level==3?new Color(.36f,.68f,.76f):
            level==1?new Color(.83f,.73f,.67f):new Color(.77f,.82f,.7f);
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogColor=cam.backgroundColor;
        if(level>=3)return;
        // Clumps with varying spacing break the straight horizon without hiding targets.
        var rng=new System.Random(823+level);
        for(int i=0;i<46;i++){
            float a=2*Mathf.PI*i/46f;
            float range=39+(float)rng.NextDouble()*33;
            float x=Mathf.Sin(a)*range,z=Mathf.Cos(a)*range;
            if(level==1 && (x>-12 || (x>-62 && Mathf.Abs(z)<34)))continue;
            if(level==2 && (Mathf.Abs(z+21)<8 || (x<0 && Mathf.Abs(z)<26)))continue;
            for(int k=0;k<4;k++){
                float px=x+3*(k-1.5f),pz=z+4*((float)rng.NextDouble()-.5f);
                float size=1.55f+(float)rng.NextDouble()*2.31f;
                Prop("Pine trunk",px,.64f*size,pz,.25f*size,1.3f*size,.25f*size,"735433");
                var canopy=new GameObject("Grove").transform;canopy.SetParent(transform);
                canopy.position=new Vector3(px,1.55f*size,pz);
                canopy.localScale=new Vector3(.88f,1.21f,.88f)*size;
                canopy.gameObject.AddComponent<MeshFilter>().sharedMesh=Roller.Granite(i+k);
                canopy.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.Paint(
                    (i+k)%3==0?"648B38":(i+k)%3==1?"458344":"346E47");
            }
        }
    }
}
}
