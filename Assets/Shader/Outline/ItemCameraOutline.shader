Shader "InGame/ItemCameraOutline"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1, 0.85, 0, 1)
        _OutlineWidth ("Outline Width (Pixels)", Range(0, 8)) = 3
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-100" "RenderType" = "Transparent" }

        Pass
        {
            Name "ItemCameraOutline"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front
            ZTest LEqual
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            float4 Vert(float3 positionOS : POSITION) : SV_POSITION
            {
                float4 positionCS = TransformObjectToHClip(positionOS);
                float4 centerCS = TransformObjectToHClip(float3(0, 0, 0));
                // 本体の中心から画面上で外側へ広げ、円柱の側面と底面の境界をつなぐ。
                float2 offset = (positionCS.xy * centerCS.w - centerCS.xy * positionCS.w) * _ScaledScreenParams.xy;
                float2 direction = offset / max(length(offset), 0.0001);
                positionCS.xy += direction * (2.0 * _OutlineWidth / _ScaledScreenParams.xy) * positionCS.w;
                return positionCS;
            }

            half4 Frag() : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}
