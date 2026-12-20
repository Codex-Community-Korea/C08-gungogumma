using System.Collections.Generic;
using UnityEngine;

namespace RuneSmash {
    // Clip each convex wall module in world space. Cap winding faces the removed half.
    public static class Section {
        public static Mesh Clip(MeshFilter obj, Plane plane){
            return Clip(obj.sharedMesh,obj.transform.localToWorldMatrix,obj.transform.position,plane);
        }
        public static Mesh Clip(Mesh src,Matrix4x4 toWorld,Vector3 origin,Plane plane){
            var points=src.vertices;
            for(int i=0;i<points.Length;i++)points[i]=toWorld.MultiplyPoint3x4(points[i]);
            var indices=src.triangles;
            var faces=new List<Vector3>();var edge=new List<Vector3>();
            for(int i=0;i<indices.Length;i+=3){
                var poly=new List<Vector3>();
                for(int k=0;k<3;k++){
                    var a=points[indices[i+k]];var b=points[indices[i+(k+1)%3]];
                    float da=plane.GetDistanceToPoint(a),db=plane.GetDistanceToPoint(b);
                    if(da>=0)poly.Add(a);
                    if((da<0)!=(db<0)){
                        var p=Vector3.Lerp(a,b,da/(da-db));
                        poly.Add(p);
                        if(!edge.Exists(e=>(e-p).sqrMagnitude<.000001f))edge.Add(p);
                    }
                }
                for(int k=2;k<poly.Count;k++)faces.AddRange(new[]{poly[0],poly[k-1],poly[k]});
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
            for(int i=0;i<edge.Count;i++)faces.AddRange(new[]{center,edge[i],edge[(i+1)%edge.Count]});
            for(int i=0;i<sides.Length;i++)sides[i]=i;
            for(int i=0;i<cap.Length;i++)cap[i]=sides.Length+i;
            var result=new Mesh{name="Cut"};
            for(int i=0;i<faces.Count;i++)faces[i]-=origin;
            result.SetVertices(faces);result.subMeshCount=2;
            result.SetTriangles(sides,0);result.SetTriangles(cap,1);result.RecalculateNormals();
            return result;
        }
    }
}
