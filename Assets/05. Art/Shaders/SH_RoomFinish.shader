// 가게 바닥, 벽, 천장에 주방 쪽과 카운터 쪽 마감을 나눠 입히는 셰이더. 무늬는 월드 좌표(m)로 이어져 벽 조각이 나뉘어도 어긋나지 않는다
Shader "Dosirak/RoomFinish"
{
    Properties
    {
        [Header(Kitchen)]
        [NoScaleOffset] _MapA ("주방 색(A는 매끄러움)", 2D) = "white" {}
        [NoScaleOffset][Normal] _NormalA ("주방 노멀", 2D) = "bump" {}
        _SizeA ("주방 무늬 한 장의 크기(m)", Vector) = (2, 2, 0, 0)
        [Header(Counter)]
        [NoScaleOffset] _MapB ("카운터 색(A는 매끄러움)", 2D) = "white" {}
        [NoScaleOffset][Normal] _NormalB ("카운터 노멀", 2D) = "bump" {}
        _SizeB ("카운터 무늬 한 장의 크기(m)", Vector) = (2, 2, 0, 0)
        // 촘촘한 줄무늬를 비스듬히 볼 때 생기는 물결무늬를 줄인다. 1이면 그대로다.
        _SoftB ("카운터 무늬를 멀리서 흐리는 정도", Range(1, 4)) = 1
        [Header(Boundary)]
        _SillColor ("문턱 색(A는 매끄러움)", Color) = (0.55, 0.55, 0.54, 0.5)
        _Boundary ("주방과 카운터의 경계 z, 칸막이 벽 두께의 절반(m)", Vector) = (5, 0.049, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _SizeA, _SizeB, _Boundary;
            half4 _SillColor;
            float _SoftB;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MapA); SAMPLER(sampler_MapA);
            TEXTURE2D(_NormalA); SAMPLER(sampler_NormalA);
            TEXTURE2D(_MapB); SAMPLER(sampler_MapB);
            TEXTURE2D(_NormalB); SAMPLER(sampler_NormalB);

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half fog : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 p = i.positionWS;
                float3 n = normalize(i.normalWS);
                bool flat = abs(n.y) > 0.5;
                // 무늬의 가로, 세로 방향. 벽은 세로가 위, 바닥과 천장은 세로가 앞이다.
                float3 across = abs(n.x) > 0.5 ? float3(0, 0, 1) : float3(1, 0, 0);
                float3 up = flat ? float3(0, 0, 1) : float3(0, 1, 0);
                float2 at = float2(dot(p, across), dot(p, up));

                // 월드 좌표가 이어져 있어 경계에서도 밉맵이 튀지 않도록 미분을 미리 구한다.
                bool kitchen = p.z < _Boundary.x;
                float2 size = kitchen ? _SizeA.xy : _SizeB.xy;
                float2 uv = at / size, soft = kitchen ? 1 : _SoftB, dx = ddx(at) / size * soft, dy = ddy(at) / size * soft;
                half4 map = kitchen ? SAMPLE_TEXTURE2D_GRAD(_MapA, sampler_MapA, uv, dx, dy) : SAMPLE_TEXTURE2D_GRAD(_MapB, sampler_MapB, uv, dx, dy);
                half4 packed = kitchen ? SAMPLE_TEXTURE2D_GRAD(_NormalA, sampler_NormalA, uv, dx, dy) : SAMPLE_TEXTURE2D_GRAD(_NormalB, sampler_NormalB, uv, dx, dy);
                half3 bump = UnpackNormal(packed);

                // 바닥에서 칸막이 벽 두께만큼은 문턱이다.
                if (n.y > 0.5 && abs(p.z - _Boundary.x) < _Boundary.y) { map = _SillColor; bump = half3(0, 0, 1); }

                InputData input = (InputData)0;
                input.positionWS = p;
                input.positionCS = i.positionCS;
                input.normalWS = normalize(across * bump.x + up * bump.y + n * bump.z);
                input.viewDirectionWS = GetWorldSpaceNormalizeViewDir(p);
                input.shadowCoord = TransformWorldToShadowCoord(p);
                input.fogCoord = InitializeInputDataFog(float4(p, 1), i.fog);
                input.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                input.shadowMask = half4(1, 1, 1, 1);
                #if defined(PROBE_VOLUMES_L1) || defined(PROBE_VOLUMES_L2)
                input.bakedGI = SAMPLE_GI(half3(0, 0, 0), GetAbsolutePositionWS(p), input.normalWS, input.viewDirectionWS, i.positionCS.xy, half4(1, 1, 1, 1), input.shadowMask);
                #else
                input.bakedGI = SampleSH(input.normalWS);
                #endif

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = map.rgb;
                surface.smoothness = map.a;
                surface.normalTS = bump;
                surface.occlusion = 1;
                surface.alpha = 1;
                half4 color = UniversalFragmentPBR(input, surface);
                color.rgb = MixFog(color.rgb, input.fogCoord);
                return half4(color.rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            float4 Vert(Attributes v) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(v.positionOS.xyz);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 toLight = normalize(_LightPosition - p);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, TransformObjectToWorldNormal(v.normalOS), toLight)));
            }
            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4 Vert(float4 positionOS : POSITION) : SV_POSITION { return TransformObjectToHClip(positionOS.xyz); }
            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };
            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { return half4(normalize(i.normalWS), 0); }
            ENDHLSL
        }
    }
}
