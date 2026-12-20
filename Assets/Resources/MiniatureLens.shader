Shader "RuneSmash/MiniatureLens" {
 SubShader {
    Tags { "RenderPipeline"="UniversalPipeline" }
    Pass {
        ZTest Always ZWrite Off Cull Off
        HLSLPROGRAM
        #pragma vertex Vert
        #pragma fragment Frag
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        float4 _LensPlane; // horizontal normal, offset, radius
        float4 _LensTarget; // world centre of the active subject, protected radius
        float4 _LensLineA, _LensLineB;
        float _LensEnabled;
        float4 _ExhibitLens;
        half3 Scene(float2 uv){return SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv).rgb;}
        half4 Frag(Varyings input):SV_Target {
            float2 uv=input.texcoord;
            half3 original=Scene(uv);
            if(_LensEnabled<.5)return half4(original,1);
            float z=SampleSceneDepth(uv);
            #if !UNITY_REVERSED_Z
                z=lerp(UNITY_NEAR_CLIP_VALUE,1,z);
            #endif
            float3 pos=ComputeWorldSpacePosition(uv,z,UNITY_MATRIX_I_VP);
            // During the win animation the jewel and its fragments sit just in front of the camera.
            if(_LensTarget.w>3.5 && distance(_WorldSpaceCameraPos,pos)<3.0)return half4(original,1);
            // A plane through the action, independent of the subject's height.
            float away=abs(dot(pos.xz,_LensPlane.xy)-_LensPlane.z);
            float coc=smoothstep(2.1,_LensPlane.w,away);
            coc*=smoothstep(_LensTarget.w,_LensTarget.w*1.65,distance(_LensTarget.xyz,pos));
            if(_LensLineA.w>.01){
                float3 axis=_LensLineB.xyz-_LensLineA.xyz;
                float along=saturate(dot(pos-_LensLineA.xyz,axis)/max(dot(axis,axis),.001));
                float off=length(pos-_LensLineA.xyz-axis*along);
                coc*=smoothstep(_LensLineA.w,_LensLineA.w+3,off);
            }
            if(_ExhibitLens.x>.5)coc*=_ExhibitLens.y;
            // Sample the aperture with a golden-angle spiral. Bright windows retain more weight.
            float3 col=original;
            float total=1;
            if(coc>.035){
                float2 disk=float2(.95,.31);
                float2 delta=float2(_ScreenParams.y/_ScreenParams.x,1)*(.0081*coc);
                [unroll]for(int j=0;j<18;j++){
                    float2 tap=uv+disk*delta*sqrt((j+.5)/18.0);
                    half3 s=Scene(tap);
                    float weight=1+2.55*pow(saturate(max(s.r,s.g)),6);
                    col+=s*weight;total+=weight;
                    disk=mul(float2x2(-.73737,-.67549,.67549,-.73737),disk);
                }
                col/=total;
            }
            // Warm practical lights, cool black floor, subdued vegetation and a soft shoulder.
            float2 corner=uv*2-1;
            if(_ExhibitLens.x>.5){
                col=(col-.4)*1.085+.40;
                col*=lerp(float3(1.04,.995,.92),float3(.97,1,1.038),_ExhibitLens.z);
                return half4(col*(1-.105*dot(corner,corner)),1);
            }
            float shade=1-.235*dot(corner,corner);
            float green=saturate((col.g-col.r)*2.3);
            col=lerp(col,dot(col,float3(.25,.64,.11)).xxx,green*.29);
            col=pow(saturate((col-.061)*1.064),float3(1.16,1.38,1.46));
            col=col*float3(1.035,.92,.805)+float3(.018,.024,.029);
            col+=float3(.049,.017,0)*smoothstep(.27,.76,col.r);
            float light=smoothstep(.76,1.15,col.r);
            col*=max(.53,shade);
            col+=float3(.006,.036,.067)*light;
            // A cold crystal and a cyan sight must remain identifiable against the amber grade.
            float cyan=saturate((original.b-original.r)*2.7)*smoothstep(.68,.95,original.g);
            col=lerp(col,original,cyan*(1-coc)*.85);
            return half4(lerp(original,col,_LensEnabled),1);
        }
        ENDHLSL
    }
 }
}
