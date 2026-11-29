# Plano de auditoria
Alvo principal: main 4d3266896f053d1aeaa575b342c589ce026950d6. Windows, Node 24 e .NET 10. Dados sintéticos e cópia temporária do Git. Produção, credenciais, pagamentos reais e dispositivos não serão usados.
Prioridades: abertura e fechamento de comandas, valores, permissões, persistência e recuperação; depois interfaces, serviços, Android e empacotamento. Primeiro build e suítes existentes; cargas e testes ativos de segurança estão fora desta execução. Gate: build limpo, fluxos críticos, integridade, autorização e recuperação comprovados.

## Reconhecimento

| Área | Arquitetura e fluxos | Perfis, dados e limites |
|---|---|---|
| Windows | WPF .NET, domínio e aplicação, EF Core/SQLite, ASP.NET Core local; catálogo, mesas, balcão, KDS, pagamentos, impressão, backup, licenciamento | Gestor, equipe do caixa e salão; banco sintético. Backup remoto, impressoras e pagamentos reais excluídos da execução. |
| Servidor local | Catálogo e fotos, consulta e abertura de comandas, lançamento de itens e chamadas de mesa; autenticação e controle de repetição | Fixtures do próprio servidor, oito chamadas concorrentes no teste existente, sem teste de carga. |
| Site | Next.js, páginas públicas de apresentação, termos, privacidade e metadados | Sem login. Build com URL de loopback. O README ainda descreve textos legais como minutas. |
| Serviços | Workers JavaScript, migrações SQL, criptografia e persistência de recuperação e transferência | Testes Node com fixtures locais. Cloudflare, entrega real de e-mail e chaves reais ficaram fora da execução. |
| Mobile | Android Java e interoperabilidade de licenças .NET, QR e planos | Operador do emissor, chaves sintéticas. Sem instalação em dispositivo. |
| Piloto Web local | Next.js, Spring Boot, Postgres no Compose e H2 nos testes; cadastro inicial, login, catálogo e perfis | Gestor, caixa e garçom. Atendimento integral descrito como futuro. Pasta local não versionada no HEAD; não incluir .env, banco ou dados no audit. |
| Publicação oficial | Branch codex/release-atual, contratos e manifesto de hashes | Desenvolvimento e publicação são revisões distintas. Não criar tag, release ou instalar durante a auditoria. |

Preparação: exportar a revisão com `git archive HEAD -- windows site mobile services` para uma pasta nova. Executar os comandos de [resultados](TEST_RESULTS.md) na cópia. Para reproduzir o Windows em Release, manter o layout original até registrar o primeiro resultado. O reteste Desktop pode copiar as duas pastas demo para a raiz da cópia; registrar a adaptação porque ela não faz parte do checkout limpo.

Ambiente: Windows, PowerShell, SDK .NET 10.0.401, Node 24.16.0 e JDK 21 configurado no script mobile. Nenhum teste de stress, fuzzing ou uso prolongado. Interromper em acesso inesperado a dados reais, saturação ou uso de serviços de produção; para o VSTest, timeout de inatividade de 45 s por caso. Sem testes ativos de exploração.

Gate de referência: ausência de falha confirmada em build limpo ou regressão obrigatória; integridade, autorização e recuperação demonstradas; exposições altas/críticas avaliadas, com ausência de aceites de risco tácitos. A revisão main não substitui a fonte oficial.
