'use client';
import {useEffect,useState} from 'react';

async function api(rota,method='GET',dados) {
  const resposta=await fetch('/api/'+rota,{method,cache:'no-store',
    headers:dados?{'Content-Type':'application/json'}:undefined,
    body:dados?JSON.stringify(dados):undefined});
  if (!resposta.ok) throw new Error(({401:'Confira o login e a senha.',403:'Perfil sem permissão.',409:'Cadastro já existente.',400:'Confira os campos informados.'})[resposta.status]||'Não foi possível salvar ou consultar os dados.');
  const texto=await resposta.text();
  return texto?JSON.parse(texto):null;
}

export function Portal({children}) {
  const [estado,setEstado]=useState(null),[erro,setErro]=useState(''),[ocupado,setOcupado]=useState(false);
  const [aba,setAba]=useState('atendimento');
  function carregar(){api('sessao').then(s=>{setEstado(s);setErro('');}).catch(e=>setErro(e.message));}
  useEffect(()=>{carregar();},[]);
  async function entrar(e){
    e.preventDefault();setOcupado(true);setErro('');
    try {
      const usuario=await api(estado.primeiroAcesso?'primeiro-acesso':'login','POST',Object.fromEntries(new FormData(e.target)));
      setEstado({primeiroAcesso:false,usuario});
    } catch(e){setErro(e.message);}finally{setOcupado(false);}
  }
  if (!estado) return <section><p>{erro||'Consultando instalação…'}</p>{erro&&<button onClick={carregar}>Tentar novamente</button>}</section>;
  if (!estado.usuario) return <main className="acesso"><form onSubmit={entrar}><img width="62" src="/marca.svg" alt="Comanda por Varthex"/><h1>{estado.primeiroAcesso?'Cadastrar primeiro gestor':'Entrar no Comanda'}</h1>
    <label>Login<input name="login" required pattern="[a-zA-Z0-9._\-]{2,60}" autoComplete="username"/></label>
    <label>Senha<input type="password" name="senha" minLength={estado.primeiroAcesso?8:1} required autoComplete={estado.primeiroAcesso?'new-password':'current-password'}/></label>
    <button disabled={ocupado}>{estado.primeiroAcesso?'Criar acesso':'Entrar'}</button><p role="status">{erro}</p></form></main>;
  return <><div className="sessao"><b>{estado.usuario.login} · {estado.usuario.perfil}</b>
    {estado.usuario.perfil==='GESTOR'&&['atendimento','administração'].map(x=><button key={x} aria-pressed={aba===x} onClick={()=>setAba(x)}>{x}</button>)}
    <button onClick={async()=>{try{await api('logout','POST');setEstado({primeiroAcesso:false,usuario:null});setAba('atendimento');setErro('');}catch(e){setErro(e.message);}}}>Sair</button></div>
    {erro&&<p role="status">{erro}</p>}{aba==='atendimento'?children(estado.usuario):<Administracao/>}</>;
}

function Administracao(){
  const [produtos,setProdutos]=useState([]),[editar,setEditar]=useState(null),[msg,setMsg]=useState(''),[ocupado,setOcupado]=useState(false);
  useEffect(()=>{api('produtos/todos').then(setProdutos).catch(e=>setMsg(e.message));},[]);
  async function salvar(e,operador){
    e.preventDefault();const form=e.currentTarget;
    const d=Object.fromEntries(new FormData(form));
    setOcupado(true);setMsg('');
    try {
      if(operador) await api('operadores','POST',d);
      else {
        const produto={categoria:d.categoria,nome:d.nome,centavos:Math.round(Number(d.preco)*100),unidade:d.unidade,ativo:d.ativo==='on'};
        await api(editar?'produtos/'+editar.id:'produtos',editar?'PUT':'POST',produto);
        setProdutos(await api('produtos/todos'));setEditar(null);
      }
      form.reset();setMsg(operador?'Operador cadastrado.':'Produto salvo.');
    }catch(e){setMsg(e.message);}finally{setOcupado(false);}
  }
  return <main className="gestao"><section><h1>Administração</h1><p role="status">{msg}</p>
    <div className="colunas"><article><h2>Novo operador</h2><form onSubmit={e=>salvar(e,true)}>
    <label>Login<input name="login" required placeholder="Ex.: caixa.ana"/></label><label>Senha inicial<input name="senha" type="password" required minLength="8" autoComplete="new-password"/></label>
    <label>Perfil<select name="perfil"><option value="GARCOM">Garçom</option><option value="CAIXA">Caixa</option></select></label><button disabled={ocupado}>Cadastrar operador</button></form></article>
    <article><h2>{editar?'Editar produto':'Novo produto'}</h2><form key={editar?.id||'novo'} onSubmit={e=>salvar(e,false)}>
    <label>Categoria<input required maxLength="60" name="categoria" defaultValue={editar?.categoria}/></label><label>Nome<input required maxLength="80" name="nome" defaultValue={editar?.nome}/></label>
    <label>Preço em reais<input required name="preco" type="number" step="0.01" min="0.01" defaultValue={editar?editar.centavos/100:''}/></label>
    <label>Unidade<select name="unidade" defaultValue={editar?.unidade||'UN'}><option>UN</option><option>KG</option></select></label>
    <label><input type="checkbox" name="ativo" defaultChecked={editar?.ativo??true}/> Disponível para pedidos</label>
    <button disabled={ocupado}>Salvar produto</button>{editar&&<button type="button" onClick={()=>setEditar(null)}>Cancelar</button>}</form></article></div>
    <h2>Catálogo</h2>{produtos.length===0?<p>Nenhum produto cadastrado.</p>:<table><thead><tr><th>Produto</th><th>Preço</th><th>Situação</th><th>Ação</th></tr></thead><tbody>{produtos.map(p=><tr key={p.id}><td>{p.categoria} / {p.nome}</td><td>{(p.centavos/100).toLocaleString('pt-BR',{style:'currency',currency:'BRL'})} / {p.unidade}</td><td>{p.ativo?'Ativo':'Inativo'}</td><td><button onClick={()=>setEditar(p)}>Editar</button></td></tr>)}</tbody></table>}</section></main>;
}
