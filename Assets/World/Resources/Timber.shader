Shader "Valley/Timber" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float _Tone;
 struct v2f { float4 pos:SV_POSITION; float light:TEXCOORD0; float2 uv:TEXCOORD1; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.light=clamp(.65+dot(normalize(v.normal),float3(-.14,.28,.13))+_Tone,.35,1.04);
    o.uv=v.texcoord.xy;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float grain=.8+.24*valleyNoise(i.uv*float2(12,2));
    return float4(displayColor(float3(.82,.53,.27)*i.light*grain),1);
 }
 ENDCG
 }
 }
}
