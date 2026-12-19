Shader "Valley/Meadow" {
 Properties { _MainTex("Grass",2D)="white"{} _Routes("Paths",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Geometry-10" }
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex, _Routes;
 struct v2f { float4 pos:SV_POSITION; float2 world:TEXCOORD0; float light:TEXCOORD1; };
 v2f vert(appdata_base v){
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=v.vertex.xz*float2(1,-1);
    o.light=.94+dot(v.normal.xz,float2(-.42,.52));
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float2 p=i.world;
    float grit=hash2(floor(p*32));
    float3 grass=palette(tex2D(_MainTex,p/9).rgb);
    float light=valleyNoise(p*.51)*.24 +valleyNoise(p*.14+_Clock*.025)*.23 +.74;
    float3 land=grass*float3(.95,.95,1.17)*light*i.light;
    float2 road=tex2D(_Routes,(p+16.5)/32).rg;
    float edge=grit*.1+.14*grass.g;
    float3 sand=float3(.94,.73,.45)*(.81+.2*grit+.08*grass.r);
    land=lerp(land,sand,smoothstep(.37,.54,road.r+edge)*lerp(.54,1.,road.g));
    float river=abs(p.x-8+.18*sin(p.y*.82)+.12*sin(p.y*1.7));
    float width=1.02+.14*cos(p.y*.98);
    float bank=river-width+grit*.085;
    float wave=sin(p.y*24+_Clock*3+sin(p.x*11+_Clock)+valleyNoise(p*4)*2);
    float3 water=lerp(float3(.09,.39,.45),float3(.29,.76,.72),river*.74+.05*wave);
    water+=float3(.45,.55,.49)*smoothstep(.88,.985,wave)*smoothstep(.48,.75,valleyNoise(p*float2(3,8)+_Clock*.3));
    water+=.19*(1-smoothstep(0,.06,abs(bank)));
    land=lerp(land,float3(.51,.50,.29)*(.8+.34*grit),1-smoothstep(0,.15,bank));
    land=lerp(water,land,smoothstep(-.05,.035,bank));
    return float4(displayColor(mist(land,i.world*float2(1,-1))),1);
 }
 ENDCG
 }
 }
}
