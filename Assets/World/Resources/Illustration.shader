Shader "Valley/Illustration" {
 Properties { _MainTex("Atlas",2D)="white"{} }
 SubShader {
 Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
 Cull Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex;
 float4 _Rect;
 float _Dye, _Sway;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; };
 v2f vert(appdata_base v) {
    v2f o;
    float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
    float phase=unity_ObjectToWorld._m03+unity_ObjectToWorld._m23;
    v.vertex.x += _Sway*v.texcoord.y*sin(phase+_Clock*1.6);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.world=p.xz+p.y;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float4 sampleColor=tex2D(_MainTex,_Rect.xy+_Rect.zw*i.uv);
    clip(sampleColor.a-.46);
    float3 c=palette(sampleColor.rgb);
    if (_Dye > .5) {
        float3 cap= _Dye<1.5 ? float3(.25,.68,1.15) : float3(1.2,.89,.24);
        float3 vest= _Dye<1.5 ? float3(.42,1.3,1.1) : float3(.66,1.21,.51);
        if (_Dye>2.5) cap=float3(.88,.52,1.09);
        if (_Dye>3.5) cap=float3(.35,.91,.49);
        if (_Dye>4.5) cap=float3(1.17,.54,.79);
        if (_Dye>5.5) cap=float3(1.14,1.14,.99);
        if (_Dye>6.5) cap=float3(.21,.39,.59);
        if (_Dye>2.5) vest=cap.bgr;
        if (i.uv.y>.66) c=lerp(c,cap*c.r,smoothstep(.04,.15,c.r-c.g-2.5*(c.g-c.b)));
        else if(i.uv.y>.4) c=lerp(c,vest*c.b,smoothstep(.01,.06,c.b-c.g));
    }
    return float4(displayColor(mist(c,i.world)),1);
 }
 ENDCG
 }
 }
}
