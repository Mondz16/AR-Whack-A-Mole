Shader "Custom/MoleMaskShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _MaskHeight ("Mask Height", Range(-1, 1)) = 0
        _MaskSoftness ("Mask Softness", Range(0, 0.5)) = 0.1
        _MaskDirection ("Mask Direction (Object Space)", Vector) = (0, 1, 0, 0)
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 objPos : TEXCOORD1;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _MaskHeight;
            float _MaskSoftness;
            float4 _MaskDirection;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.objPos = v.vertex.xyz; // object-space position
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                // Object-space directional plane mask; stable in AR regardless of world origin
                float3 dirOS = normalize(_MaskDirection.xyz);
                float maskValue = dot(i.objPos, dirOS) - _MaskHeight;

                float mask = smoothstep(-_MaskSoftness, _MaskSoftness, maskValue);

                col.a *= mask;

                clip(col.a - 0.001);
                
                return col;
            }
            ENDCG
        }
    }
    
    Fallback "Standard"
}