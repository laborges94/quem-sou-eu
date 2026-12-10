using System.Reflection;

namespace QuemSouEu.Web.Models;

/// <summary>
/// Expõe a versão semântica e o hash curto de revisão embutidos no assembly durante o build/publish.
/// </summary>
public static class AppVersionInfo
{
    public static string Versao { get; }
    public static string? RevisaoCurta { get; }
    public static string RotuloExibicao => $"v{Versao}";
    public static string RotuloCompleto =>
        string.IsNullOrWhiteSpace(RevisaoCurta) ? $"v{Versao}" : $"v{Versao} ({RevisaoCurta})";

    static AppVersionInfo()
    {
        var assembly = typeof(AppVersionInfo).Assembly;
        var info = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        if (!string.IsNullOrWhiteSpace(info))
        {
            var partes = info.Split('+', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            Versao = partes.Length > 0 ? partes[0] : "1.0.0";
            if (partes.Length > 1 && !string.IsNullOrWhiteSpace(partes[1]))
            {
                RevisaoCurta = partes[1].Length > 7 ? partes[1][..7] : partes[1];
            }
        }
        else
        {
            Versao = assembly.GetName().Version?.ToString(3) ?? "1.0.0";
        }
    }
}
