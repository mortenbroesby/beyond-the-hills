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
 float4 _Feet, _Chest, _BedA, _BedB, _Goal;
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
    if(p.y>=-.001 && n.y>.8 && max(abs(p.x),abs(p.z))<2.25) {
        float2 f=p.xz;
        c*=.81+.19*smoothstep(0,.52,2.25-max(abs(f.x),abs(f.y)));
        float2 pane=float2(f.x+.32*f.y+.45,f.y-.64);
        float2 beam=1-smoothstep(float2(.64,.42),float2(.75,.53),abs(pane));
        beam*=smoothstep(.0,.068,abs(float2(abs(pane.x)-.24,pane.y)));
        c+=beam.x*beam.y*float3(.19,.15,.07);
        float2 a=f-_Feet.xz,b=f-_Chest.xz;
        float2 d=(f-_BedA.xz)*float2(1,.7),e=(f-_BedB.xz)*float2(1,.7);
        c*=1-.42*exp(-dot(a,a)*9)-.38*exp(-dot(b,b)*7)-.38*exp(-min(dot(d,d),dot(e,e))*5);
        float2 local=abs(frac(f/1.5+.5)-.5)*1.5;
        float edge=max(local.x,local.y);
        if(_Arrange>.5) {
            float2 tile=round(f/1.5);
            bool locked=length(tile-_Feet.xz/1.5)<.2 || length(tile-float2(0,-1))<.2 ||
                length(tile-_Chest.xz/1.5)<.2 || length(tile-_BedA.xz/1.5)<.2 || length(tile-_BedB.xz/1.5)<.2;
            float3 tone=locked?float3(.36,.14,.08):float3(.81,1,.65);
            c=lerp(c,tone,.14+.72*smoothstep(.71,.74,edge));
            if(!locked && min(local.x,local.y)<.018 && edge<.118) c=tone;
        } else if(abs(length(f-_Goal.xz)-.26)<.024) c=float3(1,.92,.6);
    }
    #endif
    return float4(displayColor(saturate(c)),1);
 }
 #pragma multi_compile_local __ FLOOR
 ENDCG
 }
 }
}
