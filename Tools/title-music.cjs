// Run against a packaged Web build on loopback. Let the loading UI disappear first.
const {chromium}=require('playwright-core')
const assert=require('node:assert/strict')
const base=process.argv[2] || 'http://127.0.0.1:8819/'
const output=process.argv[3] || 'Builds/TitleMusic'
async function check(){
  const browser=await chromium.launch({channel:'chrome',args:['--enable-unsafe-swiftshader','--autoplay-policy=document-user-activation-required']})
  try{
    const page=await browser.newPage({viewport:{width:390,height:844},isMobile:true,hasTouch:true,serviceWorkers:'block'})
    page.setDefaultTimeout(90000)
    const errors=[]
    page.on('pageerror',e=>errors.push(e.message))
    await page.addInitScript(()=>{
      window.contexts=[]
      // Sample actual Web Audio starts. Two village pieces share a duration.
      window.scores=[]
      const start=AudioBufferSourceNode.prototype.start
      AudioBufferSourceNode.prototype.start=function(...args){
        if(this.buffer && this.buffer.duration>50){
          const data=this.buffer.getChannelData(0)
          scores.push([this.buffer.duration,...[1,2,3].map(i=>data[i*this.buffer.sampleRate])])
        }
        return start.apply(this,args)
      }
      window.AudioContext=class extends AudioContext {
        constructor(...args){super(...args);contexts.push(this)}
      }
    })
    // Playwright's DOM queries can grant transient user activation.
    const cdp=await page.context().newCDPSession(page)
    async function read(expression){
      const {result}=await cdp.send('Runtime.evaluate',{expression,userGesture:false,returnByValue:true})
      return result.value
    }
    async function ready(name){
      await page.goto(base,{waitUntil:'domcontentloaded'})
      for(let i=0;i<180 && await read("!!document.querySelector('output')");i++)
        await page.waitForTimeout(500)
      assert.equal(await read("!!document.querySelector('output')"),false)
      await page.waitForTimeout(1200)
      assert.equal(await read('navigator.userActivation.hasBeenActive'),false)
      assert.equal(await read('scores.length'),0)
      assert(await read("contexts.some(c=>c.state==='suspended')"))
      const shot=await cdp.send('Page.captureScreenshot',{
        captureBeyondViewport:true,clip:{x:0,y:0,width:390,height:844,scale:1}
      })
      const fs=require('node:fs')
      fs.mkdirSync(output,{recursive:true})
      fs.writeFileSync(output+'/'+name+'.png',Buffer.from(shot.data,'base64'))
    }
    const choice=()=>read("localStorage.getItem('valley-music:'+location.pathname)")
    const tap=async()=>{
      await page.touchscreen.tap(195,774)
      await page.waitForTimeout(900)
    }
    await ready('blocked')
    assert.equal(await choice(),'1')
    await tap()
    assert.equal(await choice(),'1','Unlock must not mute')
    assert(await page.evaluate(()=>contexts.some(c=>c.state==='running')))
    await page.waitForFunction(()=>scores.some(([seconds])=>seconds>68))
    await page.screenshot({path:output+'/playing.png'})
    await tap()
    assert.equal(await choice(),'0','Mute directly on the ready title')
    await ready('muted')
    assert.equal(await choice(),'0')
    await tap()
    assert.equal(await choice(),'1')
    await page.waitForFunction(()=>scores.some(([seconds])=>seconds>68))
    for(const [width,height] of [[844,390],[1280,720]]){
      await page.setViewportSize({width,height})
      await page.waitForTimeout(900)
      await page.screenshot({path:output+'/'+width+'.png'})
    }
    await page.setViewportSize({width:390,height:844})
    // Start through the loading screen, then return to the same save after a reload.
    let release
    const gate=new Promise(resolve=>{release=resolve})
    await page.route('**/Web.data*',async route=>{await gate;await route.continue()},{times:1})
    await page.reload({waitUntil:'domcontentloaded'})
    for(const name of ['Play','Easy','Start with a village'])
      await page.getByRole('button',{name,exact:true}).tap()
    release()
    async function opener(){
      await page.waitForFunction(()=>scores.some(([seconds])=>seconds<68))
      await page.waitForTimeout(3000)
      return page.evaluate(()=>scores.find(([seconds])=>seconds<68))
    }
    const first=await opener()
    await ready('return')
    await page.touchscreen.tap(195,610)
    const second=await opener()
    assert.notDeepEqual(first,second,'Continue repeated the last opener')
    console.log('Village and Continue',first,second)
    assert.deepEqual(errors,[])
    console.log('Ready menu unlock, mute, reload and re-enable passed')
  }finally{await browser.close()}
}
check().catch(e=>{console.error(e);process.exitCode=1})
