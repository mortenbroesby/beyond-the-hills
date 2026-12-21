Shader "Valley/Resident" {
 SubShader {
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float3 dye:COLOR; float3 normal:TEXCOORD0; float4 rest:TEXCOORD1; };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.dye=v.color.rgb;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.rest=v.texcoord;
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 n=normalize(i.normal);
    float diffuse=dot(n,normalize(float3(-.8,1,.2)));
    float light=.78+.30*diffuse+.045*max(0,n.y);
    // Keep fibre detail anchored to the undeformed garment. Fade subpixel
    // patterns before they sparkle at settlement distance.
    float2 thread=float2(i.rest.x+.53*i.rest.z,i.rest.y)*115;
    float detail=1-smoothstep(.35,1.3,length(fwidth(thread)));
    float warp=sin(6.283*thread.x+1.6*sin(thread.y*3.14));
    float weft=cos(thread.y*3.14);
    float grain=((valleyNoise(thread)-.5)*.13+.045*warp*weft)*detail*i.rest.w;
    // Gentle bounce under the brow and reflected sky on the shoulders.
    light+=.04*max(0,n.y)-.055*saturate(-n.y);
    float rim=pow(1-saturate(dot(n,unity_CameraToWorld._m02_m12_m22)),3);
    float3 cloth=saturate(i.dye*(light+grain)+.045*rim);
    return float4(displayColor(lerp(cloth,daylight(cloth),.68)),1);
 }
 ENDCG
 }
 }
}
