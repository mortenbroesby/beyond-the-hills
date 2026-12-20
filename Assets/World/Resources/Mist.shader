Shader "Valley/Mist" {
 Properties { _MainTex("Discovered land",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Geometry+20" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 float _Evening;
 struct v2f { float4 pos:SV_POSITION; float2 land:TEXCOORD0; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.land=v.vertex.xz*float2(1,-1);
    return o;
 }
 float4 frag(v2f i):SV_Target {
    // Between ground shadows and upright artwork. Never let a gust expose
    // hidden terrain. The brighter vapour sits against a quiet pine horizon.
    float2 uv=i.land*_MainTex_TexelSize.xy+.5;
    float depth=(tex2D(_MainTex,uv).r-.5)*20;
    if(_Evening>0) return float4(displayColor(float3(.035,.055,.19)),.32*_Evening*smoothstep(-8,-3.5,depth));
    clip(4.5-depth);
    if(depth<=-8) return float4(0,0,0,1);
    float2 wind=i.land*float2(.18,.26)+_Clock*float2(.014,-.021);
    float mass=valleyNoise(wind);
    float curl=valleyNoise(wind*2.7+mass+float2(0,.035*_Clock));
    float lace=valleyNoise(wind*6.6+curl);
    float cloud=.56*mass+.32*curl+.12*lace;
    float edge=depth+(cloud-.5)*min(4,abs(depth)*1.6);
    float alpha=1-smoothstep(0,2.9,edge);
    float light=smoothstep(-8.5,.4,edge);
    float3 pine=float3(.031,.094,.108)+float3(.037,.058,.068)*mass;
    float3 pearl=lerp(float3(.29,.49,.53),float3(.84,.9,.82),cloud);
    float3 colour=lerp(pine,pearl,light*light)*smoothstep(-8,-3.5,depth);
    return float4(displayColor(colour),alpha);
 }
 ENDCG
 }
 }
}
