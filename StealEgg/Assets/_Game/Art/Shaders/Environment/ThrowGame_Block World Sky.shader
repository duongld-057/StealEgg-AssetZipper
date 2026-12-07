Shader "ThrowGame/Block World Sky" {
	Properties {
		_HorizonColor ("Horizon", Color) = (0.18,0.73,0.94,1)
		_ZenithColor ("Zenith", Color) = (0.025,0.56,0.86,1)
	}
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off ZWrite Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			fixed4 _HorizonColor;
			fixed4 _ZenithColor;

			struct appdata {
				float4 vertex : POSITION;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float3 dir : TEXCOORD0;
			};

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.dir = v.vertex.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float t = saturate(normalize(i.dir).y);
				return lerp(_HorizonColor, _ZenithColor, pow(t, 0.6));
			}
			ENDCG
		}
	}
}
