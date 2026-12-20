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
    Collider towerGround;
    internal bool towerLanded;
    internal int releasedBands;
    bool CheckWizardCut(Dictionary<int,int> hits,Plane plane,List<(Block upper,Block lower,int course)> cuts){
        if(toppling)return false;
        bool severed=false;
        foreach(var pair in hits){
            if(pair.Key<Courses)severed|=(missing[pair.Key]+=pair.Value)>=2;
            else severed|=pair.Value>=2;
        }
        if(!severed){
            notice="탑의 몸통을 가로질러 더 길게 그으세요";expires=Time.time+1.6f;return false;
        }
        toppling=true;
        var crown=new List<Block>();
        bool tipSide=plane.GetSide(goal);
        foreach(var pair in spire){
            var b=pair.Key;
            if(!b || !b.gameObject.activeSelf || b.falling || pair.Value<0)continue;
            if((pair.Value==Courses && !hits.ContainsKey(Courses)) || b==deck ||
               plane.GetSide(b.transform.position)==tipSide)crown.Add(b);
        }
        // The two cut faces remain bound to their respective halves of the tower.
        foreach(var cut in cuts){
            spire.Add(cut.upper,cut.course);spire.Add(cut.lower,cut.course);
            crown.Add(tipSide?cut.upper:cut.lower);
        }
        StartCoroutine(Topple(crown,tipSide?plane.normal:-plane.normal));
        return true;
    }
    IEnumerator Topple(List<Block> crown,Vector3 outwardNormal){
        foreach(var part in crown)part.suspended=true;
        yield return new WaitForSeconds(Balance.Freeze);
        var pivot=new GameObject("Falling tower").transform;
        pivot.SetParent(transform);
        var jewel=core.GetComponent<Collider>();
        // The angular impulse sweeps the severed foot backwards. Don't let it
        // interlock with the stationary stones on the other side of the seam.
        var stump=new List<Collider>();
        foreach(var stone in spire.Keys)
            if(stone && !stone.suspended && !stone.falling)stump.Add(stone.GetComponent<Collider>());
        foreach(var part in crown){
            part.transform.SetParent(pivot,true);
            var col=part.GetComponent<Collider>();
            Physics.IgnoreCollision(jewel,col,true);
            foreach(var fixedStone in stump)Physics.IgnoreCollision(col,fixedStone,true);
        }
        var body=pivot.gameObject.AddComponent<Rigidbody>();
        body.mass=TowerImpact.Mass;
        body.maxAngularVelocity=4;
        body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
        var impact=pivot.gameObject.AddComponent<TowerImpact>();
        impact.ground=towerGround;
        body.angularVelocity=Vector3.Cross(Vector3.up,outwardNormal).normalized*1.34f;
        body.linearVelocity=outwardNormal*Balance.SplitSpeed;
        var tick=new WaitForFixedUpdate();
        float incomingY=0;
        while(!impact.landed){
            // Capture the socket's approach before the solver brakes the whole tower.
            incomingY=body.GetPointVelocity(crystal.position).y;
            yield return tick;
            // A house can be crushed on the way down, but cannot break the tower in midair.
            foreach(var b in impact.obstacles)
                if(b && !spire.ContainsKey(b))DropStructure(b,body.linearVelocity*.24f,.04f);
            impact.obstacles.Clear();
        }
        towerLanded=true;
        Sound(impactSound,.93f);
        Burst(impact.point+Vector3.up*.2f,"E9B67E",14);
        // Propagate from the actual point of contact. Keep the rest of the spire
        // on its moving rigidbody until the shock reaches each successive band.
        var bands=new SortedDictionary<int,List<Block>>();
        foreach(var part in crown){
            var bounds=part.GetComponent<Collider>().bounds;
            int band=Mathf.FloorToInt(Mathf.Sqrt(bounds.SqrDistance(impact.point))/CourseHeight);
            if(!bands.TryGetValue(band,out var group))bands[band]=group=new List<Block>();
            group.Add(part);
        }
        float kick=Mathf.Clamp(impact.speed*.22f,1.6f,5.5f);
        foreach(var group in bands.Values){
            Vector3 spin=body.angularVelocity,velocity=body.linearVelocity,centre=body.worldCenterOfMass;
            foreach(var part in group){
                var col=part.GetComponent<Collider>();
                var at=col.bounds.center;
                var v=velocity+Vector3.Cross(spin,at-centre);
                var radial=Vector3.ProjectOnPlane(at-pivot.position,pivot.up).normalized;
                v+=((at-impact.point).normalized+Vector3.up*.35f+radial*.85f)*kick;
                // Preserve some of the tip's downward momentum when the shock reaches
                // the socket. The gem is still fastened and needs a real contact to break.
                if(part==deck && incomingY<0)
                    v.y=Mathf.Min(v.y,Mathf.Max(-12f,incomingY*.68f));
                part.transform.SetParent(transform,true);
                part.suspended=false;
                foreach(var fixedStone in stump)if(fixedStone)Physics.IgnoreCollision(col,fixedStone,false);
                if(jewel && jewel.enabled && jewel.gameObject.activeSelf)Physics.IgnoreCollision(jewel,col,false);
                part.Fall(Vector3.zero,at);
                part.body.linearVelocity=v;
                part.body.angularVelocity=spin+Vector3.Cross(pivot.up,radial)*kick;
                if(part.mass>1.55f || part==deck){
                    part.breakAt=Time.time+.10f;
                    collapsing.Add(part);
                }
                if(part==deck)FollowMount();
            }
            releasedBands++;
            if(releasedBands<bands.Count){yield return tick;yield return tick;}
        }
        Destroy(pivot.gameObject);
    }
}
}
