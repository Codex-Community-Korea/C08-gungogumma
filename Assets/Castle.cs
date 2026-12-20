using UnityEngine;
using static UnityEngine.PrimitiveType;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama {
    [System.Serializable] public class Stage { public string name; public int target,shield; }
    [System.Serializable] public class Layout { public Stage[] stages; }
    readonly List<Block> blocks=new List<Block>();
    Stage stage;
    Transform Decor(string label,PrimitiveType kind, Vector3 p, Vector3 size,string color,bool solid=false){
        var t=Art.Part(transform,label,kind,color,solid);
        t.position=p;t.localScale=size;return t;
    }
    Block Box(Vector3 at,Vector3 size,string color,Block below=null){
        var t=Decor("Masonry",Cube,at,size,color,true);
        var b=t.gameObject.AddComponent<Block>();b.support=below;
        b.mass=Mathf.Clamp(size.x*size.y*size.z*.25f,.6f,8);
        blocks.Add(b);return b;
    }
    void Tower(float x,float z,float h,string roof){
        var foot=Box(new Vector3(x,h/2,z),new Vector3(2.5f,h,2.5f),"E6CAA3");
        var trim=Box(new Vector3(x,h+.25f,z),new Vector3(3.1f,.5f,3.1f),"996343",foot);
        var top=Box(new Vector3(x,h+1.1f,z),new Vector3(2.8f,1.2f,2.8f),"F6E3BB",trim);
        for(int j=0;j<4;j++)
            top=Box(new Vector3(x,h+1.98f+j*.54f,z),new Vector3(3.6f-j*.85f,.54f,3.6f-j*.85f),roof,top);
    }
    void Build(){
        stage=JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>("Towers").text).stages[level];
        Decor("Desk",Cube,new Vector3(0,-2.65f,0),new Vector3(160,1,160),"83422A",true);
        for(int i=-7;i<=7;i++)Decor("Join",Cube,new Vector3(0,-2.13f,i*7),new Vector3(150,.03f,.045f),"4F302A");
        Decor("Walnut",Cube,Vector3.down*1.26f,new Vector3(30.5f,1.68f,30.5f),"582C24",true);
        Decor("Trim",Cube,Vector3.down*.53f,new Vector3(30.65f,.18f,30.65f),"E2A54B");
        Decor("Grass",Cube,Vector3.down*.22f,new Vector3(30,.44f,30),"72A574",true);
        Decor("Road",Cube,new Vector3(0,.01f,0),new Vector3(4,.02f,30),"CDB585");
        Decor("Plaza",Cylinder,new Vector3(0,.03f,0),new Vector3(15,.02f,15),"CDB585");
        var page=Decor("Paper",Cube,new Vector3(-22,-2.08f,-2),new Vector3(10,.09f,15),"FFE7BC");
        page.Rotate(0,-22,0);
        Decor("Cup",Cylinder,new Vector3(20,.21f,9),new Vector3(6,2.36f,6),"2D6973");
        Decor("Coffee",Cylinder,new Vector3(20,2.58f,9),new Vector3(5.25f,.03f,5.25f),"42251F");
        for(int i=-1;i<=1;i+=2){
            Tower(i*9,7,6+i,"C94929");Tower(i*9,-5,4+i*.4f,"22527A");
            for(int j=-1;j<=2;j++)
                Box(new Vector3(i*9,1.45f,j*2.6f),new Vector3(1.4f,2.9f,2.52f),"C7A77C");
        }
        for(int j=-2;j<=2;j++){
            Box(new Vector3(j*2.55f,1.45f,8),new Vector3(2.48f,2.9f,1.2f),"ECD4B4");
            Block wall=Box(new Vector3(j*2.55f,2,-6),new Vector3(2.5f,4,1),"D6B78C");
            for(int k=-1;k<=1;k+=2)Box(new Vector3(j*2.55f+k*.68f,4.35f,-6),new Vector3(.76f,.7f,1),"F8DEA8",wall);
        }
        int x=stage.target;
        var post=Box(new Vector3(x,3.2f,2),new Vector3(1.25f,6.4f,1.3f),"C47832");
        var beam=Box(new Vector3(x,6.83f,.28f),new Vector3(4.3f,.86f,5.3f),"794234",post);
        for(int i=0;i<4;i++)beam=Box(new Vector3(x,7.61f+.7f*i,0),new Vector3(5-i*1.3f,.7f,5-i*1.26f),i%2==0?"D24326":"F67538",beam);
        for(int j=1;j<stage.shield;j++)Tower(x+(j==1?4:-4),-2,3.4f,"2E7973");
        goal=new Vector3(x,1.05f,-1.2f);
        var orb=Decor("Core",Cube,goal,Vector3.one*1.25f,"4DFFED",true);
        orb.rotation=Quaternion.Euler(35,45,35);
        core=orb.gameObject.AddComponent<Core>();
        var body=orb.gameObject.AddComponent<Rigidbody>();body.isKinematic=true;
        core.onBreak=Win;
        Physics.SyncTransforms();
    }
    void Win(){
        if(won)return;
        won=true;winTime=Time.unscaledTime;
        goal=core.transform.position;core.gameObject.SetActive(false);
        mode=Mode.Idle;stroke.enabled=false;sling.Cancel();
        Burst(goal,"4DFFED",35);Time.timeScale=.3f;
    }
    void Burst(Vector3 pos,string color,int count){
        for(int i=0;i<count;i++){
            var p=Art.Part(transform,"Spark",Cube,color);p.position=pos;
            p.localScale=Vector3.one*UnityEngine.Random.Range(.08f,.26f);
            var rb=p.gameObject.AddComponent<Rigidbody>();rb.linearVelocity=UnityEngine.Random.onUnitSphere*5+Vector3.up*3;
            rb.angularVelocity=UnityEngine.Random.onUnitSphere*9;Destroy(p.gameObject,1.15f);
        }
    }
}
}
