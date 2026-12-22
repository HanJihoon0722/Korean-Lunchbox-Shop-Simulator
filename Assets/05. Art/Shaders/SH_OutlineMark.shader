// 외곽선을 그릴 기구가 화면에 차지하는 자리를 스텐실에 표시만 하는 셰이더 (색은 쓰지 않는다)
Shader "Dosirak/OutlineMark"
{
    Properties
    {
        // Always면 벽에 가려도 표시한다(튜토리얼 강조).
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+460" }
        Pass
        {
            Name "Mark"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ColorMask 0
            ZWrite Off
            ZTest [_ZTest]
            Cull Back
            Stencil { Ref 64 ReadMask 64 WriteMask 64 Comp Always Pass Replace }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
