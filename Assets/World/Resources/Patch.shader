Shader "Valley/Patch" {
 SubShader {
 Tags { "Queue"="Geometry+10" }
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float _Outline;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float x:TEXCOORD1; };
 v2f vert(appdata_base v){
    v2f o;
    float4 p=mul(unity_ObjectToWorld,v.vertex);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=abs(v.texcoord.xy*2-1);
    o.x=p.x;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    if (_Outline!=0) return float4(displayColor(_Outline>0 ? float3(.76,1,.47):float3(1,.31,.16)),lerp(.24,.91,step(.93,max(i.uv.x,i.uv.y))));
    float alpha=.52*(1-smoothstep(.12,1,length(i.uv)))*(1-_Mist*smoothstep(8.4,10,i.x));
    return float4(displayColor(float3(.10,.15,.09)),alpha);
 }
 ENDCG
 }
 }
}
