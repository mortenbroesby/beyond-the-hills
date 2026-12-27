Shader "Valley/Patch" {
 Properties { _MainTex("Atlas",2D)="white"{} }
 SubShader {
 Tags { "Queue"="Geometry+10" }
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float _Bed, _PoolLight;
 sampler2D _MainTex;
 float4 _Cast, _Rect, _Sun;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
 v2f vert(appdata_base v){
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy*2-1;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    if (_PoolLight>.5) {
        float falloff=saturate(1-dot(i.uv,i.uv));
        return float4(displayColor(float3(1,.56,.14)),.32*falloff*falloff);
    }
    if (_Bed>.5) {
        float2 p=abs(i.uv);
        float radius=length(max(p-.62,0));
        float grit=valleyNoise(i.uv*14);
        float3 soil=lerp(float3(.28,.155,.09),float3(.62,.39,.2),grit);
        soil*=.9+.1*sin(i.uv.y*11+grit);
        if (_Bed<1.5) return float4(displayColor(daylight(soil*.6)),.61*(1-smoothstep(.19,.99,length(i.uv))));
        return float4(displayColor(daylight(soil)),.94*(1-smoothstep(.25,.42,radius+grit*.04)));
    }
    if (_Cast.x!=0) {
        // Invert the projection of the illustration onto the ground. A low
        // atlas mip softens the penumbra without a second draw or blur pass.
        float2 p=(i.uv*.5+.5)*float2(1.75,1.33)-float2(.59,.87);
        float h=-p.y/_Sun.y;
        float2 uv=float2(_Cast.w+_Cast.x*(p.x-_Sun.x*h),_Cast.z+h*_Cast.y);
        float2 edge=min(uv,1-uv);
        float coverage=smoothstep(0,.045,min(edge.x,edge.y));
        float mip=lerp(2.4,4.6,saturate(h));
        float leaf=tex2Dlod(_MainTex,float4(_Rect.xy+saturate(uv)*_Rect.zw,0,mip)).a;
        float sun=_Sun.z*smoothstep(.04,.91,leaf)*coverage;
        float r=_Cast.z>.1 ? .49 : .34;
        float contact=.60*(1-smoothstep(.03,r,length(p*float2(1,1.14))));
        return float4(displayColor(float3(.075,.12,.17)),contact+sun*(1-contact));
    }
    float alpha=.52*(1-smoothstep(.12,1,length(i.uv)));
    return float4(displayColor(float3(.10,.15,.09)),alpha);
 }
 ENDCG
 }
 }
}
