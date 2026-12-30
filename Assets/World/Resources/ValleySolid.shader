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
 float4 _Sill;
 float4 _Origin, _BuildPlane, _LonghouseRoof;
 sampler2D _Survey;
 float4 _Survey_TexelSize;
 float _GridLight, _Lamps, _Hall, _Inn, _HallPlan, _Firelight, _Sauna;
 struct Output {
    float4 position:SV_POSITION;
    float4 dye:COLOR;
    float3 localPos:TEXCOORD0;
    float3 normal:TEXCOORD1;
    float2 root:TEXCOORD2;
    float3 offset:TEXCOORD3;
    float3 bed:TEXCOORD4;
    float2 visible:TEXCOORD5;
    float2 map:TEXCOORD6;
 };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.localPos=v.vertex.xyz;
    o.visible.x=dot(_BuildPlane,v.vertex);
    if(_BuildPlane.y<0 && v.texcoord1.x>0) o.visible.x=_BuildPlane.w-v.texcoord1.x;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.visible.y=world.y-_Sill.y;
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
    // Keep the doorway shade solid above the traveller's head while
    // retaining the shared cutaway around the body and feet.
    float3 sight=i.offset;
    sight.y+=_Inn*.30*smoothstep(.35,.68,sight.y);
    openView(i.position.xy,sight,i.bed,_Hall);
    // Screen-door transparency keeps the preview depth-tested against the terrain.
    clip(i.visible.x);
    // Clear the roof before the walls. The same screen samples on
    // overlapping planks prevent the back wall filling the opening.
    if(_Sill.x>0) {
        float pattern=frac(52.982*frac(dot(floor(i.position.xy),float2(.06711,.00584))));
        clip((1-_Sill.x)*_Sill.z-i.visible.y-.12-pattern*.32);
    }
    if(_HallPlan>.5) clip(frac(dot(floor(i.position.xy),float2(.5,.25)))-.2);
    float3 n=normalize(i.normal);
    float3 p=i.localPos;
    float2 grain=float2(p.x+p.z,p.y);
    float sun=dot(n,sunBearing(float3(-.72,1,-.28)));
    float light=.75+.34*sun;
    // Ambient shade under the projecting boards of the gable and eaves.
    // Longhouse rafters run across local Z, centred on the veranda roof.
    float roof=_LonghouseRoof.x>0
        ? _LonghouseRoof.x-_LonghouseRoof.y*abs(p.z-_LonghouseRoof.z)-p.y
        : 2.65-.68*abs(p.x)-p.y;
    float wall=step(i.dye.g,i.dye.r)*step(.02,roof);
    light*=1-.29*wall*(1-smoothstep(0,.35,roof));
    // Long fibres in the boards, short streaks across the roof.
    float2 uv=lerp(grain*float2(53,5),p.zx*float2(42,5),saturate(n.y));
    float weather=valleyNoise(uv)*.21+valleyNoise(grain*12)*.14;
    float detail=1-smoothstep(.35,2,length(fwidth(uv)));
    float3 c=i.dye.rgb*light*(1+(weather-.175)*detail);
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
    if(_Sauna>.5 && i.dye.r>i.dye.b+.1) {
        // Follow each cedar stave along the barrel. Turn across the grain
        // on the landing and upright end boards. Fade fibres at district zoom.
        float2 wood=p.y<.14 ? p.zx : (p.z<-.5 || p.z>1.28) ? p.xy :
            float2(atan2(p.y-1.075,p.x),p.z);
        float rings=valleyNoise(wood*float2(28,2.4));
        float fibre=valleyNoise(wood*float2(114,8)+rings*2.7);
        c*=1+(.33*(rings-.5)+.28*(fibre-.5))*(1-smoothstep(.04,.11,length(fwidth(wood))));
    }
    if(_Canopy>.5) c=seasonalLeaves(c,_Canopy,smoothstep(-.05,.72,n.y));
    c=daylight(c);
    if(_LightBounds.w>.5) {
        float under=saturate(-n.y)*.58+.49*wall*(1-smoothstep(.01,.37,roof));
        c=outsideLight(c,i.map,valleyField(i.map),under,.5+.5*sun,p.y);
        float beam=saturate(sun)*(1-_Daylight.x);
        if(_Passes.z>.5) {
            float3 dye=i.dye.rgb;
            float copper=smoothstep(.12,.32,dye.r-dye.g)*smoothstep(.06,.22,dye.g-dye.b);
            float stone=1-smoothstep(.03,.11,abs(dye.r-dye.b));
            float fibre=valleyNoise(grain*float2(74,5));
            c+=beam*detail*(copper*float3(.15,.077,.022)+
                (weather-.18)*stone*.31+(fibre-.5)*float3(.073,.047,.03)*(1-stone));
            if(_Canopy>.5) c+=float3(.19,.21,.03)*saturate(-sun)*saturate(p.y)*detail*(1-_Daylight.x);
        }
    }
    if(_Inn>.5) {
        float3 doorLight=p-float3(.47,.68,-.58);
        c+=float3(.27,.115,.028)*_Lamps*saturate(1-dot(doorLight,doorLight)*.82);
    }
    if(_Sauna>1.5) {
        // A pool on the boards under the lantern, with spill from the fanlight.
        float3 lamp=p-float3(.59,.84,-.74);
        float3 door=p-float3(0,.35,-.73);
        float glow=saturate(1-dot(lamp,lamp)*1.5)+.72*saturate(1-dot(door,door)*.83);
        c+=float3(.46,.20,.042)*glow*(.42+.58*_Lamps);
    }
    if(i.dye.a<.1) {
        float reflection=smoothstep(.15,.83,frac(p.y*3.4+.21*grain.x));
        float3 pane=lerp(float3(.17,.24,.25),float3(.56,.64,.59),reflection);
        // An unwired building keeps the ambient dusk curve. Grid glass follows its own circuit.
        pane+=_Passes.z*(1-_Daylight.x)*float3(.07,.12,.17)*reflection;
        float lightLevel=_GridLight==0 ? .24+.76*_Lamps : saturate(_GridLight);
        c=lerp(daylight(pane),float3(1,.77,.37),lightLevel);
        if(_Sauna>1.5) c=lerp(float3(1,.54,.11),float3(1,.94,.52),reflection);
        else if(_Sauna>.5) c=daylight(pane);
        if(_Inn>.5) {
            float3 honey=lerp(float3(1,.50,.08),float3(1,.95,.58),reflection);
            c=lerp(c,honey,.88+.12*_Lamps);
            if(p.x>1 && p.z<-.6) c=float3(1,.86,.37);
        }
    }
    else if(i.dye.a<.3) c=i.dye.rgb;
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
 float4 _Sill;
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
