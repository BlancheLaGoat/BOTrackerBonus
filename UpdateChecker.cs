using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BO1Tracker;

// ================================================================
//  ALERTE « NOUVELLE VERSION DISPONIBLE »
// ================================================================
//
// À chaque push sur main, GitHub Actions compile l'exe avec la version
// 1.0.<numéro de build> et renomme la Release « latest » en
// « Dernière version — v1.0.<numéro de build> ».
// Au lancement, l'appli lit ce nom (API GitHub publique, sans compte),
// le compare à sa propre version, et affiche un bandeau si c'est plus récent.
// Aucune donnée personnelle n'est envoyée ; toute erreur est ignorée en silence.
// ================================================================

static class UpdateChecker
{
    private const string LatestReleaseApi = "https://api.github.com/repos/BlancheLaGoat/BOTrackerBonus/releases/tags/latest";
    public  const string ReleasePageUrl   = "https://github.com/BlancheLaGoat/BOTrackerBonus/releases/tag/latest";

    private static readonly Regex VersionInName = new(@"v(\d+)\.(\d+)\.(\d+)", RegexOptions.Compiled);

    /// <summary>Extrait « v1.0.42 » d'un nom de Release ; null si aucun numéro.</summary>
    public static Version? ParseVersion(string? releaseName)
    {
        if (string.IsNullOrWhiteSpace(releaseName)) return null;
        var m = VersionInName.Match(releaseName);
        if (!m.Success) return null;
        return new Version(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value));
    }

    /// <summary>Vrai si la version publiée est strictement plus récente (comparaison sur 3 chiffres).</summary>
    public static bool IsNewer(Version remote, Version current)
    {
        var cur = new Version(current.Major, current.Minor, Math.Max(current.Build, 0));
        var rem = new Version(remote.Major, remote.Minor, Math.Max(remote.Build, 0));
        return rem > cur;
    }

    /// <summary>Les compilations locales (Visual Studio) portent la version 1.0.0 : on ne vérifie rien,
    /// pour ne jamais afficher le bandeau pendant le développement.</summary>
    public static bool ShouldCheck(Version? current) => current != null && current.Build > 0;

    /// <summary>Lit la version de la Release « latest ». Ne lève jamais : renvoie null en cas de
    /// problème (pas d'internet, GitHub indisponible, limite d'API, réponse inattendue).</summary>
    public static async Task<Version?> FetchLatestVersionAsync()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("BlackOpsTracker"); // exigé par l'API GitHub
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

            using var resp = await http.GetAsync(LatestReleaseApi).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode) return null;

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync().ConfigureAwait(false));
            return doc.RootElement.TryGetProperty("name", out var name) ? ParseVersion(name.GetString()) : null;
        }
        catch
        {
            return null;
        }
    }
}
