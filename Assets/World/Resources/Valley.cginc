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
float4 _Daylight, _Seasons;
float3 seasonalLeaves(float3 c,float species,float dust) {
    float leaf=species>1.5 ? smoothstep(.025,.19,c.g-c.b) : saturate((c.g-c.b)*5+.4)*saturate((c.g-c.r)*9+.64);
    float value=dot(c,float3(.3,.55,.15));
    float3 birch=lerp(float3(.45,.115,.045),float3(1,.75,.16),smoothstep(.15,.83,value));
    float3 autumn=species>1.5 ? birch : c*float3(1.09,.94,.92);
    float3 tint=c*(1+_Seasons.x*float3(.06,.13,.04)+_Seasons.y*float3(-.06,.02,-.05));
    if(species>1.5) tint=lerp(tint,float3(.82,1.14,.52)*value,_Seasons.x+.84*_Seasons.y);
    // Roll the sunniest yellow greens toward sage before autumn and snow.
    float bright=smoothstep(.45,.84,value)*smoothstep(.06,.27,c.g-c.b);
    tint=lerp(tint,tint*float3(.75,.82,1.04),bright);
    tint=lerp(tint,autumn,_Seasons.z);
    float3 snow=lerp(c*float3(.54,.72,.92),float3(.76,.85,.95)*(.72+.5*value),saturate(dust)*(species>1.5 ? .96 : .72));
    return lerp(c,lerp(tint,snow,_Seasons.w),leaf);
}
float3 daylight(float3 c) {
    float3 warm=c*(1+_Daylight.y*float3(.12,-.055,-.13)+_Daylight.z*float3(.16,-.10,-.23));
    warm+=_Daylight.y*float3(.055,.016,.027)+_Daylight.z*float3(.044,.009,.012);
    float luma=dot(c,float3(.26,.64,.10));
    float3 moon=c*float3(.32,.43,.65)+luma*float3(.09,.13,.19)+float3(.016,.034,.098);
    warm=lerp(warm,warm*float3(.74,.82,.91)+float3(.025,.034,.045),_Daylight.w);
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

// Outdoor materials receive these uniforms per world. Preview and interior materials stay neutral.
float4 _Passes, _SkyArc, _LightBounds;
sampler2D _LightField;
float3 sunBearing(float3 original) {
    return normalize(lerp(original,float3(-_SkyArc.x,1,-_SkyArc.y),_Passes.y));
}
float4 valleyField(float2 p) {
    float2 d=abs(p-_LightBounds.xy)*_LightBounds.z;
    float2 uv=(p-_LightBounds.xy)*_LightBounds.z+.5;
    return tex2D(_LightField,uv)*(1-smoothstep(.42,.495,max(d.x,d.y)));
}
float3 outsideLight(float3 c,float2 p,float4 field,float contact,float face,float height) {
    float dark=_Daylight.x, clear=(1-dark)*(1-.83*_Daylight.w);
    float gold=saturate(_Daylight.y+.98*_Daylight.z);
    // Cool occluded corners retain a trace of meadow bounce.
    float occlusion=_Passes.x*saturate(contact+field.r*.77*saturate(1-height*1.35));
    c*=1-occlusion*float3(.56,.46,.32);
    c+=_Passes.x*float3(.047,.036,.014)*(1-saturate(face))*clear;
    if(_Passes.y>.5) {
        float cloud=smoothstep(.34,.79,valleyNoise(p*.088+_SkyArc.z*float2(.021,-.012)));
        // Preserve the cool sky fill on the shaded side of each building.
        float warmth=saturate(face)*(1-cloud)*clear;
        c*=lerp(float3(.79,.88,1.01),float3(1.08,1.05,.99),warmth);
        c+=warmth*float3(.046,.029,.008);
        float low=gold*clear;
        float direct=smoothstep(.22,.94,face)*(1-.7*cloud);
        c*=1+low*lerp(float3(-.26,-.12,.15),float3(.18,.045,-.18),direct);
        c+=low*direct*float3(.176,.081,.013);
        c+=float3(.049,.041,.013)*dark*saturate(face);
    }
    float lantern=_Passes.w*field.g*saturate(dark*1.55+.53*_Daylight.z)*(1-.94*smoothstep(.35,1.76,height));
    // Let the surface supply most of the colour. Warm the highlights near the source.
    c+=lantern*(float3(.135,.076,.018)+c*float3(1.48,.76,.24));
    return saturate(c);
}
