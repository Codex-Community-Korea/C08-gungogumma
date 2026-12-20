using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    class Charge {
        public Transform t,heart,rays;
        public Light light;
        public MaterialPropertyBlock props=new();
        public float until;
        public int level;
    }
    Material shellPaint,firePaint;
    void Glow(Charge b,float remaining){
        float age=1-Mathf.Clamp01(remaining/Balance.Fuse);
        float beat=.5f+.5f*Mathf.Sin(age*(16+age*27));
        float size=(.5f+b.level*.26f)*(1+.1f*beat);
        Vector3 scale=b.t.parent.lossyScale;
        b.t.localScale=new Vector3(size/scale.x,size/scale.y,size/scale.z);
        b.heart.localScale=Vector3.one*(.52f+.1f*beat);
        b.light.intensity=.76f+beat*(1.2f+age*2.3f);
        b.light.range=2.6f+b.level*.57f;
        b.rays.rotation=cam.transform.rotation*Quaternion.Euler(0,0,age*65);
        b.rays.localScale=Vector3.one*(4.7f+1.8f*beat);
        b.props.SetFloat("_Energy",.88f+age*.56f+beat*.59f);
        b.props.SetFloat("_Ring",.21f+.026f*beat);
        b.rays.GetComponent<Renderer>().SetPropertyBlock(b.props);
    }
    readonly List<Charge> bombs=new List<Charge>();
    void Knock(Block b,Vector3 force,Vector3 point){
        if(!b.falling && b.wall<0 && !b.shard)collapsing.Add(b);
        b.Fall(force,point);
        if(b==deck)b.breakAt=Time.time+.32f;
        foreach(var other in blocks)
            if(other&&!other.falling && other.support==b)
                Knock(other,force*.49f,other.transform.position);
    }
    // Both clipped meshes use the signed normal of the exact same world-space plane.
    // Briefly clear neighbouring masonry so a flush half cannot wedge in its socket.
    IEnumerator ClearSeam(Collider col,List<Collider> neighbours){
        foreach(var other in neighbours)if(other && col)Physics.IgnoreCollision(col,other,true);
        yield return new WaitForSeconds(Balance.WallClearTime);
        if(col)foreach(var other in neighbours)if(other)Physics.IgnoreCollision(col,other,false);
    }
    void PushHalf(Block half,Vector3 normal,int wall,bool tower){
        if(!half)return;
        half.suspended=false;
        if(half.falling)return;
        var col=half.GetComponent<Collider>();
        if(wall>=0 || tower){
            var neighbours=new List<Collider>();
            void Add(Block b){
                if(b && b!=half && b.gameObject.activeSelf && (b.transform.position-col.bounds.center).sqrMagnitude<24)
                    neighbours.Add(b.GetComponent<Collider>());
            }
            if(tower)foreach(var b in spire.Keys)Add(b);
            else foreach(var stone in ramparts[wall])Add(stone.block);
            StartCoroutine(ClearSeam(col,neighbours));
        }
        // A centre-of-mass impulse gives both halves the same departure speed.
        var impulse=normal*(Balance.SplitSpeed*half.mass);
        if(wall>=0 || tower)half.Fall(impulse,col.bounds.center);
        else if(FreePlay)CityFall(half,normal*Balance.SplitSpeed);
        else Knock(half,impulse,col.bounds.center);
    }
    IEnumerator Release(Block upper,Block lower,int wall,Vector3 normal,bool tower){
        upper.suspended=true;
        lower.suspended=true;
        yield return new WaitForSeconds(Balance.Freeze);
        PushHalf(lower,-normal,wall,tower);
        PushHalf(upper,normal,wall,tower);
    }
    IEnumerator EndCutGlow(Block lower,Block upper){
        yield return new WaitForSeconds(Balance.Freeze+.5f);
        foreach(var part in new[]{lower,upper})if(part){
            var r=part.GetComponent<Renderer>();
            r.sharedMaterials=new[]{r.sharedMaterial,r.sharedMaterial};
        }
    }
    Block Piece(Block b,Mesh mesh){
        var g=new GameObject("Section");g.transform.SetParent(transform);g.transform.position=b.transform.position;
        g.AddComponent<MeshFilter>().sharedMesh=mesh;
        g.AddComponent<MeshRenderer>().sharedMaterials=new[]{b.GetComponent<Renderer>().sharedMaterial,Art.Paint("4DFFED")};
        var col=g.AddComponent<MeshCollider>();col.sharedMesh=mesh;col.convex=true;
        var part=g.AddComponent<Block>();part.mass=b.mass*.5f;
        if(b.retainingStone){part.retainingStone=true;ClearRollPath(col);}
        blocks.Add(part);
        return part;
    }
    public void Cut(Vector2 from,Vector2 to){
        if(Vector2.Distance(from,to)<Balance.Tolerance)return;
        if(level!=0&&(!Workshop||FreePlay)&&mana<Balance.Cut){Tell("마나가 부족합니다");return;}
        var trace=new List<(Block,Vector3,int)>();
        var sliced=new HashSet<Block>();
        var touched=new HashSet<Block>();
        int samples=Mathf.CeilToInt(Vector2.Distance(from,to)/3);
        for(int i=0;i<=samples;i++)
            if(Physics.Raycast(cam.ScreenPointToRay(Vector2.Lerp(from,to,(float)i/samples)),out var hit,cam.farClipPlane,1)){
                var b=hit.collider.GetComponent<Block>();if(b&&!b.falling&&!b.suspended){touched.Add(b);trace.Add((b,hit.point,i));}
            }
        var a=cam.ScreenPointToRay(from);var z=cam.ScreenPointToRay(to);
        var plane=new Plane(Vector3.Cross(a.direction,z.direction).normalized,cam.transform.position);
        if(plane.normal.y<0)plane.Flip();
        var hits=new Dictionary<int,int>();
        var towerCuts=new List<(Block upper,Block lower,int course)>();
        var disturbed=new HashSet<int>();
        int splits=0;
        foreach(var b in touched){
            var mf=b.GetComponent<MeshFilter>();
            Mesh hi=Section.Clip(mf,plane),lo=Section.Clip(mf,plane.flipped);
            if(!hi||!lo){if(hi)Destroy(hi);if(lo)Destroy(lo);continue;}
            var lower=Piece(b,lo);var upper=Piece(b,hi);lower.support=b.support;
            StartCoroutine(EndCutGlow(lower,upper));
            SplitAnchor(b,lower,upper,plane);
            if(b.wall>=0){Unseat(b);disturbed.Add(b.wall);}
            bool tower=spire.Remove(b,out int course);
            if(tower){
                course=Mathf.Max(0,course);
                hits.TryGetValue(course,out int prior);hits[course]=prior+1;
            }
            foreach(var child in blocks)if(child&&child.support==b)
                child.support=plane.GetSide(child.transform.position)?upper:lower;
            for(int i=b.transform.childCount-1;i>=0;i--){
                var detail=b.transform.GetChild(i);
                if(Workshop && detail.name=="Fittings"){
                    var mesh=detail.GetComponent<MeshFilter>().sharedMesh;
                    void KeepTrim(Block owner,Plane side){
                        var skin=Section.Clip(mesh,detail.localToWorldMatrix,owner.transform.position,side,true);
                        if(!skin)return;
                        fittings.Add(skin);
                        Make(owner.transform,skin,default,default,"Fittings");
                    }
                    KeepTrim(upper,plane);KeepTrim(lower,plane.flipped);
                    continue;
                }
                if(Workshop && b.name=="Tension line" && detail.name=="Detail")continue;
                detail.SetParent(plane.GetSide(detail.position)?upper.transform:lower.transform,true);
            }
            b.gameObject.SetActive(false);Destroy(b.gameObject);blocks.Remove(b);
            b.CreditOnce();splits++;sliced.Add(b);
            if(Workshop && SplitCraft(b,upper,lower,plane))continue;
            if(tower) towerCuts.Add((upper,lower,course));
            else StartCoroutine(Release(upper,lower,b.wall,plane.normal,false));
        }
        if(towerCuts.Count>0 && !CheckWizardCut(hits,plane,towerCuts))
            foreach(var cut in towerCuts)StartCoroutine(Release(cut.upper,cut.lower,-1,plane.normal,true));
        if(splits>0){
            if(level!=0)Pay(Balance.Cut);
            cuts++;
            TraceWaves(trace,sliced);Sound(cutSound,.84f);StartCoroutine(Thump(disturbed));}
    }
    IEnumerator Thump(HashSet<int> walls){
        yield return new WaitForSeconds(Balance.Freeze);
        foreach(int id in walls)Settle(id);
        Sound(impactSound,.5f);
    }
    public void Bomb(Vector2 mouse){
        if(!Physics.Raycast(cam.ScreenPointToRay(mouse),out var hit,cam.farClipPlane,1))return;
        if(!hit.collider.GetComponent<Block>()){
            if(hit.collider.GetComponent<Roller>()){notice="바위는 단단해요. 금빛 돌턱을 노리세요";expires=Time.time+1.6f;}
            return;
        }
        foreach(var b in bombs)if(b.t && Vector3.Distance(hit.point,b.t.position)<1.1f){
            if(b.level==3||!Pay(Balance.Upgrade))return;
            b.level++;b.until=Time.time+Balance.Fuse;return;
        }
        if(!Pay(Balance.Bomb))return;
        if(!shellPaint){
            shellPaint=new Material(Resources.Load<Shader>("BombShell"));
            firePaint=new Material(Resources.Load<Shader>("HeartGlow"));
            firePaint.SetColor("_Tint",new Color(1,.098f,.022f,1));
        }
        var t=new GameObject("Charge").transform;
        t.SetParent(hit.transform,false);t.position=hit.point+hit.normal*.26f;
        var charge=new Charge{t=t,level=1,until=Time.time+Balance.Fuse};
        charge.heart=Art.Part(t,"Ember",PrimitiveType.Sphere,"DB0510");
        var shell=Art.Part(t,"Rose glass",PrimitiveType.Sphere,"F94737").GetComponent<Renderer>();
        shell.sharedMaterial=shellPaint;
        shell.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        charge.rays=Art.Part(t,"Fuse rays",PrimitiveType.Quad,"F94737");
        var glow=charge.rays.GetComponent<Renderer>();glow.sharedMaterial=firePaint;
        glow.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        charge.light=t.gameObject.AddComponent<Light>();charge.light.type=LightType.Point;
        charge.light.color=new Color(1,.04f,.008f);charge.light.shadows=LightShadows.None;
        bombs.Add(charge);Glow(charge,Balance.Fuse);
    }
    void TickBombs(){
        for(int i=bombs.Count-1;i>=0;i--){
            var b=bombs[i];
            if(!b.t){bombs.RemoveAt(i);continue;}
            Glow(b,b.until-Time.time);
            if(Time.time<b.until)continue;
            Vector3 p=b.t.position;Destroy(b.t.gameObject);bombs.RemoveAt(i);Burst(p,"FFC54A",26);
            Sound(impactSound,1);
            ExplodeAt(p,b.level);
            if(FreePlay&&ranks[3]>0)StartCoroutine(Echo(p,b.level,ranks[3]));
        }
    }
    IEnumerator Echo(Vector3 p,int tier,int count){
        for(int i=0;i<count;i++){
            yield return new WaitForSeconds(.28f);
            var next=p+(i==0?1:-1)*Vector3.ProjectOnPlane(cam.transform.right,Vector3.up).normalized*(1+tier);
            Burst(next,"FF903D",16);Sound(impactSound,.75f);
            ExplodeAt(next,tier);
        }
    }
    void ExplodeAt(Vector3 p,int tier){
            var walls=new HashSet<int>();
            foreach(var c in Physics.OverlapSphere(p,1+tier,1)){
                var part=c.GetComponent<Block>();
                if(part&&part.wall>=0)walls.Add(part.wall);
                if(!part)continue;
                float strength=1-Mathf.Clamp01(Vector3.Distance(p,c.ClosestPoint(p))/(1+tier))*.52f;
                Vector3 impulse=((c.bounds.center-p).normalized+Vector3.up*.33f)*(3+tier*2)*strength;
                Shatter(part,p,impulse,3+tier);
            }
            foreach(int id in walls)Settle(id);
    }
}
}
