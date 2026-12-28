// Run with Node 22, three@0.174.0 and meshoptimizer@0.24.0 installed here.
import {name,names} from './cast.mjs';
import {execFileSync} from 'node:child_process';
const fitted=new Set(["Runa","Marta","Erik","Liv","Nils","Signe","Ida","Oskar","Freja","Astrid","Ingrid","Leif","Merchant","Alva","Tor","Birk","Rune","Solveig","Surveyor"]);
if(!process.argv[2]){
    for(const i of names.keys()) if(!fitted.has(names[i])) execFileSync(process.execPath,[process.argv[1],String(i)],{stdio:'inherit'});
    process.exit(0);
}
if(fitted.has(name)) throw Error("Build "+name+" with npm run build in Tools/Runa");
const {scene}=await import('./sculpt.mjs');
import {shade} from './shade.mjs';
import {MeshoptSimplifier as simplify} from 'meshoptimizer';
import {mergeGeometries} from 'three/addons/utils/BufferGeometryUtils.js';
import {Color, MathUtils} from 'three';
import {writeFileSync} from 'node:fs';

const pieces=[], weights=[];
scene.traverse(o=>{
    if(!o.isMesh) return;
    const g=o.geometry, tag=o.parent.name, p=g.attributes.position;
    // A material flag in the unused high bit keeps knit dye off the neck and forearms.
    const knit=!o.userData.skin && (tag.startsWith('Oat') || tag.startsWith('Folded'));
    g.deleteAttribute('uv');
    pieces.push(g);
    for(let i=0;i<p.count;i++){
        const x=p.getX(i), y=p.getY(i);
        // ResidentRig.Bone order. Two influences per vertex across each joint.
        const thigh=x<0 ? 2 : 8, shin=thigh+1, boot=thigh+2, arm=thigh+3;
        let a=0,b=0,t=0;
        const blend=(lo,hi)=>MathUtils.smoothstep(y,lo,hi);
        if(tag.startsWith('Marta')) a=b=1;
        if(tag.startsWith('Plait')) { b=1; t=blend(4.08,4.52); }
        if(tag.startsWith('Laced')) a=b=boot;
        if(tag.startsWith('Trousers')){
            if(y>1.92){ a=thigh; t=blend(2.23,2.9); }
            else if(y>1.12){ a=shin; b=thigh; t=blend(1.34,1.9); }
            else { a=boot; b=shin; t=blend(.35,.76); }
        }
        if(tag.startsWith('Folded') || tag.startsWith('Relaxed')){
            if(y>3.74){ a=arm; t=blend(3.89,4.32); }
            else { a=arm+1; b=arm; t=blend(3.33,3.73); }
        }
        weights.push([a | (knit ? 128 : 0),b,Math.round(t*255)]);
    }
});

const body=mergeGeometries(pieces);
shade(body);
const {position,color}=body.attributes;
await simplify.ready;
const [indices]=simplify.simplifyWithAttributes(new Uint32Array(body.index.array),
    position.array,3,color.array,3,[.045,.045,.045],null,14300*3,.024);
const [remap,count]=simplify.compactMesh(indices);
if(count>12000) throw Error('Sculpt exceeds resident vertex budget');
const bytes=Buffer.alloc(8+12*count+2*indices.length);
bytes.writeUInt32LE(count);
bytes.writeUInt32LE(indices.length,4);
for(let i=0;i<remap.length;i++){
    if(remap[i]===0xffffffff) continue;
    const offset=8+12*remap[i];
    const c=new Color().fromBufferAttribute(color,i).convertLinearToSRGB();
    for(let j=0;j<3;j++) bytes.writeInt16LE(Math.round(position.array[3*i+j]*5000),offset+j*2);
    bytes.set([Math.round(c.r*255),Math.round(c.g*255),Math.round(c.b*255),...weights[i]],offset+6);
}
indices.forEach((v,i)=>bytes.writeUInt16LE(v,8+count*12+i*2));
console.log({name,count,triangles:indices.length/3,bytes:bytes.length});
writeFileSync(new URL('../../Assets/Resources/'+name+'.bytes',import.meta.url),bytes);
