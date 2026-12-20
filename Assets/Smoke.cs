#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using UnityEditor;
using System.IO;
namespace RuneSmash {
public partial class Diorama {
    internal void CheckCancel(Vector2 origin){
        var initial=cam.transform.rotation;
        int old=level;
        level=1;
        foreach(var target in new[]{Mode.Wait,Mode.Cut,Mode.Aim}){
            var tip=origin+Vector2.left*70;
            Pointer(origin,true,true);
            if(target==Mode.Aim)started-=Balance.Hold+.05f;
            if(target!=Mode.Wait)Pointer(tip,false,true);
            bool entered=mode==target;
            Pointer(tip,false,true,true,true,false,19);
            Pointer(tip,false,false,false,true,false,19);
            bool blocked=mode==Mode.Cancelled && cam.transform.rotation==initial;
            Pointer(tip,false,false);
            bool reset=mode==Mode.Idle && !sling.rig.gameObject.activeSelf && !stroke.enabled && mana==Balance.Mana && bombs.Count==0;
            Debug.Log($"CHECK cancel {target} {entered && blocked && reset}");
            if(!entered||!blocked||!reset)EditorApplication.Exit(4);
        }
        Pointer(origin,false,false,true,true,false,7);
        bool orbiting=initial!=cam.transform.rotation;
        Pointer(origin,false,false,false,true,false,-7);
        if(!orbiting||initial!=cam.transform.rotation)EditorApplication.Exit(5);
        Debug.Log("CHECK orbit restored True");
        level=old;
    }
}
public class Smoke : MonoBehaviour {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){
        if(SessionState.GetBool("RuneSmoke",false)){
            SessionState.SetBool("RuneSmoke",false);
            Diorama.playing=true;
            new GameObject("Smoke").AddComponent<Smoke>();
        }
    }
    void Require(bool ok,string message){
        Debug.Log("CHECK "+message+" "+ok);
        if(!ok)EditorApplication.Exit(3);
    }
    void Capture(Camera camera,string file){
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        var rt=RenderTexture.GetTemporary(1280,800,24);
        camera.targetTexture=rt;camera.Render();
        RenderTexture.active=rt;
        var tex=new Texture2D(1280,800,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,1280,800),0,0);tex.Apply();
        File.WriteAllBytes("../"+file+".png",tex.EncodeToPNG());
        camera.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);Destroy(tex);
    }
    IEnumerator Start(){
        DontDestroyOnLoad(gameObject);
        yield return null;
        var d=FindAnyObjectByType<Diorama>();
        Require(d && d.cam && d.sling,"scene");
        var s=d.sling;
        var c=d.cam;
        Vector2 anchor=c.WorldToScreenPoint(new Vector3(.26f,0,-12.8f));
        // Run all three cancel paths in one frame so physical mouse events cannot interfere.
        d.CheckCancel(anchor);
        Require(d.Place(anchor),"placement");
        s.Aim(Vector3.back,.8f);
        Require(s.predicted && s.predicted.GetComponent<Block>(),"forecast wall");
        yield return new WaitForSecondsRealtime(.8f);
        Capture(c,"OrbitPreview");
        yield return null;
        Capture(c,"OrbitPreview");
        var close=new GameObject("Detail").AddComponent<Camera>();
        close.transform.position=s.rig.transform.position+new Vector3(4.6f,4.8f,-6);
        close.transform.LookAt(s.rig.transform.position+Vector3.up*1.9f);
        close.fieldOfView=35;
        Capture(close,"SlingPreview");Destroy(close.gameObject);
        s.Fire();
        yield return new WaitForSecondsRealtime(1.3f);
        Require(s.actual && s.predicted==s.actual && (s.impact-s.forecast).magnitude<.015f,"trajectory");
        Require(d.holes>0 && d.holes<12,"local damage "+d.holes);
        Capture(c,"AfterImpact");
        float sw=c.pixelWidth/100f;
        Vector2 p=c.WorldToScreenPoint(new Vector3(-5.1f,2,-8.5f));
        d.Bomb(p);d.Bomb(p);d.Bomb(p);d.Bomb(p);
        Require(d.mana==40,"bomb cap");
        d.Cut(p-Vector2.right*sw*4,p+Vector2.right*sw*4);
        yield return null;
        Capture(c,"SlashPreview");
        yield return new WaitForSecondsRealtime(.5f);
        Require(GameObject.Find("Section")!=null,"split");
        Require(!d.won,"standing before the support cut");
        Vector2 post=c.WorldToScreenPoint(d.testSupport);
        d.Cut(post-Vector2.right*sw*3,post+Vector2.right*sw*3);
        yield return new WaitForSecondsRealtime(4);
        Require(d.won,"core clear");
        bool allCleared=true;
        for(int index=1;index<3;index++){
            d.ResetStage(index);
            yield return null;
            yield return null;
            d=FindAnyObjectByType<Diorama>();
            c=d.cam;
            Require(d.core.gameObject.activeSelf && d.mana==100 && !d.won && Diorama.level==index,"stage "+(index+1));
            Vector2 pinpoint=c.WorldToScreenPoint(d.testSupport);
            Capture(c,"Stage"+(index+1));
            d.Cut(pinpoint-Vector2.right*sw*3,pinpoint+Vector2.right*sw*3);
            yield return new WaitForSecondsRealtime(4);
            Debug.Log("STAGE "+(index+1)+" core position "+d.core.transform.position+" free="+!d.core.GetComponent<Rigidbody>().isKinematic);
            if(!d.won)Capture(c,"Settled"+(index+1));
            Debug.Log("CHECK stage clear "+(index+1)+" "+d.won);
            allCleared &= d.won;
        }
        d.ResetStage(0,false);
        yield return null;
        yield return null;
        Require(!Diorama.playing,"back to menu");
        if(!allCleared){EditorApplication.Exit(3);yield break;}
        Debug.Log("RUNE_SMOKE_OK");
        EditorApplication.Exit(0);
    }
}
}
#endif
