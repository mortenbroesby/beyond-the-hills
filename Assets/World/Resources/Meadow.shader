Shader "Valley/Meadow" {
 Properties { _MainTex("Grass",2D)="white"{} _Clover("Clover",2D)="white"{} _Routes("Paths",2D)="black"{} _Current("Depth and velocity",2D)="black"{} _Footpaths("Footpaths",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Geometry-10" }
 Cull Back ZWrite On
 Offset 1,1
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float4 _Current_TexelSize;
 float _Hillside;
 float4 _CurveScale, _Footpaths_TexelSize, _Routes_TexelSize, _InnGate, _CampLight;
 sampler2D _Current, _MainTex, _Routes, _Footpaths, _Clover;
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; float3 habitat:TEXCOORD2; float slope:TEXCOORD3; float elevation:TEXCOORD4; float sea:TEXCOORD5; float4 river:TEXCOORD6; float3 flux:TEXCOORD7; };
 v2f vert(appdata_full v){
    v2f o;
    o.river=v.texcoord2;
    float2 nodes=(v.texcoord3.xy+.5)*_Current_TexelSize.x;
    float2 a=tex2Dlod(_Current,float4(nodes.x,.5,0,0)).rg;
    float2 b=tex2Dlod(_Current,float4(nodes.y,.5,0,0)).rg;
    o.flux=float3(lerp(a,b,v.texcoord3.z),v.texcoord3.w);
    v.vertex.y+=o.flux.r*o.river.w;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.habitat=v.color.rgb;
    o.sea=v.texcoord1.x;
    o.elevation=v.vertex.y;
    o.slope=1-v.normal.y;
    o.light=.94+dot(v.normal.xz,float2(-.42,.52));
    return o;
 }
 // Shade each scrolling layer before blending so the foam keeps its shape.
 float3 currentDetail(float2 uv,float2 heading) {
    float wash=valleyNoise(uv*1.55);
    float ripple=valleyNoise(uv*5.7+wash);
    // Orient short broken streaks in local cells. A world-space rotation
    // around the origin would shear at bends far from the village.
    float2 cell=uv*1.18+.31*wash;
    float seed=hash2(floor(cell));
    float2 spot=frac(cell)-.5-.32*(frac(seed*float2(17,41))-.5);
    float2 axis=float2(dot(spot,heading),dot(spot,float2(-heading.y,heading.x)));
    axis*=float2(3.15+2*frac(seed*7),23);
    float foam=(1-smoothstep(.22,1,dot(axis,axis)))*smoothstep(.5,.83,seed);
    return float3(wash,ripple,foam*saturate(dot(heading,heading)));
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
    float rock=smoothstep(.018,.075,i.slope+.022*(patches-.5));
    float ledge=valleyNoise(p*float2(2.8,3.7))*.32+.58+.17*grit;
    if(_Hillside>.5) {
        // A broad wash of blue-green in the hollows and straw on dry shoulders.
        // Keep the fine grain for the footpath margins and close inspection.
        float wash=valleyNoise(float2(.17*p.x+.06*p.y,.31*p.y-.08*p.x));
        float dry=saturate(.31+.48*wash+.16*sun-.22*zone.r-.29*zone.b);
        float3 paint=lerp(float3(.29,.48,.39),float3(.71,.74,.39),dry);
        float brush=valleyNoise(float2(p.x*1.6+p.y*.63,p.y*4.6-.81*p.x)+patches);
        paint*=.96+.065*brush+.03*straw+.014*grit;
        float3 turf=paint*lerp(1,light,.4)*lerp(1,i.light,.76);
        land=lerp(land,turf,(.86-.09*closeGrass)*(1-.9*_Seasons.w-.39*_Seasons.z));

        // Broad broken planes, without regular height bands.
        float fold=valleyNoise(float2(p.x*.57+.29*p.y,p.y*.43-i.elevation*.55));
        float3 granite=lerp(float3(.42,.47,.51),float3(.72,.69,.59),.34*wash+.66*fold);
        // Warm planes face the sun. Broken flecks collect along the rock edge.
        float3 rockPoint=float3(p.x,i.elevation,-p.y);
        float3 face=cross(ddx(rockPoint),ddy(rockPoint));
        face*=sign(face.y)*rsqrt(max(1e-14,dot(face,face)));
        float facet=dot(face,float3(-.44,.78,.44));
        float vein=smoothstep(.57,.74,.58*fold+.42*brush);
        granite*=.76+.24*facet+.075*brush+.035*grit+.12*vein;
        granite+=float3(.08,.063,.045)*smoothstep(.7,.97,facet);
        float moss=smoothstep(.35,.8,patches+.11*brush)*(1-smoothstep(.09,.26,i.slope));
        float exposure=smoothstep(.087,.245,i.slope+.085*(fold-.5)+.043*(brush-.5));
        land=lerp(land,granite*lerp(1,i.light,.73),exposure*(.98-.56*moss));
    }
    else land=lerp(land,float3(.54,.55,.57)*ledge*i.light,rock*.82);
    float snow=smoothstep(9,13,i.elevation+2*patches-1.6*rock);
    land=lerp(land,float3(.86,.92,.99)*i.light,snow);
    // Only confirmed, cardinal road edges leave a mark on the meadow.
    float2 bend=float2(valleyNoise(p*1.1),valleyNoise(p*1.1+37))-.5;
    float2 cell=floor(p+.5);
    float edges=round(tex2D(_Routes,cell*_Routes_TexelSize.xy+.5).g*255);
    float2 sampleAt=(p-cell+.5)*_CurveScale.y+.5;
    sampleAt.y+=edges*_CurveScale.z;
    float track=tex2D(_Footpaths,sampleAt*_Footpaths_TexelSize.xy).r;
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
    float3 earth=lerp(float3(.45,.32,.19),float3(.75,.59,.39),
        saturate(.74-.95*track+.42*bend.y+.40*(grain-.5)));
    if(_Hillside>.5)
        land=lerp(land,earth,.34*(1-smoothstep(.23,.48,edge))*(1-worn));
    land=lerp(land,earth*(.90+.19*grit)*light,worn);
    // The channel field carries distance to bank, cross-stream position,
    // upstream heading and the submerged fraction of the bed.
    float coast=i.sea-.48+.21*bend.x+.11*(grit-.5);
    float shore=min(i.river.x,coast)+.074*bend.y+.045*(grain-.5);
    float crest=0;
    if(shore<.84) {
        float ocean=1-smoothstep(-7,0,coast);
        float bar=valleyNoise(p*.36)+bend.x*.16;
        // Project gravel bars into the shallows and scallop the opposite
        // edge. Fade out inland and leave the surveyed bed untouched.
        float shelf=smoothstep(.28,.76,bar);
        shore+=(.36*(shelf-.5)+.12*bend.x)*(1-smoothstep(.25,.84,abs(shore)))*(1-ocean);

        // Sampling upstream carries features downstream. Each layer has
        // zero weight at its wrap and travels at most half a cycle from p.
        float2 heading=lerp(float2(i.river.z,i.flux.z),float2(.35,.8),ocean);
        float speed=(.45+2.55*i.flux.g)*lerp(.42,1,smoothstep(0,1.3,-shore));
        float cycle=2.4;
        float phase=frac(_Clock/cycle);
        float2 drift=heading*speed*cycle;
        float3 a=currentDetail(p+drift*(phase-.5),heading);
        float3 b=currentDetail(p+drift*(frac(phase+.5)-.5),heading);
        float3 flow=lerp(a,b,abs(2*phase-1));
        crest=smoothstep(.64,.94,flow.g+.34*(flow.r-.5));
        float shallow=1-smoothstep(.02,1.25,-shore+.28*bend.y);
        float3 deep=lerp(float3(.063,.295,.355),float3(.058,.21,.33),ocean);
        float3 jade=float3(.24,.51,.455)+float3(.09,.08,.05)*grain;
        float3 river=lerp(deep,jade,shallow);
        river+=float3(.13,.21,.2)*(flow.r-.5)+.105*(flow.g-.5);
        float froth=1-smoothstep(.025,.19,abs(shore+.14));
        river+=float3(.61,.67,.62)*(.91*flow.b+.14*crest+.31*froth*flow.g);

        // Wet shingle and rounded granite among the sedge.
        float shingle=hash2(floor(p*13));
        float3 silt=lerp(float3(.29,.28,.24),float3(.74,.67,.53),.52*shingle+.3*grit+.18*shelf);
        float wet=smoothstep(-.03,.33,shore);
        float lip=.12+.48*shelf+.13*(grain-.5);
        float3 moss=grass*float3(.83,.88,.69)*(.75+.4*grain);
        float3 meadow=lerp(moss,land,smoothstep(.18,.62,shore));
        land=lerp(silt*(.56+.48*wet),meadow,smoothstep(.015,lip,shore));
        land=lerp(river,land,smoothstep(-.06,.04,shore));
        float2 bed=p*float2(3.1,3.8)+bend*.73;
        float stone=hash2(floor(bed));
        float2 q=frac(bed)-.5+.2*(frac(stone*float2(13,37))-.5);
        float cluster=smoothstep(.32,.68,grain*.32+bar*.68);
        float radius=(.1+.3*stone)*cluster*(1-smoothstep(.08,.27+.31*shelf,abs(shore-.09)));
        float facet=dot(q,float2(-.42,.84));
        float3 granite=lerp(float3(.26,.28,.28),float3(.59,.58,.52),
            saturate(.32+facet*2+.31*grit))*(.87+.13*wet);
        land=lerp(land,granite,smoothstep(0,.07,radius-length(q)));
    }
    float2 hearth=p-_CampLight.xy;
    float pool=saturate(1-dot(hearth,hearth)*lerp(.59,.24,_Passes.w));
    amber+=_CampLight.z*pool*pool*(.47+_Daylight.x*(1+.48*_Passes.w));
    land=daylight(land);
    if(_LightBounds.w>.5) {
        float4 field=valleyField(p);
        float day=1-_Daylight.x;
        float waterMask=1-smoothstep(-.05,.035,shore);
        float phase=dot(p,float2(.78,.28))-_SkyArc.z*1.28;
        // Break up the edge of the light on grass, using the existing meadow detail.
        field.g*=.8+.3*grit;
        land=outsideLight(land,p,field,i.slope*.48,1,0);
        if(_Passes.z>.5) {
            float sparkle=smoothstep(.973,.998,grit)*saturate(sin(phase+p.x*11));
            land+=.27*_Seasons.w*day*sparkle*closeGrass;
        }
        if(waterMask>0) {
            float shallow=smoothstep(-1.3,-.08,shore);
            float path=smoothstep(.25,1,1-abs(i.river.y-.54*_SkyArc.x));
            land+=_Passes.z*waterMask*day*(float3(.15,.24,.21)*shallow*crest+
                float3(.51,.42,.26)*path*crest*crest);
            land+=_Passes.w*_Daylight.x*field.a*waterMask*float3(.91,.42,.08)*(.07+.93*crest);
        }
    }
    return float4(displayColor(saturate(land+amber*float3(.22,.094,.015))),1);
 }
 ENDCG
 }
 }
}
