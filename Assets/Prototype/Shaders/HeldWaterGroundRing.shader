Shader "Aquarius/Held Water Ground Ring"
{
    Properties { _Color ("Ring Colour", Color) = (.49, .84, 1, .92) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-5" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            // Rasterize the exit face once, including when the view is inside the box.
            // Visibility comes from the nearest opaque receiver in the depth texture.
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Ring;
                float4 _Receiver;
                float4 _Top;
            CBUFFER_END

            float4 Vert(float3 positionOS : POSITION) : SV_POSITION { return TransformObjectToHClip(positionOS); }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                float2 uv = positionCS.xy / GetScaledScreenParams().xy;
                float depth = SampleSceneDepth(uv);
                #if UNITY_REVERSED_Z
                    float hasDepth = depth - 0.000001;
                #else
                    float hasDepth = 0.999999 - depth;
                    depth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, depth);
                #endif

                float3 world = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                float3 receiverNormal = SafeNormalize(cross(ddx(world), ddy(world)));
                float band = abs(length(world.xz - _Ring.xz) - _Ring.w);
                float soft = min(fwidth(band), _Top.y * .5);
                clip(hasDepth);
                clip(_Top.x - world.y);
                clip(_Receiver.w - abs(dot(world - _Ring.xyz, _Receiver.xyz)));
                clip(abs(receiverNormal.y) - .45);
                clip(dot(receiverNormal, _Receiver.xyz) * sign(receiverNormal.y) - .6);
                half alpha = 1.0 - smoothstep(_Top.y - soft, _Top.y + max(soft, .0001), band);
                return half4(_Color.rgb, _Color.a * alpha);
            }
            ENDHLSL
        }
    }
}
