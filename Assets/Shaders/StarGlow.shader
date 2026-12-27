Shader "Custom/StarGlow"
{
    Properties
    {
        _Color ("Glow Color", Color) = (1, 0.95, 0.8, 0.6)
        _Falloff ("Softness", Range(1.0, 8.0)) = 3.0
        _TwinkleSpeed ("Twinkle Speed", Float) = 2.5
        _TwinkleAmount ("Twinkle Amount", Range(0.0, 0.5)) = 0.2
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One // Additive: üst üste binen parlamaları doğal gösterir
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float phase : TEXCOORD1;
            };

            fixed4 _Color;
            float _Falloff;
            float _TwinkleSpeed;
            float _TwinkleAmount;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                // Her yıldızın farklı zamanda parlaması için dünya pozisyonundan faz üretir
                float3 worldPos = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
                o.phase = worldPos.x * 12.9898 + worldPos.y * 78.233;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float dist = length(i.uv - 0.5) * 2.0;
                float glow = pow(saturate(1.0 - dist), _Falloff);

                float twinkle = 1.0 - _TwinkleAmount + sin(_Time.y * _TwinkleSpeed + i.phase) * _TwinkleAmount;
                fixed4 col = _Color * i.color;
                col.a *= glow * twinkle;
                return col;
            }
            ENDCG
        }
    }
}