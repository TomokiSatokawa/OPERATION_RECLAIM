Shader "UI/ItemCameraNoise"
{
    Properties
    {
        [PerRendererData] _MainTex ("Camera Feed", 2D) = "white" {}
        _Progress ("Progress", Range(0, 1)) = 0
        _Strength ("Strength", Range(0, 1)) = 0.85
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Progress;
            float _Strength;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            Varyings Vert(appdata_full input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord.xy;
                output.color = input.color;
                return output;
            }

            float Noise(float2 cell)
            {
                float3 p = frac(cell.xyx * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                fixed4 feed = tex2D(_MainTex, input.uv);
                float strength = _Strength * (1.0 - smoothstep(0.08, 1.0, _Progress));

                // 砂嵐の粒と、行ごとに明るさが変わる走査線を合成する。
                float frame = floor(_Progress * 12.0);
                float2 cell = floor(input.uv * float2(240.0, 135.0));
                float grain = Noise(cell + frame * float2(43.0, 71.0));
                float rowNoise = Noise(float2(cell.y, frame));
                float scan = step(0.5, frac(cell.y * 0.5));
                float band = 1.0 - smoothstep(0.0, 0.045, abs(input.uv.y - (1.05 - _Progress * 1.3)));
                float value = saturate(grain * 0.86 + rowNoise * 0.28 - scan * 0.15 + band * 0.3);

                feed.rgb = lerp(feed.rgb, value.xxx, strength);
                return feed * input.color;
            }
            ENDCG
        }
    }
}
