Shader "UI/Shine" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_ShineColor ("Shine Color", Color) = (1,1,1,0.6)
		_ShineInterval ("Shine Interval (sec)", Float) = 3
		_ShineDuration ("Shine Pass Duration (sec)", Float) = 0.6
		_ShineDelay ("Shine Delay (sec)", Float) = 0
		_ShineSoftness ("Shine Edge Softness", Range(0.01, 1)) = 0.35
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
			fixed4 _ShineColor;
			float _ShineInterval;
			float _ShineDuration;
			float _ShineDelay;
			float _ShineSoftness;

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
				fixed4 col = tex2D(_MainTex, i.uv) * i.color;
				float interval = max(0.5, _ShineInterval);
				float dur = max(0.1, _ShineDuration);
				float t = fmod(max(0.0, _Time.y - _ShineDelay), interval);
				float p = t / dur;
				if (p <= 1.0) {
					float diag = i.uv.x * 0.8 + i.uv.y * 0.2;
					float pos = lerp(-0.3, 1.3, p);
					float band = 1.0 - smoothstep(0.0, max(0.02, _ShineSoftness * 0.35), abs(diag - pos));
					col.rgb += _ShineColor.rgb * (_ShineColor.a * band);
				}
				return col;
			}
			ENDCG
		}
	}
}
