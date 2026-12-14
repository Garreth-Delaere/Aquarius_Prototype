Shader "Aquarius/Greybox Downstream Water"
{
 Properties { _BaseColor("Water", Color)=(.025,.38,.57,1) _FlowSpeed("Downstream speed",Float)=1.2 }
 SubShader { Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" } Pass {
 Cull Off ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Input { float4 position:POSITION;float2 uv:TEXCOORD0; };
 struct Output { float4 position:SV_POSITION;float2 uv:TEXCOORD0; };
 CBUFFER_START(UnityPerMaterial) half4 _BaseColor;float _FlowSpeed; CBUFFER_END
 Output vert(Input i){Output o;o.position=TransformObjectToHClip(i.position.xyz);o.uv=i.uv;return o;}
 half4 frag(Output i):SV_Target
 {
  float phase=i.uv.y*3.5-_Time.y*_FlowSpeed;
  float ripple=pow(saturate(sin(phase+sin(i.uv.x*15)*.3)),12);
  float bank=smoothstep(.72,1,abs(i.uv.x*2-1));
  return half4(_BaseColor.rgb+half3(.018,.035,.05)*ripple+half3(.015,.025,.03)*bank,1);
 }
 ENDHLSL
 } }
}
