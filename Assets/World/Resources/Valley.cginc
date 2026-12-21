#include "UnityCG.cginc"
float _Clock;
float hash2(float2 p) { return frac(sin(dot(p,float2(43.2,15.95)))*4375.); }
float valleyNoise(float2 p) {
    float2 i=floor(p),u=frac(p);
    u=u*u*(3-2*u);
    return lerp(lerp(hash2(i),hash2(i+float2(1,0)),u.x),
        lerp(hash2(i+float2(0,1)),hash2(i+1),u.x),u.y);
}
// Shared by outdoor materials only. Unset uniforms keep rooms and UI art neutral.
float4 _Daylight;
float3 daylight(float3 c) {
    float3 warm=c*(1+_Daylight.y*float3(.12,-.055,-.13)+_Daylight.z*float3(.16,-.10,-.23));
    warm+=_Daylight.y*float3(.055,.016,.027)+_Daylight.z*float3(.044,.009,.012);
    float luma=dot(c,float3(.26,.64,.10));
    float3 moon=c*float3(.32,.43,.65)+luma*float3(.09,.13,.19)+float3(.016,.034,.098);
    return saturate(lerp(warm,moon,_Daylight.x));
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

float4 _Resident, _FieldSpot;
float _Canopy;
void openView(float2 pixel,float3 resident,float3 bed,float hall) {
    // Only thin foreground surfaces. Shared screen samples keep overlapping
    // layers of shingles and branches from filling the opening back in.
    // Below the waist, compare the hall along the ground. A vertical depth
    // slice through the doorstep otherwise leaves a wedge under the boots.
    float pattern=frac(52.982*frac(dot(floor(pixel),float2(.06711,.00584))));
    if((hall>.5 || _Canopy>.5) && _FieldSpot.w>.5 && bed.z-min(0,bed.y)*.70710678>.03) {
        float distanceToBed=length(bed.xy*float2(1,.9));
        clip(smoothstep(.43,.68,distanceToBed)-pattern);
    }
    float depth=resident.z-hall*min(0,resident.y)*.70710678;
    if(_Resident.w>.5 && depth>.12) {
        // Open a wider sight line below the waist so the boots have visible
        // ground on both sides. Fade back to the wall below the path.
        float2 aperture=resident.xy;
        float below=hall*smoothstep(0,.58,-aperture.y);
        aperture.y*=1-.39*below;
        aperture.x*=1.38-.47*below;
        float radius=length(aperture);
        clip(smoothstep(.57,.91,radius)-pattern);
    }
}
