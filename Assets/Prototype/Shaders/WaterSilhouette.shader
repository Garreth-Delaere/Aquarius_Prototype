Shader "Aquarius/Water Silhouette"
{
    Properties
    {
        _CoreColor ("Core Colour", Color) = (0.055, 0.39, 0.63, 1)
        _CoreOpacity ("Core Opacity", Range(0, 1)) = 0.94
        _RimColor ("Rim Colour", Color) = (0.49, 0.78, 0.91, 1)
        _RimOpacity ("Rim Opacity", Range(0, 1)) = 0.7
        _RimFalloff ("Rim Falloff (higher is narrower)", Range(0.5, 8)) = 3
        _HighlightIntensity ("Surface Highlight Intensity", Range(0, 1)) = 0.32
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "WaterSilhouette"
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _RimColor;
                half _CoreOpacity;
                half _RimOpacity;
                half _RimFalloff;
                half _HighlightIntensity;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normal = normalize(input.normalWS);
                half3 view = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half rim = pow(1.0h - saturate(dot(normal, view)), _RimFalloff);
                Light sun = GetMainLight();
                half diffuse = saturate(dot(normal, sun.direction));
                half3 halfway = SafeNormalize(sun.direction + view);
                half highlight = pow(saturate(dot(normal, halfway)), 36.0h) * diffuse;

                // A fixed readability floor keeps shape visible after sunset.
                half3 core = _CoreColor.rgb * (0.45h + 0.17h * saturate(normal.y) + 0.38h * diffuse * saturate(sun.color));
                core += highlight * _HighlightIntensity * saturate(sun.color);
                half3 color = lerp(core, _RimColor.rgb, rim);
                return half4(color, lerp(_CoreOpacity, _RimOpacity, rim));
            }
            ENDHLSL
        }
    }
}
