Shader "Egg Game/Flowing Liquid" {
	Properties {
		[Header(Colors)] _ColorDark ("Dark", Color) = (0.35,0.03,0.02,1)
		_ColorMid ("Mid", Color) = (0.9,0.25,0.08,1)
		_ColorBright ("Bright", Color) = (1,0.62,0.15,1)
		_MidThreshold ("Dark -> Mid", Range(0, 1)) = 0.21
		_BrightThreshold ("Mid -> Bright", Range(0, 1)) = 0.62
		_Softness ("Edge Softness", Range(0.001, 0.5)) = 0.08
		_Emission ("Brightness", Range(0, 3)) = 1.1
		[Header(Veins)] _LineColor ("Vein Color (A = strength)", Color) = (1,0.5,0.2,0.7)
		_LineWidth ("Vein Width", Range(0.002, 0.15)) = 0.06
		[Header(Flow)] [NoScaleOffset] _NoiseTex ("Flow Noise (RGB)", 2D) = "gray" {}
		[ToggleUI] _WorldUV ("World Space UV", Float) = 1
		_WorldScale ("World: Tiles Per Meter", Range(0.02, 2)) = 0.3
		_Tiling ("Tiling XY", Vector) = (1,0.35,0,0)
		_FlowDir ("Flow Direction XY (UV)", Vector) = (0,-1,0,0)
		_Speed ("Speed", Range(0, 3)) = 0.35
		_DetailScale ("Detail Scale", Range(0.1, 4)) = 0.7
		_DetailSpeed ("Detail Speed (x Speed)", Range(0, 2)) = 0.45
		_Detail ("Detail Strength", Range(0, 1)) = 0.15
		_Distortion ("Distortion", Range(0, 1)) = 0.25
		[Header(Vertex Wave)] _WaveAmp ("Wave Amplitude", Range(0, 0.5)) = 0
		_WaveFreq ("Wave Frequency", Range(0, 10)) = 2
		[Header(Render)] [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
		[Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 0
		[Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 1
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Blend [_SrcBlend] [_DstBlend]
		ZWrite [_ZWrite]
		Cull [_Cull]

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"

			sampler2D _NoiseTex;
			fixed4 _ColorDark;
			fixed4 _ColorMid;
			fixed4 _ColorBright;
			float _MidThreshold;
			float _BrightThreshold;
			float _Softness;
			float _Emission;
			fixed4 _LineColor;
			float _WorldUV;
			float _WorldScale;
			float4 _Tiling;
			float4 _FlowDir;
			float _Speed;
			float _DetailScale;
			float _DetailSpeed;
			float _Detail;
			float _WaveAmp;
			float _WaveFreq;

			struct appdata {
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldPos : TEXCOORD1;
				UNITY_FOG_COORDS(2)
			};

			v2f vert(appdata v) {
				v2f o;
				float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
				if (_WaveAmp > 0.0001) {
					v.vertex.y += sin(_Time.y * _WaveFreq + wp.x * 0.8 + wp.z * 0.8) * _WaveAmp;
					wp = mul(unity_ObjectToWorld, v.vertex).xyz;
				}
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.worldPos = wp;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float2 baseUV = (_WorldUV > 0.5) ? (i.worldPos.xz * _WorldScale) : (i.uv * _Tiling.xy);
				float2 flow = _FlowDir.xy * (_Time.y * _Speed);
				float n1 = tex2D(_NoiseTex, baseUV + flow).r;
				float n2 = tex2D(_NoiseTex, baseUV * _DetailScale - flow * _DetailSpeed).g;
				float v = saturate(lerp(n1, n2, _Detail));

				float soft = max(0.01, _Softness);
				float tMid = smoothstep(_MidThreshold - soft, _MidThreshold + soft, v);
				float tBright = smoothstep(_BrightThreshold - soft, _BrightThreshold + soft, v);
				fixed3 col = lerp(_ColorDark.rgb, _ColorMid.rgb, tMid);
				col = lerp(col, _ColorBright.rgb, tBright);
				col *= max(0.2, _Emission);

				fixed4 outCol = fixed4(col, _ColorDark.a);
				UNITY_APPLY_FOG(i.fogCoord, outCol);
				return outCol;
			}
			ENDCG
		}
	}
}
