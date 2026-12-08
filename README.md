# Quem Sou Eu? — App de Apoio

Aplicação web leve e *mobile-first* para apoiar partidas presenciais do jogo **Quem Sou Eu?** (jogado com tiaras ou post-its na testa).

## Funcionalidades

- **4 Modos de Jogo:** *Tradicional*, *Sem Tema*, *Palavra Proibida* e *Ultra Dinâmico (Relâmpago)*.
- **11 Temas e 345 Cartas:** Sugestões prontas com nível de dificuldade e palavras proibidas sugeridas.
- **Painel de Partida:** Sorteador discreto de cartas (com opção de ocultar/limpar ao passar o celular), contador de "Nãos" por jogador com alerta automático ao atingir **3 "Nãos"** (liberando 1 dica), cronômetro Relâmpago (2 min) e timer rápido de 15s por pergunta.
- **Persistência Local:** Estado da rodada e últimos jogadores salvos no `localStorage` do navegador, sem necessidade de banco de dados.

## Stack

- **.NET 10** — **Blazor WebAssembly Standalone** (`src/QuemSouEu.Web`)
- Dados estáticos em JSON (`src/QuemSouEu.Web/wwwroot/data/temas.json`)
- Hospedagem estática no **GitHub Pages** via GitHub Actions

## Como Rodar Localmente

Pré-requisito: **.NET 10 SDK**.

```powershell
dotnet run --project src/QuemSouEu.Web
```

Depois, abra no navegador o endereço exibido no terminal (por exemplo, `https://localhost:5001` ou `http://localhost:5000`).

## Publicação no GitHub Pages

O repositório inclui o workflow [deploy.yml](./.github/workflows/deploy.yml) que publica automaticamente a cada push na branch `main`:

1. No repositório do GitHub, acesse **Settings → Pages**.
2. Em **Build and deployment → Source**, selecione **GitHub Actions**.
3. Faça push na branch `main` (ou execute o workflow manualmente na aba **Actions**).

## Documentação do Repositório

- [Temas e Cartas](./docs/temas-e-cartas.md) — 11 temas com 345 sugestões de cartas no total e palavras proibidas sugeridas.
- [Livro de Regras](./docs/regras.md) — Regras oficiais, fluxo dos turnos, regra dos 3 "Nãos" e modos de jogo.
- [Planejamento e Arquitetura](./docs/planejamento-e-arquitetura.md) — Stack, estrutura do projeto, modelo de dados e estratégia de deploy.
