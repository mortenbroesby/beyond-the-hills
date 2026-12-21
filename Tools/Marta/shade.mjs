// Bake hemisphere visibility into the colour layer by rasterising depth from evenly distributed directions.
export function shade(g){
 const {position:p,color:c,normal:n}=g.attributes,N=p.count,I=g.index.array,R=640,depth=new Float32Array(R*R),x=new Float32Array(N),y=new Float32Array(N),z=new Float32Array(N),light=new Float32Array(N),total=new Float32Array(N);
 for(let k=0;k<48;k++){
  const h=(k+.5)/24-1, r=Math.sqrt(1-h*h),u=Math.cos(2.39996*k),v=Math.sin(2.39996*k),dx=r*u,dz=r*v;
  for(let i=0;i<N;i++){
   let a=p.getX(i),b=p.getY(i)-2.95,d=p.getZ(i);
   x[i]=R*.5+(a*v-d*u)*92;y[i]=R*.5+(b*r-(a*u+d*v)*h)*92;z[i]=a*dx+b*h+d*dz
  }
  depth.fill(-20)
  for(let f=0;f<I.length;f+=3){
   let i=I[f],j=I[f+1],l=I[f+2],x0=x[i],y0=y[i],z0=z[i],ux=x[j]-x0,uy=y[j]-y0,uz=z[j]-z0,vx=x[l]-x0,vy=y[l]-y0,vz=z[l]-z0,det=ux*vy-uy*vx;
   if(Math.abs(det)<.01)continue
   let x1=Math.ceil(Math.min(x0,x[j],x[l])),x2=Math.max(x0,x[j],x[l]),y1=Math.ceil(Math.min(y0,y[j],y[l])),y2=Math.max(y0,y[j],y[l]);
   for(let b=y1;b<=y2;b++)for(let a=x1;a<=x2;a++){
    let w=((a-x0)*vy-(b-y0)*vx)/det,t=((b-y0)*ux-(a-x0)*uy)/det;
    if(w<0||t<0||w+t>1)continue;
    let id=b*R+a;depth[id]=Math.max(depth[id],z0+w*uz+t*vz)
   }
  }
  for(let i=0;i<N;i++){
   let w=Math.max(0,n.getX(i)*dx+n.getY(i)*h+n.getZ(i)*dz);
   if(!w)continue;
   let d=depth[Math.round(y[i])*R+Math.round(x[i])]-z[i];
   total[i]+=w;light[i]+=d>.022?w/(1+d*1.6):0
  }
 }
 let near=light.map((v,i)=>v/(total[i]||1))
 for(let a=0;a<3;a++){
  let sm=near.slice(),count=new Float32Array(N).fill(1);
  for(let j=0;j<I.length;j+=3)for(let k=0;k<3;k++){
   let i=I[j+k];sm[i]+=near[I[j+(k+1)%3]]+near[I[j+(k+2)%3]];count[i]+=2
  }
  near=sm.map((v,i)=>v/count[i])
 }
 for(let i=0;i<N;i++){
  let a=near[i]*.79;c.setXYZ(i,c.getX(i)*(1-a*.93),c.getY(i)*(1-a),c.getZ(i)*(1-a*1.04))
 }
}
