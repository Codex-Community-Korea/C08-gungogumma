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
    float yaw, distance=46, started, winTime, expires;
    string notice="";
    Vector2 press;
    enum Mode { Idle,Wait,Cut,Aim }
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
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.34f,.38f,.45f);
        Orbit();
        sling=gameObject.AddComponent<Sling>();sling.Setup(cam);
        sling.onImpact=(hit,force)=>{
            var b=hit.collider.GetComponent<Block>();
            if(b)Knock(b,force,hit.point);
            Burst(hit.point,"FFC54A",10);
        };
        stroke=gameObject.AddComponent<LineRenderer>();stroke.sharedMaterial=Art.Paint("FFC54A");
        stroke.startWidth=stroke.endWidth=.025f;stroke.enabled=false;
        Build();
    }
    void Orbit(){
        var rot=Quaternion.Euler(35,yaw,0);
        cam.transform.SetPositionAndRotation(new Vector3(0,2.4f,0)-rot*Vector3.forward*distance,rot);
    }
    void ResetStage(int index){
        playing=true;level=index%3;Time.timeScale=1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    bool Pay(int amount){
        if(mana<amount){notice="NOT ENOUGH MANA";expires=Time.time+1;return false;}
        mana-=amount;return true;
    }
    public bool Place(Vector2 screen){
        var ray=cam.ScreenPointToRay(screen);
        if(!Physics.Raycast(ray,out var hit,130,1)||hit.normal.y<.55f||Mathf.Max(Mathf.Abs(hit.point.x),Mathf.Abs(hit.point.z))>15)return false;
        sling.Place(hit.point);return true;
    }
    void Update(){
        if(Input.GetKeyDown(KeyCode.R)){ResetStage(level);return;}
        if(!playing){
            if(Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0))playing=true;
            return;
        }
        if(won){
            float t=Time.unscaledTime-winTime;
            cam.fieldOfView=Mathf.Lerp(39,35,Mathf.Clamp01(t*4));
            cam.transform.rotation=Quaternion.Slerp(cam.transform.rotation,Quaternion.LookRotation(goal-cam.transform.position),Time.unscaledDeltaTime*4);
            if(t>=1){Time.timeScale=1;if(Input.GetKeyDown(KeyCode.Space))ResetStage(level+1);}
            return;
        }
        TickBombs();
        if(Input.GetKeyDown(KeyCode.Escape)){mode=Mode.Idle;if(!sling.busy)sling.Cancel();stroke.enabled=false;}
        Vector2 now=Input.mousePosition;
        if(mode==Mode.Idle){
            if(Input.GetMouseButton(1)){yaw+=Input.GetAxisRaw("Mouse X")*4;Orbit();return;}
            distance=Mathf.Clamp(distance-Input.mouseScrollDelta.y*2,25,57);Orbit();
            if(Input.GetMouseButtonDown(0)&&!sling.busy){press=now;started=Time.time;mode=Mode.Wait;}
            return;
        }
        Vector2 d=now-press;
        if(mode==Mode.Wait){
            if(level>0&&Time.time-started>=Balance.Hold){
                if(mana<Balance.Spear||!Place(press)){
                    notice=mana<Balance.Spear?"NOT ENOUGH MANA":"HOLD ON A FLAT SURFACE";expires=Time.time+1.3f;mode=Mode.Idle;return;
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
        if(!Input.GetMouseButton(0)){
            if(mode==Mode.Aim){
                if(sling.power>.01f && Pay(Balance.Spear))sling.Fire();else sling.Cancel();
            }else if(mode==Mode.Cut && d.magnitude>Balance.Tolerance && (level==0||Pay(Balance.Cut)))Cut(press,now);
            else if(mode==Mode.Wait&&level>0)Bomb(now);
            mode=Mode.Idle;stroke.enabled=false;
        }
    }
    void OnGUI(){
        float w=Screen.width,h=Screen.height;
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
        void Text(string label,float center,float top,int size,Color c){
            style.fontSize=size;
            var rect=new Rect(center-w/2,top-size,w,size*2);
            style.normal.textColor=new Color(.06f,.08f,.14f,.83f);
            GUI.Label(rect,label,style);rect.y-=2;style.normal.textColor=c;GUI.Label(rect,label,style);
        }
        var gold=new Color(1,.84f,.43f);
        if(!playing){
            Text("R U N E    S M A S H",w/2,h*.22f,Mathf.RoundToInt(h*.064f),Color.white);
            Text("BREAK THE CORE WITH FALLING STONE",w/2,h*.29f,17,gold);
            Text("CLICK   TO   PLAY",w/2,h*.81f,24,Color.white);return;
        }
        if(won){
            Text("CORE   SHATTERED",w/2,h*.25f,36,gold);
            if(Time.unscaledTime-winTime>1)Text(level<2?"SPACE    /    NEXT STAGE":"SPACE    /    PLAY AGAIN",w/2,h*.77f,20,Color.white);
            return;
        }
        Text($"0{level+1}    /    {stage.name}",w/2,32,22,Color.white);
        Text(level==0?"SLICE   ·   UNLIMITED":$"MANA    {mana}    /    100",w/2,61,16,gold);
        Text(level==0?"DRAG   Slice     /     RMB   Orbit     /     SCROLL   Zoom     /     R   Reset":
            "DRAG   Slice 15     /     HOLD   Sling 20     /     TAP   Bomb 30     /     RMB   Orbit     /     R   Reset",w/2,h-28,Mathf.Clamp((int)(w/76),11,18),Color.white);
        if(Time.time<expires)Text(notice,w/2,h-63,17,gold);
        if(Physics.Linecast(cam.transform.position,goal,out var cover,1)&&cover.collider.gameObject!=core.gameObject){
            var sc=cam.WorldToScreenPoint(goal);Text("◇",sc.x,h-sc.y,26,Color.cyan);
        }
    }
}
}
