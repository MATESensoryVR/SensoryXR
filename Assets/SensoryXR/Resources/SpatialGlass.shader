Shader "SensoryXR/SpatialGlass"
{
    Properties
    {
        _Tint ("Glass tint", Color) = (0.12,0.14,0.18,0.88)
        _PanelSize ("Panel size", Vector) = (0.7,0.4,0,0)
        _Radius ("Corner radius", Float) = 0.035
        _Focus ("Controller focus", Float) = 0
        _DepthWrite ("Panel depth write", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-30" "RenderType"="Transparent" }
        Pass
        {
            Name "Spatial glass"
            Tags { "LightMode"="UniversalForward" }
            ZWrite [_DepthWrite]
            ZTest LEqual
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float4 _PanelSize;
            float _Radius, _Focus;
            CBUFFER_END
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.positionCS=TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv=IN.uv;
                return OUT;
            }
            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN);
                float2 halfSize=max(_PanelSize.xy*0.5,0.0001);
                float2 pos=(IN.uv-0.5)*_PanelSize.xy;
                float radius=min(_Radius,min(halfSize.x,halfSize.y));
                float2 q=abs(pos)-halfSize+radius;
                float d=length(max(q,0))+min(max(q.x,q.y),0)-radius;
                float edge=1-smoothstep(0.0006,0.0025,max(-d,0));
                // Soft satin surfaces, no blur, no extra render target.
                float focus=saturate(_Focus);
                float3 baseCol=lerp(_Tint.rgb*0.99,_Tint.rgb+0.008,IN.uv.y);
                baseCol=lerp(baseCol,lerp(baseCol,float3(.65,.83,1.0),.28),focus);
                float3 rim=lerp(_Tint.rgb*.92,float3(.12,.43,.96),focus);
                float3 rgb=lerp(baseCol,rim,edge*lerp(.60,1.0,focus));
                return half4(saturate(rgb),saturate(_Tint.a+edge*.04+focus*.02));
            }
            ENDHLSL
        }
    }
}
