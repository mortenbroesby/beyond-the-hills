Shader "Valley/Planted" {
 Properties { _Survey("Discovery",2D)="white"{} }
 SubShader {
 Tags { "Queue"="AlphaTest" }
 Cull Off
 CGINCLUDE
 #include "Valley.cginc"
 sampler2D _Survey;
 float4 _Survey_TexelSize, _Origin, _Sun;
 float _Breeze;
 // Move the plant and its projected shadow together. The bulb and cut stem
 // height remain fixed. Broad fronts cross clump boundaries in world space.
 float3 bentPlant(float4 vertex) {
    float3 world=mul(unity_ObjectToWorld,vertex).xyz;
    float h=max(0,world.y-unity_ObjectToWorld._m13-.145);
    float wave=dot(world.xz,float2(1.48,.86));
    float gust=sin(wave-_Clock*2.15);
    float ripple=sin(wave*2.76+world.z*1.72-_Clock*3.79);
    float sway=(.24+.54*gust+.22*ripple)*h*h*_Breeze;
    world.xz+=sway*float2(.33,.145);
    world.y-=.036*abs(sway);
    return world;
 }
 ENDCG
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 struct Output {
    float4 position:SV_POSITION;
    float3 dye:COLOR;
    float3 world:TEXCOORD0;
    float3 offset:TEXCOORD1;
    float2 root:TEXCOORD2;
    float2 light:TEXCOORD3;
 };
 Output vert(appdata_full v) {
    Output o;
    float3 p=bentPlant(v.vertex);
    o.position=UnityWorldToClipPos(p);
    o.world=p;
    o.offset=mul((float3x3)UNITY_MATRIX_V,p-_Resident.xyz);
    float2 root=float2(unity_ObjectToWorld._m03,-unity_ObjectToWorld._m23);
    o.root=(root-_Origin.xy)*_Survey_TexelSize.xy+.5;
    float sun=dot(UnityObjectToWorldNormal(v.normal),sunBearing(float3(-.72,1,-.28)));
    o.light=float2(sun,v.vertex.y);
    o.dye=v.color.rgb;
    return o;
 }
 float4 frag(Output i):SV_Target {
    openView(i.position.xy,i.offset,0,0);
    float survey=tex2D(_Survey,i.root).r;
    clip(survey-.5);
    float2 p=i.world.xz*float2(1,-1);
    float height=i.light.y;
    float top=smoothstep(.03,.46,height);
    // Light transmitted through a leaf keeps its reverse side readable.
    float sun=i.light.x;
    float transmission=.20*abs(sun)+.12*sun;
    float3 c=i.dye*(.69+.24*top+transmission);
    c*=lerp(float3(.82,.77,.65),float3(1,.99,.95),smoothstep(.0,.16,height));
    c=daylight(c);
    if(_LightBounds.w>.5) c=outsideLight(c,p,valleyField(p),.21*(1-top),.5+.5*sun,height);
    float mist=1-smoothstep(.5,.69,survey);
    c=lerp(c,daylight(float3(.53,.69,.68)),mist*(.94-.49*saturate(height*.4)));
    return float4(displayColor(c),1);
 }
 ENDCG
 }
 Pass {
 ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Stencil { Ref 1 ReadMask 1 WriteMask 1 Comp NotEqual Pass Replace }
 CGPROGRAM
 #pragma vertex project
 #pragma fragment shade
 float4 project(appdata_full v):SV_POSITION {
    float3 world=bentPlant(v.vertex);
    float ground=unity_ObjectToWorld._m13;
    world.xz+=lerp(float2(.72,.28),_SkyArc.xy,_Passes.y)*(world.y-ground)*_Sun.y*1.65;
    world.y=ground+.014;
    return UnityWorldToClipPos(world);
 }
 float4 shade():SV_Target { return float4(displayColor(float3(.1,.15,.13)),_Sun.z); }
 ENDCG
 }
 }
}
