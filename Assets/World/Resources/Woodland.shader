Shader "Valley/Woodland" {
 Properties { _Survey("Discovery",2D)="white"{} }
 SubShader {
 Tags { "Queue"="Geometry+15" }
 Cull Off
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _Survey;
 float4 _Survey_TexelSize, _Origin;
 struct output { float4 pos:SV_POSITION; float3 dye:COLOR; float2 survey:TEXCOORD0; };
 output vert(appdata_full v) {
    output o;
    o.pos=UnityObjectToClipPos(v.vertex);
    float2 p=v.vertex.xz*float2(1,-1);
    o.survey=(p-_Origin.xy)*_Survey_TexelSize.xy+.5;
    float3 c=v.color.rgb;
    c=lerp(c,c*float3(1.25,.78,.62),_Seasons.z);
    c=lerp(c,float3(.72,.79,.84),.84*_Seasons.w);
    c=daylight(c);
    if(_LightBounds.w>.5) {
        float shade=tex2Dlod(_LightField,float4((p-_LightBounds.xy)*_LightBounds.z+.5,0,0)).r;
        c*=1-shade*_Passes.x*float3(.38,.29,.12);
    }
    o.dye=c;
    return o;
 }
 float4 frag(output i):SV_Target {
    float known=tex2D(_Survey,i.survey).r;
    clip(known-.5);
    return float4(displayColor(lerp(daylight(float3(.53,.69,.68)),i.dye,smoothstep(.5,.72,known))),1);
 }
 ENDCG
 }
 }
}
