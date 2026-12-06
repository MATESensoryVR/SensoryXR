Shader "SensoryXR/IngredientHighlight"
{
    Properties { _Tint ("Highlight colour", Color) = (1,0.82,0.08,0.48) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" }
        Pass
        {
            Name "Ingredient highlight"
            Tags { "LightMode"="UniversalForward" }
            ZWrite Off
            ZTest LEqual
            Cull Off
            Offset -1, -1
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float height : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float4x4 _HighlightWorldToLocal;
            float _Low, _High, _Invert;
            CBUFFER_END
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                float3 ws=TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS=TransformWorldToHClip(ws);
                OUT.height=mul(_HighlightWorldToLocal,float4(ws,1)).y;
                return OUT;
            }
            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN);
                float inside=min(IN.height-_Low,_High-IN.height);
                clip(_Invert>0.5 ? -inside : inside);
                return _Tint;
            }
            ENDHLSL
        }
    }
}
