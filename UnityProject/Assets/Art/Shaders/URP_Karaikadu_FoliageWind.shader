Shader "PowerUnknown/URP_Karaikadu_FoliageWind"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.18, 0.46, 0.20, 1.0)
        _WindSpeed ("Wind Speed", Float) = 1.8
        _WindStrength ("Wind Strength", Float) = 0.08
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _WindSpeed;
                float _WindStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 pos = IN.positionOS.xyz;
                float swayWeight = saturate(length(pos.xz) * 0.35);
                float sway = sin(_Time.y * _WindSpeed + pos.x * 1.7 + pos.z * 1.3) * _WindStrength * swayWeight;
                pos.y += sway;
                pos.x += sway * 0.5;
                OUT.positionHCS = TransformObjectToHClip(pos);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                Light mainLight = GetMainLight();
                float ndotl = saturate(dot(normalize(IN.normalWS), mainLight.direction)) * 0.65 + 0.35;
                return half4(_BaseColor.rgb * mainLight.color * ndotl, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback "Universal Render Pipeline/Lit"
}
