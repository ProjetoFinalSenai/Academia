// Dados de exemplo. Quando a API C# estiver no ar, o fetch abaixo passa a usar os planos reais.
const PLANOS_MOCK = [
  {nome:'Básico', preco:89.9, itens:['Musculação livre','Ficha com personal','1 unidade']},
  {nome:'Completo', preco:119.9, destaque:true, itens:['Musculação + aulas coletivas','Ficha com personal','Todas as unidades']},
  {nome:'Premium', preco:169.9, itens:['Tudo do Completo','Avaliação física mensal','Traga um convidado por mês']}
];
const UNIDADES = [['Centro',42],['Jardins',78],['Farolândia',23]];
const brl = v => v.toLocaleString('pt-BR',{style:'currency',currency:'BRL'});

async function carregarPlanos(){
  try{
    const r = await fetch('/api/planos');
    if(!r.ok) throw 0;
    const dados = await r.json();
    return dados.map((p,i)=>({
      nome:p.nome,
      preco:Number(p.valorMensal),
      destaque:i===1,
      itens:[
        p.duracaoMeses>1 ? `Contrato de ${p.duracaoMeses} meses` : 'Plano mensal',
        'Musculação livre','Ficha com personal'
      ]
    }));
  }catch(e){ return PLANOS_MOCK; }
}

function desenharPlanos(planos){
  document.getElementById('plans').innerHTML = planos.map(p=>`
    <article class="plan${p.destaque?' feat':''}">
      ${p.destaque?'<span class="tag">Mais escolhido</span>':''}
      <h3>${p.nome}</h3>
      <div class="price">${brl(p.preco)}<small>/mês</small></div>
      <ul>${p.itens.map(i=>`<li>${i}</li>`).join('')}</ul>
      <a class="btn${p.destaque?'':' alt'}" href="#aula">Quero este plano</a>
    </article>`).join('');
}

function desenharLotacao(){
  document.getElementById('lotacao').innerHTML = UNIDADES.map(([n,v])=>`
    <div class="unit">
      <div class="row"><span>${n}</span><span>${v}%</span></div>
      <div class="bar" role="img" aria-label="${n}: ${v}% de lotação"><i class="${v>70?'high':''}" style="width:${v}%"></i></div>
    </div>`).join('');
}

desenharLotacao();
carregarPlanos().then(desenharPlanos);

// ===== Cronograma de aulas (API futura: GET /api/aulas) =====
const DIAS = ['Dom','Seg','Ter','Qua','Qui','Sex','Sáb'];
const BASE = [
  ['06:00','Funcional','Carlos','Centro',[1,3,5],4],
  ['07:30','Spinning','Marina','Jardins',[1,2,4],12],
  ['12:15','Cross','Rafael','Farolândia',[2,4,6],3],
  ['18:00','Yoga','Helena','Centro',[1,3],15],
  ['19:00','Musculação guiada','Carlos','Jardins',[1,2,3,4,5],20],
  ['20:00','Dança','Marina','Farolândia',[2,4],10],
  ['09:00','Funcional','Rafael','Jardins',[6],8],
  ['09:00','Spinning','Marina','Centro',[0],10]
];
const AULAS_MOCK = BASE.flatMap(([hora,modalidade,professor,unidade,dias,vagas]) =>
  dias.map(dia => ({dia,hora,modalidade,professor,unidade,vagas})));

async function carregarAulas(){
  try{
    const r = await fetch('/api/aulas');
    if(!r.ok) throw 0;
    return (await r.json()).map(a => ({
      dia:a.diaSemana ?? a.dia, hora:String(a.hora).slice(0,5),
      modalidade:a.modalidade, professor:a.professor, unidade:a.unidade, vagas:a.vagas
    }));
  }catch(e){ return AULAS_MOCK; }
}

let aulas = [], diaSel = new Date().getDay();
const $ = id => document.getElementById(id);

function iniciarCronograma(lista){
  aulas = lista;
  const opcoes = (id, rotulo, vals) => $(id).innerHTML =
    `<option value="">${rotulo}</option>` + vals.map(v => `<option>${v}</option>`).join('');
  opcoes('fMod','Todas as modalidades',[...new Set(aulas.map(a => a.modalidade))]);
  opcoes('fUni','Todas as unidades',[...new Set(aulas.map(a => a.unidade))]);
  $('dias').innerHTML = DIAS.map((d,i) => `<button class="tab" role="tab" data-d="${i}">${d}</button>`).join('');
  $('dias').onclick = e => { const b = e.target.closest('.tab'); if(b){ diaSel = +b.dataset.d; mostrarAulas(); } };
  $('fMod').onchange = $('fUni').onchange = mostrarAulas;
  mostrarAulas();
}

function mostrarAulas(){
  document.querySelectorAll('.tab').forEach(b => b.setAttribute('aria-selected', +b.dataset.d === diaSel));
  const m = $('fMod').value, u = $('fUni').value;
  const lista = aulas
    .filter(a => a.dia === diaSel && (!m || a.modalidade === m) && (!u || a.unidade === u))
    .sort((x,y) => x.hora.localeCompare(y.hora));
  $('aulas').innerHTML = lista.length ? lista.map(a => `
    <div class="aula">
      <div class="hora">${a.hora}</div>
      <div><b>${a.modalidade}</b><small>Prof. ${a.professor}, unidade ${a.unidade}</small></div>
      <div><span class="vagas${a.vagas <= 5 ? ' baixa' : ''}">${a.vagas} vagas</span><br><a class="btn" href="#aula">Reservar</a></div>
    </div>`).join('')
    : '<p class="vazio">Sem aulas nesse dia com esses filtros. Troque o dia ou limpe os filtros.</p>';
}

carregarAulas().then(iniciarCronograma);
