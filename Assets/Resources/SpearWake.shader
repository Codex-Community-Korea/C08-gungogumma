Shader "RuneSmash/SpearWake" {
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" }
        Pass {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; half alpha:TEXCOORD1; };
            V vert(float3 p:POSITION, float2 uv:TEXCOORD0,half4 tint:COLOR){
                V o;o.clip=TransformObjectToHClip(p);o.uv=uv;o.alpha=tint.a;return o;
            }
            half4 frag(V i):SV_Target {
                float d=abs(2*i.uv.y-1);
                float strand=abs(d-.75+.05*sin(33*i.uv.x+_Time.y*31));
                float3 navy=float3(.025,.08,.29);
                float3 rgb=lerp(navy,float3(0,.91,1),1-smoothstep(.38,.61,d));
                rgb=lerp(rgb,float3(.96,1,1),1-smoothstep(.13,.27,d));
                rgb+=float3(.19,.85,1)*(1-smoothstep(.012,.081,strand));
                return half4(rgb,(1-smoothstep(.82,1,d))*i.alpha);
            }
            ENDHLSL
        }
    }
}
