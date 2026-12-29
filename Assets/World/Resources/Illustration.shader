Shader "Valley/Illustration" {
 Properties {
    [HideInInspector] _Survey("Discovery",2D)="white"{}
    _MainTex("Atlas",2D)="white"{}
 }
 SubShader {
 Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
 Cull Off
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float4 _Origin;
 sampler2D _MainTex, _Survey;
 float4 _Survey_TexelSize;
 float4 _Rect;
 float _Sway, _Tone, _SunlitRidge;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 root:TEXCOORD1; float3 world:TEXCOORD2; };
 v2f vert(appdata_base v) {
    v2f o;
    float phase=unity_ObjectToWorld._m03+unity_ObjectToWorld._m23;
    if(_Sway>0) {
        float gust=.62+.38*sin(phase*.31+_Clock*.57);
        float bend=gust*sin(phase*.72+_Clock*1.35)+.25*sin(phase*3+_Clock*2.7);
        v.vertex.x+=_Sway*v.texcoord.y*bend;
        v.vertex.y+=_Sway*.38*v.texcoord.y*(v.texcoord.x-.5)*bend;
    }
    // Keep the pivot at the trunk while opening gaps between birch crowns.
    if(_SunlitRidge>.5 && _Canopy>1.5)
        v.vertex.x=.5+(v.vertex.x-.5)*.76;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.uv=v.texcoord.xy;
    float2 base=mul(unity_ObjectToWorld,float4(.5,.055,0,1)).xz;
    o.root=(base*float2(1,-1)-_Origin.xy)*_Survey_TexelSize.xy+.5;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float4 sampleColor=tex2D(_MainTex,_Rect.xy+_Rect.zw*i.uv);
    clip(sampleColor.a-.46);
    if(_Canopy>.5)
        openView(i.pos.xy,mul((float3x3)UNITY_MATRIX_V,i.world-_Resident.xyz),
            mul((float3x3)UNITY_MATRIX_V,i.world-_FieldSpot.xyz),0);
    float3 c=palette(sampleColor.rgb);
    // Keep pale birch trunks neutral while crowns vary between warm leaf
    // green and cooler blue spruce. Colour stays fixed as branches sway.
    float foliage=saturate((c.g-c.b)*4);
    c+=_Tone*foliage*float3(.27,.088,-.12);
    if(_Canopy>.5) c=seasonalLeaves(c,_Canopy,smoothstep(.22,.62,c.g));
    if(_SunlitRidge>.5 && _Canopy>1.5) {
        float green=foliage*(1-_Seasons.w-_Seasons.z);
        float3 sage=lerp(float3(.61,.67,.91),float3(1.09,.86,.63),smoothstep(.36,.96,i.uv.y));
        c=lerp(c,c*sage,green);
    }
    c*=1-.09*(1-smoothstep(.04,.31,i.uv.y));
    float survey=tex2D(_Survey,i.root).r;
    clip(survey-.5);
    // Carry a little ground mist up the silhouette, anchored at the trunk.
    float veil=1-smoothstep(.5,.69,survey);
    c=lerp(c,float3(.53,.69,.68),veil*(.94-.49*i.uv.y));
    c=daylight(c);
    if(_LightBounds.w>.5) {
        float2 p=i.world.xz*float2(1,-1);
        c=outsideLight(c,p,valleyField(p),.39*(1-i.uv.y),.85,i.uv.y);
        float translucent=foliage*i.uv.y*(1-_Daylight.x)*(.4+.6*abs(_SkyArc.x));
        c+=float3(.14,.16,.028)*translucent*_Passes.z;
    }
    return float4(displayColor(c),1);
 }
 ENDCG
 }
 }
}
