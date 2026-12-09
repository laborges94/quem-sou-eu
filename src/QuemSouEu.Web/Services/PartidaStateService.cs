using System.Text.Json;
using Microsoft.JSInterop;
using QuemSouEu.Web.Models;

namespace QuemSouEu.Web.Services;

/// <summary>
/// Gerencia o estado da partida atual e persiste os dados no localStorage do navegador.
/// </summary>
public sealed class PartidaStateService(IJSRuntime jsRuntime)
{
    private const string ChavePartida = "quem-sou-eu:partida-v1";
    private const string ChaveJogadores = "quem-sou-eu:jogadores-v1";
    private bool _inicializado;

    public EstadoPartida Atual { get; private set; } = new();
    public List<string> UltimosJogadores { get; private set; } = [];

    public event Action? OnChange;

    public async Task InicializarAsync()
    {
        if (_inicializado)
        {
            return;
        }

        _inicializado = true;

        try
        {
            var jsonPartida = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", ChavePartida);
            if (!string.IsNullOrWhiteSpace(jsonPartida))
            {
                Atual = JsonSerializer.Deserialize<EstadoPartida>(jsonPartida) ?? new EstadoPartida();
            }

            var jsonJogadores = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", ChaveJogadores);
            if (!string.IsNullOrWhiteSpace(jsonJogadores))
            {
                UltimosJogadores = JsonSerializer.Deserialize<List<string>>(jsonJogadores) ?? [];
            }
        }
        catch
        {
            // Ignora falhas de storage privado/desabilitado mantendo estado em memória.
        }
    }

    public async Task IniciarNovaPartidaAsync(
        TipoModoJogo modo,
        TemaJogo? tema,
        string? palavraProibida,
        ModoFimRodada fimRodada,
        int tempoRelampagoSegundos,
        int tempoLimitePerguntaSegundos,
        IEnumerable<string> nomesJogadores)
    {
        var nomesLimpos = nomesJogadores
            .Select(n => n.Trim())
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        UltimosJogadores = nomesLimpos;

        Atual = new EstadoPartida
        {
            EmAndamento = true,
            Modo = modo,
            TemaId = modo == TipoModoJogo.SemTema ? null : tema?.Id,
            TemaNome = modo == TipoModoJogo.SemTema ? "Todos os Temas Misturados" : (tema?.Nome ?? "Tema Livre"),
            TemaIcone = modo == TipoModoJogo.SemTema ? "🌀" : (tema?.Icone ?? "🎭"),
            PalavraProibida = modo == TipoModoJogo.PalavraProibida ? palavraProibida?.Trim() : null,
            FimRodada = fimRodada,
            TempoRelampagoSegundos = Math.Clamp(tempoRelampagoSegundos > 0 ? tempoRelampagoSegundos : 120, 15, 600),
            TempoLimitePerguntaSegundos = Math.Clamp(tempoLimitePerguntaSegundos > 0 ? tempoLimitePerguntaSegundos : 15, 5, 120),
            Jogadores = nomesLimpos.Select(n => new JogadorPartida { Nome = n }).ToList(),
            CartasJaSorteadas = []
        };

        await SalvarAsync();
    }

    public async Task AdicionarJogadorAsync(string nome)
    {
        var limpo = nome.Trim();
        if (string.IsNullOrWhiteSpace(limpo) ||
            Atual.Jogadores.Any(j => string.Equals(j.Nome, limpo, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        Atual.Jogadores.Add(new JogadorPartida { Nome = limpo });
        UltimosJogadores = Atual.Jogadores.Select(j => j.Nome).ToList();
        await SalvarAsync();
    }

    public async Task RemoverJogadorAsync(Guid id)
    {
        var removido = Atual.Jogadores.RemoveAll(j => j.Id == id) > 0;
        if (!removido)
        {
            return;
        }

        UltimosJogadores = Atual.Jogadores.Select(j => j.Nome).ToList();
        await SalvarAsync();
    }

    public async Task AdicionarNaoAsync(Guid id)
    {
        var jogador = BuscarJogador(id);
        if (jogador is null || jogador.Acertou)
        {
            return;
        }

        jogador.QuantidadeNaos++;
        await SalvarAsync();
    }

    public async Task RemoverNaoAsync(Guid id)
    {
        var jogador = BuscarJogador(id);
        if (jogador is null || jogador.QuantidadeNaos <= 0)
        {
            return;
        }

        jogador.QuantidadeNaos--;
        await SalvarAsync();
    }

    public async Task ZerarNaosJogadorAsync(Guid id)
    {
        var jogador = BuscarJogador(id);
        if (jogador is null || jogador.QuantidadeNaos == 0)
        {
            return;
        }

        jogador.QuantidadeNaos = 0;
        await SalvarAsync();
    }

    public async Task ConsumirDicaAsync(Guid id)
    {
        var jogador = BuscarJogador(id);
        if (jogador is null || !jogador.DicaLiberada)
        {
            return;
        }

        jogador.DicasUsadas++;
        jogador.QuantidadeNaos = 0;
        await SalvarAsync();
    }

    public async Task AlternarAcertouAsync(Guid id)
    {
        var jogador = BuscarJogador(id);
        if (jogador is null)
        {
            return;
        }

        jogador.Acertou = !jogador.Acertou;
        await SalvarAsync();
    }

    public async Task AtualizarTempoRelampagoAsync(int segundos)
    {
        Atual.TempoRelampagoSegundos = Math.Clamp(segundos, 15, 600);
        await SalvarAsync();
    }

    public async Task AtualizarTempoLimitePerguntaAsync(int segundos)
    {
        Atual.TempoLimitePerguntaSegundos = Math.Clamp(segundos, 5, 120);
        await SalvarAsync();
    }

    public async Task AtualizarPalavraProibidaAsync(string? novaPalavra)
    {
        if (Atual.Modo != TipoModoJogo.PalavraProibida)
        {
            return;
        }

        Atual.PalavraProibida = novaPalavra?.Trim();
        await SalvarAsync();
    }

    public async Task RegistrarCartaSorteadaAsync(string carta)
    {
        if (string.IsNullOrWhiteSpace(carta))
        {
            return;
        }

        if (!Atual.CartasJaSorteadas.Contains(carta, StringComparer.OrdinalIgnoreCase))
        {
            Atual.CartasJaSorteadas.Add(carta);
            await SalvarAsync();
        }
    }

    public async Task ReiniciarPlacarRodadaAsync()
    {
        foreach (var jogador in Atual.Jogadores)
        {
            jogador.QuantidadeNaos = 0;
            jogador.DicasUsadas = 0;
            jogador.Acertou = false;
        }

        Atual.CartasJaSorteadas.Clear();
        await SalvarAsync();
    }

    public async Task EncerrarPartidaAsync()
    {
        Atual = new EstadoPartida();
        await SalvarAsync();
    }

    private JogadorPartida? BuscarJogador(Guid id) =>
        Atual.Jogadores.FirstOrDefault(j => j.Id == id);

    private async Task SalvarAsync()
    {
        try
        {
            var jsonPartida = JsonSerializer.Serialize(Atual);
            var jsonJogadores = JsonSerializer.Serialize(UltimosJogadores);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", ChavePartida, jsonPartida);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", ChaveJogadores, jsonJogadores);
        }
        catch
        {
            // Ignora falhas de localStorage sem interromper o jogo.
        }

        OnChange?.Invoke();
    }
}
