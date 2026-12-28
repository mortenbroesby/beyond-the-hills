Shader "Valley/Air" {
 Properties { _MainTex("Discovery",2D)="black"{} }
 SubShader {
 Tags { "Queue"="Transparent" }
 Cull Back ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Valley.cginc"
 sampler2D _MainTex;
 float4 _Origin,_MainTex_TexelSize;
 float _Aurora;
 struct v2f { float4 pos:SV_POSITION; float2 land:TEXCOORD0; float2 map:TEXCOORD1; float2 screen:TEXCOORD2; };
 v2f vert(appdata_base v) {
    v2f o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.map=v.vertex.xz*float2(1,-1);
    o.land=(o.map-_Origin.xy)*_MainTex_TexelSize.xy+.5;
    o.screen=ComputeScreenPos(o.pos).xy;
    return o;
 }
 float4 frag(v2f i):SV_Target {
    float depth=(tex2D(_MainTex,i.land).r-.5)*20;
    clip(depth);
    float2 p=i.map;
    float t=_SkyArc.z;
    float night=_Daylight.x;
    float clear=1-_Daylight.w;
    float low=saturate(_Daylight.y+_Daylight.z);
    float4 field=valleyField(p);
    float2 uv=i.screen;
    float3 colour=0;
    float amount=0;
    if(_Passes.z>.5) {
        float mist=valleyNoise(p*.21+float2(.03,.012)*t);
        float distanceVeil=smoothstep(.35,1,uv.y)*smoothstep(3,16,_SkyArc.w);
        float haze=.15*distanceVeil+(.16*_Daylight.y+.065*_Daylight.w)*smoothstep(.2,.8,mist);
        haze*=1-night*.76;
        colour=haze*lerp(float3(.68,.81,.92),float3(1,.82,.59),low);
        amount=haze;
        // Project the world sun into the current camera bearing.
        float2 ray=mul((float3x3)UNITY_MATRIX_V,float3(-_SkyArc.x,1,-_SkyArc.y)).xy;
        float2 frame=(uv-.5)*float2(_ScreenParams.x/_ScreenParams.y,1);
        float stripe=dot(frame,normalize(float2(ray.y,-ray.x)+.0001))*12+.025*t;
        float shafts=valleyNoise(float2(stripe,2.1));
        shafts=smoothstep(.54,.91,shafts)*(.58+.42*valleyNoise(float2(stripe*5,.7)));
        shafts*=smoothstep(.07,.96,uv.y)*(.24+.76*low)*clear*(1-night);
        shafts*=.48*(.44+.56*saturate(field.b*2+mist));
        float dust=smoothstep(.985,.999,hash2(floor(p*17+float2(-.5,.9)*t)));
        shafts+=dust*.19*_Climate.w*clear*(1-night)*field.r;
        colour+=shafts*float3(1,.86,.54);
        amount+=shafts*.66;
    }
    if(_Passes.w>.5 && _Aurora>0) {
        float ridge=.83+.095*sin(uv.x*7+.09*t)+.042*sin(uv.x*13-.16*t);
        float curtain=exp(-abs(uv.y-ridge)*10)*(.33+.67*valleyNoise(float2(uv.x*67+.35*t,3)));
        colour+=lerp(float3(.04,.97,.56),float3(.43,.2,1),smoothstep(ridge,ridge+.16,uv.y))*curtain*.40*_Aurora;
        amount+=curtain*.39*_Aurora;
    }
    if(_Climate.x*_Climate.w*clear>0 && _Seasons.w<.95) {
        // Sparse drifting pollen, warm summer lights and wind-tossed autumn leaves.
        float autumn=_Seasons.z;
        float2 q=uv*float2(_ScreenParams.x/_ScreenParams.y,1)*9;
        q+=float2(-.14,.11+autumn*.72)*t;
        float2 cell=floor(q);
        float seed=hash2(cell);
        float2 d=frac(q)-.5-.25*sin(float2(.97,1.3)*t+seed*46);
        float glow=night*_Seasons.y;
        float r=length(d*float2(1,1+1.6*autumn));
        float a=(1-smoothstep(.003,.027+.04*autumn+.034*glow,r))*smoothstep(.68,.97,seed);
        a*=(.5+.45*sin(seed*54+t*2))*saturate(1-night+glow);
        colour+=a*lerp(float3(1,.94,.52),float3(1,.41,.035),autumn);
        amount+=a*.85;
    }
    return float4(displayColor(saturate(colour/max(.001,amount))),saturate(amount)*smoothstep(0,2.5,depth));
 }
 ENDCG
 }
 }
}
