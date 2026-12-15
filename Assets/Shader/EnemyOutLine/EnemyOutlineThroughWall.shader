//AI
Shader "Custom/EnemyOutlineThroughWall"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1, 0, 0, 1)
        _OutlineWidth ("Outline Width (World)", Range(0, 0.1)) = 0.02
        _OutlineEnabled ("Outline Enabled", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+10" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _OutlineColor;
            float _OutlineWidth;
            float _OutlineEnabled;
        CBUFFER_END

        // �O���[�o��OFF�t���O(0=ON�A1=OFF)�B���ݒ莞��0�Ȃ̂Ńf�t�H���g��ON
        float _EnemyOutlineOff;

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS   : NORMAL;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
        };
        ENDHLSL

        // Pass 0: �{�̃V���G�b�g���X�e���V���ɏ�������(�ǉz���ł�����)
        Pass
        {
            Name "SilhouetteMask"
            Cull Back
            ZTest Always
            ZWrite Off
            ColorMask 0

            Stencil
            {
                Ref 128
                WriteMask 128
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                if (_EnemyOutlineOff > 0.5 || _OutlineEnabled < 0.5) output.positionCS = float4(2, 2, 2, 1); // �N���b�v�O��
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        // Pass 1: �c��܂������ʂ��A�V���G�b�g�O�ɂ����`��(�ǉz��)
        Pass
        {
            Name "Outline"
            Cull Front
            ZTest Always
            ZWrite Off

            Stencil
            {
                Ref 128
                ReadMask 128
                Comp NotEqual
                Pass Keep
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = normalize(TransformObjectToWorldNormal(input.normalOS));
                positionWS += normalWS * _OutlineWidth;
                output.positionCS = TransformWorldToHClip(positionWS);
                if (_EnemyOutlineOff > 0.5 || _OutlineEnabled < 0.5) output.positionCS = float4(2, 2, 2, 1);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}   