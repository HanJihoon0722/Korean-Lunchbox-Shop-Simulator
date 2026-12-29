// 자개장의 옻칠과 자개를 그리는 셰이더. 그림의 알파가 자개 조각이고, 조각마다 보는 각도에 따라 빛깔과 반짝임이 다르게 바뀐다
Shader "Dosirak/Nacre"
{
    Properties
    {
        [NoScaleOffset] _BaseMap ("색(A는 자개 조각)", 2D) = "white" {}
        _Lacquer ("옻칠 매끄러움", Range(0, 1)) = 0.72
        _Shell ("자개 매끄러움", Range(0, 1)) = 0.6
        _Tint ("빛깔이 바뀌는 정도", Range(0, 1)) = 0.6
        _Shift ("각도에 따라 바뀌는 빠르기", Range(0, 4)) = 1.6
        _Facet ("조각마다 기운 정도", Range(0, 0.5)) = 0.16
        _Glow ("자개 밝기", Range(0.5, 2)) = 1.15
        _Reflect ("주변 비침", Range(0, 1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Lacquer, _Shell, _Tint, _Shift, _Facet, _Glow, _Reflect;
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
                half4 map = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                // 조각의 알파는 0.38~1이다. 멀어지면 옻칠과 섞여 낮아지므로 그만큼 옅게 본다.
                half shell = saturate(map.a / 0.38);
                float3 lean = frac(map.a * float3(37.0, 53.0, 71.0)) - 0.5;
                float3 facet = normalize(n + lean * 2 * _Facet * shell);
                // 얇은 막의 간섭색. 각도와 자리, 조각마다 다른 값으로 무지개를 돈다.
                float turn = map.a * 0.9 + dot(facet, view) * _Shift + dot(p, float3(0.35, 0.55, 0.35));
                half3 film = 0.5 + 0.5 * cos(6.2832 * (turn + float3(0.0, 0.33, 0.67)));

                InputData input = (InputData)0;
                input.positionWS = p;
                input.positionCS = i.positionCS;
                input.normalWS = facet;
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
                surface.albedo = lerp(map.rgb, saturate(map.rgb * _Glow * lerp(1, 0.5 + film, _Tint)), shell);
                surface.specular = 0;
                surface.metallic = shell * 0.25;
                surface.smoothness = lerp(_Lacquer, _Shell, shell);
                surface.normalTS = half3(0, 0, 1);
                surface.occlusion = 1;
                surface.alpha = 1;
                // 방 안에는 반사 프로브가 없어 바깥 하늘이 비친다. 그 비침만 줄인다.
                half3 sky = GlossyEnvironmentReflection(reflect(-view, facet), PerceptualSmoothnessToPerceptualRoughness(surface.smoothness), 1.0h);
                half fresnel = 0.04 + 0.5 * pow(1 - saturate(dot(facet, view)), 5);
                half4 color = UniversalFragmentPBR(input, surface);
                color.rgb = max(0, color.rgb - sky * fresnel * (1 - _Reflect));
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
