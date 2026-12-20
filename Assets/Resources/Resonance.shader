Shader "RuneSmash/Resonance" {
    Properties { _Stage ("Age, width, span, finish", Vector)=(0,1,1,0) }
    SubShader {
        Tags { "Queue"="Transparent+40" "RenderType"="Transparent" }
        Pass {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Stage;
            CBUFFER_END
            struct Varyings { float4 position:SV_POSITION; float2 uv:TEXCOORD0; };
            Varyings vert(float3 p:POSITION,float2 uv:TEXCOORD0) {
                Varyings o;
                o.position=TransformObjectToHClip(p);
                o.uv=uv*2-1;
                return o;
            }
            float hash(float p) { return frac(sin(p*127.1+23.52)*43758.5453); }
            float ribbon(float d,float width) {return 1-smoothstep(width,width+1.2,abs(d));}
            half4 frag(Varyings i):SV_Target {
                float2 p=i.uv*_Stage.y;
                float age=_Stage.x, halfLen=_Stage.z, win=saturate(_Stage.w);
                float2 q=p/float2(1+halfLen*.006,win>.5?1:.61);
                float r=length(q);
                float a=atan2(q.y,q.x+.00001);
                float t=saturate((age-.5)/.55);
                float wave=1-pow(1-t,2.4);
                float pulse=pow(saturate(1-abs(age-.50)*6),2);
                float hold=1-smoothstep(.50,.88,age);
                float edge=1-smoothstep(.65,1,t);
                float3 deep=lerp(float3(.09,.025,.27),float3(.015,.065,.23),win);
                float3 blue=lerp(float3(.44,.22,1),float3(.0,.64,.97),win);
                float3 ice=lerp(float3(.54,.87,1),float3(.22,1,.95),win);
                float glow=0,outline=0,ink=0,white=0;
                if(win<.5){
                    float along=saturate((p.x+halfLen)/max(2*halfLen,1));
                    float head=lerp(-halfLen,halfLen,saturate(age*8));
                    float taper=sqrt(saturate(1-pow(abs(p.x)/(halfLen+7),2)));
                    float ends=1-smoothstep(0,4,max(-halfLen-p.x,p.x-head));
                    float d=p.y+sin(along*9-age*25)*taper*1.9;
                    float w=taper*(2.7+2.3*age+4*pulse);
                    glow+=ends*exp(-abs(d)*.071)*hold;
                    outline+=ends*ribbon(d,w+3)*hold;
                    ink+=ends*ribbon(d,w+1)*hold;
                    white+=ends*ribbon(d,w*.42)*hold;
                    float flank=abs(d)-taper*(5+wave*55+sin(along*8+age*12)*2);
                    ink+=ribbon(flank,1.75)*taper*ends*edge;
                    white+=ribbon(flank,.54)*taper*ends*edge;
                    float bead=length(p-float2(head,0));
                    white+=exp(-bead*.18)*(1-smoothstep(.1,.22,age));
                }
                float radius=lerp(18,win>.5?93:clamp(halfLen*1.4,25,86),wave);
                float front=smoothstep(.45,.53,age)*edge*step(-.5,_Stage.w);
                if(win<.5)front*=smoothstep(.19,.72,abs(q.y)/max(1,r));
                float rings=ribbon(r-radius,2.2)+.64*ribbon(r-radius*.74,1.2);
                outline+=front*ribbon(r-radius,4.25)*.75;
                ink+=rings*front;
                white+=ribbon(r-radius,1.12)*front;
                glow+=exp(-abs(r-radius)*.14)*front*.81;
                float sector=floor((a+3.142)*5.09);
                float spoke=frac((a+3.142)*5.09)-.5;
                float start=radius*(.31+.45*hash(sector));
                float distance=abs(r-start);
                float reach=10+hash(sector*4)*15;
                float spark=ribbon(spoke*r*.27,1.85*saturate(1-distance/reach))*(1-smoothstep(reach*.75,reach,distance));
                white+=spark*front;
                float flare=exp(-abs(p.y)*.34)*saturate(1-abs(p.x)/_Stage.y);
                white+=pulse*(exp(-r*.04)*1.4+flare);
                glow+=pulse*exp(-r*.017);
                if(win>.5){
                    glow+=exp(-r*.022)*edge;
                    outline+=ribbon(r-(55-age*34),1.75)*hold;
                    ink+=ribbon(r-(55-age*34),.9)*hold;
                    glow*=smoothstep(22,49,r)+pulse;
                    white*=smoothstep(18,42,r)+pulse*.28;
                }
                float3 rgb=lerp(blue,deep,saturate(outline));
                rgb=lerp(rgb,ice,saturate(ink));
                rgb=lerp(rgb,float3(1,1,1),saturate(white));
                float alpha=saturate(max(max(outline,ink),white)+.55*glow);
                return half4(rgb,alpha);
            }
            ENDHLSL
        }
    }
}
