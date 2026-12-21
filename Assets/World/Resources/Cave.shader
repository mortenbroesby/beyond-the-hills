Shader "Valley/Cave" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float3 dye:COLOR; float3 normal:TEXCOORD0; float3 p:TEXCOORD1; };
 float4 _Runa, _Enemy;
 float _Fire, _Treasure, _Limit, _Fork, _Spring;
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color.rgb;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.p=v.vertex.xyz;
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 p=i.p, n=normalize(i.normal);
    float2 uv=p.xz+p.y*float2(.35,.8);
    float fleck=valleyNoise(uv*31);
    float grain=valleyNoise(uv*4);
    float light=.67+.36*dot(n,normalize(float3(.45,.87,.27)))+.17*(grain-.5)+.1*(fleck-.5);
    float3 c=i.dye*light*float3(.82,.94,1.12);
    float3 torch=float3(abs(p.x)-1.04,p.y-1.18,p.z+_Limit-.03);
    float d=dot(torch,torch);
    c+=float3(1,.51,.13)*_Fire*(.5/(.65+d)+1.2*exp(-d*20));
    if(_Fork>.5) {
        float3 lamp=float3(abs(p.z)-1.04,p.y-1.18,p.x+2.97);
        float b=dot(lamp,lamp);
        c+=float3(.08,.51,1)*_Fire*(.5/(.65+b)+1.2*exp(-b*20));
    }
    if(_Spring>.5) {
        float2 basin=(p.xz+float2(2.4,0))*float2(1.13,.85);
        float r=length(basin);
        c+=float3(.02,.52,.47)*exp(-r*r*.74);
        float pool=1-smoothstep(.88,1.05,r+.1*(fleck-.5));
        float waves=sin(31*r+grain*6+_Fire*4);
        float3 water=lerp(float3(.04,.44,.53),float3(.25,.97,.86),r*grain+.08*waves);
        c=lerp(c,water,pool*(1-smoothstep(.01,.05,p.y)));
    }
    float2 chest=p.xz-float2(0,.5-_Limit);
    c+=float3(.68,.4,.06)*_Treasure*exp(-dot(chest,chest)*1.74);
    float2 hero=p.xz-_Runa.xy, foe=p.xz-_Enemy.xy;
    float hero2=dot(hero,hero), foe2=dot(foe,foe);
    c+=float3(.09,.062,.025)*exp(-hero2*.7);
    c+=float3(.61,.12,.028)*_Enemy.z*exp(-foe2*.82);
    c+=float3(.19,.42,.49)*_Runa.z*exp(-hero2*1.45);
    c*=1-.76*max(exp(-hero2*8),exp(-foe2*4));
    c*=1-.54*smoothstep(_Limit+.2,_Limit+1.7,max(abs(p.x),abs(p.z))+.29*max(0,p.y));
    return float4(displayColor(saturate(c)),1);
 }
 ENDCG
 }
 }
}
