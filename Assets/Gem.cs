using System.Collections.Generic;
using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    Mesh crystalMesh;
    readonly Mesh[] crystalQuarters=new Mesh[4];
    Material sapphire, aura;
    Transform gemFace;
    Light radiance;
    float gemSize;
    // Each band runs clockwise around four straight edges. A separate vertex per face
    // keeps the hard edges of the crown, polished girdle and deep pavilion.
    sealed class Facets {
        readonly List<Vector3> points=new();
        readonly List<Vector2> finish=new();
        readonly List<int> triangles=new();
        public void Tri(Vector3 a,Vector3 b,Vector3 c,int kind,Vector3 outward){
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),outward)<0)(b,c)=(c,b);
            int first=points.Count;
            points.Add(a);points.Add(b);points.Add(c);
            for(int i=0;i<3;i++){triangles.Add(first+i);finish.Add(new Vector2(kind,0));}
        }
        public Mesh Bake(string name){
            Mesh mesh=new Mesh{name=name};
            mesh.SetVertices(points);mesh.SetUVs(0,finish);mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            return mesh;
        }
    }
    void CutSapphire(){
        Vector3[] tips={Vector3.up*1.135f,Vector3.right*.758f,Vector3.down*1.135f,Vector3.left*.758f};
        const int span=4;
        // Local radius, Z. The front and back have different cuts.
        Vector2[] rings={new(.41f,-.52f),new(.72f,-.389f),new(.96f,-.133f),
            new(1,-.052f),new(1,.052f),new(.94f,.154f),new(.61f,.421f),new(.26f,.57f)};
        int[] grades={1,2,3,4,3,2,1};
        var front=Vector3.back*.603f*gemSize;
        var back=Vector3.forward*.65f*gemSize;
        var all=new Facets();
        Vector3 Vertex(int k,int ring){
            k=(k+4*span)%(4*span);
            int i=k/span;
            float t=k%span/(float)span;
            var cut=rings[ring];
            float notch=ring<2 || ring>5?-.19f:0;
            Vector3 p=Vector3.Lerp(tips[i],tips[(i+1)%4],t)*cut.x*(1-notch*t*(1-t));
            p.z=cut.y*(1+(k%2==1 && (ring==1||ring==6)?.093f:0));
            return p*gemSize;
        }
        for(int tip=0;tip<4;tip++){
            var piece=new Facets();
            void Face(Vector3 a,Vector3 b,Vector3 c,int kind){
                Vector3 normal=a+b+c;
                all.Tri(a,b,c,kind,normal);piece.Tri(a,b,c,kind,normal);
            }
            int first=tip*span-span/2,last=first+span;
            for(int k=first;k<last;k++){
                Face(front,Vertex(k,0),Vertex(k+1,0),0);
                for(int r=0;r<rings.Length-1;r++){
                    var a=Vertex(k,r);var b=Vertex(k+1,r);
                    var c=Vertex(k+1,r+1);var d=Vertex(k,r+1);
                    if(k%2==0){Face(a,b,c,grades[r]);Face(c,d,a,grades[r]);}
                    else{Face(a,b,d,grades[r]);Face(b,c,d,grades[r]);}
                }
                Face(back,Vertex(k,7),Vertex(k+1,7),2);
            }
            // Close only the newly exposed radial cut faces, never the intact crystal.
            foreach(int k in new[]{first,last}){
                Vector3 outside=Vector3.Cross(Vector3.forward,Vertex(k,3))*(k==first?1:-1);
                var prev=front;
                for(int j=0;j<=rings.Length;j++){
                    var next=j==rings.Length?back:Vertex(k,j);
                    piece.Tri(Vector3.zero,prev,next,5,outside);
                    prev=next;
                }
            }
            crystalQuarters[tip]=piece.Bake("Sapphire tip "+tip);
        }
        crystalMesh=all.Bake("Four point sapphire");
    }

    Transform Gemstone(){
        var g=new GameObject("Lozenge sapphire");
        g.transform.SetParent(transform);g.transform.position=goal;
        g.transform.rotation=Quaternion.Euler(9,-17,0);
        gemSize=level==1?1.14f:level==0?.79f:.7f;
        CutSapphire();
        sapphire=new Material(Resources.Load<Shader>("Sapphire"));
        Transform Mount(string name,Mesh mesh,Transform parent){
            var part=new GameObject(name);
            part.transform.SetParent(parent,false);
            part.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial=sapphire;
            return part.transform;
        }
        gemFace=Mount("Lozenge cut",crystalMesh,g.transform);
        var col=g.AddComponent<MeshCollider>();col.sharedMesh=crystalMesh;col.convex=true;
        radiance=g.AddComponent<Light>();radiance.type=LightType.Point;
        radiance.color=new Color(.11f,.94f,1);radiance.range=4.2f;radiance.shadows=LightShadows.None;
        var shell=Art.Part(g.transform,"Crystal radiance",PrimitiveType.Sphere,"4DFFED");
        shell.localScale=Vector3.one*gemSize*4.9f;
        aura=new Material(Resources.Load<Shader>("SapphireGlow"));
        var glow=shell.GetComponent<Renderer>();glow.sharedMaterial=aura;
        glow.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return g.transform;
    }
    void LateUpdate(){
        if(!radiance || won)return;
        float beat=.5f+.5f*Mathf.Sin(Time.time*4.7f);
        radiance.intensity=.47f+beat*.43f;
    }
}
}
