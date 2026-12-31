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
 float4 _CurveScale, _Footpaths_TexelSize, _Routes_TexelSize, _InnGate, _CampLight, _HallApron;
 sampler2D _Current, _MainTex, _Routes, _Footpaths, _Clover;
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; float3 habitat:TEXCOORD2; float slope:TEXCOORD3; float elevation:TEXCOORD4; float2 shoreData:TEXCOORD5; float4 river:TEXCOORD6; float4 flux:TEXCOORD7; };
 v2f vert(appdata_full v){
    v2f o;
    o.river=v.texcoord2;
    float2 nodes=(v.texcoord3.xy+.5)*_Current_TexelSize.x;
    float3 a=tex2Dlod(_Current,float4(nodes.x,.5,0,0)).rgb;
    float3 b=tex2Dlod(_Current,float4(nodes.y,.5,0,0)).rgb;
    o.flux=v.texcoord3.z<0 ? float4(v.texcoord3.w,0,-1,0) :
        float4(lerp(a,b,v.texcoord3.z),v.texcoord3.w);
    v.vertex.y+=o.flux.r*o.river.w;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.habitat=v.color.rgb;
    o.shoreData=v.texcoord1.xy;
    o.elevation=v.vertex.y;
    o.slope=1-v.normal.y;
    o.light=(.94+dot(v.normal.xz,float2(-.42,.52)))*v.color.a;
    if(_Hillside>.5)
        o.light=lerp(.94+dot(v.normal.xz,float2(-.42,.52)),.94+(v.color.a-.5)*.74,smoothstep(0,.8,o.elevation));
    return o;
 }
 // Sample along the local tangent to stretch reflections through bends.
 float2 currentDetail(float2 uv,float2 heading) {
    float wash=valleyNoise(uv*1.1);
    float2 ripple=uv*5.8+wash;
    float sheen=.6*valleyNoise(ripple)+.2*(valleyNoise(ripple-heading*.74)+valleyNoise(ripple+heading*.74));
    return float2(wash,sheen);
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
    if(_Hillside>.5) {
        // Keep individual blades but let the crest, rather than the noise
        // texture, decide where straw gives way to cool sheltered pasture.
        float high=smoothstep(.35,5.6,i.elevation);
        float exposure=smoothstep(.72,1.22,i.light+.15*high+.06*(sun-.5));
        float3 field=lerp(grass,leaves,.24*closeGrass);
        float value=dot(field,float3(.26,.64,.10));
        float3 dye=lerp(float3(.75,.94,.71),float3(1.24,1.09,.53),exposure);
        float crestDistance=abs(i.shoreData.y+.29*(sun-.5)+.12*(patches-.5));
        float crest=(1-smoothstep(.02,1.65,crestDistance))*smoothstep(3.2,4.85,i.elevation);
        // Group the distant strokes into planes of light. Bring back
        // the full clover detail as the player comes down to the lane.
        float tone=lerp(.44+.08*(patches-.5),value,.55+.45*closeGrass);
        float3 pasture=(tone*dye+.16*(field-value))*i.light*(.91+.14*light);
        // A broad golden shoulder and a narrow rim describe the same
        // continuous curve even where the playable height is quantised.
        float shoulder=(1-smoothstep(.35,5.2,crestDistance))*high;
        float sunlight=(1-_Daylight.x)*(1-.82*_Daylight.w);
        pasture+=sunlight*(shoulder*float3(.125,.053,.008)+
            crest*float3(.315,.18,.072)*(.78+.57*value));
        // Short runs of flowers trace the grass below the crown.
        float band=abs(i.elevation+.68*(patches-.5)-2.65);
        float bloom=(1-smoothstep(.03,.33,band))*smoothstep(.34,.62,sun)*smoothstep(.61,.91,grit);
        pasture=lerp(pasture,float3(1,.81,.82)*i.light,bloom*(1-_Seasons.z)*.72);
        land=lerp(land,pasture,.96*smoothstep(.0,.72,i.elevation));
    }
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
    if(_Hillside<.5) {
        float ledge=valleyNoise(p*float2(2.8,3.7))*.32+.58+.17*grit;
        // Keep open slopes warm and let moss interrupt the exposed ledge.
        float warmth=smoothstep(.35,.8,sun)*(.12+.18*zone.g)*(1-zone.b);
        float bare=1-_Seasons.w;
        land=lerp(land,land*float3(1.38,1.04,.78)+float3(.025,.01,0),warmth*bare);
        float seam=patches*.54+ledge*.46;
        float exposed=smoothstep(.69,.82,seam+.08*smoothstep(.08,.26,i.slope));
        float3 lichen=land*float3(.78,.68,.59)+float3(.091,.077,.029)*ledge*i.light;
        float3 face=float3(.54,.55,.57)*ledge*i.light;
        land=lerp(land,lerp(face,lichen,(1-exposed)*bare),rock*.82);
    }
    float snow=smoothstep(9,13,i.elevation+2*patches-1.6*rock);
    land=lerp(land,float3(.86,.92,.99)*i.light,snow);
    // Only confirmed, cardinal road edges leave a mark on the meadow.
    float2 bend=float2(valleyNoise(p*1.1),valleyNoise(p*1.1+37))-.5;
    float2 cell=floor(p+.5);
    float4 site=round(tex2D(_Routes,cell*_Routes_TexelSize.xy+.5)*255);
    float edges=site.g;
    // The other channels hold a signed offset to the quarry opening.
    // Unmarked cells decode well outside the rounded lip.
    float2 pit=abs(p-cell+(site.rb-128)/50);
    clip(length(max(pit-.61,0))-.26);
    float2 sampleAt=(p-cell+.5)*_CurveScale.y+.5;
    sampleAt.y+=edges*_CurveScale.z;
    float track=tex2D(_Footpaths,sampleAt*_Footpaths_TexelSize.xy).r;
    // A soft tread from the inn fades into pasture without adding road edges.
    if(_InnGate.z>.5 && gate.x>0 && gate.x<13 && abs(gate.y)<5) {
        float offset=gate.y+.09*gate.x+2.5*smoothstep(.55,3.8,gate.x)-.57*sin(.8*gate.x);
        float trail=abs(offset+.16*bend.y)*.62+smoothstep(10,13,gate.x);
        track=min(track,trail+1-smoothstep(.35,1.4,gate.x));
    }
    float grain=valleyNoise(p*6.4);
    // Match FarmTreads bit order. Only the eight cells around each completed
    // granary need this test. The centre is entirely under the building.
    if(site.a>.5) {
        float bits=site.a;
        [unroll] for(int k=0;k<8;k++) {
            float n=k<4 ? k : k+1;
            float2 offset=float2(fmod(n,3),floor(n/3))-1;
            if(frac(bits*.5)>.25) {
                float2 corner=abs(p-cell-offset+.084*bend)-.69;
                float loop=length(max(corner,0))+min(max(corner.x,corner.y),0)-.455;
                track=min(track,abs(loop)*(.96+.19*(grain-.5)));
            }
            bits=floor(bits*.5);
        }
    }
    // A fixed verge around the hall joins the road surface without creating road edges.
    float2 hall=p-_HallApron.xy;
    if(dot(hall,hall)<36 && dot(_HallApron.zw,_HallApron.zw)>.5) {
        float2 local=float2(dot(hall,_HallApron.zw),dot(hall,float2(-_HallApron.w,_HallApron.z)));
        float porch=smoothstep(.55,1.1,local.y)*(1-smoothstep(.15,1.32,abs(local.x)));
        float2 corner=abs(local+float2(0,1.24)+.17*bend)-float2(1.74,1.52);
        float loopDistance=length(max(corner,0))+min(max(corner.x,corner.y),0)-.69;
        float width=.76+.13*bend.y+.88*porch;
        float tread=abs(loopDistance)/width;
        track=min(track,tread*(1+.48*(grain-.5)+.28*(grit-.5)));
    }
    // Footfall packs the centre. Broken edges let the meadow show through.
    float edge=track+.075*bend.x+.065*(grain-.5)+.035*(grit-.5);
    // Grass reaches into the verge without interrupting the packed centre.
    float verge=smoothstep(.08,.27,track)*step(.5,edges);
    edge+=verge*(.17*(grain-.5)+.1*(grit-.5)+.14*(patches-.5));
    float worn=1-smoothstep(.15,.295,edge);
    float3 earth=lerp(float3(.45,.32,.19),float3(.75,.59,.39),
        saturate(.74-.95*track+.42*bend.y+.40*(grain-.5)));
    if(_Hillside>.5)
        land=lerp(land,earth,.34*(1-smoothstep(.23,.48,edge))*(1-worn));
    earth+=float3(.084,.065,.037)*(1-smoothstep(.025,.17,track))*step(.5,edges);
    land=lerp(land,earth*(.90+.19*grit)*light,worn);
    // The channel field carries distance to bank, cross-stream position,
    // upstream heading and the submerged fraction of the bed.
    float coast=i.shoreData.x-.48+.21*bend.x+.11*(grit-.5);
    float shore=min(i.river.x,coast)+.074*bend.y+.045*(grain-.5);
    float crest=0;
    if(shore<.84) {
        float ocean=1-smoothstep(-7,0,coast);
        float bar=valleyNoise(p*.36)+bend.x*.16;
        // Project gravel bars into the shallows and scallop the opposite
        // edge. Fade out inland and leave the surveyed bed untouched.
        float shelf=smoothstep(.28,.76,bar);
        shore+=(.36*(shelf-.5)+.12*bend.x)*(1-smoothstep(.25,.84,abs(shore)))*(1-ocean);

        bool lake=i.flux.b<0;
        float run=max(0,i.flux.b)*(1-ocean);
        float2 flow;
        if(lake) {
            // Wind wrinkles the sky reflection without transporting it downstream.
            float sky=valleyNoise(p*.24+float2(0,_Clock*.012));
            float2 wind=float2(p.x+.38*p.y,p.y-.38*p.x);
            float breeze=valleyNoise(wind*float2(2.5,8)+float2(.04,.31)*_Clock+grain);
            flow=float2(sky,lerp(.5,breeze,.46));
        } else {
            // Sample upstream, fading each layer out before it wraps.
            float2 heading=lerp(float2(i.river.z,i.flux.w),float2(.35,.8),ocean);
            float speed=(.38+1.7*i.flux.g+.58*run)*lerp(.42,1,smoothstep(0,1.3,-shore));
            float cycle=2.4;
            float phase=frac(_Clock/cycle);
            float2 drift=heading*speed*cycle;
            float2 a=currentDetail(p+drift*(phase-.5),heading);
            float2 b=currentDetail(p+drift*(frac(phase+.5)-.5),heading);
            flow=lerp(a,b,abs(2*phase-1));
        }
        float shallow=1-smoothstep(.02,1.18,-shore+.28*bend.y);
        float3 deep=lerp(float3(.075,.26,.31),float3(.058,.21,.33),ocean);
        float3 jade=float3(.22,.42,.37)+float3(.08,.07,.05)*grain;
        if(lake) {
            deep=lerp(float3(.036,.105,.18),float3(.14,.34,.58),flow.r);
            jade=lerp(float3(.17,.18,.15),float3(.47,.31,.16),bar);
            shallow=1-smoothstep(.01,.95,-shore+.16*bend.y);
        }
        float stream=lake ? 0 : 1-ocean;
        float shoal=stream*smoothstep(.24,.83,shallow)*shelf;
        jade+=float3(.16,.105,.038)*shoal*(.45+.73*grain);
        float3 river=lerp(deep,jade,shallow);
        float calm=stream*(1-saturate(run))*(1-.5*shallow);
        river+=(float3(.10,.15,.15)*(flow.r-.5)+.12*(flow.g-.5))*(1-.58*calm);
        float reflection=smoothstep(.57,.74,flow.g)*smoothstep(.38,.72,flow.r);
        river+=float3(.074,.10,.11)*reflection*(1-.68*calm);
        // Keep the pools glassy. Break the surface in short rocky runs,
        // with quiet water between the patches of whitewater.
        float riffle=smoothstep(.44,.9,run)*smoothstep(.38,.75,bar+.2*bend.y);
        riffle=max(riffle,shoal*smoothstep(.19,.62,flow.r)*(1-smoothstep(-.25,0,shore)));
        float broken=lake ? 0 : smoothstep(.53,.81,flow.g+.26*(flow.r-.5));
        crest=broken*(.18+.65*riffle);
        river+=float3(.62,.69,.65)*broken*(.07-.05*calm+.58*riffle);

        // Wet shingle and rounded granite among the sedge.
        float shingle=hash2(floor(p*13));
        float3 silt=lerp(float3(.29,.28,.24),float3(.74,.67,.53),.52*shingle+.3*grit+.18*shelf);
        float wet=smoothstep(-.03,.33,shore);
        float lip=.12+.48*shelf+.13*(grain-.5);
        float3 moss=grass*float3(.83,.88,.69)*(.75+.4*grain);
        float3 meadow=lerp(moss,land,smoothstep(.18,.62,shore));
        land=lerp(silt*(.56+.48*wet),meadow,smoothstep(.015,lip,shore));
        land=lerp(river,land,smoothstep(-.06,.04,shore));
        float2 bed=p*float2(2.4,2.9)+bend*.67;
        float stone=hash2(floor(bed));
        float2 q=frac(bed)-.5+.2*(frac(stone*float2(13,37))-.5);
        float cluster=smoothstep(.32,.68,grain*.32+bar*.68+.13*run);
        float radius=(.1+.3*stone)*cluster*(1-smoothstep(.08,.23+.28*shelf+.13*run,abs(shore-.15+.05*run)));
        radius=max(radius,shoal*(.16+.30*stone)*smoothstep(.25,.55,grain)*(1-smoothstep(.13,.5,abs(shore))));
        float facet=dot(q,float2(-.42,.84));
        float3 granite=lerp(float3(.26,.28,.28),float3(.59,.58,.52),
            saturate(.32+facet*2+.31*grit))*(.79+.21*wet);
        land=lerp(land,granite,smoothstep(0,.07,radius-length(q)));
        if(lake) {
            // Pale, weathered slabs emerge through the wet shingle in patches.
            float slab=smoothstep(.49,.69,bar+.09*grain);
            float seam=abs(frac(dot(p,float2(.58,-.26))+.08*bend.x+.04*grain)-.5);
            float3 stoneFace=float3(.64,.6,.54)*(.67+.24*grain+.15*grit+.18*wet);
            stoneFace*=.73+.27*smoothstep(.008,.04,seam);
            float shelfEdge=smoothstep(-.16,.06,shore)*(1-smoothstep(.4,.83,shore));
            land=lerp(land,stoneFace,slab*shelfEdge);
        }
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
        // Project the upper canopy into the same surface that carries the
        // grass and roads. The painted shadow quad alone cuts through a slope.
        if(_Hillside>.5 && _Passes.y>.5 && i.elevation>.1) {
            float2 cast=normalize(_SkyArc.xy)*float2(1,-1);
            float reach=.68+3.9*abs(_SkyArc.x);
            float shade=max(valleyField(p-cast*reach).b,.9*valleyField(p-cast*reach*.66).b);
            shade=max(shade,.74*valleyField(p-cast*reach*.33).b);
            float cover=smoothstep(.06,.91,shade)*day*(1-.82*_Daylight.w)*smoothstep(.1,1,i.elevation);
            land*=1-cover*float3(.39,.31,.16);
        }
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
