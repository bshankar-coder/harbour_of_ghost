Shader "Harbour/Rain" {
    SubShader {
        Tags {"Queue"="Transparent+10" "RenderType"="Transparent"}
        Blend SrcAlpha One
        ZWrite Off Cull Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            struct v2f {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; UNITY_FOG_COORDS(1)};
            v2f vert(appdata_base v) {v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;UNITY_TRANSFER_FOG(o,o.pos);return o;}
            fixed4 frag(v2f i):SV_Target {
                float fade=(1-abs(i.uv.x*2-1))*sin(i.uv.y*3.14159);
                fixed4 c=fixed4(.46,.62,.71,saturate(fade)*.18);
                UNITY_APPLY_FOG_COLOR(i.fogCoord,c,fixed4(0,0,0,0)); c.rgb=max(c.rgb,0); return c;
            }
            ENDCG
        }
    }
}
