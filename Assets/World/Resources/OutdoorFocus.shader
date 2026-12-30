Shader "Valley/OutdoorFocus" {
 SubShader {
 Tags { "Queue"="Background" }
 // Read the live valley before drawing the cutaway. Keep roof depth during the cut.
 GrabPass { "_ValleyBehind" }
 Pass {
 Cull Off ZWrite Off ZTest Always
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _ValleyBehind;
 float _Focus;
 struct Varyings { float4 pos:SV_POSITION; float4 grab:TEXCOORD0; };
 Varyings vert(float4 vertex:POSITION) {
    Varyings o;
    o.pos=UnityObjectToClipPos(vertex);
    o.grab=ComputeGrabScreenPos(o.pos);
    return o;
 }
 fixed4 frag(Varyings i):SV_Target {
    float2 uv=i.grab.xy/i.grab.w;
    float2 d=_Focus*clamp(min(_ScreenParams.x,_ScreenParams.y)/300,1.35,3.5)/_ScreenParams.xy;
    float3 c=tex2D(_ValleyBehind,uv).rgb*.2;
    float2 a=d*float2(.45,1.2), b=d*float2(1.2,-.45);
    c+=.1*(tex2D(_ValleyBehind,uv+a).rgb+tex2D(_ValleyBehind,uv-a).rgb+
           tex2D(_ValleyBehind,uv+b).rgb+tex2D(_ValleyBehind,uv-b).rgb);
    c+=.1*(tex2D(_ValleyBehind,uv+a+b).rgb+tex2D(_ValleyBehind,uv-a-b).rgb+
           tex2D(_ValleyBehind,uv+a-b).rgb+tex2D(_ValleyBehind,uv-a+b).rgb);
    // Stable screen-space grain, uncorrelated with the roof cut pattern.
    float3 seed=frac(floor(i.pos.xyx)*float3(.1031,.1030,.0973));
    seed+=dot(seed,seed.yzx+33.33);
    float grain=frac((seed.x+seed.y)*seed.z)-.5;
    return float4(c*lerp(1,.68+grain*.11,_Focus),1);
 }
 ENDCG
 }
 }
}
