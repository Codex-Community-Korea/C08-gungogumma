Shader "RuneSmash/HeartGlow" {
    Properties {
        _Tint ("Light color", Color) = (0.03,0.8,1,1)
        _Energy ("Light intensity", Float) = 1
        _Ring ("Ring radius", Float) = 0
    }
    SubShader {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" }
        Pass {
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float _Energy, _Ring;
            CBUFFER_END
            struct Varyings { float4 position:SV_POSITION; float2 center:TEXCOORD0; };
            Varyings vert(float3 p:POSITION, float2 uv:TEXCOORD0) {
                Varyings o;
                o.position=TransformObjectToHClip(p);
                o.center=uv*2-1;
                return o;
            }
            half4 frag(Varyings i):SV_Target {
                float2 p=i.center;
                float r=length(p);
                float a=atan2(p.y,p.x)+sin(_Time.y*1.6)*.055;
                float halo=pow(saturate(1-r),3);
                float ray=pow(saturate(cos(6*a)),22)*pow(saturate(1-r),2.4);
                float flare=exp(-abs(p.y)*90)*pow(saturate(1-abs(p.x)),1.8);
                float ring=exp(-abs(r-_Ring)*100)*step(.01,_Ring);
                float mask=smoothstep(.08,.28,r);
                return half4(_Tint.rgb*_Energy*(halo*.72+(ray*1.7+flare)*mask+ring*.82),0);
            }
            ENDHLSL
        }
    }
}
