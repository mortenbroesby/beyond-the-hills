Shader "Valley/Unavailable" {
 Properties { _MainTex("Artwork",2D)="white"{} }
 SubShader {
 Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _Region;
 fixed4 frag(v2f_img i):SV_Target {
    fixed4 art=tex2D(_MainTex,_Region.xy+i.uv*_Region.zw);
    fixed grey=dot(art.rgb,fixed3(.2126,.7152,.0722));
    return fixed4(grey,grey,grey,art.a);
 }
 ENDCG
 }
 }
}
