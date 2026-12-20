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
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; float3 habitat:TEXCOORD2; };
 v2f vert(appdata_full v){
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.habitat=v.color.rgb;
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
    float3 land=grass*float3(1,.94,1.13)*light*i.light;
    float sun=valleyNoise(p*.33+float2(12,7));
    land=lerp(land,land*float3(.65,.82,1.25),smoothstep(.48,.97,sun)*.78);
    land+=float3(.09,.062,.015)*smoothstep(.54,.91,valleyNoise(p*1.18));
    // Keep distinct parallel routes separate. The blue channel records the eight
    // incident edges used by real journeys, including both ends of each bend.
    float2 cell=floor(p+.5);
    float2 local=p-cell;
    float3 road=tex2D(_Routes,cell*_Routes_TexelSize.xy+.5).rgb;
    float links=round(road.b*255);
    float4 exits=fmod(floor(links/float4(1,2,4,8)),2);
    float dx=local.x-clamp(local.x,-.5*exits.y,.5*exits.x);
    float dz=local.y-clamp(local.y,-.5*exits.w,.5*exits.z);
    float dist=length(float2(dx,local.y));
    dist=min(dist,length(float2(local.x,dz)));
    float4 diagonal=fmod(floor(links/float4(16,32,64,128)),2);
    float along=clamp(.5*(local.x+local.y),-.5*diagonal.y,.5*diagonal.x);
    float across=clamp(.5*(local.y-local.x),-.5*diagonal.w,.5*diagonal.z);
    dist=min(dist,length(local-along));
    dist=min(dist,length(local-float2(-across,across)));
    float wear=road.r;
    float wander=.095*(valleyNoise(p*1.6)-.5)+.095*(grit-.5);
    float radius=lerp(.115,.30,wear)+.062*road.g;
    float verge=dist-radius+wander;
    float coverage=(1-smoothstep(-.105,.075,verge))*saturate(wear*1.5);
    float shoulder=(1-smoothstep(0,.21,verge))*wear;
    land=lerp(land,land*float3(1.48,.93,.72),shoulder*.74);
    float2 cobble=p*float2(7,8);
    cobble.x+=floor(cobble.y)*.5;
    float2 border=abs(frac(cobble)-.5);
    float joint=smoothstep(.35,.52,max(border.x,border.y));
    float stone=hash2(floor(cobble));
    float3 sand=float3(.99,.80,.57)*(.80+.16*grit+.19*stone-.13*joint);
    sand=lerp(sand,sand*float3(1.,1.04,1.14),road.g);
    land=lerp(land,sand,coverage*lerp(.82,1.,road.g));
    float river=abs(p.x-8+.18*sin(p.y*.82)+.12*sin(p.y*1.7));
    float width=1.02+.14*cos(p.y*.98);
    float bank=river-width+grit*.085;
    float wave=sin(p.y*24+_Clock*3+sin(p.x*11+_Clock)+valleyNoise(p*4)*2);
    float swirl=valleyNoise(p*float2(6,3)+float2(0,-_Clock*1.3));
    float3 water=lerp(float3(.095,.28,.44),float3(.30,.72,.77),river*.58+.13*wave+.39*swirl);
    water+=float3(.47,.55,.52)*smoothstep(.63,.91,swirl)*smoothstep(.43,1.,river);
    water+=float3(.45,.55,.49)*smoothstep(.88,.985,wave)*smoothstep(.48,.75,valleyNoise(p*float2(3,8)+_Clock*.3));
    water+=.19*(1-smoothstep(0,.06,abs(bank)));
    land=lerp(land,float3(.51,.50,.29)*(.8+.34*grit),1-smoothstep(0,.15,bank));
    land=lerp(water,land,smoothstep(-.05,.035,bank));
    return float4(displayColor(land),1);
 }
 ENDCG
 }
 }
}
