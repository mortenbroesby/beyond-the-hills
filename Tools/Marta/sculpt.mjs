import * as T from 'three';
const {sin,cos,PI,pow,abs,sqrt,max,min,exp}=Math, tau=2*PI,V=(...a)=>new T.Vector3(...a),C=c=>new T.Color(c),mix=(c,d,t)=>C(c).lerp(C(d),min(1,max(0,t))), gauss=(x,s)=>exp(-((x/s)**2));
export function sculpt({name,shape,style,hair,red,cream,trim,denim,skin,smileLift,tilt}, headOnly=false){
const marta=name==='Marta', [waist,belly,shoulders,cheek,jaw]=shape;
const blush=0xc55a45,lips=0xad4f40,shadow=0x41201b,leather=0x6a4230,brass=0xc0914a;
const auburn=marta?0x914625:mix(hair,0xffba70,.12), honey=marta?0xb66232:mix(hair,0xffd18a,.25);
const flame=marta?0xce5238:mix(red,0xffca91,.22),darkred=marta?0x822b23:mix(red,0x291e1a,.36);
const wool=marta?0xd6b384:mix(cream,0x39211d,.13);
const scene=new T.Group();scene.name='Marta';
let parent=scene;
const mat=new T.MeshStandardMaterial({roughness:.89,vertexColors:true,side:T.DoubleSide});
function group(name,x=0,y=0,z=0){let obj=new T.Group();obj.name=name;obj.position.set(x,y,z);parent.add(obj);return obj}
function mesh(g,c){
  if(!g.attributes.color){let colors=[],v=g.attributes.position;for(let i=0;i<v.count;i++){let p=V().fromBufferAttribute(v,i),col=C(typeof c=='function'?c(p):c);colors.push(col.r,col.g,col.b)}g.setAttribute('color',new T.Float32BufferAttribute(colors,3))}
  let o=new T.Mesh(g,mat);parent.add(o);return o
}
function egg(x,y,z,a,b,d,c,rot=0,n=20){let o=mesh(new T.SphereGeometry(1,n,Math.ceil(n*.7)),c);o.scale.set(a,b,d);o.position.set(x,y,z);o.rotation.z=rot;return o}
function surface(n,m,fn,wrap=true,flip=false){
 let p=[],col=[],idx=[],w=n+(wrap?0:1);
 for(let j=0;j<=m;j++)for(let i=0;i<w;i++){
   const [x,y,z,c]=fn(i/n,j/m);p.push(x,y,z);const dye=C(c);col.push(dye.r,dye.g,dye.b);
   if(j<m&&i<n){let a=j*w+i,b=j*w+(i+1)%w;idx.push(a,b,a+w,b,b+w,a+w)}
 }
 let g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('color',new T.Float32BufferAttribute(col,3));g.setIndex(flip?idx.reverse():idx);g.computeVertexNormals();return mesh(g)
}
function sample(rows,t){
 let k=min(rows.length-2,Math.floor(t)),f=t-k;
 return rows[k].map((v,i)=>{let a=rows[max(k-1,0)][i],b=rows[k+1][i],d=rows[min(rows.length-1,k+2)][i];return v+.5*f*((b-a)+f*((2*a-5*v+4*b-d)+f*(3*(v-b)+d-a)))})
}
// Sections run from the soles toward the crown. Each holds height, half-width, depth, and offsets.
function loft(rows,c,n=36,res=3,warp=null){
 rows=rows.map(([y,w,d,x=0,z=0])=>[y,w,d,x,z])
 return surface(n,(rows.length-1)*res,(u,v)=>{
   let a=tau*u,[y,w,d,cx,cz]=sample(rows,v*(rows.length-1)), x=cx+max(.0002,w)*sin(a),z=cz+max(.0002,d)*cos(a);
   let col=typeof c=='function'?c(a,y,v):c;
   return warp?warp(x,y,z,a,v,col):[x,y,z,col]
 })
}
function path(points,r,c,n=8,steps=0,flat=1){
 let curve=new T.CatmullRomCurve3(points.map(p=>V(...p))),m=steps||max(7,points.length*3);
 let frames=curve.computeFrenetFrames(m,false);
 return surface(n,m,(u,v)=>{let k=Math.round(m*v),a=tau*u,rad=typeof r=='function'?r(v):r,p=curve.getPointAt(v).addScaledVector(frames.normals[k],cos(a)*rad).addScaledVector(frames.binormals[k],sin(a)*rad*flat);
 return [...p,typeof c=='function'?c(v,a):c]})
}
function taper(r,e=.1){return t=>r*(e+(1-e)*pow(max(0,sin(PI*t)),.54))}
function hoop(x,y,z,w,d,r,c,dy=()=>0){path(Array.from({length:41},(_,i)=>{let a=tau*i/40;return [x+w*sin(a),y+dy(a),z+d*cos(a)]}),r,c,7,64)}
const head=parent=group("Marta • head",.035,5.278,.050);
head.rotation.order="YXZ";head.rotation.set(-.023,.095,tilt);
let profile=[[-.521,.002,.226,.21],[-.508,.079,.322,.047],[-.464,.158,.395,-.091],[-.397,.249,.423,-.206],[-.302,.316,.436,-.291],[-.19,.376,.433,-.387],[-.08,.405,.425,-.447],[.048,.408,.416,-.466],[.154,.419,.443,-.475],[.257,.414,.43,-.46],[.383,.373,.383,-.411],[.484,.297,.305,-.336],[.548,.194,.214,-.239],[.59,.005,.01,-.02]];
function faceRow(y){
 let k=0;while(k<profile.length-2&&profile[k+1][0]<y)k++;
 return sample(profile,k+(y-profile[k][0])/(profile[k+1][0]-profile[k][0]))
}
function feature(x,y){
 let h=abs(x),G=(a,b,w,d)=>gauss(h-a,w)*gauss(y-b,d);
 return .04*G(.21,-.117,.12,.099)-.035*G(.173,.006,.115,.07)+.018*G(.18,.087,.134,.05)
 // The nasal root blends into the brows. Two alar lobes sit behind a gently lifted tip.
 +.046*G(0,-.018,.068,.142)+.027*G(0,-.101,.048,.095)
 +.048*G(0,-.134,.064,.057)+.017*G(0,-.162,.045,.042)
 +.038*G(.069,-.161,.036,.034)-.006*G(.113,-.164,.017,.041)
 +.006*G(0,-.187,.019,.027)-.009*G(.052,-.183,.018,.009)
 +.004*G(.021,-.231,.012,.026)
 +.011*G(0,-.246,.143,.05)-.017*G(.156,-.238,.034,.04)+.015*G(0,-.394,.13,.06)
}
function faceZ(x,y){let [,w,f,b]=faceRow(y),cosine=sqrt(max(0,1-(x/w)**2));return (f+b)*.5+(f-b)*.5*pow(cosine,.80)+feature(x,y)}
surface(144,112,(u,v)=>{
 let y=-.521+1.111*v;
 // Concentrate the facial loops around the nose and the alar rim.
 let local=y+.151;
 y-=.52*local*gauss(local,.109);
 let [,w,f,b]=faceRow(y),a=tau*u;
 a-=.54*sin(a)*gauss(sin(a*.5),.39);
 let x=w*sin(a),z=cos(a)>0?faceZ(x,y):(f+b)*.5+(f-b)*.5*cos(a);
 let tint=mix(skin,0xffcb98,.28*max(0,cos(a)));
 if(cos(a)>0){
 let h=abs(x);
 tint=mix(tint,blush,.67*gauss(h-.237,.127)*gauss(y+.129,.091)+.58*gauss(x,.09)*gauss(y+.141,.065));
 tint=mix(tint,0x96442b,.29*gauss(h-.18,.119)*gauss(y-.038,.053)+.13*gauss(x,.08)*gauss(y+.19,.018)+.26*gauss(h-.055,.02)*gauss(y+.182,.009))
 tint=mix(tint,0xffca99,.38*gauss(x+.009,.032)*gauss(y+.118,.016))
 }
 return [x,y,z,tint]
})
function on(x,y,ofs=.004){return [x,y,faceZ(x,y)+ofs]}
function line2(points,r,c,z=.004){return path(points.map(([x,y])=>on(x,y,z)),r,c)}
for(let s of [-1,1]){
 egg(s*.393,-.115,-.015,.082,.127,.067,skin,-s*.2);
 egg(s*.421,-.112,.028,.045,.086,.029,0xc76c52,-s*.23);
 const eye=(u,v)=>{
  let x=s*(.085+.183*u),b=-.021+.025*u+.005*s,ar=pow(max(0,sin(PI*u)),.76),y=b+ar*(-.035+.086*v);
  return [x,y,faceZ(x,y)+.006+.031*ar*sin(PI*v)]
 };
 surface(56,24,(u,v)=>{
  let [x,y,z]=eye(u,v),dx=x-s*.174+.001,dy=y-.004-.005*s,d=Math.hypot(dx,dy),c=mix(0xffefd7,0xb68970,.4*v**3);
  if(d<.050)c=d>.045?C(0x39211a):d<.024?C(0x251916):mix(0x543322,0xa47639,.44-8*dy+.12*sin(23*Math.atan2(dx,dy)));
  if(Math.hypot(dx+.014,dy-.015)<.011)c=C(0xfff8e6);
  return [x,y,z,c]
 },false,s<0);
 // Give the iris its own surface so it survives simplification in shadow.
 let [ex,ey,ez]=eye(.48,.49);
 egg(ex,ey,ez+.002,.039,.037,.014,0x492c21,0,12);
 egg(ex,ey,ez+.012,.023,.024,.009,0x221b1d,0,10);
 egg(ex-.012,ey+.012,ez+.021,.009,.009,.005,0xfff9d5,0,8);
 for(let j of [0,1]){
  let pts=Array.from({length:18},(_,i)=>{let p=eye(i/17,j);p[2]+=.002;return p});
  path(pts,taper(j?.009:.004),j?shadow:0x9f5039,8,24);
 }
 line2([[.085,.039],[.14,.063],[.212,.067],[.26,.046]].map(([x,y])=>[s*x,y+.005*s]),taper(.0037),0xb7694f);
 let brow=[[.065,.154],[.126,.15],[.205,.146],[.254,.132],[.31,.093]].map(([x,y],i)=>on(s*x,y+s*(.01-.004*i)+(!marta?tilt*(i-2)*.24:0),.009));
 path(brow,t=>.018*(.55+.45*sin(tau*t*.72))*(1-.83*t**5),marta?0x6a321c:hair,10,26);
 surface(16,6,(u,v)=>{
   let x=s*(.033+.042*u), arch=sin(u*PI), y=-.185+.003*u+arch*(.008*v+.005);
   return [...on(x,y,.002),mix(0x743c30,0xc26c4f,.42*(1-arch)+v*.2)]
 },false,s<0)
 for(let i=0;i<17;i++){let x=s*(.113+.184*((i*19%23)/23)),y=-.085-.072*((i*7%19)/19)+.009*s;
 let r=.0037+.002*((i*13)%7)/7;egg(...on(x,y,.002),r,r,r,0xbb7452,0,6)}
}
function smile(u){return -.284+smileLift*u*u+.01*u}
for(let s of [-1,1])surface(42,9,(u,v)=>{let t=2*u-1,x=t*.15,y=smile(t)+s*(s>0?.024-.007*gauss(t,.15):.037)*(1-t*t)*v;return [...on(x,y,.012+.011*(1-t*t)*sin(v*PI)),mix(s>0?0x9e3f34:0xd96554,skin,v*v*.52)]},false,s<0)
line2(Array.from({length:19},(_,i)=>[.149*(i-9)/9,smile((i-9)/9)]),taper(.009,.25),0x773323,.017)

// Swept ribbons of hair with painted strands
function lock(points,r,c=hair){
 path(points,t=>r*(.09+.91*pow(max(0,sin(PI*t)),.54)),(t,a)=>mix(c,honey,.15+.19*sin(a*5+t*4)+.17*sin(8*a+t*7)+.13*sin(t*PI)),16,32,.81)
}
// Cover the crown even when no scarf hides the part.
egg(0,.254,-.014,.457,.392,.496,hair,0,32);
egg(0,-.045,-.283,.392,.417,.302,hair);
for(let s of [-1,1]){
 for(let j=0;j<4;j++){
  let b=.056*j;
  lock([[.09,.39+b*.55,.27-b],[s*.264,.37-b*.22,.333-b],[s*.387,.24-b*.29,.21-b],[s*.432,.02,.08-b],[s*.413,-.07,-.046-b],[s*.302,-.28,-.38]],.072,j%2?hair:auburn)
 }
 lock([[s*.292,.279,.3],[s*.384,.119,.201],[s*.36,-.012,.194],[s*.35,-.118,.209],[s*.383,-.204,.155]],.043)
 lock([[s*.348,.207,.19],[s*.385,.069,.189],[s*.434,-.058,.151],[s*.413,-.176,.128],[s*.442,-.299,.173],[s*.411,-.328,.177]],.016,auburn)
 lock([[s*.35,.055,-.161],[s*.415,-.165,-.139],[s*.354,-.337,-.204],[s*.282,-.525,-.316],[s*.207,-.622,-.24]],.065)
}
lock([[.11,.366,.291],[.079,.383,.369],[-.016,.356,.446],[-.155,.253,.441],[-.281,.218,.36],[-.371,.077,.256],[-.426,.029,.168]],.075,auburn)
lock([[.111,.39,.273],[-.055,.459,.37],[-.238,.326,.385],[-.335,.259,.26],[-.405,.22,.141]],.076)
lock([[.071,.348,.383],[-.039,.271,.456],[-.187,.216,.423],[-.28,.182,.374],[-.361,.088,.29]],.025)
lock([[.063,.318,.341],[.15,.338,.422],[.248,.279,.373],[.335,.196,.275],[.422,.146,.094]],.069,auburn)
lock([[.061,.355,.372],[.145,.285,.435],[.223,.232,.384],[.289,.254,.357],[.377,.204,.239]],.024)
lock([[.17,.302,.393],[.263,.188,.359],[.372,.142,.294],[.459,.104,.298],[.474,.018,.304],[.456,-.029,.302]],.014,auburn)
if(style==='bun'){
 for(let j=-1;j<2;j++)lock([[-.39,.025,-.156],[-.32,.19+j*.085,-.361],[-.1,.24+j*.10,-.499],[.05,.26,-.53]],.095,auburn);
 egg(.02,.30,-.46,.304,.294,.265,hair);
 for(let i=0;i<5;i++) egg(.026,i*.05+.237,-.49,.31-i*.013,.045,.243,auburn,i*.16);
}
if(style==='bob'||style==='curls'||style==='tail'){
 for(let j=0;j<13;j++){
  const a=1.12+j*.34, curl=style==='curls';
  const x=.39*sin(a),z=.392*cos(a)-.042;
  egg(x,curl?.065:-.088,z,curl?.175:.123,curl?.26:.397,.159,j%3?hair:auburn,.21*sin(a))
  if(curl)egg(x,-.151+.062*cos(5*a),z,.148,.169,.145,hair)
 }
 if(style==='tail')egg(-.02,-.26,-.527,.203,.433,.148,hair,.14);
}
if(style==='beard'||style==='cap'||style==='whiskers'){
 // Turned-back knitted hat with a ribbed welt.
 loft([[.19,.483,.507,0,-.04],[.295,.517,.534,0,-.054],[.49,.452,.481,.024,-.07],[.674,.283,.323,.078,-.103],[.72,.004,.004,.127,-.12]],red,48);
 loft([[.181,.481,.52,0,-.047],[.204,.532,.541,0,-.051],[.319,.526,.55,0,-.054],[.345,.505,.523,0,-.053]],a=>mix(red,flame,.34+.21*cos(a*36)),84);
 if(style==='beard'){
  egg(0,-.422,.183,.343,.302,.227,hair)
  for(let s of [-1,1]) for(let i=0;i<4;i++) egg(s*(.313-i*.056),-.333-i*.068,.19+i*.04,.091,.224,.108,i%2?hair:auburn,-s*.34);
 }
 if(style!=='cap')for(let s of [-1,1])
  lock([[0,-.227,.48],[s*.077,-.218,.484],[s*.189,-.266,.436],[s*.271,-.255,.364]],.059,hair);
}
if(style==='scarf'){
// Sloped linen scarf, gathered behind the ear line
function cap(a,v){
 let c=cos(a),s=sin(a),w=(.549+.014*sin(7*a+4*v)+.009*cos(13*a-6*v))*cos(v*PI*.5);
 let y0=-.037+.482*c;
 let y=y0+(.703-y0)*sin(PI*v*.5);
 return [w*s,y,(.582*c-.080-.029*(1-c))*cos(PI*v*.5)-.088*v]
}
surface(84,34,(u,v)=>[...cap(u*tau,v),mix(red,flame,.24+.25*sin(5*u*tau+v*2)+.18*sin(u*tau*13-v*6))])
for(let i of [0,.056])path(Array.from({length:61},(_,j)=>cap(j*tau/60,i)),i?.006:.026,i?0xe07652:red,8,90)
egg(.032,-.376,-.536,.186,.126,.118,darkred,-.23)
for(let s of [-1,1]){
 let a=s*.275;
 surface(10,24,(u,t)=>{
 let x=.032+a*t+(u-.5)*(.074+.18*sin(PI*t)),z=-.546-.149*sin(PI*t*.75)+.034*sin(t*7+u*5);
 return [x,-.373-t*(.39+s*.068)+.107*(u-.5)*t,z,mix(darkred,flame,.49+.23*sin(u*8+t*4))]
 },false)
}
}
if(headOnly) return head;
parent=scene;

// Torso and ribbed knit
parent=group("Oat wool and yoke")
loft([[4.43,.235,.221,0,-.01],[4.62,.206,.187,0,.005],[4.85,.178,.168,.01,.025],[5.16,.228,.186,.035,.01]],(a,y)=>mix(skin,0x964934,gauss(y-4.9,.13)*.56)).userData.skin=true
const knit=(a,y,v)=>mix(cream,trim,.043*(1+sin(a*39))+.065*cos(a*7)+.21*gauss(y-3.57,.026))
let warp=(x,y,z,a,v,c)=>{
 let w=1+.016*sin(a*7+v*5)+.011*cos(a*11-v*10)
 let yy=y+.036*x+.015*sin(a*4+v*7)*gauss(y-3.69,.15)
 return [x*w,yy,z*w,c]
}
loft([[3.47,.378,.262,-.043],[3.5,.409,.281,-.043],[3.577,.398,.273,-.042],[3.629,.45,.318,-.04],[3.708,.427,.291,-.042],[3.809,.415,.291,-.032],[4.015,.468,.335,-.015,.022],[4.16,.49,.346,-.007,.034],[4.316,.519,.299,0,.024],[4.43,.547,.255],[4.506,.447,.232],[4.594,.256,.214],[4.625,.212,.188]],knit,116,4,warp)
function yoke(a,v){
 let q=v*.57+.11,front=cos(a),width=.572-q*.45,depth=.355-q*.198;
 return [width*sin(a),4.278+q*.53-.135*front*front+.04*sin(a),(.044+.345*front)*(1-q*.42)]
}
// Jacquard follows the garment surface
function jersey(a,v){
 let y=4.144+v*.34+.041*sin(a)**2;
 let rows=[[4.015,.468,.335,-.015,.022],[4.16,.49,.346,-.007,.034],[4.316,.519,.299,0,.024],[4.43,.547,.255,0,0],[4.506,.447,.232,0,0],[4.594,.256,.214,0,0]];
 let t=y<4.316?(y-4.16)/.156:y<4.43?1+(y-4.316)/.114:2+(y-4.43)/.076
 let [h,w,d,x,z]=sample(rows,1+t);
 return warp(x+(w+.004)*sin(a),h,z+(d+.004)*cos(a),a,(7+t)/12,trim)
}
for(let a0 of [0,PI]){
 surface(156,5,(u,v)=>{let a=a0+(u-.5)*2.29;return jersey(a,.46+.216*(Math.acos(cos(16*a))/PI-.5)*2+(v-.5)*.177)},false)
}
loft([[4.533,.242,.212],[4.561,.266,.221],[4.676,.247,.211],[4.7,.224,.201],[4.681,.183,.16]],(a,y)=>mix(cream,trim,.10+.13*cos(a*37)),148,3,(x,y,z,a,v,c)=>[x*(1+.013*cos(37*a)),y-.045*cos(a),z*(1+.013*cos(37*a)),c])
// Waist, hips and leather belt
parent=scene;parent=group("Trousers • tailored")
const blue=(a,y)=>mix(denim,0x252336,.16+.12*cos(5*a+y*4)+.09*sin(8*a-y*8))
loft([[2.689,.005,.005,-.045],[2.737,.295,.178,-.044],[2.9,.51,.305,-.05,-.015],[3.128,.555,.355,-.06,-.016],[3.267,.482,.328,-.051],[3.385,.405,.292,-.047],[3.487,.386,.267,-.043]],blue,68,4)
loft([[3.343,.436,.317,-.046],[3.36,.453,.32,-.046],[3.48,.415,.305,-.046],[3.51,.405,.294,-.045]],(a,y)=>mix(leather,0x2a1812,.18+.15*cos(9*a)),66,2,(x,y,z,a,v,c)=>[x,y-.054*x,z,c])
for(let i of [0,1])hoop(-.046,3.357+i*.122,0,.453-i*.039,.322-.017*i,.011,0x40241b,a=>-.024*sin(a))
path([[-.089,3.364,.326],[.057,3.358,.32],[.062,3.48,.3],[-.094,3.488,.32],[-.089,3.364,.326]],.016,brass,8,36)
path([[.065,3.417,.329],[-.018,3.42,.34]],.009,brass)
for(let i of [0,1,2])egg(-.15-i*.056,3.43,.304-i*.014,.01,.01,.009,0x231911)
for(let a of [-2.4,-1.23,-.64,.63,1.27,2.38]){
 let x=sin(a),z=cos(a);
 path([[-.046+x*.47,3.312-x*.018,z*.338],[-.046+x*.448,3.414-x*.018,z*.325],[-.046+x*.411,3.526-x*.018,z*.308]],.037,denim,10,9,.85)
}
for(let s of [-1,1]){
 let k=s<0?-1:1,hip=s*.26-.055,knee=s<0?-.467:.247,foot=s<0?-.702:.298,z=s<0?.125:-.054;
 let legs=[[.665,.122,.129,foot,z],[.791,.153,.149,foot,z],[.87,.202,.192,foot,z],[.919,.177,.176,foot-.012*s,z],[1.014,.217,.217,foot-.028*s,z],[1.174,.227,.217,foot*.75+knee*.25,z],[1.397,.24,.215,foot*.59+knee*.41,z+.014],[1.662,.214,.21,knee,z+.082],[1.752,.229,.22,knee,z+.093],[1.863,.247,.236,knee,z+.074],[1.945,.244,.24,knee,z+.064],[2.109,.275,.26,knee*.77+hip*.23,z+.044],[2.41,.295,.286,hip*.61+knee*.39,z*.58+.014],[2.724,.32,.326,hip,z*.16],[2.93,.305,.343,hip-.009*s,z*.05],[3.087,.282,.312,hip-.014*s,0],[3.238,.196,.222,hip-.03*s,0]]
 loft(legs,blue,52,4,(x,y,z,a,v,c)=>{
  let w=.014*sin(a*6+y*4)+.024*sin(a*3+29*y)*gauss(y-1.11,.24)+.016*sin(3*a+22*y)*gauss(y-1.88,.18);
  return [x+w*sin(a),y+.034*sin(2*a+.41)*gauss(y-1.17,.23)+.045*sin(a)*gauss(y-1.86,.13),z+w*cos(a),mix(c,0x1b1924,max(0,-w)*5)]
 })
 path([[s*.188-.05,3.33,.289],[s*.35-.052,3.192,.254],[s*.504-.06,3.095,.154],[s*.536-.06,3.048,.081]],.012,0x37323c)
 const smoothstep=(x,a,b)=>{let v=max(0,min(1,(x-a)/(b-a)));return v*v*(3-2*v)};
 const prev=parent;parent=group("Laced boot",foot,0,z);parent.rotation.y=s<0?-.395:.214
 // A shoe last, sampled from the tip back to the heel. Inner arch narrower than the outer edge.
 const last=[[0,1],[.41,.954],[.74,.834],[.935,.646],[1,.435],[.98,.202],[.865,-.004],[.767,-.207],[.775,-.445],[.789,-.679],[.683,-.884],[.41,-.976],[0,-1]]
 function around(u){
  let k=u<.5?1:-1;let [w,d]=sample(last,Math.min(u,1-u)*24);
  let inner=s*k<0,arch=gauss(d+.185,.26);
  return [k*w*(1-(inner?.13:.015)*arch)-s*.077*max(0,d),d]
 }
 function roll(z){return .046*gauss(z-.093,.124)+.031*max(0,(z-.349)/.224)**2}
 const outsole=0x382723,welt=0x956241
 let br=[[0,.001],[0,.58],[.002,.96],[.011,1],[.033,1],[.039,.99],[.045,.997],[.061,.994],[.065,.966],[.065,.81],[.065,.2],[.065,.001]]
 surface(64,27,(u,v)=>{
   let [h,l]=sample(br,v*(br.length-1)),[w,d]=around(u),zz=.171+.393*d*l;
   let y=h+roll(zz)+.042*(1-smoothstep(zz,-.06,.104))
   return [w*.186*l,y,zz,v<.58?outsole:v<.71?0x593725:welt]
 })
 // A separate heel with a straight breast and a softly rounded back.
 let hh=[[0,.004],[.002,.897],[.008,.979],[.024,.985],[.038,.998],[.069,1],[.072,.001]]
 surface(56,18,(u,v)=>{
   let [y,l]=sample(hh,v*6),a=tau*u,round=t=>Math.sign(t)*abs(t)**.64;
   return [.139*round(sin(a))*l,y,-.101+.119*round(cos(a))*l,v<.52?0x302525:0x503226]
 })
 // Toe cap, flex line over the ball, sloping instep and gently pinched ankles.
 const upper=[[.052,.178,.548,-.209],[.087,.177,.548,-.209],[.128,.175,.527,-.207],[.168,.171,.465,-.204],[.193,.168,.376,-.198],[.212,.163,.321,-.19],[.259,.158,.264,-.179],[.312,.153,.215,-.164],[.386,.145,.164,-.154],[.448,.136,.143,-.156],[.497,.151,.149,-.159],[.544,.142,.141,-.147],[.585,.153,.147,-.151],[.637,.148,.152,-.165],[.735,.164,.161,-.166],[.788,.169,.17,-.17],[.808,.163,.159,-.164],[.808,.135,.133,-.139]]
 const upperAt=(u,v)=>{
  let [y,w,f,b]=sample(upper,v),[xx,d]=around(u),a=u*tau,fade=1-smoothstep(y,.125,.36);
  let x=w*(fade*xx+(1-fade)*sin(a)),zz=(f+b)/2+(f-b)/2*(d*fade+cos(a)*(1-fade));
  y+=roll(zz)*fade+.042*(1-smoothstep(zz,-.06,.104))*fade;
  y+=.022*cos(a)*gauss(y-.59,.137)+.012*sin(a*3+1)*gauss(y-.49,.11)
  let c=mix(0x96603b,0x522f21,.35+.21*cos(a*3+.4)+.2*gauss(y-.46,.041)+.18*gauss(y-.55,.033));
  if(zz>.33)c=mix(c,0xad7246,.23);
  return [x,y,zz,c]
 }
 surface(72,68,(u,v)=>upperAt(u,v*17))
 hoop(0,.749,-.004,.166,.166,.016,0x513220)
 hoop(0,.779,-.004,.172,.17,.025,0x69432b)
 for(let f of [-1,1]){
  const seam=(a,h)=>{let [x,y,z]=upperAt(f==1?a:1-a,h);return [x*1.012,y+.002,z*1.01]}
  path([seam(.184,.48),seam(.195,3),seam(.22,5),seam(.256,7),seam(.277,9),seam(.275,12),seam(.27,14)],.006,0x57311c)
  path([seam(.354,.2),seam(.352,3),seam(.361,5),seam(.367,7),seam(.353,10),seam(.348,13),seam(.351,14)],.005,0xb47c50)
 }
 // The cap curves down to the welt at the sides.
 let cap=[];
 for(let i=0;i<=24;i++){
   let f=(i-12)/12, u=.193*f;
   let [x,y,z]=upperAt(u<0?1+u:u,4.52-3.71*pow(abs(f),2.8));
   cap.push([x*1.019,y+.004,z+.005])
 }
 path(cap,.004,0x552f1e,6,40)
 for(let j=0;j<20;j++){
   let k=Math.round(j*24/20);
   path([cap[k],cap[k+1]],.0019,0xc6986c,5,2)
 }
 const tongue=[[.246,.307],[.302,.253],[.357,.204],[.423,.165],[.493,.158],[.568,.156],[.644,.164],[.714,.171]]
 for(let j=0;j<tongue.length-1;j++){
  const [y0,z0]=tongue[j],[y1,z1]=tongue[j+1];
  for(let f of [-1,1]){
    let x=f*(.074+.014*gauss(j,2));
    egg(x,y0,z0-.022,.022,.02,.016,0x4a2c20,0,9);
    egg(x,y0+.003,z0-.014,.015,.015,.012,brass,0,9);
    path([[x,y0+.003,z0-.012],[0,(y0+y1)/2+.008,(z0+z1)/2+.012*f],[-x,y1+.003,z1-.012]],.008,0xb68b5b,7,9)
  }
 }
 parent=prev

}
parent=scene;

parent=group("Folded sleeves and hands")
for(let s of [-1,1]){
 let side=s>0, X=side?.892:-.855,Y=side?2.978:2.89,Z=side?.225:.185;
 const forearm=[[Y-.031,.055,.061,X,Z],[Y+.11,.088,.097,X-.018*s,Z-.017],[Y+.29,.113,.124,X-.063*s,Z-.067],[Y+.49,.147,.145,s*.764,.061],[3.77,.141,.129,s*.714,-.028],[3.866,.084,.085,s*.69,-.051]]
 loft(forearm,(a,y)=>mix(skin,0xb46042,.36*gauss(y-3.49,.098)+.11*sin(2*a)),26,4).userData.skin=true
 let fold=side?.017:-.018,dx=side?.019:-.005;
 let sleeve=[[3.495,.146,.144,.737,.049],[3.503,.201,.183,.737,.05],[3.546,.229,.207,.736,.045],[3.61,.224,.198,.736,.035],[3.664,.19,.175,.734,.03],[3.708,.19,.186,.734,.021],[3.754,.209,.198,.722,.01],[3.815,.174,.179,.703,-.01],[3.855,.2,.202,.695,-.024],[3.931,.193,.196,.664,-.017],[4.11,.185,.199,.604,-.011],[4.299,.187,.209,.506,-.007],[4.4,.175,.18,.437,0],[4.489,.117,.123,.412,0],[4.516,.02,.012,.399,0]]
 loft(sleeve.map(([y,w,d,x,z])=>[y+fold*max(0,4.4-y),w,d,s*x+dx*max(0,4.4-y),z]),(a,y,v)=>mix(cream,trim,.043*(1+sin(a*39))+.29*gauss(v-.354,.052)+.2*gauss(v-.51,.03)+.20*gauss(v-.625,.024)),72,3,(x,y,z,a,v,c)=>[x,y-.033*s*sin(a)*gauss(y-3.68,.37)+.027*sin(a*2+v*9),z,c])
 let hand=parent;parent=group("Relaxed palm",X,Y,Z);parent.rotation.y=-s*.32;parent.rotation.z=s*.087;
 loft([[-.141,.053,.11,.015*s,.012],[-.086,.072,.126,.016*s,0],[.022,.069,.119],[.131,.087,.089,-s*.005,-.014],[.177,.08,.08,-s*.014,-.02]],p=>mix(skin,blush,.12+.07*cos(p)),24,3)
 for(let j=0;j<4;j++){
  const z=-.087+j*.057,h=[.149,.202,.219,.182][j],r=[.025,.028,.03,.029][j],x=.023*s;
  let pts=[[x,-.077,z],[x+.013*s,-.145,z],[x-.012*s,-.103-h*.64,z+.004],[x-.068*s,-.096-h*.92,z+.011],[x-.086*s,-.096-h,z+.018]];
  path(pts,t=>r*(.94+.08*cos(t*PI*5)-.38*t**7),mix(skin,blush,.105),10,14)
  egg(...pts[4],r*.72,r*.74,r*.74,skin,0,9)
 }
 path([[-.008*s,.052,.056],[-.047*s,.003,.121],[-.091*s,-.07,.156],[-.098*s,-.139,.165]],t=>.053-.022*t,skin,12,16)
 egg(-.098*s,-.139,.165,.031,.036,.03,skin)
 parent=hand;
}
if(style==="scarf"){
parent=scene;parent=group("Plait")
lock([[.226,4.994,-.312],[.308,4.806,-.226],[.34,4.604,.004],[.328,4.573,.213],[.31,4.521,.265]],.133)
for(let i=0;i<10;i++){
 let t=i/10,x=.313+.088*t,y=4.574-t*.765,z=.238+.077*sin(t*PI)+.094*t,s=i%2==0?1:-1,w=.111-.036*t;
 let ps=[[x-.46*w*s,y+.089,z-.031],[x+.25*w*s,y+.055,z+.02],[x+.53*w*s,y+.012,z+.024],[x+.34*w*s,y-.035,z+.059],[x-.45*w*s,y-.104,z+.083],[x-.64*w*s,y-.14,z+.008]];
 lock(ps,w*.74,i%2?auburn:0x813819)
}
egg(.399,3.8,.356,.072,.043,.066,leather,-.19)
for(let i=0;i<5;i++){
 let f=(i-2)/2;
 lock([[.396+f*.023,3.806,.365],[.429+f*.048,3.712,.389-f*.036],[.438+f*.067,3.612,.38],[.411+f*.086,3.53+f*.031,.36]],.041,i%2?auburn:hair)
}
}
parent=scene;

// Shorten between the hips and the knee. Keep the boots, hand grip, face and upper torso intact.
scene.updateMatrixWorld(true)
scene.traverse(o=>{
 if(!o.isMesh)return
 o.geometry.applyMatrix4(o.matrixWorld);
 const pos=o.geometry.attributes.position
 for(let i=0;i<pos.count;i++){
   let x=pos.getX(i),y=pos.getY(i),z=pos.getZ(i);
   const tag=o.parent.name;
   if(tag.startsWith("Marta")){
     x=.035+(x-.035)*(cheek+(jaw-cheek)*T.MathUtils.smoothstep(5.24-y,0,.52));
     z*=1+(cheek-1)*.52;
   } else if(tag.startsWith("Oat")||tag.startsWith("Trousers")||tag==="Plait"){
     const middle=T.MathUtils.smoothstep(y,2.4,3.46)*(1-T.MathUtils.smoothstep(y,3.81,4.49));
     x*=1+(waist-1)*middle+(shoulders-1)*gauss(y-4.25,.285);
     z+=.10*(belly-1)*middle;
     z*=1+(belly-1)*middle+(shoulders-1)*.4*gauss(y-4.25,.32);
   } else if(tag.startsWith("Folded")||tag.startsWith("Relaxed")){
     x+=Math.sign(x)*((shoulders-1)*.43*gauss(y-4.1,.42)+(waist-1)*.28*gauss(y-3.45,.47));
   }
   pos.setXYZ(i,x,y-.215*min(1,max(0,(y-1.18)/1.44)),z)
 }
 o.geometry.computeVertexNormals();
 o.matrixAutoUpdate=false;o.matrix.identity()
})
scene.traverse(o=>{if(!o.isGroup)return;o.position.set(0,0,0);o.rotation.set(0,0,0)})

return scene;
}
