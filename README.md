# Quem Sou Eu? — App de Apoio

Aplicação web leve, instalável (PWA) e *mobile-first* para apoiar partidas presenciais do jogo **Quem Sou Eu?** (jogado com tiaras ou post-its na testa).

## Funcionalidades

- **4 Modos de Jogo:** *Tradicional*, *Sem Tema*, *Palavra Proibida* e *Ultra Dinâmico (Relâmpago)*.
- **11 Temas e 345 Cartas:** Sugestões prontas com nível de dificuldade e palavras proibidas sugeridas.
- **Disputa por Quedas e Ranking:** Partidas configuráveis de **1 a 7 quedas**, pontuação acumulada (*Modo Pódio: 3, 2 e 1 pt* ou *Morte Súbita: 1 pt*), troca ou sorteio de tema entre quedas e definição automática do campeão.
- **Painel de Partida:** Sorteador discreto de cartas (com opção de ocultar/limpar ao passar o celular), contador de "Nãos" por jogador com alerta automático ao atingir **3 "Nãos"** (liberando 1 dica), cronômetro Relâmpago ajustável e timer por pergunta (padrão de 15s, ajustável na partida).
- **PWA e Uso Offline:** Instalação no celular (Android e iOS) pelo ícone discreto no cabeçalho, cache offline via Service Worker e aviso discreto quando há nova versão publicada.
- **Persistência Local:** Estado da partida e últimos jogadores salvos no `localStorage` do navegador, sem necessidade de banco de dados.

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

## Controle de Versão

- A versão semântica fica centralizada na propriedade `<Version>` em [QuemSouEu.Web.csproj](./src/QuemSouEu.Web/QuemSouEu.Web.csproj) e é exibida discretamente no rodapé da tela inicial (ao tocar ou clicar, mostra também o hash curto do commit).
- O workflow [deploy.yml](./.github/workflows/deploy.yml) injeta `-p:SourceRevisionId=${{ github.sha }}` durante o `dotnet publish` e regenera o manifesto de cache do Service Worker automaticamente.
- Ao publicar uma nova entrega relevante, atualize `<Version>` em [QuemSouEu.Web.csproj](./src/QuemSouEu.Web/QuemSouEu.Web.csproj) antes do push na branch `main`.

## Publicação no GitHub Pages

O repositório inclui o workflow [deploy.yml](./.github/workflows/deploy.yml) que publica automaticamente a cada push na branch `main`:

1. No repositório do GitHub, acesse **Settings → Pages**.
2. Em **Build and deployment → Source**, selecione **GitHub Actions**.
3. Faça push na branch `main` (ou execute o workflow manualmente na aba **Actions**).

## Documentação do Repositório

- [Temas e Cartas](./docs/temas-e-cartas.md) — 11 temas com 345 sugestões de cartas no total e palavras proibidas sugeridas.
- [Livro de Regras](./docs/regras.md) — Regras, fluxo dos turnos, quedas e ranking, regra dos 3 "Nãos" e modos de jogo.
- [Planejamento e Arquitetura](./docs/planejamento-e-arquitetura.md) — Stack, estrutura do projeto, modelo de dados e estratégia de deploy.
