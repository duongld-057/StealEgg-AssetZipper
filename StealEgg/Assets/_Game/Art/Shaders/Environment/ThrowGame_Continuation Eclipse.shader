Shader "ThrowGame/Continuation Eclipse" {
	Properties {
	}
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Background" }
		Cull Off ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
			v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }
			fixed4 frag(v2f i) : SV_Target {
				float d = length(i.uv - 0.5);
				float ring = smoothstep(0.45, 0.36, d) * smoothstep(0.28, 0.34, d);
				fixed3 col = lerp(fixed3(0.03, 0.02, 0.08), fixed3(0.95, 0.55, 0.15), ring);
				return fixed4(col, 1.0);
			}
			ENDCG
		}
	}
}
