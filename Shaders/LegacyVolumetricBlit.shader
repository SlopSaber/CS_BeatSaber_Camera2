Shader "Camera2/Legacy World Preview" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
	}
	SubShader {
		ColorMask RGB

		CGINCLUDE
		#include "UnityCG.cginc"

		sampler2D _MainTex;
		half4 _MainTex_ST;
		struct PreviewVertex {
			float4 position : SV_POSITION;
			float2 uv : TEXCOORD0;
		};

		PreviewVertex vert(appdata_base input) {
			PreviewVertex output;
			output.position = UnityObjectToClipPos(input.vertex);
			output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
			return output;
		}

		fixed4 front(PreviewVertex input) : SV_Target {
			return tex2D(_MainTex, input.uv);
		}

		fixed4 back(PreviewVertex input) : SV_Target {
			return tex2D(_MainTex, float2(1.0 - input.uv.x, input.uv.y));
		}
		ENDCG

		Pass {
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment front
			ENDCG
		}
		Pass {
			Cull Front
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment back
			ENDCG
		}
	}
}
