Shader "Harbour/Puddle" {
    Properties { _Color("Wet tint",Color)=(.025,.045,.05,.38) _MainTex("UV mask",2D)="white"{} }
    SubShader {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        ZWrite Off
        Offset -1,-1
        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 3.0
        fixed4 _Color;
        struct Input {float2 uv_MainTex; float3 worldPos;};
        sampler2D _MainTex;
        void surf(Input IN,inout SurfaceOutputStandard o) {
            float2 p=IN.uv_MainTex*2-1;
            float boundary=dot(p,p)+sin(IN.worldPos.x*8+IN.worldPos.z*5)*.09;
            o.Albedo=_Color.rgb;
            o.Smoothness=.98; o.Metallic=.08;
            o.Alpha=(1-smoothstep(.45,1,boundary))*_Color.a;
        }
        ENDCG
    }
    FallBack "Transparent/Diffuse"
}
