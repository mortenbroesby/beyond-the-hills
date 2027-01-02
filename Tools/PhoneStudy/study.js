const screenArea = document.querySelector('#screen')
const hint = document.querySelector('#hint')
let columns = 4, slots, selected, operation, page, message

function reset() {
  slots = Array(24).fill(null)
  slots[0] = {name:'Axe', count:1}
  slots[1] = {name:'Stone', count:4}
  selected = 1
  operation = message = ''
  page = 'Pack'
  render()
}

function pick(index) {
  message = ''
  if (operation && selected !== index) {
    const source = slots[selected], target = slots[index]
    if (operation === 'Split' && target && target.name !== source.name) {
      message = 'Choose an empty slot or another stone stack.'
      return
    }
    if (operation === 'Split' || target?.name === source.name) {
      const amount = operation === 'Split' ? Math.floor(source.count/2) : source.count
      slots[index] = {name:source.name, count:(target?.count || 0) + amount}
      source.count -= amount
      if (!source.count) slots[selected] = null
    } else {
      slots[index] = source
      slots[selected] = target
    }
  }
  selected = index
  operation = ''
}

function key(label, disabled = false) {
  return `<button data-action="${label}" ${disabled?'disabled':''}>${label}</button>`
}

function render() {
  document.querySelectorAll('[data-cols]').forEach(b => b.setAttribute('aria-pressed', Number(b.dataset.cols) === columns))
  if (!columns) {
    hint.textContent = 'Current game capture · Choose A or B to interact.'
    screenArea.innerHTML = '<img alt="Current Pack with stone selected" src="../../captures/MeadowControls/BeforePack.png">'
    return
  }
  if (page !== 'Pack') {
    hint.textContent = 'Preview destinations only. Your trial items stay in place.'
    const content = {
      Field: '<h2>Outdoors</h2>'+key('Enter mine'),
      Mine: '<h2>Copper drift</h2>'+key('Return home'),
      Guide: '<h2>Mine guide</h2><p>Stop beside a seam to mine. Move to cancel.</p>'+key('Chart')+key('Gemstones'),
      Smith: '<h2>Smith</h2><p>Equipment orders and collection</p>',
      Chart: '<h2>Gallery map</h2>',
      Gemstones: '<h2>Gemstones</h2>'
    }
    const row = page === 'Field' ? key('Pack')+key('Build')+key('Overview') :
      page === 'Mine' ? key('Pack')+key('Guide')+key('Chart') : key('Back')
    screenArea.innerHTML = `<div id="panel"><div class="scene">${content[page] || '<h2>'+page+'</h2>'}</div><footer>${row}</footer></div>`
    return
  }
  hint.textContent = 'Try Split, then tap an empty slot. Done previews shortcuts.'
  const item = slots[selected]
  const title = item ? (item.name === 'Axe' ? 'Axe · Equipped' : 'Stone · '+item.count+' / 20') : 'Empty slot'
  const help = message || (operation ? (operation==='Split'?'Tap a destination for half the stack.':'Tap a slot to move, stack or swap.') :
    !item ? 'Select an item to move it.' : item.name==='Axe' ? 'The teal mark shows what you carry.' :
    item.count>1 ? 'Move the stack or split it in half.' : 'Move this stone to another slot.')
  const grid = slots.map((s,i) => `<button class="slot ${s?'full':''} ${selected===i?'chosen':''} ${s?.name==='Axe'?'equipped':''}"
    aria-label="Slot ${i+1}, ${s?s.name+' '+s.count:'empty'}" aria-pressed="${selected===i}" data-slot="${i}">${s?'<i class="'+s.name+'"></i>':''}${s?.count>1?'<b>'+s.count+'</b>':''}</button>`).join('')
  const controls = operation ? key('Cancel') : key('Move',!item)+key('Split',!(item?.count>1))
  const scroll = document.querySelector('#slots')?.scrollTop || 0
  screenArea.innerHTML = `<div id="panel">
    <h2>Runa’s pack</h2><p>${slots.filter(Boolean).length} of 24 slots</p>
    <div class="supply"><span>Grain 3</span><span>Fish 0</span><span>Meals 0</span></div>
    <div id="slots" style="--cols:${columns}">${grid}</div>
    <div id="info" role="status"><strong>${title}</strong><p>${help}</p></div>
    <div class="row">${controls}</div><footer>${key('Smith',!!operation)}${key('Done',!!operation)}</footer></div>`
  document.querySelector('#slots').scrollTop = scroll
}

let historyStack = []
document.addEventListener('click', event => {
  const b = event.target.closest('button')
  if (!b || b.disabled) return
  const action = b.dataset.action
  if (b.id === 'reset' || b.dataset.cols !== undefined) {
    if (b.dataset.cols !== undefined) { columns = Number(b.dataset.cols); render(); return }
    historyStack = []
    reset()
    return
  }
  if (b.dataset.slot !== undefined) pick(Number(b.dataset.slot))
  else if (['Move','Split','Cancel'].includes(action)) {
    operation = action === 'Cancel' ? '' : action
    message = ''
  } else if (action === 'Done' || action === 'Back') page = historyStack.pop() || 'Field'
  else if (action === 'Enter mine' || action === 'Return home') {
    page = action === 'Enter mine' ? 'Mine' : 'Field'
    historyStack = []
  } else {
    historyStack.push(page)
    page = action
  }
  render()
  if (page === 'Pack') document.querySelector('[data-slot="'+selected+'"]').focus({preventScroll:true})
  else document.querySelector('#panel button').focus({preventScroll:true})
})
reset()
