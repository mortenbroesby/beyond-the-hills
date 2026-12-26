Shader "Valley/Meadow" {
 Properties { _MainTex("Grass",2D)="white"{} _Clover("Clover",2D)="white"{} _Routes("Paths",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Geometry-10" }
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float4 _Routes_TexelSize, _InnGate;
 sampler2D _MainTex, _Routes, _Clover;
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; float3 habitat:TEXCOORD2; float slope:TEXCOORD3; float3 relief:TEXCOORD4; float sea:TEXCOORD5; };
 v2f vert(appdata_full v){
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.habitat=v.color.rgb;
    o.sea=v.texcoord1.x;
    o.relief=float3(v.texcoord.xy,v.vertex.y);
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
    // Small groups of buttercups and star flowers among pointed leaf pairs.
    float2 bed=p*6.2+leaves.rg*.44;
    float seed=hash2(floor(bed));
    float2 flowerUV=frac(bed)-.5+.32*(frac(seed*float2(13,71))-.5);
    float2 petal=abs(float2(flowerUV.x+flowerUV.y,flowerUV.x-flowerUV.y))*.707;
    float bloom=1-smoothstep(.11,.20,max(petal.x,petal.y)+.38*min(petal.x,petal.y));
    float leaf=1-smoothstep(.12,.22,abs(petal.x-.135)*1.8+petal.y*.42);
    float tuft=smoothstep(.49,.74,valleyNoise(p*2.35))*closeGrass;
    land=lerp(land,float3(.48,.62,.135)*light,leaf*tuft*.74);
    float3 blossom=seed>.84 ? float3(1,.95,.8) : float3(1,.68,.09);
    land=lerp(land,blossom,tuft*bloom*smoothstep(.53,.61,seed));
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
    float snow=smoothstep(9,13,i.relief.z+2*patches-1.6*rock);
    land=lerp(land,float3(.86,.92,.99)*i.light,snow);
    // Only confirmed, cardinal road edges leave a mark on the meadow.
    float2 bend=float2(valleyNoise(p*1.1),valleyNoise(p*1.1+37))-.5;
    float2 track=p+.105*bend;
    float2 cell=floor(track), q=track-cell;
    float2 stepUV=_Routes_TexelSize.xy;
    float2 at=cell*stepUV+.5;
    float a=tex2D(_Routes,at).g;
    float b=tex2D(_Routes,at+float2(stepUV.x,0)).g;
    float c=tex2D(_Routes,at+float2(0,stepUV.y)).g;
    float d=tex2D(_Routes,at+stepUV).g;
    float2 corner=step(.5,q);
    float node=lerp(lerp(a,b,corner.x),lerp(c,d,corner.x),corner.y);
    float paving=node>0 ? length(q-corner) : 2;
    #define LINK(A,BIT) (fmod(floor(round(A*255)/BIT),2)>.5)
    if(LINK(a,1)) paving=min(paving,q.y);
    if(LINK(c,1)) paving=min(paving,1-q.y);
    if(LINK(a,4)) paving=min(paving,q.x);
    if(LINK(b,4)) paving=min(paving,1-q.x);
    #undef LINK
    float2 cobble=(p+.06*bend)*float2(8,9);
    cobble.x+=floor(cobble.y)*.5;
    float2 border=abs(frac(cobble)-.5);
    float joint=smoothstep(.35,.52,max(border.x,border.y));
    float stone=hash2(floor(cobble));
    float laid=1-smoothstep(.285,.33,paving+.035*(grit-.5));
    float kerb=smoothstep(.2,.25,paving);
    float3 flags=lerp(float3(.88,.77,.61),float3(.58,.47,.35),kerb);
    land=lerp(land,flags*(.86+.25*stone-.22*joint)*light,laid);

    // Exposed shingle, shallow jade margins and a colder fast channel.
    float river=abs(p.x-i.relief.x+.12*sin(p.y*.82)+.12*sin(p.y*1.7));
    float width=i.relief.y+.69+.08*cos(p.y*.98)+.18*(valleyNoise(p*1.35)-.5);
    float bank=river-width+.14*bend.x+.05*(grit-.5);
    float beach=i.sea-.48+.21*bend.x+.11*(grit-.5);
    bank=min(bank,beach);
    float sand=1-smoothstep(.22,1.9,beach+.46*bend.y);
    land=lerp(land,float3(.79,.70,.51)*(.78+.18*grit+.18*stone),sand);
    if(bank<.44) {
        float2 flow=float2(p.x*3.4,(p.y-_Clock*.53)*1.8);
        float eddy=valleyNoise(flow);
        float ripple=valleyNoise(float2(p.x*7,p.y*11-_Clock*2.9)+eddy*2);
        float glint=smoothstep(.67,.89,ripple);
        float3 water=lerp(float3(.092,.30,.36),float3(.18,.53,.52),
            smoothstep(-1.04,-.05,bank+.35*(eddy-.5)));
        water+=float3(.04,.085,.12)*eddy+.072*(ripple-.5);
        water+=float3(.44,.55,.54)*glint*(.08+.57*eddy);
        float foam=(1-smoothstep(.015,.23,abs(bank+.12)))*smoothstep(.24,.79,ripple+.25*eddy);
        float swell=sin(beach*4.3-_Clock*1.6+eddy*2);
        float blue=1-smoothstep(-8,0,beach);
        water=lerp(water,float3(.045,.19,.32)+.038*swell+.11*glint,blue);
        foam+=smoothstep(.76,1,swell)*(1-smoothstep(.25,3,abs(beach)))*(.3+.45*eddy);
        water+=float3(.32,.33,.31)*foam;
        float3 gravel=lerp(float3(.28,.29,.21),float3(.67,.64,.45),grit*.65+stone*.35);
        land=lerp(land,gravel,1-smoothstep(.03,.24+.19*bend.y,bank));
        land=lerp(water,land,smoothstep(-.05,.035,bank));

    }
    return float4(displayColor(saturate(daylight(land)+amber*float3(.22,.094,.015))),1);
 }
 ENDCG
 }
 }
}
