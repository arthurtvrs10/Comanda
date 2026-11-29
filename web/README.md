# VComanda Web — Sprint 1

O gestor prepara a instalação em **Administração**. A API usa sessões HTTP e verifica os perfis no servidor. O catálogo guarda categoria, nome, preço em centavos, unidade UN/KG e situação. A primeira instalação de piloto começa vazia. O atendimento completo com itens desse catálogo é a próxima sprint.

## Executar o piloto local

Em web/.env, defina POSTGRES_PASSWORD com uma senha própria. O arquivo é ignorado pelo Git. Em web, execute:

```powershell
docker compose up -d --build --wait
docker compose ps
```

Abra http://localhost:3100 e faça o primeiro acesso no computador da instalação antes de disponibilizar o sistema à equipe. O Compose publica apenas em loopback. O volume do projeto vcomanda-piloto é separado da demonstração vcomanda-web anterior. Para parar preservando os registros, use docker compose down.

## Reproduzir o aceite

1. No primeiro acesso, registre um login de 2 a 60 caracteres (letras sem acento, números, ponto, hífen ou sublinhado) e uma senha de pelo menos oito caracteres.
2. Em Administração, crie um garçom e um caixa. Cadastre Almoço na categoria Refeições, unidade KG e preço 40,00.
3. Edite o preço e marque o produto inativo. Ele segue na lista administrativa e sai da consulta de produtos disponíveis.
4. Use Sair e entre com cada perfil. O teste PilotoTest repete os acessos, tenta editar o preço diretamente pela API como garçom e exige HTTP 403.
5. Para testar no backend com Java 21 e Maven, execute mvn test em web/backend. Os testes usam H2 isolado. Para iniciar fora do Docker, execute mvn spring-boot:run e, em web/frontend, npm ci seguido de npm run dev.

## Demonstração isolada

Para usar Ana e Bia localmente, configure SPRING_PROFILES_ACTIVE=demo somente no terminal de demonstração. Com H2, o perfil usa data/vcomanda-demo e o piloto usa data/vcomanda-piloto. Com PostgreSQL, forneça uma URL exclusiva de demonstração. O perfil nunca deve apontar à base do restaurante.

## Limites do incremento

O protótipo anterior tinha carga automática de Ana e Bia, café fixo, fechamento por Pix e acesso anônimo. Nesta sprint foram implementados preparação da loja, perfis, catálogo e separação de ambientes. Abertura de contas reutilizáveis, lançamento livre por produto, auditoria das correções, recebimentos mistos e homologação de caixa entram nos incrementos seguintes. Aceite em navegador e turno de campo exigem registro próprio.
