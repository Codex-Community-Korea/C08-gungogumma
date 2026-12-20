using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    internal Block stack,clockBody,ship,craneFoot,cargo,hook;
    internal readonly List<Block> bays=new();
    internal readonly List<Block> cars=new(),rails=new();
    internal int roofHits,shipHits;
    readonly Dictionary<Block,Block> rigging=new();
    readonly Queue<(Block b,Vector3 at,Vector3 velocity)> collisions=new();
    readonly List<Block> driftwood=new();
    Transform clockHand;
    Block bellLoad;
    float canalStart;
    void BuildCanal(){
        canalStart=Time.time;
        var plate=Node(transform,"Walnut & brass",default);
        Bar(plate,V(0,-5,0),V(1200,2,1200),"w562F21");
        Bar(plate,V(0,-2,0),V(185,3,105),"w8C4924",default,1.22f);
        for(int s=-1;s<=1;s+=2){
            Bar(plate,V(0,-.25f,s*51.07f),V(184,2.6f,2.39f),"wAD5828",default,.61f);
            Bar(plate,V(91.12f*s,-.25f,0),V(2.41f,2.6f,102),"wAD5828",default,.61f);
            Bar(plate,V(0,.96f,s*50.33f),V(182,.14f,.16f),Brass);
            Bar(plate,V(90.23f*s,.96f,0),V(.14f,.14f,100),Brass);
        }
        var sea=Bar(plate,V(0,-.32f,0),V(180,.64f,100),Water);
        sea.gameObject.layer=4;Solid(sea).isTrigger=true;
        var bed=Bar(plate,V(0,-3,0),V(180,.35f,100),Granite);Solid(bed);
        if(level==RoyalId){Batch(plate);return;}
        float[] z={-50,-40,-35,-25,-16,-5,1,6,11,15,20,26,32,41,50};
        float[] mid={-4,-4,-4,-2,1,8,15,20,23,24.7f,24,19,10,-3,-15};
        float[] coast={78,74,63,47,26,14,21,26,29,30,30,25,16,3,-9};
        for(int i=1;i<z.Length;i++){
            float a=z[i-1],b=z[i];
            void Land(float x0,float x1,float x2,float x3,float y){
                var m=Shape($"quay{x0}/{x1}/{a}/{b}","sBFA987",f=>{
                    Vector3 p=V(x0,y,a),q=V(x1,y,b),r=V(x2,y,b),s=V(x3,y,a);
                    f.Face(p,q,r,s,Vector3.up);
                    foreach(var pair in new[]{(p,q),(q,r),(r,s),(s,p)}){
                        Vector3 l=pair.Item1,h=pair.Item2;
                        f.Face(l,h,h-Vector3.up*4,l-Vector3.up*4,Vector3.Cross(Vector3.up,h-l));
                    }
                });
                var bank=Make(plate,m,default);bank.gameObject.AddComponent<MeshCollider>().sharedMesh=m;
            }
            Land(-90,-90,mid[i]-5.6f,mid[i-1]-5.6f,1.2f);
            if(i==1)Land(-9.6f,-9.6f,1.6f,1.6f,1.2f);
            if(i<=5)Land(mid[i-1]+5.6f,mid[i]+5.6f,coast[i],coast[i-1],1.2f);
            if(i>=9)Land(coast[i-1],coast[i],90,90,1.5f);
            foreach(int s in new[]{-1,1}){
                if(s==1&&i>5&&i<9)continue;
                Vector3 p=V(mid[i-1]+s*5.6f,1.26f,a),q=V(mid[i]+s*5.6f,1.26f,b);
                Beam(plate,p,q,.39f,.52f,Stone);
                for(int k=0;k<3;k++)Rod(plate,Vector3.Lerp(p,q,k/3f),.135f,1.3f,Iron,default,8);
            }
        }
        for(int i=0;i<26;i++)Bar(plate,V(30+i*2.35f,.82f,11),V(2.29f,1.5f,.76f),Granite);
        Batch(plate);
        Factory();
        HarborWorks();
        CityDistricts();
    }
    Block Stack(float x,float z,float height,float radius){
        var b=Member(Turned(radius,radius*.72f,height,Brick,16),V(x,1.5f+height/2,z),"Kiln chimney");
        for(int i=0;i<=7;i++){
            float r=radius*(1-i*.04f);
            Rod(b.transform,V(0,(height-.54f)*(i/7f-.5f),0),r+.08f,i==7?.48f:.17f,i==7?Granite:Iron);
        }
        Rod(b.transform,V(0,height/2+.01f,0),radius*.58f,.05f,"i16141B");
        SmokeTrail(b,Vector3.up*height/2,.78f);
        return b;
    }
    void Factory(){
        stack=Stack(43,29,26.5f,1.29f);
        Stack(74,36,21,1.15f);Stack(38,40,15,.96f);
        for(int i=0;i<5;i++){
            float x=50+i*3.62f;
            var roof=Board(V(x,11,33),V(4.09f,.58f,15),Slate,"Sawtooth "+i,null,Q(0,0,27));
            bays.Add(roof);
            var t=roof.transform;
            for(int k=-4;k<=4;k++)Bar(t,V(0,.315f,k*1.72f),V(4.1f,.08f,.08f),Iron,default,0);
            Bar(t,V(1.29f,-1.09f,0),V(.16f,1.79f,14.96f),"i719BA0",Q(0,0,-27));
            Batch(t);
            for(int s=-1;s<=1;s+=2){
                var pier=Board(V(x,5.7f,33+s*7.17f),V(3.56f,8.4f,.61f),Brick,"Kiln wall");
                // The brick gable follows its wall if the sawtooth panel folds.
                var gable=Shape("kiln gable",Brick,f=>{
                    Vector3 a=V(-1.79f,4.15f,-.28f),b=V(1.79f,4.15f,-.28f),c=V(1.79f,5.96f,-.28f);
                    var d=Vector3.forward*.56f;
                    f.Face(a,b,c,a,Vector3.back);f.Face(a+d,b+d,c+d,a+d,Vector3.forward);
                    f.Face(a,b,b+d,a+d,Vector3.down);f.Face(b,c,c+d,b+d,Vector3.right);
                    f.Face(c,a,a+d,c+d,Vector3.up);
                });
                Make(pier.transform,gable,default);
                MillWindow(pier.transform,0,.82f,s*.36f,2.57f,5.8f);
                for(int k=-4;k<=4;k++){
                    var rot=Q(0,0,k*19);
                    Bar(pier.transform,V(0,2.94f,s*.61f)+rot*Vector3.up*1.33f,V(.45f,.31f,.38f),k==0?Stone:"bDB8653",rot);
                }
                Bar(pier.transform,V(0,-3.79f,0),V(3.62f,.73f,1.21f),Granite);
                Bar(pier.transform,V(-1.68f,0,0),V(.37f,8.5f,.96f),Brick);
                Batch(pier.transform);
            }
            var boiler=Member(Turned(1.18f,1.18f,4.9f,"iAA582A"),V(x,4,30),"Copper boiler");
            Rod(boiler.transform,V(0,2.28f,0),1.27f,.22f,Brass);
            Rod(boiler.transform,V(0,2.9f,1.45f),.31f,3.5f,Patina,Q(90,0,0));
        }
        for(int j=0;j<5;j++){
            for(int s=-1;s<=1;s+=2){
                var side=Board(V(57.27f+s*8.91f,5.77f,27.51f+2.74f*j),V(2.73f,8.54f,.5f),Brick,"Kiln flank",null,Q(0,-s*90,0));
                MillWindow(side.transform,0,.45f,-.33f,1.93f,4.82f);Batch(side.transform);
            }
        }
        for(int j=0;j<2;j++){
            float x=32+j*48;
            float z=j==0?42:30;
            var barn=Board(V(x,4.7f,z),V(8,6.4f,10),Brick,"Warehouse");
            MillWindow(barn.transform,0,0,-5.1f,4.1f,4.7f);
            for(int s=-1;s<=1;s+=2)Board(V(x+s*2.1f,8.94f,z),V(4.8f,.45f,10.9f),Slate,"Warehouse roof",barn,Q(0,0,-24*s));
        }
    }
    void MillWindow(Transform t,float x,float y,float z,float w,float h){
        float s=Sign(z);
        Bar(t,V(x,y,z),V(w,h,.12f),"i383846",default,0);
        for(int i=-1;i<=1;i++)for(int j=-2;j<=2;j++)
            Bar(t,V(x+i*w*.316f,y+j*h*.193f,z+.086f*s),V(w*.273f,h*.162f,.052f),j==-2?Lit:"i84786B",default,0);
        Bar(t,V(x,y-.53f*h,z+.1f*s),V(w+.41f,.25f,.52f),Stone);
    }
    void HarborWorks(){
        for(int j=0;j<2;j++){
            float x=43+j*28;
            var foot=Board(V(x,4.8f,11.89f),V(1.55f,6.6f,1.38f),Iron,"Crane foot");
            var arm=Board(V(x,9.15f,8.28f),V(.72f,.74f,9.1f),Iron,"Derrick",foot,Q(16,0,0));
            Beam(arm.transform,V(0,0,-4.21f),V(0,2.22f,3.72f),.18f,.19f,Brass);
            Rod(arm.transform,V(0,0,-4.32f),.56f,.91f,Brass,Q(0,0,90));
            Rod(foot.transform,V(0,-3.04f,0),1.7f,.73f,Granite);
            Rod(foot.transform,V(0,3.29f,0),1.34f,.68f,Brass);
            var rope=Board(V(x,8.11f,4.08f),V(.18f,4.44f,.18f),DarkOak,"Cargo rope",arm);
            var load=Board(V(x,5.1f,4.08f),V(2.21f,1.69f,2.12f),Elm,"Crate");
            load.mass=12;
            for(int k=-1;k<=1;k+=2)Bar(load.transform,V(k*.69f,0,0),V(.17f,1.78f,2.23f),Iron);
            rigging[arm]=load;rigging[rope]=load;rigging[foot]=load;
            if(j==0){cargo=load;craneFoot=foot;hook=rope;}
        }
        ship=Board(V(49,1.09f,4.08f),V(20,2.17f,5.5f),"i262939","Steamship deck");
        var t=ship.transform;
        Prows(t,10,2.75f,1.09f);
        Rod(t,V(-2.2f,4.31f,0),.13f,6.75f,Elm);
        Beam(t,V(-2.2f,7.66f,0),V(-12.79f,1.27f,0),.071f,.086f,DarkOak);
        Beam(t,V(-2.2f,7.66f,0),V(11.96f,1.21f,0),.071f,.086f,DarkOak);
        Bar(t,V(0,-.67f,0),V(20.14f,.31f,5.61f),Brick);
        Bar(t,V(0,1.08f,0),V(20.1f,.22f,5.57f),Elm);
        for(int s=-1;s<=1;s+=2){
            for(int k=-9;k<=9;k++)Rod(t,V(k,.39f,s*2.78f),.16f,.086f,Lit,Q(90,0,0),10);
            Bar(t,V(0,1.69f,s*2.68f),V(19.8f,.11f,.11f),Brass);
        }
        Batch(t);
        var cabin=Board(V(52,3.41f,4.08f),V(7.67f,2.4f,4.65f),Stone,"Pilot house",ship);
        for(int s=-1;s<=1;s+=2)for(int k=-3;k<=3;k++)Bar(cabin.transform,V(k,0,2.36f*s),V(.71f,1.37f,.1f),Iron,default,0);
        var funnel=Member(Turned(.72f,.72f,3.11f,Iron),V(52,6.16f,4.08f),"Funnel",default,cabin);
        Rod(funnel.transform,V(0,.81f,0),.74f,.59f,Brick);
        SmokeTrail(funnel,Vector3.up*1.58f,.55f);
    }
    void CityFall(Block b,Vector3 velocity){
        if(!b||b.falling||!b.gameObject.activeSelf)return;
        b.Fall(velocity*b.mass,b.GetComponent<Collider>().bounds.center);
        Track(b);SupportLost(b,velocity);
    }
    void SupportLost(Block b,Vector3 velocity){
        if(!FreePlay)return;
        CheckSpans(b);Sag(b);
        if(rigging.TryGetValue(b,out var load))CityFall(load,Vector3.down*1.3f);
        if(b==clockBody&&bellLoad)CityFall(bellLoad,velocity);
        foreach(var child in blocks)if(child&&child.support==b)CityFall(child,velocity*.51f);
    }
    void Track(Block b){
        if(b.contactListener!=null)return;
        driftwood.Add(b);
        b.contactListener=(target,at,v)=>{if(target&&!target.falling&&v.sqrMagnitude>6.25f)collisions.Enqueue((target,at,v));};
    }
    internal void TipStack(Block b,Vector3 d,Vector3? pivot=null){
        if(!b||b.falling)return;
        d=Vector3.ProjectOnPlane(d,Vector3.up).normalized;
        if(d.sqrMagnitude<.5f)d=Vector3.right;
        var axis=Vector3.Cross(Vector3.up,d);
        var col=b.GetComponent<Collider>();
        b.mass=68;b.Fall(default,col.bounds.center);Track(b);
        var pin=b.gameObject.AddComponent<HingeJoint>();pin.autoConfigureConnectedAnchor=false;
        var at=pivot??(col.bounds.center-Vector3.up*(col.bounds.extents.y-.09f));
        pin.axis=b.transform.InverseTransformDirection(axis);
        pin.anchor=b.transform.InverseTransformPoint(at);pin.connectedAnchor=at;
        b.body.angularVelocity=axis*.93f;
        b.body.linearVelocity=Vector3.Cross(b.body.angularVelocity,b.body.worldCenterOfMass-at);
        b.body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
        if(b==clockBody){
            foreach(var part in blocks){
                if(!part||part.support!=b||part.falling)continue;
                part.Fall(default,part.transform.position);
                part.body.linearVelocity=b.body.GetPointVelocity(part.transform.position);
                part.body.angularVelocity=b.body.angularVelocity;
                Track(part);
                var link=part.gameObject.AddComponent<FixedJoint>();
                link.connectedBody=b.body;
                StartCoroutine(ReleaseBelfry(b,part,link,axis));
            }
        }
    }
    IEnumerator ReleaseBelfry(Block tower,Block part,FixedJoint link,Vector3 axis){
        // The roof and bell ride the tower until its first impact or the bell slips clear.
        while(tower&&part&&link&&!tower.struck&&!part.struck&&tower.transform.up.y>.48f)
            yield return new WaitForFixedUpdate();
        if(link)Destroy(link);
        if(!part||!part.body)yield break;
        part.support=null;
        if(part==bellLoad){
            part.body.angularVelocity+=axis*3.7f;
            part.body.linearVelocity+=Vector3.Cross(axis,Vector3.up)*2.4f;
        }
    }
    // Each pitched bay depends on the preceding truss. A missing neighbour stops propagation.
    IEnumerator FoldRoof(Block first){
        for(int i=bays.IndexOf(first);i<bays.Count;i++){
            var b=bays[i];
            if(!b||b.falling||!b.gameObject.activeSelf)yield break;
            roofHits++;CityFall(b,V(1,-5,0));b.body.angularVelocity=Vector3.forward*3.8f;
            if(stack && stack.falling)Physics.IgnoreCollision(stack.GetComponent<Collider>(),b.GetComponent<Collider>());
            yield return new WaitForSeconds(.105f);
        }
    }
    void CityMotion(){
        while(collisions.Count>0){
            var (b,p,v)=collisions.Dequeue();
            if(!b||b.falling||!b.gameObject.activeSelf)continue;
            if(bays.Contains(b))StartCoroutine(FoldRoof(b));
            else if(b==ship){shipHits++;Shatter(b,p,Vector3.down*4,3);}
            else if(b==stack||b==clockBody)TipStack(b,v);
            else CityFall(b,v.normalized*2.3f);
        }
        for(int i=driftwood.Count-1;i>=0;i--){
            var b=driftwood[i];
            if(!b||!b.body){driftwood.RemoveAt(i);continue;}
            var p=b.body.worldCenterOfMass;
            if(p.y>0)continue;
            driftwood.RemoveAt(i);
            if(b.body.linearVelocity.y<-1)Splash(p,Clamp(b.mass*.35f,1,5));
            if(b.name.Contains("Crate")||b.name.Contains("Boat"))StartCoroutine(FloatTimber(b));
        }
        if(level==CityId)RailMotion();
    }
    IEnumerator FloatTimber(Block b){
        for(float t=0;t<3&&b&&b.body;t+=Time.fixedDeltaTime){
            b.body.AddForce(Vector3.up*(9.81f-21*b.body.worldCenterOfMass.y-5*b.body.linearVelocity.y),ForceMode.Acceleration);
            yield return new WaitForFixedUpdate();
        }
    }
    partial void CityDistricts();
    partial void RailMotion();
}
}
