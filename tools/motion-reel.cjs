// Pack the original Unity JPEG frames into a self-contained local viewer.
const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..');
const fibres=process.argv.includes('--fibres');
const strands=fibres||process.argv.includes('--strands');
const flow=strands||process.argv.includes('--flow');
const sculpt=flow||process.argv.includes('--sculpt');
const webtoon=process.argv.includes('--webtoon');
const tailor=sculpt||webtoon||process.argv.includes('--tailor');
const ornaments=process.argv.includes('--ornaments');
const layers=process.argv.includes('--layers');
const dir = path.join(root, 'output', 'unity', fibres?'Fibres':strands?'Strands':flow?'Flow':sculpt?'Sculpt':webtoon?'Webtoon':tailor?'Tailor':ornaments?'Ornaments':layers?'Layers':'Silk');
fs.mkdirSync(dir, { recursive:true });
const frames = Array.from({length:192}, (_,i)=>{
  const p = path.join(root,'Builds','Windows',(tailor?'GYH-tailor-':ornaments?'GYH-ornaments-':layers?'GYH-layers-':'GYH-reel-')+String(i).padStart(3,'0')+'.jpg');
  const data=fs.readFileSync(p);
  if(data.readUInt16BE(0)!==0xffd8 || data.readUInt16BE(data.length-2)!==0xffd9) throw new Error(p);
  return 'data:image/jpeg;base64,'+data.toString('base64');
});
const html=`<!doctype html>
<html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>귀야행 · 나루터 동작 보기</title>
<style>
*{box-sizing:border-box}body{background:#090f19;color:#fbf1db;margin:0;font:15px 'Malgun Gothic',sans-serif}
main{max-width:1008px;padding:22px 24px 26px;margin:auto}header,nav,footer{display:flex;align-items:center;gap:12px}
header{justify-content:space-between;margin-bottom:15px}h1{font:600 26px Batang,serif;margin:0;color:#eacf9d}small{color:#abb5c9;letter-spacing:1px}
img{width:100%;display:block;border:1px solid #59482f;aspect-ratio:16/9;background:#0c1420}
nav{gap:0}button{border:1px solid #414955;background:#121c2a;padding:10px 14px;cursor:pointer;color:#d7dce7;font:inherit}
button:hover,button:focus-visible{color:#fff2c4;border-color:#eeb765}nav button{flex:1;border-width:0 0 2px}
nav button[aria-current="true"]{color:#ffdc94;border-color:#edb660;background:#263041}
footer{margin:15px 0}input{flex:1;min-width:44px;accent-color:#edb660}output{font:14px monospace;color:#eacf9d}
p{font-size:14px;line-height:1.65;color:#aebbd0}
@media(max-width:670px){main{padding:12px}button{font-size:13px;padding:10px 6px}footer{gap:5px}small{font-size:10px}}
</style>
<main><header><h1>귀야행 鬼夜行</h1><small>${fibres?'가닥 사이 충돌':strands?'잔머리와 땋은 머리':flow?'머릿결과 턱선':sculpt?'입체 얼굴과 표정':webtoon?'웹툰풍 주인공':'나루터'}  /  UNITY 3D</small></header>
<img id="still" alt="나루터에서 촬영한 주인공의 동작">
<nav aria-label="장면">${(fibres?['옆머리와 댕기','공격 중 잔머리 확대','구르기 직후 공격','연속 방향 전환']:strands?['옆머리와 댕기','부적 공격','구르기 직후 공격','연속 방향 전환']:tailor?['얼굴과 눈 깜박임','공격 표정','구르기 후 공격','연속 급회전']:ornaments?['노리개와 옷고름','등매듭과 댕기','구르기','부적 던지기']:layers?['급회전','옆 구르기','구르기 다른 각도','이동 중 부적']:['표정과 머릿결','부적 던지기','달리기와 정지','공격과 구르기']).map(name=>'<button>'+name+'</button>').join('')}</nav>
<footer><button id="play">일시 정지</button><button id="back" aria-label="이전 프레임">◀</button><button id="next" aria-label="다음 프레임">▶</button>
<input type="range" aria-label="프레임" min="0" max="191" value="0" id="seek"><output id="count"></output></footer>
<p>${strands?'첫 장면은 실제 속도로, 나머지는 절반 속도로 재생합니다. 구르기와 급회전 장면은 땋은 머리와 옷깃이 잘 보이도록 뒤에서 촬영했습니다.':tailor?'첫 장면은 실제 속도로, 이어지는 세 장면은 절반 속도로 재생합니다. 구르기가 끝난 첫 프레임에 부적 공격을 시작합니다.':ornaments?'매듭과 노리개를 가까이서 볼 수 있도록 실제 게임을 절반 속도로 재생합니다. 앞뒤 두 장면에서 방향을 바꾸고 멈출 때의 움직임을 비교해 보세요.':layers?'옷자락 움직임을 살펴볼 수 있도록 네 장면 모두 절반 속도로 재생합니다. 두 구르기 장면은 같은 동작을 다른 각도에서 촬영했습니다.':'부적 던지기는 손동작을 볼 수 있게 실제 속도의 26%로 재생합니다. 나머지 세 장면은 실제 속도입니다.'} 스페이스바로 멈추고 방향키로 한 프레임씩 살펴볼 수 있습니다.</p></main>
<script>
const frames=${JSON.stringify(frames)};
const $=id=>document.getElementById(id);
const chapters=[...document.querySelectorAll('nav button')];
let frame=-1, playing=true, epoch=performance.now();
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
  epoch=performance.now()-frame*1000/24;
  $('play').textContent=playing?'일시 정지':'계속 재생';
}
function tick(t) {
  if(playing) show(Math.floor(Math.max(0,t-epoch)*24/1000));
  requestAnimationFrame(tick);
}
chapters.forEach((b,i)=>b.onclick=()=>set(i*48,true));
$('play').onclick=()=>set(frame,!playing);
$('next').onclick=()=>set(frame+1,false);
$('back').onclick=()=>set(frame-1,false);
$('seek').oninput=e=>set(+e.target.value,false);
document.onkeydown=e=>{
  if(e.code==='Space'){e.preventDefault();set(frame,!playing)}
  if(e.key==='ArrowLeft'||e.key==='ArrowRight'){e.preventDefault();set(frame+(e.key==='ArrowLeft'?-1:1),false)}
};
set(0,!matchMedia('(prefers-reduced-motion: reduce)').matches);
requestAnimationFrame(tick);
</script></html>`;
new Function(html.split('<script>')[1].split('</script>')[0]);
fs.writeFileSync(path.join(dir,'motion.html'),html);
console.log('Viewer ready',frames.length,'frames');
