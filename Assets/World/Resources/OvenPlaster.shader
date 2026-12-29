Shader "Valley/OvenPlaster" {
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
 float4 _Origin, _BuildPlane;
 sampler2D _Survey;
 float4 _Survey_TexelSize;
 float _Hall, _Baking;
 struct Output {
    float4 position:SV_POSITION;
    float4 dye:COLOR;
    float3 localPos:TEXCOORD0;
    float3 normal:TEXCOORD1;
    float2 root:TEXCOORD2;
    float3 offset:TEXCOORD3;
    float3 bed:TEXCOORD4;
    float visible:TEXCOORD5;
    float2 map:TEXCOORD6;
 };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.localPos=v.vertex.xyz;
    o.visible=dot(_BuildPlane,v.vertex);
    if(_BuildPlane.y<0 && v.texcoord1.x>0) o.visible=_BuildPlane.w-v.texcoord1.x;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.map=world.xz*float2(1,-1);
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
    clip(i.visible);
    float3 n=normalize(i.normal);
    float sun=dot(n,sunBearing(float3(-.72,1,-.28)));
    // Equal-scale projections break up the plaster without a grain direction.
    float3 p=i.localPos;
    float3 localNormal=normalize(p-float3(-1.006,.467,.111));
    float3 weight=localNormal*localNormal;
    float3 q=p*18;
    float fleck=dot(weight,float3(valleyNoise(q.yz),valleyNoise(q.zx),valleyNoise(q.xy)))-.5;
    float detail=1-smoothstep(.35,1.5,length(fwidth(q)));
    float3 c=daylight(i.dye.rgb*(.78+.32*sun)*(.93+.07*smoothstep(.42,.75,p.y))*(1+.075*fleck*detail));
    if(_LightBounds.w>.5)
        c=outsideLight(c,i.map,valleyField(i.map),saturate(-n.y)*.58,.5+.5*sun,p.y);
    // Restrict reflected heat and contact shade to the inner vault and hearth.
    float2 mouth=float2(p.x+1.006,max(0,p.y-.636));
    float inner=(1-smoothstep(.229,.27,length(mouth)))*smoothstep(-.51,-.39,p.z)*(1-smoothstep(.09,.12,p.z));
    float depth=smoothstep(-.46,.06,p.z);
    c*=1-inner*(.24+.56*depth);
    float3 coal=p-float3(-1.006,.49,-.09);
    c+=_Baking*inner*float3(.56,.145,.024)*saturate(1-dot(coal,coal)*4.6);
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
 float4 _Origin, _BuildPlane;
 float4 _Sun;
 float _PivotHeight;
 float4 project(appdata_full v,out float visible:TEXCOORD0):SV_POSITION {
    visible=dot(_BuildPlane,v.vertex);
    if(_BuildPlane.y<0 && v.texcoord1.x>0) visible=_BuildPlane.w-v.texcoord1.x;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    float ground=unity_ObjectToWorld._m13-_PivotHeight;
    world.xz+=lerp(float2(.72,.28),_SkyArc.xy,_Passes.y)*(world.y-ground)*_Sun.y*1.65;
    world.y=ground+.014;
    return UnityWorldToClipPos(world);
 }
 float4 shade(float visible:TEXCOORD0):SV_Target { clip(visible); return float4(displayColor(float3(.10,.15,.13)),_Sun.z); }
 ENDCG
 }
 }
}
