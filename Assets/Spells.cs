using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    class Charge { public Transform t; public float until; public int level; }
    readonly List<Charge> bombs=new List<Charge>();
    void Knock(Block b,Vector3 force,Vector3 point){
        b.Fall(force,point);
        foreach(var other in blocks)
            if(other&&!other.falling && other.support==b)
                Knock(other,force*.49f,other.transform.position);
    }
    IEnumerator Release(Block upper,Vector3 dir){
        yield return new WaitForSeconds(.24f);
        if(upper&&!upper.falling)Knock(upper,dir*upper.mass,upper.transform.position);
        yield return new WaitForSeconds(.5f);
        if(upper){
            var r=upper.GetComponent<Renderer>();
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
                var b=hit.collider.GetComponent<Block>();if(b&&!b.falling)touched.Add(b);
            }
        var a=cam.ScreenPointToRay(from);var z=cam.ScreenPointToRay(to);
        var plane=new Plane(Vector3.Cross(a.direction,z.direction).normalized,cam.transform.position);
        if(plane.normal.y<0)plane.Flip();
        var kick=(z.direction-a.direction).normalized;
        foreach(var b in touched){
            var mf=b.GetComponent<MeshFilter>();
            Mesh hi=Section.Clip(mf,plane),lo=Section.Clip(mf,plane.flipped);
            if(!hi||!lo){if(hi)Destroy(hi);if(lo)Destroy(lo);continue;}
            var lower=Piece(b,lo);var upper=Piece(b,hi);lower.support=b.support;
            foreach(var child in blocks)if(child&&child.support==b)
                child.support=plane.GetSide(child.transform.position)?upper:lower;
            foreach(var bomb in bombs)if(bomb.t&&bomb.t.parent==b.transform)
                bomb.t.SetParent(plane.GetSide(bomb.t.position)?upper.transform:lower.transform,true);
            b.gameObject.SetActive(false);Destroy(b.gameObject);blocks.Remove(b);
            StartCoroutine(Release(upper,kick));
        }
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
            foreach(var c in Physics.OverlapSphere(p,1+b.level,1)){
                var part=c.GetComponent<Block>();
                if(part)Knock(part,((c.bounds.center-p).normalized+Vector3.up*.35f)*12*b.level,c.bounds.center);
            }
        }
    }
}
}
