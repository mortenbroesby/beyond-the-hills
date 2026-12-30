Shader "Valley/GrainSoil" {
 SubShader {
 Tags { "Queue"="Geometry+10" }
 Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float4 _Sides, _Corners;
 struct v2f { float4 pos:SV_POSITION; float2 ground:TEXCOORD0; float2 profile:TEXCOORD1; float2 tile:TEXCOORD2; };
 v2f vert(appdata_full v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.ground=mul(unity_ObjectToWorld,v.vertex).xz;
    o.tile=v.texcoord1.xy;
    o.profile=v.texcoord.xy;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    // Shared world coordinates keep clods continuous across square boundaries.
    float clods=valleyNoise(i.ground*23);
    float bands=valleyNoise(i.ground*float2(7,3));
    float3 earth=lerp(float3(.29,.155,.095),float3(.61,.385,.21),.68*clods+.32*bands);
    // Resolve crumbs and pinhole shadows up close. Fade out each scale
    // before it becomes smaller than a pixel on the village camera.
    float pixel=max(fwidth(i.ground.x),fwidth(i.ground.y));
    float crumbs=valleyNoise(i.ground*54);
    float grit=valleyNoise(i.ground*113);
    float nearDetail=1-smoothstep(.35,1.3,pixel*54);
    float finest=1-smoothstep(.35,1.3,pixel*113);
    earth*=1+nearDetail*((crumbs-.5)*.49-.16*(1-smoothstep(.13,.29,crumbs)))
            +finest*(grit-.5)*.38;
    // Deep furrows and broken sunlit lips make planted rows visible at village zoom.
    float light=.54+.62*i.profile.x+.19*i.profile.y;
    light*=.94+.14*bands;
    // Distances to the closest unworked side and diagonal. Joined sides
    // are a tile farther away, leaving the full interior opaque.
    float2 d=.5-abs(i.tile);
    float4 sides=.5+float4(i.tile.y,-i.tile.y,i.tile.x,-i.tile.x)+_Sides;
    float2 nearSide=min(sides.xz,sides.yw);
    float2 arc=.18-nearSide;
    float margin=.18-length(max(arc,0))-min(max(arc.x,arc.y),0);
    float2 above=lerp(_Corners.xy,_Corners.zw,step(0,i.tile.y));
    margin=min(margin,length(d)+lerp(above.x,above.y,step(0,i.tile.x)));
    float fade=smoothstep(.004,.15,margin+.055*(bands-.5)+.028*(clods-.5));
    float3 c=daylight(earth*light);
    if(_LightBounds.w>.5) {
        float2 p=i.ground*float2(1,-1);
        c=outsideLight(c,p,valleyField(p),.18*(1-i.profile.x),.9,0);
    }
    return float4(displayColor(c),fade);
 }
 ENDCG
 }
 }
}
