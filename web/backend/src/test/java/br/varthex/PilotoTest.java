package br.varthex;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.mock.web.MockHttpSession;
import org.springframework.test.context.TestExecutionListeners;
import org.springframework.test.context.support.DependencyInjectionTestExecutionListener;
import org.springframework.test.web.servlet.MockMvc;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.*;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@SpringBootTest(properties="spring.datasource.url=jdbc:h2:mem:piloto;MODE=PostgreSQL")
@AutoConfigureMockMvc
@TestExecutionListeners(DependencyInjectionTestExecutionListener.class)
class PilotoTest {
    @Autowired MockMvc api;
    private String dados(String login,String perfil){
        return "{\"login\":\""+login+"\",\"perfil\":\""+perfil+"\",\"senha\":\"somente-teste\"}";
    }
    private MockHttpSession entrar(String rota,String login) throws Exception {
        return (MockHttpSession)api.perform(post("/api/"+rota).contentType("application/json").content(dados(login,"GESTOR")))
            .andExpect(status().isOk()).andReturn().getRequest().getSession();
    }
    @Test void prepararLoja() throws Exception {
        api.perform(get("/api/comandas")).andExpect(status().isUnauthorized());
        var gestor=entrar("primeiro-acesso","gestor");
        api.perform(post("/api/primeiro-acesso").contentType("application/json").content(dados("outro","GESTOR"))).andExpect(status().isConflict());
        api.perform(get("/api/comandas").session(gestor)).andExpect(jsonPath("$.length()").value(0));
        for(String perfil:new String[]{"GARCOM","CAIXA"}) {
            api.perform(post("/api/operadores").session(gestor).contentType("application/json").content(dados(perfil,perfil))).andExpect(status().isOk());
        }
        var garcom=entrar("login","garcom");
        var caixa=entrar("login","caixa");
        api.perform(get("/api/comandas").session(caixa)).andExpect(status().isOk());
        String produto="{\"nome\":\"Almoço\",\"categoria\":\"Refeições\",\"centavos\":4000,\"unidade\":\"KG\",\"ativo\":true}";
        api.perform(post("/api/produtos").session(gestor).contentType("application/json").content(produto)).andExpect(status().isOk());
        api.perform(put("/api/produtos/1").session(garcom).contentType("application/json").content(produto)).andExpect(status().isForbidden());
        api.perform(get("/api/produtos").session(garcom)).andExpect(jsonPath("$[0].centavos").value(4000));
        api.perform(put("/api/produtos/1").session(gestor).contentType("application/json").content(produto.replace("true","false"))).andExpect(status().isOk());
        api.perform(get("/api/produtos").session(garcom)).andExpect(jsonPath("$.length()").value(0));
        api.perform(get("/api/produtos/todos").session(gestor)).andExpect(jsonPath("$[0].ativo").value(false));
    }
}
