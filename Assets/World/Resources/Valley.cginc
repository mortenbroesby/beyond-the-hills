#include "UnityCG.cginc"
float _Clock, _Mist;
float hash2(float2 p) { return frac(sin(dot(p,float2(43.2,15.95)))*4375.); }
float valleyNoise(float2 p) {
    float2 i=floor(p),u=frac(p);
    u=u*u*(3-2*u);
    return lerp(lerp(hash2(i),hash2(i+float2(1,0)),u.x),
        lerp(hash2(i+float2(0,1)),hash2(i+1),u.x),u.y);
}
float3 mist(float3 c, float2 p) {
    if (_Mist < .001 || p.x < 7.6) return c;
    float2 t=p*float2(.58,.42)+float2(.04,-.09)*_Clock;
    float cloud=valleyNoise(t)*.67+valleyNoise(t*2.35)*.33;
    float strength=smoothstep(8.35,11.4,p.x+cloud*1.7)*_Mist;
    return lerp(c, lerp(float3(.51,.68,.72),float3(1,.985,.93),cloud),strength);
}
float3 displayColor(float3 c) {
    #ifdef UNITY_COLORSPACE_GAMMA
    return c;
    #else
    return GammaToLinearSpace(c);
    #endif
}
float3 palette(float3 c) {
    #ifdef UNITY_COLORSPACE_GAMMA
    return c;
    #else
    return LinearToGammaSpace(c);
    #endif
}
