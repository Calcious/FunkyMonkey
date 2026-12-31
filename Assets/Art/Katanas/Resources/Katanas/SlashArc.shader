// The slash of a move in its own colours, but thinner, soon gone, and with room for the blade. See BladeView.
Shader "FunkyMonkey/SlashArc"
{
    Properties { [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {} }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

        struct Attributes { float3 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; float2 world : TEXCOORD1; };

        TEXTURE2D(_MainTex);
        float4 _MainTex_TexelSize;
        float4 _Frame;        // left, bottom, width and height of the picture in its sheet
        float4 _Shape;        // middle of the sweep (from the left and the top), pixels to keep from its outer edge, 1 for a mark
        float4 _Fade;         // strength, share of the sweep that is gone, way round (1 against the clock on the screen, -1 with it, 0 no sweep), gap
        float4 _KatanaLine;   // hand and point of the blade in the world

        Varyings ArcVertex(Attributes v)
        {
            Varyings o;
            UNITY_SETUP_INSTANCE_ID(v);
            SetUpSpriteInstanceProperties();
            float3 at = UnityFlipSprite(v.positionOS, unity_SpriteProps.xy);
            o.positionCS = TransformObjectToHClip(at);
            o.world = TransformObjectToWorld(at).xy;
            o.uv = v.uv;
            o.color = v.color * unity_SpriteColor;
            return o;
        }

        // x from the left, y from the top; empty outside of the picture
        float4 At(float2 p)
        {
            if (p.x < 0.0 || p.y < 0.0 || p.x >= _Frame.z || p.y >= _Frame.w) return 0;
            return LOAD_TEXTURE2D(_MainTex, int2(_Frame.x + p.x, _Frame.y + _Frame.w - 1.0 - p.y));
        }

        half4 ArcFragment(Varyings i) : SV_Target
        {
            float2 sheet = i.uv * _MainTex_TexelSize.zw;
            float2 pixel = floor(float2(sheet.x - _Frame.x, _Frame.y + _Frame.w - sheet.y));
            if (_Shape.w > 0.5)
            {
                // half size: four pixels become one, and one with less than two of them is empty
                pixel = floor(pixel * 0.5) * 2.0;
                float4 a = At(pixel), b = At(pixel + float2(1, 0)), c = At(pixel + float2(0, 1)), d = At(pixel + float2(1, 1));
                float weight = a.a + b.a + c.a + d.a;
                clip(weight - 1.5);
                return half4((a.rgb * a.a + b.rgb * b.a + c.rgb * c.a + d.rgb * d.a) / weight, 1.0) * i.color * _Fade.x * half4(i.color.aaa, 1.0);
            }

            float4 color = At(pixel);
            clip(color.a - 0.01);
            if (_Shape.z > 0.0)
            {
                float2 out1 = normalize(pixel + 0.5 - _Shape.xy);
                float reach = _Shape.z;
                bool kept = false;
                [loop] for (int k = 1; k <= 24 && !kept; k++) if (k <= (int)reach && At(floor(pixel + 0.5 + out1 * k)).a < 0.1) kept = true;
                clip(kept ? 1.0 : -1.0);
            }

            float2 blade = _KatanaLine.zw - _KatanaLine.xy;
            float size = length(blade);
            if (size > 0.1)
            {
                float2 at = (floor(i.world * 32.0) + 0.5) / 32.0 - _KatanaLine.xy;
                blade /= size;
                float along = dot(at, blade), side = blade.x * at.y - blade.y * at.x;
                float away = length(at - blade * clamp(along, 0.0, size));
                clip(away * 32.0 - _Fade.w);
                if (_Fade.z != 0.0)
                {
                    // how far behind the blade this pixel is, in degrees: the blade leads and the end of the sweep goes first
                    float behind = -degrees(atan2(side, along)) * _Fade.z;
                    if (behind < 0.0) behind += 360.0;
                    clip(225.0 * (1.0 - _Fade.y) - behind);
                }
            }
            // it thins out pixel by pixel instead of turning pale: see-through colours would no longer be those of its master
            float2 cell = fmod(pixel, 4.0);
            float4 lines[4] = { float4(0, 8, 2, 10), float4(12, 4, 14, 6), float4(3, 11, 1, 9), float4(15, 7, 13, 5) };
            float4 row = lines[(int)cell.y];
            float level = cell.x < 1.0 ? row.x : cell.x < 2.0 ? row.y : cell.x < 3.0 ? row.z : row.w;
            clip(_Fade.x - (level + 0.5) / 16.0);
            color *= i.color;
            return half4(color.rgb * color.a, color.a);
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ArcVertex
            #pragma fragment ArcFragment
            #pragma multi_compile_instancing
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ArcVertex
            #pragma fragment ArcFragment
            #pragma multi_compile_instancing
            ENDHLSL
        }
    }
}
