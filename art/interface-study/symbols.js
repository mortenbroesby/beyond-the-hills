// One set of small printable marks. Fill colours belong to the direction.
const marks = {
  Farming: '<path d="M32 54V19M15 54l2-19M48 54l-2-19"/>' +
    [0,1,-1].map(n => '<g transform="translate('+16*n+' '+Math.abs(10*n)+') rotate('+12*n+' 32 30)" fill="var(--wheat)"><path d="M32 22Q22 14 32 4Q42 14 32 22ZM32 33Q20 32 21 19Q33 22 32 33ZM32 44Q20 43 21 30Q33 33 32 44ZM32 33Q44 32 43 19Q31 22 32 33ZM32 44Q44 43 43 30Q31 33 32 44Z"/></g>').join(''),
  Milling: '<path fill="var(--roof)" d="M16 56L21 23L32 13L43 23L48 56Z"/><path fill="var(--paper)" d="M27 56V44H37V56Z"/>'+
    [0,90,180,270].map(n=>'<path transform="rotate('+n+' 32 29)" fill="var(--label)" d="M32 29L54 7L59 13L43 26L39 22Z"/>').join('')+
    '<circle cx="32" cy="29" r="4" fill="var(--wheat)"/><path d="M8 56H56"/>',
  Storage:'<path fill="var(--wheat)" d="M12 48V24L32 9L52 24V48Z"/><path fill="var(--roof)" d="M5 25L32 4L59 25L55 29L32 12L9 29Z"/><path d="M16 48V55M48 48V55M10 55H22M42 55H54M25 47V29H39V47M25 29L39 47M39 29L25 47"/>',
  Baking:'<path fill="var(--wheat)" d="M5 38C2 10 54 7 59 34C65 55 5 54 5 38Z"/><path d="M17 20Q16 30 25 32M28 17Q27 27 36 29M40 17Q40 26 48 28M10 41Q29 49 54 39"/>',
  Axe:'<path fill="var(--wheat)" d="M12 55L36 6L42 9L19 58Z"/><path fill="var(--leaf)" d="M23 15L31 5L56 16Q57 28 44 36L40 23Z"/><path d="M50 14Q53 24 41 31"/>',
  Logs:'<path fill="var(--roof)" d="M10 28L38 8Q55 4 57 23L26 48Z"/><ellipse cx="19" cy="38" rx="14" ry="15" fill="var(--wheat)"/><circle cx="19" cy="38" r="8"/><path d="M16 38L10 28M34 29L51 17M37 34L49 25"/>',
  Planks:'<path fill="var(--wheat)" d="M4 35L41 12L60 23V37L23 59L4 48Z"/><path d="M4 35L23 45L60 23M23 45V58M4 42L23 52L60 30M19 32L40 19"/>',
  Stone:'<path fill="var(--leaf)" d="M5 45L17 23L33 13L50 20L59 44L33 53Z"/><path d="M5 45L21 41L32 52M21 41L28 25L50 20M28 25L17 23"/>',
  Lantern:'<path d="M23 16Q23 0 32 3Q41 3 41 16"/><path fill="var(--wheat)" d="M17 25H47L44 49H20Z"/><path fill="var(--leaf)" d="M13 25L23 15H41L51 25ZM20 49H44L49 56H15Z"/><path d="M27 26V49M37 26V49"/>'
}
function illustration(name) {
  return `<svg viewBox="0 0 64 64" aria-hidden="true" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linejoin="round" stroke-linecap="round">${marks[name]}</svg>`
}
