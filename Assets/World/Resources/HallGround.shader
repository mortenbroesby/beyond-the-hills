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
 float _Shade;
 float4 _MainTex_TexelSize, _Across, _Along;
 fixed4 frag(v2f_img i):SV_Target {
    float2 d=_MainTex_TexelSize.xy*.86;
    float3 c=tex2D(_MainTex,i.uv).rgb*.32;
    c+=.17*(tex2D(_MainTex,i.uv+d).rgb+tex2D(_MainTex,i.uv-d).rgb+
             tex2D(_MainTex,i.uv+float2(d.x,-d.y)).rgb+tex2D(_MainTex,i.uv+float2(-d.x,d.y)).rgb);
    float2 p=i.uv-.5;
    float2 ground=_Across.zw+2*(p.x*_Across.xy+p.y*_Along.xy);
    float2 gap=max(0,abs(ground)-_Along.zw-.12);
    c*=.43+.57*smoothstep(0,.76,length(gap));
    c=lerp(c,c*float3(.18,.24,.31)+float3(.01,.02,.04),_Shade);
    float fade=smoothstep(.04,.33,dot(p,p));
    return float4(lerp(c*.88,float3(.016,.039,.043),.06+.58*fade),1);
 }
 ENDCG
 }
 }
}
