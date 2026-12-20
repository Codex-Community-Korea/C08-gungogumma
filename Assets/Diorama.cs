using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace RuneSmash {
public partial class Diorama:MonoBehaviour {
    public Sling sling;
    public Camera cam;
    public Core core;
    public bool won;
    bool changingScene;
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
    static readonly bool preview=!Application.isEditor && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-runePreview")>=0;
    public void Start(){
        Time.timeScale=1;QualitySettings.vSyncCount=0;Application.targetFrameRate=90;
        cam=new GameObject("Orbit").AddComponent<Camera>();cam.tag="MainCamera";
        cam.fieldOfView=39;cam.nearClipPlane=.12f;cam.farClipPlane=level==1?450:295;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.29f,.2f,.19f);
        var light=new GameObject("Afternoon").AddComponent<Light>();
        light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(49,-36,0);
        light.intensity=.78f;light.color=new Color(1,.94f,.87f);light.shadows=LightShadows.Soft;
        light.shadowStrength=.69f;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.34f,.38f,.45f);
        if(Workshop)SetExhibit(light);
        if(level==0)distance=64;
        if(level==2)distance=70;
        if(level==1)yaw=-6;
        if(level==1)distance=Mathf.Clamp(35/(cam.aspect*.354f)+17,75,154);
        Orbit();
        sling=gameObject.AddComponent<Sling>();sling.Setup(cam);
        sling.onImpact=SpearHit;
        SetupAudio();
        stroke=gameObject.AddComponent<LineRenderer>();stroke.sharedMaterial=Art.Paint("FFC54A");
        stroke.startWidth=stroke.endWidth=.025f;stroke.enabled=false;
        Build();
        InitRewards();
        if(level==1)ReadyFork();
        if(!playing)MenuView();
        if(preview)
            StartCoroutine(PreviewFrames());
    }
    // Optional build check, no input automation or capture outside this game.
    static int previewStep;
    System.Collections.IEnumerator PreviewFrames(){
        void Capture(string name)=>ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.persistentDataPath,name+".png"));
        if(previewStep==0){
            yield return new WaitForSecondsRealtime(3f);
            Capture("Menu");
            yield return new WaitForEndOfFrame();yield return null;
            yield return new WaitForSecondsRealtime(.45f);
            playing=true; yaw=0;Orbit();
            yield return new WaitForSecondsRealtime(.5f);
            Capture("Game");
            yield return new WaitForEndOfFrame();yield return null;
            yield return new WaitForSecondsRealtime(.45f);
            Vector2 p=cam.WorldToScreenPoint(testSupport);
            Cut(p-Vector2.right*79,p+Vector2.right*79);
            yield return new WaitForSeconds(.29f);
            Capture("PlayerCharge");
            yield return new WaitForSeconds(.34f);
            Capture("PlayerWave");
            yield return new WaitForSeconds(.77f);
            Capture("PlayerSlash");
            float deadline=Time.time+5;
            while(!won && Time.time<deadline)yield return null;
            yield return new WaitForSecondsRealtime(.27f);
            Capture("PlayerJewel");
            yield return new WaitForSecondsRealtime(.34f);
            Capture("PlayerBreak");
            yield return new WaitForSecondsRealtime(.91f);
            Debug.Log("PLAYER first puzzle "+won);
            previewStep=1;ResetStage(0);yield break;
        }
        if(previewStep==1){
            Debug.Log("PLAYER reset "+(!won && mana==Balance.Mana && core.gameObject.activeSelf));
            previewStep=2;ResetStage(1);yield break;
        }
        if(previewStep==3){
            yield return new WaitForSecondsRealtime(.55f);
            Capture("PlayerPass");
            yield return new WaitForEndOfFrame();yield return null;
            Vector2 stop=cam.WorldToScreenPoint(testSupport);
            Pointer(stop,true,true);Pointer(stop,false,false);
            yield return new WaitForSecondsRealtime(7.4f);
            Capture("PlayerRoll");
            float timeout=Time.time+9;
            while(!won && Time.time<timeout)yield return null;
            Debug.Log("PLAYER landing "+core.transform.position);
            Debug.Log("PLAYER landslide "+(level==2 && won && rockHit && mana==70)+" stage="+(level+1)+" mana="+mana+" hit="+rockHit);
            Application.Quit();yield break;
        }
        yield return new WaitForSecondsRealtime(.5f);
        Vector2 handle=cam.WorldToScreenPoint(sling.rig.Mouth);
        Vector2 pull=handle+Vector2.right*(Balance.Tolerance+Screen.height*Balance.Pull*.60f);
        Pointer(handle,true,true);Pointer(pull,false,true);
        yield return new WaitForSecondsRealtime(.35f);
        Capture("PlayerAim");
        yield return new WaitForSecondsRealtime(.5f);
        Pointer(pull,false,false);
        yield return new WaitForSeconds(.64f);
        Capture("PlayerFlight");
        yield return new WaitForSeconds(2.11f);
        Debug.Log("PLAYER breach "+(Breached && !won && mana==80 && !unlocked));
        Pointer(handle,false,false);
        handle=cam.WorldToScreenPoint(sling.rig.Mouth);
        pull=handle+Vector2.right*(Balance.Tolerance+Screen.height*Balance.Pull*.86f);
        Pointer(handle,true,true);Pointer(pull,false,true);
        yield return new WaitForSecondsRealtime(.43f);
        Capture("PlayerBreach");
        yield return new WaitForSecondsRealtime(.4f);
        Pointer(pull,false,false);
        yield return new WaitForSeconds(1.97f);
        Debug.Log("PLAYER pin "+(unlocked && !won && !tipped && mana==60));
        Capture("PlayerUnlocked");
        yield return new WaitForSeconds(.45f);
        Vector2 line=cam.WorldToScreenPoint(cordPoint),extent=Vector2.right*Screen.height*.03f;
        Pointer(line-extent,true,true);Pointer(line+extent,false,true);Pointer(line+extent,false,false);
        yield return new WaitForSecondsRealtime(1.07f);
        Capture("PlayerLever");
        yield return new WaitForSecondsRealtime(4);
        Debug.Log("PLAYER tutorial "+(won && tipped && loaded && mana==45));
        previewStep=3;ResetStage(2);
    }
    void Orbit(){
        if(Workshop){FrameExhibit();return;}
        var rot=Quaternion.Euler(level==0?24:level==1?23:level==2?29:35,yaw,0);
        var focus=level==1?new Vector3(3.8f*Mathf.InverseLerp(142,85,distance),8.5f,0)
            :Vector3.up*(level==0?9.6f:level==2?5.8f:2.4f);
        cam.transform.SetPositionAndRotation(focus-rot*Vector3.forward*distance,rot);
        RenderSettings.fogStartDistance=distance+(level==1?19:22);
        RenderSettings.fogEndDistance=distance+(level==1?72:91);
    }
    public void ResetStage(int index,bool enter=true){
        if(changingScene)return;
        changingScene=true;
        PlayerPrefs.Save();
        playing=enter;level=enter?index:(index>=5?0:index);Time.timeScale=1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    bool Pay(int amount){
        if(Workshop&&!FreePlay)return true;
        if(mana<amount){notice="마나가 부족합니다";expires=Time.time+1;return false;}
        mana-=amount;return true;
    }
    public bool Place(Vector2 screen){
        var ray=cam.ScreenPointToRay(screen);
        if(!Physics.Raycast(ray,out var hit,cam.farClipPlane,1)||hit.normal.y<.55f||hit.collider.GetComponent<Roller>()||
           Mathf.Abs(hit.point.x)>(FreePlay?90:level==1?62:Balance.Board/2)||Mathf.Abs(hit.point.z)>(FreePlay?50:level==1?34:Balance.Board/2))return false;
        sling.Place(hit.point);return true;
    }
    public void CancelCast(){
        if(mode==Mode.Idle || mode==Mode.Cancelled)return;
        sling.Cancel(); stroke.enabled=false;mode=Mode.Cancelled;
        notice="시전 취소"; expires=Time.time+.6f;
    }
    void OnApplicationFocus(bool active){if(!active&&sling&&!preview){CancelCast();if(Workshop)StopVolley();}}
    void Update(){
        if(changingScene)return;
        if(!playing){
            MenuView();
            if(preview)return;
            if(Input.GetKeyDown(KeyCode.B)||shop&&Input.GetKeyDown(KeyCode.Escape)){ToggleShop();return;}
            if(shop)return;
            if(Input.GetKeyDown(KeyCode.K)){ResetStage(RoyalId);return;}
            if(Input.GetKeyDown(KeyCode.C)){ResetStage(CityId);return;}
            for(int k=0;k<3;k++)if(Input.GetKeyDown(KeyCode.F6+k)){ResetStage(5+k);return;}
            for(int i=0;i<5;i++)
                if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){ResetStage(i);return;}
            if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))ResetStage(level);
            return;
        }
        if(!preview && Input.GetKeyDown(KeyCode.M)){ResetStage(level,false);return;}
        if(!preview && Input.GetKeyDown(KeyCode.R)){ResetStage(level);return;}
        TickFracture();
        if(won){
            float t=Time.unscaledTime-winTime;
            cam.fieldOfView=Mathf.SmoothStep(39,29,Mathf.Clamp01(t*2.1f));
            cam.transform.rotation=Quaternion.Slerp(cam.transform.rotation,Quaternion.LookRotation(goal-cam.transform.position),1-Mathf.Exp(-Time.unscaledDeltaTime*10));
            if(t>=1){Time.timeScale=1;if(!preview && Input.GetKeyDown(KeyCode.Space))ResetStage(level>=2?0:level+1);}
            return;
        }
        TickBombs();
        if(!Workshop)UpdateGoal();
        else if(TickExhibit())return;
        if(preview)return;
        Pointer(Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),
            Input.GetMouseButtonDown(1),Input.GetMouseButton(1),Input.GetKeyDown(KeyCode.Escape),
            Input.GetAxisRaw("Mouse X"),Input.mouseScrollDelta.y,
            (Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.W)?1:0)-
            (Input.GetKey(KeyCode.DownArrow)||Input.GetKey(KeyCode.S)?1:0));
    }
    internal void Pointer(Vector2 now,bool down,bool held,bool rightDown=false,bool rightHeld=false,
                          bool escape=false,float turn=0,float zoom=0,float tilt=0){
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
            if(Workshop){ExhibitOrbit(now,rightHeld,turn,zoom);if(rightHeld)return;}
            else if(rightHeld){yaw+=turn*4;Orbit();return;}
            if(!Workshop){distance=Mathf.Clamp(distance-zoom*(level==1?3.5f:2),25,level==1?210:108);Orbit();}
            if(level==1 && !sling.busy && !sling.rig.gameObject.activeSelf && mana>=Balance.Spear)ReadyFork();
            if(down&&!sling.busy&&!OverButtons(now)){press=now;started=Time.time;mode=Mode.Wait;
                if(level==1 && mana>=Balance.Spear && OnFork(now))mode=Mode.Aim;}
            return;
        }
        Vector2 d=now-press;
        if(mode==Mode.Wait){
            if(level>0&&Time.time-started>=Balance.Hold){
                if(((!Workshop||FreePlay) && mana<Balance.Spear)||!Place(press)){
                    notice=(!Workshop||FreePlay) && mana<Balance.Spear?"마나가 부족합니다":"평평한 곳을 길게 누르세요";expires=Time.time+1.3f;mode=Mode.Idle;return;
                }
                mode=Mode.Aim;
            }else if(d.magnitude>Balance.Tolerance)mode=Mode.Cut;
        }
        if(mode==Mode.Aim){
            sling.AdjustPitch(zoom*Balance.WheelDegrees+tilt*32*Time.deltaTime);
            Vector3 pull=cam.transform.right*d.x+Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized*d.y;
            if(level==1 && sling.rig.transform.position==hillPad && Vector3.Angle(pull,Vector3.right)<8)pull=Vector3.right*pull.magnitude;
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
            }else if(mode==Mode.Cut && d.magnitude>Balance.Tolerance)Cut(press,now);
            else if(mode==Mode.Wait&&level>0)Bomb(now);
            mode=Mode.Idle;stroke.enabled=false;
        }
    }

}
}
