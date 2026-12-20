using UnityEngine;
using System.Collections.Generic;

namespace RuneSmash {
// Only the plaza can start the fracture wave. Resolve scenery contacts outside PhysX.
public class TowerImpact : MonoBehaviour {
    internal const float Mass=38f;
    internal Collider ground;
    internal bool landed;
    internal Vector3 point;
    internal float speed;
    internal readonly HashSet<Block> obstacles=new();

    void OnCollisionEnter(Collision hit)=>Contact(hit);
    void OnCollisionStay(Collision hit)=>Contact(hit);
    void Contact(Collision hit){
        if(landed || hit.contactCount==0)return;
        if(hit.collider==ground){
            for(int i=0;i<hit.contactCount;i++){
                var contact=hit.GetContact(i);
                // The heel can brush the plaza immediately beside the plinth.
                var p=contact.point;
                if(p.x*p.x+p.z*p.z<16f && transform.up.y>.65f)continue;
                if(contact.separation>.01f || hit.impulse.sqrMagnitude<1f)continue;
                landed=true;
                point=contact.point;
                speed=Mathf.Max(hit.relativeVelocity.magnitude,hit.impulse.magnitude/Mass);
                return;
            }
        }else if(hit.impulse.sqrMagnitude>4f && hit.collider.TryGetComponent<Block>(out var b)
                 && !b.falling && !b.suspended)obstacles.Add(b);
    }
}
}
