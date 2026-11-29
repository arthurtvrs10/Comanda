package br.varthex;

import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import jakarta.servlet.http.HttpSession;
import java.lang.annotation.*;
import java.util.Locale;
import org.springframework.context.annotation.Configuration;
import org.springframework.dao.DuplicateKeyException;
import org.springframework.http.HttpStatus;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.method.HandlerMethod;
import org.springframework.web.servlet.HandlerInterceptor;
import org.springframework.web.servlet.config.annotation.*;
import org.springframework.web.server.ResponseStatusException;

@Retention(RetentionPolicy.RUNTIME)
@Target(ElementType.METHOD)
@interface Permitir { String[] value(); }

@Configuration
class Permissoes implements WebMvcConfigurer {
    public void addInterceptors(InterceptorRegistry registry) {
        registry.addInterceptor(new HandlerInterceptor() {
            public boolean preHandle(HttpServletRequest req,HttpServletResponse res,Object handler) {
                if (!(handler instanceof HandlerMethod method)) return true;
                var regra=method.getMethodAnnotation(Permitir.class);
                if (regra!=null && regra.value().length==0) return true;
                var sessao=req.getSession(false);
                var usuario=sessao==null?null:(Acesso.Usuario)sessao.getAttribute("usuario");
                if (usuario==null) throw new ResponseStatusException(HttpStatus.UNAUTHORIZED);
                if (regra!=null && !java.util.List.of(regra.value()).contains(usuario.perfil()))
                    throw new ResponseStatusException(HttpStatus.FORBIDDEN);
                return true;
            }
        }).addPathPatterns("/api/**");
    }
}

@RestController
@RequestMapping("/api")
public class Acesso {
    public record Usuario(String login,String perfil) {}
    public record Cadastro(String login,String senha,String perfil) {}
    public record Estado(boolean primeiroAcesso,Usuario usuario) {}
    private final JdbcTemplate db;
    private final BCryptPasswordEncoder hash=new BCryptPasswordEncoder(12);
    Acesso(JdbcTemplate db){this.db=db;}

    @Permitir({}) @GetMapping("/sessao")
    public Estado estado(HttpServletRequest req){
        var s=req.getSession(false);
        return new Estado(db.queryForObject("select count(*) from operador",Long.class)==0,
            s==null?null:(Usuario)s.getAttribute("usuario"));
    }
    @Permitir({}) @PostMapping("/primeiro-acesso") @Transactional
    public Usuario primeiro(@RequestBody Cadastro c,HttpServletRequest req){
        if (!estado(req).primeiroAcesso()) throw new ResponseStatusException(HttpStatus.CONFLICT);
        try {db.update("insert into instalacao(id) values(1)");}
        catch(DuplicateKeyException e){throw new ResponseStatusException(HttpStatus.CONFLICT);}
        var user=criar(c,"GESTOR");
        return iniciar(req,user);
    }
    @Permitir({"GESTOR"}) @PostMapping("/operadores")
    public Usuario operador(@RequestBody Cadastro c){
        if (!"GARCOM".equals(c.perfil()) && !"CAIXA".equals(c.perfil())) throw new ResponseStatusException(HttpStatus.BAD_REQUEST);
        return criar(c,c.perfil());
    }
    private Usuario criar(Cadastro c,String perfil){
        String nome=normalizar(c.login());
        if (!nome.matches("[a-z0-9._-]{2,60}") || c.senha()==null || c.senha().length()<8 ||
            c.senha().getBytes(java.nio.charset.StandardCharsets.UTF_8).length>72)
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST);
        try {db.update("insert into operador(login,senha,perfil) values(?,?,?)",nome,hash.encode(c.senha()),perfil);}
        catch(DuplicateKeyException e){throw new ResponseStatusException(HttpStatus.CONFLICT);}
        return new Usuario(nome,perfil);
    }
    private String normalizar(String login){return login==null?"":login.trim().toLowerCase(Locale.ROOT);}
    @Permitir({}) @PostMapping("/login")
    public Usuario login(@RequestBody Cadastro c,HttpServletRequest req){
        var users=db.query("select login,senha,perfil from operador where login=?",(r,i)->
            c.senha()!=null && hash.matches(c.senha(),r.getString(2))?new Usuario(r.getString(1),r.getString(3)):null,normalizar(c.login()));
        if(users.isEmpty() || users.get(0)==null) throw new ResponseStatusException(HttpStatus.UNAUTHORIZED);
        return iniciar(req,users.get(0));
    }
    private Usuario iniciar(HttpServletRequest req,Usuario u){
        HttpSession anterior=req.getSession(false);
        if(anterior!=null) anterior.invalidate();
        req.getSession(true).setAttribute("usuario",u);
        return u;
    }
    @PostMapping("/logout")
    public void sair(HttpServletRequest req){req.getSession().invalidate();}
}
