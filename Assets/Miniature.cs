using UnityEngine;
using static UnityEngine.PrimitiveType;
namespace RuneSmash {
public partial class Diorama {
    // Trims follow their owning toy part when it falls or is cut.
    Transform Trim(Block host,float dx,float y,float dz,float w,float h,float depth,string color){
        var t=Decor("Inlay",Cube,new Vector3(host.transform.position.x+dx,y,host.transform.position.z+dz),
            new Vector3(w,h,depth),color);
        t.SetParent(host.transform,true);
        return t;
    }
    void Windows(Block b,float y,float r,bool hall=false){
        foreach(int sign in new[]{1,-1}){
            for(int i=-1;i<=1;i++){
                float a=i*r*.62f;
                Trim(b,a,y,r*sign,.46f,.94f,.09f,"432A25");
                Trim(b,a,y+.02f,(r+.06f)*sign,.24f,.62f,.08f,hall?"FFC54A":"24495A");
                Trim(b,r*sign,y,a,.09f,.94f,.46f,"432A25");
                Trim(b,(r+.06f)*sign,y+.02f,a,.08f,.62f,.24f,"FFC54A");
            }
        }
    }
    // A tapered solid keeps the roof collider and subsequent slice geometry identical.
    Block Roof(float x,float bottom,float z,float width,float height,string color,Block below,bool gable=false){
        var b=Box(new Vector3(x,bottom+height/2,z),new Vector3(width,height,width),color,below);
        Taper(b,gable?.91f:.08f,.08f);
        Trim(b,0,bottom+.008f,0,width+.14f,.14f,width+.14f,"6B3930");
        Trim(b,0,bottom+height,0,gable?width:.35f,.2f,.38f,"E79E41");
        if(!gable)for(int k=1;k<4;k++){
            float size=width*(1-.92f*k/4f)+.14f;
            Trim(b,0,bottom+height*k/4f,0,size,.085f,size,k==3?"E79E41":color);
        }
        return b;
    }
    void Taper(Block b,float topWidth,float topDepth,float offset=0,float innerScale=1){
        var mf=b.GetComponent<MeshFilter>();
        var mesh=mf.mesh;mesh.name="Tapered";
        var verts=mesh.vertices;
        for(int k=0;k<verts.Length;k++){
            if(verts[k].z>0)verts[k].x*=innerScale;
            if(verts[k].y<=0)continue;
            verts[k].z*=topDepth;
            verts[k].x=verts[k].x*topWidth+offset;
        }
        mesh.vertices=verts;mesh.RecalculateNormals();mesh.RecalculateBounds();
        var old=b.GetComponent<BoxCollider>();old.enabled=false;Destroy(old);
        var col=b.gameObject.AddComponent<MeshCollider>();col.sharedMesh=mesh;col.convex=true;
    }
    void Pennant(Block owner,float height,string color){
        Trim(owner,0,height+.92f,0,.09f,2,.09f,"523327");
        Trim(owner,0,height+1.95f,0,.19f,.19f,.19f,"FFC54A");
        Trim(owner,.67f,height+1.48f,0,1.32f,.61f,.085f,color);
        Trim(owner,1.48f,height+1.38f,.08f,.44f,.53f,.075f,color);
        Trim(owner,.46f,height+1.48f,0,.16f,.6f,.1f,"FFF3CB");
    }
    void Tower(float x,float z,float h,string color){
        var foot=Box(new Vector3(x,h/2,z),new Vector3(3.15f,h,3.15f),"E3BE8B");
        Trim(foot,0,.34f,0,3.55f,.66f,3.55f,"AB754F");
        Trim(foot,0,h*.49f,0,3.24f,.21f,3.24f,"B98A61");
        foreach(int i in new[]{1,-1})foreach(int j in new[]{1,-1})
            Trim(foot,i*1.51f,h/2,j*1.51f,.27f,h,.27f,"FFE1B0");
        foreach(int i in new[]{1,-1}){
            Trim(foot,0,h*.72f,1.59f*i,.38f,1.22f,.07f,"412F30");
            Trim(foot,1.59f*i,h*.72f,0,.07f,1.22f,.38f,"412F30");
            Trim(foot,0,h*.3f,1.6f*i,1.14f,h*.4f,.07f,color);
            Trim(foot,0,h*.34f,1.66f*i,.26f,.8f,.08f,"FDD06F");
            Trim(foot,0,h*.34f,1.66f*i,.7f,.24f,.08f,"FDD06F");
        }
        var rim=Box(new Vector3(x,h+.3f,z),new Vector3(3.86f,.6f,3.86f),"844534",foot);
        Trim(rim,0,h+.26f,0,3.93f,.14f,3.93f,"F6AC50");
        var lookout=Box(new Vector3(x,h+1.4f,z),new Vector3(3.42f,1.6f,3.42f),"FFDF9E",rim);
        Windows(lookout,h+1.39f,1.72f);
        var cap=Roof(x,h+2.2f,z,4.4f,3.4f,color,lookout);
        Pennant(cap,h+5.6f,z>0?"F9B230":"DE4925");
    }
    void Cottage(float x,float z,float h,string color){
        var house=Box(new Vector3(x,h*.5f,z),new Vector3(3,h,3),"F8CD8B");
        foreach(int i in new[]{1,-1}){
            Trim(house,0,h*.45f,i*1.52f,.8f,h*.76f,.12f,"62362F");
            Trim(house,i*1.51f,h*.61f,0,.12f,.68f,.73f,"295569");
            for(int j=-1;j<=1;j+=2){
                Trim(house,i*1.43f,h*.5f,j*1.43f,.18f,h,.18f,"814329");
                Trim(house,i*.92f,h*.54f,j*1.54f,.55f,.56f,.1f,"22516B");
            }
        }
        Trim(house,0,.19f,0,3.17f,.33f,3.17f,"A67B57");
        Trim(house,0,h-.24f,0,3.16f,.17f,3.16f,"724126");
        for(int j=-1;j<=1;j+=2){
            Trim(house,j*.92f,h*.54f,-1.6f,.36f,.43f,.065f,"FFBD53");
            Trim(house,j*.92f,h*.54f,-1.66f,.075f,.49f,.04f,"673D2C");
            Trim(house,j*.92f,h*.54f-.36f,-1.67f,.79f,.15f,.28f,"67442A");
            Trim(house,j*.92f,h*.54f-.24f,-1.78f,.69f,.13f,.19f,"80A04C");
        }
        if(x>0)Awning(house,h*.83f,-1.48f,2.35f,1.05f);
        var roof=Roof(x,h,z,3.61f,1.85f,color,house,true);
        for(int k=1;k<=4;k++)Trim(roof,0,h+.37f*k,0,3.7f-.065f*k,.086f,3.73f-.66f*k,color);
        Trim(roof,-.93f,h+1.49f,.45f,.5f,1.76f,.55f,"AA583B");
        Trim(roof,-.93f,h+2.32f,.45f,.62f,.23f,.68f,"FBE4B9");
    }
}
}
