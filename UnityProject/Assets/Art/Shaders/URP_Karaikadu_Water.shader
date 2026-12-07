Shader "PowerUnknown/URP_Karaikadu_Water"
{
    Properties
    {
        _ShallowColor ("Shallow Color", Color) = (0.10, 0.68, 0.88, 0.78)
        _DeepColor ("Deep Color", Color) = (0.04, 0.28, 0.52, 0.90)
        _FresnelColor ("Fresnel Sky Color", Color) = (0.72, 0.90, 1.0, 1.0)
        _RippleSpeed ("Ripple Speed", Float) = 0.45
        _RippleScale ("Ripple Scale", Float) = 6.0
        _WaveAmp ("Wave Amplitude", Float) = 0.025
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _DeepColor;
                half4 _FresnelColor;
                float _RippleSpeed;
                float _RippleScale;
                float _WaveAmp;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 pos = IN.positionOS.xyz;
                float t = _Time.y * _RippleSpeed;
                pos.y += sin(pos.x * 3.0 + t * 3.2) * cos(pos.z * 3.0 - t * 2.4) * _WaveAmp;
                OUT.worldPos = TransformObjectToWorld(pos);
                OUT.positionHCS = TransformWorldToHClip(OUT.worldPos);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y * _RippleSpeed;
                float2 p = IN.uv * _RippleScale;
                float r1 = sin(p.x * 2.5 + t * 2.0) * cos(p.y * 2.5 - t * 1.6);
                float r2 = sin((p.x + p.y) * 3.4 - t * 2.8);
                float3 normalWS = normalize(float3((r1 + r2) * 0.14, 1.0, (r1 - r2) * 0.14));

                float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
                float fresnel = pow(saturate(1.0 - dot(normalWS, viewDir)), 3.0);

                half4 baseCol = lerp(_DeepColor, _ShallowColor, saturate(0.5 + r1 * 0.35));
                half3 finalRGB = lerp(baseCol.rgb, _FresnelColor.rgb, fresnel * 0.65);
                return half4(finalRGB, baseCol.a);
            }
            ENDHLSL
        }
    }
    Fallback "Universal Render Pipeline/Lit"
}
