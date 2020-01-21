Shader "VRModel/TriangleShader"
{
	Properties
	{
		_Color("Color", Color) = (1, 1, 1, 1)
		_Pos0 ("Position 0", Vector) = (0, 0.07, 0, 0)
		_Pos1 ("Position 1", Vector) = (0.075, -0.03, 0, 0)
		_Pos2 ("Position 2", Vector) = (-0.075, -0.03, 0, 0)
	}
	SubShader
	{
		Tags {"RenderType"="Transparent"}
		Blend SrcAlpha OneMinusSrcAlpha
		LOD 100

		// Back
		Pass
		{
			ZWrite Off

			Cull Front
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				uint index : SV_VertexID;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f
			{
				float4 vertex : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				// UNITY_VERTEX_OUTPUT_STEREO
			};

			UNITY_INSTANCING_BUFFER_START(Props)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Pos0)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Pos1)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Pos2)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
			UNITY_INSTANCING_BUFFER_END(Props)

			v2f vert (appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);

				// UNITY_INITIALIZE_OUTPUT(v2f, o); //Insert
				// UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); //Insert

				if(v.index == 0) o.vertex = UNITY_ACCESS_INSTANCED_PROP(Props, _Pos0);
				else if (v.index == 1) o.vertex = UNITY_ACCESS_INSTANCED_PROP(Props, _Pos1);
				else if (v.index == 2) o.vertex = UNITY_ACCESS_INSTANCED_PROP(Props, _Pos2);
				else o.vertex = float4(0,0,0,0);

				o.vertex = UnityWorldToClipPos(o.vertex) + float4(0.01,0.01,0.01,0); // Add a minor displacement to prevent Z-Fighting

				return o;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);

				fixed4 col = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
				col *= 0.8f;
				return col;
			}
			ENDCG
		}


		// Front
		Pass
		{
			ZWrite On

			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				uint index : SV_VertexID;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f
			{
				float4 vertex : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				// UNITY_VERTEX_OUTPUT_STEREO
			};

			UNITY_INSTANCING_BUFFER_START(Props)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Pos0)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Pos1)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Pos2)
				UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
			UNITY_INSTANCING_BUFFER_END(Props)

			v2f vert (appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);

				// UNITY_INITIALIZE_OUTPUT(v2f, o); //Insert
				// UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); //Insert

				if(v.index == 0) o.vertex = UNITY_ACCESS_INSTANCED_PROP(Props, _Pos0);
				else if (v.index == 1) o.vertex = UNITY_ACCESS_INSTANCED_PROP(Props, _Pos1);
				else if (v.index == 2) o.vertex = UNITY_ACCESS_INSTANCED_PROP(Props, _Pos2);
				else o.vertex = float4(0,0,0,0);

				o.vertex = UnityWorldToClipPos(o.vertex);

				return o;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);

				fixed4 col = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
				return col;
			}
			ENDCG
		}

	}
}
