Shader "UI/CosmicSimple" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_Speed ("Speed", Float) = 0.5
		_Scale ("Scale", Float) = 1
		_Color1 ("Dark Purple", Color) = (0.2,0.05,0.3,1)
		_Color2 ("Blue", Color) = (0.1,0.2,0.5,1)
		_Color3 ("Pink", Color) = (0.5,0.15,0.4,1)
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
			fixed4 _Color1;
			fixed4 _Color2;
			fixed4 _Color3;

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
				float t = 0.5 + 0.5 * sin((i.uv.x + i.uv.y) * _Scale * 3.14 + _Time.y * _Speed);
				float t2 = 0.5 + 0.5 * cos((i.uv.x - i.uv.y) * _Scale * 2.5 - _Time.y * _Speed * 0.7);
				fixed3 cosmic = lerp(lerp(_Color1.rgb, _Color2.rgb, t), _Color3.rgb, t2 * 0.5);
				return fixed4(tex.rgb * cosmic * i.color.rgb, tex.a * i.color.a);
			}
			ENDCG
		}
	}
}
