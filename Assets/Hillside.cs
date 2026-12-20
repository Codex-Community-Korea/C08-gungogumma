using UnityEngine;
using static UnityEngine.PrimitiveType;
using System.Collections.Generic;

namespace RuneSmash {
public partial class Diorama {
    readonly Vector3 hillPad=new Vector3(17,6.26f,-2);
    internal Block goldPier;
    void ReadyFork(){
        sling.Place(hillPad);
        sling.AdjustPitch(-10.5f-sling.pitch);
        sling.Aim(Vector3.right,0);
    }
    bool OnFork(Vector2 p){
        Vector2 a=cam.WorldToScreenPoint(hillPad),b=cam.WorldToScreenPoint(sling.rig.Mouth);
        return Vector2.Distance(p,(a+b)*.5f)<Mathf.Max(36*Unit,(a-b).magnitude*.93f);
    }
    void Hillside(){
        cam.backgroundColor=new Color(.78f,.665f,.60f);
        Decor("Carved plinth",Cube,new Vector3(0,-3.34f,0),new Vector3(62.9f,1.95f,34.8f),"703B24",true);
        Prop("Golden rim",0,-2.48f,0,63,.18f,34.95f,"DC9149");
        Decor("Brook",Cube,new Vector3(0,-2.21f,0),new Vector3(62,.32f,34),"267D93",true);
        for(int i=0;i<36;i++)
            Prop("Ripple",-.1f+(i*7%17-8)*.22f,-2.02f,-16+i*.9f,.085f,.03f,.4f+.2f*(i%4),i%3==0?"A3DED3":"5AAAAE");
        Decor("Village cliff",Cube,new Vector3(-16.6f,-1.15f,0),new Vector3(28.8f,2.26f,34),"AE7950",true);
        Prop("Meadow",-16.6f,-.04f,0,28.8f,.09f,34,"95AD45");
        Prop("Plaza",-16,.02f,0,24,.065f,20,"D3A464");
        Prop("Lane",-20,.03f,-10,4.7f,.08f,14,"D9B47A");
        for(int j=0;j<9;j++)for(int k=-1;k<=1;k++)
            Prop("Sett",-20+k*1.45f,.09f,-16+j*1.4f,1.39f,.055f,1.31f,(k+j)%2==0?"F1CA8C":"CE995F");
        for(int i=0;i<12;i++){
            float z=-15.5f+i*2.78f;
            Rock(-2.34f,-1.19f,z,1.4f+i%3*.32f,2.31f,3.16f,i);
        }
        Bluff();
        Keep(-11,1);
        Market(-6.25f,-7.2f);
        Hall(-19,7,6.65f,8.15f,"AE4824");
        Hall(-26,3,5.85f,6.43f,"384454");
        Hall(-12,10.8f,5.34f,5,"623D36");
        Hall(-25,-5.35f,4.74f,3.15f,"B74822");
        Forge(-13.35f,-6);
        Rampart(-11,-11,12.1f,3);
        Rampart(-26,-11,6,3);
        Rampart(-29.5f,.5f,22.5f,3,true);
        Rampart(-16.7f,14.7f,25,3);
        var gate=Box(new Vector3(-20,2.23f,-11),new Vector3(5.94f,4.46f,3.25f),"E8BB80");
        Trim(gate,0,1.7f,-1.66f,2.88f,3.44f,.15f,"68321F");
        for(int i=-2;i<=2;i++)
            Trim(gate,i*.49f,1.52f,-1.77f,.41f,3-.08f*i*i,.14f,"A05125");
        foreach(int s in new[]{1,-1}){
            Trim(gate,0,1.6f+s*.87f,-1.88f,2.56f,.15f,.13f,"4C3022");
            Trim(gate,2.04f*s,2.83f,-1.76f,.4f,.68f,.27f,"FFC54A");
        }
        Roof(-20,4.46f,-11,6.45f,2.46f,"B94220",gate,true);
        for(int i=0;i<14;i++){
            float x=-29+i*1.78f;
            if(Mathf.Abs(x+20)<3)continue;
            Prop("Bramble",x,.34f,-13.8f,1.9f,.82f,1.45f,"608C33",Sphere);
            Prop("Daisy",x+.2f,.77f,-14,.29f,.26f,.28f,"FFE576",Sphere);
        }
        for(int i=0;i<4;i++)
            Decor("Firing platform",Cube,new Vector3(17,6.07f,-3.5f+i),new Vector3(5.2f,.38f,.98f),i%2==0?"A5562A":"C57D39",true);
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
            Prop("Brass stud",17+i*2.24f,6.25f,-2+j*1.54f,.29f,.16f,.29f,"F3B341");
    }
    void HillTarget(float x){
        goldPier=Box(new Vector3(x,3.5f,-2),new Vector3(1.9f,7,2.12f),"F4A618");
        for(int i=0;i<6;i++)
            Trim(goldPier,0,.42f+1.22f*i,0,2.04f,.11f,2.24f,"B96C13");
        foreach(int i in new[]{-1,1})
            Trim(goldPier,0,3.5f+i*3.1f,0,2.49f,.69f,2.6f,"FFCB3B");
        Trim(goldPier,0,3.5f,-1.09f,.88f,.88f,.1f,"FFF6A1").Rotate(0,0,45);
        deck=Box(new Vector3(x,7.38f,-2),new Vector3(3.98f,.76f,4),"C18A54",goldPier);
        Trim(deck,0,7.73f,0,4.21f,.18f,4.2f,"F5D19A");
        for(int i=-1;i<=1;i++)foreach(int side in new[]{-1,1})
            Trim(deck,i*1.55f,8.1f,1.72f*side,.74f,.69f,.59f,"F6D59F");
        goal=new Vector3(x,8.33f,-2);testSupport=new Vector3(x,3.5f,-2);
    }
    void Hall(float x,float z,float w,float h,string color){
        var b=Box(new Vector3(x,h*.5f,z),new Vector3(w,h,w*.81f),"F5CE8A");
        for(int j=0;j<3;j++)Trim(b,0,.2f+(h-.42f)*j*.5f,0,w+.15f,.21f,w*.81f+.15f,"8F532E");
        foreach(int s in new[]{-1,1}){
            float front=s*(w*.405f+.04f);
            for(int k=-2;k<=2;k++)
                Trim(b,k*w*.236f,h*.5f,front,.2f,h,.19f,"794427");
            for(int j=0;j<(h>5?2:1);j++)for(int i=0;i<4;i++){
                float offset=w*(i-1.5f)*.236f,y=(j+.52f)*h/(h>5?2:1);
                Trim(b,offset,y,front,.84f,1.43f,.12f,"653623");
                Trim(b,offset,y,front+s*.08f,.57f,1.08f,.1f,"FFBB47");
                Trim(b,offset,y,front+s*.15f,.1f,1.08f,.1f,"7C4229");
                Trim(b,offset,y,front+s*.15f,.63f,.11f,.1f,"7C4229");
            }
        }
        Awning(b,h*.43f,-w*.405f,Mathf.Min(w*.71f,3.4f),1.29f);
        float height=w*.47f;
        var roof=Roof(x,h,z,w+.53f,height,color,b,true);
        for(int i=1;i<6;i++)
            Trim(roof,0,h+i*height/6,0,w+.58f-i*w*.014f,.115f,(w+.53f)*(1-.92f*i/6)+.18f,color);
        Trim(roof,-w*.25f,h+height,0,.87f,2.8f,1.02f,"DA995A");
        Trim(roof,-w*.25f,h+height+1.34f,0,1.09f,.36f,1.2f,"F7CD87");
    }
    void Rock(float x,float y,float z,float w,float h,float d,int id){
        var rock=Prop("Limestone",x,y,z,w,h,d,id%3==0?"A96947":id%3==1?"D79962":"BD865D");
        rock.Rotate(0,id*19%24-12,id*11%16-8);
    }
    void Bluff(){
        // Heightfield with a level patch around the fork. The same faces receive raycasts.
        float Height(float x,float z){
            float plateau=Mathf.Clamp01((x-2)/12f)*5.98f;
            float rise=Mathf.Clamp01((x+z*.46f-19)/14)*6.5f;
            return plateau+rise+Mathf.Sin(z*.54f+x*.43f)*.41f*Mathf.Clamp01((Mathf.Abs(x-17)+Mathf.Abs(z+2)-5)*.4f);
        }
        var verts=new List<Vector3>();var faces=new List<int>();var cliff=new List<int>();
        void Tri(Vector3 a,Vector3 b,Vector3 c,bool soil){
            var indices=soil?cliff:faces;
            indices.Add(verts.Count);verts.Add(a);indices.Add(verts.Count);verts.Add(b);indices.Add(verts.Count);verts.Add(c);
        }
        void Edge(Vector3 a,Vector3 b){
            var p=new Vector3(a.x,-2.23f,a.z);var q=new Vector3(b.x,-2.23f,b.z);
            Tri(a,q,p,true);Tri(a,b,q,true);
        }
        Vector3 V(int i,int j){
            float z=-17+j*2;
            float x=2+29f*i/16+(i==0?.48f*Mathf.Sin(z*.47f):0);
            return new Vector3(x,Height(x,z),z);
        }
        for(int i=0;i<16;i++)for(int j=0;j<17;j++){
            var a=V(i,j);var b=V(i+1,j);var c=V(i+1,j+1);var d=V(i,j+1);
            Tri(a,d,c,false);Tri(a,c,b,false);
            if(i==0)Edge(d,a);if(i==15)Edge(b,c);
            if(j==0)Edge(a,b);if(j==16)Edge(c,d);
        }
        var mesh=new Mesh{name="Hillside",subMeshCount=2};
        mesh.SetVertices(verts);mesh.SetTriangles(faces,0);mesh.SetTriangles(cliff,1);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var land=new GameObject("Headland");land.transform.SetParent(transform);
        land.AddComponent<MeshFilter>().sharedMesh=mesh;
        land.AddComponent<MeshRenderer>().sharedMaterials=new[]{Art.Paint("98B447"),Art.Paint("BB7950")};
        land.AddComponent<MeshCollider>().sharedMesh=mesh;
        hillMesh=mesh;
        for(int i=0;i<14;i++){
            float x=3.4f+i*2.01f,h=Height(x,-17)+2.28f;
            Rock(x,-2.28f+h*.46f,-16.76f,2.65f,h,1.65f,i);
            float z=-15.5f+i*2.39f;
            Rock(2.12f,-1.23f,z,1.36f,2,2.46f,i);
        }
        var rng=new System.Random(736);
        for(int i=0;i<87;i++){
            float x=3.6f+(float)rng.NextDouble()*26,z=-15+(float)rng.NextDouble()*30;
            if(Mathf.Abs(x-17)<3.3f && Mathf.Abs(z+2)<3)continue;
            float y=Height(x,z);
            if(i%6==0)Rock(x,y-.22f,z,1.48f,1.48f,1.41f,i);
            else{
                Prop("Heather",x,y+.1f,z,1.03f,.62f,1.05f,i%2==0?"64933B":"789D31",Sphere);
                Prop("Grass",x+.31f,y+.18f,z-.09f,.67f,.56f,.53f,"98BE3E",Sphere);
                if(i%3==0)Prop("Petal",x,y+.38f,z,.29f,.29f,.29f,"FFE386",Sphere);
            }
        }
    }
    Mesh hillMesh;
}
}
