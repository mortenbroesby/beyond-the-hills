const directions = {Birch:'Relief print · Spruce & ivory', Fjord:'Twilight · Slate & sea glass', Hearth:'Gouache · Clay & honey'}
const panels = ['Knowledge','Pack','Village']
const wide = matchMedia('(min-width:1021px)')
const main = document.querySelector('main')
const initial = {screen:'Knowledge', Knowledge:'Milling', Pack:'Axe', Village:'Windmill',
  study:'Milling', paused:false, equipped:'Lantern', priority:'Windmill'}
let state = {...initial}
let view = wide.matches ? 'all' : 'Birch'

const research = {
  Farming:['Farming','Grow grain to supply the village windmill.'],
  Milling:['Improved milling','Turn one bundle of grain into two sacks of flour.'],
  Storage:['Grain storage','Keep twelve extra bundles of grain in the village.'],
  Baking:['Baking','Make bread from flour at the village bakery.']
}
const pack = {
  Axe:['Axe',1,'Fell a marked tree with fewer swings.'],
  Grain:['Farming',3,'Bring grain to the hall to supply the windmill.'],
  Lantern:['Lantern',1,'See three tiles farther when exploring on foot.'],
  Logs:['Logs',2,'The sawmill can cut these logs into planks.'],
  Stone:['Stone',1,'Use stone to build a new workshop.'],
  Bread:['Baking',2,'One loaf can feed two neighbours at supper.']
}
const village = {
  Farm:['Farming','2 workers','Harvesting the last field before dusk.'],
  Windmill:['Milling','1 worker','Waiting for grain. Liv has three bundles in her pack.'],
  Bakery:['Baking','1 worker','One sack of flour is on its way from the mill.']
}
function details(){
  const key=state[state.screen]
  if(state.screen==='Pack'){
    const tool=['Axe','Lantern'].includes(key)
    return [key, 'In pack × '+pack[key][1], pack[key][2], 'Equipped · '+(state.equipped || 'Nothing'),
      tool ? (state.equipped===key?'Put away':'Equip '+key.toLowerCase()) : 'View village']
  }
  if(state.screen==='Village'){
    return [key,village[key][1],village[key][2],'First priority · '+(state.priority || 'None'),
      state.priority===key?'Clear priority':'Prioritise '+key.toLowerCase()]
  }
  const [title,description]=research[key]
  if(key==='Farming') return [title,'Learned',description,'Both branches are open.','Visit farm']
  if(key==='Baking') return [title,'Locked',description,'Requires Improved milling.','Show prerequisite']
  const active=state.study===key
  const progress=key==='Milling'?24:0
  const cost=key==='Milling'?30:20
  const effect=active ? description : description+' Switching keeps progress.'
  return [title,active?(state.paused?'Paused':'Studying'):'Available',effect,
    (active?(state.paused?'Paused':'Liv'):'Saved')+' · '+progress+' / '+cost+' knowledge',
    active?(state.paused?'Resume research':'Pause research'):'Study '+title.toLowerCase(),progress/cost]
}
function act(){
  const key=state[state.screen]
  if(state.screen==='Pack'){
    if(['Lantern','Axe'].includes(key)) state.equipped=state.equipped===key?'':key
    else {state.screen='Village'}
  } else if(state.screen==='Village'){
    state.priority=state.priority===key?'':key
  } else if(key==='Baking') state.Knowledge='Milling'
  else if(key==='Farming'){state.screen='Village';state.Village='Farm'}
  else if(state.study===key) state.paused=!state.paused
  else {state.study=key;state.paused=false}
}
function tile(key,icon,label,marker=''){
  const locked=key==='Baking'
  const meaning={'✓':state.screen==='Pack'?'Equipped':'Learned','●':'Studying','Ⅱ':'Paused','★':'First priority'}[marker] || marker
  return `<button class="tile ${locked?'locked':''}" data-key="${key}" aria-pressed="${state[state.screen]===key}" aria-label="${label} ${meaning}">
    ${illustration(icon)}<span>${label}</span>${marker?`<em>${marker}</em>`:''}</button>`
}
function choices(){
  if(state.screen==='Knowledge') return `<div class="stage">
    <svg class="paths" viewBox="0 0 300 200" preserveAspectRatio="none" aria-hidden="true">
      <path d="M50 100L150 48M50 100L150 152"/><path class="future" d="M150 48L250 100"/>
    </svg>
    <div class="tree">${Object.keys(research).map(k=>tile(k,k,k,k==='Farming'?'✓':k==='Baking'?'Locked':k===state.study?(state.paused?'Ⅱ':'●'):'')).join('')}</div>
  </div>`
  const inventory=state.screen==='Pack'
  return `<div class="stage slots">${Object.entries(inventory?pack:village).map(([key,[icon,n]])=>
    tile(key,icon,key,inventory?(key===state.equipped?'✓':'×'+n):(key===state.priority?'★':''))).join('')}</div>`
}
function render(){
  const [title,status,description,note,action,ratio]=details()
  const [heading,count]={Knowledge:['Food & farming','Day 3'],Pack:['Liv’s pack','6 / 24 slots'],Village:['River Meadow','8 villagers']}[state.screen]
  const focus=document.activeElement
  const section=focus.closest('section')?.className
  const selector=focus.dataset.key?'[data-key="'+focus.dataset.key+'"]':focus.dataset.screen?'[data-screen="'+focus.dataset.screen+'"]':'.primary'
  main.classList.toggle('single',view!=='all')
  document.querySelectorAll('[data-view]').forEach(b=>b.setAttribute('aria-pressed',b.dataset.view===view))
  main.innerHTML=Object.entries(directions).filter(([name])=>view==='all'||view===name).map(([name,style])=>`
    <section class="${name}" aria-label="${name}">
      <div class="caption"><h2>${name}</h2><span>${style}</span></div>
      <div class="game">
        <div class="scene" role="img" aria-label="Liv in a rye field near the windmill"></div>
        <nav aria-label="${name} screens">${panels.map(s=>`<button data-screen="${s}" aria-pressed="${s===state.screen}">${s}</button>`).join('')}</nav>
        <div class="content">
          <div class="row"><h3>${heading}</h3><span class="counter">${count}</span></div>
          ${choices()}
          <div class="detail">
            <div class="eyebrow">${status}</div>
            <h3>${title}</h3><p>${description}</p>
            ${ratio!==undefined?`<div class="meter"><i style="width:${ratio*100}%"></i></div>`:''}
            <div class="note">${note}</div>
            <button class="primary">${action}</button>
          </div>
        </div>
      </div>
    </section>`).join('')
  if(section) main.querySelector('.'+section+' '+selector)?.focus({preventScroll:true})
  document.getElementById('feedback').textContent=[title,status,description,note].join('. ')
}
document.addEventListener('click',e=>{
  const button=e.target.closest('button')
  if(!button)return
  const data=button.dataset
  if(data.view)view=data.view
  else if(data.screen)state.screen=data.screen
  else if(data.key)state[state.screen]=data.key
  else if(button.id==='reset')state={...initial}
  else if(button.classList.contains('primary'))act()
  render()
})
render()
