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
 float3 _Door;
 struct Varyings { float4 pos:SV_POSITION; float4 grab:TEXCOORD0; float2 fromDoor:TEXCOORD1; };
 Varyings vert(float4 vertex:POSITION) {
    Varyings o;
    o.pos=UnityObjectToClipPos(vertex);
    o.grab=ComputeGrabScreenPos(o.pos);
    o.fromDoor=(UnityObjectToViewPos(vertex.xyz).xy-_Door.xy)*_Door.z;
    return o;
 }
 fixed4 frag(Varyings i):SV_Target {
    float2 uv=i.grab.xy/i.grab.w;
    float farField=smoothstep(.22,1.35,length(i.fromDoor*float2(1,1.45)));
    float blur=_Focus*farField;
    // Stable screen-space grain, uncorrelated with the roof cut pattern.
    float3 seed=frac(floor(i.pos.xyx)*float3(.1031,.1030,.0973));
    seed+=dot(seed,seed.yzx+33.33);
    float grain=frac((seed.x+seed.y)*seed.z)-.5;
    // Rotate a spiral per pixel to soften distant silhouettes without repeated edges.
    float2 axis;
    sincos(grain*6.283185,axis.y,axis.x);
    float2 radius=blur*min(_ScreenParams.x,_ScreenParams.y)*.026/_ScreenParams.xy;
    float3 c=0;
    [unroll] for(int j=0;j<16;j++) {
        c+=tex2D(_ValleyBehind,uv+axis*radius*sqrt((j+.5)/16)).rgb;
        axis=mul(float2x2(-.73737,-.67549,.67549,-.73737),axis);
    }
    c/=16;
    float3 shade=c*float3(.15,.21,.27)+float3(.009,.022,.042)+grain*.018;
    return float4(lerp(c,shade,blur),1);
 }
 ENDCG
 }
 }
}
