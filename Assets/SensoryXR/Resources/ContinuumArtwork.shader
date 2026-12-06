Shader "SensoryXR/ContinuumArtwork"
{
 Properties { _MainTex("Artwork",2D)="white" {} _Tint("Tint",Color)=(1,1,1,1) _Aspect("Aspect",Float)=1 _Corner("Corner fraction",Float)=0 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent" }
 Pass {
 Tags { "LightMode"="UniversalForward" }
 Cull Off ZWrite Off ZTest LEqual
 Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 CBUFFER_START(UnityPerMaterial)
 float4 _Tint;
 float _Aspect, _Corner;
 CBUFFER_END
 struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
 Varyings vert(Attributes v) { Varyings o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.positionCS=TransformObjectToHClip(v.positionOS.xyz); o.uv=v.uv; return o; }
 half4 frag(Varyings i):SV_Target {
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*_Tint;
 float2 extent=float2(_Aspect,1)*.5;
 float r=min(_Corner,min(extent.x,extent.y));
 float2 q=abs((i.uv-.5)*float2(_Aspect,1))-extent+r;
 float d=length(max(q,0))+min(max(q.x,q.y),0)-r;
 c.a*=1-smoothstep(-.003,0,d);
 return c;
 }
 ENDHLSL
 }
 }
}
