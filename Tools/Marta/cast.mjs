// Stable face order, followed by the two indoor hosts and a study for the next arrival.
// Waist, belly, shoulders, cheek width, chin width. The boots and grasp stay anchored.
const compact=[1,1,1,1,1], round=[1.36,1.51,1.11,1.14,1.14],
      broad=[1.17,1.13,1.28,1.09,1.31], long=[.92,.94,.98,.95,.94];
// Name, build, hairstyle, hair, headwear, knit, yoke, trousers, complexion, smile, head tilt.
const cast=[
 ['Marta',compact,'scarf',0x6f311b,0xb33e2c,0xe4c49b,0x88553a,0x495068,0xe59a71,.029,-.046],
 ['Liv',round,'bun',0xba8956,0x803945,0x903d46,0xffdb9e,0x433745,0xd78f66,.060,.064],
 ['Erik',broad,'beard',0x593320,0x923426,0x35586b,0xb5c4ba,0x5c4232,0xbc7652,.014,-.028],
 ['Signe',long,'bob',0x38252a,0x355850,0x38695d,0xeeb26c,0x373746,0x975236,.046,.078],
 ['Nils',round,'whiskers',0xafa398,0x305453,0xc28336,0x6d3824,0x5a4136,0xe19a76,.038,-.012],
 ['Ida',compact,'curls',0xbb672b,0x5d713d,0x6a8548,0xffe6a3,0x733e34,0xd28359,.076,-.086],
 ['Oskar',long,'cap',0x82421e,0x965328,0xbeab7c,0x734423,0x405769,0xc7835f,.009,.021],
 ['Freja',broad,'scarf',0x41231d,0x275659,0x315e58,0xffdbc2,0x57413e,0xd89777,.048,-.07],
 ['Astrid',round,'curls',0xe3aa52,0x773b31,0xb54c32,0xffeca8,0x354858,0xc48559,.058,-.07],
 ['Runa',compact,'tail',0x582e20,0xab3430,0x235556,0xc08b43,0x32455e,0xc98e66,.022,.005],
 ['Surveyor',long,'bun',0x705048,0x50516a,0x465b74,0xdbbc8b,0x684832,0xcf8655,.012,.02],
 ['Merchant',broad,'whiskers',0x47241d,0x613348,0x88405a,0xe4b55c,0x413947,0x965b41,.042,.06],
];
export const names=cast.map(([name])=>name);
const index=Number(process.argv[2]||0);
export const [name,shape,style,hair,red,cream,trim,denim,skin,smileLift,tilt]=cast[index];
