Shader "Toony Colors Pro 2/Legacy/Mobile No Skybox" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_HColor ("Highlight Color", Color) = (0.785,0.785,0.785,1)
		_SColor ("Shadow Color", Color) = (0.195,0.195,0.195,1)
		_AmbientColor ("Ambient Color (replaces skybox)", Color) = (0.2,0.2,0.2,1)
		_MainTex ("Main Texture (RGB)", 2D) = "white" {}
		[Toggle(TCP2_ATLAS_GLOW)] _UseAtlasGlow ("Glow Mask in Texture Alpha", Float) = 0
		_Glow ("Glow Intensity", Range(0, 4)) = 1.5
		[Toggle(TCP2_RAMPTEXT)] _UseRampTex ("Use Ramp Texture", Float) = 0
		_Ramp ("Toon Ramp (RGB)", 2D) = "gray" {}
		_RampThreshold ("Ramp Threshold", Range(0, 1)) = 0.5
		_RampSmooth ("Ramp Smoothing", Range(0.01, 1)) = 0.1
		[Toggle(TCP2_DISABLE_WRAPPED_LIGHT)] _DisableWrapped ("Disable Wrapped Lighting", Float) = 0
		[Toggle(TCP2_BUMP)] _UseBump ("Use Normal Map", Float) = 0
		_BumpMap ("Normal map (RGB)", 2D) = "bump" {}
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
			fixed4 _HColor;
			fixed4 _SColor;
			fixed4 _AmbientColor;
			float _UseAtlasGlow;
			float _Glow;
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
				fixed4 tex = tex2D(_MainTex, i.uv);
				fixed3 albedo = tex.rgb * _Color.rgb;

				float3 n = normalize(i.worldNormal);
				float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
				float ndl = dot(n, lightDir) * 0.5 + 0.5;
				float smooth = max(0.01, _RampSmooth);
				float ramp = smoothstep(_RampThreshold - smooth * 0.5, _RampThreshold + smooth * 0.5, ndl);

				fixed3 shade = lerp(_SColor.rgb + _AmbientColor.rgb, _HColor.rgb + _AmbientColor.rgb * 0.5, ramp);
				fixed3 lit = albedo * max(shade, fixed3(0.32, 0.32, 0.35));

				if (_UseAtlasGlow > 0.5) {
					lit += albedo * tex.a * _Glow;
				}

				fixed4 col = fixed4(lit, 1.0);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
