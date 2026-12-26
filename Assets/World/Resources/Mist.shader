Shader "Valley/Mist" {
 Properties { _MainTex("Discovered land",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Geometry+20" }
 Cull Off ZTest Always ZWrite Off
 Pass {
 // Bit 0 prevents the solid shadow pass from tinting black ground.
 // Bit 1 masks weather independently of shadows on explored land.
 Stencil { Ref 3 WriteMask 3 Comp Always Pass Replace }
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Origin;
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 struct v2f { float4 pos:SV_POSITION; float2 survey:TEXCOORD0; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    float2 land=v.vertex.xz*float2(1,-1);
    o.survey=(land-_Origin.xy)*_MainTex_TexelSize.xy+.5;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    clip(.5-tex2D(_MainTex,i.survey).r);
    return float4(0,0,0,1);
 }
 ENDCG
 }
 }
}
