using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Threading;

namespace BO1Tracker;

// ================================================================
//  LOCALISATION FR / EN À L'EXÉCUTION
// ================================================================
//  Le code source reste écrit en français. Quand la langue est l'anglais :
//   - Loc.T(texte)       traduit un texte (exact, motif à variables, ou fragment) ;
//   - Loc.Apply(fenêtre) parcourt l'interface et traduit chaque texte affiché
//                        (TextBlock, boutons, infobulles, en-têtes) en mémorisant
//                        l'original pour pouvoir revenir au français ;
//   - un petit timer ré-applique la traduction pour les textes que le code
//     réécrit en français (statuts, historiques, cartes de l'overlay...).
//  Les noms de maps / bonus / emplacements ne sont JAMAIS traduits (absents du tableau).
public static class Loc
{
    private static readonly string LangPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BlackOpsTracker", "lang.txt");

    public static bool IsEnglish { get; private set; }

    /// <summary>Déclenché après un changement de langue.</summary>
    public static event Action? Changed;

    // ---------------------------------------------------------------- Table FR -> EN
    // Kind : "x" = texte d'interface (correspondance exacte uniquement)
    //        "c" = texte issu du code (exact + motif + fragment, aussi utilisé pour le rapport)
    private static readonly (string Kind, string Fr, string En)[] Table =
    {
        ("x", "📄 ENREGISTRER", "📄 SAVE REPORT"),
        ("x", "ENREGISTRER", "SAVE"),
        ("x", "🗑 TOUT EFFACER", "🗑 CLEAR ALL"),
        ("x", "CHOIX DE LA MAP", "SELECT MAP"),
        ("x", "Première manche :", "First round:"),
        ("x", "EFFACER", "CLEAR"),
        ("x", "Prochaine manche :", "Next round:"),
        ("x", "📺  OVERLAY OBS", "📺  OBS OVERLAY"),
        ("x", "Ouvre une fenêtre transparente à capturer dans OBS (Window Capture)", "Opens a transparent window to capture in OBS (Window Capture)"),
        ("x", "TRACKER CYCLE DE BOÎTE", "BOX CYCLE TRACKER"),
        ("x", "CLIQUE SUR LES EMPLACEMENTS AU FUR ET À MESURE QUE LA BOÎTE SE DÉPLACE", "CLICK THE LOCATIONS AS THE BOX MOVES"),
        ("x", "REINITIALISER LE CYCLE BOÎTE", "RESET BOX CYCLE"),
        ("x", "EFFACER L'HISTORIQUE BOÎTE", "CLEAR BOX HISTORY"),
        ("x", "HISTORIQUE DES CYCLES BOÎTE", "BOX CYCLE HISTORY"),
        ("x", "TRACKER CYCLE DE BONUS", "BONUS CYCLE TRACKER"),
        ("x", "Ouvre l'overlay OBS en mode Bonus BO1", "Opens the OBS overlay in BO1 Bonus mode"),
        ("x", "ACTIVER / DESACTIVER DES BONUS", "ENABLE / DISABLE BONUSES"),
        ("x", "CLIQUE SUR LES BONUS AU FUR ET À MESURE QU'ILS TOMBENT", "CLICK THE BONUSES AS THEY DROP"),
        ("x", "REINITIALISER LE CYCLE BONUS", "RESET BONUS CYCLE"),
        ("x", "EFFACER L'HISTORIQUE BONUS", "CLEAR BONUS HISTORY"),
        ("x", "HISTORIQUE DES CYCLES BONUS", "BONUS CYCLE HISTORY"),
        ("x", "CHOIX DE LA MAP — BLACK OPS 2", "SELECT MAP — BLACK OPS 2"),
        ("x", "HISTORIQUE PANZER", "PANZER HISTORY"),
        ("x", "BONUS DES TANKS", "TANK BONUSES"),
        ("x", "GÉNÉRATEURS", "GENERATORS"),
        ("x", "Ouvre l'overlay OBS en mode Bonus BO2", "Opens the OBS overlay in BO2 Bonus mode"),
        ("x", "🌐 MULTIJOUEUR (Radmin VPN / Hamachi)", "🌐 MULTIPLAYER (Radmin VPN / Hamachi)"),
        ("x", "⚫  Hors ligne — choisissez un mode ci-dessous", "⚫  Offline — choose a mode below"),
        ("x", "TON PSEUDO  ", "YOUR NAME  "),
        ("x", "JOUEURS CONNECTÉS", "CONNECTED PLAYERS"),
        ("x", "MOI = HÔTE", "ME = HOST"),
        ("x", "HÉBERGER", "HOST"),
        ("x", "REJOINDRE UN HÔTE", "JOIN A HOST"),
        ("x", "REJOINDRE", "JOIN"),
        ("x", "❌ DÉCONNECTER", "❌ DISCONNECT"),
        ("x", "INTÉGRATION TWITCH / NIGHTBOT", "TWITCH / NIGHTBOT INTEGRATION"),
        ("x", "Met automatiquement à jour la commande Nightbot avec la liste des manches spéciales à chaque clic ENREGISTRER / +4 / +5.", "Automatically updates the Nightbot command with the special rounds list each time you click SAVE / +4 / +5."),
        ("x", "SE CONNECTER À TWITCH", "CONNECT TO TWITCH"),
        ("x", "DÉCONNECTER", "DISCONNECT"),
        ("x", "Non connecté.", "Not connected."),
        ("x", "RÉGLAGES", "SETTINGS"),
        ("x", "Commande envoyée (met à jour Nightbot via !editcom) :", "Command sent (updates Nightbot via !editcom):"),
        ("x", "Envoyer automatiquement dans le chat au clic ENREGISTRER / +4 / +5", "Automatically send to chat when clicking SAVE / +4 / +5"),
        ("x", "RÉPONSE DIRECTE (alternative à Nightbot, à ne pas cumuler)", "DIRECT REPLY (alternative to Nightbot, don't use both)"),
        ("x", "Commande à écouter dans le chat :", "Command to listen for in chat:"),
        ("x", "Répondre automatiquement quand un spectateur tape cette commande dans le chat", "Reply automatically when a viewer types this command in chat"),
        ("x", "Estime le temps restant avant un 'reset' de partie à très haute manche (débordement du compteur interne du jeu).", "Estimates the time left before a game 'reset' at very high rounds (the game's internal counter overflowing)."),
        ("x", "⚠ Ce tracker lit deux valeurs en mémoire de BlackOps.exe (jamais d'écriture, aucune modification du jeu). ", "⚠ This tracker reads two values from BlackOps.exe memory (never writes, no game modification). "),
        ("x", "Il reste éteint par défaut : active-le uniquement quand tu en as besoin, et désactive-le après pour éviter toute interaction inutile avec le jeu.", "It is off by default: only enable it when you need it, and disable it afterwards to avoid any unnecessary interaction with the game."),
        ("x", "ACTIVER LE TRACKER", "ENABLE TRACKER"),
        ("x", "En attente de BlackOps.exe ou de Plutonium...", "Waiting for BlackOps.exe or Plutonium..."),
        ("x", "Level time (ticks) :", "Level time (ticks):"),
        ("x", "Entités sur la map :", "Entities on map:"),
        ("x", "Snapshot (dernière minute) :", "Snapshot (last minute):"),
        ("x", "Temps de session :", "Session time:"),
        ("x", "Temps avant reset (est.) :", "Time before reset (est.):"),
        ("x", "ZOMBIES PAR MANCHE", "ZOMBIES PER ROUND"),
        ("x", "Nombre de zombies à tuer à la manche en cours, selon le nombre de joueurs. S'affiche aussi dans l'overlay OBS, en dessous des manches spéciales, et est modifiable directement depuis l'overlay.", "Zombies to kill and hordes for the current round, depending on the player count. The round and hordes are also shown in the OBS overlay, below the special rounds, and the round can be edited directly from the overlay."),
        ("x", "NOMBRE DE JOUEURS", "NUMBER OF PLAYERS"),
        ("x", "1 JOUEUR", "1 PLAYER"),
        ("x", "2 JOUEURS", "2 PLAYERS"),
        ("x", "3 JOUEURS", "3 PLAYERS"),
        ("x", "4 JOUEURS", "4 PLAYERS"),
        ("x", "MANCHE", "ROUND"),
        ("x", "ALLER À", "GO TO"),
        ("x", "RÉINITIALISER", "RESET"),
        ("x", "ZOMBIES À TUER", "ZOMBIES TO KILL"),
        ("x", "BOÎTE", "BOX"),
        ("x", "MANCHES", "ROUNDS"),
        ("x", "Afficher/masquer les manches spéciales dans l'overlay", "Show/hide special rounds in the overlay"),
        ("x", "Afficher/masquer les hordes dans l'overlay", "Show/hide hordes in the overlay"),
        ("x", "Activer/désactiver Carpenter, Fire Sale, Death Machine, etc. directement depuis l'overlay", "Enable/disable Carpenter, Fire Sale, Death Machine, etc. directly from the overlay"),
        ("x", "Bascule entre fond totalement transparent (pour OBS Window Capture) et fond plein (pour utiliser la fenêtre normalement, sans OBS)", "Switches between a fully transparent background (for OBS Window Capture) and a solid background (to use the window normally, without OBS)"),
        ("x", "TAILLE 100%", "SIZE 100%"),
        ("x", "Réduit la taille de tout l'overlay (cases, images, texte) sans changer la disposition", "Shrinks the whole overlay (cards, images, text) without changing the layout"),
        ("x", "FOND", "BACK"),
        ("x", "Réduire/afficher les boutons (ne garde que les bonus à l'écran)", "Collapse/show the buttons (keeps only the bonuses on screen)"),
        ("x", "MANCHES ✕", "ROUNDS ✕"),
        ("x", "Sélectionne une map dans le tracker...", "Select a map in the tracker..."),
        ("x", "En attente du premier bonus...", "Waiting for the first bonus..."),
        ("x", "En attente du premier emplacement...", "Waiting for the first location..."),
        ("x", "Sélectionne une map avec boîte dans le tracker...", "Select a map with a mystery box in the tracker..."),
        ("c", "Erreur abonnement chat : session Twitch indisponible (reconnexion nécessaire ?).", "Error subscribing to chat: Twitch session unavailable (reconnection needed?)."),
        ("c", "Erreur abonnement chat : {err}", "Error subscribing to chat: {err}"),
        ("c", "Client ID invalide ou refusé par Twitch (", "Invalid Client ID or refused by Twitch ("),
        ("c", "Réponse Twitch invalide.", "Invalid Twitch response."),
        ("c", "Réponse token invalide.", "Invalid token response."),
        ("c", "Impossible de récupérer le compte Twitch.", "Unable to retrieve the Twitch account."),
        ("c", "Connexion refusée ou expirée. Réessaie.", "Connection refused or expired. Try again."),
        ("c", "Délai d'attente dépassé. Réessaie.", "Timed out. Try again."),
        ("c", "Connexion annulée.", "Connection cancelled."),
        ("c", "Ta session Twitch a expiré, reconnecte-toi à Twitch.", "Your Twitch session has expired, please reconnect to Twitch."),
        ("c", "Twitch indisponible pour le moment (", "Twitch is currently unavailable ("),
        ("c", "), nouvel essai au prochain envoi.", "), will retry on the next send."),
        ("c", "Réponse refresh invalide.", "Invalid refresh response."),
        ("c", "Impossible de joindre Twitch (", "Unable to reach Twitch ("),
        ("c", "Connecté à Twitch — écoute du chat active.", "Connected to Twitch — chat listening active."),
        ("c", "Connexion chat perdue ({ex.Message}), reconnexion…", "Chat connection lost ({ex.Message}), reconnecting…"),
        ("c", "Non connecté à Twitch.", "Not connected to Twitch."),
        ("c", "Envoyé : \"{message}\"", "Sent: \"{message}\""),
        ("c", "Échec envoi : {error}", "Send failed: {error}"),
        ("c", "Reconnexion Twitch nécessaire.", "Twitch reconnection required."),
        ("c", "Le Client ID Twitch n'a pas été configuré dans le code de l'app.\n", "The Twitch Client ID has not been configured in the app code.\n"),
        ("c", "(Constante TwitchClientId dans MainWindow.xaml.cs)", "(TwitchClientId constant in MainWindow.xaml.cs)"),
        ("c", "Configuration manquante", "Missing configuration"),
        ("c", "Connexion en cours…", "Connecting…"),
        ("c", "Va sur {verificationUri} et entre le code : {userCode}", "Go to {verificationUri} and enter the code: {userCode}"),
        ("c", "Connecté en tant que {result.Login}", "Connected as {result.Login}"),
        ("c", "Nouvelle version disponible ({v})", "New version available ({v})"),
        ("x", "TÉLÉCHARGER", "DOWNLOAD"),
        ("x", "Masquer", "Hide"),
        ("c", "Échec de connexion.", "Connection failed."),
        ("c", "Déconnecté.", "Disconnected."),
        ("c", "Connecté (vérification en cours…)", "Connected (checking…)"),
        ("c", "Connecté en tant que {_twitchConfig.TwitchLogin}", "Connected as {_twitchConfig.TwitchLogin}"),
        ("c", "Non connecté.", "Not connected."),
        ("c", "🔴  Impossible d'ouvrir le port. Lancez l'appli en Administrateur ou changez de port.", "🔴  Unable to open the port. Run the app as Administrator or change the port."),
        ("c", "🟢  HÔTE actif sur le port {port} — partagez votre IP VPN au co-joueur", "🟢  HOST active on port {port} — share your VPN IP with your co-op partner"),
        ("c", "🟡  HÔTE actif (mode limité) sur le port {port} — si le client ne se connecte pas, lancez en Administrateur", "🟡  HOST active (limited mode) on port {port} — if the client can't connect, run as Administrator"),
        ("c", "🟠  Connexion à l'hôte...", "🟠  Connecting to host..."),
        ("c", "🔴  EXCLU — en attente de réautorisation de l'hôte...", "🔴  KICKED — waiting for the host to re-authorize..."),
        ("c", "🟠  En attente d'approbation de l'hôte...", "🟠  Waiting for host approval..."),
        ("c", "🔴  Impossible de joindre l'hôte {_hostUrl} — vérifiez l'IP et le port", "🔴  Unable to reach host {_hostUrl} — check the IP and port"),
        ("c", "🔵  CLIENT — connecté à {_hostUrl}", "🔵  CLIENT — connected to {_hostUrl}"),
        ("c", "🟡  CLIENT — tentative de reconnexion à {_hostUrl}...", "🟡  CLIENT — trying to reconnect to {_hostUrl}..."),
        ("c", "⚫  Hors ligne — choisissez un mode ci-dessous", "⚫  Offline — choose a mode below"),
        ("c", "Hôte", "Host"),
        ("c", "(toi)", "(you)"),
        ("c", "✔ ACCEPTER", "✔ ACCEPT"),
        ("c", "✖ REFUSER", "✖ DECLINE"),
        ("c", "⛔ EXCLURE", "⛔ KICK"),
        ("c", "(exclu)", "(kicked)"),
        ("c", "↩ RÉAUTORISER", "↩ RE-AUTHORIZE"),
        ("c", "Aucun joueur connecté...", "No players connected..."),
        ("c", "DÉSACTIVER LE TRACKER", "DISABLE TRACKER"),
        ("c", "ACTIVER LE TRACKER", "ENABLE TRACKER"),
        ("c", "En attente de BlackOps.exe ou de Plutonium... (lance Black Ops 1)", "Waiting for BlackOps.exe or Plutonium... (launch Black Ops 1)"),
        ("c", "En attente de BlackOps.exe ou de Plutonium...", "Waiting for BlackOps.exe or Plutonium..."),
        ("c", "Connecté à {snap.ProcessName}.exe (PID {snap.Pid})", "Connected to {snap.ProcessName}.exe (PID {snap.Pid})"),
        ("c", "/ 2 147 483 647", "/ 2,147,483,647"),
        ("c", "Veuillez entrer un numéro de manche valide (nombre entier positif).", "Please enter a valid round number (positive whole number)."),
        ("c", "Manche invalide", "Invalid round"),
        ("c", "Cliquer pour retirer", "Click to remove"),
        ("c", "Aucun cycle terminé", "No completed cycle"),
        ("c", "Clic gauche : visiter cet emplacement", "Left click: visit this location"),
        ("c", "Effacer toutes les données ?\n(manches spéciales, cycles boîte, cycles bonus BO1 + cycles bonus BO2)", "Clear all data?\n(special rounds, box cycles, BO1 bonus cycles + BO2 bonus cycles)"),
        ("c", "Tout effacer", "Clear all"),
        ("c", "dd/MM/yyyy HH:mm", "yyyy-MM-dd HH:mm"),
        ("c", "JEU  : BLACK OPS 2", "GAME : BLACK OPS 2"),
        ("c", "JEU  : BLACK OPS 1", "GAME : BLACK OPS 1"),
        ("c", "  CYCLES DE BONUS", "  BONUS CYCLES"),
        ("c", "  Aucun cycle terminé.", "  No completed cycle."),
        ("c", "Cycle #{cycle.Num} :", "Cycle #{cycle.Num}:"),
        ("c", "Cycle en cours :", "Current cycle:"),
        ("c", "  MANCHES SPÉCIALES (DIE RISE)", "  SPECIAL ROUNDS (DIE RISE)"),
        ("c", "  MANCHES SPÉCIALES (MOB OF THE DEAD)", "  SPECIAL ROUNDS (MOB OF THE DEAD)"),
        ("c", "  MANCHES SPÉCIALES (ORIGINS — PANZERS)", "  SPECIAL ROUNDS (ORIGINS — PANZERS)"),
        ("c", "  MANCHES SPÉCIALES", "  SPECIAL ROUNDS"),
        ("c", "  Aucune manche enregistrée.", "  No rounds recorded."),
        ("c", "  Manches : ", "  Rounds: "),
        ("c", "  BONUS DES TANKS", "  TANK BONUSES"),
        ("c", "Tank 1 : ", "Tank 1: "),
        ("c", "Tank 2 : ", "Tank 2: "),
        ("c", "Tank 3 : ", "Tank 3: "),
        ("c", "Générateurs : ", "Generators: "),
        ("c", "aucune manche", "no round"),
        ("c", "── Intervalles ──", "── Intervals ──"),
        ("c", "4 Rounder : {count4} fois", "4 Rounder: {count4} times"),
        ("c", "5 Rounder : {count5} fois", "5 Rounder: {count5} times"),
        ("c", "{g.Key} Rounder : {g.Count()} fois", "{g.Key} Rounder: {g.Count()} times"),
        ("c", "Premier écart : +{sorted[0]}", "First gap: +{sorted[0]}"),
        ("c", "  CYCLES D'EMPLACEMENT DE BOÎTE", "  BOX LOCATION CYCLES"),
        ("c", "Enregistrer le rapport", "Save report"),
        ("c", "Fichier texte (*.txt)|*.txt", "Text file (*.txt)|*.txt"),
        ("c", "Rapport enregistré :\n{dlg.FileName}", "Report saved:\n{dlg.FileName}"),
        ("c", "Enregistrement réussi", "Saved successfully"),
        ("c", "Aucune", "None"),
        ("x", "TAILLE {n}%", "SIZE {n}%"),
        ("x", "DEVANT", "FRONT"),
        ("x", "HORDES ✕", "HORDES ✕"),
    };

    private static readonly Dictionary<string, string> Exact = new(StringComparer.Ordinal);
    private static readonly List<(Regex Rx, string Repl)> Patterns = new();        // ancrés (UI)
    private static readonly List<(Regex Rx, string Repl)> LoosePatterns = new();   // non ancrés (rapport)
    private static readonly List<(string Fr, string En)> Fragments = new();

    static Loc()
    {
        foreach (var (kind, fr, en) in Table)
        {
            if (fr.Contains('{'))
            {
                var anchored = BuildPattern(fr, en, true);
                if (anchored != null) Patterns.Add(anchored.Value);
                var loose = BuildPattern(fr, en, false);
                if (loose != null) LoosePatterns.Add(loose.Value);
                continue;
            }
            Exact[fr] = en;
            if (kind == "c" && fr.Trim().Length >= 4) Fragments.Add((fr, en));
        }
        Fragments.Sort((a, b) => b.Fr.Length.CompareTo(a.Fr.Length));

        try
        {
            if (File.Exists(LangPath))
                IsEnglish = File.ReadAllText(LangPath).Trim().Equals("en", StringComparison.OrdinalIgnoreCase);
            else
                IsEnglish = !CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("fr", StringComparison.OrdinalIgnoreCase);
        }
        catch { IsEnglish = false; }
    }

    private static (Regex, string)? BuildPattern(string fr, string en, bool anchored)
    {
        try
        {
            var ph = new Regex(@"\{[^{}]*\}");
            var names = new Dictionary<string, string>();
            var sb = new StringBuilder(anchored ? "^" : "");
            int pos = 0;
            var ms = ph.Matches(fr);
            for (int i = 0; i < ms.Count; i++)
            {
                var m = ms[i];
                sb.Append(Regex.Escape(fr.Substring(pos, m.Index - pos)));
                var name = "p" + names.Count;
                names[m.Value] = name;
                bool last = i == ms.Count - 1 && m.Index + m.Length == fr.Length;
                sb.Append(last ? $"(?<{name}>\\S+)" : $"(?<{name}>.+?)");
                pos = m.Index + m.Length;
            }
            sb.Append(Regex.Escape(fr.Substring(pos)));
            if (anchored) sb.Append('$');

            var repl = new StringBuilder();
            int p2 = 0;
            foreach (Match m in ph.Matches(en))
            {
                repl.Append(en.Substring(p2, m.Index - p2).Replace("$", "$$"));
                repl.Append(names.TryGetValue(m.Value, out var n) ? "${" + n + "}" : m.Value.Replace("$", "$$"));
                p2 = m.Index + m.Length;
            }
            repl.Append(en.Substring(p2).Replace("$", "$$"));
            return (new Regex(sb.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant), repl.ToString());
        }
        catch { return null; }
    }

    // ---------------------------------------------------------------- Traduction de texte
    /// <summary>Traduit un texte français en anglais si la langue courante est l'anglais.</summary>
    public static string T(string s)
    {
        if (!IsEnglish || string.IsNullOrEmpty(s)) return s;
        if (Exact.TryGetValue(s, out var e)) return e;
        foreach (var (rx, repl) in Patterns)
        {
            var m = rx.Match(s);
            if (m.Success) return m.Result(repl);
        }
        return ApplyFragments(s);
    }

    /// <summary>Traduction d'un texte long (rapport) : remplacement des motifs et fragments dans tout le texte.</summary>
    public static string TReport(string s)
    {
        if (!IsEnglish || string.IsNullOrEmpty(s)) return s;
        foreach (var (rx, repl) in LoosePatterns) s = rx.Replace(s, repl);
        return ApplyFragments(s);
    }

    private static string ApplyFragments(string s)
    {
        foreach (var (fr, en) in Fragments)
            if (s.Contains(fr, StringComparison.Ordinal)) s = s.Replace(fr, en, StringComparison.Ordinal);
        return s;
    }

    /// <summary>Format de date du rapport selon la langue.</summary>
    public static string DateFormat => IsEnglish ? "yyyy-MM-dd HH:mm" : "dd/MM/yyyy HH:mm";

    // ---------------------------------------------------------------- MessageBox traduit
    public static MessageBoxResult Msg(string text, string caption) =>
        MessageBox.Show(T(text), T(caption));

    public static MessageBoxResult Msg(string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        MessageBox.Show(T(text), T(caption), button, icon);

    // ---------------------------------------------------------------- Parcours de l'interface
    public static readonly DependencyProperty SkipProperty =
        DependencyProperty.RegisterAttached("Skip", typeof(bool), typeof(Loc), new PropertyMetadata(false));

    public static void SetSkip(DependencyObject d, bool value = true) => d.SetValue(SkipProperty, value);
    public static bool GetSkip(DependencyObject d) => (bool)d.GetValue(SkipProperty);

    private static readonly ConditionalWeakTable<DependencyObject, Dictionary<DependencyProperty, (string Fr, string En)>> Memo = new();

    /// <summary>Traduit (ou restaure) tous les textes affichés sous <paramref name="root"/>.</summary>
    public static void Apply(DependencyObject root)
    {
        try { Walk(root); } catch { /* la traduction ne doit jamais faire planter l'appli */ }
    }

    public static void ApplyAll()
    {
        if (Application.Current == null) return;
        foreach (Window w in Application.Current.Windows) Apply(w);
    }

    private static void Walk(DependencyObject d)
    {
        if (GetSkip(d)) return;

        switch (d)
        {
            case TextBlock tb:
                if (tb.Inlines.Count <= 1) Fix(tb, TextBlock.TextProperty);
                break;
            case Run run:
                if (run.Parent is TextBlock ptb && ptb.Inlines.Count > 1) Fix(run, Run.TextProperty);
                break;
        }

        if (d is ContentControl) Fix(d, ContentControl.ContentProperty);
        if (d is HeaderedContentControl) Fix(d, HeaderedContentControl.HeaderProperty);
        if (d is HeaderedItemsControl) Fix(d, HeaderedItemsControl.HeaderProperty);
        if (d is FrameworkElement) Fix(d, ToolTipService.ToolTipProperty);

        foreach (var child in LogicalTreeHelper.GetChildren(d))
            if (child is DependencyObject dc) Walk(dc);
    }

    private static void Fix(DependencyObject d, DependencyProperty p)
    {
        if (d.GetValue(p) is not string cur || cur.Length == 0) return;
        if (BindingOperations.GetBindingExpressionBase(d, p) != null) return;

        Memo.TryGetValue(d, out var map);
        (string Fr, string En) entry = default;
        bool has = map != null && map.TryGetValue(p, out entry);

        if (IsEnglish)
        {
            if (has && cur == entry.En) return;             // déjà traduit
            var en = T(cur);
            if (en == cur) { if (has) map!.Remove(p); return; }
            map ??= Memo.GetValue(d, _ => new Dictionary<DependencyProperty, (string, string)>());
            map[p] = (cur, en);
            d.SetValue(p, en);
        }
        else if (has)
        {
            if (cur == entry.En) d.SetValue(p, entry.Fr);   // retour au français
            map!.Remove(p);
        }
    }

    // ---------------------------------------------------------------- Changement de langue
    private static DispatcherTimer? _timer;

    /// <summary>À appeler une fois au démarrage (UI thread) : lance la traduction continue si besoin.</summary>
    public static void Start()
    {
        UpdateTimer();
        ApplyAll();
    }

    public static void Toggle() => Set(!IsEnglish);

    public static void Set(bool english)
    {
        if (IsEnglish == english) return;
        IsEnglish = english;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LangPath)!);
            File.WriteAllText(LangPath, english ? "en" : "fr");
        }
        catch { }
        UpdateTimer();
        ApplyAll();
        Changed?.Invoke();
    }

    private static void UpdateTimer()
    {
        if (IsEnglish)
        {
            if (_timer == null)
            {
                _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
                _timer.Tick += (_, _) => ApplyAll();
            }
            _timer.Start();
        }
        else _timer?.Stop();
    }

    /// <summary>Texte du bouton de langue : la langue actuellement affichée.</summary>
    public static string ButtonLabel => IsEnglish ? "🌐 EN" : "🌐 FR";
}
