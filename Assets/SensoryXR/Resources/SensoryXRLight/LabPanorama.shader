Shader "SensoryXR/LabPanorama" {
 Properties { _MainTex("Equirectangular panorama",2D)="grey" {} _Sxr8LabShift("Lower view correction",Range(0,0.10))=0.045 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Opaque" }
 Pass {
 Tags { "LightMode"="UniversalForward" }
 Cull Front ZWrite Off ZTest LEqual
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 float _Sxr8LabShift;
 struct A { float4 positionOS:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct V { float4 positionCS:SV_POSITION; float3 dir:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
 V vert(A v){ V o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.positionCS=TransformObjectToHClip(v.positionOS.xyz); o.dir=v.positionOS.xyz; return o; }
 half4 frag(V i):SV_Target { UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float3 d=normalize(i.dir); float2 uv=float2(atan2(d.x,d.z)*.159154943+.5,asin(clamp(d.y,-1,1))*.318309886+.5); uv.y=saturate(uv.y-_Sxr8LabShift*sin(3.14159265*uv.y)); return half4(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb,1); }
 ENDHLSL
 }
 }
}
