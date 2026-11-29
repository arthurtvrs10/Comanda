'use client';
import {Portal} from './Acesso';
import {useEffect,useRef,useState} from 'react';

const reais = cents => (cents/100).toLocaleString('pt-BR',{style:'currency',currency:'BRL'});
export default function Pagina() {
  return <Portal>{usuario=><Atendimento perfil={usuario.perfil}/>}</Portal>;
}
function Atendimento({perfil}) {
  const [contas,setContas]=useState([]);
  const [numero,selecionar]=useState(null);
  const [tela,abrir]=useState('grade');
  const [busca,filtrar]=useState('');
  const [filtro,setFiltro]=useState('Todas');
  const [aviso,avisar]=useState('');
  const [ocupado,aguardar]=useState(false);
  const [carregado,pronto]=useState(false);
  const trava=useRef(false);
  const conta=contas.find(c=>c.numero===numero);

  async function atualizar() {
    try {
      const r=await fetch('/api/comandas',{cache:'no-store'});
      if (!r.ok) throw Error();
      setContas(await r.json());
      pronto(true);
      avisar('');
    } catch { avisar('Servidor indisponível. Confira a conexão e atualize as comandas.'); }
  }
  useEffect(()=>{atualizar();},[]);

  async function gravar(tipo) {
    if (trava.current) return;
    trava.current=true;
    aguardar(true);
    try {
      const key='vcomanda-cafe-'+numero;
      let corpo;
      if (tipo==='cafe') {
        const id=sessionStorage.getItem(key)||crypto.randomUUID();
        sessionStorage.setItem(key,id);
        corpo={operacao:id};
      } else corpo={forma:'Pix',esperado:conta.total};
      const r=await fetch('/api/comandas/'+numero+'/'+tipo,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(corpo)});
      if (r.status===409) {
        await atualizar(); abrir('grade'); avisar('A comanda mudou. Confira o saldo antes de continuar.'); return;
      }
      if (!r.ok) throw Error();
      const atual=await r.json();
      if (tipo==='cafe') {sessionStorage.removeItem(key);}
      setContas(lista=>lista.map(c=>c.numero===numero?atual:c));
      abrir(tipo==='cafe'?'consumo':'grade');
      avisar(tipo==='cafe'?'Café lançado na comanda '+numero+'.':'Recebimento registrado. Comanda '+numero+' encerrada.');
    } catch { avisar('Resposta não confirmada. Repita a mesma ação para conferir o registro.'); }
    finally {trava.current=false;aguardar(false);}
  }
  function visualizar(c){selecionar(c.numero);abrir('consumo');avisar('');}
  const abertas=contas.filter(c=>!c.encerrada);
  const encerradas=contas.filter(c=>c.encerrada);
  const soma=lista=>lista.reduce((total,c)=>total+c.total,0);
  const visiveis=contas.filter(c=>
    (filtro==='Todas'||(filtro==='Abertas'?!c.encerrada:c.encerrada)) &&
    (c.numero+' '+c.pessoa).toLowerCase().includes(busca.trim().toLowerCase())
  );
  function navegar(destino) {setFiltro(destino);filtrar('');abrir('grade');avisar('');atualizar();}
  const indicadores=[
    ['Comandas abertas',abertas.length],
    ['Saldo em aberto',reais(soma(abertas))],
    ['Total recebido',reais(soma(encerradas))]
  ];
  return <div className="dashboard"><aside>
    <img className="logo" src="/comanda-horizontal.svg" alt="Comanda por Varthex"/>
    <nav aria-label="Atendimento">{['Todas','Abertas','Encerradas'].map((f,i)=>
      <button key={f} aria-current={f===filtro&&tela==='grade'?'page':undefined} disabled={ocupado} onClick={()=>navegar(f)}>
        <span aria-hidden="true">{['▦','◷','✓'][i]}</span>{['Visão geral','Comandas abertas','Encerradas'][i]}</button>)}</nav>
    <small className="local">Atendimento local</small>
  </aside><main><header><span>Atendimento</span><span aria-hidden="true"> / </span><strong>{tela==='grade'?'Painel de comandas':tela==='receber'?'Recebimento':'Consumo individual'}</strong></header>
    {aviso&&<p className="aviso" role="status">{aviso}</p>}
    {tela==='grade'?<section><div className="heading"><h1>Painel de comandas</h1><button onClick={atualizar}>Atualizar</button></div>
      <div className="indicadores">{indicadores.map(([nome,valor])=><article key={nome}><span>{nome}</span><strong>{carregado?valor:'—'}</strong></article>)}</div>
      <div className="painel"><div className="heading"><h2>{filtro==='Todas'?'Todas as comandas':'Comandas '+filtro.toLowerCase()}</h2>
        <input aria-label="Localizar por número ou cliente" value={busca} onChange={e=>filtrar(e.target.value)} placeholder="Buscar número ou cliente"/></div>
      <div className="grade">{visiveis.map(c=><button className="cartao" key={c.numero} onClick={()=>visualizar(c)}>
        <span className={c.encerrada?'livre':'normal'}>{c.encerrada?'Encerrada':'Aberta'}</span>
        <strong>Comanda {c.numero}</strong><span>{c.pessoa} · Mesa {c.mesa}</span><b>{reais(c.encerrada?0:c.total)}</b></button>)}</div>
      {carregado&&!visiveis.length&&<p>Nenhuma comanda encontrada.</p>}</div></section>:conta&&<section>
    <button disabled={ocupado} onClick={()=>{abrir('grade');atualizar();}}>← Voltar às comandas</button>
    <div className="colunas"><article><h2>{tela==='receber'?'Forma de pagamento':'Menu'}</h2>
    {tela==='receber'?<><h3>Pix</h3><p>Confirme o recebimento de {reais(conta.total)} na conta do estabelecimento.</p><button disabled={ocupado} onClick={()=>gravar('receber')}>Confirmar recebimento e finalizar</button></>:<button disabled={conta.encerrada||ocupado||perfil==='CAIXA'} onClick={()=>gravar('cafe')}>Adicionar café coado　{reais(500)}</button>}</article>
    <article><div className="bar"><b>COMANDA {conta.numero}</b><span>{conta.pessoa} · Mesa {conta.mesa}</span></div><table><thead><tr><th>Descrição</th><th>Total</th></tr></thead><tbody>{conta.itens.map((v,i)=><tr key={i}><td>{v.nome}</td><td>{reais(v.centavos)}</td></tr>)}</tbody></table>
    <div className="total"><span>{conta.encerrada?'Total recebido':'Total da comanda'}</span><strong>{reais(conta.total)}</strong></div>
    {tela==='consumo'&&!conta.encerrada&&<div className="acoes"><button disabled={ocupado} onClick={()=>abrir('grade')}>Concluir lançamento</button><button disabled={ocupado||perfil==='GARCOM'} onClick={()=>{abrir('receber');avisar('');}}>Pagar</button></div>}</article></div></section>}</main>
  </div>;
}

