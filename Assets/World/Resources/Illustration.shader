Shader "Valley/Illustration" {
 Properties {
    [HideInInspector] _Survey("Discovery",2D)="white"{}
    _MainTex("Atlas",2D)="white"{}
    [HideInInspector] _DstBlend("Destination blend",Float)=0
    [HideInInspector] _Fade("Fade",Float)=0
 }
 SubShader {
 Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
 Cull Off Blend One [_DstBlend]
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex, _Survey;
 float4 _Survey_TexelSize;
 float4 _Rect, _Windows;
 float _Sway, _Tone, _Fade, _Lamps;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 root:TEXCOORD1; };
 v2f vert(appdata_base v) {
    v2f o;
    float phase=unity_ObjectToWorld._m03+unity_ObjectToWorld._m23;
    v.vertex.x += _Sway*v.texcoord.y*sin(phase+_Clock*1.6);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    float2 base=mul(unity_ObjectToWorld,float4(.5,.055,0,1)).xz;
    o.root=base*float2(1,-1)*_Survey_TexelSize.xy+.5;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float4 sampleColor=tex2D(_MainTex,_Rect.xy+_Rect.zw*i.uv);
    clip(sampleColor.a-.46);
    float3 c=palette(sampleColor.rgb);
    // Keep pale birch trunks neutral while crowns vary between warm leaf
    // green and cooler blue spruce. Colour stays fixed as branches sway.
    float foliage=saturate((c.g-c.b)*4);
    c+=_Tone*foliage*float3(.27,.088,-.12);
    c*=1-.09*(1-smoothstep(.04,.31,i.uv.y));
    if(_Windows.x>0 && _Lamps>0) {
        float2 wall=_Windows.xy;
        float2 gable=_Windows.zw;
        float r=min(length((i.uv-wall)*float2(1,.74)),length((i.uv-gable)*float2(1,.74)));
        float warmth=smoothstep(.22,.54,c.r-c.b);
        c+=_Lamps*float3(.73,.5,.13)*((1-smoothstep(.025,.055,r))*warmth+.25*(1-smoothstep(.02,.15,r)));
    }
    // Carry a little ground mist up the silhouette, anchored at the trunk.
    float veil=1-smoothstep(.5,.69,tex2D(_Survey,i.root).r);
    c=lerp(c,float3(.53,.69,.68),veil*(.94-.49*i.uv.y));
    return float4(displayColor(c),1)*(1-_Fade);
 }
 ENDCG
 }
 }
}
