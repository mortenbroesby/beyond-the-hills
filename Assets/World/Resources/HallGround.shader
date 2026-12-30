Shader "Valley/HallGround" {
 Properties { _MainTex("Surroundings",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Background" }
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 fixed4 frag(v2f_img i):SV_Target {
    float2 d=_MainTex_TexelSize.xy*1.35;
    float3 c=tex2D(_MainTex,i.uv).rgb*.32;
    c+=.17*(tex2D(_MainTex,i.uv+d).rgb+tex2D(_MainTex,i.uv-d).rgb+
             tex2D(_MainTex,i.uv+float2(d.x,-d.y)).rgb+tex2D(_MainTex,i.uv+float2(-d.x,d.y)).rgb);
    float2 p=i.uv-.5;
    float fade=smoothstep(.04,.33,dot(p,p));
    return float4(lerp(c*.78,float3(.016,.039,.043),.10+.64*fade),1);
 }
 ENDCG
 }
 }
}
