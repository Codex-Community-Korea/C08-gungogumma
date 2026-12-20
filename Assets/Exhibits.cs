using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    const int CityId=8, RoyalId=9;
    bool Workshop=>level>=5;
    bool FreePlay=>level==CityId||level==RoyalId;
    string exhibitName=>level==5?"침묵의 등대":level==6?"살아남아야 하는 다리":"두 번의 일식";
    internal Vector3 centreView;
    internal float altitude;
    internal bool gradeOnly;
    Material atmosphere;
    float entered,aspect,priorShadow;
    UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset pipeline;
    void SetExhibit(Light key){
        craftPaint=new Material(Resources.Load<Shader>("Crafted"));
        craftPaint.SetTexture("_Tooth",Art.Grain());
        craftPaint.SetFloat("_Town",FreePlay?1:0);
        if(!FreePlay){
            atmosphere=new Material(Resources.Load<Shader>("Atmosphere"));
            atmosphere.SetTexture("_Tooth",Art.Grain());atmosphere.SetFloat("_Dusk",level==7?1:0);
            var sky=Make(transform,Globe(1,Stone,36),default,default,"Cloud vault");
            var renderer=sky.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=atmosphere;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            sky.localScale=Vector3.one*160;
        }
        entered=Time.unscaledTime;
        cam.farClipPlane=FreePlay?750:370;
        key.transform.rotation=Q(FreePlay?37:45,level==6?39:-38,0);
        key.color=level==6?new Color(1,.965f,.94f):level==7?new Color(1,.79f,.61f):new Color(1,.87f,.7f);
        key.intensity=FreePlay?1.17f:1.05f;
        key.shadowStrength=.85f;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=level==7?new Color(.49f,.47f,.78f):new Color(.61f,.71f,.87f);
        RenderSettings.ambientEquatorColor=new Color(.54f,.5f,.47f);
        RenderSettings.ambientGroundColor=new Color(.39f,.31f,.29f);
        RenderSettings.fogColor=cam.backgroundColor=level==7?new Color(.38f,.29f,.55f):FreePlay?new Color(.26f,.135f,.076f):new Color(.72f,.83f,.945f);
        ShowAll();
        if(FreePlay){
            mana=0;meteors=new MeteorVisuals();
            pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            if(pipeline){priorShadow=pipeline.shadowDistance;pipeline.shadowDistance=distance+110;}
        }
    }
    void ShowAll(){
        yaw=level==5?14:0;altitude=FreePlay?50:level==5?19:level==6?21:16;
        centreView=FreePlay?V(0,1,-5):V(0,level==6?9:8.4f,0);
        cam.fieldOfView=FreePlay?32:39;aspect=cam.aspect;
        distance=FreePlay?Max(206,34+93/(Tan(16*Deg2Rad)*aspect*.88f)):level==6?31:36;
        FrameExhibit();
    }
    void FrameExhibit(){
        var rot=Q(altitude,yaw,0);
        cam.transform.SetPositionAndRotation(centreView-rot*Vector3.forward*distance,rot);
        if(FreePlay && pipeline)pipeline.shadowDistance=Max(80,distance+Min(110,distance*.61f));
        RenderSettings.fogStartDistance=distance+(FreePlay?83:12);
        RenderSettings.fogEndDistance=distance+(FreePlay?210:85);
    }
    void ExhibitOrbit(Vector2 pos,bool held,float turn,float zoom){
        if(held){yaw+=turn*3;altitude=Clamp(altitude-Input.GetAxisRaw("Mouse Y")*2.5f,FreePlay?13:4,76);}
        if(zoom!=0){
            float next=Clamp(distance*Pow(.86f,zoom),FreePlay?19:6,FreePlay?Max(310,220/cam.aspect):78);
            if(zoom>0 && Physics.Raycast(cam.ScreenPointToRay(pos),out var hit,cam.farClipPlane,FreePlay?GroundMask:1))
                centreView=Vector3.Lerp(centreView,hit.point,1-next/distance);
            else if(zoom<0)centreView=Vector3.Lerp(centreView,FreePlay?V(0,1,-5):V(0,8.4f,0),1-distance/next);
            distance=next;
        }
        if(Input.GetMouseButton(2)){
            centreView-=(cam.transform.right*Input.GetAxisRaw("Mouse X")+Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized*Input.GetAxisRaw("Mouse Y"))*distance*.012f;
            centreView.x=Clamp(centreView.x,-90,90);centreView.z=Clamp(centreView.z,-50,50);
        }
        FrameExhibit();
    }
    void ExhibitLens(){
        Shader.SetGlobalFloat("_LensEnabled",1);
        Shader.SetGlobalVector("_ExhibitLens",new Vector4(1,gradeOnly?0:FreePlay?.32f:.57f,level==6?1:level==7?.62f:.1f,0));
        var dir=Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized;
        Shader.SetGlobalVector("_LensPlane",new Vector4(dir.x,dir.z,Vector3.Dot(centreView,dir),FreePlay?Max(18,distance*.45f):24));
        Shader.SetGlobalVector("_LensTarget",new Vector4(centreView.x,centreView.y,centreView.z,FreePlay?distance*.15f:11));
        bool aiming=mode==Mode.Aim||sling.busy;
        Vector3 a=aiming?sling.start:centreView;
        Shader.SetGlobalVector("_LensLineA",new Vector4(a.x,a.y,a.z,aiming?5:0));
        Shader.SetGlobalVector("_LensLineB",aiming?sling.forecast:centreView);
    }
    void BuildExhibit(){
        if(level==RoyalId)BuildRoyal();
        else if(FreePlay)BuildCanal();
        else if(level==5)PendulumHarbor();
        else if(level==6)SnowBridge();
        else Observatory();
    }
    internal bool demo;
    internal Transform specimen;
    bool SplitCraft(Block original,Block upper,Block lower,Plane plane){
        if(FreePlay){
            if(original==stack || original==clockBody){
                bool clock=original==clockBody;
                if(clock)clockBody=upper;else stack=upper;
                var tip=upper.GetComponent<Collider>().bounds.center;
                var at=plane.ClosestPointOnPlane(tip);
                at.x=tip.x;at.z=tip.z;
                at.y=tip.y-plane.GetDistanceToPoint(tip)/Max(.15f,plane.normal.y);
                Physics.IgnoreCollision(upper.GetComponent<Collider>(),lower.GetComponent<Collider>());
                StartCoroutine(FellAfterCut(upper,plane.normal,at));
                return true;
            }
            SupportLost(original,Vector3.down);
        }else if(original.name=="Tension line"){
            // Build both trimmed rope sleeves in the original local frame.
            float h=original.GetComponent<MeshFilter>().sharedMesh.bounds.extents.y;
            var up=original.transform.up;
            float y=Clamp(-plane.GetDistanceToPoint(original.transform.position)/Vector3.Dot(plane.normal,up),-h,h);
            if(h-y>.01f)Twine(Vector3.Dot(up,plane.normal)>0?upper.transform:lower.transform,up*y,up*h,.104f);
            if(h+y>.01f)Twine(Vector3.Dot(up,plane.normal)>0?lower.transform:upper.transform,-up*h,up*y,.104f);
            if(original==mooring){demo=true;ReleasePendulum();}
            if(original==solarCord){demo=true;DropSun();}
            if(level==6 && !demo)RunModel();
        }
        return false;
    }
    IEnumerator FellAfterCut(Block b,Vector3 normal,Vector3 at){
        b.suspended=true;yield return new WaitForSeconds(Balance.Freeze);
        if(b){b.suspended=false;TipStack(b,normal,at);}
    }
    void RunModel(){
        if(demo||FreePlay)return;
        demo=true;
        StartCoroutine(level==5?SwingDemo():level==6?BridgeDemo():SunDemo());
    }
    string ExhibitHelp(){
        if(!FreePlay)return "우클릭   회전·높이     /     휠   확대     /     가운데 버튼   이동     /     E   작동 시연     /     드래그   베기";
        if(mana<5)return "마나 소진    ·    B 강화에서 마나 회복    /    R 도시 복원    ·    포인트와 강화 유지";
        if(useSpells)return mode==Mode.Aim?$"발사각 {sling.pitch:F0}°    ·    휠로 각도 조절    ·    우클릭 취소":"클릭 폭탄 30  ·  강화 15  ·  드래그 베기 15  ·  길게 당겨 투창 20   ·   Q 운석";
        if(shower)return "유성우   /   드래그로 다섯 발의 경로를 정하세요";
        if(level==RoyalId)return "별이 지는 왕도    /    Alt 드래그로 천문탑을 다리 쪽으로 쓰러뜨리세요    ·    Q 마법    ·    B 강화";
        return Time.unscaledTime-entered<8?"황혼의 운하 도시     /     누른 채 이동해 연사    ·    Shift 대운석    ·    Alt 방향    ·    Q 마법    ·    R 복원":"";
    }
    bool TickExhibit(){
        if(Abs(cam.aspect-aspect)>.008f){aspect=cam.aspect;if(FreePlay&&distance>180)ShowAll();}
        if(!FreePlay){if(Input.GetKeyDown(KeyCode.E))RunModel();return false;}
        CityMotion();
        if(Input.GetKeyDown(KeyCode.B)){ToggleShop();return true;}
        if(shop){
            if(Input.GetKeyDown(KeyCode.Escape))ToggleShop();
            return true;
        }
        if(Input.GetKeyDown(KeyCode.Q))SwitchTools();
        if(useSpells)return false;
        MeteorInput();return true;
    }
}
}
