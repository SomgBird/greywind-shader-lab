Shader "Greywind/Masks/Gauge"
{
    Properties { _Tint("Tint", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
            CBUFFER_END
            struct Varyings { float4 positionCS : SV_POSITION; float shade : TEXCOORD0; };
            Varyings Vert(float3 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.shade = .55 + .45 * saturate(dot(TransformObjectToWorldNormal(normalOS),float3(-.3,.7,-.65)));
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { return half4(_Tint.rgb * i.shade,1); }
            ENDHLSL
        }
    }
}
