// ===== Dados de teste, login simulado e biblioteca de exercícios animados =====
const A='#8b93a3',M='#c9ced8',D='#6b7280';
const L=(a,b,c,d,w=8,col=A)=>`<line x1="${a}" y1="${b}" x2="${c}" y2="${d}" stroke="${col}" stroke-width="${w}" stroke-linecap="round"/>`;
const H=(x,y,rx,ry,r=0)=>`<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="#ff2d1a" transform="rotate(${r} ${x} ${y})"><animate attributeName="opacity" values=".4;1;.4" dur="1.2s" repeatCount="indefinite"/></ellipse>`;
const T='dur="2.4s" repeatCount="indefinite" calcMode="spline" keyTimes="0;.5;1" keySplines=".4 0 .6 1;.4 0 .6 1"';
const V=(n,a,b)=>`<animate attributeName="${n}" values="${a};${b};${a}" ${T}/>`;
const R=(x,y,a,b,inner)=>`<g><animateTransform attributeName="transform" type="rotate" values="${a} ${x} ${y};${b} ${x} ${y};${a} ${x} ${y}" ${T}/>${inner}</g>`;
const hd=(x,y)=>`<circle cx="${x}" cy="${y}" r="9" fill="${A}"/>`;
const svg=s=>`<svg viewBox="0 0 200 150" role="img" aria-hidden="true">${s}<line x1="10" y1="142" x2="190" y2="142" stroke="#e2e5ea" stroke-width="3"/></svg>`;
const cabo=(x1,y1,x2,y2,an)=>`<line x1="${x1}" y1="${y1}" x2="${x2}" y2="${y2}" stroke="#4b5563" stroke-width="1.5">${an}</line>`;

const e1=svg(`<rect x="28" y="8" width="10" height="126" rx="3" fill="${M}"/><rect x="16" y="66" width="8" height="60" fill="${D}"/>`+
  L(120,94,112,140,9)+L(120,94,128,140,9)+cabo(34,12,112,36,V('x2',112,87)+V('y2',36,46))+
  R(120,94,0,-28,L(120,94,120,50,15)+hd(120,36)+L(120,54,111,40,6)+H(120,74,8,15)));
const e2=svg(`<rect x="70" y="38" width="8" height="58" rx="3" fill="${M}"/><rect x="70" y="92" width="52" height="7" rx="3" fill="${M}"/>`+
  L(84,84,80,48,15)+hd(80,34)+L(84,84,126,84,13)+H(106,84,19,7)+
  R(126,84,0,-85,L(126,84,126,126,9)+L(126,126,138,126,7)+`<circle cx="126" cy="118" r="5" fill="${D}"/>`));
const tri=h=>svg(`<rect x="152" y="8" width="10" height="126" rx="3" fill="${M}"/><rect x="164" y="60" width="8" height="64" fill="${D}"/>`+
  L(105,96,98,140,9)+L(105,96,112,140,9)+L(105,96,105,52,15)+hd(108,38)+cabo(147,12,132,70,V('x2',132,108)+V('y2',70,112))+
  L(105,58,108,84,8)+H(104,71,4,13)+R(108,84,-120,0,L(108,84,108,112,7)+h));
const e3=tri(L(108,112,102,120,3,D)+L(108,112,114,120,3,D));
const e4=tri(L(100,112,116,112,4,D));
const braco=(sx,x0,x1)=>`<line x1="${sx}" y1="54" x2="${x0}" y2="56" stroke="${A}" stroke-width="8" stroke-linecap="round">${V('x2',x0,x1)}${V('y2',56,70)}</line><circle cx="${x0}" cy="56" r="7" fill="${D}">${V('cx',x0,x1)}${V('cy',56,70)}</circle>`;
const e5=svg(`<rect x="88" y="32" width="24" height="92" rx="8" fill="${M}"/><rect x="78" y="118" width="44" height="7" rx="3" fill="${M}"/>`+
  L(100,50,100,100,24)+hd(100,32)+H(92,62,9,12)+H(108,62,9,12)+braco(86,50,80)+braco(114,150,120));
const e6=svg(`<rect x="42" y="98" width="86" height="7" rx="3" fill="${M}"/><rect x="48" y="105" width="6" height="35" fill="${M}"/>`+
  L(66,92,64,52,15)+hd(62,38)+L(66,92,112,88,13)+L(104,76,136,76,6,D)+`<circle cx="142" cy="76" r="12" fill="${D}"/>`+
  R(132,138,0,16,L(112,88,113,131,9)+L(111,138,132,138,7)+H(113,111,6,15)));
const brc=(sx,x0,x1)=>`<line x1="${sx}" y1="62" x2="${x0}" y2="16" stroke="${A}" stroke-width="8" stroke-linecap="round">${V('x2',x0,x1)}${V('y2',16,50)}</line>`;
const e7=svg(`<rect x="96" y="4" width="8" height="8" fill="${D}"/><rect x="78" y="116" width="44" height="7" rx="3" fill="${M}"/>`+
  L(100,62,100,108,24)+hd(100,40)+H(89,84,7,17,-10)+H(111,84,7,17,10)+cabo(100,8,100,16,V('y2',16,50))+
  `<line x1="62" y1="16" x2="138" y2="16" stroke="${D}" stroke-width="5" stroke-linecap="round">${V('x1',62,78)}${V('y1',16,50)}${V('x2',138,122)}${V('y2',16,50)}</line>`+brc(86,62,78)+brc(114,138,122));

const GR=['pernas','bracos','peito','costas','ombros','abdomen'];
const NOMES={pernas:'Pernas',bracos:'Braços',peito:'Peito',costas:'Costas',ombros:'Ombros',abdomen:'Abdômen'};
const AL=(x1,y1,x2,y2,w,an)=>`<line x1="${x1}" y1="${y1}" x2="${x2}" y2="${y2}" stroke="${A}" stroke-width="${w}" stroke-linecap="round">${an}</line>`;
const HA=(x,y,rx,ry,an)=>`<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="#ff2d1a"><animate attributeName="opacity" values=".4;1;.4" dur="1.2s" repeatCount="indefinite"/>${an}</ellipse>`;
const sq=m=>svg(AL(100,138,104,100,9,V('x2',104,124)+V('y2',100,106))+AL(104,100,96,66,13,V('x1',104,124)+V('y1',100,106)+V('x2',96,80)+V('y2',66,102))+
  AL(96,66,96,32,15,V('x1',96,80)+V('y1',66,102)+V('x2',96,104)+V('y2',32,66))+`<circle cx="96" cy="18" r="9" fill="${A}">${V('cx',96,106)}${V('cy',18,52)}</circle>`+
  `<circle cx="96" cy="34" r="6" fill="${D}">${V('cx',96,104)}${V('cy',34,68)}</circle>`+L(94,138,112,138,6)+
  (m==='glu'?HA(96,66,9,9,V('cx',96,80)+V('cy',66,102)):HA(100,83,8,10,V('cx',100,102)+V('cy',83,104))));
const cu=m=>{const f=m==='fore';return svg(L(105,96,98,140,9)+L(105,96,112,140,9)+L(105,96,105,52,15)+hd(105,38)+L(105,58,107,84,8)+(f?'':H(110,70,4,12))+
  R(107,84,0,-140,L(107,84,107,112,7)+L(100,112,114,112,5,D)+`<circle cx="98" cy="112" r="5" fill="${D}"/><circle cx="116" cy="112" r="5" fill="${D}"/>`+(f?H(107,98,4,11):'')))};
const pr=m=>svg(`<rect x="78" y="116" width="44" height="7" rx="3" fill="${M}"/>`+L(100,62,100,108,24)+hd(100,40)+(m==='peito'?H(92,70,9,10)+H(108,70,9,10):H(82,60,8,9)+H(118,60,8,9))+
  AL(86,62,66,58,8,V('x2',66,76)+V('y2',58,16))+AL(114,62,134,58,8,V('x2',134,124)+V('y2',58,16))+
  `<line x1="58" y1="58" x2="142" y2="58" stroke="${D}" stroke-width="5" stroke-linecap="round">${V('x1',58,68)}${V('y1',58,16)}${V('x2',142,132)}${V('y2',58,16)}</line>`);
const ro=()=>svg(`<rect x="176" y="40" width="10" height="80" rx="3" fill="${M}"/><rect x="60" y="112" width="60" height="7" rx="3" fill="${M}"/>`+
  L(96,110,138,110,13)+L(138,110,138,140,9)+L(96,110,96,62,15)+hd(98,46)+H(88,84,6,15)+AL(98,66,152,72,7,V('x2',152,112)+V('y2',72,84))+cabo(176,72,152,72,V('x2',152,112)+V('y2',72,84)));
const ra=()=>svg(L(94,106,92,140,9)+L(106,106,108,140,9)+L(100,56,100,106,24)+hd(100,38)+H(84,58,8,9)+H(116,58,8,9)+
  R(86,58,0,80,L(86,58,80,100,8)+`<circle cx="80" cy="104" r="6" fill="${D}"/>`)+R(114,58,0,-80,L(114,58,120,100,8)+`<circle cx="120" cy="104" r="6" fill="${D}"/>`));
const cr=()=>svg(`<rect x="20" y="124" width="160" height="6" rx="3" fill="${M}"/>`+L(120,116,150,90,12)+L(150,90,172,118,10)+R(120,116,0,38,L(120,116,66,116,15)+hd(54,112)+H(96,114,14,7)+L(78,108,64,98,6)));
const TP=[[/panturrilha/i,()=>e6],[/extensora|flexora|leg press/i,()=>e2],
 [/agachamento|afundo|avanço|passada|stiff|terra|elevação pélvica|ponte|sumô/i,n=>sq(/stiff|terra|pélvica|ponte/i.test(n)?'glu':'q')],
 [/rosca|martelo|punho|fazendeiro|antebraço/i,n=>cu(/martelo|punho|fazendeiro|antebraço|inversa/i.test(n)?'fore':'b')],
 [/tríceps|testa|francês|mergulho|coice/i,(n,i)=>i%2?e3:e4],[/abdominal.*polia|abdominal em pé/i,()=>e1],
 [/elevação (lateral|frontal)|em y|inverso|face pull|arremesso/i,()=>ra()],[/crucifixo|voador|crossover/i,()=>e5],
 [/puxada|barra fixa|pullover|pulldown/i,()=>e7],[/remada/i,()=>ro()],
 [/supino|flexão|paralelas|desenvolvimento|arnold|press|encolhimento/i,n=>pr(/supino|flexão|paralelas|svend|unilateral/i.test(n)?'peito':'omb')]];
const DEF={pernas:()=>sq('q'),bracos:()=>cu('b'),peito:()=>pr('peito'),costas:()=>ro(),ombros:()=>ra(),abdomen:()=>cr()};
const svgDe=(n,g,i)=>{if(g==='ombros'&&/remada/i.test(n))return ra();const t=TP.find(([r])=>r.test(n));return t?t[1](n,i):DEF[g]()};
const DB={
pernas:`Agachamento livre|Barra|m
Agachamento no smith|Smith|i
Agachamento goblet|Halter|i
Agachamento búlgaro|Halter|a
Agachamento hack|Máquina|m
Leg press 45°|Máquina|i
Leg press horizontal|Máquina|i
Cadeira extensora|Máquina|i
Cadeira flexora|Máquina|i
Mesa flexora|Máquina|m
Stiff com barra|Barra|m
Stiff com halteres|Halter|i
Afundo com halteres|Halter|i
Passada andando|Halter|m
Avanço no smith|Smith|m
Elevação pélvica|Barra|m
Ponte de glúteos|Peso corporal|i
Agachamento sumô|Halter|i
Panturrilha em pé|Máquina|i
Panturrilha sentado|Máquina|i`,
bracos:`Rosca direta com barra|Barra|i
Rosca alternada|Halter|i
Rosca martelo|Halter|i
Rosca concentrada|Halter|m
Rosca scott|Máquina|m
Rosca na polia baixa|Polia|i
Rosca inversa|Barra|m
Rosca 21|Barra|a
Tríceps na polia com corda|Polia|m
Tríceps na polia com barra reta|Polia|i
Tríceps testa|Barra W|m
Tríceps francês|Halter|m
Tríceps coice|Halter|i
Mergulho no banco|Peso corporal|m
Tríceps na máquina|Máquina|i
Tríceps unilateral na polia|Polia|m
Rosca de punho|Barra|i
Rosca de punho inversa|Halter|i
Rosca de antebraço na polia|Polia|m
Pegada de fazendeiro|Halter|i`,
peito:`Supino reto com barra|Barra|m
Supino reto com halteres|Halter|m
Supino inclinado com barra|Barra|m
Supino inclinado com halteres|Halter|m
Supino declinado|Barra|a
Supino na máquina|Máquina|i
Supino no smith|Smith|m
Crucifixo reto|Halter|i
Crucifixo inclinado|Halter|m
Crucifixo peitoral na máquina|Máquina|i
Voador na polia|Polia|m
Crossover alto|Polia|m
Crossover baixo|Polia|m
Flexão de braço|Peso corporal|i
Flexão inclinada|Peso corporal|i
Flexão com palmas|Peso corporal|a
Pullover com halter|Halter|m
Paralelas para peito|Peso corporal|a
Press unilateral na polia|Polia|m
Svend press|Anilha|i`,
costas:`Puxada alta frente|Polia|i
Puxada alta aberta|Polia|i
Puxada supinada|Polia|i
Puxada com triângulo|Polia|i
Barra fixa|Peso corporal|a
Barra fixa assistida|Máquina|i
Remada curvada com barra|Barra|m
Remada curvada com halteres|Halter|m
Remada serrote|Halter|i
Remada baixa|Polia|i
Remada cavalinho|Máquina|m
Remada na máquina|Máquina|i
Remada unilateral na polia|Polia|m
Pulldown com corda|Polia|m
Levantamento terra|Barra|a
Hiperextensão lombar|Banco|i
Remada alta|Barra|m
Encolhimento com halteres|Halter|i
Crucifixo inverso na máquina|Máquina|i
Pullover na polia|Polia|m`,
ombros:`Desenvolvimento com halteres|Halter|i
Desenvolvimento com barra|Barra|m
Desenvolvimento na máquina|Máquina|i
Desenvolvimento Arnold|Halter|m
Elevação lateral|Halter|i
Elevação lateral na polia|Polia|m
Elevação lateral na máquina|Máquina|i
Elevação frontal com halteres|Halter|i
Elevação frontal com anilha|Anilha|i
Elevação frontal na polia|Polia|m
Crucifixo inverso com halteres|Halter|m
Voador inverso|Máquina|i
Face pull|Polia|m
Remada alta com barra|Barra|m
Remada alta na polia|Polia|m
Encolhimento com barra|Barra|i
Encolhimento no smith|Smith|i
Press militar|Barra|a
Arremesso com halter|Halter|a
Elevação em Y|Halter|m`,
abdomen:`Abdominal reto|Peso corporal|i
Abdominal infra|Peso corporal|i
Abdominal oblíquo|Peso corporal|i
Abdominal bicicleta|Peso corporal|i
Abdominal canivete|Peso corporal|m
Abdominal na máquina|Máquina|i
Abdominal na polia|Polia|m
Abdominal em pé na polia|Polia|a
Elevação de pernas na barra|Barra|a
Elevação de pernas deitado|Peso corporal|i
Prancha frontal|Peso corporal|i
Prancha lateral|Peso corporal|m
Prancha com toque no ombro|Peso corporal|m
Escalador|Peso corporal|m
Russian twist|Anilha|m
Roda abdominal|Roda|a
Abdominal declinado|Banco|m
Crunch invertido|Peso corporal|m
Dead bug|Peso corporal|i
Rotação na polia|Polia|m`};
const NV={i:'Iniciante',m:'Intermediário',a:'Avançado'};
const PD={pernas:'Fortalece coxas, glúteos e panturrilhas. Mantenha os joelhos alinhados com os pés.',bracos:'Isola os músculos do braço. Evite balançar o tronco para ajudar no movimento.',peito:'Foca o peitoral. Mantenha as escápulas firmes e controle a descida.',costas:'Fortalece as costas e a postura. Leve os cotovelos para trás ao puxar.',ombros:'Trabalha os feixes do ombro. Suba sem usar impulso do corpo.',abdomen:'Fortalece o core. Contraia o abdômen e não prenda a respiração.'};
let _id=0;
const EXS=GR.flatMap(g=>DB[g].split('\n').map((l,i)=>{const[nome,equip,n]=l.split('|');return{id:++_id,g,nome,grupo:NOMES[g],nivel:NV[n],equip,desc:PD[g],svg:svgDe(nome,g,i)}}));
function fichaAuto(n){const d=Array.from({length:n},()=>[]);['pernas','peito','costas','ombros','bracos','abdomen'].forEach((g,i)=>d[i%n].push(g));
  return{titulo:`Plano de ${n} dias por semana`,personal:'DragonFit',dias:d.map((gs,i)=>({nome:`Treino ${String.fromCharCode(65+i)}: ${gs.map(g=>NOMES[g]).join(' e ')}`,
    itens:gs.flatMap(g=>EXS.filter(e=>e.g===g&&e.nivel==='Iniciante').slice(0,3).map(e=>({ex:e.id,s:3,r:'12',c:null,d:60})))}))}}
function biblioteca(el){let g='pernas',q='',n='';
  const des=()=>{const l=EXS.filter(e=>e.g===g&&(!n||e.nivel===n)&&(!q||e.nome.toLowerCase().includes(q)));
    el.querySelector('.bg').innerHTML=l.map((x,i)=>cardEx(x,i+1)).join('')||'<p class="sub">Nenhum exercício encontrado.</p>';el.querySelector('.cnt').textContent=l.length+' exercícios'};
  el.innerHTML=`<div class="tabs">${GR.map(k=>`<button class="tab" data-g="${k}" aria-selected="${k===g}">${NOMES[k]}</button>`).join('')}</div><div class="filtros"><input class="q" placeholder="Buscar exercício" aria-label="Buscar exercício" style="max-width:260px"><select class="nv" aria-label="Nível" style="max-width:200px"><option value="">Todos os níveis</option><option>Iniciante</option><option>Intermediário</option><option>Avançado</option></select><span class="cnt sub" style="align-self:center;margin:0"></span></div><div class="grid bg"></div>`;
  el.querySelector('.tabs').onclick=e=>{const b=e.target.closest('[data-g]');if(b){g=b.dataset.g;el.querySelectorAll('[data-g]').forEach(x=>x.setAttribute('aria-selected',x===b));des()}};
  el.querySelector('.q').oninput=e=>{q=e.target.value.toLowerCase();des()};el.querySelector('.nv').onchange=e=>{n=e.target.value;des()};des()}
const D7=['Dom','Seg','Ter','Qua','Qui','Sex','Sáb'];
function getSt(){try{return JSON.parse(localStorage.getItem('dragon:aluno:1'))}catch(e){return null}}
function setSt(o){try{localStorage.setItem('dragon:aluno:1',JSON.stringify(o))}catch(e){}}
const X=n=>EXS.find(e=>e.nome===n).id;

const cardEx=(x,n,extra='')=>`<article class="ex"><h3>${n?n+'. ':''}${x.nome}</h3><div class="ex-img">${x.svg}</div><p>${x.desc}</p><div class="tags">${x.grupo} / ${x.nivel} / ${x.equip}</div>${extra}</article>`;

const USERS=[
 {email:'aluno@teste.com',senha:'123456',papel:'aluno',id:1,nome:'Lucas Almeida'},
 {email:'professor@teste.com',senha:'123456',papel:'professor',nome:'Carla Mendes'}];
const ALUNOS=[{id:1,nome:'Lucas Almeida',plano:'Completo'},{id:2,nome:'Marina Costa',plano:'Básico'},{id:3,nome:'Pedro Santos',plano:'Premium'}];
const FICHA1={titulo:'Hipertrofia em 3 dias',personal:'Carla Mendes',dias:[
 {nome:'Treino A: Peito e tríceps',itens:[{ex:X('Crucifixo peitoral na máquina'),s:4,r:'12',c:30,d:60},{ex:X('Tríceps na polia com corda'),s:3,r:'12',c:25,d:45},{ex:X('Tríceps na polia com barra reta'),s:3,r:'10',c:30,d:45}]},
 {nome:'Treino B: Pernas',itens:[{ex:X('Cadeira extensora'),s:4,r:'15',c:40,d:60},{ex:X('Panturrilha sentado'),s:4,r:'20',c:50,d:45}]},
 {nome:'Treino C: Costas e abdômen',itens:[{ex:X('Puxada alta frente'),s:4,r:'12',c:45,d:60},{ex:X('Abdominal em pé na polia'),s:3,r:'15',c:20,d:45}]}]};
function getFichas(){try{return JSON.parse(localStorage.getItem('fichas2'))||{1:FICHA1}}catch(e){return {1:FICHA1}}}
function saveFichas(o){try{localStorage.setItem('fichas2',JSON.stringify(o))}catch(e){}}
function exigir(papel){let s=null;try{s=JSON.parse(sessionStorage.getItem('sessao'))}catch(e){}
  if(!s||s.papel!==papel){location.replace('login.html');return null}return s}
function sair(){try{sessionStorage.removeItem('sessao')}catch(e){}location.href='login.html'}
if(matchMedia('(prefers-reduced-motion:reduce)').matches)new MutationObserver(()=>document.querySelectorAll('svg').forEach(s=>s.pauseAnimations&&s.pauseAnimations())).observe(document.documentElement,{childList:true,subtree:true});
