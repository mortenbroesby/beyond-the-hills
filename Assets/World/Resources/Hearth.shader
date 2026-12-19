Shader "Valley/Hearth" {
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float phase:TEXCOORD1; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.phase=unity_ObjectToWorld._m03+unity_ObjectToWorld._m23;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float h=i.uv.y;
    float t=_Clock*.21+i.phase;
    float2 flow=float2(i.uv.x,h-t);
    float eddy=valleyNoise(flow*float2(7,5));
    float wind=h*(.41+.12*sin(3*t+5*h))+.09*h*sin(12*h-7*t);
    float dx=i.uv.x-.28-wind+(.055+.14*h)*(eddy-.5);
    float width=.065+.24*h;
    float alpha=(1-smoothstep(0,width,abs(dx)))*smoothstep(0,.065,h)*(1-smoothstep(.15,1,h));
    alpha*=.12+.43*eddy*valleyNoise(flow*float2(3,10));
    return float4(displayColor(float3(1,.971,.885)),alpha);
 }
 ENDCG
 }
 }
}
