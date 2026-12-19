Shader "Valley/GardenGuide" {
 SubShader {
 Tags { "Queue"="Overlay" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "Valley.cginc"
 float _Invalid;
 float _Marker;
 float4 frag(v2f_img i):SV_Target {
    float3 pine=float3(.075,.22,.16), cream=float3(1,.97,.78), gold=float3(1,.76,.22);
    if(_Marker>.5){
        float2 p=abs(i.uv*2-1);
        float diamond=p.x+p.y*.82;
        float3 c=diamond>.82 ? pine : diamond>.65 ? cream : diamond>.29 ? gold : pine;
        return float4(displayColor(c),1-smoothstep(.94,1,diamond));
    }
    float2 inset=min(i.uv,1-i.uv)/max(fwidth(i.uv),.0001);
    float edge=min(inset.x,inset.y);
    float3 tint=_Invalid>.5 ? float3(1,.43,.23) : cream;
    float alpha=(_Invalid>.5 ? .52 : .32)*(1-smoothstep(.35,1.35,edge));
    return float4(displayColor(tint),alpha);
 }
 ENDCG
 }
 }
}
