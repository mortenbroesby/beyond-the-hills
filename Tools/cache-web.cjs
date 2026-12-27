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
let second=false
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
    const worker=fs.readFileSync(site+'/'+path,'utf8')
    return res.end(second?worker.replace(sheet,changed):worker)
  }
  if(path===changed) return res.end('new art')
  if(path==='version.json') return res.end(second?'2':'1')
  if(!/^[a-zA-Z0-9_./-]+$/.test(path) || path.includes('..') || !fs.existsSync(site+'/'+path)){
    res.writeHead(404)
    return res.end()
  }
  res.end(fs.readFileSync(site+'/'+path))
})

async function run(){
  await new Promise(resolve=>server.listen(0,'127.0.0.1',resolve))
  const base='http://127.0.0.1:'+server.address().port+'/game/'
  const browser=await chromium.launch({channel:'chrome'})
  try{
    const page=await browser.newPage()
    async function visit(){
      await page.goto(base)
      await page.waitForFunction(()=>typeof createUnityInstance==='function')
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
    await waitForCache(sheet)
    requests.length=0
    assert.deepEqual(await visit(),['data','art','1'])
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
    console.log('Warm visit, changed art, fresh metadata and cache eviction passed')
  }finally{await browser.close()}
}
run().catch(e=>{console.error(e);process.exitCode=1}).finally(()=>server.close())
