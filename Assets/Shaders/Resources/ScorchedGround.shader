Shader "VTT/ScorchedGround"
{
    Properties { _Opacity("Opacity", Float) = 1 _Heat("Heat", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Offset -1, -1
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Opacity, _Heat;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float2 local : TEXCOORD0; };
            Varyings Vert(float3 p : POSITION)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(p);
                o.local = p.xz;
                return o;
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(41.3,289.1)))*43758.54); }
            float noise2d(float2 p)
            {
                float2 q = floor(p), f = frac(p);
                f = f*f*(3-2*f);
                return lerp(lerp(hash(q),hash(q+float2(1,0)),f.x),
                    lerp(hash(q+float2(0,1)),hash(q+1),f.x),f.y);
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.local;
                float grain = noise2d(p*8)*.6 + noise2d(p*28)*.3 + noise2d(p*70)*.1;
                float d = length(p) + (grain-.5)*.42;
                float edge = 1-smoothstep(.25,.79,d);
                float embers = smoothstep(.50,.75,grain) + .7*(1-smoothstep(.0,.07,abs(d-.46)));
                float3 ash = float3(.035,.015,.009)*grain;
                return half4(ash + float3(2.4,.32,.025)*embers*_Heat,edge*_Opacity*.94);
            }
            ENDHLSL
        }
    }
}
