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
 float4 frag(v2f_img i):SV_Target {
    float3 cream=float3(1,.97,.78);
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
