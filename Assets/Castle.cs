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
        if(Workshop){
            BuildExhibit();
            Physics.SyncTransforms();
            return;
        }
        stage=JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>("Towers").text).stages[level];
        Surroundings();
        if(level==0)TowerSquare();
        else if(level==1)Hillside();
        else if(level==2)Rockslide();
        else if(level==3)Harbor();
        else AlpinePass();
        BuildGoal();
        Physics.SyncTransforms();
    }
    void Win(){
        if(won)return;
        FinishRewards();
        won=true;winTime=Time.unscaledTime;
        goal=core.transform.position;RevealGem();core.gameObject.SetActive(false);
        mode=Mode.Idle;stroke.enabled=false;sling.Cancel();
        Time.timeScale=.24f;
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
