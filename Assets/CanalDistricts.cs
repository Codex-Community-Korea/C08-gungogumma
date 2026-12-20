using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    readonly Dictionary<string,Mesh> trimLibrary=new();
    void TrimKit(Transform root,string id,System.Action<Transform> fill){
        if(!trimLibrary.TryGetValue(id,out var mesh)){
            var t=Node(transform,"Tooling",default);
            fill(t); Batch(t);
            mesh=t.Find("Fittings").GetComponent<MeshFilter>().sharedMesh;
            trimLibrary.Add(id,mesh);Destroy(t.gameObject);
        }
        Make(root,mesh,default,default,"Fittings");
    }
    readonly List<(Block a,Block b,Block left,Block right)> spans=new();
    void Row(float x,float z,int count,int variant,bool shop=false,float floor=1.2f){
        const float width=5.38f;
        Block previous=null;
        for(int i=0;i<count;i++){
            float u=x+width*i;
            int style=(variant+i)%3;
            float h=shop?6.95f:6.4f+.42f*(variant%3);
            string c=shop?(style==1?Stone:"sEBBA77"):style==1?"bA96048":style==0?"bA25034":"b88503E";
            string tile=shop?(variant==1?"t844831":variant==0?"t445169":"tAB5B37"):variant%2==0?Slate:"t354051";
            var left=previous?previous:Board(V(u-width/2,floor+h/2,z),V(.32f,h,6.06f),c,"Party wall");
            var right=Board(V(u+width/2,floor+h/2,z),V(.32f,h,6.06f),c,"Party wall");
            previous=right;
            for(int s=-1;s<=1;s+=2){
                var facade=Board(V(u,floor+h/2,z+s*3),V(width-.32f,h,.31f),c,"Brick frontage",null,Q(0,s==-1?0:180,0));
                TrimKit(facade.transform,$"front{style}/{shop}/{h}",t=>{
                    for(int k=-1;k<=1;k++)for(int l=0;l<2;l++){
                        bool door=l==0&&k==style-1;
                        float y=door?1.34f-h*.5f:h*(l*.46f-.21f);
                        float w=door?1.27f:.97f,high=door?2.73f:1.79f;
                        Bar(t,V(k*1.52f,y,-.212f),V(w+.18f,high+.21f,.19f),Stone,default,0);
                        Bar(t,V(k*1.52f,y,-.332f),V(w,high,.12f),Iron,default,0);
                        Bar(t,V(k*1.52f,y+(door?.89f:0),-.401f),V(w-.14f,door?.53f:1.55f,.033f),
                            door||((style+k+l+3)%3==0)?Lit:"i958269",default,0);
                        if(!door){
                            Bar(t,V(k*1.52f,y,-.444f),V(.062f,1.6f,.05f),Iron,default,0);
                            Bar(t,V(k*1.52f,y+.22f,-.444f),V(.92f,.07f,.05f),Iron,default,0);
                        }
                        Bar(t,V(k*1.52f,y-high*.5f,-.32f),V(w+.45f,.15f,.52f),Stone,default,0);
                    }
                    for(int j=0;j<2;j++)Bar(t,V(0,h*.5f*j-.11f,-.22f),V(5.17f,.18f,.29f),Stone,default,0);
                    if(shop)for(int k=-5;k<=5;k++)Bar(t,V(.447f*k,-.13f,-1.11f),V(.444f,.16f,1.87f),k%2==0?"rFFF2BF":style==0?Carmine:Patina,Q(-17,0,0),0);
                });
            }
            var mid=Board(V(u,floor+h*.49f,z),V(5,.23f,5.64f),Elm,"Floor",right);
            TrimKit(mid.transform,"interior",t=>{
                for(int k=0;k<8;k++)Bar(t,V(-1.69f,-.38f*k,-1.22f+.36f*k),V(1.23f,.22f,.38f),DarkOak,default,0);
                Bar(t,V(1.61f,1.21f,1.76f),V(1.38f,2.42f,.56f),DarkOak,default,0);
                for(int k=0;k<3;k++)Bar(t,V(1.62f,.57f+k*.61f,1.46f),V(1.24f,.37f,.09f),k==1?Brick:Brass,default,0);
            });
            Block earlier=null;
            for(int s=-1;s<=1;s+=2){
                var roof=Board(V(u,floor+h+.83f,z+1.61f*s),V(5.35f,.29f,3.83f),tile,"Slate pitch",null,Q(s*29,0,0));
                if(s<0)earlier=roof;else spans.Add((left,right,earlier,roof));
                TrimKit(roof.transform,$"slate{style}/{s}/{tile}/{shop}",t=>{
                    for(int k=0;k<6;k++)Bar(t,V(0,.162f,-1.58f+.62f*k),V(5.36f,.045f,.092f),tile,default,0);
                    Bar(t,V(0,.064f,s*1.85f),V(5.38f,.28f,.19f),DarkOak,default,0);
                    if(s<0&&style!=2)Dormer(t,s,style,tile);
                    if(s==1){
                        Bar(t,V(0,.15f,-1.84f),V(5.4f,.21f,.29f),shop?Brick:Granite,default,.085f);
                        Bar(t,V(1.74f,1.04f,-.52f),V(.78f,2.28f,.83f),Brick,Q(-29,0,0),0);
                        Bar(t,V(1.74f,2.01f,-1.04f),V(1,.28f,1),Stone,Q(-29,0,0),0);
                    }
                });
            }
        }
    }
    void CheckSpans(Block broken){
        foreach(var r in spans){
            if(broken!=r.a&&broken!=r.b)continue;
            if(r.a&&!r.a.falling&&r.a!=broken || r.b&&!r.b.falling&&r.b!=broken)continue;
            CityFall(r.left,Vector3.left);CityFall(r.right,Vector3.right);
        }
    }
    void Sapling(float x,float z,int n,float size=1){
        var trunk=Member(Turned(.24f,.14f,2.38f,DarkOak,8),V(x,2.39f,z),"Tree trunk");
        var leaf=Member(Globe(1.11f*size,n%2==0?Pine:"p788733",10,.09f),V(x,3.85f,z),"Crown",default,trunk,true);
        TrimKit(leaf.transform,"leaf"+n%5,t=>{
            for(int j=0;j<7;j++){
                string c=j%3==0?"p94A63E":j%3==1?"p5C762A":"p779234";
                Make(t,Globe(.76f,c,8,.14f),Rad(j*61+n*27,.89f)+Vector3.up*(j%2-.23f));
            }
        });
    }
    void Lamp(float x,float z,float floor=1.2f){
        var post=Member(Turned(.125f,.083f,3.35f,Iron,8),V(x,floor+1.675f,z),"Gaslight");
        TrimKit(post.transform,"lamp",t=>{
            Rod(t,V(0,-1.28f,0),.235f,.74f,Iron,default,8);
            Rod(t,V(0,1.58f,0),.29f,.15f,Brass,default,8);
            Make(t,Turned(.225f,.31f,.59f,Lit,6),V(0,1.94f,0));
            Make(t,Turned(.43f,.02f,.38f,Iron,8),V(0,2.44f,0));
        });
    }
    void ClockSquare(){
        var hall=Board(V(-23,5.18f,22),V(17,7.96f,7.5f),"sDDB379","Town hall");
        for(int j=-4;j<=4;j++){
            float x=j*1.87f;
            for(int s=-1;s<=1;s+=2){
                MillWindow(hall.transform,x,0,3.82f*s,1.28f,5.36f);
                Rod(hall.transform,V(x+.79f,0,s*4.1f),.24f,7.9f,Stone,default,10);
            }
        }
        Batch(hall.transform);
        for(int s=-1;s<=1;s+=2)Board(V(-23,10.15f,22+s*2.09f),V(17.7f,.47f,4.84f),"tAC4832","Ridge",hall,Q(s*27,0,0));
        clockBody=Board(V(-23,11.1f,15.72f),V(4.56f,19.8f,4.64f),"sEDD6A0","Belfry");
        for(int i=0;i<4;i++){
            var q=Q(0,i*90,0);
            var p=Rad(90*i,2.39f)+Vector3.up*6.5f;
            Rod(clockBody.transform,p,1.79f,.29f,Brass,q*Q(90,0,0),32);
            Rod(clockBody.transform,p+Rad(i*90,.19f),1.48f,.14f,"lFFE6A6",q*Q(90,0,0),32);
            for(int k=0;k<12;k++)Bar(clockBody.transform,p+q*Q(0,0,k*30)*V(0,1.27f,-.289f),V(.077f,.24f,.08f),Iron,q*Q(0,0,k*30),0);
            var hand=Node(clockBody.transform,"Hands",p+Rad(i*90,.36f),q);
            Bar(hand,V(0,.46f,0),V(.14f,1.05f,.14f),Iron);
            Beam(hand,default,V(.61f,-.29f,0),.15f,.12f,Iron);
            if(i==0)clockHand=hand;
            if(i<2)MillWindow(clockBody.transform,0,-1.45f,i%2==0?2.39f:-2.39f,1.73f,4.6f);
        }
        for(int j=0;j<4;j++)Bar(clockBody.transform,V(0,-7+5.44f*j,0),V(5.12f,.52f,5.12f),Stone);
        bellLoad=Member(Turned(1.25f,.48f,1.83f,Brass,20),V(-23,21.96f,15.72f),"Clock bell",default,clockBody);
        Rod(bellLoad.transform,V(0,-.79f,0),1.34f,.19f,Bronze);
        var roof=Member(Turned(2.76f,2.53f,.48f,Patina,24),V(-23,23.04f,15.72f),"Copper cupola",default,clockBody);
        CrownDome(roof.transform,2.56f,2.34f,Patina);
        for(int k=0;k<8;k++){
            Rod(roof.transform,Rad(45*k,1.91f)-Vector3.up, .22f,2.08f,Stone);
            Rod(roof.transform,Rad(45*k,1.91f)-Vector3.up*1.87f,.37f,.27f,Brass,default,10);
        }
        Batch(roof.transform);
        var drum=Member(Turned(5.35f,5.35f,6.6f,Stone,16),V(-38,4.5f,-9),"Rotunda");
        for(int i=0;i<12;i++){
            var p=Rad(i*30,5.25f)+V(-38,7.9f,-9);
            Rod(drum.transform,p-drum.transform.position-Vector3.up*3.2f,.31f,6.75f,Stone);
            var petal=Board(p-Rad(i*30,2.16f)+Vector3.up*1.62f,V(2.27f,.33f,6.07f),Patina,"Cupola panel",drum,Q(-33,i*30,0));
            Bar(petal.transform,V(1.05f,.21f,0),V(.11f,.14f,6.12f),Brass);
        }
        Member(Turned(1.4f,.29f,2.45f,Patina),V(-38,12.29f,-9),"Lantern",default,drum);
        for(int j=0;j<6;j++){
            float x=-34+j*4.3f;
            var stall=Board(V(x,2,4),V(3.29f,1.6f,2.6f),Elm,"Stall");
            for(int s=-1;s<=1;s+=2)Rod(stall.transform,V(s*1.37f,1.5f,0),.11f,3,Iron);
            for(int k=-4;k<=4;k++)Bar(stall.transform,V(.43f*k,3,0),V(.43f,.2f,3.58f),k%2==0?Carmine:"rFFF4C8",Q(-14,0,0),0);
            Batch(stall.transform);
        }
    }
    void Garden(){
        var pool=Rod(transform,V(-77,1.21f,-29),5.8f,.1f,Water,default,36);
        pool.gameObject.layer=4;pool.gameObject.AddComponent<BoxCollider>().isTrigger=true;
        for(int i=0;i<18;i++)Board(V(-77,1.37f,-29)+Rad(i*20,5.88f),V(2,.42f,.49f),Stone,"Pond edge",null,Q(0,i*20,0));
        var baseP=V(-65,1.3f,-18);
        Rod(transform,baseP,4.55f,.37f,Stone);
        var posts=new List<Block>();
        for(int k=0;k<8;k++)posts.Add(Member(Turned(.23f,.19f,4.3f,Elm,8),baseP+Rad(45*k,3.2f)+Vector3.up*2.27f,"Gazebo"));
        var cap=Member(Turned(4.8f,.49f,2.9f,Patina,8),baseP+Vector3.up*5.83f,"Pavilion roof");
        spans.Add((posts[0],posts[1],cap,null));
        Block firstGate=null;
        var head=Board(V(-58,7.65f,-43),V(6.2f,1.09f,3.88f),Stone,"Gate header");
        for(int i=-5;i<=5;i++){
            var rot=Q(0,0,15*i);
            Bar(head.transform,V(0,-3.5f,0)+rot*Vector3.up*3.06f,V(.86f,.84f,3.13f),i==0?Brass:Stone,rot);
        }
        Star(head.transform,V(0,.1f,-2.01f),.82f,Quaternion.identity);Batch(head.transform);
        for(int s=-1;s<=1;s+=2){
            var gate=Board(V(-58+s*5,5,-43),V(4.08f,7.61f,4.32f),Stone,"Gate pier");
            if(!firstGate)firstGate=gate;else spans.Add((firstGate,gate,head,null));
            var dome=Member(Turned(2.44f,2.4f,.48f,Stone,20),V(-58+s*5,8.96f,-43),"Gate dome",default,gate);
            CrownDome(dome.transform,2.33f,3.01f,Slate);Batch(dome.transform);
            for(int k=-1;k<=1;k+=2)Rod(gate.transform,V(k*1.82f,0,-2.19f),.33f,7.66f,Stone,default,8);
            for(int j=0;j<4;j++)Bar(gate.transform,V(0,-3.41f+j*2.26f,0),V(4.47f,.26f,4.69f),Granite);
            Batch(gate.transform);
            MillWindow(gate.transform,0,.84f,-2.23f,1.58f,3.7f);
            for(int j=0;j<5;j++)Board(V(-58+s*(9.6f+4.3f*j),2.3f,-43),V(4.25f,2.2f,.48f),Stone,"Garden wall");
        }

        for(int i=0;i<14;i++){
            var p=V(-65,0,-18)+Rad(360*i/14f,9.6f);
            Sapling(p.x,p.z,i);
            var fence=Board(V(-86,1.97f,-7-2.51f*i),V(.28f,1.54f,2.42f),DarkOak,"Pickets");
            Bar(fence.transform,V(0,.74f,0),V(.44f,.15f,2.49f),Elm);
        }
    }
    readonly List<(Block pier,Block span,Vector3 axis)> bridges=new();
    void Viaduct(float x,float z,int n){
        float w=n==2?2.4f:4.24f;
        for(int s=-1;s<=1;s+=2){
            var pier=Board(V(x+s*4.85f,.73f,z),V(1.54f,3.11f,w+.18f),Granite,"Abutment");
            var half=Board(V(x+3.2f*s,2.63f,z),V(6.39f,.63f,w),n==2?Elm:Stone,"Bridge span",null,Q(0,0,-s*9));
            bridges.Add((pier,half,V(x,3.12f,z)));
            foreach(int side in new[]{-1,1}){
                for(int i=0;i<8;i++){
                    float u=s*(i*.81f-2.81f);
                    Bar(half.transform,V(u,.82f,side*w*.47f),V(.14f,1.08f,.14f),Iron,default,0);
                    Bar(half.transform,V(u,-.47f-.022f*i*i,side*w*.45f),V(.8f,.49f,.44f),n==2?Elm:Stone,Q(0,0,-s*4*i));
                }
                Bar(half.transform,V(0,1.31f,side*w*.47f),V(6.42f,.15f,.15f),Brass);
            }
            Batch(half.transform);
            if(n==0)Lamp(x+5.89f*s,z-1.77f,2.46f);
        }
    }
    void Sag(Block pier){
        foreach(var b in bridges)if(b.pier==pier&&b.span&&!b.span.falling){
            CityFall(b.span,Vector3.down);
            var hinge=b.span.gameObject.AddComponent<HingeJoint>();hinge.axis=Vector3.forward;
            hinge.anchor=b.span.transform.InverseTransformPoint(b.axis);
            Destroy(hinge,.77f);
        }
    }
    float RailZ(float x)=>-45+4*Sin((x+10)*.043f);
    internal Vector3 WheelPoint(float x)=>V(x,2.69f,RailZ(x));
    Quaternion RailRot(float x)=>Q(0,-Atan(.172f*Cos((x+10)*.043f))*Rad2Deg,0);
    readonly List<Block> ferry=new();
    float trainX=14,runSign=1,dwell;
    void Railway(){
        for(int i=0;i<29;i++){
            float x=-44+i*4;
            var line=Board(V(x,1.43f,RailZ(x)),V(4.04f,.34f,2.78f),DarkOak,"Sleepers",null,RailRot(x));
            rails.Add(line);
            TrimKit(line.transform,"rails",t=>{
                for(int k=0;k<7;k++)Bar(t,V(k*.57f-1.75f,.22f,0),V(.21f,.13f,2.94f),Elm,default,0);
                for(int s=-1;s<=1;s+=2)Bar(t,V(0,.36f,.89f*s),V(4.05f,.21f,.14f),Iron,default,0);
            });
        }
        for(int j=0;j<4;j++){
            var b=Board(WheelPoint(trainX-j*5),V(4.65f,1.33f,2.65f),j==0?Iron:Brick,j==0?"Engine":"Freight");
            cars.Add(b);
            for(int s=-1;s<=1;s+=2){
                for(int k=-1;k<=1;k++)Rod(b.transform,V(k*1.31f,-.41f,1.29f*s),.55f,.23f,Iron,Q(90,0,0),12);
                Bar(b.transform,V(2.31f*s,-.32f,0),V(.48f,.28f,.42f),Iron);
                Bar(b.transform,V(0,.28f,1.34f*s),V(4.4f,.12f,.07f),Brass);
            }
            if(j==0){
                Rod(b.transform,V(.56f,1,0),.98f,3.42f,"i324641",Q(0,0,90));
                Bar(b.transform,V(-1.39f,1.53f,0),V(1.67f,2.2f,2.63f),Brick);
                Rod(b.transform,V(1.48f,2.19f,0),.41f,1.58f,Iron);
                Rod(b.transform,V(1.48f,2.96f,0),.56f,.31f,Brass);
                for(int s=-1;s<=1;s+=2)Bar(b.transform,V(-1.41f,1.82f,s*1.34f),V(.91f,.99f,.18f),Lit);
            }else for(int k=-1;k<=1;k++)Bar(b.transform,V(k*1.38f,.83f,0),V(1.28f,.76f,2.41f),Elm);
            Batch(b.transform);
        }
        Row(-38,-34,3,0,true);
        for(int i=0;i<5;i++){
            var b=Board(V(-42+i*4,3.7f,-38.2f),V(.31f,5,.35f),Iron,"Platform post");
            Board(V(-42+i*4,6.36f,-38.2f),V(3.98f,.29f,4.8f),Patina,"Station canopy",b);
        }
        Row(24,-32,3,2);
    }
    void Boats(){
        for(int i=0;i<3;i++){
            var p=i==0?V(54,.74f,-24):i==1?V(68,.71f,-10):V(20,.65f,-5);
            var shiplet=Board(p,V(i==0?12:8,1.42f,3.4f),"i452F26",i==0?"Sailboat":"Boat");
            ferry.Add(shiplet);var t=shiplet.transform;
            Prows(t,i==0?6:4,1.7f,.72f);
            Bar(t,V(0,.74f,0),V(i==0?12:8,.11f,3.25f),Elm);
            if(i==0){
                for(int s=-1;s<=1;s+=2){
                    Rod(t,V(2.27f*s,4.21f,0),.123f,8.84f,Elm);
                    Beam(t,V(2.27f*s,8.32f,0),V(7.84f*s,.89f,0),.063f,.069f,DarkOak);
                    Beam(t,V(2.27f*s,1.4f,0),V(2.27f*s+3.96f,1.4f,0),.11f,.11f,Elm);
                    Bar(t,V(2.27f*s+.7f,8.27f,0),V(1.44f,.61f,.08f),Carmine);
                    var sail=Shape("canvas"+s,"rFFE7BD",f=>{
                        var a=V(s*2.27f,8,0);var b=V(s*2.27f,1.42f,.15f);var c=V(s*2.27f+3.93f,1.42f,0);
                        f.Face(a,b,c,a,Vector3.forward);f.Face(a,c,b,a,Vector3.back);
                    });
                    Make(t,sail,default);
                }
            }else if(i==1){
                Bar(t,V(.55f,1.62f,0),V(3.55f,1.89f,2.65f),Stone);
                Rod(t,V(.72f,3.07f,0),.4f,1.56f,Iron);
            }else for(int j=-2;j<=2;j++)Bar(t,V(1.41f*j,1.33f,0),V(1.31f,1.29f,2.94f),Elm);
            Batch(t);
        }
    }
    partial void RailMotion(){
        if(clockBody&&!clockBody.falling&&clockHand)clockHand.Rotate(0,0,-Time.deltaTime*11);
        if(Time.time>dwell){
            trainX+=runSign*Time.deltaTime*6;
            if(trainX>66||trainX< -26){trainX=Clamp(trainX,-26,66);runSign*=-1;dwell=Time.time+1.1f;}
        }
        for(int j=0;j<cars.Count;j++){
            var car=cars[j];if(!car||car.falling)continue;
            float x=trainX-5*j;
            bool derail=false;
            for(int sign=-1;sign<=1;sign+=2){
                int index=Clamp(RoundToInt((x+sign*1.31f+44)/4),0,rails.Count-1);
                if(!rails[index]||rails[index].falling)derail=true;
            }
            if(derail){CityFall(car,RailRot(x)*V(6*runSign,.96f,1.7f));car.body.angularVelocity=V(1.6f,1.2f,0);}
            else car.transform.SetPositionAndRotation(WheelPoint(x),RailRot(x));
        }
        for(int i=1;i<ferry.Count;i++){
            var boat=ferry[i];if(!boat||boat.falling)continue;
            float t=Time.time-canalStart;
            float x=i==1?67+10*Sin(t*.31f):23+9*Sin(t*.26f);
            var p=V(x,.71f+.11f*Sin(t*1.61f),i==1?-10:-5);
            if(i==2 && Physics.Raycast(p,Vector3.left,out var hit,4.21f,1) && hit.collider.TryGetComponent<Block>(out var b)&&b.falling)
                CityFall(boat,Vector3.right);
            else boat.transform.position=p;
        }
    }
    partial void CityDistricts(){
        for(int row=0;row<4;row++)for(int col=0;col<3;col++)
            Row(-81+17.65f*col,1.7f+12.92f*row,3,row+col);
        Row(-29,37,3,2,true);
        Row(-9,13,3,1,true);
        Row(-27,-10,3,2,true);
        Row(-24,-22,2,1,true);
        Row(11,-28,2,2,true);
        Row(67,18,3,2,true,1.5f);
        ClockSquare();Garden();Railway();Boats();Boulevards();QuayLife();
        Viaduct(24,20,0);Viaduct(8,-5,1);Viaduct(-4,-35,2);
        for(int i=0;i<14;i++){
            Sapling(-87,-2+i*3.56f,i);
            Sapling(-81+i*4.11f,47,i);
            if(i%2==0)Lamp(-46,1+i*3.21f);
            Sapling(-41+i*1.81f,-29+i*2.09f,i,.71f);
        }
        for(int i=0;i<8;i++){
            Lamp(-39+i*5.41f,-2);Lamp(33+i*7.36f,13,1.53f);
            Lamp(-14,-36+i*4.38f);
            Sapling(81,14+i*4.41f,i);
        }
        for(int j=0;j<9;j++){
            float x=-36+4.6f*j;
            Board(V(x,1.25f,-4),V(4.52f,.086f,3.14f),"sD8C7AA","Pavement");
        }
    }
}
}
