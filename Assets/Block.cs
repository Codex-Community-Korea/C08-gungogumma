using UnityEngine;
namespace RuneSmash {
    public class Block : MonoBehaviour {
        public Block support;
        internal bool bearing;
        internal System.Action<Block> onBreakOnce;
        internal void CreditOnce(){
            var callback=onBreakOnce;
            onBreakOnce=null;
            callback?.Invoke(this);
        }
        public Rigidbody body;
        public bool falling,shard;
        internal bool struck, retainingStone;
        internal float breakAt=float.PositiveInfinity;
        internal Vector3 contact;
        void OnCollisionEnter(Collision collision){
            if(contactListener!=null && collision.contactCount>0)contactListener(collision.collider.GetComponent<Block>(),collision.GetContact(0).point,collision.relativeVelocity);
            if(!falling || shard || wall>=0 || collision.contactCount==0 || struck)return;
            if(collision.relativeVelocity.sqrMagnitude<13 || collision.impulse.magnitude<mass*1.2f)return;
            contact=collision.GetContact(0).point;
            struck=true;breakAt=Time.time;
        }
        public int wall=-1, cell=-1;
        public bool suspended;
        internal System.Action<Block,Vector3,Vector3> contactListener;
        public float mass;
        void OnDestroy(){
            var filter=GetComponent<MeshFilter>();
            if(filter && filter.sharedMesh && (filter.sharedMesh.name=="Fieldstone"||filter.sharedMesh.name=="Cut"||filter.sharedMesh.name=="Tapered"))Destroy(filter.sharedMesh);
        }
        public void Fall(Vector3 kick, Vector3 at){
            if(!body)body=gameObject.AddComponent<Rigidbody>();
            CreditOnce();
            body.mass=mass;
            body.isKinematic=false;
            falling=true;
            body.AddForceAtPosition(kick,at,ForceMode.Impulse);
        }
    }
}
