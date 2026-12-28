Shader "Valley/Resident" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _RunaColour, _RunaRelief;
 struct Output { float4 position:SV_POSITION; float3 dye:COLOR; float3 normal:TEXCOORD0; float4 rest:TEXCOORD1; float3 world:TEXCOORD2; };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color.rgb;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.rest=v.texcoord;
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 n=normalize(i.normal);
    float3 dye=i.dye;
    // Negative w selects the painted cast. z indexes padded tiles from Tools/Runa.
    if(i.rest.w<-.5 && i.rest.z>=-.5) {
        float2 uv=i.rest.xy;
        float id=floor(i.rest.z+.5);
        // Match the padded atlas grid in Tools/Runa/cast.mjs.
        const float2 grid=float2(4,7);
        float2 tile=float2(fmod(id,grid.x),floor(id/grid.x));
        float2 at=(tile*528+8+frac(uv)*512)/(grid*528);
        at.y=1-at.y;
        float2 dx=ddx(uv),dy=ddy(uv);
        float2 scale=float2(512.,-512.)/(grid*528);
        float3 pigment=tex2Dgrad(_RunaColour,at,dx*scale,dy*scale).rgb;
        // A later arrival can wear different wool. Preserve weave and shading.
        if(i.rest.w < -1.5) pigment=dot(pigment,float3(.299,.587,.114)).xxx;
        dye*=pigment;
        float3 bump=tex2Dgrad(_RunaRelief,at,dx*scale,dy*scale).rgb*2-1;
        // Reconstruct tangent directions on the moving cloth.
        float3 a=cross(ddy(i.world),n),b=cross(n,ddx(i.world));
        float3 t=a*dx.x+b*dy.x,bit=a*dx.y+b*dy.y;
        float inv=rsqrt(max(1e-14,max(dot(t,t),dot(bit,bit))));
        n=normalize(n*bump.z+(t*bump.x+bit*bump.y)*inv);
    }
    float diffuse=dot(n,sunBearing(float3(-.8,1,.2)));
    float light=.78+.30*diffuse+.045*max(0,n.y);
    // Gentle bounce under the brow and reflected sky on the shoulders.
    light+=.04*max(0,n.y)-.055*saturate(-n.y);
    float rim=pow(1-saturate(dot(n,unity_CameraToWorld._m02_m12_m22)),3);
    float3 cloth=saturate(dye*light+.045*rim);
    cloth=lerp(cloth,daylight(cloth),.68);
    if(_LightBounds.w>.5) {
        float2 p=i.world.xz*float2(1,-1);
        float4 lamp=valleyField(p);
        cloth=outsideLight(cloth,p,lamp,.17*saturate(-n.y),.6+.4*diffuse,1);
        cloth+=_Climate.y*float3(.122,.108,.073)*rim*saturate(diffuse+.24);
    }
    return float4(displayColor(cloth),1);
 }
 ENDCG
 }
 }
}
