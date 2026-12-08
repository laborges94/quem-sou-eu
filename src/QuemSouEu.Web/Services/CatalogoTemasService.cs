using System.Net.Http.Json;
using QuemSouEu.Web.Models;

namespace QuemSouEu.Web.Services;

/// <summary>
/// Carrega o catálogo estático de temas/cartas e realiza sorteios sem repetição imediata.
/// </summary>
public sealed class CatalogoTemasService(HttpClient httpClient)
{
    private IReadOnlyList<TemaJogo>? _cache;

    public async Task<IReadOnlyList<TemaJogo>> ObterTemasAsync()
    {
        if (_cache is not null)
        {
            return _cache;
        }

        // Caminho relativo para funcionar tanto na raiz local quanto em subcaminho do GitHub Pages.
        var temas = await httpClient.GetFromJsonAsync<List<TemaJogo>>("data/temas.json");
        _cache = temas ?? [];
        return _cache;
    }

    public async Task<TemaJogo?> ObterTemaPorIdAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        var temas = await ObterTemasAsync();
        return temas.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));
    }

    public TemaJogo? SortearTema(IReadOnlyList<TemaJogo> temas, string? ignorarId = null)
    {
        if (temas.Count == 0)
        {
            return null;
        }

        var candidatos = temas
            .Where(t => !string.Equals(t.Id, ignorarId, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (candidatos.Count == 0)
        {
            candidatos = [.. temas];
        }

        return candidatos[Random.Shared.Next(candidatos.Count)];
    }

    public CartaSorteada? SortearCarta(
        IReadOnlyList<TemaJogo> temas,
        string? temaId,
        ICollection<string>? jaSorteadas = null)
    {
        var escopo = string.IsNullOrWhiteSpace(temaId)
            ? temas.ToList()
            : temas.Where(t => string.Equals(t.Id, temaId, StringComparison.OrdinalIgnoreCase)).ToList();

        var todasOpcoes = escopo
            .SelectMany(t => t.Cartas.Select(c => new CartaSorteada(c, t.Nome, t.Icone)))
            .ToList();

        if (todasOpcoes.Count == 0)
        {
            return null;
        }

        var disponiveis = jaSorteadas is { Count: > 0 }
            ? todasOpcoes.Where(o => !jaSorteadas.Contains(o.Carta)).ToList()
            : todasOpcoes;

        if (disponiveis.Count == 0)
        {
            // Esgotou o escopo atual: limpa apenas as cartas desse escopo para reiniciar o baralho.
            if (jaSorteadas is not null)
            {
                foreach (var item in todasOpcoes)
                {
                    jaSorteadas.Remove(item.Carta);
                }
            }

            disponiveis = todasOpcoes;
        }

        return disponiveis[Random.Shared.Next(disponiveis.Count)];
    }

    public string? SortearPalavraProibida(
        IReadOnlyList<TemaJogo> temas,
        string? temaId,
        string? atual = null)
    {
        var palavras = string.IsNullOrWhiteSpace(temaId)
            ? temas.SelectMany(t => t.PalavrasProibidas).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            : temas.FirstOrDefault(t => string.Equals(t.Id, temaId, StringComparison.OrdinalIgnoreCase))?.PalavrasProibidas ?? [];

        if (palavras.Count == 0)
        {
            return null;
        }

        var candidatas = palavras
            .Where(p => !string.Equals(p, atual, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (candidatas.Count == 0)
        {
            candidatas = [.. palavras];
        }

        return candidatas[Random.Shared.Next(candidatas.Count)];
    }
}
