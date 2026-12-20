using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    Transform seesaw,ratchet,smallLoad;
    internal Rigidbody bridgeRock;
    Block[] liftCords=new Block[2];
    void SnowBridge(){
        var land=Node(transform,"Ice gorge",default);
        Bar(land,V(0,-4,0),V(210,.6f,240),"a305573");
        var random=new System.Random(471);
        float Rand(float lo,float hi)=>Lerp(lo,hi,(float)random.NextDouble());
        for(int s=-1;s<=1;s+=2){
            for(int j=-12;j<=12;j++){
                float z=j*3.8f;
                float side=Abs(j)<2?9.8f:Rand(10,14)+Sin(z*.16f)*3;
                float top=Abs(j)<2?5.8f:Rand(3,9)+Abs(z)*.19f;
                for(int layer=0;layer<4;layer++){
                    var p=V(s*(side+layer*4.9f),0,z+Rand(-1,1));
                    float h=top+layer*Rand(2,4.8f);
                    if(Abs(j)<2)h=layer<2?5.1f:Min(h,7.3f);
                    h=Min(h,6.1f+Abs(z)*.78f+layer*.41f);
                    var spire=Make(land,Globe(1,layer%2==0?"p58677E":"p8C8C91",10,.16f),p+Vector3.up*(h*.5f-4),Q(0,Rand(0,110),s*Rand(-9,9)));
                    spire.localScale=V(3.8f,h*.5f+4,4.2f);
                    var drift=Make(land,Globe(1,Snow,12,.08f),p+Vector3.up*(h-.46f),Q((j%3)*5,layer*33,Sin(j)*9));
                    drift.localScale=V(3.91f,.92f+Rand(0,1.17f),3.79f);
                    if(layer==0 && Abs(j)>1){
                        for(int r=-1;r<2;r++){
                            var at=p+V(-s*2.91f,h-.64f+Sin(j+r)*.45f,r*1.69f);
                            Make(land,Globe(1,Snow,8,.11f),at).localScale=V(1.67f,.74f,1.72f);
                        }
                    }
                    if((j+layer)%3==0&&Abs(j)>1){
                        Rod(land,p+Vector3.up*(h+2),.216f,4.4f,DarkOak,default,8);
                        for(int k=0;k<4;k++){
                            var at=p+V(0,h+1.65f+k*1.13f,0);
                            float reach=(2.17f-k*.44f)*(1+.15f*Cos(j));
                            Make(land,Turned(reach,.06f,2.32f,"p21423B",9,0),at);
                            for(int branch=0;branch<7;branch++){
                                float a=51.43f*branch+k*21;
                                var centre=at+Rad(a,reach*.61f)+Vector3.up*Sin(j*9+branch)*.18f;
                                var rot=Q(-26,a,0);
                                Make(land,Globe(1,"p31524A",6,.14f),centre-Vector3.up*.4f,rot).localScale=V(reach*.37f,.48f,reach*.72f);
                                Make(land,Globe(1,Snow,6,.07f),centre-Vector3.up*.11f,rot).localScale=V(reach*.33f,.39f,reach*.7f);
                            }
                        }
                    }
                    if(layer==0&&Abs(j)>1)for(int k=0;k<6;k++)
                        Make(land,Turned(.025f,.18f,Rand(1,4),"sACD9ED",6,0),p+V(-s*3.3f,h-2,Rand(-1.4f,1.4f)));
                }
            }
        }
        for(int i=0;i<28;i++){
            var p=Rad(i*13,60);var h=Rand(22,43);
            Make(land,Globe(1,"sA1B8D5",10,.22f),p).localScale=V(15,h,13);
            Make(land,Turned(9.7f,.07f,14,Snow,7),p+Vector3.up*(h-5));
        }
        // Frozen waterfall and stepped stonework below the two fixed ends.
        for(int j=0;j<16;j++){
            var x=j*.63f-4.7f;
            var height=14+Sin(j*5)*.83f;
            Make(land,Globe(1,"i8BBCDA",8,.06f),V(x,height*.5f-4,22+Cos(j)*.42f)).localScale=V(.88f,height*.5f+1.8f,1.7f);
            Make(land,Globe(1,Snow,10,.13f),V(x,height-3.35f,22)).localScale=V(1.37f,.96f,2.1f);
        }
        for(int k=0;k<7;k++){
            float x=-14.76f+1.29f*k;
            float y=9.53f-(x+10.43f)*.466f;
            Bar(land,V(x,(y-3.51f)/2,0),V(1.29f,y+3.51f,3.13f),Granite);
            Bar(land,V(x,y-.33f,0),V(1.34f,.34f,3.42f),Stone);
        }
        for(int s=-1;s<=1;s+=2){
            Beam(land,V(6.26f,7.54f,1.32f*s),V(10.41f,3.16f,1.32f*s),.58f,.52f,DarkOak);
            Rod(land,V(10.53f,1.86f,1.29f*s),.64f,9.19f,Granite,default,10);
        }
        Solid(Bar(land,V(0,3,0),V(3.8f,8.7f,3.31f),Granite));
        for(int j=0;j<4;j++)Bar(land,V(0,1+1.85f*j,0),V(4.2f-.12f*j,.24f,3.75f),Stone);
        seesaw=Node(transform,"Counterpoise",V(0,8,0),Q(0,0,8));
        var surface=seesaw.gameObject.AddComponent<BoxCollider>();surface.size=V(12,.32f,3.6f);surface.center=Vector3.down*.16f;
        for(int i=0;i<22;i++){
            var plank=Bar(seesaw,V((i-10.5f)*12/22,-.15f,0),V(3.6f,.3f,.537f),i%3==0?"wC48048":Elm,Q(0,90,0));
            foreach(int s in new[]{-1,1})Rod(seesaw,V(plank.localPosition.x,.01f,1.48f*s),.055f,.056f,Brass,default,6);
        }
        for(int s=-1;s<=1;s+=2){
            Bar(seesaw,V(0,-.55f,1.55f*s),V(12,.53f,.5f),DarkOak);
            Bar(seesaw,V(0,.68f,1.7f*s),V(12,.15f,.18f),Elm);
            for(int i=-5;i<=5;i+=2){
                Bar(seesaw,V(i,.32f,1.7f*s),V(.17f,.82f,.21f),DarkOak);
                Bar(seesaw,V(i,.71f,1.7f*s),V(.24f,.25f,.26f),Brass);
                Bar(seesaw,V(i,-.49f,1.57f*s),V(.25f,.78f,.57f),Iron);
            }
            for(int i=0;i<3;i++)Rod(seesaw,V(0,0,(1.88f+i*.18f)*s),1.04f-i*.28f,.26f,i==1?Iron:Brass,Q(90,0,0),32);
            for(int j=0;j<15;j++){
                var p=Q(0,0,j*24+13)*Vector3.down*1.11f;
                Bar(seesaw,p+V(0,0,1.91f*s),V(.24f,.26f,.21f),Brass,Q(0,0,j*24+13));
                Bolt(seesaw,p*.69f+V(0,0,2.23f*s),.072f);
            }
            for(int j=-4;j<=4;j++)
                Bar(land,Q(0,0,j*12)*Vector3.down*1.45f+V(0,8,s*1.89f),V(.043f,.15f,.09f),Brass,Q(0,0,j*12));
            Rod(land,V(s*1.47f,6.75f,-2.08f),.48f,.8f,Brass,Q(90,0,0));
            Eye(land,V(s*1.47f,6.75f,-2.5f),.31f,.31f,.05f,DarkOak);
        }
        ratchet=Node(land,"Pawl",V(.31f,5.99f,-1.93f),Q(0,0,52));
        Solid(Beam(ratchet,default,V(-.31f,1.04f,0),.19f,.26f,Iron));
        Rod(ratchet,default,.24f,.47f,Brass,Q(90,0,0));
        // A separate side pocket behind the timber deck keeps the running surface continuous.
        Bar(seesaw,V(4.6f,-.35f,3.09f),V(2.6f,.33f,2.7f),DarkOak);
        for(int i=0;i<3;i++){
            var rail=Bar(seesaw,V(4.6f,0,3.09f)+Rad(90*i+90,1.21f),V(2.58f,.46f,.17f),Elm,Q(0,90*i+90,0));Solid(rail);
        }
        Solid(Bar(seesaw,V(4.6f,-.19f,3.09f),V(2.53f,.31f,2.6f),Iron));
        Bar(land,V(4.6f,14.7f,3.1f),V(3.2f,.38f,.47f),Elm);
        for(int s=-1;s<=1;s+=2){
            Bar(land,V(4.6f+s*1.47f,11,4.45f),V(.41f,8.3f,.48f),Elm);
            Beam(land,V(4.6f+s*1.47f,14.7f,4.45f),V(4.6f+s*1.47f,14.7f,3.1f),.42f,.41f,Elm);
            liftCords[(s+1)/2]=LineStock(V(4.6f+s*1.09f,14.78f,3.09f),V(4.6f+s*1.09f,11.29f,3.09f));
        }
        smallLoad=Make(transform,Globe(.71f,Iron),V(4.6f,12.1f,3.09f));
        smallLoad.gameObject.AddComponent<SphereCollider>();Medal(smallLoad,.71f,false);
        Bar(smallLoad,V(0,-.78f,0),V(2.62f,.21f,1.51f),Elm);
        Solid(Bar(land,V(-10.43f,9.77f,0),V(10.7f,.5f,3.5f),Stone,Q(0,0,-25)));
        Solid(Bar(land,V(9.26f,7.87f,0),V(6.55f,.45f,3.68f),Stone));
        for(int s=-1;s<=1;s+=2){
            Bar(land,V(12,10,1.78f*s),V(.61f,4,.58f),Stone);
            Beam(land,V(12,12,s*1.78f),V(12,13.8f,0),.56f,.65f,Brass);
        }
        for(int s=-1;s<=1;s+=2){
            for(int k=0;k<11;k++){
                var p=V(-15.22f+k*.86f,12.65f-k*.4f,s*1.87f);
                Bar(land,p,V(.91f,.87f,.52f),Granite,Q(0,0,-25));
                Bar(land,p+Vector3.up*.49f,V(.92f,.18f,.56f),Snow,Q(0,0,-25));
            }
            for(int k=0;k<5;k++){
                Bar(land,V(10.87f,7.43f-k*.75f,s*1.09f),V(3.36f-k*.44f,.75f,.62f),Stone);
            }
        }
        Bar(land,V(0,3.21f,-1.88f),V(1.24f,3.8f,.16f),"rAA4022");
        Star(land,V(0,3.48f,-2.02f),.56f,Quaternion.identity);
        for(int k=0;k<4;k++){
            float t=k*.22f;
            Beam(land,V(3.2f,10.84f-t,4.51f),V(6.04f,10.84f-t,4.51f),.2f,.29f,Elm);
        }
        for(int s=-1;s<=1;s+=2){
            Beam(land,V(3.13f,6.3f,4.51f),V(6.07f,10.8f,4.51f),.36f,.45f,DarkOak);
            for(int j=0;j<3;j++)Rod(land,V(4.6f+s*1.5f,9.4f+j*2.5f,4.45f),.38f,.35f,Brass,default,8);
        }
        var seal=Board(V(-9.55f,10.93f,0),V(.61f,1.85f,3),"sE69238","Amber seal");
        for(int s=-1;s<=1;s+=2){
            Rod(seal.transform,V(0,0,1.54f*s),.61f,.18f,Brass,Q(90,0,0));
            Rod(seal.transform,V(0,0,1.64f*s),.46f,.1f,Carmine,Q(90,0,0));
            Star(seal.transform,V(0,0,1.73f*s),.35f,Q(0,s==1?180:0,0));
        }
        specimen=Make(transform,Globe(1.43f,"p393A44",24,.048f),V(-12.33f,12.86f,0));
        specimen.gameObject.AddComponent<SphereCollider>().radius=1.43f;
        MountJewel(V(10.55f,9.18f,0),.78f);
        Batch(land);Batch(seesaw);
    }
    IEnumerator BridgeDemo(){
        foreach(var c in liftCords)if(c)Destroy(c.gameObject);
        smallLoad.gameObject.AddComponent<Rigidbody>().mass=9;
        ratchet.localRotation=Quaternion.identity;
        yield return new WaitForSeconds(.82f);
        for(float f=0;f<1;f+=Time.deltaTime){
            seesaw.localRotation=Q(0,0,SmoothStep(8,1,f));yield return null;
        }
        seesaw.localRotation=Q(0,0,1);
        var seal=blocks.Find(b=>b&&b.name=="Amber seal");
        if(seal)Shatter(seal,seal.transform.position,Vector3.back*6,4);
        WatchMechanism(specimen);
        bridgeRock=specimen.gameObject.AddComponent<Rigidbody>();bridgeRock.mass=55;
        bridgeRock.linearVelocity=V(3.8f,-1,0);
    }
}
}
