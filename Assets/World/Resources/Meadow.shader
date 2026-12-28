Shader "Valley/Meadow" {
 Properties { _MainTex("Grass",2D)="white"{} _Clover("Clover",2D)="white"{} _Routes("Paths",2D)="black"{} _Banks("Banks",2D)="black"{} _Footpaths("Footpaths",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Geometry-10" }
 Cull Back ZWrite On
 Offset 1,1
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float4 _CurveScale, _Banks_TexelSize, _Footpaths_TexelSize, _Routes_TexelSize, _InnGate, _CampLight;
 sampler2D _MainTex, _Routes, _Banks, _Footpaths, _Clover;
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; float3 habitat:TEXCOORD2; float tread:TEXCOORD3; float elevation:TEXCOORD4; float2 coastTrail:TEXCOORD5; };
 v2f vert(appdata_full v){
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.habitat=v.color.rgb;
    o.coastTrail=v.texcoord1.xy;
    o.elevation=v.vertex.y;
    o.tread=1-v.color.a;
    o.light=.94+dot(v.normal.xz,float2(-.42,.52));
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float2 p=i.world;
    float grit=hash2(floor(p*32));
    float3 grass=palette(tex2D(_MainTex,p/9).rgb);
    float2 meadowUV=float2(.8*p.x+.6*p.y,.6*p.x-.8*p.y)/11;
    float3 clover=palette(tex2D(_Clover,meadowUV).rgb);
    float patches=.65*valleyNoise(.35*p+7)+.35*valleyNoise(1.11*p);
    float3 zone=saturate(i.habitat+(patches-.5)*i.habitat*(1-i.habitat)*1.6);
    grass=lerp(grass,clover*float3(1.14,1.12,1.08),smoothstep(.25,.68,patches));
    // Moss and needles beneath spruce, warm straw in the birch glades,
    // and blue-green sedge on either side of the water.
    grass=lerp(grass,grass*float3(.58,.78,1.06)+float3(.025,.025,.085),zone.r);
    grass=lerp(grass,grass*float3(1.22,1.02,.84)+float3(.10,.024,.01),zone.g);
    grass=lerp(grass,clover*float3(.55,.95,1.42)+float3(.018,.035,.10),zone.b);
    float light=valleyNoise(p*.51)*.24 +valleyNoise(p*.14+_Clock*.025)*.23 +.74;
    // Sparse straw catches the light on open ground between the clover patches.
    float straw=smoothstep(.57,.84,patches)*smoothstep(.72,.93,grit);
    float3 land=(grass*float3(1,.94,1.13)+straw*float3(.12,.085,.023))*light*i.light;
    float sun=valleyNoise(p*.33+float2(12,7));
    land=lerp(land,land*float3(.65,.82,1.25),smoothstep(.48,.97,sun)*.78);
    land+=float3(.09,.062,.015)*smoothstep(.54,.91,valleyNoise(p*1.18));
    // Cool hollows and pools of sunlight. Use the existing mipmapped
    // clover at walking scale so leaves stay anchored as the camera turns.
    float closeGrass=1-smoothstep(.012,.045,length(fwidth(p)));
    float3 leaves=palette(tex2D(_Clover,p.yx/3.2).rgb);
    float hollow=smoothstep(.32,.68,patches*.6+sun*.4);
    land*=lerp(float3(.88,.92,.94),float3(.56,.81,1.18),hollow);
    land=lerp(land,leaves*light*i.light*float3(.83,.94,1.12),.27*closeGrass);
    // A small apron of worn stones at the discovered inn. Paint it before
    // weather and roads so snow and placed paving always take precedence.
    float2 gate=p-_InnGate.xy;
    float amber=0;
    if(_InnGate.z>.5 && dot(gate,gate)<2.25) {
        float2 flag=(gate+.05*(leaves.rg-.5)+.095*(float2(valleyNoise(p*4),valleyNoise(p*5+9))-.5))*float2(3.1,4.3);
        flag.x+=hash2(float2(4,floor(flag.y)));
        float tint=hash2(floor(flag));
        float2 edge=abs(frac(flag)-.5);
        float bevel=max(edge.x,edge.y)+.34*max(0,edge.x+edge.y-.54);
        float apron=1-smoothstep(.67,1.14,length(gate*float2(.85,1.26))+.23*(tint-.5));
        float3 rockTint=lerp(float3(.41,.34,.32),float3(.75,.63,.53),tint);
        rockTint*=.86+.15*grit+.14*smoothstep(.31,.44,bevel);
        amber=apron*(.18+_Daylight.x+.5*_Daylight.z);
        land=lerp(land,lerp(float3(.31,.25,.16),rockTint,1-smoothstep(.45,.525,bevel)),apron);
    }
    land*=1+_Seasons.x*float3(-.09,.06,.14)+_Seasons.y*float3(.06,.03,-.07);
    float3 stubble=land*float3(1.27,.74,.58)+float3(.15,.034,.012)*patches;
    land=lerp(land,stubble,_Seasons.z);
    float drift=saturate(.55+.35*patches+.10*grit);
    float3 winter=lerp(float3(.50,.63,.74),float3(.97,.98,1),drift)*i.light;
    land=lerp(land,winter,_Seasons.w*(.77+.22*drift));
    // Weathered granite breaks through on the sloping edges of a shelf.
    float3 ground=float3(p.x,i.elevation,p.y);
    float3 surfaceNormal=normalize(cross(ddx(ground),ddy(ground)));
    float incline=1-abs(surfaceNormal.y);
    // Single steps keep their turf. Reserve exposed stone for steep
    // faces and the higher natural slopes above the valley.
    float rock=smoothstep(.21,.39,incline+.05*(patches-.5));
    rock=max(rock,smoothstep(2.0,5.5,i.elevation)*smoothstep(.07,.22,incline));
    float ledge=valleyNoise(p*float2(2.8,3.7))*.32+.58+.17*grit;
    // Heath clings to the apron below the exposed crest. Irregular mineral
    // seams and yellow-green moss break up otherwise uniform mapped slopes.
    if(i.coastTrail.y<=2 && p.y< -6 && p.y> -38 && p.x> -34 && p.x<4) {
        float seam=valleyNoise(float2(.72*p.x+patches,2.4*p.y-.61*p.x+sun));
        float bare=smoothstep(.22,.74,.62*seam+.5*patches);
        rock*=.19+.81*bare;
        ledge*=.85+.22*seam+.23*patches;
        land=lerp(land,grass*float3(.88,.96,.62)*i.light,rock*(1-bare)*.73);
    }
    land=lerp(land,float3(.54,.55,.57)*ledge*i.light,rock*.82);
    // Distinguish a cut from a grassy ramp even where adjacent normals average out.
    float face=smoothstep(.32,.54,incline);
    float along=dot(p,float2(.9,.6));
    float crease=valleyNoise(float2(along*1.8,i.elevation*3.1));
    float bed=i.elevation*2.35+.19*along+.44*crease+.10*valleyNoise(p*6);
    float joint=smoothstep(.02,.19,frac(bed))*(.4+.6*crease);
    float split=smoothstep(.015,.095,abs(frac(along*1.23+.36*floor(bed)+.25*crease)-.5));
    float band=valleyNoise(float2(along*1.6,floor(bed)));
    float3 schist=lerp(float3(.29,.295,.32),float3(.56,.54,.49),band);
    schist*=(.74+.32*joint+.10*grit)*(.75+.25*split)*(.51+.48*i.light);
    land=lerp(land,schist,face);
    float snow=smoothstep(9,13,i.elevation+2*patches-1.6*rock);
    land=lerp(land,float3(.86,.92,.99)*i.light,snow);
    // Only confirmed, cardinal road edges leave a mark on the meadow.
    float2 bend=float2(valleyNoise(p*1.1),valleyNoise(p*1.1+37))-.5;
    float2 cell=floor(p+.5);
    float edges=round(tex2D(_Routes,cell*_Routes_TexelSize.xy+.5).g*255);
    float2 sampleAt=(p-cell+.5)*_CurveScale.y+.5;
    sampleAt.y+=edges*_CurveScale.z;
    float track=tex2D(_Footpaths,sampleAt*_Footpaths_TexelSize.xy).r;
    // A winding natural track below constructed roads. Gravel shows at the edges.
    float mountain=i.coastTrail.y;
    if(mountain<1.6) {
        float shoulder=1-smoothstep(.35,1.28,mountain+.24*bend.x);
        land=lerp(land,lerp(float3(.41,.36,.33),float3(.75,.68,.58),grit)*i.light,shoulder*.65);
        track=min(track,.37*max(0,mountain+.12*bend.y));
    }
    // A soft tread from the inn fades into pasture without adding road edges.
    if(_InnGate.z>.5 && gate.x>0 && gate.x<13 && abs(gate.y)<5) {
        float offset=gate.y+.09*gate.x+2.5*smoothstep(.55,3.8,gate.x)-.57*sin(.8*gate.x);
        float trail=abs(offset+.16*bend.y)*.62+smoothstep(10,13,gate.x);
        track=min(track,trail+1-smoothstep(.35,1.4,gate.x));
    }
    // Footfall packs the centre. Broken edges let the meadow show through.
    float grain=valleyNoise(p*6.4);
    float edge=track+.075*bend.x+.065*(grain-.5)+.035*(grit-.5);
    float worn=1-smoothstep(.15,.295,edge);
    float approach=smoothstep(.08,.46,i.tread+.12*(grain-.5));
    float ledgeStep=frac(6*i.elevation+.13*bend.x+.04*grain);
    float3 tread=lerp(float3(.33,.255,.17),float3(.70,.56,.395),.40*grit+.29*patches+.31*grain);
    land=lerp(land,tread*(.72+.29*smoothstep(.04,.31,ledgeStep))*light,approach);
    float3 earth=lerp(float3(.45,.32,.19),float3(.75,.59,.39),
        saturate(.74-.95*track+.42*bend.y+.40*(grain-.5)));
    land=lerp(land,earth*(.90+.19*grit)*light,worn);
    float stone=hash2(floor(p*8));

    // Exposed shingle, shallow jade margins and a colder fast channel.
    float4 banks=tex2D(_Banks,float2(.5+p.y*_CurveScale.x*_Banks_TexelSize.x,.5));
    float2 bounds=(banks.xz*256+banks.yw)*(255.0/64.0)-512;
    float bank=max(bounds.x-p.x,p.x-bounds.y)+.085*bend.x+.04*(grit-.5);
    float beach=i.coastTrail.x-.48+.21*bend.x+.11*(grit-.5);
    bank=min(bank,beach);
    float sand=1-smoothstep(.22,1.9,beach+.46*bend.y);
    land=lerp(land,float3(.79,.70,.51)*(.78+.18*grit+.18*stone),sand);
    if(bank<.44) {
        // Avoid lighting each individual bank triangle like a cliff.
        float margin=1-smoothstep(.19,.44,bank);
        land=lerp(land,grass*light*(.81+.22*grit),margin);
        // Advect short crests toward the coast. Measuring across from the
        // spline centre keeps the current following the bends and widening pools.
        float across=p.x-.5*(bounds.x+bounds.y);
        float lane=across*rsqrt(max(.5,.5*(bounds.y-bounds.x)));
        float downstream=p.y+_Clock*.58;
        float eddy=valleyNoise(float2(lane*2.7,downstream*1.35));
        float ripple=valleyNoise(float2(lane*7.8,downstream*7.2-_Clock*.9)+eddy*1.6);
        float wave=sin(downstream*11+eddy*6+ripple*3.8-.6*lane*lane);
        float glint=smoothstep(.86,.99,wave)*smoothstep(.59,.87,ripple+.37*(eddy-.5));
        float shallows=smoothstep(-1.25,-.08,bank+.28*(eddy-.5));
        float3 water=lerp(float3(.105,.29,.34),float3(.24,.50,.49),shallows);
        water+=float3(.065,.115,.14)*(eddy-.45)+.054*(ripple-.5)+.012*wave;
        water+=float3(.27,.34,.36)*glint*(.45+.24*closeGrass);
        // Dark, undercut margins and broken foam rather than a bright outline.
        water*=1-.38*smoothstep(-.32,.015,bank);
        float foam=(1-smoothstep(.015,.16,abs(bank+.19)))*smoothstep(.70,.95,ripple+.18*eddy);
        float swell=sin(beach*4.3-_Clock*1.6+eddy*2);
        float blue=1-smoothstep(-8,0,beach);
        water=lerp(water,float3(.045,.19,.32)+.038*swell+.11*glint,blue);
        foam+=smoothstep(.76,1,swell)*(1-smoothstep(.25,3,abs(beach)))*(.3+.45*eddy);
        water+=float3(.32,.33,.31)*foam;
        float3 gravel=lerp(float3(.28,.29,.21),float3(.67,.64,.45),grit*.65+stone*.35);
        float shingle=valleyNoise(p*7.3);
        float wet=smoothstep(.02,.27,bank+.07*(shingle-.5));
        gravel*=lerp(.51,1.08,wet)*(.78+.36*shingle)*(.71+.29*i.light);
        land=lerp(land,gravel,1-smoothstep(.12,.34+.14*bend.y,bank));
        land=lerp(water,land,smoothstep(-.05,.035,bank));

    }
    float2 hearth=p-_CampLight.xy;
    float pool=saturate(1-dot(hearth,hearth)*.59);
    amber+=_CampLight.z*pool*pool*(.47+_Daylight.x);
    return float4(displayColor(saturate(daylight(land)+amber*float3(.22,.094,.015))),1);
 }
 ENDCG
 }
 }
}
