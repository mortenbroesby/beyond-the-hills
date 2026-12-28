Shader "Valley/Solid" {
 Properties {
    _Survey("Discovery",2D)="white"{}
    _RidgeGrass("Grass",2D)="white"{}
    _RidgeClover("Clover",2D)="white"{}
 }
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
 sampler2D _Survey, _RidgeGrass, _RidgeClover;
 float4 _Survey_TexelSize;
 float _GridLight, _Lamps, _Hall, _Inn, _HallPlan, _Firelight, _Crag, _Oven;
 struct Output {
    float4 position:SV_POSITION;
    float4 dye:COLOR;
    float3 localPos:TEXCOORD0;
    float3 normal:TEXCOORD1;
    float2 root:TEXCOORD2;
    float3 offset:TEXCOORD3;
    float3 bed:TEXCOORD4;
    float visible:TEXCOORD5;
    float4 meadow:TEXCOORD6;
 };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.localPos=v.vertex.xyz;
    o.visible=dot(_BuildPlane,v.vertex);
    if(_BuildPlane.y<0 && v.texcoord1.x>0) o.visible=_BuildPlane.w-v.texcoord1.x;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.meadow=float4(world.x,-world.z,v.texcoord2.xy);
    o.offset=mul((float3x3)UNITY_MATRIX_V,world-_Resident.xyz);
    o.bed=mul((float3x3)UNITY_MATRIX_V,world-_FieldSpot.xyz);
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.dye=v.color;
    float2 base=mul(unity_ObjectToWorld,float4(0,0,0,1)).xz;
    o.root=(base*float2(1,-1)-_Origin.xy)*_Survey_TexelSize.xy+.5;
    return o;
 }
 float4 frag(Output i):SV_Target {
    // Keep the doorway shade solid above the traveller's head while
    // retaining the shared cutaway around the body and feet.
    float3 sight=i.offset;
    sight.y+=_Inn*.30*smoothstep(.35,.68,sight.y);
    openView(i.position.xy,sight,i.bed,_Hall);
    // Screen-door transparency keeps the preview depth-tested against the terrain.
    clip(i.visible);
    if(_HallPlan>.5) clip(frac(dot(floor(i.position.xy),float2(.5,.25)))-.2);
    float3 n=normalize(i.normal);
    float3 p=i.localPos;
    float2 grain=float2(p.x+p.z,p.y);
    float sun=dot(n,normalize(float3(-.72,1,-.28)));
    float light=.75+.34*sun;
    float3 c;
    if(_Crag>.5) {
        // Follow the folded bedding across the whole slope, including seams
        // between modules. Fade out quartz veins before they alias at distance.
        float2 stone=float2(p.x+p.z*.72,p.y+.135*p.z-.18*p.x);
        float warp=valleyNoise(stone*1.41)-.5;
        float fine=valleyNoise(stone*19);
        float layer=stone.y+.205*warp+.024*fine;
        float seam=abs(frac(layer*3.1)-.5);
        float detail=1-smoothstep(.04,.31,fwidth(layer));
        float vein=(1-smoothstep(.018,.074,seam))*detail;
        float band=valleyNoise(float2(stone.x*1.6,layer*14))-.5;
        float3 rock=i.dye.rgb*(.97+.19*warp+.27*band+.17*(fine-.5)*detail)+vein*.084;
        float moss=smoothstep(.74,.94,warp*.49+fine*.31+saturate(n.y)*.54);
        rock=lerp(rock,float3(.64,.66,.42),moss*.52);
        bool water=i.dye.b>i.dye.r+.11 && i.dye.g>i.dye.r+.085;
        bool turf=i.dye.g>i.dye.b+.095 && i.dye.g>i.dye.r;
        float2 uv=i.meadow.xy;
        // Project both meadow sheets at their terrain scale. The grassy
        // folds share the same patch boundaries across separate meshes.
        float2 cover=float2(.8*uv.x+.6*uv.y,.6*uv.x-.8*uv.y)/11;
        float3 grass=palette(tex2D(_RidgeGrass,uv/9).rgb);
        float3 clover=palette(tex2D(_RidgeClover,cover).rgb);
        float patches=.65*valleyNoise(.35*uv+7)+.35*valleyNoise(1.11*uv);
        grass=lerp(grass,clover*float3(1.14,1.12,1.08),smoothstep(.25,.68,patches));
        // The exposed edge is compact sod. Sample its grain on the
        // upright face, where the overhead meadow UV would smear into lines.
        float2 edgeUV=float2(dot(uv,n.zx),p.y);
        float3 edge=palette(tex2D(_RidgeClover,edgeUV/3.2).rgb);
        edge=lerp(edge,float3(.37,.415,.205),.51)*(.92+.28*warp+.18*band);
        grass*=float3(.79,.81,1.09)*(.83+.24*valleyNoise(uv*.51));
        grass=lerp(edge,grass,smoothstep(.35,.8,saturate(n.y)));
        float3 heath=seasonalLeaves(grass,1,saturate(n.y));
        float3 slope=turf ? heath*(.68+.26*saturate(n.y)+.11*sun) : rock*light;
        if(i.meadow.w>.5 && !water) {
            clip(i.meadow.z+.022);
            // Turf drapes over the low skirt between outcrops.
            slope=lerp(heath*.79,slope,smoothstep(.04,.31,i.meadow.z+.12*warp));
        }
        if(water) {
            float drift=valleyNoise(uv*2.7+_Clock*.23);
            float ripple=valleyNoise(uv*float2(4.8,8.2)+float2(drift,drift-_Clock*.75));
            float glint=smoothstep(.69,.86,ripple)*(.36+.51*drift);
            slope=i.dye.rgb*(.78+.22*drift+.13*sun)+glint*float3(.42,.52,.52);
        }
        c=daylight(slope);
    } else {
    // Ambient shade under the projecting boards of the gable and eaves.
    float roof=2.65-.68*abs(p.x)-p.y;
    float wall=step(i.dye.g,i.dye.r)*step(.02,roof);
    light*=1-.29*wall*(1-smoothstep(0,.35,roof));
    // Long fibres in the boards, short streaks across the roof.
    float2 uv=lerp(grain*float2(53,5),p.zx*float2(42,5),saturate(n.y));
    float weather=valleyNoise(uv)*.21+valleyNoise(grain*12)*.14;
    float detail=1-smoothstep(.35,2,length(fwidth(uv)));
    c=i.dye.rgb*light*(1+(weather-.175)*detail);
    c*=.81+.19*smoothstep(0,.35,p.y);
    if(_Inn>.5) {
        float fibre=valleyNoise(grain*float2(94,8))-.5;
        bool stone=p.y<.205 || (p.y>2.42 && abs(p.x-.66)<.22 && abs(p.z-.72)<.25);
        if(stone) c*=.77+.39*valleyNoise(grain*36);
        else c*=.94+detail*(.16*fibre+.31*(weather-.175));
        // Cast a little ochre light back onto the boards below the hook.
        float3 lamp=p-float3(1.13,1.29,-.79);
        c+=float3(.37,.15,.025)*saturate(1-dot(lamp,lamp)*3)*(.5+_Lamps);
    }
    if(_Canopy>.5) c=seasonalLeaves(c,_Canopy,smoothstep(-.05,.72,n.y));
    c=daylight(c);
    if(_Inn>.5) {
        float3 doorLight=p-float3(.47,.68,-.58);
        c+=float3(.27,.115,.028)*_Lamps*saturate(1-dot(doorLight,doorLight)*.82);
    }
    if(i.dye.a<.1) {
        float reflection=smoothstep(.15,.83,frac(p.y*3.4+.21*grain.x));
        float3 pane=lerp(float3(.17,.24,.25),float3(.56,.64,.59),reflection);
        // An unwired building keeps the ambient dusk curve. Grid glass follows its own circuit.
        float lightLevel=_GridLight==0 ? .24+.76*_Lamps : saturate(_GridLight);
        c=lerp(daylight(pane),float3(1,.77,.37),lightLevel);
        if(_Inn>.5) {
            float3 honey=lerp(float3(1,.50,.08),float3(1,.95,.58),reflection);
            c=lerp(c,honey,.88+.12*_Lamps);
            if(p.x>1 && p.z<-.6) c=float3(1,.86,.37);
        }
    }
    else if(i.dye.a<.3) c=i.dye.rgb;
    if(_Oven>.5) {
        float3 hearth=p-float3(-.467,.62,.56);
        float heat=saturate(1-dot(hearth,hearth)*2.65);
        c+=float3(.84,.24,.024)*heat*heat*(.89+.11*sin(_Clock*4));
    }
    if(_Firelight>0) {
        float3 ray=float3(0,.24,0)-p;
        float bounce=saturate(dot(n,normalize(ray)))*saturate(1-dot(ray,ray)*4.5);
        c+=float3(.88,.34,.075)*bounce*_Firelight;
        // The three parallel logs meet along the hottest seams.
        if(abs(p.x)<.196 && abs(p.z)<.132) {
            float seam=1-smoothstep(.015,.046,abs(abs(p.z)-.042));
            float pulse=.5+.5*sin(_Clock*2.1+42*p.x+26*p.z);
            float heat=seam*smoothstep(.08,.14,p.y)*(.52+.3*pulse+.6*valleyNoise(p.xz*73));
            float3 coal=lerp(float3(.82,.055,.006),float3(1,.67,.09),smoothstep(.79,1.34,heat));
            c=lerp(c,coal,smoothstep(.24,.93,heat));
        }
    }
    }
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
    world.xz+=float2(.72,.28)*(world.y-ground)*_Sun.y*1.65;
    world.y=ground+.014;
    return UnityWorldToClipPos(world);
 }
 float4 shade(float visible:TEXCOORD0):SV_Target { clip(visible); return float4(displayColor(float3(.10,.15,.13)),_Sun.z); }
 ENDCG
 }
 }
}
