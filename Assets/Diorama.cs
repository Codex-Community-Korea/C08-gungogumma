using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama:MonoBehaviour {
    public Sling sling;
    public Camera cam;
    public Core core;
    public bool won;
    public static int level;
    public static bool playing;
    public int mana=Balance.Mana;
    float yaw, distance=58, started, winTime, expires;
    string notice="";
    Vector2 press;
    enum Mode { Idle,Wait,Cut,Aim,Cancelled }
    Mode mode;
    LineRenderer stroke;
    Vector3 goal;
    public void Start(){
        Time.timeScale=1;QualitySettings.vSyncCount=0;Application.targetFrameRate=90;
        cam=new GameObject("Orbit").AddComponent<Camera>();cam.tag="MainCamera";
        cam.fieldOfView=39;cam.nearClipPlane=.12f;cam.farClipPlane=180;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.29f,.2f,.19f);
        var light=new GameObject("Afternoon").AddComponent<Light>();
        light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(49,-36,0);
        light.intensity=.78f;light.color=new Color(1,.94f,.87f);light.shadows=LightShadows.Soft;
        light.shadowStrength=.69f;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.34f,.38f,.45f);
        Orbit();
        sling=gameObject.AddComponent<Sling>();sling.Setup(cam);
        sling.onImpact=SpearHit;
        SetupAudio();
        stroke=gameObject.AddComponent<LineRenderer>();stroke.sharedMaterial=Art.Paint("FFC54A");
        stroke.startWidth=stroke.endWidth=.025f;stroke.enabled=false;
        Build();
        if(!playing)MenuView();
        if(!Application.isEditor && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-runePreview")>=0)
            StartCoroutine(PreviewFrames());
    }
    // Optional build check, no input automation or capture outside this game.
    System.Collections.IEnumerator PreviewFrames(){
        for(int i=0;i<2;i++){
            yield return new WaitForSecondsRealtime(.8f);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.persistentDataPath,i==0?"Menu.png":"Game.png"));
            yield return new WaitForSecondsRealtime(.7f);
            playing=true;
            yaw=28;Orbit();
        }
        Application.Quit();
    }
    void Orbit(){
        var rot=Quaternion.Euler(35,yaw,0);
        cam.transform.SetPositionAndRotation(new Vector3(0,2.4f,0)-rot*Vector3.forward*distance,rot);
    }
    public void ResetStage(int index,bool enter=true){
        playing=enter;level=index%3;Time.timeScale=1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    bool Pay(int amount){
        if(mana<amount){notice="마나가 부족합니다";expires=Time.time+1;return false;}
        mana-=amount;return true;
    }
    public bool Place(Vector2 screen){
        var ray=cam.ScreenPointToRay(screen);
        if(!Physics.Raycast(ray,out var hit,130,1)||hit.normal.y<.55f||Mathf.Max(Mathf.Abs(hit.point.x),Mathf.Abs(hit.point.z))>Balance.Board/2)return false;
        sling.Place(hit.point);return true;
    }
    public void CancelCast(){
        if(mode==Mode.Idle || mode==Mode.Cancelled)return;
        sling.Cancel(); stroke.enabled=false;mode=Mode.Cancelled;
        notice="시전 취소"; expires=Time.time+.6f;
    }
    void OnApplicationFocus(bool active){if(!active&&sling)CancelCast();}
    void Update(){
        if(!playing){
            MenuView();
            for(int i=0;i<3;i++)
                if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){ResetStage(i);return;}
            if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))ResetStage(level);
            return;
        }
        if(Input.GetKeyDown(KeyCode.M)){ResetStage(level,false);return;}
        if(Input.GetKeyDown(KeyCode.R)){ResetStage(level);return;}
        if(won){
            float t=Time.unscaledTime-winTime;
            cam.fieldOfView=Mathf.Lerp(39,35,Mathf.Clamp01(t*4));
            cam.transform.rotation=Quaternion.Slerp(cam.transform.rotation,Quaternion.LookRotation(goal-cam.transform.position),Time.unscaledDeltaTime*4);
            if(t>=1){Time.timeScale=1;if(Input.GetKeyDown(KeyCode.Space))ResetStage(level+1);}
            return;
        }
        TickBombs();
        UpdateGoal();
        Pointer(Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),
            Input.GetMouseButtonDown(1),Input.GetMouseButton(1),Input.GetKeyDown(KeyCode.Escape),
            Input.GetAxisRaw("Mouse X"),Input.mouseScrollDelta.y);
    }
    internal void Pointer(Vector2 now,bool down,bool held,bool rightDown=false,bool rightHeld=false,
                          bool escape=false,float turn=0,float zoom=0){
        if(mode==Mode.Cancelled){
            if(!held&&!rightHeld)mode=Mode.Idle;
            return;
        }
        if(escape){
            if(mode!=Mode.Idle)CancelCast();else ResetStage(level,false);
            return;
        }
        if(mode!=Mode.Idle && (rightDown||rightHeld)){CancelCast();return;}
        if(mode==Mode.Idle&&down&&(rightDown||rightHeld)){
            mode=Mode.Cancelled;return;
        }
        if(mode==Mode.Idle){
            if(rightHeld){yaw+=turn*4;Orbit();return;}
            distance=Mathf.Clamp(distance-zoom*2,25,80);Orbit();
            if(down&&!sling.busy&&!OverButtons(now)){press=now;started=Time.time;mode=Mode.Wait;}
            return;
        }
        Vector2 d=now-press;
        if(mode==Mode.Wait){
            if(level>0&&Time.time-started>=Balance.Hold){
                if(mana<Balance.Spear||!Place(press)){
                    notice=mana<Balance.Spear?"마나가 부족합니다":"평평한 곳을 길게 누르세요";expires=Time.time+1.3f;mode=Mode.Idle;return;
                }
                mode=Mode.Aim;
            }else if(d.magnitude>Balance.Tolerance)mode=Mode.Cut;
        }
        if(mode==Mode.Aim){
            Vector3 pull=cam.transform.right*d.x+Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized*d.y;
            sling.Aim(pull,Mathf.Max(0,d.magnitude-Balance.Tolerance)/(Screen.height*Balance.Pull));
        }
        if(mode==Mode.Cut){
            stroke.enabled=true;
            stroke.SetPosition(0,cam.ScreenToWorldPoint(new Vector3(press.x,press.y,4)));
            stroke.SetPosition(1,cam.ScreenToWorldPoint(new Vector3(now.x,now.y,4)));
        }
        if(!held){
            if(mode==Mode.Aim){
                if(sling.power>.01f && Pay(Balance.Spear))sling.Fire();else sling.Cancel();
            }else if(mode==Mode.Cut && d.magnitude>Balance.Tolerance && (level==0||Pay(Balance.Cut)))Cut(press,now);
            else if(mode==Mode.Wait&&level>0)Bomb(now);
            mode=Mode.Idle;stroke.enabled=false;
        }
    }

}
}
