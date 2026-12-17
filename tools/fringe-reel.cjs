// Run from the project root after GYH.exe -gyhSmoke -gyhFringeReel.
const fs=require('fs'),assert=require('assert');
const frames=[],hashes=new Set();
const dir='output/unity/Fringe';
fs.mkdirSync(dir,{recursive:true});
for(let i=0;i<192;i++){
  const file='Builds/Windows/GYH-silk-'+String(i).padStart(3,'0')+'.jpg';
  const b=fs.readFileSync(file);
  assert(b[0]===255 && b[1]===216 && b.length>24000 && fs.statSync(file).mtimeMs>fs.statSync('tmp/unity-build.log').mtimeMs);
  frames.push('data:image/jpeg;base64,'+b.toString('base64'));
  hashes.add(require('crypto').createHash('sha256').update(b).digest('hex'));
}
assert(hashes.size===192);

const html=`<!doctype html>
<html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>귀야행 · 노리개 술</title>
<style>
*{box-sizing:border-box}
body{margin:0;color:#fff4dc;background:radial-gradient(ellipse at top,#173333,#090e14 76%);min-height:100vh;font:15px "Malgun Gothic",sans-serif}
main{max-width:1056px;padding:24px 28px;margin:auto}
header,nav,footer{display:flex;align-items:center;gap:10px}
header{justify-content:space-between;margin-bottom:18px}
h1{font:600 27px Batang,serif;color:#ffe3a9;margin:0}
small{color:#a0c6be;letter-spacing:1px}
img{width:100%;display:block;border:1px solid #987138;aspect-ratio:16/9;background:#0c1420}
nav{gap:0}
button{border:1px solid #475355;background:#132128;padding:11px 16px;cursor:pointer;color:#d7e8e4;font:inherit;border-radius:6px}
button:hover,button:focus-visible{color:#fff2c4;border-color:#eeb765}
nav button{flex:1;border-width:0 0 2px;border-radius:0}
nav button[aria-current=true]{color:#ffe6a9;border-color:#edb660;background:#24423d}
#pace[aria-pressed=true]{color:#ffe1ac;border-color:#e5b06d}
footer{margin:16px 0;flex-wrap:wrap}
input{flex:1;min-width:64px;accent-color:#edb660}
output{font:14px monospace;color:#eacf9d}
p{font-size:14px;line-height:1.7;color:#b0bfc8}
@media(max-width:670px){main{padding:12px}button{font-size:13px;padding:10px 6px}footer{gap:6px}small{font-size:11px}h1{font-size:19px}}
</style>
<main><header><h1>귀야행 · 주모의 노리개</h1><small>술 16가닥 · 24fps</small></header>
<img id="still" alt="금속 장식 아래에서 움직이는 노리개 술">
<nav aria-label="장면"><button>대기</button><button>의뢰 선택</button><button>손짓</button><button>목례</button></nav>
<footer><button id="play">일시 정지</button><button id="pace" aria-pressed="false">느리게</button>
<button id="back" aria-label="이전 프레임">◀</button><button id="next" aria-label="다음 프레임">▶</button>
<input type="range" aria-label="프레임" min="0" max="191" value="0" id="seek"><output id="count"></output></footer>
<p>게임 안에서 가까이 촬영한 네 장면이 이어집니다. ‘느리게’를 누르면 절반 속도로 재생됩니다. 스페이스바로 멈추고 좌우 방향키로 한 장씩 살펴보세요.</p></main>
<script>
const frames=${JSON.stringify(frames)};
const $=id=>document.getElementById(id);
const chapters=[...document.querySelectorAll('nav button')];
let frame=-1,playing=true,epoch=0,rate=24;
function show(n) {
  n=(n+frames.length)%frames.length;
  if(frame===n)return;
  frame=n;
  $('still').src=frames[n];
  $('seek').value=n;
  $('count').textContent=String(n+1).padStart(3,'0')+' / 192';
  chapters.forEach((b,i)=>b.setAttribute('aria-current',String(Math.floor(n/48)===i)));
}
function set(n,active) {
  playing=active;
  show(n);
  epoch=performance.now()-frame*1000/rate;
  $('play').textContent=playing?'일시 정지':'계속 재생';
}
function tick(t) {
  if(playing)show(Math.floor(Math.max(0,t-epoch)*rate/1000));
  requestAnimationFrame(tick);
}
chapters.forEach((b,i)=>b.onclick=()=>set(i*48,true));
$('play').onclick=()=>set(frame,!playing);
$('pace').onclick=()=>{
  rate=rate===24?12:24;
  $('pace').setAttribute('aria-pressed',String(rate===12));
  $('pace').textContent=rate===12?'원래 속도':'느리게';
  set(frame,playing);
};
$('next').onclick=()=>set(frame+1,false);
$('back').onclick=()=>set(frame-1,false);
$('seek').oninput=e=>set(+e.target.value,false);
document.onkeydown=e=>{
  if(e.code==='Space' && e.target.tagName!=='BUTTON'){e.preventDefault();set(frame,!playing)}
  if(e.key==='ArrowLeft'||e.key==='ArrowRight'){e.preventDefault();set(frame+(e.key==='ArrowLeft'?-1:1),false)}
};
set(0,!matchMedia('(prefers-reduced-motion: reduce)').matches);
requestAnimationFrame(tick);
</script></html>`;
fs.writeFileSync(dir+'/motion.html',html);
console.log('Verified 192 unique JPEG frames',html.length);