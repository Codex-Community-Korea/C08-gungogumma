using System.Collections.Generic;
using UnityEngine;

namespace RuneSmash {
    // Each site owns the part of the wall closer to it than to any other site.
    // Keep the full footprint at the joint. Only the raised faces are inset.
    static class Fieldstone {
        public static List<Vector2> Cell(List<Vector2> sites,int index,float half,float height){
            var poly=new List<Vector2>{new(-half,0),new(half,0),new(half,height),new(-half,height)};
            var next=new List<Vector2>();
            Vector2 center=sites[index];
            foreach(var other in sites){
                var axis=other-center;
                if(axis.sqrMagnitude<.001f || axis.sqrMagnitude>20)continue;
                var mid=(other+center)*.5f;
                next.Clear();
                Vector2 prev=poly[poly.Count-1];
                float a=Vector2.Dot(prev-mid,axis);
                foreach(var point in poly){
                    float b=Vector2.Dot(point-mid,axis);
                    if((a>0)!=(b>0))next.Add(Vector2.Lerp(prev,point,a/(a-b)));
                    if(b<=0)next.Add(point);
                    prev=point;a=b;
                }
                (poly,next)=(next,poly);
            }
            return poly;
        }

        public static float Area(List<Vector2> poly){
            float area=0;
            for(int i=1;i+1<poly.Count;i++)
                area+=Vector2.Dot(Vector2.Perpendicular(poly[i]-poly[0]),poly[i+1]-poly[0]);
            return Mathf.Abs(area)*.5f;
        }

        // Subtract the shaft's swept octagon. Keep convex fragments for PhysX and future cuts.
        public static List<List<Vector2>> Bore(List<Vector2> poly,Vector2 center,Vector2 span,float radius){
            var pieces=new List<List<Vector2>>();
            var inside=poly;
            for(int i=0;i<8;i++){
                float angle=i*Mathf.PI/4+.17f;
                var n=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float d=Vector2.Dot(n,center)+radius+Mathf.Abs(Vector2.Dot(n,span));
                var keep=new List<Vector2>();
                var next=new List<Vector2>();
                Vector2 prev=inside[inside.Count-1];
                float a=Vector2.Dot(prev,n)-d;
                foreach(var v in inside){
                    float b=Vector2.Dot(v,n)-d;
                    if((a>0)!=(b>0)){
                        Vector2 p=Vector2.Lerp(prev,v,a/(a-b));
                        keep.Add(p);next.Add(p);
                    }
                    (b>0?keep:next).Add(v);
                    a=b;prev=v;
                }
                if(next.Count<3)return null;
                if(Area(keep)>.015f)pieces.Add(keep);
                inside=next;
            }
            return Area(inside)>.0005f?pieces:null;
        }

        public static bool SharedEdge(List<Vector2> a,List<Vector2> b,out Vector2 mid){
            for(int i=0;i<a.Count;i++){
                var origin=a[i];var edge=a[(i+1)%a.Count]-origin;
                var tangent=edge.normalized;var normal=Vector2.Perpendicular(tangent);
                for(int j=0;j<b.Count;j++){
                    var start=b[j]-origin;var end=b[(j+1)%b.Count]-origin;
                    if(Mathf.Abs(Vector2.Dot(normal,start))>.001f || Mathf.Abs(Vector2.Dot(normal,end))>.001f)continue;
                    float lo=Mathf.Max(0,Vector2.Dot(tangent,end));
                    float hi=Mathf.Min(edge.magnitude,Vector2.Dot(tangent,start));
                    if(hi-lo<.015f)continue;
                    mid=origin+tangent*((lo+hi)*.5f);return true;
                }
            }
            mid=default;return false;
        }

        // Counterclockwise outline in local XY. The sides join exactly, even at T joints.
        public static Mesh Solid(List<Vector2> polygon,Vector2 center,float relief){
            var points=new List<Vector3>();
            var face=new List<int>();
            var joint=new List<int>();
            void Tri(List<int> group,Vector3 a,Vector3 b,Vector3 c){
                group.Add(points.Count);points.Add(a);
                group.Add(points.Count);points.Add(b);
                group.Add(points.Count);points.Add(c);
            }
            void Quad(List<int> group,Vector3 a,Vector3 b,Vector3 c,Vector3 d){
                Tri(group,a,b,c);Tri(group,a,c,d);
            }
            Vector3 V(int i,float scale,float z){
                Vector2 p=(polygon[i]-center)*scale;
                return new Vector3(p.x,p.y,z*.5f);
            }
            for(int i=0;i<polygon.Count;i++){
                int j=(i+1)%polygon.Count;
                Quad(face,V(i,1,-.46f),V(j,1,-.46f),V(j,1,.46f),V(i,1,.46f));
                foreach(int side in new[]{-1,1}){
                    int a=side>0?i:j,b=side>0?j:i;
                    Quad(joint,V(a,1,side*.46f),V(b,1,side*.46f),
                               V(b,.94f,side*.49f),V(a,.94f,side*.49f));
                    Quad(face,V(a,.94f,side*.49f),V(b,.94f,side*.49f),
                              V(b,.85f,side*relief),V(a,.85f,side*relief));
                    Tri(face,V(a,.85f,side*relief),V(b,.85f,side*relief),new Vector3(0,0,side*relief*.5f));
                }
            }
            var mesh=new Mesh{name="Fieldstone",subMeshCount=2};
            mesh.SetVertices(points);mesh.SetTriangles(face,0);mesh.SetTriangles(joint,1);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            return mesh;
        }
    }
}
