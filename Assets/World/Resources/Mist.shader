Shader "Valley/Mist" {
 Properties { _MainTex("Discovered land",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Geometry+20" }
 Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 // Keep projected shadows and precipitation off the fog and black distance.
 Stencil { Ref 3 WriteMask 3 Comp Always Pass Replace }
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float4 _Origin;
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
    // Between ground shadows and upright artwork. Never let a gust expose
    // hidden terrain. The opaque bank conceals every unknown cell.
    float2 uv=(i.land-_Origin.xy)*_MainTex_TexelSize.xy+.5;
    float depth=(tex2D(_MainTex,uv).r-.5)*20;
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
    // Replace only the distant ridge layer. Fade after lighting so moonlight
    // cannot tint the black beyond the bank.
    float3 mist=displayColor(daylight(lerp(pine,pearl,light*light)));
    return float4(mist*smoothstep(-8,-3.5,depth),alpha);
 }
 ENDCG
 }
 }
}
