// 기구 모양을 화면에서 몇 픽셀 밀어 그려, 스텐실 표시 밖으로 삐져나온 부분만 외곽선으로 칠하는 셰이더
Shader "Dosirak/OutlineShell"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.85, 0.3, 1)
        _Offset ("Offset (px)", Vector) = (0, 0, 0, 0)
        // Always면 벽에 가려도 그린다(튜토리얼 강조).
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+470" }
        Pass
        {
            Name "Shell"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZWrite Off
            ZTest [_ZTest]
            Cull Back
            Stencil { Ref 64 ReadMask 64 Comp NotEqual }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Offset;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                // 픽셀 단위 이동을 클립 공간으로 바꾼다. 거리와 상관없이 두께가 같다.
                o.positionCS.xy += _Offset.xy * 2.0 / _ScreenParams.xy * o.positionCS.w;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target { return _Color; }
            ENDHLSL
        }
    }
}
