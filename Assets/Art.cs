using UnityEngine;
using System.Collections.Generic;

namespace RuneSmash
{
    public static class Art
    {
        static readonly Dictionary<string,Material> colors = new Dictionary<string,Material>();
        static Texture2D grain;
        // One repeatable mipmapped atlas. Four independently tileable scales of value noise.
        internal static Texture2D Grain(){
            if(grain)return grain;
            const int N=256;
            var values=new Color[N*N];
            var rng=new System.Random(951);
            foreach(int cell in new[]{4,16,64,256}){
                var lattice=new float[cell*cell];
                for(int i=0;i<lattice.Length;i++)lattice[i]=(float)rng.NextDouble();
                int channel=cell==4?0:cell==16?1:cell==64?2:3;
                float Sample(int x,int y)=>lattice[(y%cell)*cell+x%cell];
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    float u=(float)x*cell/N,w=(float)y*cell/N;
                    int a=(int)u,b=(int)w;
                    float s=Mathf.SmoothStep(0,1,u-a),t=Mathf.SmoothStep(0,1,w-b);
                    values[y*N+x][channel]=Mathf.Lerp(Mathf.Lerp(Sample(a,b),Sample(a+1,b),s),
                        Mathf.Lerp(Sample(a,b+1),Sample(a+1,b+1),s),t);
                }
            }
            grain=new Texture2D(N,N,TextureFormat.RGBA32,true,true){name="Pigment",filterMode=FilterMode.Trilinear};
            grain.SetPixels(values);grain.Apply(true,true);
            return grain;
        }
        static readonly Dictionary<string,int> surfaces=new();
        static Art(){
            void Assign(int kind,string palette){foreach(var hex in palette.Split(' '))surfaces[hex]=kind;}
            Assign(1,"F5CF98 F5CE8A F7D398 F2CA8C D49D63 E8BB80 EAC28A F6D59F E3BE8B");
            Assign(2,"F2C387 E9B576 F7CE90 EFBF82 EAC18B D39856 BA754C DA995A F4D39A E8B478 AE7046 EBC083");
            Assign(3,"7D432A 794427 794428 8F532E 914923 965126 B56833 7A4326 8F5130 905230 773F22 A5562A C57D39 6B3930 77432A 693121 B48158 D1823D E0934D 81543E");
            Assign(4,"AD3E25 344865 BE4827 874129 37405C 3E427D 55518D A94422 374863 BB472A 354564 B54C27 B74627 354666 96381C C6572A 455071 A44325 3F536A B94220 B54423 CA5630 35425B 384067 B73D28 374865 C5472E B33620 CD492F");
            Assign(5,"8DB44F 95AD45 98B447 839F3D 9EB94F A6B550 89A94E 92AE43 839E39");
            Assign(6,"AD805F 9F6B4A D69E6D BD865D D4893E D9944C BB7950 EBCB9D D4AD81 F1D7AB CEAA83 E5C79F");
            Assign(7,"24785A 449649 E79025 9EC344 22695C 268568 60B557 648B38 458344 739D33 9BBE39 345F39 528630 60A041 BBD34D 346E47 558735 60AC46 64933B 789D31 98BE3E 53752A 91B93C");
            Assign(8,"D79752 D29151 DD9D57 DAAB6C D3A464 D9B47A EBC582 DBAB6C F5D197 D7A165 E6AF72");
            Assign(9,"267D93 2A93B2 64D3DF 359DB7 158AA3 357DA1");
            Assign(10,"F4A618 FFCB3B D48A22 FFD465 C7802A E29A39 EBAB49 F4AB34");
        }
        public static Material Paint(string hex){
            if (colors.TryGetValue(hex,out Material m) && m) return m;
            ColorUtility.TryParseHtmlString("#"+hex, out var color);
            if(surfaces.TryGetValue(hex,out int kind)){
                m=new Material(Resources.Load<Shader>("HandPainted")){color=color,name=hex};
                m.SetFloat("_Kind",kind);m.SetTexture("_Tooth",Grain());
                return colors[hex]=m;
            }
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
