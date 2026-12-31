// Light that stays behind on the screen for a moment: vertex colours, laid over the picture like a second projector (screen). It never darkens
// anything, and on a light background it does not burn out.
Shader "FunkyMonkey/KatanaTrail"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend OneMinusDstColor One, Zero One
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

        half4 TrailFragment(Varyings i) : SV_Target { return half4(i.color.rgb * i.color.a, 1); }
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
