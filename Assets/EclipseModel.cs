using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    internal Transform wheelTop,wheelBottom;
    Block solarCord;
    Transform cradle;
    const string Bronze="g734728",Purple="r48275F";
    Mesh Wedge(float inner,float outer,float span,float thick,string finish){
        return Shape($"ring{inner}/{outer}/{span}/{thick}",finish,f=>{
            float h=thick*.5f;
            float b=Min(.047f,h*.32f);
            Vector2[] ring={new(inner+b,h),new(outer-b,h),new(outer,h-b),new(outer,-h+b),new(outer-b,-h),new(inner+b,-h),new(inner,-h+b),new(inner,h-b)};
            Vector3 P(float sign,int i)=>Rad(span*.5f*sign,ring[i].x)+Vector3.up*ring[i].y;
            for(int i=0;i<8;i++){
                int k=(i+1)%8;
                f.Face(P(-1,i),P(1,i),P(1,k),P(-1,k),Vector3.up*(ring[k].x-ring[i].x)+Vector3.forward*(ring[k].y-ring[i].y));
            }
            for(int s=-1;s<=1;s+=2)for(int j=1;j<7;j++)
                f.Face(P(s,0),P(s,j),P(s,j+1),P(s,0),Vector3.left*s);
        });
    }
    void Star(Transform t,Vector3 p,float r,Quaternion rotation){
        for(int i=0;i<8;i++){
            var q=rotation*Q(0,0,i*45);
            Make(t,Turned(.115f*r,.005f,r*(i%2==0?.79f:.54f),Brass,4,0),p+q*Vector3.up*.47f*r,q);
        }
        Rod(t,p,r*.26f,.08f,Brass,rotation*Q(90,0,0));
    }
    Transform Wheel(float y,float angle){
        var t=Node(transform,"Astrolabe",V(0,y,0),Q(0,angle,0));
        Rod(t,default,1.21f,.78f,Brass);
        Rod(t,Vector3.up*.46f,.93f,.17f,Iron);
        for(int i=0;i<42;i++){
            float a=22.5f+7.5f*(i+.5f);var q=Q(0,a,0);
            var slice=Make(t,Wedge(.79f,7,7.5f,.47f,Bronze),default,q);
            if(i%2==1){
                Make(t,Wedge(4.52f,4.77f,7.15f,.493f,"gB07A38"),default,q);
                Rod(t,Rad(a,5.31f),.067f,.542f,Brass,default,8);
            }
            var col=slice.gameObject.AddComponent<MeshCollider>();
            col.sharedMesh=slice.GetComponent<MeshFilter>().sharedMesh;col.convex=true;
            Bar(t,Rad(a,7.16f),V(.54f,.45f,.45f),Brass,q);
            Make(t,Wedge(6.68f,6.75f,7.5f,.51f,Brass),default,q);
            Make(t,Wedge(5.82f,5.86f,7.5f,.50f,Brass),default,q);
            if(i%6==2)Star(t,Rad(a+3.75f,6.23f)+Vector3.up*.253f,.36f,Q(90,a,0));
            if(i%3==0)Rod(t,Rad(a,.74f)+Vector3.up*.58f,.086f,.11f,Brass,default,6);
        }
        for(int i=1;i<=7;i++)Make(t,Turned(.255f,.01f,3.85f,Brass,4,0),Rad(i*45,2.65f)+Vector3.up*.224f,Q(-90,i*45,0));
        Batch(t);
        return t;
    }
    void Observatory(){
        var court=Node(transform,"Twilight cloister",default);
        Solid(Bar(court,V(0,-1.15f,0),V(17,2,17),Granite));
        Rod(court,V(0,-.49f,0),14.77f,1,Stone,default,64);
        Rod(court,V(0,0,0),8.3f,.11f,Slate,default,64);
        for(int i=0;i<3;i++)Eye(court,V(0,.075f,0),7.9f-i*.82f,7.9f-i*.82f,.025f,Brass,Q(90,0,0));
        for(int i=0;i<16;i++){
            float a=i*22.5f;
            Star(court,Rad(a,7.45f)+Vector3.up*.096f,.36f,Q(90,a,0));
            if(i==0||i==1||i==15)continue;
            var p=Rad(a,13.9f);
            Rod(court,p+Vector3.up*7.6f,.44f,15.2f,"sAC98A9",default,12);
            for(int j=0;j<4;j++)Rod(court,p+Vector3.up*(j%2==0?.51f:14.58f)+Vector3.up*(j/2)*.51f,.66f,.34f,j<2?Stone:Brass);
            if(i<14)for(int j=0;j<14;j++){
                var arc=Q(0,a+11.25f,0)*Q(0,0,(j+.5f)*180/14-90)*Q(90,0,0);
                Make(court,Wedge(2.33f,3.05f,12.84f,.8f,Stone),Rad(a+11.25f,13.63f)+V(0,14.9f,0),arc);
            }
        }
        for(int i=0;i<32;i++){
            var p=Rad(i*137.5f,58+i%5*5);
            Make(court,Globe(1,"s514565",10,.26f),p-Vector3.up*7).localScale=V(16,13+i%7,17);
        }
        Rod(court,V(0,-14,0),103,.8f,"r4D436C",default,64);
        for(int i=0;i<50;i++){
            float a=360*i/50f;
            Rod(court,Rad(a,12)+Vector3.up*.81f,.1f,1.62f,Stone,default,8);
        }
        Eye(court,V(0,1.64f,0),12,12,.117f,Brass,Q(90,0,0));
        for(int s=-1;s<=1;s+=2){
            var p=V(s*8.7f,0,-1);
            Solid(Bar(court,p+V(0,8,0),V(1.48f,16,1.5f),Stone));
            foreach(float y in new[]{1,3,13.9f,15.8f})Bar(court,p+Vector3.up*y,V(1.92f,.26f,1.95f),Brass);
            Bar(court,p+V(0,10.3f,-.85f),V(1.43f,6,.13f),Purple);
            Star(court,p+V(0,11,-.966f),.78f,Quaternion.identity);
            Rod(court,p+V(0,6,-.98f),.48f,1.04f,Brass,Q(90,0,0));
            Eye(court,p+V(0,6,-1.53f),.34f,.34f,.066f,Iron);
            for(int j=0;j<14;j++)Make(court,Wedge(9.35f,11.6f,4.9f,.32f,Granite),V(0,.15f+j*.28f,0),Q(0,s*(32+4.9f*j),0));
        }
        Rod(court,V(0,6,0),.385f,12,Brass);
        wheelTop=Wheel(11,270);wheelBottom=Wheel(6,90);
        for(int i=0;i<6;i++){
            var p=Rad(60*i+30,9.1f);
            Rod(court,p+Vector3.up*.83f,.31f,1.67f,Bronze);
            Make(court,Turned(.34f,.76f,.51f,Iron),p+Vector3.up*1.81f);
            Eye(court,p+Vector3.up*2.11f,.77f,.77f,.065f,Brass,Q(90,0,0));
            for(int j=0;j<6;j++)Make(court,Turned(.21f,.01f,1+j%3*.29f,Lit,7),p+Rad(j*60,.33f)+Vector3.up*2.44f,Q(9,j*60,0));
        }
        var x=V(0,16,-5);
        specimen=Make(transform,Globe(1.15f,"gFFC255",48),x);
        specimen.gameObject.AddComponent<SphereCollider>().radius=1.15f;
        Star(specimen,V(0,0,-1.116f),.69f,Quaternion.identity);
        Eye(specimen,V(0,0,-1.123f),.25f,.25f,.029f,Bronze);
        cradle=Node(transform,"Solar cradle",x);
        for(int s=-1;s<=1;s+=2){
            Bar(cradle,V(1.55f*s,-.5f,0),V(.39f,1.6f,.6f),Elm);
            Bar(cradle,V(.82f*s,-1.24f,0),V(1.67f,.35f,.88f),DarkOak);
            Beam(cradle,V(1.41f*s,-.5f,0),V(.69f*s,-1.07f,0),.24f,.42f,Brass);
            Bolt(cradle,V(1.53f*s,-1.21f,-.45f),.135f);
            Beam(court,V(8.7f*s,15.65f,-1),x+V(1.56f*s,0,0),.27f,.32f,Bronze);
        }
        solarCord=LineStock(x+V(-1.61f,-1.12f,-.55f),x+V(1.61f,-1.12f,-.55f));
        Rod(court,V(0,.51f,-5),1.38f,.97f,Stone);
        Rod(court,V(0,1,-5),1.1f,.17f,Brass);
        MountJewel(V(0,1.79f,-5),.73f);
        Batch(court);
    }
    IEnumerator SunDemo(){
        for(float f=0;f<1;f+=Time.deltaTime*.61f){
            float angle=SmoothStep(90,0,f);
            wheelTop.localRotation=Q(0,-angle,0);wheelBottom.localRotation=Q(0,angle,0);
            yield return null;
        }
        wheelTop.localRotation=wheelBottom.localRotation=Quaternion.identity;
        if(solarCord)Destroy(solarCord.gameObject);
        DropSun();
    }
    void DropSun(){
        if(!cradle||specimen.GetComponent<Rigidbody>())return;
        foreach(Transform t in cradle)t.localPosition+=Vector3.right*Sign(t.localPosition.x)*1.39f;
        WatchMechanism(specimen);
        specimen.gameObject.AddComponent<Rigidbody>().mass=22;
    }
}
}
