Shader "NovaSpace/EnvironmentSky"
{
    Properties
    {
        _ZenithColor ("Zenith Color", Color) = (0.04, 0.08, 0.18, 1)
        _HorizonColor ("Horizon Color", Color) = (0.20, 0.34, 0.52, 1)
        _GroundColor ("Ground Color", Color) = (0.05, 0.06, 0.09, 1)
        _StarIntensity ("Star Intensity", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Background"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "NovaEnvironmentSky"
            Cull Front
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 dirOS : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _ZenithColor;
                half4 _HorizonColor;
                half4 _GroundColor;
                half _StarIntensity;
            CBUFFER_END

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.dirOS = IN.positionOS.xyz;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half3 dir = normalize(IN.dirOS);
                half y = dir.y;

                half3 sky = lerp(_HorizonColor.rgb, _ZenithColor.rgb, saturate(pow(max(y, 0.0h), 0.65h)));
                half3 col = lerp(_GroundColor.rgb, sky, smoothstep(-0.18h, 0.05h, y));

                if (_StarIntensity > 0.01h && y > -0.1h)
                {
                    float3 cell = floor(dir * 140.0);
                    float n = Hash31(cell);
                    half star = step(0.9965, n) * _StarIntensity;
                    col += star.xxx;
                }

                return half4(col, 1.0h);
            }
            ENDHLSL
        }
    }
}
