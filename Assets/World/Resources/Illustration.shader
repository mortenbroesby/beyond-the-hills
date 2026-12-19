Shader "Valley/Illustration" {
 Properties { _MainTex("Atlas",2D)="white"{} }
 SubShader {
 Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
 Cull Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex;
 float4 _Rect;
 float _Sway;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; };
 v2f vert(appdata_base v) {
    v2f o;
    float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
    float phase=unity_ObjectToWorld._m03+unity_ObjectToWorld._m23;
    v.vertex.x += _Sway*v.texcoord.y*sin(phase+_Clock*1.6);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.world=p.xz+p.y;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float4 sampleColor=tex2D(_MainTex,_Rect.xy+_Rect.zw*i.uv);
    clip(sampleColor.a-.46);
    float3 c=palette(sampleColor.rgb);
    return float4(displayColor(mist(c,i.world)),1);
 }
 ENDCG
 }
 }
}
