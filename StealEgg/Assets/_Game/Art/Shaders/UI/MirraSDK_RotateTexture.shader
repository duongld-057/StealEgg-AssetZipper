Shader "MirraSDK/RotateTexture" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_RotationAngle ("Rotation Angle", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }
		Blend SrcAlpha OneMinusSrcAlpha
		Cull Off ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float _RotationAngle;
			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float rad = radians(_RotationAngle);
				float s = sin(rad), c = cos(rad);
				float2 p = v.uv - 0.5;
				o.uv = float2(p.x * c - p.y * s, p.x * s + p.y * c) + 0.5;
				o.color = v.color;
				return o;
			}
			fixed4 frag(v2f i) : SV_Target { return tex2D(_MainTex, i.uv) * i.color; }
			ENDCG
		}
	}
}
