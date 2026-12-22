// 색은 쓰지 않고 깊이만 남기는 셰이더. 반투명 미리보기 앞에 먼저 그려 가려진 안쪽 면이 비쳐 보이지 않게 한다
Shader "Dosirak/DepthOnly"
{
    Properties
    {
        // 0이면 아무것도 남기지 않는다. 유리처럼 투명한 면을 건너뛸 때 쓴다.
        [Toggle] _ZWrite("깊이 쓰기", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-1" }
        Pass
        {
            Name "DepthPrime"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ColorMask 0
            ZWrite [_ZWrite]
            ZTest LEqual
            Cull Back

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
