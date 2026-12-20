using System.Collections.Generic;
using UnityEngine;

namespace RuneSmash {
public partial class Diorama {
    void BoreWall(Block source,Vector3 point,Vector3 direction,float power){
        var wall=ramparts[source.wall];
        var root=wall[source.cell];
        var rot=source.transform.rotation;
        Vector3 origin=source.transform.position-rot*(Vector3)root.center;
        Vector3 World(Vector2 p)=>origin+rot*(Vector3)p;
        Vector3 local=Quaternion.Inverse(rot)*(point-origin);
        Vector3 incoming=Quaternion.Inverse(rot)*direction;
        // A nearly parallel hit or a previously slashed stone only chips the struck remnant.
        if(root.outline==null || Mathf.Abs(incoming.z)<.38f){
            source.transform.localScale*=.64f;
            source.Fall(direction*source.mass*(4+power*6),point);
            return;
        }
        var slope=new Vector2(incoming.x,incoming.y)/incoming.z;
        Vector2 center=(Vector2)local-slope*local.z;
        int initial=wall.Count;
        var changed=new List<int>();
        for(int i=0;i<initial;i++){
            var old=wall[i];var host=old.block;
            if(!host||host.falling||!host.gameObject.activeSelf||old.outline==null||(old.center-center).sqrMagnitude>6.25f)continue;
            var pieces=Fieldstone.Bore(old.outline,center,slope*.27f,Balance.BoreRadius(power));
            if(pieces==null)continue;
            host.CreditOnce();
            foreach(int k in old.joints.Keys)wall[k].joints.Remove(i);
            old.joints.Clear();
            if(pieces.Count==0){
                host.transform.localScale*=.45f;
                var radial=Vector3.ProjectOnPlane(host.transform.position-point,direction).normalized;
                host.Fall((direction*(4+power*4)+radial*3)*host.mass,host.transform.position);
                host.body.angularVelocity=Vector3.Cross(direction,radial)*7;
                continue;
            }
            pieces.Sort((a,b)=>Fieldstone.Area(b).CompareTo(Fieldstone.Area(a)));
            var renderer=host.GetComponent<MeshRenderer>();
            var colors=renderer.sharedMaterials;
            var previousPosition=host.transform.position;
            var oldMesh=host.GetComponent<MeshFilter>().sharedMesh;
            var parts=new List<Block>();
            foreach(var poly in pieces){
                Vector2 c=Vector2.zero;
                foreach(var p in poly)c+=p;
                c/=poly.Count;
                var mesh=Fieldstone.Solid(poly,c,.53f);
                var fragment=host;
                if(parts.Count>0){
                    var g=new GameObject("Stone fragment");g.transform.SetParent(transform);
                    g.AddComponent<MeshFilter>();g.AddComponent<MeshRenderer>().sharedMaterials=colors;
                    g.AddComponent<MeshCollider>();
                    fragment=g.AddComponent<Block>();fragment.wall=source.wall;fragment.cell=wall.Count;
                    blocks.Add(fragment);wall.Add(new StoneCell{block=fragment});
                }
                fragment.mass=Mathf.Max(.09f,Fieldstone.Area(poly)*.38f);
                fragment.transform.SetPositionAndRotation(World(c),rot);
                fragment.GetComponent<MeshFilter>().sharedMesh=mesh;
                var col=fragment.GetComponent<MeshCollider>();col.sharedMesh=mesh;col.convex=true;
                var cell=wall[fragment.cell];cell.center=c;cell.outline=poly;
                cell.grounded=poly.Exists(p=>p.y<.0001f);
                parts.Add(fragment);changed.Add(fragment.cell);
            }
            // Preserve the world position of attached charges and trim while recentering.
            var shift=host.transform.position-previousPosition;
            for(int child=host.transform.childCount-1;child>=0;child--){
                var detail=host.transform.GetChild(child);
                detail.position-=shift;
                if(detail.name!="Charge")continue;
                Block nearest=host;
                foreach(var p in parts)
                    if((p.transform.position-detail.position).sqrMagnitude<(nearest.transform.position-detail.position).sqrMagnitude)nearest=p;
                detail.SetParent(nearest.transform,true);
            }
            Destroy(oldMesh);
        }
        foreach(int i in changed){
            var a=wall[i];
            for(int j=0;j<wall.Count;j++){
                var b=wall[j];
                if(i==j || b.outline==null || !b.block || b.block.falling || (a.center-b.center).sqrMagnitude>9)continue;
                if(Fieldstone.SharedEdge(a.outline,b.outline,out var mid))a.joints[j]=b.joints[i]=World(mid);
            }
        }
    }
}
}
