Shader "Valley/GardenGuide" {
 SubShader {
 Tags { "Queue"="Overlay" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "Valley.cginc"
 float4 _Cell;
 float _Marker;
 float4 frag(v2f_img i):SV_Target {
    float3 pine=float3(.075,.22,.16), cream=float3(1,.97,.78), gold=float3(1,.76,.22);
    if(_Marker>.5){
        float2 p=abs(i.uv*2-1);
        float diamond=p.x+p.y*.82;
        float3 c=diamond>.82 ? pine : diamond>.65 ? cream : diamond>.29 ? gold : pine;
        return float4(displayColor(c),1-smoothstep(.94,1,diamond));
    }
    float2 d=abs(i.uv-_Cell.xy-.5);
    float2 pixels=max(fwidth(i.uv),.0001);
    float2 inside=(.5-d)/pixels;
    float edge=min(inside.x,inside.y);
    float2 grid=(.5-abs(frac(i.uv)-.5))/pixels;
    float spacing=min(grid.x,grid.y);
    float2 rim=min(i.uv,_Cell.zz-i.uv)/pixels;
    if(abs(_Cell.w)>.5){
        float border=min(rim.x,rim.y);
        float3 tint=_Cell.w>0 ? float3(.78,1,.62) : float3(1,.34,.19);
        float opacity=border<2 ? .98 : spacing<.65 ? .24 : .066;
        return float4(displayColor(tint),opacity);
    }
    float alpha=lerp(.55,.14,smoothstep(.08,.35,max(pixels.x,pixels.y)));
    float4 cell=float4(cream,alpha*(1-smoothstep(.25,1.05,spacing)));
    if(min(rim.x,rim.y)<1.55) cell=float4(cream,.85);
    if(edge>=-1.6) cell=edge<-.35 ? float4(pine,.88) : edge<1.6 ? float4(cream,1) : float4(gold,.32);
    return float4(displayColor(cell.rgb),cell.a);
 }
 ENDCG
 }
 }
}
