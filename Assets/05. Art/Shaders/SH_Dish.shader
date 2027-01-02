// 설거지 알바의 접시를 그리는 셰이더. 때 그림을 마스크만큼만 얹고, 다 닦이면 흰 빛줄기가 오른쪽 위에서 왼쪽 아래로 지나간다
Shader "Dosirak/Dish"
{
    Properties
    {
        [NoScaleOffset] _BaseMap ("접시 색", 2D) = "white" {}
        [NoScaleOffset] _DirtMap ("때 그림(2x2칸, A는 두께)", 2D) = "black" {}
        [NoScaleOffset] _DirtMask ("남은 때(R)", 2D) = "black" {}
        _DirtCell ("때 칸(xy)", Vector) = (0, 0, 0, 0)
        _Tone ("밝기", Range(0, 1)) = 0.6
        _Gloss ("접시 매끄러움", Range(0, 1)) = 0.8
        _DirtGloss ("때 매끄러움", Range(0, 1)) = 0.35
        _Shine ("빛줄기 자리(1에서 -1로 간다. 2면 없음)", Float) = 2
        _ShineWidth ("빛줄기 폭", Float) = 0.16
        _Radius ("접시 반지름(m)", Float) = 0.117
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _DirtCell; float _Tone, _Gloss, _DirtGloss, _Shine, _ShineWidth, _Radius;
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

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_DirtMap); SAMPLER(sampler_DirtMap);
            TEXTURE2D(_DirtMask); SAMPLER(sampler_DirtMask);

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fog : TEXCOORD3;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = v.uv;
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 p = i.positionWS;
                float3 n = normalize(i.normalWS), view = GetWorldSpaceNormalizeViewDir(p);
                half3 base = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half4 dirt = SAMPLE_TEXTURE2D(_DirtMap, sampler_DirtMap, (saturate(i.uv) * 0.996 + 0.002 + _DirtCell.xy) * 0.5);
                // 얇아진 때는 가장자리부터 사라진다.
                half cover = saturate(dirt.a * SAMPLE_TEXTURE2D(_DirtMask, sampler_DirtMask, i.uv).r * 1.15);

                InputData input = (InputData)0;
                input.positionWS = p;
                input.positionCS = i.positionCS;
                input.normalWS = n;
                input.viewDirectionWS = view;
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
                surface.albedo = lerp(base, dirt.rgb, cover) * _Tone;
                surface.specular = 0;
                surface.metallic = 0;
                surface.smoothness = lerp(_Gloss, _DirtGloss, cover);
                surface.normalTS = half3(0, 0, 1);
                surface.occlusion = 1;
                surface.alpha = 1;
                half3 sky = GlossyEnvironmentReflection(reflect(-view, n), PerceptualSmoothnessToPerceptualRoughness(surface.smoothness), 1.0h);
                half fresnel = 0.04 + 0.5 * pow(1 - saturate(dot(n, view)), 5);
                half4 color = UniversalFragmentPBR(input, surface);
                // 방 안에는 반사 프로브가 없어 바깥 하늘이 비친다. 그 비침을 뺀다.
                color.rgb = max(0, color.rgb - sky * fresnel);
                // 빛줄기는 화면에서 본 방향으로 지나가므로 접시가 돌아가 있어도 늘 오른쪽 위에서 왼쪽 아래다.
                float3 away = TransformWorldToView(p) - TransformWorldToView(TransformObjectToWorld(float3(0, 0, 0)));
                float along = (away.x + away.y) * 0.7071 / (_Radius * length(TransformObjectToWorldDir(float3(1, 0, 0), false)));
                color.rgb += 2.2 * (1 - smoothstep(0, _ShineWidth, abs(along - _Shine)));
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
