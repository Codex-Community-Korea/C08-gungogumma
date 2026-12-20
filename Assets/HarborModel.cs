using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    static BoxCollider Solid(Transform t)=>t.gameObject.AddComponent<BoxCollider>();
    void Bolt(Transform parent,Vector3 p,float r=.083f){
        Rod(parent,p,r,.085f,Brass,Q(90,0,0),8);
    }
    void Twine(Transform root,Vector3 a,Vector3 b,float radius=.09f,string c=Carmine){
        float length=(b-a).magnitude;
        var q=Quaternion.FromToRotation(Vector3.up,b-a);
        for(int i=0;i<3;i++){
            var rope=Tube($"braid{length:F3}/{radius}",i==1&&c==Carmine?"r9C2116":c,
                u=>V(Sin(u*length*13)*radius*.51f,length*(u-.5f),Cos(u*length*13)*radius*.51f),radius*.56f,CeilToInt(length*20),6);
            Make(root,rope,(a+b)*.5f,q*Q(0,120*i,0));
        }
    }
    Block LineStock(Vector3 a,Vector3 b){
        var t=Board((a+b)/2,V(.105f,Vector3.Distance(a,b),.105f),Carmine,"Tension line",null,Quaternion.FromToRotation(Vector3.up,b-a));
        Twine(t.transform,Vector3.down*(a-b).magnitude/2,Vector3.up*(a-b).magnitude/2,.104f);
        return t;
    }
    Transform modelJewel;
    internal bool modelContact;
    void WatchMechanism(Transform t){
        t.gameObject.AddComponent<MechanismContact>().impact=(col,p,force)=>{
            if(force<Balance.Threshold || modelContact)return;
            if(col.transform!=modelJewel && col.name!="Balcony")return;
            modelContact=true;
            StartCoroutine(ModelBreak(col,p));
        };
    }
    IEnumerator ModelBreak(Collider hit,Vector3 p){
        yield return new WaitForFixedUpdate();
        if(hit&&hit.TryGetComponent<Block>(out var b))Shatter(b,p,Vector3.down*2,3);
        if(modelJewel){
            Burst(modelJewel.position,"4DFFED",18);
            Destroy(modelJewel.gameObject);
            Sound(impactSound,.72f);
        }
    }
    void MountJewel(Vector3 p,float radius){
        goal=p;
        var gem=Gemstone();modelJewel=gem;gem.localScale=Vector3.one*radius/.795f;
        gem.name="Exhibit jewel";gem.gameObject.layer=0;
    }
    void Medal(Transform parent,float radius,bool cross){
        for(int j=0;j<(cross?2:1);j++){
            float r=radius+.02f;
            for(int side=0;side<2;side++){
                var mesh=Shape($"strap{radius}/{j}",Brass,f=>{
                    float angle=j==1?4.3f:0;
                    Vector3 P(int i,float dy,float extra)=>Rad(angle+(180-2*angle)*i/32,r+extra)+Vector3.up*dy;
                    for(int i=0;i<32;i++){
                        var a=P(i,-.097f,0);var b=P(i+1,-.097f,0);
                        f.Face(a,b,P(i+1,.097f,0),P(i,.097f,0),a);
                        foreach(int s in new[]{-1,1})f.Face(P(i,s*.097f,0),P(i+1,s*.097f,0),P(i+1,s*.097f,-.044f),P(i,s*.097f,-.044f),Vector3.up*s);
                    }
                });
                Make(parent,mesh,default,Q(0,0,j*90)*Q(0,180*side,0));
            }
            for(int k=0;k<18;k++){
                var normal=Q(0,0,j*90)*Rad(k*20+10);
                Make(parent,Globe(.061f,"gF6C06D",10),normal*r);
            }
        }
    }
    Transform swivel,pendulum,portcullis,counter,hoist;
    Block mooring;
    internal Vector3 harborSocket;
    void PendulumHarbor(){
        var dock=Node(transform,"Harbour",default);
        Bar(dock,V(0,-.13f,0),V(380,.26f,380),"a265E84");
        foreach(int s in new[]{-1,1}){
            var pier=Bar(dock,V(17*s,.26f,0),V(10,2.7f,19),Stone);
            Solid(pier);
            for(int j=0;j<8;j++){
                float z=-8.15f+2.31f*j;
                Bar(dock,V(12*s,.77f,z),V(.54f,1.85f,2.27f),j%2==0?"sBD9A70":"sD3B68B");
                Bar(dock,V(12*s,.13f,z),V(.59f,.42f,2.27f),"s665E49");
                Eye(dock,V(12*s,.05f,z),.73f,1.3f,.036f,"aB3D8CE",Q(90,0,0));
            }
        }
        for(int i=0;i<35;i++){
            float a=i*137.5f;var p=Rad(a,43+i%7*3);float h=2+3*Sin(a)+i%5;
            Make(dock,Globe(1,"p606A57",10,.16f),p-Vector3.up*3).localScale=V(10,Max(3,h+4),9);
            if(i%2==0){
                Bar(dock,p+Vector3.up*h,V(5,6,5),Stone);
                for(int k=-1;k<=1;k++)Bar(dock,p+V(k*1.3f,h+1,-2.54f),V(.6f,1.42f,.13f),DarkOak);
                Make(dock,Turned(4,.12f,3,"tB85538",4),p+Vector3.up*(h+4.5f),Q(0,45,0));
            }
        }
        swivel=Node(transform,"Turntable",V(0,16,0));
        var frame=Node(swivel,"Gantry",default);
        for(int s=-1;s<=1;s+=2){
            Bar(frame,V(0,.54f,s*.48f),V(30.6f,.91f,.89f),Elm);
            for(int i=-3;i<=3;i++){
                Bar(frame,V(i*3.6f,.54f,s*.48f),V(.36f,1.01f,1),Iron);
                for(int j=-1;j<=1;j+=2)Bolt(frame,V(i*3.6f,.54f+j*.31f,s*1.01f));
            }
            float x=s*14.35f;
            Rod(frame,V(x,-15.65f,0),1.6f,2.5f,Granite);
            Rod(frame,V(x,-14.29f,0),1.55f,.24f,Brass);
            Solid(Bar(frame,V(x,-7.05f,0),V(14.3f,1.16f,1.3f),Elm,Q(0,0,90)));
            Beam(frame,V(x,-3.2f,0),V(x-s*3.5f,0,0),.69f,.83f,Elm);
            for(int j=0;j<5;j++){
                float y=-.35f-3.29f*j;
                Bar(frame,V(x,y,0),V(1.3f,.56f,1.42f),Iron);
                foreach(int side in new[]{-1,1})Bolt(frame,V(x+side*.41f,y,-.74f),.105f);
            }
        }
        Rod(frame,default,.36f,2.34f,Brass,Q(90,0,0));
        Batch(frame);
        pendulum=Node(swivel,"Pendulum",default,Q(0,0,-55));
        specimen=Make(pendulum,Globe(1.4f,"i34313A",48),V(0,-12,0),default,"Hammer");
        specimen.gameObject.AddComponent<SphereCollider>().radius=1.4f;
        Medal(specimen,1.4f,true);
        Rod(specimen,V(0,1.42f,0),.31f,.19f,Brass);
        Eye(specimen,V(0,1.67f,0),.23f,.25f,.082f,Brass);
        Batch(specimen);
        for(int i=0;i<17;i++){
            var link=Eye(pendulum,V(0,-.35f-i*.607f,0),.217f,.385f,.076f,"i49413A",Q(0,i%2*90,0));
            for(int s=-1;s<=1;s+=2){
                var c=link.gameObject.AddComponent<CapsuleCollider>();c.center=V(.19f*s,0,0);c.radius=.08f;c.height=.76f;
            }
        }
        var hitch=V(-15.86f,2.46f,-2.91f);
        Rod(swivel,hitch-Vector3.up*16.64f,.37f,1.65f,Brass);
        mooring=LineStock(hitch,specimen.position);
        mooring.transform.SetParent(swivel,true);
        for(int j=0;j<4;j++)Eye(swivel,hitch-Vector3.up*(16+.14f*j),.39f,.39f,.084f,Carmine,Q(90,0,0));
        portcullis=Node(transform,"Sliding gate",V(3,5.25f,-1.6f));
        for(int j=-7;j<=7;j++){
            Solid(Bar(portcullis,V(0,0,j*.58f),V(.39f,7.83f,.23f),Iron));
            Make(portcullis,Turned(.012f,.22f,.62f,Iron,4),V(0,-4.2f,j*.58f));
            foreach(int s in new[]{-1,1})Rod(portcullis,V(0,3.55f*s,j*.58f),.113f,.84f,Brass,Q(0,0,90),8);
        }
        foreach(int s in new[]{-1,1})Solid(Bar(portcullis,V(0,s*3.55f,0),V(.7f,.53f,9.04f),DarkOak));
        Batch(portcullis);
        for(int j=0;j<2;j++){
            float z=j==0?3.52f:-6.9f;
            for(int k=0;k<4;k++)Bar(dock,V(3,.16f+k*.61f,z),V(1.9f-k*.18f,.6f,1.95f-k*.18f),k==0?Granite:Stone);
            for(int k=0;k<2;k++)Bar(dock,V(3,3.6f+k*4.45f,z),V(.79f,.33f,.8f),Brass);
            Solid(Bar(dock,V(3,5,z),V(.68f,10,.67f),Elm));
            Rod(dock,V(3,9.5f,z),.67f,.83f,Brass,Q(0,0,90));
            Rod(dock,V(3,9.5f,z),.31f,.93f,Iron,Q(0,0,90));
            for(int k=0;k<3;k++)Bar(dock,V(3,1+4*k,z),V(.82f,.4f,.78f),Iron);
        }
        counter=Bar(transform,V(4,6,-7.35f),V(1.3f,2.2f,1.32f),Granite);
        Bar(counter,default,V(1.39f,.25f,1.39f),Iron);
        Bar(counter,default,V(.2f,2.32f,1.44f),Brass);
        hoist=Node(dock,"Pulley line",V(4,9.55f,-7.35f));
        Twine(hoist,default,V(0,-2.45f,0),.082f,Elm);
        Rod(dock,V(3,9.5f,-7.43f),.38f,.195f,Iron,Q(90,0,0));
        harborSocket=Q(0,24,0)*V(7.2f,6.4f,0);
        var baseAt=harborSocket+V(4.23f,0,0);
        baseAt.y=0;
        Rod(dock,baseAt+Vector3.up*.7f,2.62f,1.45f,Granite);
        for(int j=0;j<9;j++)for(int i=0;i<12;i++){
            float a=i*30+(j%2)*15;
            if(i==0&&j%3==2)continue;
            var r=2.04f-j*.057f;
            var t=Bar(dock,baseAt+Rad(a,r)+Vector3.up*(2.1f+j*1.15f),V(r*.535f,1.145f,.49f),i%3==0?"sD2B491":Stone,Q(0,a,0));
            Solid(t);
            float angle=i*30;
            Bar(dock,baseAt+Rad(angle,1.02f)+Vector3.up*(1.64f+(j+i/12f)*1.15f),V(.55f,.085f,.84f),DarkOak,Q(0,angle,0));
        }
        for(int j=0;j<12;j++){
            float a=j*30;
            Rod(dock,baseAt+Rad(a,1.96f)+Vector3.up*12.36f,.052f,1.22f,Iron);
            Rod(dock,baseAt+Rad(a,1.29f)+Vector3.up*13.28f,.084f,2.68f,Iron);
        }
        Rod(dock,baseAt+Vector3.up*11.91f,2.22f,.37f,"tA73128");
        Eye(dock,baseAt+Vector3.up*12.91f,1.96f,1.96f,.065f,Brass,Q(90,0,0));
        Rod(dock,baseAt+Vector3.up*13.36f,1.21f,2,Lit);
        Make(dock,Turned(1.8f,.18f,1.76f,"tB5362D"),baseAt+Vector3.up*15.29f);
        var seat=Board(harborSocket-Vector3.up*.84f+Vector3.right*.68f+Vector3.forward*.16f,V(3.95f,.55f,1.38f),Stone,"Balcony");
        for(int j=-1;j<=1;j+=2)Beam(seat.transform,V(-1.19f,-.26f,j*.48f),V(1.76f,-2.16f,j*.48f),.35f,.39f,Stone);
        Rod(seat.transform,V(-.68f,.31f,-.16f),.51f,.15f,Brass);
        MountJewel(harborSocket,.54f);
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<4;j++){
                var at=V(12.22f*side,1.82f,-8.1f+5.4f*j);
                Rod(dock,at,.29f,.86f,Iron);
                Rod(dock,at+Vector3.up*.41f,.41f,.13f,Brass);
                Eye(dock,at+V(-side*.31f,.16f,0),.27f,.31f,.08f,Iron,Q(0,90,0));
            }
        }
        for(int j=0;j<6;j++){
            var crate=Board(V(13.89f+j%3*1.66f,2.39f,3.5f+j/3*1.74f),V(1.56f,1.58f,1.56f),Elm,"Port crate");
            for(int s=-1;s<=1;s+=2){
                Bar(crate.transform,V(.62f*s,0,0),V(.16f,1.66f,1.64f),DarkOak);
                Bar(crate.transform,V(0,0,s*.81f),V(1.98f,.17f,.09f),DarkOak,Q(0,0,s*45));
            }
            var p=V(-14-j%2*2,1.61f,-5-j/2*1.6f);
            Rod(dock,p+Vector3.up*.78f,.71f,1.55f,Elm);
            for(int k=0;k<3;k++)Rod(dock,p+Vector3.up*(.17f+k*.61f),.75f,.113f,Iron);
        }
        for(int j=0;j<2;j++){
            var x=j==0?-14.34f:14.34f;
            Bar(frame,V(x+1.12f,11-16,-.85f),V(1.58f,5,.114f),"r9C1E22");
            Bar(frame,V(x+1.12f,-2.48f,-.85f),V(2.44f,.143f,.17f),Brass);
            Star(frame,V(x+1.12f,-4.52f,-.931f),.78f,Quaternion.identity);
        }
        Beam(dock,V(3,9.43f,-6.9f),V(4,9.43f,-7.36f),.27f,.28f,Iron);
        for(int i=0;i<4;i++){
            var p=V(-20+14*i,0,24+i%2*7);
            Make(dock,Turned(1.45f,2.19f,1.14f,DarkOak,12),p).localScale=V(2,1,1);
            Rod(dock,p+Vector3.up*4.15f,.13f,8.3f,Elm);
            Make(dock,Turned(1.72f,.04f,5.72f,"rFFF1C2",3),p+V(1.12f,4.19f,0)).localScale=V(1,1,.12f);
        }
        Batch(dock);
    }
    IEnumerator SwingDemo(){
        var target=Q(0,24,0);
        for(float f=0;f<1;f+=Time.deltaTime){
            swivel.localRotation=Quaternion.Slerp(Quaternion.identity,target,SmoothStep(0,1,f));yield return null;
        }
        swivel.localRotation=target;
        var p=portcullis.position;var h=counter.position;
        for(float f=0;f<1;f+=Time.deltaTime){
            portcullis.position=p+Vector3.forward*10*SmoothStep(0,1,f);counter.position=h-Vector3.up*4*SmoothStep(0,1,f);
            hoist.localScale=V(1,(8.45f-counter.position.y)/2.45f,1);yield return null;
        }
        portcullis.position=p+Vector3.forward*10;
        if(mooring)Destroy(mooring.gameObject);
        ReleasePendulum();
    }
    void ReleasePendulum(){
        if(!pendulum||pendulum.GetComponent<Rigidbody>())return;
        WatchMechanism(pendulum);
        var rb=pendulum.gameObject.AddComponent<Rigidbody>();rb.mass=42;rb.centerOfMass=V(0,-12,0);
        var hinge=pendulum.gameObject.AddComponent<HingeJoint>();hinge.axis=Vector3.forward;
        hinge.autoConfigureConnectedAnchor=false;hinge.connectedAnchor=pendulum.position;
        hinge.anchor=default;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
    }
}
}
