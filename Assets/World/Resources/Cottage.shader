Shader "Valley/Cottage" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float3 dye:COLOR; float3 normal:TEXCOORD0; float3 p:TEXCOORD1; };
 float _Arrange;
 float4 _Feet, _Goal, _Pieces[9], _Preview;
 float _Count, _Allowed, _Station, _Hearth;
 float4 _HalfSize;
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color.rgb;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.p=v.vertex.xyz;
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 p=i.p, n=normalize(i.normal);
    float2 uv=float2(p.x,abs(n.y)>.6?p.z:p.y);
    float wave=valleyNoise(uv*float2(2,9));
    float streak=valleyNoise(uv*float2(4,77)+wave*2);
    float3 c=i.dye*(.82+.24*dot(n,normalize(float3(-.25,1,-.38)))+.11*(streak-.5)+.095*(wave-.5));
    // Wall lights and six panes of sky.
    if(abs(n.y)<.5) {
        float2 delta=p.xy-float2(1.43,1.39);
        c+=float3(.37,.2,.05)*exp(-dot(delta,delta)*3.9);
        if(i.dye.r>.98 && i.dye.b<.64 && p.z<-.21) c+=float3(.25,.22,.11);
        if(i.dye.b>.84 && i.dye.r<.8) c=lerp(float3(.61,.8,.71),float3(1,.96,.8),saturate((p.y-.85)*1.25));
    }
    #ifdef FLOOR
    if(p.y>=-.001 && n.y>.8 && all(abs(p.xz)<_HalfSize.xy)) {
        float2 f=p.xz;
        c*=.81+.19*smoothstep(0,.52,min(_HalfSize.x-abs(f.x),_HalfSize.y-abs(f.y)));
        float2 glow=f-float2(_HalfSize.x-.15,0);
        c+=_Hearth*float3(.28,.11,.025)*exp(-dot(glow,glow)*.72);
        float2 pane=float2(f.x+.32*f.y+.45,f.y-.64);
        float2 beam=1-smoothstep(float2(.64,.42),float2(.75,.53),abs(pane));
        beam*=smoothstep(.0,.068,abs(float2(abs(pane.x)-.24,pane.y)));
        c+=beam.x*beam.y*float3(.19,.15,.07);
        float2 a=f-_Feet.xz;
        c*=1-.42*exp(-dot(a,a)*9);
        float2 tile=round(f*2)*.5;
        bool locked=length(tile-_Feet.xz)<.1 || length(tile-float2(0,.25-_HalfSize.y))<.1;
        if(_Station>.5) {
            float2 d=f-float2(0,_HalfSize.y-1);
            c*=1-.47*exp(-dot(d*float2(1.22,1.75),d*float2(1.22,1.75)));
            locked=locked || all(abs(tile-float2(0,_HalfSize.y-1))<float2(.75,.5));
        }
        for(int k=0;k<9;k++) {
            if(k>=_Count) break;
            float4 piece=_Pieces[k];
            float2 d=(f-piece.xy)/piece.zw;
            c*=1-.38*exp(-dot(d,d)*1.3);
            locked=locked || all(abs(tile-piece.xy)<piece.zw);
        }
        if(_Arrange>.5) {
            float2 local=abs(f-tile);
            float edge=max(local.x,local.y);
            float3 tone=locked?float3(.42,.12,.04):float3(.84,1,.71);
            bool preview=all(abs(tile-_Preview.xy)<_Preview.zw);
            if(preview) tone=_Allowed>.5 ? float3(.4,1,.31) : float3(1,.17,.05);
            c=lerp(c,tone,(preview ? .52 : .09)+.42*smoothstep(.22,.248,edge));
        } else if(abs(length(f-_Goal.xz)-.16)<.024) c=float3(1,.92,.6);
    }
    #endif
    #ifdef EQUIPMENT
    if(_Arrange>.5) {
        float edge=max(abs(p.x)/.75,abs(p.z)/.5);
        c=lerp(c,float3(.84,.15,.035),p.y<.05 && edge>.88 ? .93 : .22);
    }
    #endif
    return float4(displayColor(saturate(c)),1);
 }
 #pragma multi_compile_local __ FLOOR EQUIPMENT
 ENDCG
 }
 }
}
