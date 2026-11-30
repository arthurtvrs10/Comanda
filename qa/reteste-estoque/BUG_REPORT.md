# Defeitos observados

## QA-EST-01 — Expectativas da barra superior ficaram desatualizadas

Confirmado. Severidade média, prioridade P1. Os testes `CarregamentoDeXamlTests.RibbonPreservaConteudoFiltrosPermissoesETemaEntreSessoes` e `ServidorJanelaTests.PrincipalAgrupaDestinosECozinhaTemCategoriaPropria` esperam quatro categorias. Receberam cinco, com **Estoque** entre Principal e Cozinha. A categoria é esperada pelo requisito atual e foi aberta no smoke. A asserção antecipada impede validar o restante desses dois testes. Atualizar a expectativa exata, adicionar verificação do destino Estoque e retestar as transições de perfil. [Evidência R01](evidence/sumario.md).

## QA-EST-02 — Inventário do esquema SQLite ficou desatualizado

Confirmado. Severidade média, prioridade P1. `VarthexComandaDbContextTests.Migrate_EmBancoVazio_CriaTodasAsSeteTabelas` executa a migração e compara as tabelas com uma lista que antecede `compra_insumo` e `insumo_estoque`. A divergência observada é na expectativa do teste. Atualizar a lista, manter a comparação exata e retestar também a atualização de uma base descendente da release. [Evidência R01](evidence/sumario.md).

## Execuções interrompidas pelo ambiente

A primeira tentativa de build da solução encontrou o executável da sessão isolada em uso. A primeira tentativa de build do site compilou TypeScript e falhou por `EPERM` ao escrever a saída estática. A consulta inicial ao registro npm falhou em DNS. Essas ocorrências são registradas como evidência de ambiente, separadas de defeitos do código.
