// 위, 중간, 지평선 색을 이어 그리고 해나 달을 띄우는 하늘 셰이더. 색은 DaylightCycle이 시각마다 넣는다
Shader "Dosirak/Sky"
{
    Properties
    {
        _TopColor ("위쪽", Color) = (0.256, 0.328, 0.45, 1)
        _MidColor ("중간", Color) = (0.44, 0.557, 0.71, 1)
        _HorizonColor ("지평선", Color) = (0.81, 0.91, 0.945, 1)
        _GlowColor ("해 둘레", Color) = (0.25, 0.29, 0.35, 1)
        _GroundTint ("땅(지평선 색에 곱함)", Color) = (0.44, 0.37, 0.33, 1)
        _Exposure ("밝기", Float) = 1.3
        [HDR] _DiskColor ("해나 달", Color) = (8, 7.7, 7.2, 1)
        _DiskSize ("해나 달 반지름(도)", Float) = 1.3
        _DiskDirection ("해나 달 쪽", Vector) = (-0.45, 0.62, 0.65, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor, _MidColor, _HorizonColor, _GlowColor, _GroundTint, _DiskColor;
                float4 _DiskDirection;
                float _Exposure, _DiskSize;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.dir = v.positionOS.xyz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 dir = normalize(i.dir);
                float3 disk = normalize(_DiskDirection.xyz);
                float up = max(dir.y, 0);
                float toward = dot(dir, disk);

                float3 col = lerp(_TopColor.rgb, _MidColor.rgb, exp(-2.2 * up));
                col = lerp(col, _HorizonColor.rgb, exp(-9 * up));
                col += _GlowColor.rgb * pow(saturate(toward * 0.5 + 0.5), 8) * exp(-2.5 * up);
                col = lerp(col, _HorizonColor.rgb * _GroundTint.rgb, smoothstep(0, 0.04, -dir.y)) * _Exposure;

                float angle = degrees(acos(clamp(toward, -1, 1)));
                float body = smoothstep(_DiskSize, _DiskSize * 0.85, angle) + 0.06 * exp(-angle / _DiskSize * 0.8);
                col += _DiskColor.rgb * body * smoothstep(-0.01, 0.01, dir.y);

                // 밤하늘에 색 띠가 보이지 않게 아주 작은 잡음을 섞는다.
                col += (frac(52.9829189 * frac(dot(i.positionCS.xy, float2(0.06711056, 0.00583715)))) - 0.5) / 400;
                return half4(max(col, 0), 1);
            }
            ENDHLSL
        }
    }
}
