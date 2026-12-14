Shader "Harbour/WorldSurface" {
    Properties {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Albedo", 2D) = "white" {}
        _BumpMap ("Normal", 2D) = "bump" {}
        _Roughness ("Roughness", 2D) = "white" {}
        _OcclusionMap ("Occlusion", 2D) = "white" {}
        _Scale ("Repeats per metre", Float) = .4
        _Wetness ("Rain wetness", Range(0,1)) = .5
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        LOD 300
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0
        sampler2D _MainTex, _BumpMap, _Roughness, _OcclusionMap;
        fixed4 _Color;
        float _Scale, _Wetness;
        struct Input { float3 worldPos; float3 worldNormal; INTERNAL_DATA };
        void surf(Input IN, inout SurfaceOutputStandard o) {
            float3 n=normalize(WorldNormalVector(IN,float3(0,0,1)));
            float3 w=pow(abs(n),4); w/=max(w.x+w.y+w.z,.0001);
            float3 p=IN.worldPos*_Scale;
            float2 ux=p.zy*float2(sign(n.x),1);
            float2 uy=p.xz*float2(sign(n.y),1);
            float2 uz=p.xy*float2(-sign(n.z),1);
            fixed3 albedo=tex2D(_MainTex,ux).rgb*w.x+tex2D(_MainTex,uy).rgb*w.y+tex2D(_MainTex,uz).rgb*w.z;
            float rough=tex2D(_Roughness,ux).r*w.x+tex2D(_Roughness,uy).r*w.y+tex2D(_Roughness,uz).r*w.z;
            float ao=tex2D(_OcclusionMap,ux).r*w.x+tex2D(_OcclusionMap,uy).r*w.y+tex2D(_OcclusionMap,uz).r*w.z;
            float patch=saturate(sin(p.x*.73+sin(p.z*.9))*sin(p.z*.42+p.x*.17)*.5+.5);
            float wet=_Wetness*lerp(.4,1,patch);
            o.Albedo=albedo*_Color.rgb*lerp(1,.65,wet);
            o.Smoothness=lerp(1-rough,.9,wet);
            o.Metallic=.04;
            o.Occlusion=lerp(.5,1,ao);
            // Reorient each sampled tangent normal into world space, then into the surface basis.
            float3 nx=UnpackNormal(tex2D(_BumpMap,ux));
            float3 ny=UnpackNormal(tex2D(_BumpMap,uy));
            float3 nz=UnpackNormal(tex2D(_BumpMap,uz));
            float3 wn=normalize(float3(nx.z*sign(n.x),nx.y,nx.x*sign(n.x))*w.x
                +float3(ny.x*sign(n.y),ny.z*sign(n.y),ny.y)*w.y
                +float3(-nz.x*sign(n.z),nz.y,nz.z*sign(n.z))*w.z);
            float3 tangent=WorldNormalVector(IN,float3(1,0,0));
            float3 bitangent=WorldNormalVector(IN,float3(0,1,0));
            o.Normal=normalize(float3(dot(wn,tangent),dot(wn,bitangent),dot(wn,n)));
        }
        ENDCG
    }
    FallBack "Standard"
}
