Shader "RuneSmash/MeteorLava" {
    Properties {
        _Heat ("Ember brightness",Range(0,4)) = 1.5
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Back
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Heat;
            CBUFFER_END
            struct Attributes {
                float3 pos : POSITION;
                float3 normal : NORMAL;
                half4 paint : COLOR;
                float3 emission : TEXCOORD1;
            };
            struct Varyings {
                float4 clip : SV_POSITION;
                float3 pos : TEXCOORD0;
                float3 n : TEXCOORD1;
                half3 paint : TEXCOORD2;
                float3 emission : TEXCOORD3;
            };
            Varyings vert(Attributes a) {
                Varyings o;
                o.pos=TransformObjectToWorld(a.pos);
                o.clip=TransformWorldToHClip(o.pos);
                o.n=TransformObjectToWorldNormal(a.normal);
                o.paint=a.paint.rgb;
                o.emission=a.emission;
                return o;
            }
            half4 frag(Varyings i):SV_Target {
                float3 n=normalize(i.n);
                float3 eye=GetWorldSpaceNormalizeViewDir(i.pos);
                float edge=pow(1-saturate(dot(n,eye)),3);
                float lightWeight=.44+1.12*saturate(dot(n,normalize(float3(-.5,.82,-.43))));
                float3 paint=i.paint;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    paint=SRGBToLinear(paint);
                #endif
                float3 rgb=paint*lightWeight+edge*float3(.29,.056,.012);
                rgb+=i.emission*(_Heat*(.92+.08*sin(_Time.y*7)));
                return half4(rgb,1);
            }
            ENDHLSL
        }
    }
}
