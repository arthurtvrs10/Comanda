package br.varthex;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.web.servlet.MockMvc;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.*;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@org.springframework.test.context.ActiveProfiles("demo")
@SpringBootTest(properties="spring.datasource.url=jdbc:h2:mem:fluxo;MODE=PostgreSQL")
@org.springframework.test.context.TestExecutionListeners(org.springframework.test.context.support.DependencyInjectionTestExecutionListener.class)
@AutoConfigureMockMvc
class AtendimentoTest {
    @Autowired MockMvc api;
    @Test void fechamentoIndividualPreservaSaldoDaOutraPessoa() throws Exception {
        var session=(org.springframework.mock.web.MockHttpSession)api.perform(post("/api/primeiro-acesso").contentType("application/json")
            .content("{\"login\":\"gestor\",\"senha\":\"senha-teste\"}")).andExpect(status().isOk()).andReturn().getRequest().getSession();
        for (int i=0;i<2;i++)
            api.perform(post("/api/comandas/22/cafe").session(session).contentType("application/json")
                .content("{\"operacao\":\"fadce0a9-2bcb-4d69-bb72-a9415ab8c43f\"}"))
                .andExpect(status().isOk()).andExpect(jsonPath("$.total").value(3000));
        api.perform(post("/api/comandas/21/receber").session(session).contentType("application/json")
            .content("{\"forma\":\"Pix\",\"esperado\":1000}")).andExpect(status().isConflict());
        for (int i=0;i<2;i++)
            api.perform(post("/api/comandas/21/receber").session(session).contentType("application/json")
                .content("{\"forma\":\"Pix\",\"esperado\":1800}")).andExpect(status().isOk());
        api.perform(get("/api/comandas").session(session)).andExpect(status().isOk())
            .andExpect(jsonPath("$[0].encerrada").value(true))
            .andExpect(jsonPath("$[1].encerrada").value(false))
            .andExpect(jsonPath("$[1].total").value(3000));
    }
}



