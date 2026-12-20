using System;
using UnityEngine;

namespace RuneSmash
{
    // Mesh data is shared with the standalone GLB. Only the bands deform.
    public sealed class RuneFork : MonoBehaviour
    {
        [Serializable] class Shape { public string part, color; public float[] xyz; }
        [Serializable] class Model { public Shape[] parts; }
        public const float Height = 2.87f;
        public const float SpearLength = 3.12f;
        public Transform spear, pouch;
        public Transform[] bands = new Transform[4];
        public Vector3 Mouth => transform.TransformPoint(Vector3.up * Height);

        public void Assemble()
        {
            var frame = Child("Carved Y");
            spear = Child("Sun spear");
            pouch = Child("Pocket");
            var data = JsonUtility.FromJson<Model>(Resources.Load<TextAsset>("RuneFork").text);
            foreach (var s in data.parts)
            {
                var go = new GameObject(s.part+" "+s.color);
                go.transform.SetParent(s.part=="frame" ? frame : s.part=="pouch" ? pouch : spear, false);
                Vector3[] xyz = new Vector3[s.xyz.Length/3];
                int[] index = new int[xyz.Length];
                for(int i=0;i<xyz.Length;i++){
                    xyz[i] = new Vector3(s.xyz[3*i],s.xyz[3*i+1],s.xyz[3*i+2]);
                    index[i] = i;
                }
                var mesh = new Mesh {name=go.name, vertices=xyz, triangles=index};
                mesh.RecalculateNormals();
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = Art.Paint(s.color);
            }
            for(int i=0;i<4;i++)
                bands[i] = Art.Part(transform,"Elastic",PrimitiveType.Cylinder,"FFAC38");
            Load(0,Vector3.forward);
        }

        Transform Child(string title){
            var t = new GameObject(title).transform;
            t.SetParent(transform,false);
            return t;
        }

        public void Load(float power, Vector3 aim)
        {
            transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(aim,Vector3.up));
            Vector3 rest = Mouth - transform.forward*.27f;
            Vector3 pulled = rest - aim*(power*1.65f);
            pouch.position=pulled;
            spear.SetPositionAndRotation(pulled,Quaternion.LookRotation(aim));
            Tension(pulled);
        }

        public void Tension(Vector3 point)
        {
            pouch.position=point;
            for(int i=0;i<4;i++){
                Vector3 offset = transform.up*(i%2==0?.035f:-.035f);
                Vector3 end = Mouth+transform.right*(i<2?-1.1f:1.1f)-transform.forward*.26f;
                Art.Join(bands[i],end+offset,point+offset,.06f);
            }
        }
    }
}
