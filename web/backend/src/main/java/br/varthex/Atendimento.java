package br.varthex;

import java.util.List;
import java.util.UUID;
import org.springframework.boot.ApplicationArguments;
import org.springframework.boot.ApplicationRunner;
import org.springframework.http.HttpStatus;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;

@RestController
@RequestMapping("/api/comandas")
public class Atendimento {
    private final JdbcTemplate db;
    Atendimento(JdbcTemplate db) { this.db = db; }

    public record Item(String nome, int centavos) {}
    public record Conta(int numero, String pessoa, int mesa, boolean encerrada, List<Item> itens, int total) {}
    public record Lancamento(UUID operacao) {}
    public record Recebimento(int esperado, String forma) {}

    private Conta consultar(int numero) {
        var itens = db.query("select descricao, centavos from item where numero=? order by id",
            (r,i) -> new Item(r.getString(1),r.getInt(2)), numero);
        return db.query("select pessoa,mesa,encerrada from comanda where numero=?",
            (r,i) -> new Conta(numero,r.getString(1),r.getInt(2),r.getBoolean(3),itens,itens.stream().mapToInt(Item::centavos).sum()), numero)
            .stream().findFirst().orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND));
    }

    private void travar(int numero) {
        if (db.queryForList("select numero from comanda where numero=? for update",Integer.class,numero).isEmpty())
            throw new ResponseStatusException(HttpStatus.NOT_FOUND);
    }

    @GetMapping
    @Transactional(readOnly=true,isolation=org.springframework.transaction.annotation.Isolation.REPEATABLE_READ)
    public List<Conta> listar() {
        return db.queryForList("select numero from comanda order by numero",Integer.class).stream().map(this::consultar).toList();
    }

    @Permitir({"GESTOR","GARCOM"})
    @PostMapping("/{numero}/cafe")
    @Transactional
    public Conta cafe(@PathVariable int numero,@RequestBody Lancamento pedido) {
        if (pedido.operacao()==null) throw new ResponseStatusException(HttpStatus.BAD_REQUEST);
        travar(numero);
        String chave=pedido.operacao().toString();
        var anterior=db.queryForList("select numero from item where operacao=?",Integer.class,chave);
        if (anterior.equals(List.of(numero))) return consultar(numero);
        if (!anterior.isEmpty() || consultar(numero).encerrada()) throw new ResponseStatusException(HttpStatus.CONFLICT);
        db.update("insert into item(numero,descricao,centavos,operacao) values(?,?,?,?)",numero,"Café coado",500,chave);
        return consultar(numero);
    }

    @Permitir({"GESTOR","CAIXA"})
    @PostMapping("/{numero}/receber")
    @Transactional
    public Conta receber(@PathVariable int numero,@RequestBody Recebimento pagamento) {
        travar(numero);
        Conta conta=consultar(numero);
        if (!"Pix".equals(pagamento.forma()) || pagamento.esperado()!=conta.total()) throw new ResponseStatusException(HttpStatus.CONFLICT);
        if (!conta.encerrada()) {
            db.update("insert into venda(numero,centavos,forma) values(?,?,?)",numero,conta.total(),pagamento.forma());
            db.update("update comanda set encerrada=true where numero=?",numero);
        }
        return consultar(numero);
    }
}

@org.springframework.context.annotation.Profile("demo")
@Component
class MassaDemonstracao implements ApplicationRunner {
    private final JdbcTemplate db;
    MassaDemonstracao(JdbcTemplate db) { this.db=db; }
    @Transactional
    public void run(ApplicationArguments args) {
        if (db.queryForObject("select count(*) from comanda",Integer.class)>0) return;
        db.update("insert into comanda(numero,pessoa,mesa) values(21,'Ana',7),(22,'Bia',7)");
        db.update("insert into item(numero,descricao,centavos,operacao) values(21,'Almoço',1800,'inicial-21'),(22,'Prato do dia',2500,'inicial-22')");
    }
}


