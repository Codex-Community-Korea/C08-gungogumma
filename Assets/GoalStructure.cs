using UnityEngine;

namespace RuneSmash {
public partial class Diorama {
    Block deck, leftPier, rightPier;
    Rigidbody crystal;
    public Vector3 testSupport;
    bool bridgeFailed;

    void BuildGoal(){
        int x=stage.target;
        if(level==0){
            var beam=Pavilion(x);
            deck=Box(new Vector3(x,6.96f,-3.51f),new Vector3(4.24f,.57f,2.29f),"915337",beam);
            Balcony(deck,7.25f,1.88f);
            goal=new Vector3(x,8.39f,-3.56f);
            testSupport=new Vector3(x,2,2);
        }else if(level==1){
            Tower(5,3.8f,5,"286B76");
            Cottage(4,-3,2.6f,"DB742D");
            var baseStone=Box(new Vector3(x,.63f,1),new Vector3(3.7f,1.26f,3.7f),"AE7046");
            var pier=Box(new Vector3(x,4.03f,1),new Vector3(2.28f,5.54f,2.3f),"D59C56",baseStone);
            Windows(pier,5.42f,1.17f);
            Trim(pier,0,1.64f,0,2.58f,.4f,2.62f,"77422E");
            Trim(pier,0,6.35f,0,2.78f,.35f,2.8f,"855032");
            deck=Box(new Vector3(x,7.22f,.48f),new Vector3(4.85f,.84f,5.1f),"865038",pier);
            Balcony(deck,7.64f,2.12f);
            for(int i=-1;i<=1;i++)
                Box(new Vector3(x+i*1.54f,8.22f,2.47f),new Vector3(.92f,1.16f,.8f),"EAC28A",deck);
            Pennant(deck,8.93f,"2A9891");
            goal=new Vector3(x,8.79f,-.69f);
            testSupport=new Vector3(x,3,1);
        }else{
            leftPier=BridgeTower(-5);
            rightPier=BridgeTower(5);
            // The clear span between the two piers is 6.74 m. The deck hangs
            // between the sockets so that a severed end can swing underneath.
            deck=Box(new Vector3(0,6.42f,0),new Vector3(6.48f,.84f,2.74f),"954729");
            for(int i=-6;i<=6;i++){
                Trim(deck,i*.50f,6.87f,0,.476f,.16f,2.78f,i%2==0?"C6773C":"E49643");
                if(i%2==0)foreach(int sign in new[]{-1,1})
                    Trim(deck,i*.50f,7.3f,sign*1.28f,.18f,1,.18f,"633626");
            }
            for(int s=-1;s<=1;s+=2){
                Trim(deck,0,7.68f,s*1.28f,6.48f,.14f,.18f,"FFBD52");
                Trim(deck,0,6.36f,s*1.38f,6.48f,.14f,.14f,"F8B039");
                Trim(s<0?leftPier:rightPier,-s*1.49f,6.24f,0,.88f,.53f,2.88f,"734335");
            }
            goal=new Vector3(0,8.07f,0);
            testSupport=new Vector3(-5,2.3f,0);
        }
        var orb=Decor("Core",PrimitiveType.Cube,goal,Vector3.one*1.25f,"4DFFED",true);
        orb.rotation=Quaternion.Euler(35,45,35);
        core=orb.gameObject.AddComponent<Core>();
        crystal=orb.gameObject.AddComponent<Rigidbody>();
        crystal.mass=2.8f;crystal.isKinematic=true;
        core.onBreak=Win;
    }
    void Balcony(Block floor,float top,float half){
        Trim(floor,0,top-.16f,0,half*2+.62f,.13f,floor.transform.localScale.z+.12f,"FFBF49");
        foreach(int side in new[]{1,-1}){
            float z=floor.transform.localScale.z/2-.14f;
            Trim(floor,side*half,top+.5f,-z,.27f,1.05f,.27f,"632F23");
            Trim(floor,side*half,top+1.05f,-z,.38f,.14f,.38f,"FFC54A");
            Trim(floor,side*half,top+.79f,0,.18f,.12f,z*2,"FFB14A");
        }
    }
    Block BridgeTower(int x){
        var pier=Box(new Vector3(x,3,0),new Vector3(3.26f,6,3.4f),"E8B478");
        Trim(pier,0,.49f,0,3.62f,.96f,3.65f,"AC6F4E");
        Trim(pier,0,5.8f,0,3.52f,.32f,3.62f,"9D5135");
        Windows(pier,4.47f,1.65f);
        var look=Box(new Vector3(x+Mathf.Sign(x)*.48f,7.82f,0),new Vector3(2.12f,3.64f,3.18f),"FDD8A1",pier);
        foreach(int i in new[]{-1,1})Trim(look,0,7.79f,i*1.6f,.66f,1.61f,.1f,"A42F25");
        var cap=Roof(look.transform.position.x,9.64f,0,3.77f,2.75f,"B6312C",look);
        Pennant(cap,12.39f,"F99C27");
        return pier;
    }
    void SplitAnchor(Block original,Block lower,Block upper,Plane plane){
        if(original==deck)deck=plane.GetSide(goal)?upper:lower;
        var contact=original.transform.position+Vector3.up*3;
        if(original==leftPier)leftPier=plane.GetSide(contact)?upper:lower;
        if(original==rightPier)rightPier=plane.GetSide(contact)?upper:lower;
    }
    void UpdateGoal(){
        if(!core || won)return;
        if(level==2 && !bridgeFailed && deck && !deck.falling){
            bool left=!leftPier||leftPier.falling,right=!rightPier||rightPier.falling;
            if(left||right){
                bridgeFailed=true;
                Knock(deck,Vector3.down*(deck.mass*1.65f),deck.transform.position+Vector3.right*(left?-3:3));
            }
        }
        // No scripted victory. Gravity and contacts take over when the support is lost.
        if(crystal.isKinematic && (!deck||deck.falling)){
            crystal.isKinematic=false;
            crystal.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            crystal.WakeUp();
        }
        goal=core.transform.position;
    }
}
}
