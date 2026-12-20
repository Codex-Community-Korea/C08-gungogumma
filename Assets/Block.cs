using UnityEngine;
namespace RuneSmash {
    public class Block : MonoBehaviour {
        public Block support;
        public Rigidbody body;
        public bool falling;
        public int wall=-1, cell=-1;
        public bool suspended;
        public float mass;
        void OnDestroy(){
            var filter=GetComponent<MeshFilter>();
            if(filter && filter.sharedMesh && (filter.sharedMesh.name=="Fieldstone"||filter.sharedMesh.name=="Cut"||filter.sharedMesh.name=="Tapered"))Destroy(filter.sharedMesh);
        }
        public void Fall(Vector3 kick, Vector3 at){
            if(!body)body=gameObject.AddComponent<Rigidbody>();
            body.mass=mass;
            body.isKinematic=false;
            falling=true;
            body.AddForceAtPosition(kick,at,ForceMode.Impulse);
        }
    }
}
