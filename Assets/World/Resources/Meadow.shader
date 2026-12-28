Shader "Valley/Meadow" {
 Properties { _MainTex("Grass",2D)="white"{} _Clover("Clover",2D)="white"{} _Routes("Paths",2D)="black"{} _Banks("Banks",2D)="black"{} _Current("Depth and velocity",2D)="black"{} _Footpaths("Footpaths",2D)="black"{} }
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
 float4 _CurveScale, _Banks_TexelSize, _Footpaths_TexelSize, _Routes_TexelSize, _InnGate, _CampLight;
 sampler2D _Current, _MainTex, _Routes, _Banks, _Footpaths, _Clover;
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; float3 habitat:TEXCOORD2; float slope:TEXCOORD3; float elevation:TEXCOORD4; float sea:TEXCOORD5; float3 flow:TEXCOORD6; };
 v2f vert(appdata_full v){
    v2f o;
    o.flow.z=v.texcoord2.y;
    o.flow.xy=tex2Dlod(_Current,float4(.5-v.vertex.z*_Current_TexelSize.x,.5,0,0)).rg;
    o.flow.r*=v.texcoord2.x;
    v.vertex.y+=o.flow.r;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.habitat=v.color.rgb;
    o.sea=v.texcoord1.x;
    o.elevation=v.vertex.y;
    o.slope=1-v.normal.y;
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
    float rock=smoothstep(.018,.075,i.slope+.022*(patches-.5));
    float ledge=valleyNoise(p*float2(2.8,3.7))*.32+.58+.17*grit;
    land=lerp(land,float3(.54,.55,.57)*ledge*i.light,rock*.82);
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
    land=lerp(land,earth*(.90+.19*grit)*light,worn);
    float stone=hash2(floor(p*8));

    // Exposed shingle, shallow jade margins and a colder fast channel.
    float4 banks=tex2D(_Banks,float2(.5+p.y*_CurveScale.x*_Banks_TexelSize.x,.5));
    float2 bounds=(banks.xz*256+banks.yw)*(255.0/64.0)-512;
    float bank=max(bounds.x-p.x,p.x-bounds.y)+.085*bend.x+.04*(grit-.5);
    float beach=i.sea-.48+.21*bend.x+.11*(grit-.5);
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
        float speed=i.flow.g;
        float downstream=(i.flow.z+_Clock)*.29+sin(_Clock*1.35+p.y*.55)*speed*.14;
        downstream=lerp(downstream,p.y+_Clock*.31,1-smoothstep(-1,0,beach));
        float eddy=valleyNoise(float2(lane*2.7,downstream*1.35));
        float ripple=valleyNoise(float2(lane*7.8,downstream*7.2-_Clock*.9)+eddy*1.6);
        float wave=sin(downstream*11+eddy*6+ripple*3.8-.6*lane*lane);
        float glint=smoothstep(.86,.99,wave)*smoothstep(.59,.87,ripple+.37*(eddy-.5));
        float shallows=smoothstep(-1.25,-.08,bank+.28*(eddy-.5));
        float3 water=lerp(float3(.085,.335,.415),float3(.31,.56,.52),shallows);
        float thread=smoothstep(.35,.8,speed)*smoothstep(.76,.97,wave);
        water*=1-.16*smoothstep(.24,.50,i.flow.r);
        float stones=valleyNoise(p*16+eddy*.14);
        water+=float3(.11,.18,.17)*thread+float3(.09,.073,.04)*stones*shallows;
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
        float wet=smoothstep(-.01,.26,bank+.12*(shingle-.5));
        gravel*=lerp(.51,1.08,wet)*(.78+.36*shingle)*(.71+.29*i.light);
        land=lerp(land,gravel,1-smoothstep(.14,.37+.12*bend.y,bank));
        land=lerp(water,land,smoothstep(-.05,.035,bank));

    }
    float2 hearth=p-_CampLight.xy;
    float pool=saturate(1-dot(hearth,hearth)*.59);
    amber+=_CampLight.z*pool*pool*(.47+_Daylight.x);
    land=daylight(land);
    if(_LightBounds.w>.5) {
        float4 field=valleyField(p);
        float day=1-_Daylight.x;
        float waterMask=1-smoothstep(-.05,.035,bank);
        float phase=dot(p,float2(.78,.28))-_SkyArc.z*1.28;
        land=outsideLight(land,p,field,i.slope*.48,1,0);
        if(_Climate.x>.5) {
            float wind=sin(phase*2+3*patches)*sin(phase*.56+grit*.22);
            land+=.041*wind*day*(1-worn)*(1-_Seasons.w)*(1-waterMask)*_Climate.w;
            float puddle=smoothstep(.65,.81,patches+.09*bend.x)*(1-smoothstep(.01,.14,i.slope));
            float3 sheen=lerp(land*.73,float3(.34,.47,.54)*(.36+.64*day)+.04*wind,puddle*.7);
            land=lerp(land,sheen,_Climate.z*(1-waterMask));
        }
        if(_Climate.y>.5) {
            float sparkle=smoothstep(.973,.998,grit)*saturate(sin(phase+p.x*11));
            land+=.27*_Seasons.w*day*sparkle*closeGrass;
        }
        if(waterMask>0) {
            float bands=sin(p.x*11+phase*2+sin(p.y*8))+sin(p.y*13+_SkyArc.z*1.5+sin(7*p.x));
            float crest=smoothstep(.92,1.87,bands);
            float shallow=smoothstep(-1.3,-.08,bank);
            float path=smoothstep(.25,1,1-abs((p.x-.5*(bounds.x+bounds.y))/max(.5,.5*(bounds.y-bounds.x))-.54*_SkyArc.x));
            land+=_Climate.y*waterMask*day*(float3(.15,.24,.21)*shallow*crest+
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
