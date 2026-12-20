using System.Collections.Generic;
using UnityEngine;

namespace RuneSmash {
    // Clip each convex wall module in world space. Cap winding faces the removed half.
    public static class Section {
        public static Mesh Clip(MeshFilter obj, Plane plane){
            return Clip(obj.sharedMesh,obj.transform.localToWorldMatrix,obj.transform.position,plane);
        }
        public static Mesh Clip(Mesh src,Matrix4x4 toWorld,Vector3 origin,Plane plane,bool trim=false){
            var points=src.vertices;
            for(int i=0;i<points.Length;i++)points[i]=toWorld.MultiplyPoint3x4(points[i]);
            var indices=src.triangles;
            var stock=new List<Vector4>();
            bool crafted=src.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color) &&
                src.GetVertexAttributeDimension(UnityEngine.Rendering.VertexAttribute.TexCoord0)==4;
            if(crafted)src.GetUVs(0,stock);
            var uv=crafted?new List<Vector4>():null;
            var dye=crafted?new List<Color32>():null;
            var colors=crafted?src.colors32:null;var shade=crafted?colors[0]:default;
            var cuts=crafted?new List<Vector4>(4):null;
            var faces=new List<Vector3>();var edge=new List<Vector3>();
            var poly=new List<Vector3>(4);
            for(int i=0;i<indices.Length;i+=3){
                poly.Clear();cuts?.Clear();
                for(int k=0;k<3;k++){
                    var a=points[indices[i+k]];var b=points[indices[i+(k+1)%3]];
                    float da=plane.GetDistanceToPoint(a),db=plane.GetDistanceToPoint(b);
                    if(da>=0){poly.Add(a);if(crafted)cuts.Add(stock[indices[i+k]]);}
                    if((da<0)!=(db<0)){
                        var p=Vector3.Lerp(a,b,da/(da-db));
                        poly.Add(p);
                        if(crafted)cuts.Add(Vector4.Lerp(stock[indices[i+k]],stock[indices[i+(k+1)%3]],da/(da-db)));
                        if(!trim){
                            bool found=false;
                            for(int j=0;j<edge.Count;j++)if((edge[j]-p).sqrMagnitude<.000001f){found=true;break;}
                            if(!found)edge.Add(p);
                        }
                    }
                }
                for(int k=2;k<poly.Count;k++){
                    faces.Add(poly[0]);faces.Add(poly[k-1]);faces.Add(poly[k]);
                    if(crafted){uv.Add(cuts[0]);uv.Add(cuts[k-1]);uv.Add(cuts[k]);}
                    if(trim){
                        var c=colors[indices[i]];
                        dye.Add(c);dye.Add(c);dye.Add(c);
                    }
                }
            }
            // Trim combines many disjoint parts. A single cap would bridge open windows.
            if(trim){
                if(faces.Count<3)return null;
                var skin=new Mesh{name="Clipped fittings"};
                if(faces.Count>=65535)skin.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                int[] order=new int[faces.Count];
                for(int i=0;i<faces.Count;i++){faces[i]-=origin;order[i]=i;}
                skin.SetVertices(faces);skin.SetUVs(0,uv);skin.SetColors(dye);
                skin.SetTriangles(order,0);skin.RecalculateNormals();return skin;
            }
            if(edge.Count<3)return null;
            Vector3 center=Vector3.zero;
            foreach(var p in edge)center+=p;
            center/=edge.Count;
            var axis=(edge[0]-center).normalized;
            var perp=Vector3.Cross(-plane.normal,axis);
            float Angle(Vector3 a)=>Mathf.Atan2(Vector3.Dot(a-center,perp),Vector3.Dot(a-center,axis));
            edge.Sort((a,b)=>Angle(a).CompareTo(Angle(b)));
            var sides=new int[faces.Count];
            var cap=new int[3*edge.Count];
            for(int i=0;i<edge.Count;i++){
                faces.Add(center);faces.Add(edge[i]);faces.Add(edge[(i+1)%edge.Count]);
            }
            for(int i=0;i<sides.Length;i++)sides[i]=i;
            for(int i=0;i<cap.Length;i++)cap[i]=sides.Length+i;
            var result=new Mesh{name="Cut"};
            for(int i=0;i<faces.Count;i++)faces[i]-=origin;
            result.SetVertices(faces);result.subMeshCount=2;
            if(crafted){
                var inv=toWorld.inverse;
                for(int i=0;i<faces.Count;i++){
                    dye.Add(shade);
                    if(i<uv.Count)continue;
                    Vector3 q=inv.MultiplyPoint3x4(faces[i]+origin);
                    uv.Add(new Vector4(q.x,q.y,q.z,stock[0].w));
                }
                result.SetUVs(0,uv);result.SetColors(dye);
            }
            result.SetTriangles(sides,0);result.SetTriangles(cap,1);result.RecalculateNormals();
            return result;
        }
    }
}
