Shader "MYSTERY WORLDS/Mirefang Procedural Ripple"
{
    Properties
    {
        _BaseColor ("Ripple Tint", Color) = (0.08, 0.72, 0.68, 0.72)
        _RingFrequency ("Ring Frequency", Range(2, 18)) = 8
        _RingWidth ("Ring Width", Range(0.01, 0.25)) = 0.08
        _RippleSpeed ("Ripple Speed", Range(0, 4)) = 1.1
        _EdgeFade ("Edge Fade", Range(0.1, 2)) = 1
        _Pulse ("Pulse Strength", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Pass
        {
            Name "MirefangRipple"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _RingFrequency;
                float _RingWidth;
                float _RippleSpeed;
                float _EdgeFade;
                float _Pulse;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 centered = (input.uv - 0.5) * 2.0;
                float radius = length(centered);
                float phase = radius * _RingFrequency - _Time.y * _RippleSpeed;
                float rings = pow(saturate(0.5 + 0.5 * cos(phase * 6.28318)), 10.0);
                float ringBand = smoothstep(_RingWidth, 0.0, abs(frac(phase) - 0.5));
                float radialFade = saturate(1.0 - radius);
                radialFade = pow(radialFade, _EdgeFade);
                float centerSoft = smoothstep(0.04, 0.22, radius);
                float alpha = saturate(max(rings * 0.45, ringBand) * radialFade * centerSoft);
                alpha *= _BaseColor.a * (1.0 - _Pulse * 0.15);
                return half4(_BaseColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}