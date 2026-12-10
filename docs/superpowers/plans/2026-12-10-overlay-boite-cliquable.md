# Overlay boîte cliquable + cases faciles à cliquer — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Rendre les emplacements de boîte cliquables dans l'overlay OBS et rendre toute la surface des cases cliquable en mode transparent.

**Architecture:** Même modèle que les bonus : l'overlay lit l'état en direct via `_owner` (MainWindow) et appelle une méthode `…FromOverlay` qui réutilise la logique du tracker. Le fond des cases passe de `Transparent` à `#01000000` en mode transparent (clic capté par Windows, invisible à l'œil).

**Tech Stack:** C# / WPF (.NET), projet unique `BO1Tracker.csproj`, pas de projet de test.

**Spec:** `docs/superpowers/specs/2026-12-10-overlay-boite-cliquable-design.md`

## Global Constraints
- Aucun changement visuel : cases `Width = 120`, `BorderThickness = 2`, mêmes couleurs, pas de `DropShadowEffect`.
- Fond quasi invisible exact : `#01000000`.
- Overlay sans tracker (`_owner == null`) : comportement actuel (lecture fichier, non cliquable).

## Review Focus
- Clic qui termine le cycle (dernier emplacement) : l'overlay doit se vider et afficher le mémo jaune, comme le tracker.
- Map sans boîte / aucune map BO1 sélectionnée : texte vide, pas de crash (`_currentMap == null`).
- Reset cycle / reset historique dans le tracker : l'overlay se met à jour immédiatement.
- Changement de map dans le tracker pendant que l'overlay est en mode BOÎTE : nouveaux emplacements affichés.
- Mode transparent : clic sur la zone noire autour du marteau Charpentier doit fonctionner.

Pas de tests automatisés possibles (UI WPF, aucun projet de test) : chaque point ci-dessus est vérifié manuellement dans la tâche 3.

---

### Task 1: Accès boîte pour l'overlay (MainWindow)

**Files:**
- Modify: `MainWindow.xaml.cs` (section « Accès pour l'overlay », ~l.2877 ; `ToggleBox`, `FinishBoxCycle`, `ResetBoxCycleButton_Click`, `ResetBoxHistoryButton_Click`, ~l.2798-2856)

**Interfaces — Produces:**
- `internal IReadOnlyList<string> CurrentBoxLocationsForOverlay` → `_currentMap?.BoxLocations ?? []`
- `internal HashSet<string> BoxSelectedForOverlay` → `_boxSelected`
- `internal List<VisitedBox> BoxVisitsForOverlay` → `_boxVisits`
- `internal string? LastBoxLocationForOverlay` → `_lastVisitedLocation`
- `internal void ToggleBoxFromOverlay(string location)` → `ToggleBox(location)`

- [ ] Step 1: Ajouter les membres ci-dessus.
- [ ] Step 2: Appeler `RefreshOverlayIfOpen()` à la fin de `ToggleBox` (les deux chemins, y compris via `FinishBoxCycle`) et des deux boutons reset boîte.
- [ ] Step 3: `dotnet build` → `Build succeeded`, 0 erreur.

### Task 2: Cartes boîte live + fond cliquable (OverlayWindow)

**Files:**
- Modify: `OverlayWindow.xaml.cs` (`RebuildCards` case `Box`, `MakeLiveBonusCard`, `MakeBonusCard`, `MakeBoxCard`)

**Interfaces — Consumes:** membres de la Task 1.

- [ ] Step 1: Ajouter `private static readonly Brush CardHitTestBrush` = `#01000000` (frozen) ; dans les 3 fabriques de cases, remplacer `Brushes.Transparent` (fond en mode transparent) par `CardHitTestBrush`.
- [ ] Step 2: Ajouter `private void BuildBoxCardsLive()` : pour chaque emplacement de `CurrentBoxLocationsForOverlay`, ordre = visite correspondante ; `isLast` = sélectionné et ordre == max ; `isMemo` = non sélectionné et == `LastBoxLocationForOverlay`. Réutilise `MakeBoxCard(location, order, isLast, isMemo)`. Texte vide si aucun emplacement : « Sélectionne une map avec boîte dans le tracker... ».
- [ ] Step 3: `MakeBoxCard` gagne un paramètre `bool clickable` ; si vrai : `Cursor = Cursors.Hand` et `MouseLeftButtonUp` → `_owner.ToggleBoxFromOverlay(location); RebuildCards();`. `BuildBoxCards` (fichier) passe `false`.
- [ ] Step 4: Dans `RebuildCards`, case `Box` : `if (_owner != null) BuildBoxCardsLive(); else BuildBoxCards();`.
- [ ] Step 5: `dotnet build` → `Build succeeded`, 0 erreur.

### Task 3: Vérification manuelle + commit

- [ ] Step 1: Lancer l'appli, choisir une map BO1 avec boîte, ouvrir l'overlay en mode BOÎTE : tous les emplacements gris.
- [ ] Step 2: Cliquer un emplacement dans l'overlay → vert « 1 » + jaune (dernier) dans l'overlay ET dans le tracker. Re-cliquer → annulé.
- [ ] Step 3: Visiter tous les emplacements → cycle ajouté à l'historique, overlay remis à zéro avec mémo jaune.
- [ ] Step 4: Reset cycle / reset historique dans le tracker → overlay mis à jour ; changer de map → nouveaux emplacements.
- [ ] Step 5: Passer l'overlay en TRANSPARENT, mode BO1 : cliquer dans la zone vide autour du marteau Charpentier → le bonus se coche. Visuellement rien ne change.
- [ ] Step 6: Commit `feat(overlay): boîte cliquable + cases entièrement cliquables en mode transparent` (spec + plan + code).
