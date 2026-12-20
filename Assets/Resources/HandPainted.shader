Shader "RuneSmash/HandPainted" {
    Properties {
        [MainColor] _BaseColor("Paint",Color)=(1,1,1,1)
        _Tooth("Grain",2D)="white"{}
        _Kind("Material",Float)=0
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            float _Kind;
            CBUFFER_END
            TEXTURE2D(_Tooth); SAMPLER(sampler_Tooth);
            struct Varyings {
                float4 clip:SV_POSITION;
                float3 pos:TEXCOORD0;
                float3 local:TEXCOORD1;
                half3 normal:TEXCOORD2;
                float3 model:TEXCOORD3;
                float fog:TEXCOORD4;
            };
            Varyings vert(float3 p:POSITION,float3 n:NORMAL){
                Varyings o;
                o.pos=TransformObjectToWorld(p);
                o.clip=TransformWorldToHClip(o.pos);
                o.normal=TransformObjectToWorldNormal(n);
                o.model=p;
                o.local=p*float3(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21),length(unity_ObjectToWorld._m02_m12_m22));
                o.fog=ComputeFogFactor(o.clip.z);
                return o;
            }
            float rnd(float2 x){
                float3 p=frac(x.xyx*.1031);
                p+=dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            half4 frag(Varyings v):SV_Target {
                float3 n=normalize(v.normal);
                float3 dir=GetWorldSpaceNormalizeViewDir(v.pos);
                float3 p=v.local;
                float2 wall=abs(n.z)>abs(n.x)?p.xy:p.zy;
                float2 uv=abs(n.y)>.76?p.xz:wall;
                if(_Kind==5 || _Kind==8 || _Kind==9)uv=v.pos.xz;
                if(_Kind==9 && abs(n.y)<.4)uv=float2(v.pos.x,v.pos.y+_Time.y*6.7);
                if(_Kind==4)uv=float2(p.x,p.z*.76+p.y*.25);
                float2 grainUV=uv+float2(.38,.24)*p.y;
                float4 tex=SAMPLE_TEXTURE2D(_Tooth,sampler_Tooth,grainUV/9.4);
                float4 detail=SAMPLE_TEXTURE2D(_Tooth,sampler_Tooth,(grainUV.yx*.59-grainUV*.81)/2.63);
                float wear=(tex.g-.5)*.24+(detail.r-.5)*.21+(tex.a-.5)*.15;
                float3 paint=_BaseColor.rgb;
                float height=0;
                float3 rim=float3(1,.9,.68);
                float facing=saturate(dot(n,dir));
                float shine=.035;
                if(_Kind==1 || _Kind==2 || _Kind==4){
                    bool tile=_Kind==4;
                    float2 brick=uv*(tile?float2(1.83,1.58):float2(.85,1.49));
                    brick+=tex.r*.047+detail.g*.019;
                    float row=floor(brick.y);brick.x+=frac(row*.5)+(tile?0:rnd(row.xx)*.43);
                    float2 cell=frac(brick);
                    float shade=rnd(floor(brick));
                    float seam=tile?.065+.08*pow(abs(cell.x*2-1),3):.026;
                    float2 dist=min(cell,1-cell);
                    float d=min(dist.x*1.18,min(cell.y-seam*.6,1-cell.y));
                    float aa=max(fwidth(brick.x),fwidth(brick.y));
                    float grout=1-smoothstep(.014,.032+aa*.81,d);
                    float bevel=1-smoothstep(.04,.095+aa*.83,d);
                    float visible=1-smoothstep(.21,.68,aa);
                    float lip=bevel-grout;
                    float relief=(shade-.5)*.15-grout*(tile?.49:.31)+lip*(cell.y<.5?.22:-.14);
                    if(tile)relief+=.13*cell.y-.03;
                    float weight=(_Kind==1?.38:1)*visible;
                    paint*=1+relief*weight+wear*.82;
                    paint+=rim*lip*weight*.053;
                    height=weight*(lip-grout)*.035;
                    shine=tile?.16:.027;
                }else if(_Kind==3){
                    float2 timber=uv*float2(.105,1.33);
                    float grain=SAMPLE_TEXTURE2D(_Tooth,sampler_Tooth,timber+tex.g*.06).r;
                    paint*=.91+grain*.22+wear;
                    paint+=rim*.034*(1-smoothstep(.027,.055,abs(grain-.37)));
                    shine=.1;
                }else if(_Kind==5){
                    float hummock=tex.r*.48+detail.g*.2+tex.b*.32;
                    paint=lerp(paint*float3(.57,.74,.73),paint*float3(1.09,.99,.84),smoothstep(.23,.75,hummock));
                    paint*=.88+wear*.57+.09*detail.b;
                    paint+=float3(.14,.13,.037)*smoothstep(.74,.94,tex.a);
                }else if(_Kind==6){
                    float strata=sin((p.y+.26*p.x)*9+tex.g*4+detail.b*1.7);
                    paint*=.9+wear*.89+.026*strata+.13*tex.b;
                    paint+=rim*.066*smoothstep(.67,.94,detail.r);
                }else if(_Kind==7){
                    paint*=.95+wear*1.19+.19*v.model.y;
                    paint+=float3(.12,.1,.012)*smoothstep(.46,.87,tex.b);
                }else if(_Kind==8){
                    paint*=.97+wear*.95+.1*detail.b;
                    paint*=1-.16*smoothstep(.66,.84,tex.r);
                }else if(_Kind==9){
                    float wave=SAMPLE_TEXTURE2D(_Tooth,sampler_Tooth,uv*float2(.038,.16)+float2(0,_Time.y*.057)).g;
                    float water=lerp(wave,tex.r,.14);
                    paint*=.77+.39*water;
                    paint+=float3(.25,.38,.39)*smoothstep(.69,.91,water);
                    shine=.28;
                }else{
                    shine=.58;
                    paint*=1+wear;
                }
                Light sun=GetMainLight(TransformWorldToShadowCoord(v.pos));
                float ndl=saturate(dot(n,sun.direction));
                float lit=sun.shadowAttenuation;
                float3 fill=lerp(float3(.29,.235,.19),float3(.54,.57,.63),n.y*.5+.5);
                float3 direct=ndl*float3(1,.90,.76)*.65*lit;
                float spec=pow(saturate(dot(n,normalize(sun.direction+dir))),21)*shine*lit;
                float3 col=paint*(fill+direct)+rim*(spec+height+.065*pow(1-facing,3)*lit);
                #if defined(_ADDITIONAL_LIGHTS)
                    uint count=GetAdditionalLightsCount();
                    for(uint i=0;i<count;i++){
                        Light lamp=GetAdditionalLight(i,v.pos);
                        col+=lamp.color*lamp.distanceAttenuation*saturate(dot(n,lamp.direction))*(paint+.15)*.75;
                    }
                #endif
                float cameraDepth=-TransformWorldToView(v.pos).z;
                float mist=saturate(cameraDepth*unity_FogParams.z+unity_FogParams.w);
                return half4(lerp(unity_FogColor.rgb,col,mist),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
