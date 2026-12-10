# Refonte graphique « Lune / espace »

## Pourquoi
L'appli fait vieillotte. Après 19 ambiances proposées, le style **P · Lune / espace** a été choisi,
puis validé sur une maquette de tous les écrans (`.superpowers/brainstorm/1661-1796937980/content/refonte-lune-ecrans.html`).

## Objectifs
- Tracker principal (tous les onglets) + overlay OBS au style Lune : fond étoilé violet nuit,
  sections dans des cadres translucides arrondis, boutons/onglets en pilules, police Segoe UI
  (titre principal fin et espacé), accent lavande.
- Couleurs d'état identiques tracker + overlay : cliqué = lavande (#B9B6FF), dernier = or doux (#F3D27A),
  manches spéciales / hordes = rose corail (#FF8DA1), bonus désactivé / actions destructives = rose corail.

## Non-objectifs / anti-objectifs
- Aucun changement de mise en page, d'ordre des sections, de textes, de comportement ou de sauvegarde.
- Ne rien casser : pas de logique touchée, seulement couleurs, polices, gabarits visuels.
- Overlay en mode transparent : reste transparent (fond étoilé uniquement en mode opaque),
  cases toujours entièrement cliquables (#01000000), tailles fixes inchangées.

## Approches
- Palette seule : sans risque mais rendu « recoloré », pas l'effet de la maquette. Écartée.
- **Retenue : palette + formes** (cadres, pilules, fond étoilé, polices) sans toucher la logique.
- Système de thèmes commutable : inutile, le choix est fait. Écartée.

## Décisions de réalisation (mes calls)
- Palette centrale `App.xaml` : mêmes clés, nouvelles valeurs + nouvelles clés (or, rose, texte sur accent).
- Cadres de section : `Border` de fond placé derrière les lignes de chaque section (Grid.RowSpan),
  visibilité liée au séparateur existant de la section → aucune restructuration des grilles.
- Styles implicites `Button`/`ToggleButton` (coins arrondis) pour les boutons sans style.
- WPF n'a pas d'espacement de lettres : appliqué au seul titre principal (non traduit).
- Couleurs de statut du Multi (vert/orange/rouge/bleu) conservées : ce sont des signaux.
