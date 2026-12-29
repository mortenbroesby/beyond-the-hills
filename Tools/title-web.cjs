// Fresh profile, ordinary title. Coordinates are CSS pixels at the two test sizes.
function title(page,phone,click) {
  const x=phone?195:243
  return {
    async load() {
      await page.goto('http://127.0.0.1:8819/')
      await page.waitForFunction(()=>{
        const canvas=document.querySelector('canvas')
        return canvas?.valleyReady && !canvas.inert && !document.querySelector('output')
      },null,{timeout:180000})
      // The title consumes the first press while the landscape is fading in.
      // Empty sky is safe to press even on reload with reduced motion enabled.
      await click(30,80)
    },
    settings:()=>click(x,phone?766:492),
    play:()=>click(x,phone?702:411)
  }
}

// Read rendered controls without exposing player state to the browser.
async function pixels(page,png) {
  return page.evaluate(async data=>{
    const img=new Image()
    img.src='data:image/png;base64,'+data
    await img.decode()
    const canvas=document.createElement('canvas')
    canvas.width=img.width
    canvas.height=img.height
    const ctx=canvas.getContext('2d')
    ctx.drawImage(img,0,0)
    return Array.from(ctx.getImageData(0,0,img.width,img.height).data)
  },png.toString('base64'))
}

function controls(page) {
  const mask=async (png,test)=>{
    const data=await pixels(page,png)
    const result=[]
    for(let i=0;i<data.length;i+=4) result.push(test(data[i],data[i+1],data[i+2]))
    return result
  }
  const ink=png=>mask(png,(r,g)=>r>165 && g>165)
  const fraction=bits=>bits.filter(Boolean).length/bits.length
  const navy=async png=>fraction(await mask(png,(r,g,b)=>r<70 && b>r+22 && b>g))
  const headingVisible=async png=>await navy(png)>.55 && fraction(await ink(png))>.03
  const similar=(expected,actual)=>{
    const count=expected.filter(Boolean).length
    return count>0 && expected.filter((pixel,i)=>pixel!==actual[i]).length<count*.2
  }
  return {mask,ink,fraction,navy,headingVisible,similar}
}

module.exports={title,controls}
