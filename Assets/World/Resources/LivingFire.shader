Shader "Valley/LivingFire" {
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
 Cull Off ZWrite Off Blend One OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 float _Open;
 struct v2f { float4 pos:SV_POSITION; float2 p:TEXCOORD0; };
 v2f vert(appdata_base v) {
    v2f o;
    o.p=v.vertex.xy;
    if(_Open>.5) {
        // Pivot at the logs so turning never exposes a thin edge.
        float3 w=unity_ObjectToWorld._m03_m13_m23;
        w+=UNITY_MATRIX_V[0].xyz*length(unity_ObjectToWorld._m00_m10_m20)*o.p.x;
        w+=UNITY_MATRIX_V[1].xyz*length(unity_ObjectToWorld._m01_m11_m21)*o.p.y;
        o.pos=UnityWorldToClipPos(w);
    } else o.pos=UnityObjectToClipPos(v.vertex);
    return o;
 }

 // A tapered ribbon. Travel the bends upward as each tip stretches and folds.
 float tongue(float2 p,float offset,float width,float height,float phase) {
    float t=_Clock*lerp(5,3,_Open)+phase;
    float h=p.y/(height*(1+.14*sin(t)+.09*sin(1.7*t)));
    float x=p.x-offset*(1-.46*h)-h*(.085*sin(t-h*5)+.047*sin(1.61*t-h*10));
    float radius=width*(1-h)*(.98+.19*sin(2*t-h*13));
    return min(radius-abs(x),p.y+.06-.29*abs(p.x));
 }

 float4 frag(v2f i):SV_Target {
    float2 p=i.p;
    float t=_Clock;
    float d=max(tongue(p,0,.235,.89,0),tongue(p,-.21,.156,.60,2.4));
    d=max(d,tongue(p,.215,.163,.68,4.7));
    d=max(d,tongue(p,.075,.19,.59,1.3));
    float aa=max(.012,.65*fwidth(d));
    float body=smoothstep(-aa,aa,d);
    float core=length((p-float2(0,.09))*float2(1.65,1.1));
    float heat=saturate(d*3.9+.64-.89*core);
    float3 c=lerp(float3(1,.21,.035),float3(1,.69,.07),smoothstep(.04,.67,heat));
    c=lerp(c,float3(1,.99,.74),smoothstep(.61,1.25,heat+d));
    float2 halo=(p-float2(0,.22))*float2(1.15,1);
    float glow=saturate(1-dot(halo,halo)*1.7);
    float3 light=float3(1,.33,.045)*glow*glow*(.48+.06*sin(12*t));
    if(_Open>.5) {
        // Leave the coal bed visible through the foot of the flame.
        body*=.88*smoothstep(-.07,.22,p.y);
        c*=float3(1,.84,.59);
        light*=.66;
        // Stagger the sparks and let them cool before each cycle repeats.
        for(int k=0;k<3;k++) {
            float age=frac(t*(.39+.051*k)+.39*k);
            float2 s=float2(.29*sin(4.2*k)+age*.14*sin(6*age+2*k),.28+age*1.27);
            float r=length((p-s)*float2(1,.56));
            float size=.024*(1-age*.74);
            float spark=1-smoothstep(size*.32,size+aa*.65,r);
            light+=float3(1,.49,.085)*spark*4*age*(1-age);
        }
    }
    return float4(displayColor(c)*body+displayColor(light)*(1-body),body);
 }
 ENDCG
 }
 }
}
