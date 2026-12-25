Shader "NovaSpace/FrostedGlass"
{
    Properties
    {
        _BaseColor ("Base Tint", Color) = (0.14, 0.17, 0.24, 0.72)
        _RimColor ("Rim Highlight", Color) = (0.72, 0.85, 1.0, 0.45)
        _RimPower ("Rim Power", Range(1.0, 8.0)) = 3.2
        _Highlight ("Gaze Highlight", Range(0.0, 1.0)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "NovaFrostedGlassForward"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _RimColor;
                half _RimPower;
                half _Highlight;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half3 n = normalize(IN.normalWS);
                half3 v = normalize(IN.viewDirWS);
                half fresnel = pow(1.0h - saturate(dot(n, v)), _RimPower);

                half3 col = _BaseColor.rgb + (_RimColor.rgb * fresnel * _RimColor.a);
                col += half3(0.18h, 0.24h, 0.34h) * _Highlight;
                half alpha = saturate(_BaseColor.a + fresnel * 0.22h + _Highlight * 0.15h);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
