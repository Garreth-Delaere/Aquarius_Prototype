Shader "Aquarius/Valley Celestials" {
 Properties { _Visibility("Night visibility",Range(0,1))=0 }
 SubShader { Tags { "Queue"="Transparent-100" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass { Blend SrcAlpha One ZWrite Off ZTest LEqual Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Input { float4 vertex:POSITION; float2 uv:TEXCOORD0; float2 kind:TEXCOORD1; float4 color:COLOR; };
 struct Output { float4 position:SV_POSITION; float2 uv:TEXCOORD0; float kind:TEXCOORD1; float4 color:COLOR; };
 CBUFFER_START(UnityPerMaterial) float _Visibility; CBUFFER_END
 Output vert(Input v){Output o;o.position=TransformWorldToHClip(v.vertex.xyz+_WorldSpaceCameraPos);
 #if UNITY_REVERSED_Z
 o.position.z=0;
 #else
 o.position.z=o.position.w;
 #endif
 o.uv=v.uv;o.kind=v.kind.x;o.color=v.color;return o;}
 half4 frag(Output i):SV_Target {float d=length(i.uv);float alpha=1-smoothstep(.72,1,d);if(i.kind>.5)alpha*=smoothstep(.88,.96,length(i.uv-float2(-.43,.08)));return half4(i.color.rgb,i.color.a*alpha*_Visibility);}
 ENDHLSL
 } } }
