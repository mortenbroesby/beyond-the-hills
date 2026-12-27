Shader "Valley/GardenGuide" {
 Properties { [HideInInspector] _DepthTest("Depth test", Float)=8
 [HideInInspector] _Reservation("Clearing", Float)=0 }
 SubShader {
 Tags { "Queue"="Overlay" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 ZTest [_DepthTest] Offset -1,-1
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "Valley.cginc"
 float _Invalid, _Growing, _Reservation;
 float4 _Range;
 float _Radius;
 float4 frag(v2f_img i):SV_Target {
    float3 cream=float3(1,.97,.78);
    float2 inset=min(i.uv,1-i.uv)/max(fwidth(i.uv),.0001);
    float edge=min(inset.x,inset.y);
    if(_Reservation>.5)
        return float4(displayColor(cream),.38*(1-smoothstep(.65,1.65,edge)));
    if(_Range.x>0) {
        float2 tile=i.uv*_Range.xy;
        float2 lines=abs(frac(tile+.5)-.5)/max(fwidth(tile),.0001);
        float grid=1-smoothstep(.15,.85,min(lines.x,lines.y));
        float2 centre=floor(tile)+.5-_Range.zw;
        float inside=step(dot(centre,centre),_Radius*_Radius);
        float distanceFromDoor=length(tile-_Range.zw);
        float rim=abs(distanceFromDoor-_Radius)/max(fwidth(distanceFromDoor),.0001);
        float ring=1-smoothstep(.65,1.65,rim);
        return float4(displayColor(float3(.78,1,.54)),max(.92*ring,inside*(.045+.26*grid)));
    }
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
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "Valley.cginc"
 float _Invalid;
 float4 _Gate;
 float4 frag(v2f_img i):SV_Target {
    float3 tint=_Invalid>.5 ? float3(1,.42,.18) : float3(1,.83,.39);
    float3 key=float3(.12,.10,.045);
    // A brass chevron points inward from the active front edge, even behind the roof.
    float2 p=i.uv-.5;
    float along=dot(p,_Gate.xy);
    float across=abs(dot(p,float2(_Gate.y,-_Gate.x))-_Gate.z);
    float mark=max(abs(along-.355-across*.8)-.023,across-.105);
    if(mark<.014) return float4(displayColor(mark<0 ? tint : key),.98);
    return 0;
 }
 ENDCG
 }
 }
}
