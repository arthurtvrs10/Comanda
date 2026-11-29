package br.varthex;

import java.util.List;
import org.springframework.http.HttpStatus;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;

@RestController
@RequestMapping("/api/produtos")
public class Catalogo {
    public record Produto(Long id,String categoria,String nome,int centavos,String unidade,boolean ativo) {}
    private final JdbcTemplate db;
    Catalogo(JdbcTemplate db){this.db=db;}
    @GetMapping
    public List<Produto> ativos(){return listar(" where ativo=true");}
    @Permitir({"GESTOR"}) @GetMapping("/todos")
    public List<Produto> todos(){return listar("");}
    private List<Produto> listar(String filtro){
        return db.query("select id,categoria,nome,centavos,unidade,ativo from produto"+filtro+" order by categoria,nome,id",
            (r,i)->new Produto(r.getLong(1),r.getString(2),r.getString(3),r.getInt(4),r.getString(5),r.getBoolean(6)));
    }
    private void validar(Produto p){
        if(p.nome()==null || p.nome().isBlank() || p.nome().length()>80 || p.categoria()==null ||
           p.categoria().isBlank() || p.categoria().length()>60 || p.centavos()<1 ||
           (!"UN".equals(p.unidade()) && !"KG".equals(p.unidade()))) throw new ResponseStatusException(HttpStatus.BAD_REQUEST);
    }
    @Permitir({"GESTOR"}) @PostMapping
    public void cadastrar(@RequestBody Produto p){
        validar(p);
        db.update("insert into produto(categoria,nome,centavos,unidade,ativo) values(?,?,?,?,?)",
            p.categoria().trim(),p.nome().trim(),p.centavos(),p.unidade(),p.ativo());
    }
    @Permitir({"GESTOR"}) @PutMapping("/{id}")
    public void editar(@PathVariable long id,@RequestBody Produto p){
        validar(p);
        if(db.update("update produto set categoria=?,nome=?,centavos=?,unidade=?,ativo=? where id=?",
            p.categoria().trim(),p.nome().trim(),p.centavos(),p.unidade(),p.ativo(),id)==0) throw new ResponseStatusException(HttpStatus.NOT_FOUND);
    }
}
