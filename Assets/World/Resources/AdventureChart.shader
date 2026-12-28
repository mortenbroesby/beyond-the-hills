Shader "Valley/AdventureChart"
{
    Properties { _MainTex("Surveyed cells",2D)="black"{} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _MinGrade;
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float2 _Across, _Down, _North, _Size;
            static const float3 gold=float3(1,.87,.63);
            static const float3 ink=float3(.04,.095,.15);

            float hash21(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1031,.1030,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }

            float grain(float2 p)
            {
                float2 f=frac(p);
                f=f*f*(3-2*f);
                p=floor(p);
                return lerp(lerp(hash21(p),hash21(p+float2(1,0)),f.x),
                            lerp(hash21(p+float2(0,1)),hash21(p+1),f.x),f.y);
            }

            float3 terrain(float2 p,float4 cell)
            {
                float ridge=grain(p*.15+31)+.17*grain(p*.46);
                float detail=grain(p*1.3);
                float3 fog=lerp(float3(.075,.135,.18),float3(.18,.30,.32),ridge);
                float contour=abs(frac(ridge*4)-.5);
                fog+=.065*(1-smoothstep(.01,.08,contour));

                float height=cell.b*255+_MinGrade;
                float relief=saturate(.75*ridge+.25*detail+.065*height);
                float3 land=lerp(float3(.12,.33,.23),float3(.87,.75,.39),relief);
                land*=clamp(1+ddy(height)*.8,.74,1.2);
                float3 river=lerp(float3(.37,.79,.80),float3(.11,.42,.61),cell.g-.2*detail);
                land=lerp(land,gold,smoothstep(.28,.44,cell.g));
                land=lerp(land,river,smoothstep(.43,.58,cell.g));

                // Fetch the nearest cell's E/W/S/N links without blending adjacent bit fields.
                float2 centre=floor(p+.5);
                float edges=round(tex2D(_MainTex,.5+centre*_MainTex_TexelSize.xy).a*255);
                float2 d=p-centre;
                float2 links=fmod(floor(edges/float2(d.x>0 ? 1 : 2,d.y>0 ? 4 : 8)),2);
                float path=min(length(d),min(lerp(1,abs(d.y),links.x),lerp(1,abs(d.x),links.y)));
                land=lerp(land,gold,step(.5,edges)*(1-smoothstep(.19,.36,path)));

                float3 tint=lerp(fog,land,smoothstep(.46,.54,cell.r));
                float edge=abs(cell.r-.5);
                tint=lerp(tint,ink,.65*(1-smoothstep(.13,.25,edge)));
                return lerp(tint,gold,1-smoothstep(.07,.17,edge));
            }

            float4 frag(v2f_img input) : SV_Target
            {
                float2 pixel=float2(input.uv.x,1-input.uv.y)*_Size;
                float2 offset=pixel-.5*_Size;
                float2 p=offset.x*_Across+offset.y*_Down;
                float4 cell=tex2D(_MainTex,.5+p*_MainTex_TexelSize.xy);
                float2 border=abs(p)-.5*(_MainTex_TexelSize.zw-2);
                float edge=max(border.x,border.y);
                float3 tint=lerp(terrain(p,cell),ink,smoothstep(-.2,.2,edge));
                tint=lerp(tint,gold,.65*(1-smoothstep(.04,.35,abs(edge))));

                float2 compass=pixel-32;
                float r=length(compass);
                tint=lerp(tint,gold,.6*(1-smoothstep(.1,.8,abs(r-13))));
                float along=dot(compass,_North);
                float side=dot(compass,float2(_North.y,-_North.x));
                float needle=abs(side)+abs(along)*.32;
                tint=lerp(tint,along>0 ? gold : gold*.55,1-smoothstep(3.2,3.8,needle));
                return float4(tint,1);
            }
            ENDCG
        }
    }
}
