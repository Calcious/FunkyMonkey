// Funky's katana, painted over the plain sword of his sheets. Works in whole pixels of his frame, so it turns without blur.
// The same rules draw the forge's previews: Tools/CharacterForge/FunkyKatanasSmall.cs (Show, At, Halo, Lit, Curve).
Shader "FunkyMonkey/KatanaBlade"
{
    Properties { [HideInInspector] _MainTex ("Asked for by menus", 2D) = "white" {} [HideInInspector] _Sword ("Sword", 2D) = "black" {} [HideInInspector] _Body ("Body", 2D) = "black" {} }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        #define GUARD 5.0
        #define REACH 41.0
        #define SEGMENT 4.0
        #define SEGMENTS 9.0
        #define FINE 8.0

        TEXTURE2D(_Sword);
        TEXTURE2D(_Body);
        float4 _Sword_TexelSize;
        float4 _Frame;   // left, bottom, width and height of the frame in the sheet
        float4 _Hand;    // place in the frame (y down), sine and cosine of the angle
        float4 _Blade;   // how much of the blade shows, -1 when the edge is mirrored, distance of the tip, flickering light or -1
        float4 _Hum;     // heat, time, lights that are awake, scan line strength
        float4 _Nature;  // how restless the light is, how fast it runs, strength of the glow
        float4 _Near, _Far, _Line, _Wire, _Tint;
        float _Cut;      // above 0: only the point of the blade from here on, to lie in front of the arc of a move
        float _Rhythm;   // how the light runs in the sheath: 0 steady, 1 two in a row and a rest, 2 dies half way, 3 joint after joint, 4 the whole blade on the beat
        float4 _Flat;    // for after-images: only the shape, in this color

        struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
        struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

        Varyings BladeVertex(Attributes v)
        {
            Varyings o;
            o.positionCS = TransformObjectToHClip(v.positionOS);
            o.uv = v.uv;
            return o;
        }

        // seen from the hand: x along the blade, y towards the edge
        float2 Seen(float2 pixel)
        {
            float2 d = pixel + 0.5 - _Hand.xy;
            float2 q = float2(d.x * _Hand.w + d.y * _Hand.z, d.y * _Hand.w - d.x * _Hand.z);
            return float2(q.x, q.y * _Blade.y);
        }

        float Along(float x) { return x > GUARD + 3.0 ? GUARD + 3.0 + (x - GUARD - 3.0) * (REACH - GUARD - 2.0) / max(1.0, _Blade.z - GUARD - 3.0) : x; }

        float4 Steel(float2 pixel)
        {
            float2 q = Seen(pixel);
            if (_Blade.x <= 0.0) { q.x += 1.0; if (q.x > GUARD + 3.0 || (q.x > GUARD && abs(q.y) < 2.0)) return 0; }
            else q.x = Along(q.x);
            int2 at = int2(floor((q.x + 11.0) * FINE), floor((q.y + 9.25) * FINE));
            if (any(at < 0) || at.x >= (int)_Sword_TexelSize.z || at.y >= (int)_Sword_TexelSize.w) return 0;
            return LOAD_TEXTURE2D(_Sword, int2(at.x, (int)_Sword_TexelSize.w - 1 - at.y));
        }

        float Has(float2 pixel) { return step(0.5, Steel(pixel).a); }

        float Lit(float segment)
        {
            float heat = _Hum.x;
            if (segment >= _Hum.z) return 0;
            float run = fmod(floor(_Hum.y * (7.0 + heat * 17.0)), heat > 0.3 ? 12.0 : 20.0) - segment;
            float light = run == 0.0 ? 1.0 : run == 1.0 ? 0.7 : run == 2.0 ? 0.45 : 0.25;
            light = max(light, heat > 0.3 ? 0.55 : 0.0);
            if (segment == _Blade.w && frac(sin(floor(_Hum.y * 9.0) * 12.9898) * 43758.5453) < 0.45) light = 0.08;
            return light;
        }

        float SegmentAt(float s) { return clamp(floor((floor(s) - GUARD) / SEGMENT), 0.0, SEGMENTS - 1.0); }

        // first row and number of rows of the blade
        float2 Curve(float s) { return s < 13.0 ? float2(-1, 3) : s < 29.0 ? float2(0, 3) : s < 34.0 ? float2(0, 2) : s < 37.0 ? float2(-1, 2) : s < 39.0 ? float2(-1, 1) : float2(-2, 1); }

        float Halo(float2 q)
        {
            float tip = _Blade.z, heat = _Hum.x;
            if (q.x < GUARD + 2.0 || q.x > tip - 1.0) return 0;
            float2 c = Curve(floor(Along(q.x)));
            float middle = c.x + c.y * 0.5 - 0.5, d = max(0.0, abs(q.y - middle) - c.y * 0.5 - 0.6);
            bool edge = q.y > middle;
            float thin = min(1.0, (tip - q.x) / 14.0) * min(1.0, (q.x - GUARD) / 4.0);
            float run = 0.5 + 0.5 * sin(q.x * 0.9 - _Hum.y * _Nature.y) * cos(q.x * 0.37 + _Hum.y * _Nature.y * 0.6);
            float reach = (edge ? 2.6 + heat * 0.4 : 1.4 + heat * 2.2) * thin * (1.0 - _Nature.x * 0.45 * run);
            if (d >= reach) return 0;
            float a = pow(1.0 - d / reach, 1.3) * (edge ? 0.5 + heat * 0.35 : 0.22 + heat * 0.3) * _Nature.z;
            return round(a * (0.4 + 0.6 * Lit(SegmentAt(Along(q.x)))) * 5.0) / 5.0;
        }

        // light of the blade in its sheath, x pixels from the hand
        float Sheathed(float x)
        {
            float t = _Hum.y, far = fmod(abs(x - t * 30.0), 60.0);
            if (_Rhythm == 1.0) { far = min(abs(x - fmod(t * 46.0, 96.0)), abs(x + 13.0 - fmod(t * 46.0, 96.0))); return far < 3.0 ? 0.85 : 0.4; }
            if (_Rhythm == 2.0) { float run = fmod(t * 17.0, 56.0); return abs(x - run) < 3.0 && x < 24.0 ? 0.8 : frac(sin(floor(t * 8.0) * 78.233) * 43758.5453) < 0.18 ? 0.2 : 0.36; }
            if (_Rhythm == 3.0) { float joint = floor((x - 6.0) / 7.0), beat = fmod(floor(t * 3.0), 8.0); return fmod(x - 6.0, 7.0) < 2.0 ? (joint == beat ? 0.95 : 0.6) : joint == beat ? 0.7 : 0.32; }
            if (_Rhythm == 4.0) { float beat = frac(t * 2.33); return beat < 0.12 ? 0.8 : beat < 0.3 ? 0.55 : 0.38; }
            return far < 4.0 ? 0.85 : 0.4;
        }

        half4 Shine(float3 color, float a) { return half4(color * a, a * 0.55) * _Tint.a; }

        half4 BladeFragment(Varyings i) : SV_Target
        {
            float2 pixel = floor(i.uv);
            float mark = 0;
            if (pixel.x >= 0.0 && pixel.y >= 0.0 && pixel.x < _Frame.z && pixel.y < _Frame.w)
                mark = round(LOAD_TEXTURE2D(_Body, int2(_Frame.x + pixel.x, _Frame.y + _Frame.w - 1.0 - pixel.y)).a * 255.0);
            if (mark == 254.0) discard;   // lies in front of the sword

            float2 q = Seen(pixel);
            if (_Cut > 0.0) clip(q.x - _Cut);
            float4 steel = Steel(pixel);
            if (_Flat.a > 0.0)
            {
                // where Funky has a pixel the after-image has one already: twice would be darker
                float shape = max(steel.a, max(max(Has(pixel + float2(-1, 0)), Has(pixel + float2(1, 0))), max(Has(pixel + float2(0, -1)), Has(pixel + float2(0, 1)))));
                clip(mark > 127.0 ? -1.0 : shape - 0.5);
                return half4(_Flat.rgb, 1.0) * _Flat.a;
            }
            if (steel.a > 0.5)
            {
                float at = Along(q.x);
                if (steel.a < 0.998) steel.rgb = lerp(steel.rgb, _Wire.rgb, Lit(SegmentAt(at)));
                if (_Blade.x > 0.0 && at > GUARD && floor(at) == GUARD + fmod(floor(_Hum.y * (24.0 + _Hum.x * 60.0)), 90.0)) steel.rgb = lerp(steel.rgb, 1.0, _Hum.w);
                return half4(steel.rgb * _Tint.rgb, 1.0) * _Tint.a;
            }
            if (mark == 253.0 || Has(pixel + float2(-1, 0)) + Has(pixel + float2(1, 0)) + Has(pixel + float2(0, -1)) + Has(pixel + float2(0, 1)) > 0.5)
                return half4(_Line.rgb * _Tint.rgb, 1.0) * _Tint.a;

            if (_Blade.x <= 0.0)
            {
                // the blade shines through the sheath, a light runs down it, and the edge of the guard hums
                float a = mark == 255.0 && q.x > 6.0 && q.x < 40.0 && abs(q.y - 1.2 * sin(3.14159 * (q.x - 3.0) / 36.0)) < 1.3 ? Sheathed(q.x) : 0.0;
                if (a == 0.0 && abs(q.y) > 3.0 && q.x > -1.0 && q.x < 8.0 && Has(pixel + float2(-2, 0)) + Has(pixel + float2(2, 0)) + Has(pixel + float2(0, -2)) + Has(pixel + float2(0, 2)) > 0.5) a = 0.4;
                clip(a - 0.01);
                return Shine(_Near.rgb, a * _Nature.z);
            }
            float glow = Halo(q);
            clip(glow - 0.01);
            return Shine(glow > 0.34 ? _Near.rgb : _Far.rgb, glow);
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #pragma vertex BladeVertex
            #pragma fragment BladeFragment
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex BladeVertex
            #pragma fragment BladeFragment
            ENDHLSL
        }
    }
}
