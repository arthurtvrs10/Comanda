# Plano de regressão

| Ordem | ID / risco | Exercício | Critério | Quando |
|---|---|---|---|---|
| 1 | QA-01 | Exportar main e executar a solução Release sem ajustes de caminho | Sem MSB3030, suíte Desktop inicia | Cada alteração de estrutura e PR |
| 2 | QA-02/03 | Gerar massa limpa; exercitar 99/100, faixa explícita a partir de 1, último número, retry e concorrência HTTP | Default 100, legado preservado, sem repetição de item ou divergência de centavos | Cada mudança de numeração/API |
| 3 | QA-04 | Comparar migrações em main e árvore oficial, testar instalação limpa e atualização em SQLite descartável | Migrações previstas por variante e sem módulo vetado na release | Cada release |
| 4 | QA-05/SEC-01 | npm ci, lint, tipos, audit e build; smoke de /, /termos e /privacidade | Sem falha de build ou alerta alto aplicável sem resolução | A cada lockfile e release |
| 5 | Dinheiro e acesso | Abrir, adicionar, cancelar, fechar em pagamento misto sintético, reabrir histórico e testar operação negada por perfil | Total e registros consistentes, política aplicada no servidor | Cada alteração crítica |
| 6 | Recuperação | Backup válido e corrompido, restauração em banco separado, conferir integridade e dados | Corrompido rejeitado, íntegro recupera conteúdo e fotos | Antes de release |
| 7 | Campo | Tela pequena, teclado, zoom, impressoras USB/rede, cozinha usando caixa, Android QR em dispositivo de QA | Ações acessíveis, ticket correto, QR aceito | Antes de piloto |
| 8 | Web/nuvem/distribuição | Spring/H2 sintético, Compose isolado, testes de papéis, entrega de e-mail sandbox, instalador e proveniência | Nenhum serviço de produção; papéis e hashes verificados | Antes de implantar |
