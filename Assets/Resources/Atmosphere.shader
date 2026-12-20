Shader "RuneSmash/Atmosphere" {
Properties { _Tooth("Clouds",2D)="white"{} _Dusk("Eclipse",float)=0 }
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background"}
 Pass {
 Cull Front ZWrite Off ZTest LEqual
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Tooth); SAMPLER(sampler_Tooth);
 float _Dusk;
 struct Ray {float4 clip:SV_POSITION;float3 ray:TEXCOORD0;};
 Ray Vert(float3 p:POSITION){
    Ray r;r.ray=p;r.clip=TransformWorldToHClip(_WorldSpaceCameraPos+p*200);return r;
 }
 half4 Frag(Ray i):SV_Target{
    float3 d=normalize(i.ray);
    float2 uv=d.xz*(.37/max(.11,d.y+.21));
    float4 cloud=SAMPLE_TEXTURE2D(_Tooth,sampler_Tooth,uv);
    float f=smoothstep(-.2,.24,d.y);
    float3 sky=lerp(lerp(float3(.94,.85,.71),float3(.34,.6,.91),f),lerp(float3(.94,.48,.38),float3(.19,.12,.39),f),_Dusk);
    float banks=smoothstep(.39,.78,dot(cloud.rgb,float3(.42,.43,.15)));
    sky=lerp(sky,lerp(float3(1,.93,.84),float3(.44,.28,.51),_Dusk),banks*.71*smoothstep(-.068,.06,d.y));
    if(_Dusk>.5){
        float s=length(d-normalize(float3(.486,.014,1)));
        sky+=float3(1,.54,.23)*(.42*exp(-s*19)+1.7*exp(-abs(s-.041)*107));
        sky=lerp(float3(.097,.067,.174),sky,smoothstep(.036,.041,s));
    }
    sky=lerp(_Dusk>.5?float3(.38,.29,.55):float3(.72,.83,.945),sky,smoothstep(-.075,.067,d.y));
    return half4(sky,1);
 }
 ENDHLSL
 }
}
}
