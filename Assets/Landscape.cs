using UnityEngine;
using static UnityEngine.PrimitiveType;
namespace RuneSmash {
public partial class Diorama {
    Transform Prop(string id,float x,float y,float z,float w,float h,float d,string color, PrimitiveType shape=PrimitiveType.Cube){
        return Decor(id,shape,new Vector3(x,y,z),new Vector3(w,h,d),color);
    }
    void Tree(float x,float z,float scale,int kind){
        Prop("Trunk",x,.62f*scale,z,.36f,1.22f*scale,.36f,"77432A");
        string[] colors={"24785A","449649","E79025","9EC344"};
        Prop("Shade",x,.025f,z,1.88f*scale,.018f,1.88f*scale,"558245",Cylinder);
        if(kind%2==1){
            for(int i=0;i<3;i++){
                float w=(1.84f-.39f*i)*scale;
                var leaves=Prop("Fir",x,scale*(1.35f+.77f*i),z,w,1.06f*scale,w,i==0?"22695C":i==1?"268568":"60B557");
                leaves.Rotate(0,i*21,0);
            }
        }else{
            Prop("Orchard",x,1.94f*scale,z,1.88f*scale,2.26f*scale,1.88f*scale,colors[kind%4],Sphere);
            Prop("Crown",x+.54f*scale,2.2f*scale,z+.22f,1.27f*scale,1.46f*scale,1.2f*scale,kind==2?"F4B234":"60AC46",Sphere);
        }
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
