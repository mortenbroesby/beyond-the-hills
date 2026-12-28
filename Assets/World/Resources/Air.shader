Shader "Valley/Air" {
 Properties { _MainTex("Discovery",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Transparent" }
 Cull Back ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex;
 float4 _Origin,_MainTex_TexelSize;
 float _Aurora;
 struct v2f { float4 pos:SV_POSITION; float2 land:TEXCOORD0; float2 screen:TEXCOORD1; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.land=(v.vertex.xz*float2(1,-1)-_Origin.xy)*_MainTex_TexelSize.xy+.5;
    o.screen=ComputeScreenPos(o.pos).xy;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float depth=(tex2D(_MainTex,i.land).r-.5)*20;
    clip(depth);
    float2 uv=i.screen;
    float t=_SkyArc.z;
    float ridge=.83+.095*sin(uv.x*7+.09*t)+.042*sin(uv.x*13-.16*t);
    float curtain=exp(-abs(uv.y-ridge)*10)*(.33+.67*valleyNoise(float2(uv.x*67+.35*t,3)));
    float3 colour=lerp(float3(.04,.97,.56),float3(.43,.2,1),smoothstep(ridge,ridge+.16,uv.y))*curtain*.40*_Aurora;
    float amount=curtain*.39*_Aurora;
    return float4(displayColor(saturate(colour/max(.001,amount))),saturate(amount)*smoothstep(0,2.5,depth));
 }
 ENDCG
 }
 }
}
