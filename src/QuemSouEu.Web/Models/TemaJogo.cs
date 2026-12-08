namespace QuemSouEu.Web.Models;

/// <summary>
/// Representa um tema do catálogo com nível de dificuldade, palavras proibidas e sugestões de cartas.
/// </summary>
public sealed class TemaJogo
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Icone { get; set; } = "🎭";
    public string Dificuldade { get; set; } = string.Empty;
    public List<string> PalavrasProibidas { get; set; } = [];
    public List<string> Cartas { get; set; } = [];
}
