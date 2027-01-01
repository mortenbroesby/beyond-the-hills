Shader "Valley/HearthFire" {
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
 Cull Back ZWrite Off Blend One OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 struct Output { float4 position:SV_POSITION; float4 flame:TEXCOORD0; };
 Output vert(appdata_base v) {
    Output o;
    float3 p=v.vertex.xyz;
    float h=v.texcoord.x, phase=v.texcoord.y;
    if(phase<0) {
        float age=frac(_Clock*(.82-.08*phase)+phase*.29);
        p.y+=.105+.32*age;
        p.x+=.048*sin(phase*4+age*7)*age;
        o.flame=float4(0,0,1,4*age*(1-age));
    } else {
        float t=_Clock*(5.2+.22*phase)+phase;
        float sway=sin(t-4*h)+.45*sin(t*1.83-7*h);
        p.x+=.062*sway*h*h;
        p.z+=.033*cos(t*.85-3*h)*h;
        p.y*=.94+.14*sin(t)+.064*cos(1.7*t+phase);
        p.xz+=v.normal.xz*.011*sway*(1-h);
        float facing=abs(dot(UnityObjectToWorldNormal(v.normal),UNITY_MATRIX_V[2].xyz));
        o.flame=float4(h,facing,0,1);
    }
    o.position=UnityObjectToClipPos(float4(p,1));
    return o;
 }
 float4 frag(Output i):SV_Target {
    float h=i.flame.x;
    float heat=saturate(1.03-h+.36*(i.flame.y-.55));
    float3 colour=lerp(float3(1,.18,.018),float3(1,.66,.056),smoothstep(.05,.70,heat));
    colour=lerp(colour,float3(1,.98,.69),smoothstep(.58,.93,heat));
    float opacity=(1-smoothstep(.72,1,h))*(.33+.52*i.flame.y);
    colour=lerp(colour,float3(1,.64,.11),i.flame.z);
    opacity=lerp(opacity,i.flame.w,i.flame.z);
    return float4(displayColor(colour)*opacity,opacity);
 }
 ENDCG
 }
 }
}
