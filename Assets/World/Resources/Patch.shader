Shader "Valley/Patch" {
 SubShader {
 Tags { "Queue"="Geometry+10" }
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float _Pool, _Bed;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float x:TEXCOORD1; };
 v2f vert(appdata_base v){
    v2f o;
    float4 p=mul(unity_ObjectToWorld,v.vertex);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy*2-1;
    o.x=p.x;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    if (_Bed>.5) {
        float2 p=abs(i.uv);
        float radius=length(max(p-.62,0));
        float grit=valleyNoise(i.uv*14);
        float3 soil=lerp(float3(.28,.155,.09),float3(.62,.39,.2),grit);
        soil*=.9+.1*sin(i.uv.y*11+grit);
        if (_Bed<1.5) return float4(displayColor(soil*.6),.61*(1-smoothstep(.19,.99,length(i.uv))));
        return float4(displayColor(soil),.94*(1-smoothstep(.25,.42,radius+grit*.04)));
    }
    if (_Pool>.5) {
        float grit=valleyNoise(i.uv*13);
        float radius=length(i.uv)+.18*grit;
        float foam=sin(26*radius-4*_Clock+grit);
        float3 water=lerp(float3(.12,.37,.45),float3(.37,.69,.78),grit);
        water+=.33*smoothstep(.72,1,foam);
        water=lerp(water,float3(.33,.31,.22)+.27*grit,smoothstep(.77,.85,radius));
        return float4(displayColor(water),1-smoothstep(.86,1,radius));
    }
    float alpha=.52*(1-smoothstep(.12,1,length(i.uv)))*(1-_Mist*smoothstep(8.4,10,i.x));
    return float4(displayColor(float3(.10,.15,.09)),alpha);
 }
 ENDCG
 }
 }
}
