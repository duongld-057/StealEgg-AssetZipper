Shader "Egg Game/Pumpkin Maw" {
	Properties {
		_MainTex ("Color and emission mask", 2D) = "white" {}
		_BumpMap ("Stud and tile normals", 2D) = "bump" {}
		_BumpScale ("Relief strength", Range(0, 2)) = 0.65
		_Glow ("Eye glow", Range(0, 8)) = 3.5
		_Color ("Tint", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Pass {
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "Lighting.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed4 _Color;
			float _Glow;

			struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 worldNormal : TEXCOORD1; };

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 tex = tex2D(_MainTex, i.uv);
				float ndl = saturate(dot(normalize(i.worldNormal), normalize(_WorldSpaceLightPos0.xyz)) * 0.5 + 0.5);
				fixed3 col = tex.rgb * _Color.rgb * (0.45 + 0.55 * ndl) + tex.rgb * tex.a * _Glow;
				return fixed4(col, 1.0);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
