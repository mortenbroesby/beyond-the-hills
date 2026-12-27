Shader "Valley/TreePlan" {
 SubShader {
 Tags { "Queue"="Transparent-5" }
 Cull Off ZWrite On Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float light:TEXCOORD0; };
 Output vert(appdata_base v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    float3 n=UnityObjectToWorldNormal(v.normal);
    o.light=saturate(.27+dot(n,float3(-.2,.36,-.09))+v.vertex.y*.16);
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 tint=lerp(float3(.29,.61,.58),float3(1,.97,.78),i.light);
    return float4(displayColor(tint),.66);
 }
 ENDCG
 }
 }
}
