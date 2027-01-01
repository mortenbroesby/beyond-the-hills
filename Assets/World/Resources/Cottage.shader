Shader "Valley/Cottage" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float3 dye:COLOR; float3 normal:TEXCOORD0; float3 p:TEXCOORD1; };
 float _Arrange, _Hall, _Embers;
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
    // Only the fireplace wall receives this local light.
    #if !defined(FLOOR) && !defined(EQUIPMENT)
    if(_Embers>0) {
        float3 offset=(p-float3(0,.41,-.43))*float3(1.35,1.64,1);
        c+=_Embers*float3(.62,.226,.031)*exp(-dot(offset,offset)*1.58);
    }
    #endif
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
        if(_Hall>.5) {
            // Follow the quarter-unit boards. Soften the bevel and grain as the camera pulls back.
            float board=(f.y+_HalfSize.y)*4;
            float closeUp=1-smoothstep(.08,.32,fwidth(board));
            float edge=frac(board);
            float fibre=sin(39*board+12*wave+2*streak);
            float grain=(streak-.5)*.24+fibre*.035;
            float bevel=.15*(1-smoothstep(.025,.12,edge))-.21*smoothstep(.89,.99,edge);
            if(p.y<.001) c*=1+closeUp*(grain+bevel);
            // A flush woven aisle leaves storage, routing and tile highlights intact.
            float2 rug=abs(f+float2(0,.52));
            float rim=min(.78-rug.x,1.58-rug.y);
            float2 stitch=float2(abs(f.x),abs(frac((f.y+.52)*1.62)-.5)*.62);
            float diamond=abs(stitch.x+stitch.y-.31);
            float piping=1-smoothstep(.012,.036,min(abs(rim-.11),abs(rim-.18)));
            float motif=(1-smoothstep(.018,.049,diamond))*smoothstep(.15,.24,rim);
            float3 wool=lerp(float3(.49,.105,.068),float3(.97,.73,.36),max(piping,motif));
            c=lerp(c,wool*(.83+.24*streak),smoothstep(-.012,.012,rim));
            float2 bay=float2(f.x+.37*f.y, f.y+.22*f.x);
            float2 shaft=abs(float2(abs(bay.x)-2.03,bay.y-1.42));
            float sun=(1-smoothstep(.42,.60,shaft.x))*(1-smoothstep(.94,1.32,shaft.y));
            sun*=smoothstep(.0,.09,min(shaft.x,shaft.y));
            if(_Hall>1.5) c*=lerp(float3(.81,.75,.73),float3(.58,.65,.78),smoothstep(-.012,.012,rim));
            else c+=float3(.26,.17,.061)*sun;
            float2 oven=f-float2(_HalfSize.x-.34,0);
            c*=.77+.22*smoothstep(.1,1.6,min(_HalfSize.x-rug.x,_HalfSize.y-abs(f.y)));
            c+=_Embers*float3(.54,.21,.036)*exp(-dot(oven,oven)*.79);
        }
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
