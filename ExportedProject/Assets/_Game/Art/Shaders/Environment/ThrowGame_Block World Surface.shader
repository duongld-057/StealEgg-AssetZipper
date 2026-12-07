Shader "ThrowGame/Block World Surface" {
	Properties {
		_EmissionColor ("Emission", Color) = (0,0,0,0)
		_ColorA ("First Tile", Color) = (0.35,0.75,0.05,1)
		_ColorB ("Second Tile", Color) = (0.45,0.85,0.08,1)
		_TileSize ("Tile Size", Float) = 2
		_StudTex ("Stud Detail", 2D) = "white" {}
		_StudScale ("Stud Tiling", Float) = 0.35
		_StudStrength ("Stud Strength", Range(0, 1)) = 0.4
		_MainTex ("Model Atlas", 2D) = "white" {}
		_UseAtlas ("Use Model Atlas", Float) = 0
		_FoliageColor ("Foliage", Color) = (0.5,0.75,0.12,1)
		_RecolorFoliage ("Recolor Foliage", Float) = 0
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
			sampler2D _StudTex;
			float4 _EmissionColor;
			float4 _ColorA;
			float4 _ColorB;
			float _TileSize;
			float _StudScale;
			float _StudStrength;
			float _UseAtlas;
			float4 _FoliageColor;
			float _RecolorFoliage;

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
				float4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldPos : TEXCOORD1;
				float3 worldNormal : TEXCOORD2;
				float4 color : COLOR;
				UNITY_FOG_COORDS(3)
			};

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				o.color = v.color;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float3 n = normalize(i.worldNormal);
				float3 baseCol;

				if (_UseAtlas > 0.5) {
					fixed4 atlas = tex2D(_MainTex, i.uv);
					baseCol = atlas.rgb;
					if (_RecolorFoliage > 0.5) {
						float greenMask = saturate((atlas.g - max(atlas.r, atlas.b)) * 4.0);
						float lum = dot(atlas.rgb, float3(0.299, 0.587, 0.114));
						baseCol = lerp(baseCol, _FoliageColor.rgb * (0.65 + lum * 0.7), greenMask);
					}
				} else {
					float tileSz = max(0.01, _TileSize);
					float2 cell = floor(i.worldPos.xz / tileSz);
					float checker = fmod(abs(cell.x + cell.y), 2.0);
					baseCol = lerp(_ColorA.rgb, _ColorB.rgb, checker);

					// Triplanar stud detail
					float3 blend = abs(n);
					blend = blend / max(0.0001, blend.x + blend.y + blend.z);
					float sScale = max(0.01, _StudScale);
					float3 studX = tex2D(_StudTex, i.worldPos.zy * sScale).rgb;
					float3 studY = tex2D(_StudTex, i.worldPos.xz * sScale).rgb;
					float3 studZ = tex2D(_StudTex, i.worldPos.xy * sScale).rgb;
					float3 stud = studX * blend.x + studY * blend.y + studZ * blend.z;
					baseCol *= lerp(1.0, stud, _StudStrength);
				}

				float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
				float ndl = dot(n, lightDir);
				float ramp = smoothstep(-0.15, 0.35, ndl);
				float3 lit = baseCol * lerp(float3(0.55, 0.58, 0.68), float3(1.05, 1.03, 1.0), ramp);
				lit += _EmissionColor.rgb;

				fixed4 col = fixed4(lit, 1.0);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
