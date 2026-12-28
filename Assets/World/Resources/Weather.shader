Shader "Valley/Weather" {
 Properties {
    _MainTex("Discovered land",2D)="black"{}
    _DiscoveryMask("Discovery stencil mask",Int)=2
 }
 SubShader {
 Tags { "Queue"="Transparent" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 // Snow respects discovery bit 1. Rain fades through the mist.
 Stencil { Ref 0 ReadMask [_DiscoveryMask] Comp Equal }
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float _Snow;
 sampler2D _MainTex;
 float4 _Origin,_MainTex_TexelSize;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=(v.vertex.xz*float2(1,-1)-_Origin.xy)*_MainTex_TexelSize.xy+.5;
    return o;
 }
 float fall(float2 p,float scale,float speed) {
    p*=scale;
    p.y+=_Clock*speed;
    p.x-=p.y*lerp(.19,.07,_Snow);
    float2 cell=floor(p);
    float seed=hash2(cell);
    float2 d=frac(p)-.22-.56*float2(seed,hash2(cell+17));
    d.x+=_Snow*.12*sin(_Clock*1.7+seed*28);
    return (1-smoothstep(.018,.049,length(d*lerp(float2(2.4,.22),float2(1,1),_Snow))))*(.37+.63*seed);
 }
 float4 frag(v2f i):SV_Target {
    float2 p=i.pos.xy/min(_ScreenParams.x,_ScreenParams.y);
    #if UNITY_UV_STARTS_AT_TOP
    p.y=-p.y;
    #endif
    p.x+=_Climate.x*_Snow*(.12*sin(.7*_Clock+p.y*2)+.18*p.y);
    float a=fall(p,9,lerp(11,1.3,_Snow))+.55*fall(p,15,lerp(14,1.7,_Snow));
    if(_Snow<.5) {
        float depth=(tex2D(_MainTex,i.uv).r-.5)*20;
        a*=smoothstep(-3.5,2.9,depth);
    }
    return float4(displayColor(float3(.87,.94,1)),a*lerp(.41,.92,_Snow));
 }
 ENDCG
 }
 }
}
