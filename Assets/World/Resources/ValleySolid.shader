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
 float4 _Origin;
 sampler2D _Survey;
 float4 _Survey_TexelSize;
 float _Lamps, _Hall;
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
    o.root=(base*float2(1,-1)-_Origin.xy)*_Survey_TexelSize.xy+.5;
    return o;
 }
 float4 frag(Output i):SV_Target {
    openView(i.position.xy,i.offset,i.bed,_Hall);
    float3 n=normalize(i.normal);
    float3 p=i.localPos;
    float2 grain=float2(p.x+p.z,p.y);
    float sun=dot(n,normalize(float3(-.72,1,-.28)));
    float light=.75+.34*sun;
    // Ambient shade under the projecting boards of the gable and eaves.
    float roof=2.65-.68*abs(p.x)-p.y;
    float wall=step(i.dye.g,i.dye.r)*step(.02,roof);
    light*=1-.29*wall*(1-smoothstep(0,.35,roof));
    // Long fibres in the boards, short streaks across the roof.
    float2 uv=lerp(grain*float2(53,5),p.zx*float2(42,5),saturate(n.y));
    float weather=valleyNoise(uv)*.21+valleyNoise(grain*12)*.14;
    float detail=1-smoothstep(.35,2,length(fwidth(uv)));
    float3 c=i.dye.rgb*light*(1+(weather-.175)*detail);
    c*=.81+.19*smoothstep(0,.35,p.y);
    if(_Canopy>.5) c=seasonalLeaves(c,_Canopy,smoothstep(-.05,.72,n.y));
    c=daylight(c);
    if(i.dye.a<.1) {
        float reflection=smoothstep(.15,.83,frac(p.y*3.4+.21*grain.x));
        float3 pane=lerp(float3(.17,.24,.25),float3(.56,.64,.59),reflection);
        c=lerp(daylight(pane),float3(1,.77,.37),.24+.76*_Lamps);
    }
    else if(i.dye.a<.3) c=i.dye.rgb;
    float survey=tex2D(_Survey,i.root).r;
    clip(survey-.5);
    float mist=1-smoothstep(.5,.69,survey);
    c=lerp(c,daylight(float3(.53,.69,.68)),mist*(.94-.49*saturate(p.y*.4)));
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
 float4 _Origin;
 float4 _Sun;
 float _PivotHeight;
 float4 project(appdata_base v):SV_POSITION {
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    float ground=unity_ObjectToWorld._m13-_PivotHeight;
    world.xz+=float2(.72,.28)*(world.y-ground)*_Sun.y*1.65;
    world.y=ground+.014;
    return UnityWorldToClipPos(world);
 }
 float4 shade():SV_Target { return float4(displayColor(float3(.10,.15,.13)),_Sun.z); }
 ENDCG
 }
 }
}
