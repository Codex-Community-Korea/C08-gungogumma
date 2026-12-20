using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace RuneSmash {
public partial class Diorama {
    const string Elm="w975530", DarkOak="w693A23", Iron="i41404A", Brass="gE1A04C",
        Stone="sDCC9AB", Granite="s847F80", Slate="t424658", Brick="bAD583A", Carmine="rEF3020",
        Pine="p506930", Lit="lFFB957", Snow="nF2F9FF", Water="a167382", Patina="i449485";
    const string stocks=" swigbtrplna";
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    static Quaternion Q(float x,float y,float z)=>Quaternion.Euler(x,y,z);
    static Vector3 Rad(float degrees,float radius=1)=>Q(0,degrees,0)*Vector3.back*radius;
    readonly Dictionary<string,Mesh> forms=new();
    readonly List<Mesh> fittings=new();
    Material craftPaint;
    // Stock coordinates and material type remain local to each fitting even in a combined mesh.
    sealed class Form {
        public List<Vector3> p=new();
        readonly List<int> tri=new();
        public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outwards){
            int i=p.Count;
            if(Vector3.Dot(Vector3.Cross(b-a,c-a)+Vector3.Cross(c-a,d-a),outwards)<0)(b,d)=(d,b);
            p.Add(a);p.Add(b);p.Add(c);p.Add(d);
            if(Vector3.Cross(b-a,c-a).sqrMagnitude>1e-14f){tri.Add(i);tri.Add(i+1);tri.Add(i+2);}
            if(Vector3.Cross(c-a,d-a).sqrMagnitude>1e-14f){tri.Add(i);tri.Add(i+2);tri.Add(i+3);}
        }
        public Mesh Finish(string finish,bool smooth=false){
            ColorUtility.TryParseHtmlString("#"+finish.Substring(1),out var c);
            int kind=stocks.IndexOf(finish[0]);
            var mesh=new Mesh{name="Carved "+finish};
            var uv=new List<Vector4>(p.Count);var colors=new List<Color32>(p.Count);
            foreach(var v in p){uv.Add(new Vector4(v.x,v.y,v.z,kind));colors.Add(c);}
            mesh.SetVertices(p);mesh.SetColors(colors);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);
            mesh.RecalculateNormals();
            if(smooth){
                var ns=mesh.normals;var sums=new Dictionary<Vector3,Vector3>();
                Vector3 Key(Vector3 v)=>Vector3Int.RoundToInt(v*10000);
                for(int i=0;i<p.Count;i++){var k=Key(p[i]);sums.TryGetValue(k,out var sum);sums[k]=sum+ns[i];}
                for(int i=0;i<p.Count;i++)ns[i]=sums[Key(p[i])].normalized;
                mesh.SetNormals(ns);
            }
            return mesh;
        }
    }
    Mesh Shape(string key,string finish,System.Action<Form> fill,bool smooth=false){
        key+=finish;
        if(!forms.TryGetValue(key,out var m)){var f=new Form();fill(f);forms[key]=m=f.Finish(finish,smooth);}
        return m;
    }
    Mesh Timber(Vector3 size,string color,float bevel=.04f){
        var h=size*.5f;
        float b=Min(bevel,Min(h.x,Min(h.y,h.z))*.52f);
        return Shape($"box{size:F4}/{b:F4}",color,f=>{
            var inner=h-Vector3.one*b;
            for(int axis=0;axis<3;axis++)for(int sign=-1;sign<=1;sign+=2){
                int u=(axis+1)%3,v=(axis+2)%3;
                Vector3 Point(int i,int j){
                    Vector3 q=default;q[axis]=h[axis]*sign;
                    q[u]=i==0?-h[u]:i==1?-inner[u]:i==2?inner[u]:h[u];
                    q[v]=j==0?-h[v]:j==1?-inner[v]:j==2?inner[v]:h[v];
                    var core=Vector3.Max(-inner,Vector3.Min(inner,q));
                    return core+(q-core).normalized*b;
                }
                int step=b>0?1:3;
                for(int i=0;i<3;i+=step)for(int j=0;j<3;j+=step){
                    var n=Vector3.zero;n[axis]=sign;
                    f.Face(Point(i,j),Point(i+step,j),Point(i+step,j+step),Point(i,j+step),n);
                }
            }
        });
    }
    Mesh Turned(float r,float top,float height,string color,int count=24,float bevel=.035f){
        return Shape($"turn{r}/{top}/{height}/{count}/{bevel}",color,f=>{
            float h=height/2,b=Min(bevel,Min(h*.5f,Min(r,top)*.42f));
            Vector2[] line={new(0,-h),new(r-b,-h),new(r,-h+b),new(top,h-b),new(top-b,h),new(0,h)};
            for(int i=0;i<count;i++){
                Vector3 a=Rad(360f*i/count),z=Rad(360f*(i+1)/count);
                Vector3 P(Vector3 dir,int j)=>dir*line[j].x+Vector3.up*line[j].y;
                for(int j=0;j<5;j++)f.Face(P(a,j),P(z,j),P(z,j+1),P(a,j+1),
                    (a+z)*(line[j+1].y-line[j].y)+Vector3.up*(line[j].x-line[j+1].x));
            }
        });
    }
    Mesh Globe(float r,string color,int n=40,float uneven=0){
        return Shape($"orb{r}/{n}/{uneven}",color,f=>{
            Vector3 P(int i,int j){
                var p=Q(0,i*360f/n,0)*Q(j*360f/n-90,0,0)*Vector3.back;
                return p*(r*(1+uneven*Sin(6*p.x+3*p.z)*Cos(5*p.y-2*p.z)));
            }
            for(int i=0;i<n;i++)for(int j=0;j<n/2;j++){
                var a=P(i,j);f.Face(a,P(i+1,j),P(i+1,j+1),P(i,j+1),a);
            }
        },uneven==0);
    }
    Mesh Tube(string key,string color,System.Func<float,Vector3> curve,float radius,int n=32,int sides=8){
        return Shape("tube"+key,color,f=>{
            Vector3[] prev=null;Vector3 prior=default,up=Vector3.forward;
            for(int i=0;i<=n;i++){
                float t=i/(float)n;
                var centre=curve(t);var tangent=(curve(t+.0001f)-curve(t-.0001f)).normalized;
                if(Abs(Vector3.Dot(tangent,up))>.995f)up=Vector3.right;
                var right=Vector3.Cross(up,tangent).normalized;up=Vector3.Cross(tangent,right);
                var ring=new Vector3[sides];
                for(int j=0;j<sides;j++){
                    float a=j*2*PI/sides;
                    ring[j]=centre+(right*Cos(a)+up*Sin(a))*radius;
                }
                if(i>0)for(int j=0;j<sides;j++){
                    int k=(j+1)%sides;
                    f.Face(prev[j],ring[j],ring[k],prev[k],prev[j]-prior);
                }
                prev=ring;prior=centre;
            }
        },true);
    }
    Transform Node(Transform parent,string label,Vector3 local,Quaternion rot=default){
        var t=new GameObject(label).transform;t.SetParent(parent,false);
        t.localPosition=local;t.localRotation=rot==default?Quaternion.identity:rot;
        return t;
    }
    Transform Make(Transform root,Mesh mesh,Vector3 p,Quaternion rot=default,string label="Detail"){
        var t=Node(root,label,p,rot);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=craftPaint;
        return t;
    }
    Transform Bar(Transform t,Vector3 p,Vector3 size,string c,Quaternion rot=default,float b=.04f)
        =>Make(t,Timber(size,c,b),p,rot);
    Transform Rod(Transform t,Vector3 p,float r,float h,string c,Quaternion rot=default,int n=20)
        =>Make(t,Turned(r,r,h,c,n),p,rot);
    Transform Eye(Transform t,Vector3 p,float rx,float ry,float wire,string color,Quaternion rot=default)
        =>Make(t,Tube($"eye{rx}/{ry}/{wire}",color,a=>V(rx*Cos(a*2*PI),ry*Sin(a*2*PI),0),wire,24),p,rot);
    Transform Beam(Transform t,Vector3 a,Vector3 b,float width,float depth,string c){
        var d=b-a;return Bar(t,(a+b)/2,V(d.magnitude,width,depth),c,Quaternion.FromToRotation(Vector3.right,d));
    }
    Block Member(Mesh m,Vector3 p,string label,Quaternion rot=default,Block below=null,bool sphere=false){
        var t=Make(transform,m,p,rot,label);
        if(sphere)t.gameObject.AddComponent<SphereCollider>().radius=m.bounds.extents.x;
        else if(m.vertexCount==24 || m.vertexCount==216)t.gameObject.AddComponent<BoxCollider>();
        else {var col=t.gameObject.AddComponent<MeshCollider>();col.sharedMesh=m;col.convex=true;}
        var b=t.gameObject.AddComponent<Block>();blocks.Add(b);b.support=below;
        var s=m.bounds.size;b.mass=Clamp(s.x*s.y*s.z*.24f,.5f,14);
        return b;
    }
    Block Board(Vector3 p,Vector3 size,string c,string label,Block support=null,Quaternion rot=default)
        =>Member(Timber(size,c),p,label,rot,support);
    // Merge only immobile trim under the same owner. Never merge supports or hit volumes.
    void Batch(Transform parent){
        var list=new List<CombineInstance>();var remove=new List<GameObject>();
        int total=0;
        foreach(Transform t in parent){
            if(t.childCount!=0 || t.name!="Detail" || t.GetComponent<Collider>() || !t.TryGetComponent<MeshFilter>(out var f))continue;
            list.Add(new CombineInstance{mesh=f.sharedMesh,transform=Matrix4x4.TRS(t.localPosition,t.localRotation,t.localScale)});
            total+=f.sharedMesh.vertexCount;remove.Add(t.gameObject);
        }
        if(list.Count<2)return;
        var m=new Mesh{name="Fittings"};
        if(total>=65535)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        m.CombineMeshes(list.ToArray());fittings.Add(m);
        Make(parent,m,default,default,"Fittings");
        foreach(var o in remove){o.SetActive(false);Destroy(o);}
    }
    void ClearCraft(){
        foreach(var m in forms.Values)Destroy(m);
        foreach(var m in fittings)Destroy(m);
        if(atmosphere)Destroy(atmosphere);
        if(craftPaint)Destroy(craftPaint);
        if(pipeline)pipeline.shadowDistance=priorShadow;
        meteors?.Dispose();
    }
}
}
