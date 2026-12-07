Shader "Custom/RainbowShader" {
	Properties {
		_Speed ("Speed", Float) = 1
		_Brightness ("Brightness", Float) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			float _Speed;
			float _Brightness;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float h = frac(i.uv.x + _Time.y * _Speed * 0.25);
				fixed3 rgb = saturate(abs(frac(h + fixed3(1.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0) - 1.0);
				return fixed4(rgb * max(0.2, _Brightness), 1.0);
			}
			ENDCG
		}
	}
}
