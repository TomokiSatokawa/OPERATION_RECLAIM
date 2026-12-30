Shader "InGame/LaserArea"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (0.04, 0.65, 1.0, 1.0)
        _Intensity ("Intensity", Range(0.1, 8)) = 2.5
        _WallOpacity ("Wall Opacity", Range(0, 1)) = 0.28
        _WallFadePower ("Wall Fade Power", Range(0.5, 4)) = 1.5
        _FloorOpacity ("Floor Opacity", Range(0, 1)) = 0.10
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "LaserArea"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Intensity;
                half _WallOpacity;
                half _WallFadePower;
                half _FloorOpacity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 normalOS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionOS = input.positionOS.xyz;
                output.normalOS = input.normalOS;
                return output;
            }

            float Band(float distanceToEdge, float width)
            {
                return 1.0 - smoothstep(width * 0.7, width, distanceToEdge);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.positionOS + 0.5;
                float3 normal = normalize(input.normalOS);
                float alpha;
                float brightness;

                if (normal.y > 0.5)
                    discard;

                if (normal.y < -0.5)
                {
                    float edge = min(min(p.x, 1.0 - p.x), min(p.z, 1.0 - p.z));
                    float rim = Band(edge, 0.025);
                    float glow = exp(-edge * 22.0);
                    alpha = max(rim, _FloorOpacity + glow * 0.35);
                    brightness = 0.65 + rim * 0.75 + glow * 0.35;
                }
                else
                {
                    float along = abs(normal.x) > 0.5 ? p.z : p.x;
                    float sideEdge = min(along, 1.0 - along);
                    float bottom = p.y;
                    float lowerBand = Band(bottom, 0.075);
                    float verticalBand = Band(sideEdge, 0.012);
                    float fade = pow(1.0 - saturate(bottom), _WallFadePower);
                    float glow = exp(-bottom * 7.0);
                    float scan = pow(saturate(1.0 - abs(frac(p.y * 5.0) - 0.5) * 18.0), 2.0);
                    float rim = max(lowerBand, verticalBand * 0.6 * fade);
                    alpha = saturate((_WallOpacity * (0.35 + glow) + scan * 0.025) * fade + rim * 0.65);
                    brightness = 0.65 + rim * 0.7 + glow * 0.35;
                }

                return half4(_Color.rgb * _Intensity * brightness, alpha * _Color.a);
            }
            ENDHLSL
        }
    }
}
