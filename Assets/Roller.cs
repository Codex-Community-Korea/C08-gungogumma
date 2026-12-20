using UnityEngine;
using System.Collections.Generic;

namespace RuneSmash {
    // No Block component. An intact boulder occludes a stroke and never enters mesh cutting.
    public class Roller : MonoBehaviour {
        internal Diorama owner;
        internal Block stop;
        internal Rigidbody body;
        // Faceted icospheres avoid latitude bands and give each rock its own silhouette.
        static readonly Mesh[] rockShapes=new Mesh[9];
        internal static Mesh Granite(int seed){
            int key=seed%rockShapes.Length;
            if(rockShapes[key])return rockShapes[key];
            float t=(1+Mathf.Sqrt(5))*.5f;
            Vector3[] ico={
                new(-1,t,0),new(1,t,0),new(-1,-t,0),new(1,-t,0),
                new(0,-1,t),new(0,1,t),new(0,-1,-t),new(0,1,-t),
                new(t,0,-1),new(t,0,1),new(-t,0,-1),new(-t,0,1)};
            var vertices=new List<Vector3>();var indices=new List<int>();
            Vector3 Rough(Vector3 v){
                var n=v.normalized;
                float jitter=Mathf.Sin(Vector3.Dot(n,new Vector3(12.34f,17.2f,8.56f))+key*17.2f);
                return n*(1+.061f*jitter);
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c){
                if(Vector3.Dot(a,Vector3.Cross(b-a,c-a))<0)(b,c)=(c,b);
                indices.Add(vertices.Count);vertices.Add(Rough(a));
                indices.Add(vertices.Count);vertices.Add(Rough(b));
                indices.Add(vertices.Count);vertices.Add(Rough(c));
            }
            bool Edge(int a,int b)=>(ico[a]-ico[b]).sqrMagnitude<4.01f;
            for(int i=0;i<10;i++)for(int j=i+1;j<11;j++)for(int k=j+1;k<12;k++){
                if(!Edge(i,j)||!Edge(j,k)||!Edge(k,i))continue;
                var a=ico[i];var b=ico[j];var c=ico[k];
                Tri(a,a+b,c+a);Tri(b,b+c,a+b);Tri(c,c+a,b+c);Tri(a+b,b+c,c+a);
            }
            var shape=new Mesh{name="Granite"};shape.SetVertices(vertices);shape.SetTriangles(indices,0);
            shape.RecalculateNormals();return rockShapes[key]=shape;
        }
        public void Build(Diorama game,Block latch,float radius,int seed){
            owner=game;stop=latch;
            transform.localScale=Vector3.one*radius;
            transform.rotation=Quaternion.Euler(seed*39,seed*11,seed*28);
            gameObject.AddComponent<MeshFilter>().sharedMesh=Granite(seed);
            gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.Paint(seed%2==0?"D4893E":"D9944C");
            gameObject.AddComponent<SphereCollider>().radius=1;
            body=gameObject.AddComponent<Rigidbody>();body.mass=65;body.isKinematic=true;
        }
        void FixedUpdate(){
            if(!body.isKinematic || (stop && !stop.falling && stop.gameObject.activeSelf))return;
            body.isKinematic=false;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            body.WakeUp();owner.ReleaseScree(this);
        }
        void OnCollisionEnter(Collision c){
            var target=c.collider.GetComponent<Block>();
            if(c.contactCount==0 || !target || target.shard || c.relativeVelocity.sqrMagnitude<5)return;
            owner.RollImpact(target,c.GetContact(0).point,c.relativeVelocity.magnitude);
        }
    }
}
