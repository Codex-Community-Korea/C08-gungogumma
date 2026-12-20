using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
namespace RuneSmash {
public partial class Diorama {
    MeteorVisuals meteors;
    bool useSpells,heavyMode,shower,aimVolley,altShot,holdFire,releaseWait;
    Vector3 mark;
    Vector2 dragOrigin;
    float repeatAt,lastBoom;
    internal int fired,landed;
    readonly Queue<GameObject> pool=new();
    readonly Queue<GameObject> scars=new();
    const int GroundMask=1|1<<4;
    void StopVolley(){
        holdFire=aimVolley=shower=false;releaseWait=true;
        if(stroke){stroke.enabled=false;stroke.startWidth=stroke.endWidth=.025f;}
    }
    void SwitchTools(){
        CancelCast();StopVolley();useSpells=!useSpells;heavyMode=false;mode=Mode.Cancelled;
    }
    void SelectMeteor(bool rain){
        if(rain&&ranks[0]==0){ToggleShop();return;}
        CancelCast();StopVolley();mode=Mode.Idle;
        heavyMode=!rain&&!heavyMode;shower=rain;useSpells=false;
    }
    bool Pick(Vector2 cursor,out Vector3 p){
        if(Physics.Raycast(cam.ScreenPointToRay(cursor),out var hit,cam.farClipPlane,GroundMask)){
            p=hit.point;return Abs(p.x)<91&&Abs(p.z)<51;
        }
        p=default;return false;
    }
    void MeteorInput(){
        bool down=Input.GetMouseButtonDown(0),held=Input.GetMouseButton(0),right=Input.GetMouseButton(1);
        bool esc=Input.GetKeyDown(KeyCode.Escape);
        if(releaseWait){if(!right&&!held)releaseWait=false;return;}
        if(esc&&!holdFire&&!aimVolley&&!shower){ResetStage(0,false);return;}
        if(esc||right&&(aimVolley||holdFire||down)){StopVolley();return;}
        Vector2 now=Input.mousePosition;
        bool large=heavyMode||Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
        if(!aimVolley)ExhibitOrbit(now,right,Input.GetAxisRaw("Mouse X"),Input.mouseScrollDelta.y);
        if(right)return;
        if(down&&!OverButtons(now)&&Pick(now,out mark)){
            altShot=!shower&&(Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt));
            dragOrigin=now;
            if(shower||altShot)aimVolley=true;
            else{Launch(mark,large,default);holdFire=true;repeatAt=Time.time+.31f;}
        }
        if(aimVolley){
            if(!Pick(now,out var end))end=mark;
            stroke.enabled=true;stroke.startWidth=stroke.endWidth=distance*.0014f;
            stroke.SetPosition(0,mark+Vector3.up*.38f);stroke.SetPosition(1,end+Vector3.up*.38f);
            if(!held){
                if(!OverButtons(now)){
                    if(shower)StartCoroutine(Rain(mark,end));
                    else{
                        var d=now-dragOrigin;
                        Launch(mark,large,(cam.transform.right*d.x+Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized*d.y).normalized);
                    }
                }
                StopVolley();stroke.startWidth=stroke.endWidth=.025f;
            }
        }else if(holdFire){
            if(!held){holdFire=false;return;}
            if(Time.time>=repeatAt&&!OverButtons(now)&&Pick(now,out var p)){
                Launch(p,large,default);repeatAt=Time.time+(large?.33f:.155f);
            }
        }
    }
    internal IEnumerator Rain(Vector3 a,Vector3 b){
        if(ranks[0]==0||!Pay(RainCost))yield break;
        for(int i=0;i<5;i++){
            Vector3 p=(b-a).sqrMagnitude<1?a+Rad(i*72,i==4?0:5):Vector3.Lerp(a,b,i*.25f);
            FireMeteor(p,i==4,default);
            if(i!=4)yield return new WaitForSeconds(.105f);
        }
    }
    internal void Launch(Vector3 p,bool big,Vector3 push){
        if(Pay(big?20:5))FireMeteor(p,big,push);
    }
    void FireMeteor(Vector3 p,bool big,Vector3 push){
        fired++;
        StartCoroutine(Flight(p,big,push));
    }
    IEnumerator Flight(Vector3 p,bool big,Vector3 push){
        float r=big?5:2,duration=big?.63f:.39f;
        var rock=pool.Count>0?pool.Dequeue():Node(transform,"Meteor",default).gameObject;
        rock.SetActive(true);meteors.Bind(rock,r,big);
        var dir=(Vector3.down+push*.68f).normalized;
        var start=p-dir*Max(42,distance*.39f);
        var prev=start;
        rock.transform.position=start;
        if(!rock.TryGetComponent<TrailRenderer>(out var trail))trail=rock.AddComponent<TrailRenderer>();
        trail.sharedMaterial=Art.Paint("FFC54A");trail.time=.21f;trail.startWidth=r*1.48f;trail.endWidth=0;
        trail.Clear();trail.emitting=true;
        var flame=Art.Part(transform,"Flash",PrimitiveType.Sphere,"FFFCBE");
        flame.up=-dir;flame.position=start;flame.localScale=Vector3.zero;
        float elapsed=0;
        while(prev.y>-3){
            yield return null;
            elapsed+=Time.deltaTime;
            float t=elapsed/duration;
            var next=Vector3.LerpUnclamped(start,p,.47f*t+.53f*t*t);
            if(Physics.SphereCast(prev,r,dir,out var hit,(next-prev).magnitude,GroundMask,QueryTriggerInteraction.Collide)){
                landed++;
                MeteorStrike(hit,big,push);
                break;
            }
            flame.position=next-dir*r*1.75f;
            flame.localScale=V(1.05f,3.8f+.6f*Sin(elapsed*60),1.05f)*r;
            rock.transform.position=next;rock.transform.Rotate(310*Time.deltaTime,134*Time.deltaTime,0);prev=next;
        }
        Destroy(flame.gameObject);
        trail.emitting=false;trail.Clear();rock.SetActive(false);pool.Enqueue(rock);
    }
    internal void MeteorStrike(RaycastHit hit,bool big,Vector3 push){
        var p=hit.point;var main=hit.collider.GetComponent<Block>();
        StartCoroutine(FlashAt(p+hit.normal*.25f,(big?9f:5f)*BlastScale));
        if(hit.collider.gameObject.layer==4){Splash(p,big?8:3);return;}
        if(Time.time-lastBoom>.08f){Sound(impactSound,big?1:.64f);lastBoom=Time.time;}
        if(!main){
            var mark=Rod(transform,p+Vector3.up*.018f,big?3.2f:1.32f,.026f,"s553C30",default,13);
            scars.Enqueue(mark.gameObject);if(scars.Count>80)Destroy(scars.Dequeue());
        }

        var direct=(big?6f:3f)*BlastScale;int detail=0;
        void Damage(Block b,Collider col){
            if(!b||!b.gameObject.activeSelf||b.suspended)return;
            Vector3 near=col.ClosestPoint(p);
            float range=Vector3.Distance(p,near);
            if(b!=main && range>direct && !b.falling)return;
            if(b!=main&&range>.5f&&Physics.Linecast(p+hit.normal*.21f,near,out var wall,1)&&wall.collider!=col&&wall.collider!=hit.collider)return;
            Vector3 dir=(col.bounds.center-p).normalized+push*1.9f+Vector3.up*.67f;
            Vector3 force=dir*(big?8.5f:5.9f)*Clamp01(1-range/((big?15:8)*BlastScale));
            if(b.shard||range>direct){if(b.falling)b.Fall(force*b.mass,near);return;}
            if(b==stack||b==clockBody){TipStack(b,dir);return;}
            if(detail++<4)Shatter(b,p,force,big?5:3.5f);
            else if(!b.falling)CityFall(b,force);
        }
        if(main)Damage(main,hit.collider);
        foreach(var col in Physics.OverlapSphere(p,(big?14:7)*BlastScale,1)){
            if(col==hit.collider||!col.TryGetComponent<Block>(out var b))continue;
            Damage(b,col);
        }
    }
    IEnumerator FlashAt(Vector3 p,float radius){
        var flash=Art.Part(transform,"Flash",PrimitiveType.Sphere,"FFFCBE");flash.position=p;
        var ring=Eye(transform,p,1,1,.04f,Brass,Q(90,0,0));
        var rim=ring.GetComponent<Renderer>();
        rim.sharedMaterial=Art.Paint("FFC54A");
        rim.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var sparks=new Transform[15];
        for(int i=0;i<sparks.Length;i++)
            sparks[i]=Art.Part(ring,"Flash",PrimitiveType.Sphere,i%3==0?"F94737":"FFC54A");
        for(float f=0;f<1;f+=Time.deltaTime*1.85f){
            float wave=1-(1-f)*(1-f);
            flash.localScale=Vector3.one*(radius*Max(0,1-2.35f*f));
            ring.localScale=Vector3.one*(radius*(.24f+wave));
            ring.position=p+Vector3.up*(.35f+wave*.49f);
            rim.enabled=f<.68f;
            for(int i=0;i<sparks.Length;i++){
                var s=sparks[i];
                Vector3 dir=Rad(i*137.5f,.6f+i%4*.24f);
                s.position=p+radius*(dir*wave+Vector3.up*(f*(2.3f+i%5*.44f)-3*f*f));
                s.up=dir+Vector3.up*(1.65f+i%5*.4f-4*f);
                s.localScale=V(.092f,.39f,.092f)*((1-f)/(.24f+wave));
            }
            yield return null;
        }
        Destroy(ring.gameObject);
        Destroy(flash.gameObject);
    }
    void Splash(Vector3 point,float size){
        StartCoroutine(Ripple(point,size));
    }
    IEnumerator Ripple(Vector3 p,float size){
        p.y=.08f;
        var r=Eye(transform,p,1,1,.036f,"aD4F7FB",Q(90,0,0));
        var drops=new Transform[9];
        for(int i=0;i<drops.Length;i++)drops[i]=Make(transform,Globe(.15f,"aB4E2DF",8),p);
        for(float f=0;f<1;f+=Time.deltaTime*1.44f){
            r.localScale=V(1,1,1-f)*(.1f+size*f);
            for(int i=0;i<drops.Length;i++){
                drops[i].position=p+Rad(i*40,f*size*.8f)+Vector3.up*(size*f*(1-f)*(2+i%4));
                drops[i].localScale=V(1,3,1)*(1-f)*size*.38f;
            }
            yield return null;
        }
        foreach(var drop in drops)Destroy(drop.gameObject);Destroy(r.gameObject);
    }
}
}
