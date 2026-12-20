#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using UnityEditor;
using System.IO;
namespace RuneSmash {
public partial class Diorama {
    // Standalone wall fixture on the tutorial's empty plaza. Never added to a player scene.
    internal float SocketError=>deck ? Vector3.Distance(crystal.position,deck.transform.position+deck.transform.rotation*mountOffset) : float.PositiveInfinity;
    internal void NudgeSocket(float phase){
        deck.transform.localRotation=Quaternion.Euler(3*Mathf.Sin(phase),0,4*Mathf.Cos(phase));
    }
    internal void WallFixture(){
        Rampart(-11,.5f,13.85f,4,true);Rampart(11,.5f,13.85f,4,true);
        Rampart(0,9,18.85f,4);Rampart(0,-8,18.85f,5);
        Physics.SyncTransforms();
    }
    internal void SlashView(float angle,float range=50){
        yaw=angle;distance=range;Orbit();
    }
    internal void CheckCancel(Vector2 origin){
        var initial=cam.transform.rotation;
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
        var before=cam.transform.position;
        Pointer(origin,true,true);started-=Balance.Hold+.05f;
        Vector2 pull=origin+Vector2.down*Screen.height*.18f;
        Pointer(pull,false,true);
        float startHeight=sling.forecast.y;
        Pointer(pull,false,true,zoom:3);
        float high=sling.forecast.y;
        Pointer(pull,false,true,zoom:-6);
        bool pitched=high>startHeight && startHeight>sling.forecast.y && cam.transform.position==before;
        Debug.Log($"CHECK elevation {sling.forecast.y:F2} < {startHeight:F2} < {high:F2} no zoom {pitched}");
        if(!pitched)EditorApplication.Exit(6);
        Pointer(pull,false,true,true,true);Pointer(origin,false,false);
        Pointer(origin,false,false,true,true,false,7);
        bool orbiting=initial!=cam.transform.rotation;
        Pointer(origin,false,false,false,true,false,-7);
        if(!orbiting||initial!=cam.transform.rotation)EditorApplication.Exit(5);
        Debug.Log("CHECK orbit restored True");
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
    void RequireMount(Diorama d){
        if(d.SocketError>.01f)Require(false,"socket follows pedestal");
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
    IEnumerator WallStroke(Diorama d,Vector3 start,Vector3 finish,string label){
        Camera c=d.cam;
        Vector2 a=c.WorldToScreenPoint(start),b=c.WorldToScreenPoint(finish);
        Vector2 drag=(b-a).normalized;
        d.Cut(a,b);
        var fragments=new System.Collections.Generic.Dictionary<Block,Vector3>();
        foreach(var piece in FindObjectsByType<Block>())
            if(piece.suspended)fragments.Add(piece,piece.GetComponent<Collider>().bounds.center);
        int moving=0,up=0,down=0;
        var across=new Vector2(-drag.y,drag.x);
        float travel=0,along=0;
        yield return new WaitForSeconds(Balance.Freeze+.24f);
        foreach(var item in fragments){
            var center=item.Key.GetComponent<Collider>().bounds.center;
            var shift=center-item.Value;
            travel+=shift.magnitude;
            float progress=Vector2.Dot(drag,(Vector2)(c.WorldToScreenPoint(center)-c.WorldToScreenPoint(item.Value)))/c.pixelHeight;
            along+=progress;
            float separation=Vector2.Dot(across,(Vector2)(c.WorldToScreenPoint(center)-c.WorldToScreenPoint(item.Value)))/c.pixelHeight;
            if(shift.magnitude>.45f)moving++;
            if(separation>.006f)up++;
            if(separation<-.006f)down++;
        }
        Debug.Log($"WALL {label} moving={moving}/{fragments.Count} sides={up}/{down} mean travel={travel/fragments.Count:F3}m projected={along/fragments.Count:P2}");
        Capture(c,"Wall"+label);
        Require(fragments.Count>=3 && moving*2>=fragments.Count && up>0 && down>0 && travel>fragments.Count*.8f,"stroke "+label);
        yield return new WaitForSeconds(.6f);
    }
    IEnumerator Start(){
        DontDestroyOnLoad(gameObject);
        yield return null;
        var d=FindAnyObjectByType<Diorama>();
        Require(d && d.cam && d.sling,"scene");
        d.WallFixture();d.SlashView(0,58);
        var s=d.sling;
        var c=d.cam;
        Vector2 anchor=c.WorldToScreenPoint(new Vector3(3.35f,0,-12.44f));
        bool sealedWall=true;
        float minDepth=1,maxDepth=0;
        for(float x=-9.28f;x<9.31f;x+=.12f)for(float y=.14f;y<4.73f;y+=.12f){
            if(!Physics.Raycast(new Vector3(x,y,-9),Vector3.forward,out var face,2,1)||
               !Physics.Raycast(new Vector3(x,y,-7),Vector3.back,out var back,2,1)){
                sealedWall=false;break;
            }
            float thickness=2-face.distance-back.distance;
            minDepth=Mathf.Min(minDepth,thickness);
            maxDepth=Mathf.Max(maxDepth,thickness);
        }
        Require(sealedWall&&minDepth>.44f&&maxDepth<.56f,$"solid stone wall depth {minDepth:F3}..{maxDepth:F3}");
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
        var detail=new GameObject("Breach view").AddComponent<Camera>();
        detail.transform.position=s.forecast+new Vector3(4,2.8f,-7);
        detail.transform.LookAt(s.forecast);detail.fieldOfView=32;
        Capture(detail,"StoneDetail");
        s.Fire();
        for(int frame=0;frame<120 && !s.actual;frame++)yield return null;
        yield return new WaitForSecondsRealtime(.063f);
        Capture(detail,"Pierce");
        yield return new WaitForSecondsRealtime(1.25f);
        Capture(detail,"Breach");Destroy(detail.gameObject);
        Require(s.actual && s.predicted==s.actual && (s.impact-s.forecast).magnitude<.015f,"trajectory");
        Require(s.breaches==1 && s.tipPosition.z>s.impact.z+2,"pierced through "+s.breaches);
        Require(d.holes>0 && d.holes<=2,"local damage "+d.holes);
        Vector3 through=(s.velocity+Sling.Gravity*((s.impact.z-s.start.z)/s.velocity.z)).normalized;
        Require(!Physics.SphereCast(s.impact-through*.5f,Sling.Radius,through,out _,1.6f,1),"open bore");
        Require(!Physics.Raycast(s.impact-through*.5f+Vector3.right*.64f,through,1.6f,1),"enlarged bore");
        Require(Physics.Raycast(s.impact-through*.5f+Vector3.right*1.18f,through,1.6f,1),"intact rim");
        Capture(c,"AfterImpact");
        float sw=c.pixelWidth/100f;
        Vector2 p=c.WorldToScreenPoint(new Vector3(-5.1f,2,-8.5f));
        d.Bomb(p);d.Bomb(p);d.Bomb(p);d.Bomb(p);
        Require(d.mana==40,"bomb cap");
        yield return null;
        var charge=GameObject.Find("Charge");
        Require(charge && charge.transform.Find("Ember") && charge.transform.Find("Rose glass") && charge.GetComponent<Light>(),"two layer bomb");
        var inspect=new GameObject("Inspect").AddComponent<Camera>();
        inspect.transform.position=charge.transform.position+new Vector3(1,1.9f,-5);
        inspect.transform.LookAt(charge.transform);inspect.fieldOfView=34;
        Capture(inspect,"BombDetail");Destroy(inspect.gameObject);
        d.Cut(p-Vector2.right*sw*4,p+Vector2.right*sw*4);
        yield return null;
        Capture(c,"SlashPreview");
        yield return new WaitForSecondsRealtime(.5f);
        Require(GameObject.Find("Section")!=null,"split");
        Require(!d.won,"standing before the support cut");
        d.ResetStage(0);
        yield return null;yield return null;
        d=FindAnyObjectByType<Diorama>();c=d.cam;
        d.bypassLens=true;Capture(c,"WizardRaw");d.bypassLens=false;Capture(c,"Wizard");
        for(int tick=0;tick<55;tick++){
            d.NudgeSocket(tick*.52f);
            yield return new WaitForFixedUpdate();
            RequireMount(d);
        }
        Require(!d.won && d.core.GetComponent<Rigidbody>().isKinematic,"vibration retains core");
        d.ResetStage(0);yield return null;yield return null;
        d=FindAnyObjectByType<Diorama>();c=d.cam;
        var cutaway=new GameObject("Jewel detail").AddComponent<Camera>();
        var cut=d.core.transform.Find("Lozenge cut");
        var stone=cut.GetComponent<MeshFilter>().sharedMesh;
        Require(stone==d.core.GetComponent<MeshCollider>().sharedMesh && stone.bounds.size.z>stone.bounds.size.x*.65f,
            "solid crystal mesh");
        Quaternion jewelRotation=cut.rotation;
        var jewelMeshes=cut.GetComponentsInChildren<MeshFilter>();
        // Keep an untransformed mesh snapshot next to the smoke-test camera captures.
        using(var writer=new BinaryWriter(File.Create("../JewelMesh.bin"))){
            foreach(var part in jewelMeshes){
                Mesh m=part.sharedMesh;
                var pts=m.vertices;var ns=m.normals;var uv=m.uv;
                writer.Write(m.vertexCount);
                for(int k=0;k<pts.Length;k++){
                    writer.Write(pts[k].x);writer.Write(pts[k].y);writer.Write(pts[k].z);
                    writer.Write(ns[k].x);writer.Write(ns[k].y);writer.Write(ns[k].z);
                    writer.Write((int)uv[k].x);
                }
            }
        }
        d.SlashView(90,64);yield return null;yield return null;
        Require(Quaternion.Angle(jewelRotation,cut.rotation)<.01f && cut.localScale==Vector3.one,"world-fixed jewel on orbit");
        d.SlashView(0,64);yield return null;
        cutaway.fieldOfView=34;
        void Detail(string name,float yaw){
            cutaway.transform.rotation=cut.rotation*Quaternion.Euler(0,yaw,0);
            cutaway.transform.position=cut.position-cutaway.transform.forward*5;
            Capture(cutaway,name);
        }
        Detail("Jewel",0);Detail("JewelAngle",43);Detail("JewelSide",90);Detail("JewelBack",180);
        Destroy(cutaway.gameObject);
        Vector2 post=c.WorldToScreenPoint(d.testSupport);
        d.Cut(post-Vector2.right*sw*7,post+Vector2.right*sw*7);
        Require(d.toppling,"tower cut");
        yield return new WaitForSeconds(.29f);
        Require(d.waves>0 && d.core.transform.position.y>25,"held wave");
        Capture(c,"Held");
        yield return new WaitForSeconds(.34f);
        Capture(c,"Released");
        yield return new WaitForSeconds(.72f);
        Capture(c,"Topple");
        Require(!d.towerLanded && d.releasedBands==0 && d.SocketError<.05f,"intact before landing");
        float until=Time.time+5;
        while(!d.won && Time.time<until)yield return null;
        yield return new WaitForSecondsRealtime(.27f);Capture(c,"FinishJewel");
        yield return new WaitForSecondsRealtime(.34f);Capture(c,"FinishBurst");
        yield return new WaitForSecondsRealtime(.94f);
        if(!d.won)Capture(c,"Settled1");
        Debug.Log($"CHECK core clear {d.won} at {d.core.transform.position}");
        Debug.Log("CHECK impact bands "+d.releasedBands+" ground "+d.towerLanded);
        bool allCleared=d.towerLanded && d.releasedBands>1 && d.won && d.core.transform.position.y<10 && d.core.transform.position.z>3;
        Debug.Log("CHECK tower tipped along normal "+allCleared);
        d.ResetStage(0);yield return null;yield return null;
        d=FindAnyObjectByType<Diorama>();c=d.cam;
        // Reproduce the rising diagonal from the screen recording in normalized coordinates.
        d.Cut(c.ViewportToScreenPoint(new Vector3(.407f,.205f)),c.ViewportToScreenPoint(new Vector3(.651f,.833f)));
        yield return new WaitForSeconds(.78f);
        Capture(c,"DiagonalSplit");
        Debug.Log("CHECK diagonal socket error="+d.SocketError+" position="+d.core.transform.position);
        Require(!d.won && !d.towerLanded && d.SocketError<.05f && d.core.transform.position.x<-2,"diagonal keeps mount");
        yield return new WaitForSeconds(1.1f);
        Capture(c,"DiagonalFall");
        Require(!d.won || d.core.transform.position.y<12,"no false tower win");
        until=Time.time+6;
        while(!d.towerLanded && Time.time<until)yield return null;
        Capture(c,"DiagonalImpact");
        yield return new WaitForSeconds(.24f);
        Capture(c,"DiagonalBreak");
        Debug.Log($"CHECK diagonal ground {d.towerLanded} bands={d.releasedBands} gem={d.core.transform.position}");
        Require(d.towerLanded && d.releasedBands>1 && d.core.transform.position.y<17,"diagonal landing and staged fracture");
        d.ResetStage(0);yield return null;yield return null;
        d=FindAnyObjectByType<Diorama>();c=d.cam;
        d.Cut(c.ViewportToScreenPoint(new Vector3(.41f,.20f)),c.ViewportToScreenPoint(new Vector3(.74f,.60f)));
        yield return new WaitForSeconds(1.32f);
        Capture(c,"TowerFlight");
        Debug.Log($"CHECK shallow airborne gem={d.core.transform.position} socket={d.SocketError}");
        Require(d.toppling && !d.towerLanded && d.releasedBands==0 && d.SocketError<.05f,"shallow diagonal whole");
        until=Time.time+6;
        while(!d.towerLanded && Time.time<until)yield return null;
        Capture(c,"TowerContact");
        yield return new WaitForSeconds(.24f);
        Capture(c,"TowerFracture");
        Debug.Log($"CHECK shallow ground {d.towerLanded} bands={d.releasedBands} gem={d.core.transform.position}");
        Require(d.towerLanded && d.releasedBands>1,"shallow diagonal impact");
        yield return new WaitForSeconds(.49f);
        Capture(c,"TowerDebris");
        for(int index=1;index<3;index++){
            d.ResetStage(index);
            yield return null;
            yield return null;
            d=FindAnyObjectByType<Diorama>();
            c=d.cam;
            Require(d.core.gameObject.activeSelf && d.mana==100 && !d.won && Diorama.level==index,"stage "+(index+1));
            Vector2 pinpoint=c.WorldToScreenPoint(d.testSupport);
            Capture(c,"Stage"+(index+1));
            if(index==1){
                var front=GameObject.Find("Keep front");
                Require(front && front.GetComponent<Collider>().bounds.size.z<.3f,"thin keep wall");
                var roomCam=new GameObject("Cutaway").AddComponent<Camera>();
                roomCam.transform.position=new Vector3(-23.4f,7.58f,-7.68f);
                roomCam.transform.LookAt(new Vector3(-23.4f,7.16f,-1.2f));
                roomCam.fieldOfView=45;
                Capture(roomCam,"Study");Destroy(roomCam.gameObject);
                Require(Vector3.Distance(d.core.transform.position,new Vector3(-16,13.57f,-2))<.1f,"gem on lever seat");
                var fork=d.sling;
                Vector2 handle=c.WorldToScreenPoint(fork.rig.Mouth);
                Vector2 draw=handle+Vector2.right*(Balance.Tolerance+c.pixelHeight*Balance.Pull*.60f);
                d.Pointer(handle,true,true);d.Pointer(draw,false,true);
                Debug.Log("CHECK aimed "+fork.forecast+" at "+fork.predicted);
                d.bypassLens=true;Capture(c,"HillRaw");d.bypassLens=false;Capture(c,"HillAim");
                Require(Physics.Linecast(c.transform.position,d.core.transform.position,out var cover,1) &&
                    cover.collider.GetComponent<Block>()==d.screenWall,"shield hides gem");
                Require(fork.predicted && fork.predicted.GetComponent<Block>()==d.barricade,"first shot at gate");
                d.Pointer(draw,false,false);
                Require(fork.busy && d.mana==80,"first shot cost");
                yield return new WaitForSeconds(2.75f);
                Require(d.Breached && !d.won && !d.unlocked,"pin remains locked");
                d.Pointer(handle,false,false);
                handle=c.WorldToScreenPoint(fork.rig.Mouth);
                draw=handle+Vector2.right*(Balance.Tolerance+c.pixelHeight*Balance.Pull*.86f);
                d.Pointer(handle,true,true);d.Pointer(draw,false,true);
                Debug.Log("CHECK second aim "+fork.forecast+" at "+fork.predicted);
                Capture(c,"GateOpen");
                Require(fork.predicted && fork.predicted==fork.pin,"second shot at pin");
                d.Pointer(draw,false,false);
                Require(fork.busy && d.mana==60,"second shot cost");
                var predicted=fork.forecast;
                yield return new WaitForSeconds(1.7f);
                Require(!fork.busy && Vector3.Distance(fork.impact,predicted)<.25f,"siege point of impact");
                Require(d.unlocked && !d.won && !d.tipped && !d.loaded,"pin alone cannot win");
                Vector2 line=c.WorldToScreenPoint(d.cordPoint),extent=Vector2.right*c.pixelHeight*.03f;
                Capture(c,"Unlocked");
                d.Pointer(line-extent,true,true);d.Pointer(line+extent,false,true);d.Pointer(line+extent,false,false);
                yield return new WaitForSeconds(.89f);
                Capture(c,"Lever");
                yield return new WaitForSeconds(.75f);
                Debug.Log($"CHECK bell loaded={d.loaded} rotation={d.Turn} tipped={d.tipped} position={d.core.transform.position}");
                Require(d.loaded && d.tipped && d.mana==45,"bell trips lever");
            }else{
                var rock=d.rollers[1];
                Vector2 mark=c.WorldToScreenPoint(rock.transform.position);
                var half=Vector2.right*c.pixelHeight*.017f;
                d.Cut(mark-half,mark+half);
                d.Bomb(mark);
                Require(rock && !rock.GetComponent<Block>() && rock.body.isKinematic && rock.stop && !rock.stop.falling && d.mana==100,"boulder immune");
                d.Bomb(pinpoint);
                Require(d.mana==70,"rune charged");
                yield return new WaitForSecondsRealtime(.8f);
                Capture(c,"LitRune");
                yield return new WaitForSecondsRealtime(6.7f);
                d.bypassLens=true;Capture(c,"RollingRaw");d.bypassLens=false;Capture(c,"Rolling");
                Require(d.movingStones>=20,"scree release");
                Debug.Log($"CHECK rolling {rock.transform.position} kinematic={rock.body.isKinematic}");
            }
            float limit=Time.time+5.5f;
            while(!d.won && Time.time<limit)yield return null;
            Debug.Log("STAGE "+(index+1)+" core position "+d.core.transform.position+" free="+!d.core.GetComponent<Rigidbody>().isKinematic);
            if(!d.won)Capture(c,"Settled"+(index+1));
            Debug.Log("CHECK stage clear "+(index+1)+" "+d.won);
            allCleared &= d.won;
            if(index==2){Debug.Log("CHECK timber hit "+d.rockHit+" at "+d.rollers[1].transform.position);allCleared &= d.rockHit;}
        }
        // Reverse the order and try to cut the metal latch. A dropped bell must wait.
        d.ResetStage(1);yield return null;yield return null;
        d=FindAnyObjectByType<Diorama>();c=d.cam;
        {
            var fork=d.sling;
            Vector2 grip=c.WorldToScreenPoint(fork.rig.Mouth);
            Vector2 drag=grip+Vector2.right*(Balance.Tolerance+c.pixelHeight*Balance.Pull*.60f);
            d.Pointer(grip,true,true);d.Pointer(drag,false,true);d.Pointer(drag,false,false);
            yield return new WaitForSeconds(2.75f);
            Vector2 pin=c.WorldToScreenPoint(d.PinPoint),span=Vector2.right*c.pixelHeight*.022f;
            d.Cut(pin-span,pin+span);
            Vector2 rope=c.WorldToScreenPoint(d.cordPoint);
            d.Cut(rope-span,rope+span);
            yield return new WaitForSeconds(1.5f);
            Capture(c,"BellLocked");
            Require(d.loaded && !d.unlocked && !d.tipped && !d.won && Mathf.Abs(d.Turn)<.1f,"slash cannot bypass pin");
            d.Pointer(grip,false,false);
            grip=c.WorldToScreenPoint(fork.rig.Mouth);
            drag=grip+Vector2.right*(Balance.Tolerance+c.pixelHeight*Balance.Pull*.86f);
            d.Pointer(grip,true,true);d.Pointer(drag,false,true);d.Pointer(drag,false,false);
            float deadline=Time.time+7;
            while(!d.won && Time.time<deadline)yield return null;
            Require(d.unlocked && d.tipped && d.won,"unlock after bell drop");
        }
        d.ResetStage(4);
        yield return null;yield return null;
        d=FindAnyObjectByType<Diorama>();c=d.cam;
        Vector2 bridge=c.WorldToScreenPoint(d.testSupport);
        d.Cut(bridge-Vector2.right*sw*3,bridge+Vector2.right*sw*3);
        yield return new WaitForSeconds(Balance.Freeze+3.8f);
        if(!d.won)Capture(c,"BridgeAfter");
        Debug.Log("CHECK bonus bridge "+d.won);allCleared &= d.won;
        d.ResetStage(3);
        yield return null; yield return null;
        d=FindAnyObjectByType<Diorama>();s=d.sling;c=d.cam;
        var pad=c.WorldToScreenPoint(new Vector3(-5,0,-14));
        d.CheckCancel(pad);
        Require(d.Place(pad),"harbor anchor");
        s.AdjustPitch(-4);s.Aim(Vector3.back,.78f);
        Capture(c,"HarborAim");
        Require(s.predicted && s.predicted.GetComponent<Block>().wall>=0,"breakwater targeted");
        float original=8+21*s.power;
        Require(Mathf.Abs(s.velocity.magnitude/original-1.5f)<.001f,"flight rate x1.5");
        s.Fire();
        for(int f=0;f<140 && s.busy && (!s.trail.emitting || s.tipPosition.z< -8.7f);f++)yield return null;
        Require(s.trail.positionCount>=2,"visible spear wake");
        Capture(c,"Flight");
        yield return new WaitForSecondsRealtime(1.4f);
        Require(!s.trail.emitting && s.trail.positionCount==0,"wake finished");
        Require(s.actual==s.predicted && (s.forecast-s.impact).magnitude<.015f && s.hitStructureBehind &&
            d.shattered>0 && d.debrisCount>3,"spear fractures pier behind wall");
        d.ResetStage(0);
        yield return null;yield return null;
        d=FindAnyObjectByType<Diorama>();
        d.SlashView(0,105);
        Capture(d.cam,"WideBoard");
        d.WallFixture();d.SlashView(27);
        Capture(d.cam,"WallBefore");
        yield return WallStroke(d,new Vector3(-5.5f,5.2f,-8.25f),new Vector3(1.5f,.1f,-8.25f),"DownRight");
        yield return WallStroke(d,new Vector3(8.5f,5.2f,-8.25f),new Vector3(4,.3f,-8.25f),"DownLeft");
        d.SlashView(0);
        yield return WallStroke(d,new Vector3(-6,3.32f,-8.25f),new Vector3(4,3.32f,-8.25f),"Across");
        d.SlashView(90);
        yield return WallStroke(d,new Vector3(-11.25f,2.2f,4),new Vector3(-11.25f,2.2f,-4),"Side");
        for(int trial=0;trial<2;trial++){
            d.ResetStage(3);
            yield return null;yield return null;
            d=FindAnyObjectByType<Diorama>();s=d.sling;c=d.cam;
            d.SlashView(0,70);
            var watch=new GameObject("Beacon view").AddComponent<Camera>();
            watch.transform.position=new Vector3(25,16,-9);
            watch.transform.LookAt(new Vector3(14,6,13));
            watch.fieldOfView=38;
            string spell=trial==0?"Spear":"Bomb";
            Require(!Physics.CheckSphere(new Vector3(14,5.24f,13),.43f,1),"open lighthouse shaft");
            if(trial==0){
                s.Place(new Vector3(14,0,2));s.AdjustPitch(5);s.Aim(Vector3.back,.9f);
                Require(s.predicted && s.predicted.name=="Beacon","beacon aimed");
                s.Fire();
            }else{
                var surface=c.WorldToScreenPoint(new Vector3(14,3,10.85f));
                d.Bomb(surface);
                Require(d.mana==70,"beacon charged");
            }
            float deadline=Time.time+4;
            while(d.shattered==0 && Time.time<deadline)yield return null;
            Require(d.shattered>0 && d.debrisCount>=3,spell+" instant fracture");
            yield return new WaitForSeconds(.48f);
            Capture(watch,"Beacon"+spell);
            Debug.Log($"FRACTURE {spell} solids={d.shattered} shards={d.debrisCount}");
            Require(d.shattered>=4 && d.debrisCount>=18 && !d.won,spell+" cascading fracture");
            yield return new WaitForSeconds(.65f);
            Capture(watch,"Beacon"+spell+"After");Destroy(watch.gameObject);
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
