Shader "Valley/Timber" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float3 wood:COLOR; };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    float3 n=UnityObjectToWorldNormal(v.normal);
    float light=.76+.31*dot(n,sunBearing(float3(-.8,1,.2)));
    o.wood=displayColor(daylight(saturate(v.color.rgb*light)));
    return o;
 }
 float4 frag(Output i):SV_Target { return float4(i.wood,1); }
 ENDCG
 }
 }
}
