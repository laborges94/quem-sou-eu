namespace QuemSouEu.Web.Models;

/// <summary>
/// Representa um participante da roda com contagem de "Nãos" e status na rodada.
/// </summary>
public sealed class JogadorPartida
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeNaos { get; set; }
    public int DicasUsadas { get; set; }
    public bool Acertou { get; set; }

    public bool DicaLiberada => QuantidadeNaos >= 3 && !Acertou;
}

/// <summary>
/// Resultado de um sorteio de carta com identificação do tema de origem.
/// </summary>
public sealed record CartaSorteada(string Carta, string TemaNome, string TemaIcone);

/// <summary>
/// Estado completo da partida atual mantido em memória e persistido no navegador.
/// </summary>
public sealed class EstadoPartida
{
    public bool EmAndamento { get; set; }
    public TipoModoJogo Modo { get; set; } = TipoModoJogo.Tradicional;
    public string? TemaId { get; set; }
    public string TemaNome { get; set; } = string.Empty;
    public string TemaIcone { get; set; } = "🎭";
    public string? PalavraProibida { get; set; }
    public ModoFimRodada FimRodada { get; set; } = ModoFimRodada.Podio;
    public int TempoRelampagoSegundos { get; set; } = 120;
    public int TempoLimitePerguntaSegundos { get; set; } = 15;
    public List<JogadorPartida> Jogadores { get; set; } = [];
    public List<string> CartasJaSorteadas { get; set; } = [];
}
