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

    public bool QuedaAtualAtingiuFim
    {
        get
        {
            if (!Atual.EmAndamento || Atual.PartidaConcluida || Atual.Jogadores.Count == 0)
            {
                return false;
            }

            var acertaram = Atual.Jogadores.Count(j => j.Acertou);
            if (Atual.FimRodada == ModoFimRodada.MorteSubita)
            {
                return acertaram >= 1;
            }

            return Atual.Jogadores.Count == 1
                ? acertaram >= 1
                : acertaram >= Atual.Jogadores.Count - 1;
        }
    }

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
                NormalizarEstadoCarregado();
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
        int totalQuedas,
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
            TotalQuedas = Math.Clamp(totalQuedas > 0 ? totalQuedas : 3, 1, 7),
            QuedaAtual = 1,
            PartidaConcluida = false,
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

        RecalcularColocacoesQueda();
        UltimosJogadores = Atual.Jogadores.Select(j => j.Nome).ToList();
        await SalvarAsync();
    }

    public async Task AdicionarNaoAsync(Guid id)
    {
        if (Atual.PartidaConcluida)
        {
            return;
        }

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
        if (Atual.PartidaConcluida)
        {
            return;
        }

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
        if (Atual.PartidaConcluida)
        {
            return;
        }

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
        if (Atual.PartidaConcluida)
        {
            return;
        }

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
        if (Atual.PartidaConcluida)
        {
            return;
        }

        var jogador = BuscarJogador(id);
        if (jogador is null)
        {
            return;
        }

        if (!jogador.Acertou)
        {
            if (QuedaAtualAtingiuFim)
            {
                return;
            }

            jogador.Acertou = true;
            var maiorColocacao = Atual.Jogadores
                .Where(j => j.ColocacaoQueda.HasValue)
                .Select(j => j.ColocacaoQueda!.Value)
                .DefaultIfEmpty(0)
                .Max();
            jogador.ColocacaoQueda = maiorColocacao + 1;
        }
        else
        {
            jogador.Acertou = false;
            jogador.ColocacaoQueda = null;
            RecalcularColocacoesQueda();
        }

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

    public async Task AvancarOuConcluirQuedaAsync(TemaJogo? proximoTema = null, string? proximaPalavraProibida = null)
    {
        if (!Atual.EmAndamento || Atual.PartidaConcluida)
        {
            return;
        }

        foreach (var jogador in Atual.Jogadores)
        {
            jogador.PontosAcumulados += jogador.ObterPontosQuedaAtual(Atual.FimRodada);
            if (jogador.Acertou && jogador.ColocacaoQueda == 1)
            {
                jogador.VitoriasAcumuladas++;
            }

            jogador.QuantidadeNaos = 0;
            jogador.DicasUsadas = 0;
            jogador.Acertou = false;
            jogador.ColocacaoQueda = null;
        }

        if (Atual.QuedaAtual >= Atual.TotalQuedas)
        {
            Atual.PartidaConcluida = true;
        }
        else
        {
            Atual.QuedaAtual++;

            if (Atual.Modo != TipoModoJogo.SemTema && proximoTema is not null)
            {
                Atual.TemaId = proximoTema.Id;
                Atual.TemaNome = proximoTema.Nome;
                Atual.TemaIcone = proximoTema.Icone;
            }

            if (Atual.Modo == TipoModoJogo.PalavraProibida && !string.IsNullOrWhiteSpace(proximaPalavraProibida))
            {
                Atual.PalavraProibida = proximaPalavraProibida.Trim();
            }
        }

        await SalvarAsync();
    }

    public async Task ZerarQuedaAtualAsync()
    {
        if (!Atual.EmAndamento || Atual.PartidaConcluida)
        {
            return;
        }

        foreach (var jogador in Atual.Jogadores)
        {
            jogador.QuantidadeNaos = 0;
            jogador.DicasUsadas = 0;
            jogador.Acertou = false;
            jogador.ColocacaoQueda = null;
        }

        await SalvarAsync();
    }

    public async Task ZerarPartidaAsync()
    {
        if (!Atual.EmAndamento)
        {
            return;
        }

        Atual.QuedaAtual = 1;
        Atual.PartidaConcluida = false;
        Atual.CartasJaSorteadas.Clear();

        foreach (var jogador in Atual.Jogadores)
        {
            jogador.PontosAcumulados = 0;
            jogador.VitoriasAcumuladas = 0;
            jogador.QuantidadeNaos = 0;
            jogador.DicasUsadas = 0;
            jogador.Acertou = false;
            jogador.ColocacaoQueda = null;
        }

        await SalvarAsync();
    }

    public async Task EncerrarPartidaAsync()
    {
        Atual = new EstadoPartida();
        await SalvarAsync();
    }

    private void NormalizarEstadoCarregado()
    {
        Atual.TotalQuedas = Math.Clamp(Atual.TotalQuedas <= 0 ? 1 : Atual.TotalQuedas, 1, 7);
        Atual.QuedaAtual = Math.Clamp(Atual.QuedaAtual <= 0 ? 1 : Atual.QuedaAtual, 1, Atual.TotalQuedas);

        if (Atual.TempoRelampagoSegundos <= 0)
        {
            Atual.TempoRelampagoSegundos = 120;
        }

        if (Atual.TempoLimitePerguntaSegundos <= 0)
        {
            Atual.TempoLimitePerguntaSegundos = 15;
        }

        var ordem = 1;
        foreach (var jogador in Atual.Jogadores.Where(j => j.Acertou && j.ColocacaoQueda is null))
        {
            while (Atual.Jogadores.Any(j => j.ColocacaoQueda == ordem))
            {
                ordem++;
            }

            jogador.ColocacaoQueda = ordem++;
        }
    }

    private void RecalcularColocacoesQueda()
    {
        var acertadores = Atual.Jogadores
            .Where(j => j.Acertou)
            .OrderBy(j => j.ColocacaoQueda ?? int.MaxValue)
            .ToList();

        for (var i = 0; i < acertadores.Count; i++)
        {
            acertadores[i].ColocacaoQueda = i + 1;
        }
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
