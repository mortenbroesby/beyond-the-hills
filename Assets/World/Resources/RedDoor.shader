Shader "Valley/RedDoor" {
 Properties { _MainTex ("Room", 2D) = "white" {} }
 SubShader {
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _View, _Foot;
 float glow(float2 offset) { return exp2(-dot(offset,offset)); }
 float4 frag(v2f_img i):SV_Target {
    float2 p=_View.xy+float2(i.uv.x,1-i.uv.y)*_View.zw;
    float3 c=tex2D(_MainTex,float2(p.x,1-p.y)).rgb;
    float t=_Foot.z;
    float fire=glow((p-float2(.932,.385))*float2(12,6));
    float lamp=glow((p-float2(.16,.134))*float2(19,10));
    c+=float3(1,.52,.13)*(.09+.048*sin(t*5)+.028*sin(t*9))*(fire+lamp);
    float2 d=p-_Foot.xy;
    c*=1-.56*glow(d*float2(24,60))-.24*glow((d-float2(.026,.013))*float2(14,32));
    if(_Foot.w>0) {
        float2 q=p-(_Foot.w<1.5 ? float2(.275,.22) : float2(.763,.31));
        float2 cell=(q+float2(0,.038*t))*float2(48,27);
        float seed=frac(sin(dot(floor(cell),float2(41,17)))*791.33);
        float star=glow((frac(cell)-.5)*12)*max(0,sin(seed*20+t*2));
        c+=(_Foot.w<1.5 ? float3(.19,.8,1) : float3(.72,1,.28))*glow(q*float2(9,4))*(.2+star*3);
    }
    return float4(c,1);
 }
 ENDCG
 }
 }
}
