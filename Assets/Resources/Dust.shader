Shader "RuneSmash/Dust" {
 Properties { _Age ("Life",Float)=0 }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
    ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
    HLSLPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    CBUFFER_START(UnityPerMaterial)
    float _Age;
    CBUFFER_END
    struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
    V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
        V o;o.p=TransformObjectToHClip(p);o.uv=uv*2-1;return o;
    }
    half4 frag(V i):SV_Target{
        float2 v=i.uv;
        float n=sin(v.x*11+sin(v.y*15))*cos(v.y*12+v.x*3);
        float alpha=1-smoothstep(.01,.89,length(v)+.089*n);
        return half4(lerp(float3(.61,.39,.22),float3(1,.85,.61),saturate(v.y+.67+n*.14)),.69*alpha*(1-_Age)*smoothstep(0,.12,_Age));
    }
    ENDHLSL
 }
 }
}
