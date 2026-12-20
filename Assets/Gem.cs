using System.Collections.Generic;
using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    Mesh crystalMesh;
    Material aura;
    Transform gleam, gemFace;
    Light radiance;
    float gemSize;
    Transform Gemstone(){
        var g=new GameObject("Star sapphire");
        g.transform.SetParent(transform);g.transform.position=goal;
        gemFace=new GameObject("Kite cut").transform;gemFace.SetParent(g.transform,false);
        gemSize=level==1?1.14f:level==0?.79f:.7f;
        var v=new List<Vector3>();
        string[] colors={"185899","49A8FF","CCFFFF","0D789E","1BD5DB","4DFFED","00AEC9"};
        var triangles=new List<int>[colors.Length];
        for(int i=0;i<triangles.Length;i++)triangles[i]=new List<int>();
        void Face(Vector3 a,Vector3 b,Vector3 c,int m){
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),a+b+c)<0)(b,c)=(c,b);
            triangles[m].Add(v.Count);v.Add(a*gemSize);
            triangles[m].Add(v.Count);v.Add(b*gemSize);
            triangles[m].Add(v.Count);v.Add(c*gemSize);
        }
        // Four inward-curved sides, a blue girdle, alternating bevels and a raised table.
        Vector3[] tips={Vector3.up,Vector3.right*.85f,Vector3.down*1.16f,Vector3.left*.85f,Vector3.up};
        for(int i=0;i<4;i++){
            Vector3 Edge(float t,float width,float depth){
                Vector3 p=Vector3.Lerp(tips[i],tips[i+1],t)*(1-1.14f*t*(1-t));
                return p*width+Vector3.back*depth;
            }
            for(int j=0;j<6;j++){
                float a=j/6f,b=(j+1)/6f;
                void Band(float outer,float z,float inner,float h,int c,int d){
                    Face(Edge(a,outer,z),Edge(b,outer,z),Edge(a,inner,h),c);
                    Face(Edge(a,inner,h),Edge(b,inner,h),Edge(b,outer,z),d);
                }
                Band(1,0,.93f,.052f,0,0);
                Band(.93f,.052f,.81f,.106f,1,i%2==0?2:1);
                Band(.81f,.106f,.57f,.246f,i>=2?2:3,i>=2?5:6);
                Band(.57f,.246f,.52f,.258f,0,3);
                Face(Edge(a,.52f,.258f),Edge(b,.52f,.258f),Vector3.back*.295f,i>=2?5:4);
                Face(Edge(a,1,0),Edge(b,1,0),Vector3.forward*.45f,i%2==0?3:6);
            }
        }
        crystalMesh=new Mesh{name="Sapphire",subMeshCount=colors.Length};crystalMesh.SetVertices(v);
        for(int i=0;i<colors.Length;i++)crystalMesh.SetTriangles(triangles[i],i);
        crystalMesh.RecalculateNormals();crystalMesh.RecalculateBounds();
        gemFace.gameObject.AddComponent<MeshFilter>().sharedMesh=crystalMesh;
        gemFace.gameObject.AddComponent<MeshRenderer>().sharedMaterials=System.Array.ConvertAll(colors,Art.Paint);
        var setting=Art.Part(gemFace,"Gold setting",PrimitiveType.Cube,"FFC54A");
        setting.localPosition=Vector3.up*1.08f*gemSize;
        setting.localScale=new Vector3(.18f,.24f,.19f)*gemSize;
        var link=Art.Part(gemFace,"Blue clasp",PrimitiveType.Cube,"49A8FF");
        link.localPosition=Vector3.up*.926f*gemSize;
        link.localScale=new Vector3(.29f,.16f,.26f)*gemSize;
        // The visual faces the player while held. Camera movement never pushes the physical core.
        var col=g.AddComponent<MeshCollider>();col.sharedMesh=crystalMesh;col.convex=true;
        radiance=g.AddComponent<Light>();radiance.type=LightType.Point;
        radiance.color=new Color(.11f,.94f,1);radiance.range=4.2f;radiance.shadows=LightShadows.None;
        gleam=Art.Part(g.transform,"Heart light",PrimitiveType.Quad,"4DFFED");
        aura=new Material(Resources.Load<Shader>("HeartGlow"));
        var glow=gleam.GetComponent<Renderer>();glow.sharedMaterial=aura;
        glow.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return g.transform;
    }
    void LateUpdate(){
        if(!gleam || won)return;
        float beat=.5f+.5f*Mathf.Sin(Time.time*4.7f);
        float visibleScale=Mathf.Clamp(UnitsForPixels(core.transform.position,14)/gemSize,1,3.65f);
        gemFace.localScale=Vector3.one*visibleScale;
        gemFace.rotation=cam.transform.rotation*Quaternion.Euler(0,9*Mathf.Sin(Time.time*1.6f),-33);
        Vector3 sight=(cam.transform.position-core.transform.position).normalized;
        gleam.SetPositionAndRotation(core.transform.position+sight*gemSize*.5f*visibleScale,cam.transform.rotation);
        gleam.localScale=Vector3.one*gemSize*visibleScale*(5.55f+.86f*beat);
        aura.SetFloat("_Energy",.65f+beat*.48f);
        radiance.intensity=.47f+beat*.43f;
    }
}
}
