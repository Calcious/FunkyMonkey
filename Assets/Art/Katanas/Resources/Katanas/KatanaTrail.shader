// Light that stays behind on the screen for a moment: vertex colours, half added and half laid over.
Shader "FunkyMonkey/KatanaTrail"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

        struct Attributes { float3 positionOS : POSITION; float4 color : COLOR; };
        struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; };

        Varyings TrailVertex(Attributes v)
        {
            Varyings o;
            o.positionCS = TransformObjectToHClip(v.positionOS);
            o.color = float4(SRGBToLinear(v.color.rgb), v.color.a);
            return o;
        }

        half4 TrailFragment(Varyings i) : SV_Target { return half4(i.color.rgb * i.color.a, i.color.a * 0.6); }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #pragma vertex TrailVertex
            #pragma fragment TrailFragment
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex TrailVertex
            #pragma fragment TrailFragment
            ENDHLSL
        }
    }
}
