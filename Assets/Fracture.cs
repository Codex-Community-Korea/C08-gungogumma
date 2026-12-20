using System.Collections.Generic;
using UnityEngine;

namespace RuneSmash {
public partial class Diorama {
    // The collision callback only records an impact. Replace colliders after the physics step.
    readonly List<Block> collapsing=new();
    internal int shattered, debrisCount;
    void DropStructure(Block b,Vector3 drift,float delay){
        if(!b || b.falling || !b.gameObject.activeSelf)return;
        b.Fall(drift*b.mass,b.GetComponent<Collider>().bounds.center);
        b.breakAt=Time.time+delay;
        collapsing.Add(b);
        foreach(var child in blocks)if(child && child.support==b)
            DropStructure(child,drift*.72f,delay+.065f);
    }
    void TickFracture(){
        for(int i=collapsing.Count-1;i>=0;i--){
            var b=collapsing[i];
            if(b && b.gameObject.activeSelf && Time.time<b.breakAt)continue;
            collapsing.RemoveAt(i);
            if(b && b.gameObject.activeSelf)
                Shatter(b,b.struck?b.contact:b.body.worldCenterOfMass,Vector3.zero,2.2f);
        }
    }

    // Recursively divide the longest span of the actual solid, including tapered roofs
    // and cylindrical lighthouse sections. Each cut gets a sealed interior surface.
    List<Mesh> Crack(Block b,Vector3 impact,int count){
        var src=b.GetComponent<MeshFilter>().sharedMesh;
        var result=new List<Mesh>(count);
        void Divide(Mesh mesh,Matrix4x4 matrix,int n,bool original){
            var v=mesh.vertices;
            var bounds=new Bounds(matrix.MultiplyPoint3x4(v[0]),Vector3.zero);
            for(int i=1;i<v.Length;i++)bounds.Encapsulate(matrix.MultiplyPoint3x4(v[i]));
            Vector3 size=bounds.size;
            Vector3 axis=size.y>size.x && size.y>size.z?Vector3.up:size.x>size.z?Vector3.right:Vector3.forward;
            var normal=(axis+Random.insideUnitSphere*.45f).normalized;
            var plane=new Plane(normal,Vector3.Lerp(bounds.center,bounds.ClosestPoint(impact),original?.26f:.11f));
            var front=Section.Clip(mesh,matrix,Vector3.zero,plane);
            var back=Section.Clip(mesh,matrix,Vector3.zero,plane.flipped);
            if(!front||!back){
                if(front)Destroy(front);if(back)Destroy(back);
                if(!original)result.Add(mesh);
                return;
            }
            if(!original)Destroy(mesh);
            void Keep(Mesh part,int amount){
                if(amount<=1 || part.bounds.size.sqrMagnitude<.38f)result.Add(part);
                else Divide(part,Matrix4x4.identity,amount,false);
            }
            Keep(front,n/2);Keep(back,n-n/2);
        }
        Divide(src,b.transform.localToWorldMatrix,count,true);
        return result;
    }

    void Shatter(Block b,Vector3 point,Vector3 drift,float scatter){
        if(!b || !b.gameObject.activeSelf)return;
        var bounds=b.GetComponent<Collider>().bounds;
        Vector3 inherited=b.body?b.body.linearVelocity:Vector3.zero;
        if(b.shard){
            b.Fall((drift+(bounds.center-point).normalized*scatter)*b.mass,bounds.center);
            return;
        }
        bool gateDebris=b==barricade || b==screenWall;
        int count=gateDebris?23:b.wall>=0?2:Mathf.Clamp(Mathf.CeilToInt(bounds.size.magnitude*1.55f),3,12);
        if(FreePlay)count=Mathf.Min(4,count);
        var chunks=Crack(b,point,count);
        if(chunks.Count<2){
            foreach(var chunk in chunks)Destroy(chunk);
            Knock(b,(drift+Vector3.up)*b.mass,bounds.center);return;
        }
        if(b==deck && crystal && crystal.TryGetComponent<FixedJoint>(out var fastener))Destroy(fastener);
        b.CreditOnce();
        shattered++;
        b.falling=true;
        if(FreePlay)SupportLost(b,drift);
        var outside=b.GetComponent<Renderer>().sharedMaterial;
        var inside=Art.Paint(b.wall>=0?"C0A383":level==4?"CA9A77":"E2AB68");
        var shards=new List<Block>(chunks.Count);
        foreach(var mesh in chunks){
            var center=mesh.bounds.center;
            var points=mesh.vertices;
            for(int j=0;j<points.Length;j++)points[j]=(points[j]-center)*(gateDebris?.69f:b.wall>=0?.79f:.947f);
            mesh.vertices=points;mesh.RecalculateBounds();
            var g=new GameObject("Debris");g.transform.SetParent(transform);g.transform.position=center;
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            var fragment=g.AddComponent<MeshRenderer>();
            fragment.sharedMaterials=new[]{outside,inside};
            // Keep collision and shading on small rubble, without another sun pass per fragment.
            if(FreePlay&&mesh.bounds.size.sqrMagnitude<24)
                fragment.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var col=g.AddComponent<MeshCollider>();col.sharedMesh=mesh;col.convex=true;
            var part=g.AddComponent<Block>();part.shard=true;
            part.mass=Mathf.Max(.045f,b.mass/chunks.Count);
            Vector3 outward=(center-bounds.center).normalized;
            Vector3 away=(center-point).normalized;
            Vector3 speed=inherited*.6f+drift+(outward*.75f+away*.35f+Vector3.up*.31f)*scatter;
            if(gateDebris){
                // Split the shattered doors outwards over the parapets, clear of the second shot.
                float side=center.z<-2 ? -1:1;
                speed=new Vector3(3.8f+outward.x*2,1+outward.y*4,side*(6+3*Mathf.Abs(outward.z)));
                StartCoroutine(ShedGate(part,col));
            }
            part.Fall(speed*part.mass,center);
            if(FreePlay && part.mass>.85f)Track(part);
            if(b.retainingStone)ClearRollPath(col);
            part.body.angularVelocity=Random.onUnitSphere*Random.Range(3f,7f);
            shards.Add(part);debrisCount++;
        }
        for(int i=b.transform.childCount-1;i>=0;i--){
            var detail=b.transform.GetChild(i);
            // Short trim moves with its shard. Long beams must not span the new crack.
            var scale=detail.lossyScale;
            if(Workshop && detail.name=="Fittings")continue;
            if(detail.name!="Charge" && Mathf.Max(scale.x,scale.y,scale.z)>1.85f)continue;
            var nearest=shards[0];
            foreach(var p in shards)
                if((p.transform.position-detail.position).sqrMagnitude<(nearest.transform.position-detail.position).sqrMagnitude)nearest=p;
            detail.SetParent(nearest.transform,true);
        }
        foreach(var child in blocks)if(child && child.support==b)
            DropStructure(child,drift*.21f,.11f);
        b.gameObject.SetActive(false);blocks.Remove(b);Destroy(b.gameObject);
    }
}
}
