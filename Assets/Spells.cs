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
    // A flush polygon cannot slide sideways through the interlocking stones around it.
    // Give it clearance along the visible wall normal and retain the screen-space stroke.
    IEnumerator FreeStone(Block piece,int wall,Vector3 dir,Vector3 face,int sign,Vector3 eye){
        var col=piece.GetComponent<Collider>();
        Vector3 center=col.bounds.center;
        Vector3 normal=wallNormals[wall],toward=(eye-center).normalized;
        if(Vector3.Dot(normal,toward)<0)normal=-normal;
        Vector3 across=Vector3.ProjectOnPlane(face,normal).normalized;
        if(across.sqrMagnitude<.1f)across=Vector3.up;
        // Opposite impulses normal to the cut, with a smaller follow-through along the stroke.
        Vector3 velocity=across*(sign*Balance.SplitSpeed)+dir*Balance.WallSlashSpeed
            -normal*(sign*Balance.WallExitSpeed);
        var adjacent=new List<Collider>();
        foreach(var stone in ramparts[wall]){
            var b=stone.block;
            if(!b || !b.gameObject.activeSelf || (b.transform.position-center).sqrMagnitude>12)continue;
            var other=b.GetComponent<Collider>();
            Physics.IgnoreCollision(col,other,true);
            adjacent.Add(other);
        }
        piece.Fall(velocity*piece.mass,center);
        piece.body.angularVelocity=Vector3.Cross(normal,dir)*4.2f;
        // Only neighbouring stones are exempt. The floor and other structures stay solid.
        yield return new WaitForSeconds(Balance.WallClearTime);
        if(col)foreach(var other in adjacent)if(other)Physics.IgnoreCollision(col,other,false);
    }
    IEnumerator Release(Block upper,Block lower, Vector3 dir,int wall,Vector3 face){
        Vector3 eye=cam.transform.position;
        upper.suspended=true;
        lower.suspended=true;
        yield return new WaitForSeconds(Balance.Freeze);
        if(lower)lower.suspended=false;
        if(wall>=0 && lower){
            if(!lower.falling)StartCoroutine(FreeStone(lower,wall,dir,face,-1,eye));
        }
        if(upper){
            upper.suspended=false;
            if(wall>=0 && !upper.falling)StartCoroutine(FreeStone(upper,wall,dir,face,1,eye));
            else if(!upper.falling){
                // Give a broad pier enough travel to slide off its own footprint.
                var massCenter=upper.GetComponent<Collider>().bounds;
                float span=Vector3.Scale(massCenter.size,dir).magnitude;
                var kick=dir*(Balance.SlashSpeed+Mathf.Clamp(span-1,0,2)*1.6f)+Vector3.up*1.1f;
                Knock(upper,kick*upper.mass,upper.GetComponent<Collider>().bounds.center);
                upper.body.angularVelocity=Vector3.Cross(Vector3.up,dir)*2.5f;
            }
        }
        yield return new WaitForSeconds(.5f);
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
        var kick=(z.direction-a.direction).normalized;
        var hits=new Dictionary<int,int>();
        var disturbed=new HashSet<int>();
        int splits=0;
        foreach(var b in touched){
            var mf=b.GetComponent<MeshFilter>();
            Mesh hi=Section.Clip(mf,plane),lo=Section.Clip(mf,plane.flipped);
            if(!hi||!lo){if(hi)Destroy(hi);if(lo)Destroy(lo);continue;}
            var lower=Piece(b,lo);var upper=Piece(b,hi);lower.support=b.support;
            SplitAnchor(b,lower,upper,plane);
            if(b.wall>=0){Unseat(b);disturbed.Add(b.wall);}
            if(spire.Remove(b,out int course)){
                course=Mathf.Max(0,course);
                hits.TryGetValue(course,out int prior);hits[course]=prior+1;
            }
            foreach(var child in blocks)if(child&&child.support==b)
                child.support=plane.GetSide(child.transform.position)?upper:lower;
            for(int i=b.transform.childCount-1;i>=0;i--){
                var detail=b.transform.GetChild(i);
                detail.SetParent(plane.GetSide(detail.position)?upper.transform:lower.transform,true);
            }
            b.gameObject.SetActive(false);Destroy(b.gameObject);blocks.Remove(b);
            splits++;sliced.Add(b);
            StartCoroutine(Release(upper,lower,kick,b.wall,plane.normal));
        }
        CheckWizardCut(hits,kick);
        if(splits>0){TraceWaves(trace,sliced);Sound(cutSound,.84f);StartCoroutine(Thump(disturbed));}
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
            var walls=new HashSet<int>();
            foreach(var c in Physics.OverlapSphere(p,1+b.level,1)){
                var part=c.GetComponent<Block>();
                if(part&&part.wall>=0)walls.Add(part.wall);
                if(!part)continue;
                float strength=1-Mathf.Clamp01(Vector3.Distance(p,c.ClosestPoint(p))/(1+b.level))*.52f;
                Vector3 impulse=((c.bounds.center-p).normalized+Vector3.up*.33f)*(3+b.level*2)*strength;
                Shatter(part,p,impulse,3+b.level);
            }
            foreach(int id in walls)Settle(id);
        }
    }
}
}
