#include "UnityCG.cginc"
float _Clock;
float hash2(float2 p) { return frac(sin(dot(p,float2(43.2,15.95)))*4375.); }
float valleyNoise(float2 p) {
    float2 i=floor(p),u=frac(p);
    u=u*u*(3-2*u);
    return lerp(lerp(hash2(i),hash2(i+float2(1,0)),u.x),
        lerp(hash2(i+float2(0,1)),hash2(i+1),u.x),u.y);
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
