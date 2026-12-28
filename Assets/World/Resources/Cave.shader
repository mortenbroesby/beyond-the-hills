Shader "Valley/Cave" {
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
 float _Adaptation;
 float4 _Entry, _Deep;
 float4 _Lamps[8];
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color;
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
    float light=.67+.36*dot(n,normalize(float3(.45,.87,.27)))+.17*(grain-.5)+.1*(grit-.5);
    float3 c=i.dye.rgb*light*float3(.82,.94,1.12);
    if(i.dye.a>.33 && i.dye.a<.39) {
        float2 wood=i.dye.a<.35 ? float2(p.x+p.z,p.y) :
            i.dye.a<.37 ? float2(p.y+p.z,p.x) : float2(p.y+p.x,p.z);
        float fibre=valleyNoise(wood*float2(94,4)+grain*.7);
        c*=.53+.74*fibre+.18*grit;
    }
    float2 entrance=p.xz-_Entry.xy,deep=p.xz-_Deep.xy;
    c+=float3(.18,.22,.27)*_Entry.z*exp(-dot(entrance,entrance)*.105);
    c+=float3(.04,.19,.30)*_Deep.z*exp(-dot(deep,deep)*.055);
    c+=float3(.45,.32,.2)*i.glow*(1+.025*sin(_Clock*4));
    float2 hero=p.xz-_Resident.xz;
    float d=dot(hero,hero);
    c+=float3(.2,.152,.093)*exp(-d*.21);
    c*=1-.76*exp(-d*8);
    if(i.dye.a<.32) {
        float sparkle=pow(saturate(sin(_Clock*1.8+p.y*7+p.x+p.z)),14);
        c=i.dye.rgb*(.78+.55*light)+sparkle*.24;
        if(i.dye.a<.04) c=float3(1,.86,.54);
    }
    c*=lerp(.055,1,smoothstep(-1.25,.04,p.y));
    c*=1-.28*_Adaptation;
    c*=1-.65*smoothstep(4,11,length(hero));
    return float4(displayColor(saturate(c)),1);
 }
 ENDCG
 }
 }
}
