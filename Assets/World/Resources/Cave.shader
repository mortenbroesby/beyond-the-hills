Shader "Valley/Cave" {
 Properties {
    _Rock ("Rock colour", 2D) = "gray" {}
    _Relief ("Rock height", 2D) = "gray" {}
 }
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
 };
 sampler2D _Rock, _Relief;
 float _Adaptation, _Stillness, _RingAge;
 float4 _Entry, _Deep, _Pocket;
 float3 _Door;
 float4 _Lamps[7];
 Output vert(appdata_full v) {
    Output o;
    if(v.color.a>.12 && v.color.a<.17) {
        float stride=(v.color.a<.145 ? 1 : -1)*sin(39*_Clock+unity_ObjectToWorld._m03*11);
        float foot=1-smoothstep(.01,.08,v.vertex.y);
        v.vertex.z+=.022*stride*foot;
        v.vertex.y+=.018*max(stride,0)*foot;
    }
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.p.y-=600;
    o.sight=mul((float3x3)UNITY_MATRIX_V,o.p-_Resident.xyz);
    o.glow=0;
    for(int j=0;j<7;j++) {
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
    } else if(i.dye.a>.4 && i.dye.a<.5) {
        // Project in world units so adjacent ledges share scale and bedding.
        float3 w=pow(abs(n),6);
        w/=max(.001,w.x+w.y+w.z);
        float3 q=p*.39;
        float3 stone=tex2D(_Rock,q.zy).rgb*w.x+tex2D(_Rock,q.xz).rgb*w.y+tex2D(_Rock,q.xy).rgb*w.z;
        float h=tex2D(_Relief,q.zy).r*w.x+tex2D(_Relief,q.xz).r*w.y+tex2D(_Relief,q.xy).r*w.z;
        // Perturb the lighting normal only. Keep the original silhouettes and dyes.
        float3 dx=ddx(p),dy=ddy(p);
        float3 u=cross(dy,n),v=cross(n,dx);
        float det=dot(dx,u);
        float3 slope=ddx(h)*u+ddy(h)*v;
        float3 surface=normalize(n-.092*sign(det)*slope/max(1e-6,abs(det)));
        float ridge=dot(surface-n,normalize(float3(.45,.87,.27)));
        float luma=dot(stone,float3(.3,.55,.15));
        c*=clamp(.97+2.55*(luma-.43)+.58*ridge+.09*(grit-.5),.34,1.65);
        c*=.71+.29*smoothstep(0,.35,p.y);
    } else if(i.dye.a>.33 && i.dye.a<.39) {
        float2 wood=i.dye.a<.35 ? float2(p.x+p.z,p.y) :
            i.dye.a<.37 ? float2(p.y+p.z,p.x) : float2(p.y+p.x,p.z);
        float fibre=valleyNoise(wood*float2(58,3)+grain*.7);
        c*=.71+.44*fibre+.12*grit;
    } else {
        float seam=sin(24*p.y+5*grain+p.x*2+p.z);
        c*=.90+.13*grit+.08*grain-.12*smoothstep(.75,1,seam);
    }
    float2 entrance=p.xz-_Entry.xy,deep=p.xz-_Deep.xy;
    c+=float3(.18,.22,.27)*_Entry.z*exp(-dot(entrance,entrance)*.105);
    c+=float3(.04,.19,.30)*_Deep.z*exp(-dot(deep,deep)*.055);
    // Keep the cage, the post and the beam legible next to the flame.
    float glow=i.dye.a>.54 && i.dye.a<.56 ? .055*i.glow : min(.46,i.glow);
    c+=float3(1,.52,.16)*glow*(1+.025*sin(_Clock*4));
    float2 hero=p.xz-_Resident.xz;
    float d=dot(hero,hero);
    c+=float3(.2,.152,.093)*exp(-d*.21);
    c*=1-.76*exp(-d*8);
    // Local wash on the stone and gravel around the two threshold crystals.
    float3 q=p-_Door;
    float3 doorway=float3(dot(q.xz,float2(.8,-.6)),q.y,dot(q.xz,float2(.6,.8)));
    float shade=saturate(1-dot(q,q)*.045);
    c*=1-shade*float3(.44,.39,.27);
    float3 offset=float3(abs(doorway.x)-1.29,doorway.y+.44,doorway.z+.24);
    float crystal=saturate(1-dot(offset,offset)*.36);
    float3 tint=doorway.x<0 ? float3(.04,.38,.67) : float3(.43,.11,.73);
    c+=tint*crystal*crystal*(.32+.08*grain);
    // A mineral pool of light local to one side chamber per floor.
    float2 delta=p.xz-_Pocket.xy;
    float halo=exp(-.142*dot(delta,delta));
    float sweep=.5+.5*sin(p.z*1.6+p.x*.78+_Pocket.z+_Clock*.36);
    c+=lerp(float3(.025,.205,.25),float3(.185,.055,.27),sweep)*halo*(.86+.25*grain);
    if(i.dye.a>.07 && i.dye.a<.09) {
        float2 water=delta-float2(0,1.42);
        float dist=length(water);
        float wave=dist-_RingAge*.69;
        float ring=(1-smoothstep(.008,.04,min(abs(wave),abs(wave+.17))))*(1-saturate(_RingAge*.46));
        float shimmer=valleyNoise(float2(water.x*5,water.y*19+ring));
        c=float3(.012,.024,.044)+lerp(float3(.025,.31,.34),float3(.29,.09,.38),sweep)*(.19+.61*shimmer);
        c+=float3(.48,.79,.78)*ring+float3(.16,.42,.33)*_Stillness*pow(shimmer,5);
    } else if(i.dye.a>.18 && i.dye.a<.2) {
        c=lerp(float3(.028,.052,.061),i.dye.rgb*1.6,_Stillness);
    } else if(i.dye.a<.32 && (i.dye.a<.12 || i.dye.a>.17)) {
        float sparkle=pow(saturate(sin(_Clock*1.8+p.y*7+p.x+p.z)),14);
        c=i.dye.rgb*(.78+.55*light)+sparkle*.24;
        if(i.dye.a<.04) c=float3(1,i.dye.g,.18+.36*pow(abs(n.y),2))+.12*pow(abs(n.x),12);
    }
    if(i.dye.a>.12 && i.dye.a<.17) c=i.dye.rgb;
    if(i.dye.a>.34 && i.dye.a<.36)
        c=i.dye.rgb*(.54+.46*light)+.16*pow(saturate(dot(n,normalize(float3(.3,1,.42)))),12);
    if(i.dye.a>.54 && i.dye.a<.56) c+=float3(.08,.053,.022)*saturate(n.y);
    c*=lerp(.055,1,smoothstep(-1.25,.04,p.y));
    c*=1-.28*_Adaptation;
    c*=1-.80*smoothstep(3,10,length(hero));
    return float4(displayColor(saturate(c)),1);
 }
 ENDCG
 }
 }
}
