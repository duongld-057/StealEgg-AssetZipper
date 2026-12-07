Shader "Environment/Stormlands Road" {
	Properties {
		_Studs ("Stud detail", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Pass {
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"

			sampler2D _Studs;

			struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
			struct v2f { float4 pos : SV_POSITION; float3 worldPos : TEXCOORD0; float3 worldNormal : TEXCOORD1; UNITY_FOG_COORDS(2) };

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed3 stud = tex2D(_Studs, i.worldPos.xz * 0.35).rgb;
				float2 cell = floor(i.worldPos.xz * 0.5);
				float checker = fmod(abs(cell.x + cell.y), 2.0);
				fixed3 baseCol = lerp(fixed3(0.24, 0.25, 0.32), fixed3(0.30, 0.31, 0.39), checker) * lerp(1.0, stud, 0.45);
				fixed4 col = fixed4(baseCol, 1.0);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
