Shader "Valley/GrainSoil" {
 SubShader {
 Tags { "Queue"="Geometry+10" }
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct v2f { float4 pos:SV_POSITION; float2 ground:TEXCOORD0; float2 profile:TEXCOORD1; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.ground=mul(unity_ObjectToWorld,v.vertex).xz;
    o.profile=v.texcoord.xy;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    // Shared world coordinates keep clods continuous across square boundaries.
    float clods=valleyNoise(i.ground*23);
    float bands=valleyNoise(i.ground*float2(7,3));
    float3 earth=lerp(float3(.29,.155,.095),float3(.61,.385,.21),.68*clods+.32*bands);
    float light=.67+.48*i.profile.x+.14*i.profile.y;
    return float4(displayColor(daylight(earth*light)),1);
 }
 ENDCG
 }
 }
}
