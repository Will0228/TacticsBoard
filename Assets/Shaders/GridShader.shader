Shader "Custom/GridShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _MainColor ("Main Color", Color) = (1,1,1,1)
        _GridLineColor ("Grid Line Color", Color) = (0,0,0,1)
        _GridCount ("Grid Count", Integer) = 10
        _EdgeThickness ("Edge Thickness", Range(0.01, 0.1)) = 0.01
        _NormalGridThickness ("Normal Grid Thickness", Range(0.01, 0.1)) = 0.05
        
        // 0の場合は移動ができる状態なので複雑になります
        _IsNormalAction ("Is NormalAction", Integer) = 1
        _MovableColor ("Movable Color", Color) = (1, 0, 0, 1)
        _AttackEnemyColor ("Attack Enemy Color", Color) = (1, 1, 0, 1)
    }
    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "RenderPipeline"="UniversalPipeline"
        }
        LOD 100

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION; // Object Space
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION; // Clip Space
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            // 移動できる盤面を描画するためのテクスチャ
            sampler2D _MovableGridMap;

            CBUFFER_START(UnityPerMaterial)
                float4 _MainColor;
                float4 _GridLineColor;
                int _GridCount;
                float _EdgeThickness;
                float _NormalGridThickness;

                int _IsNormalAction;
                float4 _MovableColor;
                float4 _AttackEnemyColor;
            CBUFFER_END

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                return output;
            }

            // 黒線を引く場所かどうか
            bool IsGridLine(float2 uv, float2 frac)
            {
                return (uv.x < _EdgeThickness || uv.x > 1 - _EdgeThickness) || (uv.y < _EdgeThickness || uv.y > 1 - _EdgeThickness) ||
                    (frac.x < _NormalGridThickness || frac.x > 1 - _NormalGridThickness) ||
                    (frac.y < _NormalGridThickness || frac.y > 1 - _NormalGridThickness);
            }

            half4 MovablePoint(Varyings input)
            {
                half4 color = _MainColor;
                vector<float, 4> gridStatus = tex2D(_MovableGridMap, input.uv);
                if (gridStatus.r > 0.5)
                {
                    float4 useColor =  gridStatus.g > 0.8 ? _AttackEnemyColor : _MovableColor;
                    float sinTime = (sin(_Time.y * 3.0) + 1.0) * 0.5;
                    color = lerp(_MainColor, useColor, sinTime);
                }

                return color;
            }

            half4 frag (Varyings input) : SV_Target
            {
                float2 gridUV = input.uv * _GridCount;
                float2 f = frac(gridUV);
                bool isGrid = IsGridLine(input.uv, f);

                if (isGrid)
                {
                    return _GridLineColor;
                }

                // 通常の場合はベースの色を塗る
                if (_IsNormalAction == 1)
                {
                    return _MainColor;
                }

                // 移動する処理を行うときは少し複雑なので別メソッドで
                return MovablePoint(input);
            }
            ENDHLSL
        }
    }
}