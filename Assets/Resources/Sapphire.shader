Shader "RuneSmash/Sapphire" {
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 clip:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float grade:TEXCOORD2; };
            V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
                V o;
                o.world=TransformObjectToWorld(p);
                o.clip=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(n);
                o.grade=uv.x;
                return o;
            }
            half4 frag(V i):SV_Target {
                float3 N=normalize(i.normal), Vw=normalize(_WorldSpaceCameraPos-i.world);
                float3 R=reflect(-Vw,N);
                float rim=pow(1-saturate(dot(N,Vw)),3);
                float sky=saturate(.52+.45*R.y-.26*R.x);
                float strip=1-smoothstep(.015,.085,abs(dot(R,normalize(float3(.8,.29,-.51)))-.14));
                float glint=pow(saturate(dot(R,normalize(float3(-.46,.61,-.64)))),24);
                float key=saturate(.48+.5*dot(N,normalize(float3(-.67,.72,-.33))));
                // Interior return from the opposing facets and long, white studio reflections.
                float3 ray=refract(-Vw,N,.63);
                float3 local=TransformWorldToObjectDir(ray);
                float caustic=abs(frac(dot(local,float3(2.2,-1.5,2.9)))*2-1);
                float light=.42*sky+.33*key+.23*caustic;
                if(i.grade<.5)light+=.24;
                if(i.grade>2.5 && i.grade<3.5)light+=.19;
                if(i.grade>3.5 && i.grade<4.5)light*=.48;
                if(i.grade>4.5)light+=.17;
                float3 color=lerp(float3(.013,.085,.37),float3(.035,.77,.99),smoothstep(.12,.72,light));
                color=lerp(color,float3(.58,1,1),smoothstep(.68,1.04,light));
                color+=float3(.45,.65,.67)*rim+float3(.93,.99,1)*(.36*strip+glint);
                return half4(color,1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
