Shader "Valley/Solid" {
 Properties { _Survey("Discovery",2D)="white"{} }
 SubShader {
 Tags { "Queue"="AlphaTest" }
 Cull Off
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _Survey;
 float4 _Survey_TexelSize;
 float _Lamps, _Hall;
 float4 _Resident, _FieldSpot;
 struct Output {
    float4 position:SV_POSITION;
    float4 dye:COLOR;
    float3 localPos:TEXCOORD0;
    float3 normal:TEXCOORD1;
    float2 root:TEXCOORD2;
    float3 offset:TEXCOORD3;
    float3 bed:TEXCOORD4;
 };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.localPos=v.vertex.xyz;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.offset=mul((float3x3)UNITY_MATRIX_V,world-_Resident.xyz);
    o.bed=mul((float3x3)UNITY_MATRIX_V,world-_FieldSpot.xyz);
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.dye=v.color;
    float2 base=mul(unity_ObjectToWorld,float4(0,0,0,1)).xz;
    o.root=base*float2(1,-1)*_Survey_TexelSize.xy+.5;
    return o;
 }
 float4 frag(Output i):SV_Target {
    // Only thin foreground surfaces. Shared screen samples keep overlapping
    // layers of shingles and branches from filling the opening back in.
    // Below the waist, compare the hall along the ground. A vertical depth
    // slice through the doorstep otherwise leaves a wedge under the boots.
    float pattern=frac(52.982*frac(dot(floor(i.position.xy),float2(.06711,.00584))));
    if(_Hall>.5 && _FieldSpot.w>.5 && i.bed.z-min(0,i.bed.y)*.70710678>.03) {
        float distanceToBed=length(i.bed.xy*float2(1,.9));
        clip(smoothstep(.43,.68,distanceToBed)-pattern);
    }
    float depth=i.offset.z-_Hall*min(0,i.offset.y)*.70710678;
    if(_Resident.w>.5 && depth>.12) {
        // Open a wider sight line below the waist so the boots have visible
        // ground on both sides. Fade back to the wall below the path.
        float2 aperture=i.offset.xy;
        float below=_Hall*smoothstep(0,.58,-aperture.y);
        aperture.y*=1-.39*below;
        aperture.x*=1.38-.47*below;
        float radius=length(aperture);
        clip(smoothstep(.57,.91,radius)-pattern);
    }
    float3 n=normalize(i.normal);
    float3 p=i.localPos;
    float2 grain=float2(p.x+p.z,p.y);
    float sun=dot(n,normalize(float3(-.72,1,-.28)));
    float light=.75+.34*sun;
    // Ambient shade under the projecting boards of the gable and eaves.
    float roof=2.49-.68*abs(p.x)-p.y;
    float wall=step(i.dye.g,i.dye.r)*step(.02,roof);
    light*=1-.29*wall*(1-smoothstep(0,.35,roof));
    // Long fibres in the boards, short streaks across the roof.
    float2 uv=lerp(grain*float2(53,5),p.zx*float2(42,5),saturate(n.y));
    float weather=valleyNoise(uv)*.15+valleyNoise(grain*12)*.11;
    float detail=1-smoothstep(.35,2,length(fwidth(uv)));
    float3 c=i.dye.rgb*light*(1+(weather-.13)*detail);
    c*=.81+.19*smoothstep(0,.35,p.y);
    if(i.dye.a<.1) c=lerp(c+.08,float3(1,.74,.36),_Lamps);
    float mist=1-smoothstep(.5,.69,tex2D(_Survey,i.root).r);
    c=lerp(c,float3(.53,.69,.68),mist*(.94-.49*saturate(p.y*.4)));
    return float4(displayColor(c),1);
 }
 ENDCG
 }
 // Project the same silhouette onto the ground at the pivot. Use a single
 // stencil bit so overlapping shingles and branches darken each pixel once.
 Pass {
 ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Stencil { Ref 1 ReadMask 1 WriteMask 1 Comp NotEqual Pass Replace }
 CGPROGRAM
 #pragma vertex project
 #pragma fragment shade
 #include "Valley.cginc"
 float4 _Sun;
 float4 project(appdata_base v):SV_POSITION {
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    float ground=unity_ObjectToWorld._m13;
    world.xz+=float2(.72,.28)*(world.y-ground)*_Sun.y*1.65;
    world.y=ground+.014;
    return UnityWorldToClipPos(world);
 }
 float4 shade():SV_Target { return float4(displayColor(float3(.10,.15,.13)),_Sun.z); }
 ENDCG
 }
 }
}
