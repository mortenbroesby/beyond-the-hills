// Exercise the packaged template and worker under a Pages-style subpath.
// Disable HTTP caching so every network miss is visible at the server.
const {chromium}=require('playwright-core')
const http=require('node:http')
const fs=require('node:fs')
const assert=require('node:assert/strict')
const requests=[]
const site=process.argv[2]
const sheet='Build/Art/New_2-'+'a'.repeat(32)+'.png'
const changed=sheet.replace('a'.repeat(32),'b'.repeat(32))
let second=false, denyStorage=false
const server=http.createServer((req,res)=>{
  const path=new URL(req.url,'http://localhost').pathname.slice('/game/'.length)
  requests.push(path)
  res.setHeader('Cache-Control','no-store')
  if(path.endsWith('.js')) res.setHeader('Content-Type','application/javascript')
  if(path===''){
    res.setHeader('Content-Type','text/html')
    let html=fs.readFileSync(site+'/index.html','utf8')
    if(second) html=html.replace(sheet,changed).replaceAll('?v='+'a'.repeat(40),'?v='+'b'.repeat(40))
    return res.end(html)
  }
  if(path==='valley-cache.js'){
    if(denyStorage) res.write("Object.defineProperty(self,'caches',{get(){throw new DOMException('Denied','SecurityError')}});")
    const worker=fs.readFileSync(site+'/'+path,'utf8')
    if(!second) return setTimeout(()=>res.end(worker),550)
    return res.end(worker.replace(sheet,changed))
  }
  if(path===changed) return res.end('new art')
  if(path==='version.json') return res.end(second?'2':'1')
  if(!/^[a-zA-Z0-9_./-]+$/.test(path) || path.includes('..') || !fs.existsSync(site+'/'+path)){
    res.writeHead(404)
    return res.end()
  }
  res.end(fs.readFileSync(site+'/'+path))
})

async function checkMusic(base,policy){
  const allowed=policy==='no-user-gesture-required'
  const browser=await chromium.launch({channel:'chrome',args:['--autoplay-policy='+policy]})
  try{
    const page=await browser.newPage({serviceWorkers:'block',viewport:{width:390,height:844},hasTouch:true})
    page.setDefaultTimeout(30000)
    // Keep Unity out of the picture until the HTML opening has proved it can play.
    await page.route('**/Web.loader.js*',route=>route.fulfill({contentType:'application/javascript',body:'window.createUnityInstance=()=>new Promise(()=>{})'}))
    await page.goto(base,{waitUntil:'domcontentloaded'})
    const control=page.locator('#music')
    if(!allowed){
      await page.waitForTimeout(500)
      assert(await page.locator('audio').evaluate(a=>a.paused))
      await control.tap()
    }
    await page.waitForFunction(()=>document.querySelector('audio').currentTime>.15)
    assert.equal(await page.locator('output nav').count(),0)
    assert.equal(await control.getAttribute('aria-label'),'Mute music')
    assert(await page.locator('audio').evaluate(a=>!a.paused))
    for(const [width,height] of [[390,844],[844,390],[1280,720]]){
      await page.setViewportSize({width,height})
      assert(await control.evaluate(b=>{
        const r=b.getBoundingClientRect()
        return r.width>=44 && r.height>=44 && r.top>=0 && r.top<24 && r.right<=innerWidth && r.right>innerWidth-24
      }))
      assert(await page.evaluate(async()=>{
        const logo=document.querySelector('output img[alt="Beyond the Hills"]')
        if(!logo) return false
        await logo.decode()
        const r=logo.getBoundingClientRect()
        const music=document.querySelector('#music').getBoundingClientRect()
        const progress=document.querySelector('.track').getBoundingClientRect()
        const version=document.querySelector('.version').getBoundingClientRect()
        return r.width>120 && r.top>0 && r.bottom<innerHeight*.32 && r.right<music.left &&
          progress.top>r.bottom && version.bottom<=innerHeight && version.top>=progress.bottom
      }),'Lantern title, music and progress need separate space at '+width)
      if(process.env.MUSIC_CAPTURES) await page.screenshot({path:process.env.MUSIC_CAPTURES+'/'+width+'.png'})
    }
    await control.click()
    assert(await page.locator('audio').evaluate(a=>a.paused))
    await page.reload({waitUntil:'domcontentloaded'})
    await page.waitForTimeout(250)
    assert(await page.locator('audio').evaluate(a=>a.paused))
    assert.equal(await page.evaluate(()=>document.querySelector('canvas').valleyTakeMusic(true)),-1)
    await page.reload({waitUntil:'domcontentloaded'})
    await control.click()
    await page.waitForFunction(()=>document.querySelector('audio').currentTime>.1)
    assert.equal(await page.evaluate(()=>document.querySelector('canvas').valleyTakeMusic(false)),1)
    await page.evaluate(()=>document.querySelector('canvas').valleyFadeMusic(.5))
    assert.equal(await page.locator('audio').evaluate(a=>a.volume),.5)
    await page.evaluate(()=>document.querySelector('canvas').valleyFadeMusic(0))
    assert(await page.locator('audio').evaluate(a=>a.paused))
    await page.reload({waitUntil:'domcontentloaded'})
    await page.locator('output strong').click()
    await page.waitForFunction(()=>document.querySelector('audio').currentTime>.1)
    assert.equal(await page.evaluate(()=>document.querySelector('canvas').valleyTakeMusic(null)),0)
    assert(await page.locator('audio').evaluate(a=>a.paused))
    assert.equal(await page.evaluate(()=>localStorage.getItem('valley-music:'+location.pathname)),'1')
    console.log('Opening music passed',policy)
  }finally{await browser.close()}
}

async function run(){
  await new Promise(resolve=>server.listen(0,'127.0.0.1',resolve))
  const base='http://127.0.0.1:'+server.address().port+'/game/'
  await checkMusic(base,'no-user-gesture-required')
  await checkMusic(base,'document-user-activation-required')
  const browser=await chromium.launch({channel:'chrome'})
  try{
    const page=await browser.newPage()
    let controlled=false
    page.on('response',response=>{
      if(response.url().includes('Web.loader.js')) controlled=response.fromServiceWorker()
    })
    // Start with a data file stored under the original worker's key.
    await page.goto(base+'version.json')
    const dataPath=fs.readFileSync(site+'/index.html','utf8').match(/dataUrl:"([^?"]+)/)[1]
    await page.evaluate(async({base,dataPath})=>{
      const cache=await caches.open('valley-assets-v1:'+base)
      await cache.put(base+dataPath,new Response('data'))
      await cache.put(base+'old.png',new Response('old'))
    },{base,dataPath})
    async function visit(){
      await page.goto(base)
      await page.waitForFunction(()=>typeof createUnityInstance==='function')
      await page.waitForFunction(()=>navigator.serviceWorker.controller!==null)
      assert(!requests.some(p=>p.includes('Unused-')))
      return page.evaluate(async()=>{
        const read=async path=>(await fetch(path)).text()
        return Promise.all([read(options.dataUrl),read(surface.valleyArt.New_2),read('version.json')])
      })
    }
    assert.deepEqual(await visit(),['data','art','1'])
    const waitForCache=async name=>page.evaluate(async name=>{
      for(let attempt=0;attempt<100;attempt++){
        await new Promise(resolve=>setTimeout(resolve,30))
        const keys=await caches.keys()
        if(!keys.length) continue
        const assets=await (await caches.open(keys[0])).keys()
        if(['Web.data',name].every(part=>assets.some(a=>a.url.includes(part)))) return
      }
      throw Error('Cache not populated')
    },name)
    assert(controlled,'Engine download started before delayed Workbox control')
    assert(!requests.some(p=>p.startsWith('StreamingAssets/')))
    const bundle='/aa/WebGL/residentdetail_assets_all_'+'1'.repeat(32)+'.bundle'
    const detail=()=>page.evaluate(async suffix=>(await fetch(options.streamingAssetsUrl+suffix)).text(),bundle)
    assert.equal(await detail(),'resident')
    await waitForCache(bundle)
    await waitForCache(sheet)
    assert(!requests.includes(dataPath),'Upgrade fetched the stored game again')
    assert(await page.evaluate(async base=>!(await caches.match(base+'old.png')),base))
    requests.length=0
    assert.deepEqual(await visit(),['data','art','1'])
    assert.equal(await detail(),'resident')
    assert(!requests.some(p=>p.endsWith(bundle)))
    assert(!requests.includes(sheet) && !requests.some(p=>p.endsWith('Web.data')))
    second=true
    assert.deepEqual(await visit(),['data','new art','2'])
    assert(requests.includes(changed) && !requests.some(p=>p.endsWith('Web.data')))
    await page.evaluate(async()=>{await (await navigator.serviceWorker.ready).update()})
    await page.waitForFunction(()=>navigator.serviceWorker.controller!==null)
    await visit()
    await waitForCache(changed)
    requests.length=0
    await visit()
    assert(!requests.includes(changed))
    await page.evaluate(async()=>{for(const key of await caches.keys()) await caches.delete(key)})
    await visit()
    assert(requests.some(p=>p.endsWith('Web.data')))
    const blocked=await browser.newPage({serviceWorkers:'block'})
    await blocked.goto(base)
    await blocked.waitForFunction(()=>typeof createUnityInstance==='function')
    assert.equal(await blocked.evaluate(async()=>(await fetch(options.dataUrl)).text()),'data')
    denyStorage=true
    const denied=await browser.newPage()
    await denied.goto(base)
    await denied.waitForFunction(()=>navigator.serviceWorker.controller!==null)
    assert.equal(await denied.evaluate(async()=>(await fetch(options.dataUrl)).text()),'data')
    console.log('Upgrade, storage denial, warm visit, changed art, fresh metadata and cache eviction passed')
  }finally{await browser.close()}
}
run().catch(e=>{console.error(e);process.exitCode=1}).finally(()=>server.close())
