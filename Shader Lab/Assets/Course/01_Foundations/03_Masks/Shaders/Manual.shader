Shader "Greywind/Masks/Manual"
{
    Properties
    {
        _Level("Level", Float) = 0
        _Width("Width", Float) = 0.5
        _Softness("Softness", Float) = 0.1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "TideBand.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Level, _Width, _Softness;
            CBUFFER_END
            struct Varyings { float4 positionCS : SV_POSITION; float height : TEXCOORD0; };
            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(world);
                o.height = world.y;
                return o;
            }
            float4 Frag(Varyings i) : SV_Target
            {
                float mask;
                TideBand_float(_Level, i.height, _Width, _Softness, mask);
                return float4(mask.xxx, 1);
            }
            ENDHLSL
        }
    }
}
