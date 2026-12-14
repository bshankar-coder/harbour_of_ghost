Shader "Harbour/WorldText" {
    Properties { _MainTex ("Font atlas", 2D) = "white" {} }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Lighting Off
        Cull Off
        ZWrite Off
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct vertexInput { float4 vertex:POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            struct vertexOutput { float4 position:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            vertexOutput vert(vertexInput v) {
                vertexOutput o;
                o.position=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.color=v.color;
                return o;
            }
            fixed4 frag(vertexOutput i):SV_Target {
                fixed4 color=i.color; color.a*=tex2D(_MainTex,i.uv).a; return color;
            }
            ENDCG
        }
    }
}
