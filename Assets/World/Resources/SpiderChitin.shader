Shader "Valley/SpiderShell" {
 Properties { _MainTex("Chitin",2D)="white"{} }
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
    float3 shell=tex2D(_MainTex,i.uv).rgb;
    float3 view=UNITY_MATRIX_V[2].xyz;
    float3 key=normalize(float3(-.6,.9,.42));
    float edge=pow(1-saturate(dot(n,view)),3);
    float gloss=pow(saturate(dot(n,normalize(view+key))),24);
    float red=saturate(2*(shell.r-max(shell.g,shell.b)));
    float3 lit=shell*(.72+.65*saturate(dot(n,key)));
    return float4(lit+red*float3(.35,.035,.01)+edge*float3(.22,.24,.31)+gloss*.35,1);
 }
 ENDCG
 }
 }
}
