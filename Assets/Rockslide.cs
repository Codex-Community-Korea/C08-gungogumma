using System.Collections;
using UnityEngine;
using static UnityEngine.PrimitiveType;
namespace RuneSmash {
public partial class Diorama {
    internal readonly Roller[] rollers=new Roller[4];
    internal Block timber;
    internal bool rockHit;
    const float Grade=.32f, GateLane=-2.55f;
    float GradeY(float x)=>Mathf.Max(0,(10-x)*Grade);
    void Valley(){
        Decor("Valley floor",Cube,new Vector3(0,-.29f,0),new Vector3(Field,.56f,Field),"89A94E",true);
        Prop("River",0,.026f,-21,Field,.042f,6.7f,"2A93B2");
        for(int i=0;i<92;i++)
            Prop("Foam",-74+i*1.56f,.065f,-23+(i*7%17)*.26f,.63f+i%3*.37f,.026f,.13f,"85DBE0");
        // The dirt follows the same mesh as its collision surface. The four roll lines share
        // a constant grade, surrounded by uneven shoulders and distant grass.
        float Limit(float x)=>10.25f+1.04f*Mathf.Sin(x*.34f)+.67f*Mathf.Cos(x*.81f);
        float Hill(float x,float z){
            float rim=Mathf.Abs(z);
            float fade=Mathf.SmoothStep(1,0,Mathf.InverseLerp(9.9f,z<0?17.7f:26,rim));
            float peak=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-55,-28,x));
            float rough=Mathf.PerlinNoise(x*.21f+12,z*.27f+21);
            return .009f+(GradeY(x)+Mathf.Max(0,rim-9.9f)*rough*1.24f)*peak*fade
                *Mathf.SmoothStep(1,0,Mathf.InverseLerp(6,15,x));
        }
        var v=new System.Collections.Generic.List<Vector3>();
        var faces=new System.Collections.Generic.List<int>[5];
        for(int i=0;i<faces.Length;i++)faces[i]=new();
        Vector3 At(int x,int z)=>new Vector3(x,Hill(x,z),z);
        void Triangle(Vector3 a,Vector3 b,Vector3 c){
            var p=(a+b+c)/3;
            float n=Mathf.PerlinNoise(p.x*.17f+24,p.z*.35f+19);
            bool dirt=p.x>-26 && p.x<24 && Mathf.Abs(p.z)<Limit(p.x)+.9f*(n-.5f);
            int id=dirt?(n<.37f?1:n>.61f?2:0):n>.53f?3:4;
            faces[id].Add(v.Count);v.Add(a);faces[id].Add(v.Count);v.Add(b);faces[id].Add(v.Count);v.Add(c);
        }
        for(int x=-56;x<25;x++)for(int z=-18;z<27;z++){
            var a=At(x,z);var b=At(x+1,z);var c=At(x+1,z+1);var d=At(x,z+1);
            Triangle(a,d,c);Triangle(a,c,b);
        }
        var hillside=new GameObject("Rocky pass");hillside.transform.SetParent(transform);
        hillMesh=new Mesh{name="Ravine",subMeshCount=5};hillMesh.SetVertices(v);
        for(int i=0;i<faces.Length;i++)hillMesh.SetTriangles(faces[i],i);
        hillMesh.RecalculateNormals();hillMesh.RecalculateBounds();
        hillside.AddComponent<MeshFilter>().sharedMesh=hillMesh;
        hillside.AddComponent<MeshRenderer>().sharedMaterials=System.Array.ConvertAll(
            new[]{"D79752","D29151","DD9D57","92AE43","839E39"},Art.Paint);
        var ground=hillside.AddComponent<MeshCollider>();ground.sharedMesh=hillMesh;hillsideCollider=ground;

        var rng=new System.Random(379);
        float R(float min,float max)=>Mathf.Lerp(min,max,(float)rng.NextDouble());
        for(int i=0;i<107;i++){
            int side=i%2==0?1:-1;
            float x=R(-36,11),z=side*(Limit(x)+R(2.1f,5.8f));
            float y=Hill(x,z);
            float w=R(2.5f,7),h=R(1.4f,5.7f)*(side>0?1.68f:.67f);
            Rock(x,y-h*.18f,z,w,h,Mathf.Min(2*(Mathf.Abs(z)-10),R(3,7)),i);
            if(i%3!=0){
                float scale=R(.6f,1.55f);
                Prop("Thyme",x,y+h*.29f,z,scale*1.7f,scale,scale*1.85f,"53752A",Sphere);
                Prop("Thyme",x+.54f,y+h*.34f,z,scale,scale,scale,"91B93C",Sphere);
            }
        }
        for(int i=0;i<24;i++){
            float x=R(-37,-29),z=R(-13,14);
            Rock(x,Hill(x,z),z,R(4,7),R(4,10),R(3,7),i);
        }
        for(int i=0;i<130;i++){
            float x=R(-25,12),z=R(-9.8f,9.8f);
            float r=R(.07f,.36f);
            Rock(x,Hill(x,z),z,r*1.4f,r*.67f,r,i);
        }
        for(int i=0;i<75;i++){
            float x=R(-48,50);
            Rock(x,.14f,-17.84f+R(-.53f,.36f),R(1,3),R(.81f,1.61f),R(.87f,2),i);
        }
    }
    void Rockslide(){
        Valley();
        for(int i=0;i<4;i++){
            float z=(i-1.5f)*5.1f,x=-18.7f;
            var bar=Box(new Vector3(x,GradeY(x)+1.01f,z),new Vector3(1.07f,2.62f,5.02f),"D48A22");
            bar.name="Rune stop";bar.retainingStone=true;
            Trim(bar,0,GradeY(x)+2.31f,0,1.16f,.15f,5.08f,"FFD465");
            Trim(bar,0,GradeY(x)+.97f,0,1.12f,.12f,5.08f,"9E5416");
            // A visible rune on top marks the retaining stone. It is not a separate hit target.
            foreach(int sign in new[]{-1,1}){
                Trim(bar,0,GradeY(x)+1.58f,sign*1.27f,1.095f,1.36f,.07f,"AC5E13");
                Trim(bar,0,GradeY(x)+2.43f,sign*.54f,1.12f,.11f,.91f,"703695");
            }
            Trim(bar,0,GradeY(x)+2.53f,0,.97f,.16f,1.23f,"AD56EF");
            Trim(bar,0,GradeY(x)+2.65f,0,.47f,.13f,.57f,"FFF6A1");
            float bx=-22.06f;
            var stone=new GameObject("Rolling granite");stone.transform.SetParent(transform);
            stone.transform.position=new Vector3(bx,GradeY(bx)+2.37f,z);
            rollers[i]=stone.AddComponent<Roller>();
            rollers[i].Build(this,bar,2.22f,i+34);
            BankStones(rollers[i],i);
        }
        for(int i=0;i<10;i++){
            Tree(-26+i*5.74f,22+i%3*2.15f,1.4f+i%3*.31f,i%3);
            Tree(-26+i*5.74f,-25-i%2*2.07f,.94f+i%4*.31f,i%3);
        }
        for(int i=0;i<3;i++){
            TownHouse(10+i*7.36f,12+i%2*2,5.57f,5.7f+i*.57f,i==0?"384067":"B73D28",i==1);
            TownHouse(26,-10+i*7.1f,4.94f,4.7f+i*.51f,i==2?"374865":"C5472E",i==0);
        }
        for(int i=0;i<4;i++)Tree(-17+i*6,16,1.36f+i%2*.4f,i%3);
        Gatehouse();
    }
    void ClearRollPath(Collider rubble){
        foreach(var rock in rollers)if(rock)Physics.IgnoreCollision(rock.GetComponent<Collider>(),rubble);
    }
    void Gatehouse(){
        foreach(int side in new[]{-1,1}){
            float x=19+side*2.86f;
            var p=Box(new Vector3(x,2.49f,-3),new Vector3(2.14f,4.98f,5.18f),"EAC18B");
            for(int i=0;i<5;i++)Trim(p,0,.49f+i,-.02f,2.21f,.09f,5.22f,"B58860");
            Trim(p,0,3.87f,-2.66f,1.17f,1.76f,.09f,"AA301E");
            Trim(p,0,3.87f,-2.72f,.28f,.93f,.08f,"FFCC66");
            Trim(p,0,2.45f,-2.81f,.39f,.7f,.44f,"FFC54A");
            Trim(p,0,.32f,0,2.4f,.64f,5.33f,"9C765B");
            if(side==1){
                var slab=Box(new Vector3(19,5.31f,-3),new Vector3(8.67f,.66f,5.62f),"9B653E",p);
                var hall=Room(19,5.64f,-3,8.17f,5.18f,3.34f,slab,"Keep");
                var roof=Roof(19,8.98f,-3,8.93f,3.51f,"B33620",hall,true);
                for(int i=1;i<=6;i++)Trim(roof,0,8.98f+i*.5f,0,9.03f-i*.11f,.12f,9.06f-i*1.15f,"CD492F");
                for(int i=-4;i<=4;i++){
                    float a=i*.31f;
                    Trim(slab,1.68f*Mathf.Sin(a),3.26f+1.49f*Mathf.Cos(a),-2.72f,.55f,.59f,.51f,i%2==0?"F0C88E":"CD955D");
                }
            }
        }
    }
    void GateGoal(){
        timber=Box(new Vector3(13.1f,2.62f,GateLane),new Vector3(.94f,5.24f,1.37f),"914923");
        Trim(timber,0,.43f,0,1.18f,.86f,1.56f,"806055");
        foreach(int s in new[]{1,-1}){
            Trim(timber,0,2.64f,s*1.22f,.62f,5.21f,.57f,"965126");
            var brace=Trim(timber,0,2.65f,0,.27f,5.35f,.29f,"B56833");
            brace.SetParent(transform,true);brace.Rotate(s*25,0,0);brace.SetParent(timber.transform,true);
        }
        deck=Box(new Vector3(13.09f,5.56f,GateLane),new Vector3(4.07f,.64f,4.15f),"7A4326",timber);
        for(int k=-3;k<=3;k++)Trim(deck,0,5.94f,k*.59f,4.18f,.18f,.56f,k%2==0?"D1823D":"E0934D");
        foreach(int side in new[]{-1,1})Trim(deck,-1.84f,5.6f,side*1.89f,.53f,.82f,.54f,"625052");
        goal=new Vector3(13.09f,6.97f,GateLane);
        testSupport=rollers[1].stop.transform.position+Vector3.up*1.2f;
    }
    public void RollImpact(Block target,Vector3 point,float speed){
        if(target && !target.falling)StartCoroutine(RockCrush(target,point,speed));
    }
    IEnumerator RockCrush(Block target,Vector3 p,float speed){
        yield return null;
        if(!target || !target.gameObject.activeSelf || target.falling)yield break;
        if(target==timber){
            rockHit=true;
            for(int k=0;k<6;k++)StartCoroutine(Puff(p+Vector3.forward*(k-3)*.48f,4.1f+k*.55f,k*.46f-1.2f));
        }
        int id=target.wall;
        Shatter(target,p,Vector3.right*Mathf.Min(speed*.58f,7),4.5f);
        if(id>=0)Settle(id);
        Burst(p,"ECBE87",16);Sound(impactSound,.95f);
    }
}
}
