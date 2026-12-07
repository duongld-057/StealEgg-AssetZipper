Shader "Egg Game/Glow Crystal" {
	Properties {
		[Header(Base)] _MainTex ("Palette Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_Brightness ("Brightness", Range(0.5, 3)) = 1.35
		_Saturation ("Saturation", Range(0, 2)) = 1.2
		[Header(Shading)] _Facets ("Facet Contrast", Range(0, 1)) = 0.3
		_HighlightColor ("Highlight Color", Color) = (1,1,1,1)
		_Highlight ("Highlight Amount", Range(0, 1)) = 0.3
		_LightInfluence ("Scene Light Influence", Range(0, 1)) = 0.15
		[Header(Rim)] _RimColor ("Rim Color", Color) = (1,1,1,1)
		_RimWhiten ("Rim Whiten", Range(0, 1)) = 0.35
		_RimPower ("Rim Power", Range(0.5, 8)) = 2.2
		_RimIntensity ("Rim Intensity", Range(0, 4)) = 1.2
		[Header(Halo)] _GlowColor ("Halo Color", Color) = (1,1,1,1)
		_GlowSize ("Halo Size (m)", Range(0, 1)) = 0.12
		_GlowFalloff ("Halo Falloff", Range(0.5, 6)) = 1.6
		_GlowIntensity ("Halo Intensity", Range(0, 3)) = 0.9
		[Header(Pulse)] _PulseAmount ("Pulse Amount", Range(0, 0.5)) = 0.12
		_PulseSpeed ("Pulse Speed", Range(0, 5)) = 1.2
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Pass {
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed4 _Color;
			float _Brightness;
			fixed4 _RimColor;
			float _RimPower;
			float _RimIntensity;
			float _PulseAmount;
			float _PulseSpeed;

			struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 worldNormal : TEXCOORD1; float3 viewDir : TEXCOORD2; };

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.viewDir = normalize(_WorldSpaceCameraPos - wp);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed3 baseCol = tex2D(_MainTex, i.uv).rgb * _Color.rgb * _Brightness;
				float rim = pow(1.0 - saturate(dot(normalize(i.worldNormal), normalize(i.viewDir))), max(0.5, _RimPower));
				float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmount;
				fixed3 col = (baseCol + _RimColor.rgb * rim * _RimIntensity) * pulse;
				return fixed4(col, 1.0);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
