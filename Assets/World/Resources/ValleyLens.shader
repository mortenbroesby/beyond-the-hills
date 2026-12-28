Shader "Valley/Lens" {
 Properties { _MainTex("Valley",2D)="black"{} }
 SubShader {
 Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize, _Optics;
 float4 frag(v2f_img i):SV_Target {
    float2 p=i.uv;
    float4 pixel=tex2D(_MainTex,p);
    float2 d=abs(_MainTex_TexelSize.xy)*1.48;
    float3 soft=.25*(tex2D(_MainTex,p+d).rgb+tex2D(_MainTex,p-d).rgb+
        tex2D(_MainTex,p+float2(d.x,-d.y)).rgb+tex2D(_MainTex,p+float2(-d.x,d.y)).rgb);
    float edge=smoothstep(.22,.52,abs(p.y-.52));
    float brightness=dot(pixel.rgb,float3(.3,.6,.1));
    float preserve=smoothstep(.001,.036,brightness);
    float3 c=lerp(pixel.rgb,soft,.55*_Optics.y*edge*preserve);
    float3 halo=max(0,soft-lerp(.68,.29,_Optics.w));
    c+=halo*float3(.35,.29,.19)*_Optics.x*preserve;
    return float4(c*(1+.28*_Optics.z),pixel.a);
 }
 ENDCG
 }
 }
}
