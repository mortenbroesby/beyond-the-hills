Shader "Valley/WardenSkin" {
 Properties { _MainTex("Hide",2D)="white"{} }
 SubShader {
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct Output { float4 position:SV_POSITION; float2 uv:TEXCOORD0; float3 normal:TEXCOORD1; float2 material:TEXCOORD2; };
 Output vert(appdata_full v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.material=v.color.rg;
    o.normal=UnityObjectToWorldNormal(v.normal);
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 n=normalize(i.normal);
    float3 hide=tex2D(_MainTex,i.uv).rgb;
    float tone=dot(hide,float3(.3,.55,.15));
    float3 moss=hide*float3(.69,.90,.70);
    float3 oak=tone*float3(.97,.56,.27);
    float3 bronze=tone*float3(1.48,.88,.36);
    hide=lerp(moss,lerp(oak,bronze,i.material.y),i.material.x);
    float key=saturate(dot(n,normalize(float3(-.6,.9,.42))));
    float rim=pow(1-saturate(dot(n,UNITY_MATRIX_V[2].xyz)),3);
    float3 light=float3(.48,.52,.62)+key*float3(.57,.49,.42);
    float glint=i.material.y*pow(saturate(dot(n,normalize(UNITY_MATRIX_V[2].xyz+float3(-.6,.9,.42)))),12);
    return float4(glint*float3(.48,.33,.13)+hide*light+rim*float3(.22,.112,.04),1);
 }
 ENDCG
 }
 }
}
