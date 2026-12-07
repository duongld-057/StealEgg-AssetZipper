Shader "Custom/WorldSpaceTilingWithTint" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_TilePerMeter ("Tiles Per Meter", Float) = 1
		_TintColor ("Tint Color", Color) = (1,1,1,1)
		_HColor ("Highlight Color", Color) = (0.785,0.785,0.785,1)
		_SColor ("Shadow Color", Color) = (0.195,0.195,0.195,1)
		_RampThreshold ("Ramp Threshold", Range(0, 1)) = 0.5
		_RampSmooth ("Ramp Smoothing", Range(0.01, 1)) = 0.1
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
			float _TilePerMeter;
			fixed4 _TintColor;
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
				float3 worldPos : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				UNITY_FOG_COORDS(2)
			};

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float3 n = normalize(i.worldNormal);
				float3 blend = abs(n);
				blend = pow(blend, 4.0);
				blend /= max(0.0001, blend.x + blend.y + blend.z);

				float scale = max(0.001, _TilePerMeter);
				fixed4 texX = tex2D(_MainTex, i.worldPos.zy * scale);
				fixed4 texY = tex2D(_MainTex, i.worldPos.xz * scale);
				fixed4 texZ = tex2D(_MainTex, i.worldPos.xy * scale);
				fixed4 albedo = (texX * blend.x + texY * blend.y + texZ * blend.z) * _TintColor;

				float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
				float ndl = dot(n, lightDir) * 0.5 + 0.5;
				float smooth = max(0.01, _RampSmooth);
				float ramp = smoothstep(_RampThreshold - smooth * 0.5, _RampThreshold + smooth * 0.5, ndl);

				fixed3 shadowCol = lerp(_SColor.rgb, fixed3(0.45, 0.45, 0.5), 0.35);
				fixed3 highlightCol = max(_HColor.rgb, fixed3(0.85, 0.85, 0.85));
				fixed3 lightTerm = lerp(shadowCol, highlightCol, ramp) * _LightColor0.rgb + UNITY_LIGHTMODEL_AMBIENT.rgb * 0.5;

				fixed4 col = fixed4(albedo.rgb * max(lightTerm, fixed3(0.35, 0.35, 0.35)), 1.0);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
