using UnityEngine;
using static UnityEngine.PrimitiveType;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama {
    [System.Serializable] public class Stage { public string name; public int target; }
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
    void Build(){
        stage=JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>("Towers").text).stages[level];
        Surroundings();
        float side=11+level;
        for(int i=-1;i<=1;i+=2){
            Tower(i*side,9,7+i+level,"C24123");
            Tower(i*side,-8,5+i*.42f+level*.36f,"255583");
            Rampart(i*side,.4f,13,level==1?5:4,true);
        }
        Rampart(0,10,17+level*2,4+level);
        Rampart(0,-8,17+level*2,5);
        BuildGoal();
        Physics.SyncTransforms();
    }
    Block Pavilion(int x){
        var post=Box(new Vector3(x,3.2f,2),new Vector3(1.25f,6.4f,1.3f),"C47832");
        for(int i=0;i<3;i++)
            Trim(post,0,.3f+2.89f*i,0,1.46f,.32f,1.48f,"75452D");
        var beam=Box(new Vector3(x,6.83f,.28f),new Vector3(4.3f,.86f,5.3f),"794234",post);
        Trim(beam,0,6.94f,0,4.46f,.15f,5.4f,"E7A033");
        var hall=Box(new Vector3(x,8.25f,0),new Vector3(4,2,4),"FEE2AA",beam);
        Windows(hall,8.22f,2.02f,true);
        var crown=Roof(x,9.25f,0,5.45f,3.5f,"C33D25",hall);
        Pennant(crown,12.75f,"FFD051");
        return beam;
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
