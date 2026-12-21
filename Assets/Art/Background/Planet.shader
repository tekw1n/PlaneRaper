// Rotating pixel-art planet for a SpriteRenderer that shows PlanetSurface (red = streaks, green = craters).
// Everything is evaluated per art pixel, so it matches the 32 PPU sprites. Unlit: the shading is its own.
Shader "PlaneRaper/Planet"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Surface", 2D) = "gray" {}
        _Size ("Quad size (art pixels)", Float) = 150
        _Diameter ("Planet diameter (art pixels)", Float) = 148
        _Spin ("Turns per second", Float) = 0.02
        _Tilt ("Axis tilt (radians)", Float) = 0.4
        _Light ("Light direction (xy)", Vector) = (0.55, 0.6, 0, 0)
        _Streaks ("Streak strength", Range(0, 1)) = 0.5
        _Craters ("Crater strength", Range(0, 1)) = 0.5
        [Toggle] _Ring ("Ring", Float) = 0
        _C0 ("Darkest", Color) = (0, 0, 0, 1)
        _C1 ("Tone 1", Color) = (0.2, 0.2, 0.2, 1)
        _C2 ("Tone 2", Color) = (0.4, 0.4, 0.4, 1)
        _C3 ("Tone 3", Color) = (0.6, 0.6, 0.6, 1)
        _C4 ("Tone 4", Color) = (0.8, 0.8, 0.8, 1)
        _C5 ("Lightest", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float _Size, _Diameter, _Spin, _Tilt, _Streaks, _Craters, _Ring;
                float4 _Light;
                half4 _C0, _C1, _C2, _C3, _C4, _C5;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                return output;
            }

            // 4x4 ordered dither, -0.47..0.47
            float Dither(float2 pixel)
            {
                const float4x4 bayer = float4x4(0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5);
                uint2 cell = (uint2)pixel % 4;
                return bayer[cell.y][cell.x] / 16.0 - 0.47;
            }

            half4 Tone(float tone)
            {
                const half4 ramp[6] = { _C0, _C1, _C2, _C3, _C4, _C5 };
                return half4(ramp[(int)clamp(floor(tone), 0, 5)].rgb, 1);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 pixel = floor(input.uv * _Size);
                float2 p = (pixel + 0.5 - _Size * 0.5) / (_Diameter * 0.5); // -1..1 across the disc
                float r2 = dot(p, p);
                float dither = Dither(pixel);

                if (_Ring > 0.5)
                {
                    float2 q = float2(p.x * 0.77 + p.y * 0.64, (p.y * 0.77 - p.x * 0.64) / 0.17);
                    float e = length(q);
                    bool visible = q.y < 0 || r2 > 1; // the far half passes behind the planet
                    if (visible && e > 1.22 && e < 1.56 && !(e > 1.42 && e < 1.46)) return Tone(e < 1.32 ? 2 : e < 1.42 ? 4 : 3);
                }

                clip(1 - r2);
                float z = sqrt(1 - r2);
                float lit = dot(p, _Light.xy) + z * 0.62;

                float along = p.x * cos(_Tilt) + p.y * sin(_Tilt);
                float across = p.y * cos(_Tilt) - p.x * sin(_Tilt);
                float2 surfaceUV = float2(frac(atan2(along, z) / TWO_PI + _Time.y * _Spin), asin(clamp(across, -1, 1)) / PI + 0.5);
                float3 surface = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, surfaceUV, 0).rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                surface = LinearToSRGB(surface); // the texture holds data, not colour
                #endif

                float tone = (lit * 0.85 + 0.12 + (surface.r - 0.5) * _Streaks) * 6 + (surface.g - 0.5) * 3.6 * _Craters;
                float rim = 1 - 3.2 / _Diameter;
                if (r2 > rim * rim && lit > 0.25) tone = 5;
                return Tone(tone + dither * 0.9);
            }
            ENDHLSL
        }
    }
}
