Shader "Valley/GardenGuide" {
 SubShader {
 Tags { "Queue"="Overlay" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "Valley.cginc"
 float _Invalid, _Growing;
 float4 frag(v2f_img i):SV_Target {
    float3 cream=float3(1,.97,.78);
    float2 inset=min(i.uv,1-i.uv)/max(fwidth(i.uv),.0001);
    float edge=min(inset.x,inset.y);
    // An ivory rim on a dark keyline survives both grass and pale paths.
    // Broken red edges distinguish a blocked target without relying on hue.
    float2 uv=min(i.uv,1-i.uv);
    float corner=1-smoothstep(.16,.23,max(uv.x,uv.y));
    float width=1.65+corner*1.65;
    float stroke=1-smoothstep(width-.65,width+.35,edge);
    float outline=1-smoothstep(width+.35,width+1.35,edge);
    float3 tint=_Invalid>.5 ? float3(1,.42,.18) : lerp(cream,float3(1,.74,.24),corner);
    if(_Growing>.5) tint=float3(.71,1,.4);
    float hatch=step(.5,frac(6*(i.uv.x+i.uv.y)));
    float alpha=_Invalid>.5 ? .11+.13*hatch : .10;
    if(_Invalid>.5) stroke*=lerp(.22,1,max(hatch,corner));
    float3 key=float3(.12,.10,.045);
    return float4(displayColor(lerp(tint,key,outline*(1-stroke))),lerp(alpha,.95,outline));
 }
 ENDCG
 }
 }
}
