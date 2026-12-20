Shader "RuneSmash/SapphireGlow" {
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" }
        Pass {
            Blend One One
            Cull Front ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 clip:SV_POSITION; float3 world:TEXCOORD0; float3 radial:TEXCOORD1; };
            V vert(float3 p:POSITION){
                V o;o.world=TransformObjectToWorld(p);o.clip=TransformWorldToHClip(o.world);
                o.radial=o.world-TransformObjectToWorld(float3(0,0,0));
                return o;
            }
            half4 frag(V i):SV_Target {
                float3 eye=normalize(_WorldSpaceCameraPos-i.world);
                float3 radial=normalize(i.radial);
                float3 off=radial-eye*dot(radial,eye);
                float r=saturate(length(off));
                float3 local=TransformWorldToObjectDir(off);
                float ray=pow(saturate(max(abs(local.x),abs(local.y))),42);
                float pulse=.9+.27*sin(_Time.y*4.7);
                return half4(float3(.06,.85,1)*pulse*pow(1-r,2)*(.82+1.48*ray),0);
            }
            ENDHLSL
        }
    }
}
