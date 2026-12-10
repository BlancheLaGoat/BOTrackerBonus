# Refonte « Lune / espace » — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans. Steps use checkbox (`- [ ]`) syntax.

**Goal:** Appliquer le style Lune validé (maquette `refonte-lune-ecrans.html`) au tracker et à l'overlay, sans toucher la logique.
**Architecture:** Palette + styles dans `App.xaml` ; cadres de section en `Border` de fond (Grid.RowSpan) ; recoloration des couleurs en dur du code vers la palette.
**Tech Stack:** C# / WPF .NET 8, pas de projet de test → vérification = build + revue visuelle par l'utilisatrice.
**Spec:** `docs/superpowers/specs/2026-12-10-refonte-lune-design.md`
**Branche:** `refonte-lune`

## Global Constraints
- Palette : fond #0B0E1F→#1C1636, carte #12FFFFFF, bord #1CFFFFFF, accent #B9B6FF, accent foncé #29B9B6FF, accent clair #DAD8FF, texte sur accent #14122A, texte #E9E8F5 / #9894B8 / #6E6A92, or #F3D27A (+ #21F3D27A), rose #FF8DA1 (+ #21FF8DA1).
- Police : Segoe UI partout (remplace Consolas).
- Aucun texte, nom d'élément, handler ou ordre de section modifié.

## Review Focus
- Sections masquées selon la map (manches spéciales, boîte, Mob, Panzer, tanks) : le cadre doit disparaître avec elles.
- Lisibilité des numéros blancs sur fond lavande → passer en texte foncé.
- Overlay mode transparent : toujours cliquable, aucun fond ajouté.
- Boutons à chrome par défaut (survol bleu Windows) : doivent prendre le style arrondi.
- Traductions FR/EN : aucun texte modifié (le tableau `Loc` fait des correspondances exactes).

### Task 1: Palette, styles, fond étoilé
- [ ] `App.xaml` : nouvelles valeurs + clés `BrushAccentFg`, `BrushGold`, `BrushGoldDark`, `BrushRose`, `BrushRoseDark` ; styles Map/ToggleDrop/Reset/ResetDanger arrondis Segoe UI ; styles implicites Button/ToggleButton.
- [ ] `MainWindow.xaml` : fond étoilé (calque non cliquable), titre, Consolas→Segoe UI, couleurs en dur → palette, badges « prochaine manche » en rose.
- [ ] Build : 0 erreur.

### Task 2: Cadres de section
- [ ] BO1 et BO2 : `Border` de fond par section, visibilité liée au séparateur de la section ; séparateurs rendus transparents.
- [ ] Multi / Twitch / Reset / Zombies : bordures existantes recolorées vers la palette.
- [ ] Build : 0 erreur.

### Task 3: Couleurs du code
- [ ] `MainWindow.xaml.cs` : or/vert en dur → `Brush("BrushGold…")`, lueurs lavande/or, numéros en `BrushAccentFg`, Consolas → Segoe UI.
- [ ] `OverlayWindow.xaml(.cs)` : constantes de couleur → palette Lune, fond opaque dégradé, boutons, police.
- [ ] Build : 0 erreur.

### Task 4: Vérification + revue
- [ ] Revue finale indépendante du diff ; correction des points importants.
- [ ] L'utilisatrice lance l'appli et valide chaque onglet + l'overlay avant tout merge sur `main`.
