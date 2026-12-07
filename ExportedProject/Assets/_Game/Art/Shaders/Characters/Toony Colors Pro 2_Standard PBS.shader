Shader "Toony Colors Pro 2/Standard PBS" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Albedo", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		_Metallic ("Metallic", Range(0, 1)) = 0
		_EmissionColor ("Color", Color) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "black" {}
		_HColor ("Highlight Color", Color) = (1,1,1,1)
		_SColor ("Shadow Color", Color) = (0.25,0.25,0.25,1)
		_RampThreshold ("Threshold", Range(0, 1)) = 0.5
		_RampSmooth ("ML Smoothing", Range(0, 1)) = 0.2
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200

		Pass {
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"
			#include "Lighting.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed4 _Color;
			fixed4 _EmissionColor;
			fixed4 _HColor;
			fixed4 _SColor;
			float _RampThreshold;
			float _RampSmooth;

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				UNITY_FOG_COORDS(2)
			};

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 albedo = tex2D(_MainTex, i.uv) * _Color;
				float3 n = normalize(i.worldNormal);
				float ndl = dot(n, normalize(_WorldSpaceLightPos0.xyz)) * 0.5 + 0.5;
				float smooth = max(0.01, _RampSmooth);
				float ramp = smoothstep(_RampThreshold - smooth * 0.5, _RampThreshold + smooth * 0.5, ndl);
				fixed3 shade = lerp(_SColor.rgb, _HColor.rgb, ramp) * _LightColor0.rgb + UNITY_LIGHTMODEL_AMBIENT.rgb * 0.6;
				fixed4 col = fixed4(albedo.rgb * max(shade, fixed3(0.35, 0.35, 0.38)) + _EmissionColor.rgb, albedo.a);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
