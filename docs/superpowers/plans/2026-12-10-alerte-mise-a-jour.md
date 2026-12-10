# Alerte mise à jour — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans. Steps use checkbox (`- [ ]`) syntax.

**Goal:** Afficher un bandeau quand la Release GitHub « latest » porte une version plus récente que l'appli.
**Architecture:** `UpdateChecker` (pur, testable : extraction + comparaison de version ; plus l'appel HTTP) ; bandeau XAML masqué ; numéro de version injecté par le workflow.
**Tech Stack:** C# / WPF .NET 8 ; GitHub Actions.
**Spec:** `docs/superpowers/specs/2026-12-10-alerte-mise-a-jour-design.md`

## Global Constraints
- Version CI : `1.0.${{ github.run_number }}` ; nom Release : `Dernière version — v1.0.N`.
- API : `https://api.github.com/repos/BlancheLaGoat/BOTrackerBonus/releases/tags/latest`, User-Agent `BlackOpsTracker`, délai 5 s.
- Version locale `1.0.0` (build = 0) → aucune vérification.

## Review Focus
- Nom de Release sans numéro (Release actuelle « Dernière version ») → pas de bandeau.
- Pas d'internet / 403 limite API / JSON inattendu → silence, pas de crash.
- Version distante égale ou plus ancienne → pas de bandeau.
- Bouton TÉLÉCHARGER : ouvre le navigateur sans planter si aucun navigateur.
- Langue EN : textes du bandeau traduits.

### Task 1: UpdateChecker + tests
- [ ] Test (console jetable dans le scratchpad, inclut `UpdateChecker.cs`) : `ParseVersion("Dernière version — v1.0.42") == 1.0.42` ; `ParseVersion("Dernière version") == null` ; `IsNewer(1.0.42, 1.0.41) == true` ; `IsNewer(1.0.41, 1.0.41) == false` ; `ShouldCheck(1.0.0.0) == false` ; `ShouldCheck(1.0.42.0) == true`. Voir échouer, puis implémenter.
- [ ] `UpdateChecker.cs` : `static Version? ParseVersion(string?)`, `static bool IsNewer(Version remote, Version current)`, `static bool ShouldCheck(Version? current)`, `static Task<Version?> FetchLatestVersionAsync()` (ne lève jamais) ; URL de la page : constante `ReleasePageUrl`.

### Task 2: Bandeau + câblage + traductions
- [ ] `MainWindow.xaml` : 3e ligne d'en-tête, `UpdateBanner` (Collapsed) : `UpdateBannerText`, bouton TÉLÉCHARGER, ✕.
- [ ] `MainWindow.xaml.cs` : au `Loaded`, vérification en arrière-plan ; clic TÉLÉCHARGER → ouvre la page ; ✕ → masque.
- [ ] `Loc.cs` : « Nouvelle version disponible ({v}) », « TÉLÉCHARGER ».
- [ ] `BO1Tracker.csproj` : `<Version>1.0.0</Version>`.
- [ ] Build 0 erreur ; lancement sans crash.

### Task 3: Workflow
- [ ] `build.yml` : `-p:Version=1.0.${{ github.run_number }}` ; `name: "Dernière version — v1.0.${{ github.run_number }}"`.
- [ ] Revue finale indépendante ; commit après accord de l'utilisatrice.
