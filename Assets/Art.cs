using UnityEngine;
using System.Collections.Generic;

namespace RuneSmash
{
    public static class Art
    {
        static readonly Dictionary<string,Material> colors = new Dictionary<string,Material>();
        public static Material Paint(string hex){
            if (colors.TryGetValue(hex,out Material m) && m) return m;
            ColorUtility.TryParseHtmlString("#"+hex, out var color);
            m = new Material(Shader.Find(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline ?
                    "Universal Render Pipeline/Lit" : "Standard")) {color=color,name=hex};
            if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.32f);
            if(hex=="DB0510"||hex=="FFFCBE"||hex=="AD56EF"||hex=="CCFFFF"||hex=="1BD5DB"||hex=="FFF6A1"||hex=="19ccb7"||hex=="4DFFED"||hex=="FFC54A"||hex=="F94737"){
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor",color*.8f);
            }
            return colors[hex]=m;
        }
        public static Transform Part(Transform parent,string name,PrimitiveType kind,string color,bool solid=false){
            GameObject g=GameObject.CreatePrimitive(kind);
            g.name=name;
            if(!solid){
                g.layer=2;
                var col=g.GetComponent<Collider>();
                if(col){col.enabled=false;Object.Destroy(col);}
            }
            g.GetComponent<Renderer>().sharedMaterial=Paint(color);
            if(name=="Crosshair"||name=="Dot"||name=="Arrow"||name=="Flash"||name=="Slash")g.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            g.transform.SetParent(parent,false);
            return g.transform;
        }
        public static void Join(Transform t,Vector3 a,Vector3 b,float diameter){
            t.position=(a+b)/2;
            t.up=b-a;
            t.localScale=new Vector3(diameter,(a-b).magnitude/2,diameter);
        }
    }
}
