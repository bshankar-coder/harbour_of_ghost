Shader "Harbour/Water" {
    Properties { _Color ("Deep water",Color)=(.012,.045,.065,1) }
    SubShader {
        Tags {"RenderType"="Opaque"}
        Pass {
            Tags {"LightMode"="ForwardBase"}
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            fixed4 _Color;
            struct v2f {float4 pos:SV_POSITION;float3 world:TEXCOORD0;UNITY_FOG_COORDS(1)};
            v2f vert(appdata_base v) {
                v2f o; float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
                p.y+=sin(p.x*.75+p.z*.25+_Time.y*.65)*.06+sin(p.z*1.2-p.x*.35-_Time.y*.9)*.025;
                o.world=p;o.pos=UnityWorldToClipPos(p);UNITY_TRANSFER_FOG(o,o.pos);return o;
            }
            fixed4 frag(v2f i):SV_Target {
                float2 p=i.world.xz;
                float ripple=sin(p.x*3.7+p.y*2.3+_Time.y*1.3)*.015;
                float dx=cos(p.x*.75+p.y*.25+_Time.y*.65)*.045+ripple;
                float dz=cos(p.y*1.2-p.x*.35-_Time.y*.9)*.03+ripple;
                float3 normal=normalize(float3(-dx,1,-dz));
                float3 view=normalize(_WorldSpaceCameraPos-i.world);
                float fresnel=.02+.98*pow(1-saturate(dot(normal,view)),5);
                float3 reflected=reflect(-view,normal);
                // Match the night sky rather than sampling a stale editor reflection cubemap.
                float3 sky=lerp(float3(.045,.075,.12),float3(.09,.14,.21),saturate(reflected.y*2));
                float3 halfVector=normalize(view+normalize(_WorldSpaceLightPos0.xyz));
                float highlight=pow(saturate(dot(normal,halfVector)),180);
                float foam=(1-smoothstep(22.5,23.7,p.x))*smoothstep(.72,.96,sin(p.y*2.1+_Time.y*1.5));
                fixed4 c=fixed4(lerp(_Color.rgb,sky,fresnel)+_LightColor0.rgb*highlight*.55+foam*.055,1);
                UNITY_APPLY_FOG(i.fogCoord,c);return c;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
