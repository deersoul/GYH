Shader "GYH/Echo"
{
    SubShader
    {
        Tags {"Queue"="Transparent+8"}
        Pass
        {
            ZWrite Off Cull Off Blend SrcAlpha One
            // A folded skirt has many overlapping layers. Shade the silhouette once.
            Stencil { Ref 16 ReadMask 16 WriteMask 16 Comp NotEqual Pass Replace }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Strength;
            float4 vert(float4 p:POSITION):SV_POSITION{return UnityObjectToClipPos(p);}
            float4 frag():SV_Target{return float4(.54,.83,1,_Strength);}
            ENDCG
        }
    }
}