using UnityEngine;

namespace RuneSmash {
    // Record PhysX hits on the three independent working models, without campaign state.
    public sealed class MechanismContact : MonoBehaviour {
        internal System.Action<Collider,Vector3,float> impact;
        // Speculative contacts can start a physics step before the solver applies the impulse.
        void OnCollisionStay(Collision c)=>OnCollisionEnter(c);
        void OnCollisionEnter(Collision c){
            if(c.contactCount>0)impact?.Invoke(c.collider,c.GetContact(0).point,c.impulse.magnitude);
        }
    }
}
