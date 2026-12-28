Shader "Valley/Cave" {
 Properties { _Slate ("Slate colour and grain", 2D) = "gray" {} }
 SubShader {
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output {
    float4 position:SV_POSITION;
    float4 dye:COLOR;
    float3 normal:TEXCOORD0;
    float3 p:TEXCOORD1;
    float glow:TEXCOORD2;
    float3 sight:TEXCOORD3;
    float3 local:TEXCOORD4;
 };
 sampler2D _Slate;
 float _Adaptation;
 float4 _Entry, _Deep;
 float4 _Lamps[8];
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color;
    o.local=v.vertex.xyz;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.p.y-=600;
    o.sight=mul((float3x3)UNITY_MATRIX_V,o.p-_Resident.xyz);
    o.glow=0;
    for(int j=0;j<8;j++) {
        float3 delta=o.p-_Lamps[j].xyz;
        float d=dot(delta,delta);
        float falloff=saturate(1-d/17);
        o.glow+=.36*falloff*falloff+1.25*exp(-d*4);
    }
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 p=i.p, n=normalize(i.normal);
    // Cut away any foreground prop that would hide the miner, including
    // when the outdoor bearing puts the ladder in front of the entrance.
    // Keep the opening close to Runa's silhouette. A wider cutout removes
    // foreground seams and the ladder rungs even when standing beside them.
    if(p.y>.16) openView(i.position.xy,i.sight*float3(2,1.15,1),float3(0,0,0),1);
    float2 uv=p.xz+p.y*float2(.35,.8);
    float grit=valleyNoise(uv*16);
    float grain=valleyNoise(uv*1.6);
    float light=.54+.42*dot(n,normalize(float3(.45,.87,.27)));
    float3 c=i.dye.rgb*light*float3(.78,.89,1.08);
    if(p.y<.002 && n.y>.9) {
        // Compacted gravel rather than laid flagstones.
        float2 fleck=uv*7+grain;
        float gravel=smoothstep(.70,.81,valleyNoise(fleck));
        c*=.77+.22*grain+.16*grit-.18*gravel;
        c+=.06*gravel*smoothstep(.4,.8,grit);
        c+=float3(.02,.05,.06)*smoothstep(.59,.72,valleyNoise(uv*.74)+grit*.1);
    } else if(i.dye.a>.4 && i.dye.a<.7) {
        // Mineral threads follow inclined bedding through adjacent facets.
        float2 stoneUV=p.xz+p.y*float2(.58,-.91);
        // Blend projections in world units so steep walls and caps share texel density.
        float3 weight=pow(abs(n),6);
        weight/=max(.001,weight.x+weight.y+weight.z);
        float3 projection=p*.36+float3(.28,.11,.52);
        float3 rock=tex2D(_Slate,projection.zy).rgb*weight.x+
            tex2D(_Slate,projection.xz).rgb*weight.y+tex2D(_Slate,projection.xy).rgb*weight.z;
        float grit2=dot(rock,float3(.3,.55,.15));
        c*=clamp(.04+2.42*rock,.21,2.1);
        float bedding=valleyNoise(stoneUV*5.7+grain*.8);
        float split=0;
        if(i.dye.a>.6) {
            // A fork cut into the local block. The joint continues up over the crown.
            float2 q=i.local.xy;
            q.y-=.53;
            q.x+=.057*(bedding-.5)+.013*(grit-.5);
            float joint=abs(q.x+.12*q.y);
            float branchLine=abs(q.y-.49*abs(q.x)+.055*(grain-.5));
            float fissureDistance=q.y>0 ? min(branchLine,abs(q.x)*.2+q.y) : joint;
            split=1-smoothstep(.005,.033,fissureDistance);
        }
        float relief=.024*bedding+.007*grit+.043*grit2-.054*split;
        float3 dx=ddx(p),dz=ddy(p);
        float3 u=cross(dz,n),v=cross(n,dx);
        float det=dot(dx,u);
        float3 slope=ddx(relief)*u+ddy(relief)*v;
        float3 roughNormal=normalize(n-sign(det)*slope/max(1e-6,abs(det)));
        float ridge=dot(roughNormal-n,normalize(float3(.45,.87,.27)));
        float bed=p.y-.32*p.x+.17*p.z+.19*grain+.045*bedding+.012*grit;
        float crack=abs(frac(bed*1.72)-.5);
        float thread=1-smoothstep(.008,.045,crack);
        float rust=smoothstep(.56,.78,grain+.10*grit);
        c*=.82+.19*grit+.14*grain+.12*grit2+.47*ridge-.19*(1-smoothstep(.02,.095,crack));
        c+=float3(.20,.126,.046)*rust*(thread+.25*grit);
        c+=float3(.115,.12,.14)*thread*smoothstep(.35,.68,grit);
        if(i.dye.a>.6) {
            c=lerp(c,lerp(float3(.047,.031,.023),float3(.90,.54,.12),smoothstep(.54,.77,bedding+.18*grit)),split);
        } else if(i.dye.a>.5) {
            float vein=abs(frac(bed*.94)-.5);
            c=lerp(c,float3(.83,.73,.60)*light*(.67+grit2),.75*(1-smoothstep(.011,.042,vein)));
        }
        c*=.71+.29*smoothstep(0,.35,p.y);
    } else {
        float seam=sin(24*p.y+5*grain+p.x*2+p.z);
        c*=.90+.13*grit+.08*grain-.12*smoothstep(.75,1,seam);
    }
    float2 entrance=p.xz-_Entry.xy,deep=p.xz-_Deep.xy;
    c+=float3(.18,.22,.27)*_Entry.z*exp(-dot(entrance,entrance)*.105);
    c+=float3(.04,.19,.30)*_Deep.z*exp(-dot(deep,deep)*.055);
    c+=float3(1,.52,.16)*i.glow*(i.dye.a>.4 && i.dye.a<.7 ? .41+grit*.38 : 1)*(1+.025*sin(_Clock*4));
    float2 hero=p.xz-_Resident.xz;
    float d=dot(hero,hero);
    c+=float3(.2,.152,.093)*exp(-d*.21);
    c*=1-.76*exp(-d*8);
    if(i.dye.a<.32) {
        float sparkle=pow(saturate(sin(_Clock*1.8+p.y*7+p.x+p.z)),14);
        c=i.dye.rgb*(.78+.55*light)+sparkle*.24;
        if(i.dye.a<.04) c=float3(1,.86,.54);
    }
    c*=1-.28*_Adaptation;
    c*=1-.80*smoothstep(3,10,length(hero));
    return float4(displayColor(saturate(c)),1);
 }
 ENDCG
 }
 }
}
