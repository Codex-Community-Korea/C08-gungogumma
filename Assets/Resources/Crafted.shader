Shader "RuneSmash/Crafted" {
 Properties { _Town("Town",Float)=0 _Tooth("Grain",2D)="white"{} }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Tooth); SAMPLER(sampler_Tooth);
 float _Clay,_Town;
 struct Inter {float4 clip:SV_POSITION; float3 wp:TEXCOORD0; float3 norm:TEXCOORD1;float4 stock:TEXCOORD2; half4 dye:COLOR;};
 Inter vert(float3 p:POSITION,float3 n:NORMAL,float4 st:TEXCOORD0,half4 c:COLOR){
    Inter o;o.wp=TransformObjectToWorld(p);o.clip=TransformWorldToHClip(o.wp);
    o.norm=TransformObjectToWorldNormal(n);o.stock=st;o.dye=c;return o;
 }
 float4 grain(float2 p){return SAMPLE_TEXTURE2D(_Tooth,sampler_Tooth,p);}
 half4 frag(Inter v):SV_Target {
    float3 p=v.stock.xyz;
    int k=(int)round(v.stock.w);
    float3 n=normalize(v.norm),view=GetWorldSpaceNormalizeViewDir(v.wp);
    float3 loc=abs(cross(ddx(p),ddy(p)));
    float2 face=loc.y>max(loc.x,loc.z)?p.xz:(loc.x>loc.z?p.zy:p.xy);
    float4 g=grain(face*.29+p.y*.033);
    float4 micro=grain((p.xy+p.z*float2(.77,.33))*.77);
    float3 albedo=v.dye.rgb*(.8+.22*g.b+.18*g.a);
    float shine=.035,power=19,metal=0,emit=0;
    if(k==2){
        float2 uv=float2(p.x*.09,(p.y+p.z)*.91);
        uv.y+=grain(uv*.41).g*.092+.035*sin(3.7*p.x);
        float4 wood=grain(uv);
        float rings=sin(length(p.yz+.23)*110+g.g*4);
        float fiber=loc.x>max(loc.y,loc.z)?.92+.09*rings: .60+.66*wood.g+.18*wood.b;
        albedo*=fiber; shine=.09;
    }
    if(k==3||k==4){
        float wear=smoothstep(.57,.86,g.g*.32+micro.b*.41+micro.a*.27);
        metal=1-.68*wear;power=k==3?33:69;shine=.67-.41*wear;
        albedo=lerp(albedo,k==3?float3(.53,.27,.12):float3(.38,.2,.084),wear);
        n=normalize(n+(micro.rgb-.5)*.085);
    }
    if(k==5||k==6||k==1){
        float2 unit=k==5?float2(.78,.34):k==6?float2(.54,.38):float2(1.28,.62);
        float2 uv=face/unit+(g.g-.5)*.036;
        uv.x+=.5*floor(uv.y);
        float2 edge=abs(frac(uv)-.5);
        float2 aa=max(fwidth(uv),.02);
        float seam=max(smoothstep(.46-aa.x*.5,.465+aa.x*.5,edge.x),smoothstep(.45-aa.y*.5,.46+aa.y*.5,edge.y));
        float weight=saturate(1-max(aa.x,aa.y));
        albedo*=1+weight*(.17*(grain(floor(uv)*.083).b-.5)-seam*.38);
        albedo*=.88+.22*g.g;
    }
    if(k==9)emit=1;
    if(k==11&&_Town>.5){
        float2 bank=float2(v.wp.x,v.wp.z);
        float halo=exp(-abs(bank.y-10)*.34)*pow(saturate(cos((bank.x-35+g.g*.68)*1.106)),20);
        albedo+=float3(1,.61,.17)*halo*micro.a;
    }
    if(k==1)albedo*=.89;
    if(k==10){shine=.11;albedo*=float3(.81,.86,.93)*(.93+.11*g.g);}
    if(k==11){
        float2 uv=v.wp.xz*float2(.026,.115);
        float4 rip=grain(uv+_Time.y*.023)-.5;
        float4 rip2=grain(uv*float2(1.45,.78)-_Time.y*.027)-.5;
        float wave=rip.g+.6*rip2.b;
        n=normalize(n+float3(.28*rip.b,0,.39*wave));
        albedo*=.74+wave*.48;
        albedo+=float3(1,.63,.21)*smoothstep(.35,.69,wave)*smoothstep(.56,.72,rip2.r+.5);
        shine=.88;power=95;metal=.27;
    }
    Light sun=GetMainLight(TransformWorldToShadowCoord(v.wp));
    float3 light=sun.color*sun.shadowAttenuation*sun.distanceAttenuation;
    float3 refl=reflect(-view,n);
    float horizon=smoothstep(-.15,.29,refl.y);
    float3 env=lerp(float3(.19,.13,.12),float3(.69,.82,1),horizon);
    env+=.41*pow(saturate(1-abs(refl.y)),9);
    float3 fill=max(.1,SampleSH(n))*(.68+.34*n.y);
    float3 col=albedo*(fill+light*(.8*saturate(dot(n,sun.direction))));
    col=lerp(col,albedo*(.83*env+.16)+col*.31,metal);
    col+=shine*(light*pow(saturate(dot(n,normalize(view+sun.direction))),power)+env*.37*pow(1-saturate(dot(n,view)),3));
    if(_Town>.5){
        col*=float3(.98,.94,.86);
        if(k==11)col=col*float3(.71,1.06,.93);
        if(k==8)col*=float3(1,.97,.88);
        if(k==1 || k==5)col*=lerp(.73,1,saturate((v.wp.y-1.1)*1.3));
        if(k==2&&v.wp.y<0){
            float2 plank=p.xz*float2(.015,.118);
            float streak=grain(plank).b;
            float swirl=sin(33*plank.y+grain(plank*.4).g*4+2*streak);
            col*=.79+.31*streak+.093*swirl;
        }
    }
    col=lerp(col,v.dye.rgb*1.21,emit);
    col=lerp(col,.61*(fill+light*.77*saturate(dot(n,sun.direction))),_Clay);
    float mist=saturate(-TransformWorldToView(v.wp).z*unity_FogParams.z+unity_FogParams.w);
    return half4(lerp(unity_FogColor.rgb,col,mist),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
