Shader "Aquarius/IceTargetOutline" {
Properties { _OutlineColor("Marine blue rim",Color)=(0.015,0.08,0.22,1) _OutlineWidth("Outline width (metres)",Float)=0.025 }
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
Pass { Name "Ice target rim" Cull Front ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
HLSLPROGRAM
#pragma vertex Vert
#pragma fragment Frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _OutlineColor; float _OutlineWidth;
CBUFFER_END
struct Input {float4 positionOS:POSITION;float3 normalOS:NORMAL;};
struct Output {float4 positionCS:SV_POSITION;};
Output Vert(Input input){Output output;output.positionCS=TransformObjectToHClip(input.positionOS.xyz+input.normalOS*_OutlineWidth);return output;}
half4 Frag(Output input):SV_Target{return half4(_OutlineColor.rgb*1.8h,_OutlineColor.a);}
ENDHLSL
} } }
