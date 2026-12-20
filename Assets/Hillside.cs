using UnityEngine;
using static UnityEngine.PrimitiveType;
using System.Collections.Generic;

namespace RuneSmash {
public partial class Diorama {
    readonly Vector3 hillPad=new Vector3(34,12.52f,-2);
    internal Block goldPier;
    void ReadyFork(){
        sling.Place(hillPad);
        sling.AdjustPitch(-6.5f-sling.pitch);
        sling.Aim(Vector3.right,0);
    }
    bool OnFork(Vector2 p){
        Vector2 a=cam.WorldToScreenPoint(hillPad),b=cam.WorldToScreenPoint(sling.rig.Mouth);
        return Vector2.Distance(p,(a+b)*.5f)<Mathf.Max(36*Unit,(a-b).magnitude*.93f);
    }
    void Hillside(){
        Decor("Brook",Cube,new Vector3(0,-4.42f,0),new Vector3(Field,.64f,Field),"267D93",true);
        for(int i=0;i<150;i++)
            Prop("Ripple",-.1f+(i*7%17-8)*.42f,-4.04f,-80+i*1.07f,.18f,.03f,.81f+.31f*(i%4),i%3==0?"A3DED3":"5AAAAE");
        Decor("Village meadow",Cube,new Vector3(-Field*.25f-2.2f,-2.3f,0),new Vector3(Field*.5f-4.4f,4.6f,Field),"95AD45",true);
        Prop("Plaza",-31,.02f,2,47,.065f,46,"D3A464");
        Prop("Lane",-33,.03f,-100,6,.08f,200,"D9B47A");
        for(int j=0;j<14;j++)for(int k=-1;k<=1;k++)
            Prop("Sett",-33+k*1.91f,.09f,-33+j*1.88f,1.82f,.055f,1.78f,(k+j)%2==0?"F1CA8C":"CE995F");
        for(int i=0;i<49;i++)Rock(-4.8f,-2.5f,-80+i*3.36f,2.75f+i%3*.59f,5.12f,5.24f,i);
        // Enlarge the landscape only. Buildings, masonry and ballistics use world units.
        int start=transform.childCount;
        Bluff();
        for(int i=start;i<transform.childCount;i++){
            var item=transform.GetChild(i);item.position*=2;item.localScale*=2;
        }
        Keep(-15,1);
        Market(-9,-10);
        Forge(-15.5f,-8);
        Hall(-24,1,7.72f,13.4f,"A94422");
        Hall(-33,2,7.63f,14.5f,"374863");
        Hall(-42,1,7.51f,12.4f,"BB472A");
        Hall(-23,-9.6f,7.04f,7.9f,"354564");
        Hall(-42,-9.2f,7.45f,8.55f,"B54C27");
        string[] tiles={"B74627","354666","96381C","C6572A","455071"};
        for(int row=0;row<2;row++)for(int col=0;col<5;col++){
            float x=-49+col*8.56f-row*.15f,z=10.8f+row*9.32f+Mathf.Sin(col*7.8f);
            Hall(x,z,7.34f+.44f*(col%2),10.1f+row*4.1f+(col*7+row)%5,tiles[(col+row*3)%5]);
        }
        TownHouse(-50.1f,-10,6.31f,7.7f,"A44325",true);
        TownHouse(-50.1f,-1,6.8f,9.8f,"3F536A",false);
        Tree(-9,17,1.35f,0);Tree(-7.5f,19,1.55f,1);
        for(int i=0;i<15;i++){
            float z=36+i*3.8f;
            Tree(-8.5f-3*Mathf.Sin(i*1.72f),z,1.9f+i%3*.48f,i%3);
            Tree(-15.5f-3*Mathf.Cos(i*1.34f),z,2.15f+i%5*.54f,(i+1)%3);
        }
        Market(-26,-16);Market(-40,-16);
        for(int j=0;j<12;j++){
            Tree(-59,-29+j*5.31f,1.84f+.33f*(j%3),j%3);
            Tree(-54+j*4.3f,30.5f,1.42f+.34f*(j%3),j%3);
            if(j!=5 && j!=6)Tree(-55+j*4.21f,-28.5f+Mathf.Cos(j)*1.9f,1.2f+.25f*(j%4),j%3);
        }
        Rampart(-18,-21,24,4);
        Rampart(-45.5f,-21,19,4);
        Rampart(-55,.5f,43,4,true);
        Rampart(-30.5f,25.8f,49,4);
        var gate=Box(new Vector3(-33,2.23f,-21),new Vector3(5.94f,4.46f,3.25f),"E8BB80");
        Trim(gate,0,1.7f,-1.66f,2.88f,3.44f,.15f,"68321F");
        for(int i=-2;i<=2;i++)
            Trim(gate,i*.49f,1.52f,-1.77f,.41f,3-.08f*i*i,.14f,"A05125");
        foreach(int s in new[]{1,-1}){
            Trim(gate,0,1.6f+s*.87f,-1.88f,2.56f,.15f,.13f,"4C3022");
            Trim(gate,2.04f*s,2.83f,-1.76f,.4f,.68f,.27f,"FFC54A");
        }
        Roof(-33,4.46f,-21,6.45f,2.46f,"B94220",gate,true);
        for(int i=0;i<24;i++){
            float x=-54+i*2.04f;
            if(Mathf.Abs(x+33)<3)continue;
            Prop("Bramble",x,.34f,-23.8f,1.9f,.82f,1.45f,"608C33",Sphere);
            Prop("Daisy",x+.2f,.77f,-24,.29f,.26f,.28f,"FFE576",Sphere);
        }
        for(int i=0;i<4;i++)
            Decor("Firing platform",Cube,new Vector3(34,12.14f,-5+i*2),new Vector3(10.4f,.76f,1.98f),i%2==0?"A5562A":"C57D39",true);
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
            Prop("Brass stud",34+i*4.48f,12.5f,-2+j*3.08f,.58f,.32f,.58f,"F3B341");
    }
    void HillTarget(float x){
        goldPier=Box(new Vector3(x,5.25f,-2),new Vector3(2.41f,10.5f,2.72f),"F4A618");
        for(int i=0;i<9;i++)
            Trim(goldPier,0,.42f+1.22f*i,0,2.54f,.13f,2.86f,"B96C13");
        foreach(int i in new[]{-1,1})
            Trim(goldPier,0,5.25f+i*4.8f,0,2.97f,.85f,3.11f,"FFCB3B");
        Trim(goldPier,0,5.25f,-1.41f,1.26f,1.26f,.1f,"FFF6A1").Rotate(0,0,45);
        deck=Box(new Vector3(x,10.88f,-2),new Vector3(3.98f,.76f,4),"C18A54",goldPier);
        Trim(deck,0,11.23f,0,4.21f,.18f,4.2f,"F5D19A");
        for(int i=-1;i<=1;i++)foreach(int side in new[]{-1,1})
            Trim(deck,i*1.55f,11.6f,1.72f*side,.74f,.69f,.59f,"F6D59F");
        goal=new Vector3(x,12.72f,-2);testSupport=new Vector3(x,5.25f,-2);
    }
    void Hall(float x,float z,float w,float h,string color){
        var b=Box(new Vector3(x,h*.5f,z),new Vector3(w,h,w*.81f),"F5CE8A");
        int floors=Mathf.Max(2,Mathf.RoundToInt(h/3.9f));
        for(int j=0;j<=floors;j++)Trim(b,0,.2f+(h-.42f)*j/floors,0,w+.15f,.21f,w*.81f+.15f,"8F532E");
        foreach(int s in new[]{-1,1}){
            float front=s*(w*.405f+.04f);
            for(int k=-2;k<=2;k++)
                Trim(b,k*w*.236f,h*.5f,front,.2f,h,.19f,"794427");
            for(int j=0;j<floors;j++)for(int i=0;i<4;i++){
                float offset=w*(i-1.5f)*.236f,y=(j+.52f)*h/floors;
                Trim(b,offset,y,front,.84f,1.43f,.12f,"653623");
                Trim(b,offset,y,front+s*.08f,.57f,1.08f,.1f,"FFBB47");
                Trim(b,offset,y,front+s*.15f,.1f,1.08f,.1f,"7C4229");
                Trim(b,offset,y,front+s*.15f,.63f,.11f,.1f,"7C4229");
            }
        }
        Awning(b,h*.85f/floors,-w*.405f,Mathf.Min(w*.71f,3.4f),1.29f);
        float height=w*.47f;
        var roof=Roof(x,h,z,w+.53f,height,color,b,true);
        for(int i=1;i<6;i++)
            Trim(roof,0,h+i*height/6,0,w+.58f-i*w*.014f,.115f,(w+.53f)*(1-.92f*i/6)+.18f,color);
        Trim(roof,-w*.25f,h+height,0,.87f,2.8f,1.02f,"DA995A");
        Trim(roof,-w*.25f,h+height+1.34f,0,1.09f,.36f,1.2f,"F7CD87");
    }
    void Rock(float x,float y,float z,float w,float h,float d,int id){
        var rock=new GameObject("Limestone").transform;rock.SetParent(transform);
        rock.position=new Vector3(x,y,z);
        rock.localScale=new Vector3(w,h,d)*.56f;
        rock.rotation=Quaternion.Euler(id*7%19-9,id*19%50-25,id*11%20-10);
        rock.gameObject.AddComponent<MeshFilter>().sharedMesh=Roller.Granite(id);
        rock.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.Paint(id%3==0?"9F6B4A":id%3==1?"D69E6D":"BD865D");
    }
    void Bluff(){
        // Heightfield with a level patch around the fork. The same faces receive raycasts.
        float Height(float x,float z){
            float plateau=Mathf.SmoothStep(0,5.98f,Mathf.InverseLerp(2,14,x));
            float rise=Mathf.Clamp01((x+Mathf.Clamp(z,-16,22)*.46f-19)/14)*6.5f;
            return plateau+rise+Mathf.Sin(z*.54f+x*.43f)*.14f*Mathf.Clamp01((Mathf.Abs(x-17)+Mathf.Abs(z+2)-5)*.4f);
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
            float z=j==0?-405:j==61?405:-59+j*2;
            float x=i==33?405:2+29f*i/16+(i==0?.48f*Mathf.Sin(z*.47f):0);
            return new Vector3(x,Height(x,z),z);
        }
        for(int i=0;i<33;i++)for(int j=0;j<61;j++){
            var a=V(i,j);var b=V(i+1,j);var c=V(i+1,j+1);var d=V(i,j+1);
            Tri(a,d,c,false);Tri(a,c,b,false);
            if(i==0)Edge(d,a);
        }
        var mesh=new Mesh{name="Hillside",subMeshCount=2};
        mesh.SetVertices(verts);mesh.SetTriangles(faces,0);mesh.SetTriangles(cliff,1);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var land=new GameObject("Headland");land.transform.SetParent(transform);
        land.AddComponent<MeshFilter>().sharedMesh=mesh;
        land.AddComponent<MeshRenderer>().sharedMaterials=new[]{Art.Paint("98B447"),Art.Paint("BB7950")};
        land.AddComponent<MeshCollider>().sharedMesh=mesh;
        hillMesh=mesh;
        for(int i=0;i<72;i++){
            float z=-78+i*2.18f;
            Rock(2.12f,-1.23f,z,1.65f,2.6f,3.31f,i);
        }
        var rng=new System.Random(736);
        for(int i=0;i<310;i++){
            float x=3.6f+(float)rng.NextDouble()*39,z=-31+(float)rng.NextDouble()*62;
            if(Mathf.Abs(x-17)<4.8f && Mathf.Abs(z+1)<4.2f)continue;
            float y=Height(x,z);
            if(i%6==0)Rock(x,y-.22f,z,1.76f,1.58f,1.91f,i);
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
