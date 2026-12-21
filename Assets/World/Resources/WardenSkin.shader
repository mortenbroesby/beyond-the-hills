Shader "Valley/WardenSkin" {
 Properties { _MainTex("Hide",2D)="white"{} }
 SubShader {
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct Output { float4 position:SV_POSITION; float2 uv:TEXCOORD0; float3 normal:TEXCOORD1; };
 Output vert(appdata_base v) {
    Output o;
    o.position=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.normal=UnityObjectToWorldNormal(v.normal);
    return o;
 }
 float4 frag(Output i):SV_Target {
    float3 n=normalize(i.normal);
    float3 hide=tex2D(_MainTex,i.uv).rgb;
    float key=saturate(dot(n,normalize(float3(-.6,.9,.42))));
    float rim=pow(1-saturate(dot(n,UNITY_MATRIX_V[2].xyz)),3);
    float3 light=float3(.48,.52,.62)+key*float3(.57,.49,.42);
    return float4(hide*light+rim*float3(.22,.112,.04),1);
 }
 ENDCG
 }
 }
}
