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
 float4 _Routes_TexelSize;
 sampler2D _MainTex, _Routes, _Clover;
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; float3 habitat:TEXCOORD2; float slope:TEXCOORD3; };
 v2f vert(appdata_full v){
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.habitat=v.color.rgb;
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
    // Weathered granite breaks through on the sloping edges of a shelf.
    float rock=smoothstep(.018,.075,i.slope+.022*(patches-.5));
    float ledge=valleyNoise(p*float2(2.8,3.7))*.32+.58+.17*grit;
    land=lerp(land,float3(.60,.54,.43)*ledge*i.light,rock*.85);
    // The four neighbouring walking nodes bound a complete section of path.
    // Evaluate both diagonals across that square, including the two corners
    // whose nearest node isn't on the path. Only actual links can join.
    float2 bend=float2(valleyNoise(p*1.1),valleyNoise(p*1.1+37))-.5;
    float2 track=p+.105*bend;
    float2 cell=floor(track), q=track-cell;
    float2 stepUV=_Routes_TexelSize.xy;
    float2 at=cell*stepUV+.5;
    float3 a=tex2D(_Routes,at).rgb;
    float3 b=tex2D(_Routes,at+float2(stepUV.x,0)).rgb;
    float3 c=tex2D(_Routes,at+float2(0,stepUV.y)).rgb;
    float3 d=tex2D(_Routes,at+stepUV).rgb;
    float wear=0, dist=2;
    // Traffic wears dirt. A rush of diagonal traffic must never create
    // stone between adjacent paved lanes or cut across a built junction.
    #define LINK(A,BIT) (fmod(floor(round(A*255)/BIT),2)>.5)
    #define EDGE(A,B,BIT,DIST,T) if(LINK(A.b,BIT) && (DIST)<dist) { dist=(DIST); wear=lerp(A.r,B.r,T); }
    EDGE(a,b,1,q.y,q.x)
    EDGE(c,d,1,1-q.y,q.x)
    EDGE(a,c,4,q.x,q.y)
    EDGE(b,d,4,1-q.x,q.y)
    EDGE(a,d,16,abs(q.x-q.y)*.7071,(q.x+q.y)*.5)
    EDGE(c,b,128,abs(q.x+q.y-1)*.7071,(q.x+1-q.y)*.5)
    #undef EDGE
    float2 corner=step(.5,q);
    float2 node=lerp(lerp(a.rg,b.rg,corner.x),lerp(c.rg,d.rg,corner.x),corner.y);
    float end=length(q-corner);
    if(end<dist) { dist=end; wear=node.r; }
    float paving=node.g>0 ? end : 2;
    if(LINK(a.g,1)) paving=min(paving,q.y);
    if(LINK(c.g,1)) paving=min(paving,1-q.y);
    if(LINK(a.g,4)) paving=min(paving,q.x);
    if(LINK(b.g,4)) paving=min(paving,1-q.x);
    #undef LINK
    float radius=lerp(.08,.207,wear);
    float verge=dist-radius+.078*(grit-.5)+.07*bend.y;
    float cover=(1-smoothstep(-.075,.064,verge))*saturate(wear*1.6);
    float shoulder=(1-smoothstep(-.025,.18,verge))*wear;
    // Let the painted clover show through the clearing. Soften contrast only
    // where traffic has pressed the grass down beside a worn route.
    float3 dryGrass=lerp(float3(.38,.425,.17),float3(.68,.62,.275),patches);
    land=lerp(land,dryGrass*light*i.light,.48*shoulder);
    land=lerp(land,land*float3(1.16,.83,.58),shoulder*.81);
    float2 cobble=(p+.06*bend)*float2(8,9);
    cobble.x+=floor(cobble.y)*.5;
    float2 border=abs(frac(cobble)-.5);
    float joint=smoothstep(.35,.52,max(border.x,border.y));
    float stone=hash2(floor(cobble));
    float3 sand=float3(.94,.743,.49)*(.71+.23*grit+.18*stone+.12*patches-.09*joint);
    float rut=1-smoothstep(.005,.04,abs(dist-.117));
    sand*=1-.14*rut*wear;
    land=lerp(land,sand*light,cover*.86);
    float laid=1-smoothstep(.285,.33,paving+.035*(grit-.5));
    float kerb=smoothstep(.2,.25,paving);
    float3 flags=lerp(float3(.88,.77,.61),float3(.58,.47,.35),kerb);
    land=lerp(land,flags*(.86+.25*stone-.22*joint)*light,laid);

    // Exposed shingle, shallow jade margins and a colder fast channel.
    float river=abs(p.x-8+.18*sin(p.y*.82)+.12*sin(p.y*1.7));
    float width=1.02+.14*cos(p.y*.98)+.18*(valleyNoise(p*1.35)-.5);
    float bank=river-width+.14*bend.x+.05*(grit-.5);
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
        water+=float3(.32,.33,.31)*foam;
        float3 gravel=lerp(float3(.28,.29,.21),float3(.67,.64,.45),grit*.65+stone*.35);
        land=lerp(land,gravel,1-smoothstep(.03,.24+.19*bend.y,bank));
        land=lerp(water,land,smoothstep(-.05,.035,bank));
        float shade=1-smoothstep(.58,.98,abs(p.y-.21));
        land*=1-.48*shade;
    }
    return float4(displayColor(land),1);
 }
 ENDCG
 }
 }
}
