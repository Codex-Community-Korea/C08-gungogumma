using UnityEngine;
using static UnityEngine.PrimitiveType;

namespace RuneSmash {
public partial class Diorama {
    const float Fulcrum=-19.7f, BeamY=11.32f, Lane=-2;
    Rigidbody beam,bell;
    Block bellCord;
    Transform latch;
    AudioClip toll;
    internal bool unlocked,loaded,tipped;
    internal Vector3 cordPoint;
    internal float Turn=>Vector3.SignedAngle(Vector3.right,beam.transform.right,Vector3.forward);
    internal Vector3 PinPoint=>sling.pin.bounds.center;

    // The iron parts accept collisions but have no cuttable masonry component.
    void HillTarget(float x){
        Transform Iron(string name,Vector3 p,Vector3 size,string color,bool solid=false){
            return Decor(name,Cube,p,size,color,solid);
        }
        Iron("Stone pedestal",new Vector3(Fulcrum,7.25f,Lane),new Vector3(1.76f,6.08f,2.2f),"354666",true);
        for(int j=0;j<2;j++){
            var axle=Prop("Axle",Fulcrum,BeamY,Lane-1.98f-j*.24f,1.55f-j*.69f,.15f,1.55f-j*.69f,
                j==0?"354666":"FFC54A",Cylinder);
            axle.rotation=Quaternion.Euler(90,0,0);
        }
        // Guide post and sliding bolt. Only the river-facing brass head takes a spear.
        Iron("Guide",new Vector3(x,6.98f,Lane),new Vector3(1.91f,5.51f,2.27f),"354666",true);
        foreach(float y in new[]{4.67f,9.48f})
            Iron("Collar",new Vector3(x,y,Lane),new Vector3(2.43f,.61f,2.65f),"AE7046");
        latch=Iron("Lock bar",new Vector3(x,9.05f,Lane-1.47f),new Vector3(.43f,3.6f,.43f),"F4A618");
        var pin=Iron("Brass locking pin",new Vector3(x+1.38f,7.1f,Lane),new Vector3(.79f,2.19f,2.35f),"FFCB3B",true);
        sling.pin=pin.GetComponent<Collider>();
        for(int j=0;j<3;j++){
            var head=Prop("Bolt",x+1.38f+j*.18f,7.1f,Lane-1.38f-j*.2f,2.53f-j*.78f,.16f,2.53f-j*.78f,
                j==0?"F4AB34":j==1?"713721":"FFF6A1",Cylinder);
            head.rotation=Quaternion.Euler(90,0,0);head.SetParent(pin,true);
        }
        var arm=new GameObject("Bell lever").transform;
        arm.SetParent(transform);arm.position=new Vector3(Fulcrum,BeamY,Lane);
        void Fitting(float dx,float dy,float dz,float w,float h,float d,string color,bool solid=false){
            var part=Iron("Lever fitting",arm.position+new Vector3(dx,dy,dz),new Vector3(w,h,d),color,solid);
            part.SetParent(arm,true);
        }
        Fitting(0,0,0,10.7f,.67f,1.23f,"914923",true);
        Fitting(0,0,-.68f,10.7f,.21f,.14f,"FFCB3B");
        for(int j=-1;j<=1;j+=2){
            Fitting(j*3.7f,.55f,0,3.84f,.43f,3.75f,"81543E",true);
            Fitting(j*3.7f,.81f,0,3.94f,.13f,3.83f,"F4AB34");
            for(int k=-1;k<=1;k+=2)Fitting(j*3.7f+k*1.55f,.55f,-1.88f,.29f,.6f,.15f,"FFCB3B");
        }
        beam=arm.gameObject.AddComponent<Rigidbody>();
        beam.isKinematic=true;beam.mass=12;beam.maxAngularVelocity=4;
        var hinge=arm.gameObject.AddComponent<HingeJoint>();
        hinge.axis=Vector3.forward;hinge.anchor=Vector3.zero;
        hinge.autoConfigureConnectedAnchor=false;hinge.connectedAnchor=arm.position;
        hinge.limits=new JointLimits{min=0,max=26};hinge.useLimits=true;
        goal=new Vector3(x,13.57f,Lane);
        testSupport=pin.position;
    }
    void HangBell(float x,Block cap){
        cordPoint=new Vector3(x,17.62f,Lane);
        bellCord=Box(new Vector3(x,18.31f,Lane),new Vector3(.72f,3.52f,.72f),"F94737",cap);
        bellCord.name="Bell rope";
        foreach(int j in new[]{-1,1})Trim(bellCord,0,18.31f+j*1.4f,0,.91f,.26f,.91f,"FFC54A");
        var weight=new GameObject("Bronze bell");
        weight.transform.SetParent(transform);weight.transform.position=new Vector3(x,15.19f,Lane);
        void Ring(float dy,float diameter,float height,string paint){
            var part=Prop("Bell",x,15.19f+dy,Lane,diameter,height*.5f,diameter,paint,Cylinder);
            part.SetParent(weight.transform,true);
        }
        Ring(0,2.55f,2.33f,"D48A22");Ring(.98f,2.35f,.54f,"F4AB34");
        Ring(1.31f,1.17f,.4f,"FFCB3B");Ring(-.81f,2.87f,.55f,"F4A618");
        Ring(-1.13f,3.42f,.39f,"FFCB3B");Ring(-1.5f,.64f,.46f,"77432A");
        var hull=weight.AddComponent<BoxCollider>();
        hull.size=new Vector3(2.95f,2.8f,2.93f);
        bell=weight.AddComponent<Rigidbody>();
        bell.mass=72;bell.isKinematic=true;
        bell.constraints=RigidbodyConstraints.FreezeRotation|RigidbodyConstraints.FreezePositionX|RigidbodyConstraints.FreezePositionZ;
        var contact=weight.AddComponent<BellContact>();
        contact.onStrike=other=>{
            if(other!=beam || loaded || bell.isKinematic)return;
            loaded=true;
            Sound(BellTone(),.89f);
            Burst(bell.position+Vector3.down*1.4f,"FFC54A",14);
        };
    }
    AudioClip BellTone(){
        const int rate=24000;
        var signal=new float[rate*2];
        for(int i=0;i<signal.Length;i++){
            float t=i/(float)rate,a=t*2*Mathf.PI*294;
            signal[i]=Mathf.Min(1,i/60f)*(.44f*Mathf.Sin(a)+.24f*Mathf.Sin(a*2.013f)+
                .19f*Mathf.Sin(a*2.72f)+.1f*Mathf.Sin(a*5.42f))*Mathf.Exp(-2.64f*t);
        }
        toll=AudioClip.Create("Tower bell",signal.Length,1,rate,false);toll.SetData(signal,0);
        return toll;
    }
    void EjectPin(RaycastHit hit,Vector3 force){
        if(unlocked)return;
        unlocked=true;
        var pin=sling.pin;
        pin.enabled=false;sling.pin=null;
        latch.gameObject.SetActive(false);
        Burst(hit.point,"FFC54A",16);Sound(impactSound,.91f);
        var loose=pin.gameObject.AddComponent<Rigidbody>();
        loose.linearVelocity=force.normalized*4+Vector3.back*6+Vector3.up*3;
        loose.angularVelocity=new Vector3(3,0,7);
        Destroy(pin.gameObject,1.8f);
    }

    void FixedUpdate(){
        if(!playing || !crystal || won)return;
        if(level!=1){FollowMount();return;}
        if(!bell)return;
        if(bell.isKinematic && (!bellCord || bellCord.falling)){
            bell.isKinematic=false;
            bell.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        }
        // The pin retains the beam even if the bell lands before the shot.
        if(beam.isKinematic && unlocked && loaded){
            beam.isKinematic=false;bell.WakeUp();
        }
        if(!crystal.isKinematic)return;
        var seat=beam.transform.TransformPoint(new Vector3(3.7f,2.25f,0));
        crystal.position=seat;
        if(Turn<15)return;
        tipped=true;
        foreach(var col in beam.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(col,core.GetComponent<Collider>());
        crystal.isKinematic=false;
        crystal.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        crystal.linearVelocity=new Vector3(3.7f,Mathf.Clamp(beam.GetPointVelocity(seat).y,4.2f,8),-3.14f);
        crystal.angularVelocity=new Vector3(4,2,2);
    }
}
}
