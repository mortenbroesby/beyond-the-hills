Shader "Valley/Mist" {
 Properties { _MainTex("Discovered land",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Overlay" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 struct v2f { float4 pos:SV_POSITION; float2 land:TEXCOORD0; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.land=v.vertex.xz*float2(1,-1);
    return o;
 }
 float4 frag(v2f i):SV_Target {
    // Render on the same hills as the terrain but over trees, water and shadows.
    float2 uv=i.land*_MainTex_TexelSize.xy+.5;
    float known=tex2D(_MainTex,uv).r;
    float2 d=_MainTex_TexelSize.xy*1.35;
    float rim=(tex2D(_MainTex,uv+d).r+tex2D(_MainTex,uv-d).r+
               tex2D(_MainTex,uv+float2(d.x,-d.y)).r+tex2D(_MainTex,uv+float2(-d.x,d.y)).r)*.25;
    clip(1-known*rim-.001);
    float2 wind=i.land*float2(.14,.21)+_Clock*float2(.012,-.018);
    float bank=valleyNoise(wind);
    float cloud=.56*bank+.3*valleyNoise(wind*2.7+bank)+.14*valleyNoise(wind*7);
    float alpha=1-smoothstep(.53,1.0,known*.45+rim*.55+(cloud-.5)*.16);
    float3 colour=lerp(float3(.19,.30,.32),float3(.56,.68,.67),cloud);
    colour+=.18*rim;
    return float4(displayColor(colour),alpha);
 }
 ENDCG
 }
 }
}
