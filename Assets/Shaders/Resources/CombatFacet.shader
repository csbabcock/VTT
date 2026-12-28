Shader "VTT/CombatFacet"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 pos : SV_POSITION; half4 color : COLOR; };
            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, half4 tint : COLOR)
            {
                Varyings o;
                float3 normal = TransformObjectToWorldNormal(n);
                float3 view = GetWorldSpaceNormalizeViewDir(TransformObjectToWorld(p));
                half diffuse = saturate(dot(normal, normalize(float3(-0.4,0.85,0.32))));
                half rim = pow(1.0 - saturate(abs(dot(normal,view))), 3.0);
                // Vertex alpha distinguishes luminous facets from solid surfaces.
                o.color = half4(tint.rgb * lerp(0.42 + diffuse * 0.75 + rim * 0.46, 2.4, tint.a), 1);
                o.pos = TransformObjectToHClip(p);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
