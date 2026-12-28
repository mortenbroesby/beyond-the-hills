Shader "Valley/Cave" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float3 dye:COLOR; float3 normal:TEXCOORD0; float3 p:TEXCOORD1; float3 glow:TEXCOORD2; };
 float4 _Entrance, _Runa, _Enemy, _Impact, _Pool, _Vault;
 float _Fire, _Treasure;
 float4 _Braziers[28];
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color.rgb;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.p=v.vertex.xyz;
    o.glow=0;
    for(int j=0;j<28;j++) {
        float3 lamp=_Braziers[j].xyz;
        float3 delta=o.p-float3(lamp.x,2.15,lamp.y);
        float d=dot(delta,delta);
        float3 tint=lerp(float3(1,.46,.115),float3(.08,.72,.81),lamp.z);
        o.glow+=tint*(.48*saturate(1-d/26)*saturate(1-d/26)+1.55*exp(-d*3));
    }
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 p=i.p, n=normalize(i.normal);
    float2 uv=p.xz+p.y*float2(.35,.8);
    float fleck=valleyNoise(uv*8);
    float grain=valleyNoise(uv*1.6);
    float light=.51+.41*dot(n,normalize(float3(.45,.87,.27)))+.055*(grain-.5);
    float3 c=i.dye*light*float3(.76,.86,1.09);
    if(p.y<.002 && n.y>.9) {
        // Stagger the joints of long flagstones, with a bevel catching brazier light.
        float2 tile=p.xz*float2(.58,1.22);
        tile.x+=.5*frac(floor(tile.y)*.5)*2;
        float2 jointDist=.5-abs(frac(tile)-.5);
        float seam=min(jointDist.x*1.8,jointDist.y);
        c*=.93+.13*valleyNoise(floor(tile)*3.2);
        c*=.82+.18*smoothstep(.002,.038,seam);
        c+=.035*(1-smoothstep(.003,.026,abs(seam-.045)));
        // A gilt solar seal marks each arena and the old gate.
        float2 q=p.xz-(p.z>10 ? float2(0,15) : p.z<-22 ? _Vault.zw : p.z<-5 ? float2(10,-10) : float2(0,2));
        float r=length(q);
        float angle=atan2(q.y,q.x+.00001);
        float rays=abs(cos(8*angle));
        float trimBand=min(abs(r-2.85),abs(r-2.55));
        float gilt=1-smoothstep(.018,.052,trimBand);
        gilt+=smoothstep(.88,.96,rays)*(1-smoothstep(.06,.12,abs(r-2.7)));
        gilt+=1-smoothstep(.015,.048,abs(r-1.6-.42*cos(angle*8)));
        c=lerp(c,float3(.69,.46,.19),saturate(gilt)*.7);
    }
    c+=i.glow*_Fire;
    float3 torch=float3(abs(p.x-_Vault.x)-1.04,p.y-1.18,p.z-_Vault.y+2);
    float d=dot(torch,torch);
    c+=float3(1,.51,.13)*_Fire*(.5/(.65+d)+1.2*exp(-d*20));
     {
        float3 lamp=float3(abs(p.x)-1.04,p.y-1.18,p.z-18);
        float b=dot(lamp,lamp);
        c+=float3(.08,.51,1)*_Fire*(.5/(.65+b)+1.2*exp(-b*20));
    }
     {
        float2 basin=(p.xz+float2(12,6))*float2(1.13,.85);
        float r=length(basin);
        c+=float3(.02,.52,.47)*exp(-r*r*.74);
        float pool=1-smoothstep(.88,1.05,r+.1*(fleck-.5));
        float waves=sin(31*r+grain*6+_Fire*4);
        float3 water=lerp(float3(.04,.44,.53),float3(.25,.97,.86),r*grain+.08*waves);
        c=lerp(c,water,pool*(1-smoothstep(.01,.05,p.y)));
    }
    float2 entrance=p.xz-float2(.56*p.y,_Entrance.w);
    float beam=exp(-.30*dot(entrance,entrance))*_Entrance.x;
    float dust=smoothstep(.91,.99,hash2(floor(p.xz*22)));
    c+=float3(.39,.48,.54)*beam*(.78+.22*sin(entrance.x*8)+dust*.16*sin(_Entrance.z*2));
    c*=1-.28*_Entrance.y;
    float2 chest=p.xz-_Vault.xy;
    c+=float3(.68,.4,.06)*_Treasure*exp(-dot(chest,chest)*1.74);
    float2 hero=p.xz-_Runa.xy, foe=p.xz-_Enemy.xy;
    float hero2=dot(hero,hero), foe2=dot(foe,foe);
    c+=float3(.13,.095,.052)*exp(-hero2*.32);
    c+=float3(.61,.12,.028)*_Enemy.z*exp(-foe2*.82);
    c+=float3(.19,.42,.49)*_Runa.z*exp(-hero2*1.45);
    c*=1-.76*max(exp(-hero2*8),exp(-foe2*4));
    float pool=1-smoothstep(_Pool.z-.08,_Pool.z,distance(p.xz,_Pool.xy));
    c=lerp(c,float3(.21,.88,.12),pool*.62*_Pool.w*(1-smoothstep(.03,.18,p.y)));
    float radius=distance(p.xz,_Impact.xy);
    float ring=1-smoothstep(.03,.095,abs(radius-_Impact.z));
    float danger=(1-smoothstep(_Impact.z-.04,_Impact.z,radius))*.27+ring*.64;
    c=lerp(c,float3(1,.125,.043),danger*_Impact.w*(1-smoothstep(.03,.18,p.y)));
    c*=1-.64*smoothstep(3,10,length(hero));
    return float4(displayColor(saturate(c)),1);
 }
 ENDCG
 }
 }
}
