Shader "UI/Rainbow" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_Speed ("Animation Speed", Float) = 1
		_Scale ("Color Scale", Float) = 1
		_Saturation ("Saturation", Range(0, 1)) = 1
		_Brightness ("Brightness", Range(0, 2)) = 1
		_Direction ("Direction (X, Y)", Vector) = (1,0,0,0)
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
		Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
		Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
		Blend SrcAlpha OneMinusSrcAlpha
		ColorMask [_ColorMask]

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			fixed4 _Color;
			float _Speed;
			float _Scale;
			float _Saturation;
			float _Brightness;
			float4 _Direction;

			struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.color = v.color * _Color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 tex = tex2D(_MainTex, i.uv);
				float h = frac(dot(i.uv, _Direction.xy) * _Scale + _Time.y * _Speed * 0.25);
				fixed3 rainbow = saturate(abs(frac(h + fixed3(1.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0) - 1.0);
				rainbow = lerp(fixed3(1,1,1), rainbow, _Saturation) * _Brightness;
				return fixed4(tex.rgb * rainbow * i.color.rgb, tex.a * i.color.a);
			}
			ENDCG
		}
	}
}
