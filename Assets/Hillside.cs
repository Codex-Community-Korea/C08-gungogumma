using UnityEngine;
using static UnityEngine.PrimitiveType;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama {
    readonly Vector3 hillPad=new Vector3(26,12.52f,-2);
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
    static float Slope(float a,float b,float v)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,v));
    static float Knoll(float x,float z,float w,float d)=>Mathf.Exp(-x*x/(w*w)-z*z/(d*d));
    static float West(float z)=>-13.4f+1.68f*Mathf.Sin(.32f*z)+1.26f*Mathf.Cos(.53f*z);
    static float East(float z)=>4.8f+2.32f*Mathf.Sin(.31f*z+.4f)-1.4f*Mathf.Cos(.57f*z);
    static float Canyon(float x,float z){
        float ridge=Mathf.PerlinNoise(x*.121f+67,z*.134f+22)-.5f;
        float scree=Mathf.PerlinNoise(x*.34f+12,z*.36f+18)-.5f;
        float bluff=Slope(West(z)+1.3f,West(z)-3.4f,x);
        float spur=21+3*Mathf.Sin(.29f*z)+2.4f*Mathf.Cos(z*.56f);
        float hillside=Slope(East(z)-1.2f,spur,x);
        float terrace=Slope(3.6f,1.1f,Mathf.Max(Mathf.Abs(x+23)-7,Mathf.Abs(z+1)-5.8f));
        float pad=Slope(4,.51f,Mathf.Max(Mathf.Abs(x-26)-4.3f,Mathf.Abs(z+2)-3.34f));
        float top=Slope(17,26,z)*(16+ridge*4+3*Mathf.Sin(x*.28f));
        float distant=Slope(28,44,z);
        top=Mathf.Lerp(top,11+10*Mathf.PerlinNoise(x*.037f+52,z*.064f+30),distant);
        top=Mathf.Lerp(top,10,Mathf.Max(Slope(39,45,z),Slope(45,62,Mathf.Abs(x))));
        float left=-3.63f+bluff*(7.4f+2*ridge+scree+6*Knoll(x+34,z-9,7,7)+4*Knoll(x+28,z+15,9,5));
        float right=-3.63f+hillside*(14+ridge*3+scree*1.4f+4.2f*Knoll(x-16,z-8,8,6)
            -4.8f*Knoll(x-19,z+10,6,5)+7*Knoll(x-36,z-4,8,11)+3.6f*Knoll(x-25,z+17,8,5));
        right=Mathf.Max(right,4.24f-4.7f*Slope(0,4,Mathf.Max(11.8f-x,Mathf.Abs(z+2)-2.8f))-4*Slope(13,9,x));
        if(x<26)right=Mathf.Min(right,6.3f+(x-8)*.31f+Slope(1,5,Mathf.Abs(z+2))*9);
        float y=Mathf.Max(Mathf.Max(left,right),-3.6f+top);
        return Mathf.Lerp(Mathf.Lerp(y,4.25f,Mathf.Max(terrace,Slope(0,2.3f,Mathf.Min(-10.2f-x,4.94f-Mathf.Abs(z+2))))),12.09f,pad);
    }
    void Hillside(){
        Decor("Glacier pool",Cube,new Vector3(0,-2.64f,0),new Vector3(Field,.42f,Field),"267D93",true);
        var rng=new System.Random(908);
        float R(float min,float max)=>Mathf.Lerp(min,max,(float)rng.NextDouble());
        const int NX=133,NZ=94;
        var grid=new Vector3[NX+1,NZ+1];
        for(int i=0;i<=NX;i++)for(int j=0;j<=NZ;j++){
            float x=i==0?-680:i==NX?680:i-67+R(-.18f,.18f);
            float z=j==0?-680:j==NZ?680:j-46+R(-.18f,.18f);
            grid[i,j]=new Vector3(x,Canyon(x,z),z);
        }
        var vertices=new List<Vector3>();
        var faces=new[]{new List<int>(),new List<int>(),new List<int>()};
        void Tri(Vector3 a,Vector3 b,Vector3 c){
            float steep=Vector3.Cross(b-a,c-a).normalized.y;
            var p=(a+b+c)/3;
            var index=faces[steep<.64f?1:Mathf.PerlinNoise(p.x*.12f+37,p.z*.08f+12)>.59f?2:0];
            index.Add(vertices.Count);vertices.Add(a);index.Add(vertices.Count);vertices.Add(b);index.Add(vertices.Count);vertices.Add(c);
        }
        for(int i=0;i<NX;i++)for(int j=0;j<NZ;j++){
            var a=grid[i,j];var b=grid[i+1,j];var c=grid[i+1,j+1];var d=grid[i,j+1];
            if((i+j)%2==0){Tri(a,d,c);Tri(a,c,b);}
            else {Tri(a,d,b);Tri(b,d,c);}
        }
        hillMesh=new Mesh{name="Gorge",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32,subMeshCount=3};
        hillMesh.SetVertices(vertices);for(int i=0;i<3;i++)hillMesh.SetTriangles(faces[i],i);
        hillMesh.RecalculateNormals();hillMesh.RecalculateBounds();
        var land=new GameObject("Waterfall gorge");land.transform.SetParent(transform);
        // The distant skirt is only for the horizon. Share the central grid at full resolution
        // with physics, keeping the same diagonals and omitting the oversized outer triangles.
        var points=new List<Vector3>();
        var indices=new List<int>();
        for(int i=1;i<NX;i++)for(int j=1;j<NZ;j++){
            int a=points.Count,b=a+NZ-1,c=b+1,d=a+1;
            points.Add(grid[i,j]);
            if(i==NX-1 || j==NZ-1)continue;
            if((i+j)%2==0){indices.Add(a);indices.Add(d);indices.Add(c);indices.Add(a);indices.Add(c);indices.Add(b);}
            else{indices.Add(a);indices.Add(d);indices.Add(b);indices.Add(b);indices.Add(d);indices.Add(c);}
        }
        hillGround=new Mesh{name="River banks"};
        hillGround.SetVertices(points);hillGround.SetTriangles(indices,0);
        land.AddComponent<MeshCollider>().sharedMesh=hillGround;
        land.AddComponent<MeshFilter>().sharedMesh=hillMesh;
        land.AddComponent<MeshRenderer>().sharedMaterials=new[]{Art.Paint("98B447"),Art.Paint("AD805F"),Art.Paint("839F3D")};
        for(int i=0;i<135;i++){
            float z=R(-37,28),x=i%2==0?West(z):East(z)+1.35f;
            float h=R(2.45f,7.15f),w=R(2.7f,5.7f);
            Rock(x,Canyon(x,z)-h*.41f,z,w,h,w*1.3f,i);
        }
        for(int i=0;i<72;i++){
            float z=R(-23,26),x=R(11,38);
            if(Mathf.Abs(z+2)<6 || z<0 && Mathf.Abs(x-18)<4)continue;
            float w=R(1.6f,5.7f);
            Rock(x,Canyon(x,z)-w*.39f,z,w,w*1.68f,w*1.21f,i);
        }
        for(int i=0;i<300;i++){
            float x=R(-46,44),z=R(-25,38);
            if(Mathf.Abs(z+2)<6 && x>-31 || Mathf.Abs(z)<9 && x<-17 || Mathf.Abs(x+4)<9 && z>12)continue;
            float y=Canyon(x,z);if(y<.5f)continue;
            float w=R(.54f,1.56f);
            if(i%5==0 && (z>7 || x<-29 || x>31))Cypress(x,y,z,w*1.38f,i);
            else{
                Leaf(x,y+.16f,z,w*1.6f,w,w*1.3f,i%3==0?"528630":"739D33",i);
                if(i%3==0)Leaf(x+.41f,y+.54f,z,w*.4f,.4f,.45f,"FFDE86",i);
            }
        }
        for(int i=0;i<61;i++){
            float x=R(-52,48),z=R(24,41);
            if(i%3!=0)Cypress(x,Canyon(x,z),z,R(.78f,2.14f),i+11);
            else Oak(x,z,R(.97f,1.47f),i+3);
        }
        foreach(var p in new[]{new Vector2(-34,-8),new Vector2(-30,-11),new Vector2(-38,-5),
            new Vector2(-29,7),new Vector2(-34,6),new Vector2(-27,-13),new Vector2(-34,-15),
            new Vector2(15,6),new Vector2(34,-7),new Vector2(37,-9),new Vector2(39,-4),new Vector2(19,8)})
            Oak(p.x,p.y,R(1.16f,1.87f),rng.Next(180));
        Falls();
        BellTower();
        RiverFort();
        HillPlatform();
    }
    void Oak(float x,float z,float scale,int seed){
        var root=new Vector3(x,Canyon(x,z)-.4f,z);
        void Branch(Vector3 a,Vector3 b,float r){
            var limb=Decor("Oak",Cylinder,(a+b)*.5f,new Vector3(r,(b-a).magnitude*.52f,r),"77432A");
            limb.up=(b-a).normalized;
        }
        var fork=root+Vector3.up*scale*2.17f;
        Branch(root-Vector3.up*scale,fork,scale*.47f);
        for(int j=0;j<8;j++){
            float angle=seed+j*2.4f;
            float r=1.21f-j*.125f;
            var pos=fork+new Vector3(Mathf.Cos(angle)*r,.13f+j*.231f,Mathf.Sin(angle)*r)*scale;
            Branch(fork-Vector3.up*.77f*scale,pos,scale*.18f);
            Leaf(pos.x,pos.y,pos.z,scale*2,scale*1.77f,scale*1.86f,
                j<3?"345F39":j<6?"739D33":"9BBE39",seed+j);
            Leaf(pos.x+.49f*scale,pos.y+.56f*scale,pos.z-.26f*scale,scale*1.07f,scale*.92f,scale,
                j<4?"528630":"BBD34D",seed+j+9);
        }
    }
    void Cypress(float x,float y,float z,float w,int seed){
        Prop("Cedar trunk",x,y+.43f*w,z,w*.26f,2*w,.28f*w,"77432A");
        Leaf(x,y+1.95f*w,z,1.54f*w,3.5f*w,1.59f*w,"22695C",seed);
        Leaf(x+.11f*w,y+3.27f*w,z,1.08f*w,2.41f*w,1.06f*w,"458344",seed+3);
    }
    void Falls(){
        // An upper shelf feeds two curtains. Foam marks the lip and the plunge pool.
        var rng=new System.Random(228);
        for(int i=0;i<24;i++){
            float x=-17+i*1.1f,z=22.45f;
            float h=Canyon(x,z)+2.6f;
            Rock(x,h*.5f-3,z,4.21f,h+4,5.6f,i+7);
        }
        for(int i=0;i<19;i++){
            if(i==6 || i==7)continue;
            float x=-10.45f+i*.61f,z=18.72f+.33f*Mathf.Cos(i*1.8f);
            float h=12.31f+Mathf.Sin(i*.22f)*.87f;
            Prop("Waterfall",x,h*.5f-2.47f,z,.82f,h,1.02f,i%3==0?"64D3DF":"359DB7");
            Prop("Whitewater",x,h-2.52f,z+1.43f,.85f,.29f,3.92f,"90DFE3");
            Prop("Spray",x,h-2.49f,z-.36f,.94f,.51f,.85f,"C7F6F1",Sphere);
            for(int j=0;j<2;j++){
                float y=(float)rng.NextDouble()*7;
                Prop("Torrent",x+.13f*j,y,z-.54f,.06f+.087f*j,2.71f+i%4*.85f,.04f,"AAF1F5");
                Prop("Mist",x+j*.18f,-2.23f,z-.5f-j*.8f,1.96f,1.18f+.57f*Mathf.Sin(i*3+j),1.88f,"B3EDE9",Sphere);
            }
        }
        for(int i=0;i<93;i++){
            float x=(float)rng.NextDouble()*16-12,z=(float)rng.NextDouble()*51-34;
            Prop("Current",x,-2.404f,z,.067f,.029f,.69f+i%5*.21f,i%3==0?"71C7DC":"5AAAAE");
        }
        // Rock spurs frame the falls without filling the space behind the ballistic guide.
        for(int i=0;i<27;i++){
            float x=i%2==0?-12-i%7*1.7f:2.63f+i%6*1.7f,z=17+(float)rng.NextDouble()*6;
            float h=14+i%5*1.81f;
            Rock(x,h*.37f-1,z,5.63f,h,6.1f,i);
            if(i%3==1)Cypress(x,h*.86f,z,1.12f,i+7);
        }
    }
    void BellTower(){
        const float x=-23.4f,z=-1.2f;
        var baseStone=Box(new Vector3(x,4.69f,z),new Vector3(8.97f,.88f,8.68f),"AE7046");
        var study=Room(x,5.13f,z,8.25f,8.12f,4.75f,baseStone,"Keep");
        var floor=Box(new Vector3(x,10.19f,z),new Vector3(9.18f,.62f,9),"81543E",study);
        Trim(floor,0,10.55f,0,9.42f,.23f,9.2f,"F3CD8B");
        // An open arcaded bell chamber and a tiered slate spire.
        Block bearing=null;
        for(int side=-1;side<=1;side+=2)for(int j=-1;j<=1;j+=2){
            var column=Box(new Vector3(x+3.24f*side,13.02f,z+j*3.16f),new Vector3(.83f,5.04f,.83f),"F2C387",floor);
            Trim(column,0,10.98f,0,1.21f,.84f,1.21f,"D49D63");
            Trim(column,0,14.96f,0,1.45f,.53f,1.41f,"F4AB34");
            Trim(column,0,12.06f,0,1.04f,.26f,1.04f,"FFCB3B");
            bearing=column;
        }
        var cap=Box(new Vector3(x,15.81f,z),new Vector3(8.13f,.54f,8.13f),"713721",bearing);
        for(int i=-5;i<=5;i++){
            float a=i*.285f;
            foreach(int sign in new[]{-1,1}){
                float offset=2.86f*Mathf.Sin(a),y=13.24f+2.22f*Mathf.Cos(a);
                string shade=i%2==0?"F7CE90":"E9B576";
                Trim(cap,offset,y,3.13f*sign,.88f,.95f,.76f,shade);
                Trim(cap,3.13f*sign,y,offset,.76f,.95f,.88f,shade);
            }
        }
        var cord=Box(new Vector3(x,14.87f,z),new Vector3(.21f,1.34f,.21f),"693121",cap);
        void Bell(float y,float r,float h,string paint){
            var part=Decor("Bell",Cylinder,new Vector3(x,y,z),new Vector3(r,h*.5f,r),paint);
            part.SetParent(cord.transform,true);
        }
        Bell(13.03f,2.37f,2.39f,"D48A22");Bell(14.26f,1.67f,.42f,"FFCB3B");
        Bell(12.14f,2.92f,.49f,"F4A618");Bell(11.79f,3.4f,.24f,"FFCB3B");
        Bell(11.48f,.52f,.42f,"77432A");
        var roof=Roof(x,16.08f,z,9.5f,5.71f,"354666",cap);
        Pennant(roof,21.79f,"B74627");
        foreach(int side in new[]{-1,1}){
            Trim(floor,side*3,8.12f,-4.63f,1.5f,4.11f,.18f,"B74627");
            Trim(floor,side*3,6.26f,-4.76f,1.54f,.28f,.17f,"FFCB3B");
            Trim(floor,side*3,8.07f,-4.81f,.65f,.73f,.19f,"FFCB3B");
        }
        for(int i=0;i<8;i++){
            float px=-34.5f+i*.84f;
            Prop("Stair",px,Canyon(px,-2),-2,1.1f,.56f,4.36f,"E9B576");
        }
        for(int i=0;i<4;i++){
            float px=-30+i*3.37f;
            Prop("Fence",px,4.89f,-7.47f,.28f,1.61f,.28f,"794427");
            Prop("Lantern",px,5.82f,-7.47f,.47f,.56f,.46f,"FFC54A");
            if(i<3)Prop("Railing",px+1.68f,5.15f,-7.47f,3.42f,.18f,.21f,"81543E");
        }
    }
    void HillPlatform(){
        // A winding stone track climbs towards the level wooden launcher.
        Vector3 Path(float t){
            float x=14.4f+11*t+3.4f*Mathf.Sin(t*5.97f);
            float z=-22+16.4f*t;
            return new Vector3(x,Canyon(x,z)+.39f,z);
        }
        for(int i=0;i<32;i++){
            float t=i/32f;
            Vector3 p=Path(t),q=Path(t+.03125f);
            var step=Decor("Stone stair",Cube,(p+q)*.5f,new Vector3(2.46f,.31f,(p-q).magnitude+.085f),i%3==0?"CF9861":"E9B576");
            step.rotation=Quaternion.LookRotation(q-p);
        }
        for(int i=-3;i<=3;i++)
            Decor("Firing platform",Cube,new Vector3(26,12.28f,-2+i*.87f),new Vector3(8.08f,.48f,.84f),i%2==0?"A5562A":"C57D39",true);
        foreach(int s in new[]{-1,1})foreach(int j in new[]{-1,1}){
            Prop("Platform bolt",26+s*3.69f,12.54f,-2+j*2.65f,.36f,.14f,.36f,"FFCB3B");
            Prop("Platform foot",26+s*3.61f,11.86f,-2+j*2.59f,.62f,1.32f,.66f,"77432A");
        }
        for(int i=0;i<3;i++){
            float x=22.26f+i*3.72f;
            Prop("Post",x,13.24f,.94f,.31f,1.79f,.34f,"77432A");
            Prop("Brass cap",x,14.14f,.94f,.42f,.23f,.42f,"F4A618");
        }
        Prop("Beam",26,13.71f,.94f,7.66f,.21f,.25f,"81543E");
        Prop("Pennon pole",30.57f,15.04f,1,.18f,6.64f,.19f,"77432A");
        for(int i=0;i<8;i++)
            Prop("Pennon",30.83f+.39f*i,17.66f+.14f*Mathf.Sin(i),1+.22f*Mathf.Sin(i),.43f,1.36f-i*.143f,.19f,i==1?"FFCB3B":"B74627");
    }
    void HillTarget(float x){
        goldPier=Box(new Vector3(x,7.65f,-2),new Vector3(2.21f,6.8f,2.63f),"F4A618");
        for(int i=0;i<6;i++)Trim(goldPier,0,4.66f+i*1.19f,0,2.43f,.12f,2.84f,"B96C13");
        foreach(int sign in new[]{-1,1})Trim(goldPier,0,7.65f+3*sign,0,2.77f,.69f,3.13f,"FFCB3B");
        Trim(goldPier,0,7.47f,-1.42f,1.83f,2.31f,.18f,"77432A");
        Trim(goldPier,0,7.47f,-1.56f,1.22f,1.71f,.17f,"FFD465");
        Trim(goldPier,0,7.47f,-1.65f,.61f,.79f,.13f,"FFF6A1");
        deck=Box(new Vector3(x,11.46f,-2),new Vector3(5.22f,.82f,5.07f),"81543E",goldPier);
        Trim(deck,0,11.88f,0,5.33f,.22f,5.21f,"F5D19A");
        for(int i=-1;i<=1;i++)foreach(int side in new[]{-1,1})
            Trim(deck,i*1.84f,12.32f,2.12f*side,1.06f,.77f,.83f,"F6D59F");
        goal=new Vector3(x,13.41f,-2);testSupport=new Vector3(x,7.5f,-2);
    }
    void Rock(float x,float y,float z,float w,float h,float d,int id){
        var rock=new GameObject("Limestone").transform;rock.SetParent(transform);
        rock.position=new Vector3(x,y,z);
        rock.localScale=new Vector3(w,h,d)*.56f;
        rock.rotation=Quaternion.Euler(id*7%19-9,id*19%50-25,id*11%20-10);
        rock.gameObject.AddComponent<MeshFilter>().sharedMesh=Roller.Granite(id);
        rock.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.Paint(id%3==0?"9F6B4A":id%3==1?"D69E6D":"BD865D");
    }
    Mesh hillMesh,hillGround;
}
}
