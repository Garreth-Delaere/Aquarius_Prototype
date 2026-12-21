Shader "Aquarius/Projected Aim Sphere" {
 Properties { _BaseColor("Colour",Color)=(.65,.92,1,.32) _Color("Compatibility colour",Color)=(1,1,1,1) _Surface("Surface",Float)=1 _ZWrite("Depth write",Float)=0 _ZTest("Depth test",Float)=8 _SrcBlend("Source blend",Float)=5 _DstBlend("Destination blend",Float)=10 }
 SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"} Pass {
  // The closest-surface ray owns occlusion; overlay keeps centred held water from hiding the marker.
  Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest [_ZTest] Cull Back
  HLSLPROGRAM
  #pragma vertex Vert
  #pragma fragment Frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;};
  struct Varyings {float4 positionCS:SV_POSITION;float3 normalWS:TEXCOORD0;float3 positionWS:TEXCOORD1;};
  CBUFFER_START(UnityPerMaterial) float4 _BaseColor; CBUFFER_END
  Varyings Vert(Attributes v){Varyings o;o.positionWS=TransformObjectToWorld(v.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);o.normalWS=TransformObjectToWorldNormal(v.normalOS);return o;}
  half4 Frag(Varyings i):SV_Target {float3 n=normalize(i.normalWS),view=normalize(GetCameraPositionWS()-i.positionWS);float edge=pow(1-saturate(dot(n,view)),2);float shade=.4+.6*saturate(dot(n,normalize(float3(-.4,.8,-.4))));return half4(_BaseColor.rgb*shade+edge*.18,_BaseColor.a*(.55+edge*.45));}
  ENDHLSL
 } }
}
