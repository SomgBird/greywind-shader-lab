Shader "Greywind/Spaces/Coordinates"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Mode ("Output", Float) = 0
        _Tide ("Tide (m)", Float) = -0.3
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
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Mode, _Tide;
            CBUFFER_END
            struct Input { float3 p : POSITION; float4 color : COLOR; };
            struct Output
            {
                float4 clip : SV_POSITION;
                float3 local : TEXCOORD0;
                float3 world : TEXCOORD1;
                float4 projected : TEXCOORD2;
                float3 color : COLOR;
            };
            Output Vert(Input v)
            {
                Output o;
                o.local = v.p;
                o.world = TransformObjectToWorld(v.p);
                o.projected = o.clip = TransformWorldToHClip(o.world);
                o.color = v.color.rgb;
                return o;
            }
            half4 Frag(Output i) : SV_Target
            {
                if (_Mode < 0) return _Tint;
                float3 c = i.color;
                // The primitive cube has white vertex colors and local bounds of +/-0.5.
                if (_Mode == 0 && all(c > .99))
                    c = abs(i.local.y) > .4999 ? .42 + .64 * i.local.y : .42;
                if (_Mode == 1) c = .5 + i.local * .5;
                if (_Mode == 2) c = .5 + i.world / 6;
                if (_Mode == 3) c = .5 + (TransformWorldToView(i.world) + float3(0,0,9)) / 6;
                if (_Mode == 4) c = .5 + .5 * i.projected.xyz / i.projected.w;
                if (_Mode == 0 && i.world.y < _Tide) c = lerp(c, float3(.01,.27,.34), .72);
                return half4(saturate(c),1);
            }
            ENDHLSL
        }
    }
}
