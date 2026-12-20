using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    class Charge { public Transform t; public float until; public int level; }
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
    IEnumerator FreeStone(Block piece,int wall,Vector3 dir,Vector3 eye){
        var col=piece.GetComponent<Collider>();
        Vector3 center=col.bounds.center;
        Vector3 normal=wallNormals[wall],toward=(eye-center).normalized;
        if(Vector3.Dot(normal,toward)<0)normal=-normal;
        Vector3 exit=(toward+normal).normalized;
        Vector3 velocity=dir*Balance.WallSlashSpeed+Vector3.up*.65f;
        float needed=Balance.WallExitSpeed-Vector3.Dot(velocity,normal);
        if(needed>0)velocity+=exit*(needed/Vector3.Dot(exit,normal));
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
    IEnumerator Release(Block upper,Block lower, Vector3 dir,int wall){
        Vector3 eye=cam.transform.position;
        upper.suspended=true;
        yield return new WaitForSeconds(Balance.Freeze);
        if(wall>=0)Settle(wall);
        if(upper){
            upper.suspended=false;
            if(wall>=0 && !upper.falling)StartCoroutine(FreeStone(upper,wall,dir,eye));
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
        g.AddComponent<MeshRenderer>().sharedMaterials=new[]{b.GetComponent<Renderer>().sharedMaterial,Art.Paint("F94737")};
        var col=g.AddComponent<MeshCollider>();col.sharedMesh=mesh;col.convex=true;
        var part=g.AddComponent<Block>();part.mass=b.mass*.5f;
        blocks.Add(part);
        return part;
    }
    public void Cut(Vector2 from,Vector2 to){
        if(Vector2.Distance(from,to)<Balance.Tolerance)return;
        var touched=new HashSet<Block>();
        int samples=Mathf.CeilToInt(Vector2.Distance(from,to)/3);
        for(int i=0;i<=samples;i++)
            if(Physics.Raycast(cam.ScreenPointToRay(Vector2.Lerp(from,to,(float)i/samples)),out var hit,150,1)){
                var b=hit.collider.GetComponent<Block>();if(b&&!b.falling&&!b.suspended)touched.Add(b);
            }
        var a=cam.ScreenPointToRay(from);var z=cam.ScreenPointToRay(to);
        var plane=new Plane(Vector3.Cross(a.direction,z.direction).normalized,cam.transform.position);
        if(plane.normal.y<0)plane.Flip();
        var kick=(z.direction-a.direction).normalized;
        int splits=0;
        foreach(var b in touched){
            var mf=b.GetComponent<MeshFilter>();
            Mesh hi=Section.Clip(mf,plane),lo=Section.Clip(mf,plane.flipped);
            if(!hi||!lo){if(hi)Destroy(hi);if(lo)Destroy(lo);continue;}
            var lower=Piece(b,lo);var upper=Piece(b,hi);lower.support=b.support;
            SplitAnchor(b,lower,upper,plane);
            if(b.wall>=0)SplitStone(b,lower,plane);
            foreach(var child in blocks)if(child&&child.support==b)
                child.support=plane.GetSide(child.transform.position)?upper:lower;
            for(int i=b.transform.childCount-1;i>=0;i--){
                var detail=b.transform.GetChild(i);
                detail.SetParent(plane.GetSide(detail.position)?upper.transform:lower.transform,true);
            }
            b.gameObject.SetActive(false);Destroy(b.gameObject);blocks.Remove(b);
            if(splits++<14)StartCoroutine(SlashLight(upper,hi,kick));
            StartCoroutine(Release(upper,lower,kick,b.wall));
        }
        if(splits>0){ Sound(cutSound,.84f); StartCoroutine(Thump()); }
    }
    IEnumerator Thump(){
        yield return new WaitForSeconds(Balance.Freeze);
        Sound(impactSound,.5f);
    }
    public void Bomb(Vector2 mouse){
        if(!Physics.Raycast(cam.ScreenPointToRay(mouse),out var hit,150,1) || !hit.collider.GetComponent<Block>())return;
        foreach(var b in bombs)if(b.t && Vector3.Distance(hit.point,b.t.position)<1.1f){
            if(b.level==3||!Pay(Balance.Upgrade))return;
            b.level++;b.until=Time.time+Balance.Fuse;return;
        }
        if(!Pay(Balance.Bomb))return;
        var t=Art.Part(transform,"Charge",PrimitiveType.Sphere,"F94737");
        t.position=hit.point+hit.normal*.15f;t.SetParent(hit.transform,true);
        bombs.Add(new Charge{t=t,level=1,until=Time.time+Balance.Fuse});
    }
    void TickBombs(){
        for(int i=bombs.Count-1;i>=0;i--){
            var b=bombs[i];
            if(!b.t){bombs.RemoveAt(i);continue;}
            float size=(.5f+b.level*.26f)*(1+.1f*Mathf.Sin(Time.time*18));
            Vector3 scale=b.t.parent.lossyScale;
            b.t.localScale=new Vector3(size/scale.x,size/scale.y,size/scale.z);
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
