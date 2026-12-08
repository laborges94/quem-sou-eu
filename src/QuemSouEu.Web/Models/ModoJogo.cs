namespace QuemSouEu.Web.Models;

/// <summary>
/// Modos de jogo oficiais suportados pela aplicação.
/// </summary>
public enum TipoModoJogo
{
    Tradicional,
    SemTema,
    PalavraProibida,
    UltraDinamico
}

/// <summary>
/// Condição de encerramento da rodada combinada na mesa.
/// </summary>
public enum ModoFimRodada
{
    Podio,
    MorteSubita
}

/// <summary>
/// Metadados de exibição para cada modo de jogo.
/// </summary>
public sealed record ModoJogoInfo(
    TipoModoJogo Tipo,
    string Nome,
    string Icone,
    string Resumo);

/// <summary>
/// Catálogo estático dos quatro modos oficiais de jogo.
/// </summary>
public static class ModosJogo
{
    public static IReadOnlyList<ModoJogoInfo> Todos { get; } =
    [
        new(
            TipoModoJogo.Tradicional,
            "Tradicional",
            "🎯",
            "Um tema é anunciado para a rodada e os jogadores alternam perguntas de Sim ou Não."),
        new(
            TipoModoJogo.SemTema,
            "Sem Tema",
            "🌀",
            "Nenhuma categoria é revelada: cada pessoa pode ser qualquer coisa das 345 cartas."),
        new(
            TipoModoJogo.PalavraProibida,
            "Palavra Proibida",
            "🚫",
            "Uma palavra tabu ligada ao tema fica vetada na rodada. Quem falar, perde a vez na hora."),
        new(
            TipoModoJogo.UltraDinamico,
            "Ultra Dinâmico",
            "⚡",
            "Cronômetro regressivo por jogador (padrão 2 min): pergunte sem parar contra o relógio!")
    ];

    public static ModoJogoInfo ObterInfo(TipoModoJogo tipo) =>
        Todos.FirstOrDefault(m => m.Tipo == tipo) ?? Todos[0];
}
