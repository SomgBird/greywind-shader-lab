Shader "Greywind/Spaces/SpaceProbe"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "UpMask.hlsl"

            struct Attributes { float3 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 probe : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                // Work L02.1: compare spaces here. This is still local.
                o.probe = v.normalOS;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                // Work L02.2: inspect the interpolated signal before calling the function.
                float mask;
                UpMask_float(i.probe, mask);
                return half4(mask.xxx, 1);
            }
            ENDHLSL
        }
    }
}
