Shader "SensoryXR/GhostHand"
{
 Properties { _Tint ("Frosted hand tint", Color) = (0.88,0.93,0.96,0.28) }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
 Tags { "LightMode"="UniversalForward" }
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite On
 Cull Back
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Varyings {float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 CBUFFER_START(UnityPerMaterial)
 float4 _Tint;
 CBUFFER_END
 Varyings vert(Attributes i){Varyings o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);o.normalWS=TransformObjectToWorldNormal(i.normalOS);return o;}
 half4 frag(Varyings i):SV_Target {
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 n=normalize(i.normalWS);
 float3 v=GetWorldSpaceNormalizeViewDir(i.positionWS);
 float rim=pow(1-saturate(dot(n,v)),2.0);
 float light=0.94+0.06*saturate(dot(n,normalize(float3(-.4,.85,.3))));
 return half4(lerp(_Tint.rgb*light,float3(.96,.97,.98),rim*.12),saturate(_Tint.a+rim*.025));
 }
 ENDHLSL
 }
 }
}
