Shader "Valley/Illustration" {
 Properties {
    [HideInInspector] _Survey("Discovery",2D)="white"{}
    _MainTex("Atlas",2D)="white"{}
    [HideInInspector] _DstBlend("Destination blend",Float)=0
    [HideInInspector] _Fade("Fade",Float)=0
 }
 SubShader {
 Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
 Cull Off Blend One [_DstBlend]
 Pass {
 CGPROGRAM
 #pragma multi_compile_local __ MILLWORK BAKEHOUSE
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex, _Survey;
 float4 _Survey_TexelSize;
 float4 _Rect, _Windows;
 float _Sway, _Tone, _Fade, _Lamps;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 root:TEXCOORD1; float3 world:TEXCOORD2; };
 v2f vert(appdata_base v) {
    v2f o;
    float phase=unity_ObjectToWorld._m03+unity_ObjectToWorld._m23;
    if(_Sway>0) {
        float gust=.62+.38*sin(phase*.31+_Clock*.57);
        float bend=gust*sin(phase*.72+_Clock*1.35)+.25*sin(phase*3+_Clock*2.7);
        v.vertex.x+=_Sway*v.texcoord.y*bend;
        v.vertex.y+=_Sway*.38*v.texcoord.y*(v.texcoord.x-.5)*bend;
    }
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.uv=v.texcoord.xy;
    float2 base=mul(unity_ObjectToWorld,float4(.5,.055,0,1)).xz;
    o.root=base*float2(1,-1)*_Survey_TexelSize.xy+.5;
    return o;
 }
 #if defined(MILLWORK)
 float _WheelTime, _CutTime;
 // Coordinates in the 537 x 470 Nordic sawmill crop, measured from top left.
 // Undo the tilt and foreshortening of the front rim before inverse rotation.
 float2 millUV(float2 p,out float rim) {
    float2 r=(p-float2(91,326))/float2(74,92);
    r.y-=.24*r.x;
    float d=length(r);
    float s,c;
    sincos(_WheelTime*(6.2831853/12),s,c);
    float2 q=float2(c*r.x+s*r.y,c*r.y-s*r.x);
    q.y+=.24*q.x;
    rim=(1-smoothstep(.94,.995,d))*smoothstep(.21,.28,d);
    float2 samplePoint=lerp(float2(91,326)+q*float2(74,92),p,step(1,d));

    // Repeat one wet bucket between the rims. Its sloping lip travels
    // downwards at the tangential speed of the wheel (48 pixels/sec).
    float paddle=smoothstep(1.015,1.08,d)*smoothstep(148,164,p.x)
        *(1-smoothstep(185,196,p.x))*smoothstep(270,298,p.y)*(1-smoothstep(350,384,p.y));
    float lip=(p.y+.39*(p.x-175)-310)/32;
    samplePoint.y+=32*(frac(lip-_WheelTime*1.5)-lip)*step(.001,paddle);
    rim=max(rim,paddle);

    // The reciprocating blade travels along the rail between the two posts.
    float rail=p.y+.435*(p.x-314);
    float blade=smoothstep(313,323,p.x)*(1-smoothstep(387,400,p.x))
        *smoothstep(269,274,rail)*(1-smoothstep(294,300,rail));
    rim=max(rim,blade);
    samplePoint+=float2(6,-2.61)*blade*sin(_CutTime*12.56637);
    return float2(samplePoint.x/537,1-samplePoint.y/470);
 }
 float3 millLight(float3 col,float2 p) {
    // Catch light on the falling water and scatter it in the tailrace.
    float stream=smoothstep(151,168,p.x)*(1-smoothstep(193,204,p.x))
        *smoothstep(273,342,p.y)*(1-smoothstep(437,451,p.y));
    float glint=sin(.19*p.y+sin(p.x*.57)*3-18.84956*_WheelTime);
    float foam=1-smoothstep(.15,1,length((p-float2(178,445))/float2(52,15)));
    return col+float3(.65,.91,1)*(.23*glint*stream+.25*foam*sin(.53*p.x+.8*p.y-12.56637*_WheelTime));
 }
 #endif
 float4 frag(v2f i):SV_Target {
    float4 sampleColor=tex2D(_MainTex,_Rect.xy+_Rect.zw*i.uv);
    clip(sampleColor.a-.46);
    if(_Canopy>.5)
        openView(i.pos.xy,mul((float3x3)UNITY_MATRIX_V,i.world-_Resident.xyz),
            mul((float3x3)UNITY_MATRIX_V,i.world-_FieldSpot.xyz),0);
    float3 c=palette(sampleColor.rgb);
    #if defined(MILLWORK)
    float2 p=float2(i.uv.x,1-i.uv.y)*float2(537,470);
    float rim;
    float2 uv=millUV(p,rim);
    // Keep the atlas mip stable at the bucket seam.
    float2 baseUV=_Rect.xy+_Rect.zw*i.uv;
    float3 moving=palette(tex2Dgrad(_MainTex,_Rect.xy+_Rect.zw*uv,ddx(baseUV),ddy(baseUV)).rgb);
    c=millLight(lerp(c,moving,rim),p);
    #elif defined(BAKEHOUSE)
    float2 oven=(i.uv-float2(.762,.345))*float2(6,7);
    float heat=.78+.12*sin(7*_Clock)+.10*sin(12*_Clock+oven.x*4);
    float glow=1-smoothstep(.15,1,length(oven));
    c+=float3(.45,.19,.035)*glow*heat*(.72+_Lamps);
    #endif
    // Keep pale birch trunks neutral while crowns vary between warm leaf
    // green and cooler blue spruce. Colour stays fixed as branches sway.
    float foliage=saturate((c.g-c.b)*4);
    c+=_Tone*foliage*float3(.27,.088,-.12);
    c*=1-.09*(1-smoothstep(.04,.31,i.uv.y));
    if(_Windows.x>0 && _Lamps>0) {
        float2 wall=_Windows.xy;
        float2 gable=_Windows.zw;
        float r=min(length((i.uv-wall)*float2(1,.74)),length((i.uv-gable)*float2(1,.74)));
        float warmth=smoothstep(.22,.54,c.r-c.b);
        c+=_Lamps*float3(.73,.5,.13)*((1-smoothstep(.025,.055,r))*warmth+.25*(1-smoothstep(.02,.15,r)));
    }
    // Carry a little ground mist up the silhouette, anchored at the trunk.
    float veil=1-smoothstep(.5,.69,tex2D(_Survey,i.root).r);
    c=lerp(c,float3(.53,.69,.68),veil*(.94-.49*i.uv.y));
    return float4(displayColor(c),1)*(1-_Fade);
 }
 ENDCG
 }
 }
}
