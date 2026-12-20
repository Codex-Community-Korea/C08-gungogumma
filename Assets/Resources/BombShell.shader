Shader "RuneSmash/BombShell" {
    Properties {
        _Shell ("Shell",Color) = (1,.48,.51,.70)
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Shell;
            CBUFFER_END
            struct Varyings { float4 position:SV_POSITION; float3 normal:TEXCOORD0; float3 eye:TEXCOORD1; };
            Varyings vert(float3 p:POSITION,float3 n:NORMAL){
                Varyings o;
                float3 worldPos=TransformObjectToWorld(p);
                o.position=TransformWorldToHClip(worldPos);
                o.normal=TransformObjectToWorldNormal(n);
                o.eye=GetCameraPositionWS()-worldPos;
                return o;
            }
            half4 frag(Varyings input):SV_Target {
                float3 n=normalize(input.normal);
                float rim=pow(1-saturate(dot(n,normalize(input.eye))),2.1);
                float3 v=mul((float3x3)UNITY_MATRIX_V,n);
                float gloss=pow(saturate(dot(v,normalize(float3(-.42,.55,.81)))),90);
                return half4(_Shell.rgb+float3(1,.48,.38)*rim+gloss,_Shell.a);
            }
            ENDHLSL
        }
    }
}
