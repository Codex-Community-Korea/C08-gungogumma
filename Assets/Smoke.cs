#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using UnityEditor;
using System.IO;
namespace RuneSmash {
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
        yield return null;
        var d=FindFirstObjectByType<Diorama>();
        Require(d && d.cam && d.sling,"scene");
        var s=d.sling;
        var c=d.cam;
        Vector2 anchor=c.WorldToScreenPoint(new Vector3(0,0,-12));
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
        float sw=c.pixelWidth/100f;
        Vector2 p=c.WorldToScreenPoint(new Vector3(-5.1f,2,-6.5f));
        d.Bomb(p);d.Bomb(p);d.Bomb(p);d.Bomb(p);
        Require(d.mana==40,"bomb cap");
        d.Cut(p-Vector2.right*sw*4,p+Vector2.right*sw*4);
        yield return new WaitForSecondsRealtime(.5f);
        Require(GameObject.Find("Section")!=null,"split");
        Vector2 post=c.WorldToScreenPoint(new Vector3(0,2,2));
        d.Cut(post-Vector2.right*sw*3,post+Vector2.right*sw*3);
        yield return new WaitForSecondsRealtime(4);
        Require(d.won,"core clear");
        Debug.Log("RUNE_SMOKE_OK");
        EditorApplication.Exit(0);
    }
}
}
#endif
