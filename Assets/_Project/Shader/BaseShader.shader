
Shader "Thes45/BaseShader"
{
    Properties
    {
        _ColorA ("Color A", Color) = (0.03, 0.18, 0.48, 1)
        _ColorB ("Color B", Color) = (0.15, 0.85, 1, 1)
        _BaseMap ("Base Map", 2D) = "white" {}

        _Speed ("Speed", Range(0, 10)) = 2
        _Scale ("Scale", Range(1, 50)) = 8
        _Cutoff ("Cutoff", Range(0, 1)) = 0.5
        _Amplitude ("Amplitude", Range(0, 1)) = 0.3
        _Frequency ("Frequency", Range(1, 50)) = 8
        _Power ("Rim Power", Range(0.5, 10)) = 3
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _ColorA;
                float4 _ColorB;
                float4 _BaseMap_ST;
                float _Speed;
                float _Scale;
                float _Cutoff;
                float _Amplitude;
                float _Frequency;
                float _Power;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS =
                    TransformObjectToHClip(IN.positionOS.xyz);

                OUT.positionWS =
                    TransformObjectToWorld(IN.positionOS.xyz);

                OUT.normalWS =
                    TransformObjectToWorldNormal(IN.normalOS);

                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                return half4(_ColorA.rgb, 1.0);
            }

            ENDHLSL
        }
    }
}
