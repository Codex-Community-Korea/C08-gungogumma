using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.PrimitiveType;

namespace RuneSmash {
public partial class Diorama {
    // Every course is a hollow ring. A slash removes the visible stones only.
    const int Courses=6, Sectors=12;
    const float CourseHeight=2.45f, Plinth=1.08f;
    readonly Dictionary<Block,int> spire=new();
    readonly int[] missing=new int[Courses];
    internal bool toppling;
    Block WizardStone(Block b,int row){
        b.name=row<Courses?"Tower masonry":"Observatory";
        spire.Add(b,row);return b;
    }
    Block RoundPart(float bottom,float height,float radius,float tip,string color,int row){
        // Cylinder caps at the base and top, tapered to form the slate spire.
        var part=Decor("Turret",Cylinder,new Vector3(0,bottom+height*.5f,0),
            new Vector3(radius*2,height*.5f,radius*2),color,true);
        var b=part.gameObject.AddComponent<Block>();blocks.Add(b);b.mass=Mathf.Clamp(radius*height,.55f,6);
        Taper(b,tip/radius,tip/radius);
        return WizardStone(b,row);
    }
    void WizardTower(){
        RoundPart(0,.76f,3.13f,2.88f,"81543E",-1);
        RoundPart(.76f,.32f,2.96f,2.96f,"E29A39",-1);
        string[] sandstone={"F2C387","E9B576","F7CE90","EFBF82"};
        for(int j=0;j<Courses;j++){
            float baseY=Plinth+CourseHeight*j;
            float radius=2.68f-.077f*j;
            for(int i=0;i<Sectors;i++){
                float angle=(i+j*.5f)*360/Sectors;
                var q=Quaternion.Euler(0,angle,0);
                Vector3 at=q*Vector3.back*(radius-.22f)+Vector3.up*(baseY+CourseHeight*.5f);
                float w=2*radius*Mathf.Tan(Mathf.PI/Sectors);
                var tile=WizardStone(Box(at,new Vector3(w,CourseHeight,.44f),sandstone[(i+j*3)%4]),j);
                Taper(tile,1,1,0,(radius-.44f)/radius);
                // Recessed windows, arched keystones and a spiral staircase on the inner face.
                Trim(tile,0,baseY+.055f,-.217f,w,.11f,.052f,"B57A45");
                Trim(tile,0,baseY+1.28f,-.218f,w,.048f,.028f,"C38A58");
                Trim(tile,0,baseY+.63f,-.22f,.042f,1.24f,.028f,"C38A58");
                if((i+(j%2)*2+j/2)%4==0){
                    Trim(tile,0,baseY+1.14f,-.235f,.79f,1.25f,.12f,"965229");
                    Trim(tile,0,baseY+1.11f,-.31f,.52f,1.11f,.065f,"412839");
                    Trim(tile,0,baseY+1.14f,-.353f,.22f,.83f,.045f,"FFC54A");
                    for(int k=-2;k<=2;k++){
                        float a=k*.64f;
                        Trim(tile,.39f*Mathf.Sin(a),baseY+1.69f+.34f*Mathf.Cos(a),-.28f,.26f,.28f,.21f,"FFD699").Rotate(0,0,-k*36);
                    }
                    Trim(tile,0,baseY+.49f,-.3f,.94f,.19f,.39f,"FFD699");
                }
                Trim(tile,0,baseY+(i+.5f)*CourseHeight/Sectors,radius*.46f,.74f,.15f,radius*.57f,"8F5130");
                if(j==0){
                    Trim(tile,0,baseY+.24f,-.25f,w,.29f,.154f,"DE8420");
                    Trim(tile,0,baseY+2.23f,-.25f,w,.18f,.154f,"FFBE49");
                }
                tile.transform.rotation=q;
            }
        }
        float y=Plinth+Courses*CourseHeight;
        RoundPart(y,.48f,2.39f,3.31f,"AD6434",Courses);
        RoundPart(y+.48f,.38f,3.46f,3.46f,"EBAB49",Courses);
        RoundPart(y+.86f,.21f,3.53f,3.53f,"FFE09D",Courses);
        for(int i=0;i<10;i++){
            var q=Quaternion.Euler(0,36*i,0);
            var pos=q*Vector3.back*2.82f+Vector3.up*(y+2.2f);
            var col=WizardStone(Box(pos,new Vector3(.38f,2.26f,.44f),"F2AE5C"),Courses);
            Trim(col,0,y+1.2f,0,.64f,.33f,.67f,"FFF1AF");
            Trim(col,0,y+2.97f,0,.62f,.27f,.61f,"FFDC8A");
            foreach(int side in new[]{-1,1})
                Trim(col,side*.48f,y+3.06f,.11f,1.26f,.29f,.44f,"F9C67C").Rotate(0,0,side*5.2f);
            col.transform.rotation=q;
        }
        y+=3.33f;
        RoundPart(y,.32f,3.47f,3.57f,"F4AB34",Courses);
        for(int i=0;i<7;i++){
            float r=3.38f-i*.45f;
            RoundPart(y+.32f+i*.68f,.68f,r,r-.51f,i%2==0?"3E427D":"55518D",Courses);
        }
        y+=5.08f;
        RoundPart(y,.53f,.32f,.57f,"C7802A",Courses);
        deck=RoundPart(y+.53f,.16f,.67f,.67f,"FFC54A",Courses);
        goal=new Vector3(0,y+1.67f,0);
        testSupport=new Vector3(0,2.4f,-2.62f);
    }

    // Track damage across short strokes. The upper part stays together while it tips.
    void CheckWizardCut(Dictionary<int,int> hits,Vector3 stroke){
        if(toppling || hits.Count==0)return;
        int first=Courses+1,hitCount=0;
        foreach(var pair in hits){
            first=Mathf.Min(first,pair.Key);hitCount+=pair.Value;
            if(pair.Key<Courses)missing[pair.Key]+=pair.Value;
        }
        if(first<Courses && hitCount<2 && missing[first]<2){
            notice="탑의 몸통을 가로질러 더 길게 그으세요";expires=Time.time+1.6f;return;
        }
        toppling=true;
        Vector3 direction=Vector3.ProjectOnPlane(stroke,Vector3.up).normalized;
        if(direction.sqrMagnitude<.1f)direction=cam.transform.right;
        StartCoroutine(Topple(first,direction));
    }
    IEnumerator Topple(int row,Vector3 direction){
        var loose=new List<Block>();
        var crown=new List<Block>();
        foreach(var pair in spire){
            var b=pair.Key;
            if(!b || !b.gameObject.activeSelf || pair.Value<row || b.falling)continue;
            b.suspended=true;
            if(pair.Value==row && row<Courses)loose.Add(b);
            else crown.Add(b);
        }
        yield return new WaitForSeconds(Balance.Freeze);
        foreach(var stone in loose){
            stone.suspended=false;
            var scatter=Vector3.ProjectOnPlane(stone.transform.position,Vector3.up).normalized;
            stone.Fall((scatter*4.3f+direction*2+Vector3.up)*stone.mass,stone.transform.position);
            stone.body.angularVelocity=Vector3.Cross(Vector3.up,scatter)*4;
        }
        var pivot=new GameObject("Falling tower").transform;
        pivot.position=Vector3.up*(Plinth+Mathf.Min(row+1,Courses)*CourseHeight);
        foreach(var part in crown)part.transform.SetParent(pivot,true);
        var jewel=core.GetComponent<Collider>();
        foreach(var part in crown)Physics.IgnoreCollision(jewel,part.GetComponent<Collider>(),true);
        var body=pivot.gameObject.AddComponent<Rigidbody>();
        body.mass=38;
        body.maxAngularVelocity=4;
        body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
        Vector3 axis=Vector3.Cross(Vector3.up,direction);
        body.angularVelocity=axis*1.28f;
        body.linearVelocity=direction*Mathf.Clamp(body.worldCenterOfMass.y-pivot.position.y,3,8)+Vector3.up*1.15f;
        Vector3 socket=pivot.InverseTransformPoint(crystal.position);
        float start=Time.time;
        while(Time.time-start<1.8f && pivot.up.y>.27f){
            if(crystal.isKinematic){
                crystal.position=pivot.TransformPoint(socket);
                if(pivot.up.y<.86f || Time.time-start>.75f){
                    crystal.isKinematic=false;
                    crystal.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
                    crystal.linearVelocity=Vector3.ClampMagnitude(body.GetPointVelocity(crystal.position),10)+Vector3.up*.6f;
                }
            }
            yield return new WaitForFixedUpdate();
        }
        foreach(var part in crown){
            if(jewel && jewel.enabled && jewel.gameObject.activeSelf)Physics.IgnoreCollision(jewel,part.GetComponent<Collider>(),false);
            var v=body.GetPointVelocity(part.transform.position);
            part.transform.SetParent(transform,true);
            part.suspended=false;
            part.Fall(v*part.mass,part.transform.position);
            part.body.angularVelocity=body.angularVelocity;
            if(part.mass>1.55f)collapsing.Add(part);
        }
        Destroy(pivot.gameObject);
    }
}
}
