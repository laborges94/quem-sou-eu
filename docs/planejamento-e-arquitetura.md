# Planejamento e Arquitetura — Quem Sou Eu?

Documento de arquitetura, escopo de telas e plano de execução para a aplicação web estática de apoio ao jogo **Quem Sou Eu?**.

---

## 1. Objetivo e Premissas

- **Proposta:** Aplicação leve, rápida e *mobile-first* para apoiar partidas presenciais (com tiaras/post-its na testa).
- **Hospedagem:** **GitHub Pages** (100% estática, gratuita e sem servidor backend).
- **Sem Banco de Dados:** Os temas e cartas ficam em um arquivo JSON estático versionado no repositório (`src/QuemSouEu.Web/wwwroot/data/temas.json`). O estado temporário da partida (jogadores na roda e contagem de "Nãos") fica em memória com persistência no `localStorage`.

---

## 2. Stack Técnica e Estrutura do Projeto

- **Framework:** `.NET 10` com **Blazor WebAssembly Standalone** (`Microsoft.NET.Sdk.BlazorWebAssembly`).
  - *Motivo:* Ao contrário de Razor Pages/MVC, o Blazor WASM compila para arquivos estáticos executados diretamente no navegador, sendo totalmente compatível com GitHub Pages.
- **Interface:** HTML5 e CSS3 moderno responsivo (`wwwroot/css/app.css`), focado em uso com uma mão no celular, botões grandes e alto contraste.
- **Serialização e Armazenamento:** `System.Text.Json` para carregar `temas.json` e `IJSRuntime` para persistência leve em `localStorage`.

### Estrutura Implementada

```text
quem-sou-eu/
├── .github/workflows/deploy.yml
├── docs/
│   ├── planejamento-e-arquitetura.md
│   ├── regras.md
│   └── temas-e-cartas.md
├── src/QuemSouEu.Web/
│   ├── Layout/MainLayout.razor
│   ├── Models/
│   │   ├── EstadoPartida.cs
│   │   ├── ModoJogo.cs
│   │   └── TemaJogo.cs
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── NotFound.razor
│   │   ├── NovaPartida.razor
│   │   ├── Partida.razor
│   │   ├── Regras.razor
│   │   ├── Sorteador.razor
│   │   └── Temas.razor
│   ├── Services/
│   │   ├── CatalogoTemasService.cs
│   │   └── PartidaStateService.cs
│   ├── wwwroot/
│   │   ├── css/app.css
│   │   ├── data/temas.json
│   │   └── index.html
│   └── Program.cs
├── QuemSouEu.slnx
└── README.md
```

---

## 3. Modelo de Dados Estático (`wwwroot/data/temas.json`)

Gerado a partir de [temas-e-cartas.md](./temas-e-cartas.md) com **11 temas** e **345 cartas**:

```json
[
  {
    "id": "animais",
    "nome": "Animais",
    "icone": "🐾",
    "dificuldade": "Fácil",
    "palavrasProibidas": ["Patas", "Voar", "Água", "Pelo", "Selva"],
    "cartas": [
      "Cachorro",
      "Gato",
      "Elefante"
    ]
  }
]
```

---

## 4. Telas e Funcionalidades Implementadas

1. **Home (`/`):**
   - Resumo dinâmico (`11 Temas • 345 Cartas • 4 Modos`), destaque para retomar partida em andamento e atalhos para **Nova Partida**, **Sorteador Rápido**, **Explorar Temas** e **Livro de Regras**.
2. **Configurador de Partida (`/nova-partida`):**
   - Seleção ou sorteio de **Modo de Jogo** (*Tradicional*, *Sem Tema*, *Palavra Proibida* ou *Ultra Dinâmico*).
   - Seleção ou sorteio de **Tema** (ou mistura de todos no modo *Sem Tema*).
   - Seleção, sorteio ou edição livre da **Palavra Proibida** (com 5 sugestões do tema).
   - Escolha do **Fim de Rodada** (*Modo Pódio* ou *Morte Súbita*), duração do **Cronômetro Relâmpago** (`1 min`, `2 min`, `3 min`) e lista opcional de jogadores.
3. **Painel de Apoio da Partida (`/partida`):**
   - Cabeçalho com Modo, Tema, Fim de Rodada e destaque para a **Palavra Proibida**.
   - **Gerador discreto de cartas:** sorteia sugestões sem repetir em sequência, com botões para **Ocultar/Mostrar** e **Limpar p/ Passar Celular**.
   - **Contador de "Nãos" por jogador:** `+1 Não`, `-1`, `Zerar`, `Acertou` e alerta visual automático ao atingir **3 "Nãos"** (*Dica Liberada*).
   - **Cronômetros integrados:** timer regressivo do modo *Ultra Dinâmico* e timer rápido de **15 segundos** por pergunta.
4. **Sorteador Rápido (`/sorteador`):**
   - Sorteio avulso de cartas e palavras proibidas por tema ou com todos os temas misturados.
5. **Catálogo de Temas (`/temas`):**
   - Filtro por nível de dificuldade, busca textual, palavras proibidas e lista recolhida por padrão das 345 cartas.
6. **Livro de Regras (`/regras`):**
   - Consulta rápida e escaneável na mesa do conteúdo de [regras.md](./regras.md).

---

## 5. Estratégia de Deploy no GitHub Pages

O workflow em [.github/workflows/deploy.yml](../.github/workflows/deploy.yml) publica `src/QuemSouEu.Web` em modo `Release`:

- Atualiza `<base href="/" />` em `release/wwwroot/index.html` para `<base href="/<nome-do-repo>/" />`.
- Copia `index.html` para `404.html` para suportar atualização direta de página em rotas SPA do Blazor.
- Cria `.nojekyll` para servir a pasta `_framework/` sem bloqueios do Jekyll.

---

## 6. Roadmap / Checklist

- [x] **Etapa 1:** Curadoria dos 11 temas e 345 cartas no total em [temas-e-cartas.md](./temas-e-cartas.md).
- [x] **Etapa 2:** Documentação base do repositório (`README.md`, `docs/regras.md`, `docs/planejamento-e-arquitetura.md`).
- [x] **Etapa 3:** Criação do projeto Blazor WebAssembly (`.NET 10`), modelos, `temas.json` e layout *mobile-first*.
- [x] **Etapa 4:** Implementação das telas (`Home`, `NovaPartida`, `Partida`, `Sorteador`, `Temas` e `Regras`).
- [x] **Etapa 5:** Configuração do GitHub Actions (`.github/workflows/deploy.yml`) e validação de build/publish Release.
