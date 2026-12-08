Shader "PowerUnknown/KaraikaduOceanURP"
{
    Properties
    {
        _ShallowColor ("Shallow Water Color", Color) = (0.14, 0.58, 0.68, 0.88)
        _DeepColor    ("Deep Ocean Color", Color)    = (0.04, 0.20, 0.36, 0.96)
        _FresnelColor ("Sky Fresnel Color", Color)   = (0.58, 0.82, 0.95, 1.0)
        _FoamColor    ("Shoreline Foam Color", Color)= (0.92, 0.96, 0.98, 1.0)
        _SunDir       ("Sun Direction", Vector)      = (0.45, 0.75, 0.45, 0)
        _WaveSpeed    ("Wave Speed", Float)          = 1.25
        _WaveHeight   ("Wave Height", Float)         = 0.16
        _WaveFreq     ("Wave Frequency", Float)      = 0.22
        _ShoreX       ("Shoreline World X", Float)   = 280.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos    : TEXCOORD0;
                float3 waveNormal  : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _DeepColor;
                half4 _FresnelColor;
                half4 _FoamColor;
                float4 _SunDir;
                float _WaveSpeed;
                float _WaveHeight;
                float _WaveFreq;
                float _ShoreX;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 wp = TransformObjectToWorld(IN.positionOS.xyz);
                float t = _Time.y * _WaveSpeed;

                float w1 = sin(wp.x * _WaveFreq + t) * cos(wp.z * _WaveFreq * 0.65 + t * 0.8);
                float w2 = sin((wp.x * 0.6 - wp.z * 0.8) * _WaveFreq * 1.6 - t * 1.3);
                float disp = (w1 * 0.65 + w2 * 0.35) * _WaveHeight;
                wp.y += disp;

                float dx = cos(wp.x * _WaveFreq + t) * _WaveFreq * _WaveHeight * 0.65;
                float dz = -sin(wp.z * _WaveFreq * 0.65 + t * 0.8) * _WaveFreq * _WaveHeight * 0.45;
                OUT.waveNormal = normalize(float3(-dx, 1.0, -dz));
                OUT.worldPos = wp;
                OUT.positionHCS = TransformWorldToHClip(wp);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 V = normalize(GetWorldSpaceViewDir(IN.worldPos));
                float3 N = normalize(IN.waveNormal);
                float3 L = normalize(_SunDir.xyz);

                float distFromShore = max(0.0, IN.worldPos.x - _ShoreX);
                float depthFactor = saturate(distFromShore / 160.0);
                half4 baseCol = lerp(_ShallowColor, _DeepColor, depthFactor);

                float fresnel = pow(1.0 - saturate(dot(N, V)), 3.2);
                half3 col = lerp(baseCol.rgb, _FresnelColor.rgb, fresnel * 0.55);

                float3 H = normalize(L + V);
                float spec = pow(max(0.0, dot(N, H)), 64.0);
                col += half3(1.0, 0.96, 0.86) * spec * 0.55;

                // Animated shoreline foam strip
                float foamWave = sin(IN.worldPos.z * 0.18 + _Time.y * 1.8) * 3.0;
                float foamMask = 1.0 - smoothstep(0.0, 12.0 + foamWave, distFromShore);
                col = lerp(col, _FoamColor.rgb, saturate(foamMask * 0.78));

                float alpha = lerp(0.84, 0.97, depthFactor);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
