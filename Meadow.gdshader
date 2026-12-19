shader_type spatial;
render_mode unshaded, cull_disabled;
uniform float flow = 0.0;
uniform sampler2D meadow : source_color, repeat_enable, filter_linear_mipmap;
varying vec3 ground;
void vertex(){ ground=VERTEX; }
float path(vec2 p,vec2 a,vec2 b){
 vec2 v=b-a;
 return length(p-a-v*clamp(dot(p-a,v)/dot(v,v),0.,1.));
}
float hash(vec2 p){
 return fract(sin(dot(p,vec2(43.2,15.95)))*4375.);
}
void fragment(){
 vec2 p=ground.xz;
 vec3 grass=texture(meadow,p/8.).rgb;
 float road=min(min(path(p,vec2(-7,0),vec2(-3,2)),path(p,vec2(-3,2),vec2(0,1))),
                min(path(p,vec2(0,1),vec2(6,-2)),path(p,vec2(0,1),vec2(5,4))));
 // Worn aprons from the delivery gates to the offset door thresholds.
 road=min(road,min(path(p,vec2(6,-2),vec2(6.75,-2.75)),path(p,vec2(5,4),vec2(5.75,3.25))));
 float grit=hash(floor(p*34.));
 float edge=grass.g*.31+grit*.08+.055*sin(p.x*4.);
 vec3 dust=vec3(.86,.56,.27)*(.59+grit*.37+grass.r*.27);
 float shade=.83+.12*sin(p.x*1.3+p.y*.63)+.09*sin(p.y*1.7);
 vec3 land=mix(dust,grass*vec3(.92,.9,1.15)*shade,smoothstep(.22,.40,road-edge));
 float river=length(vec2(p.x+1.85+sin(p.y*.7)*.55,max(0.,p.y+.87)));
 river=min(river,path(p,vec2(-1.85,-.87),vec2(-.55,.18)) * 1.48);
 float wave=sin(p.y*24.+flow*2.7+sin(p.x*17.+flow));
 vec3 water=mix(vec3(.016,.16,.22),vec3(.06,.48,.5),river+wave*.1);
 water+=vec3(.46,.64,.65)*step(.961,wave)*step(.51,grit);
 land=mix(water,land,smoothstep(.68,.81,river-grit*.08));
 ALBEDO=land;
}
