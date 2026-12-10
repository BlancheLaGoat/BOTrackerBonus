# Overlay OBS : boîte cliquable + cases de bonus faciles à cliquer

## Pourquoi
Pendant une partie, on veut tout piloter depuis l'overlay OBS sans revenir au tracker principal.
Les bonus sont déjà cliquables, la boîte non. Et le bonus Charpentier est difficile à cliquer.

## Objectifs
1. **Boîte cliquable** : en mode BOÎTE, l'overlay affiche *tous* les emplacements de la map
   sélectionnée (gris = pas visité, vert + numéro = visité, jaune = dernier visité ou mémo du cycle
   précédent). Clic = visiter / annuler, via exactement la même logique que le tracker (`ToggleBox`),
   donc fin de cycle automatique et historique inchangés.
2. **Toute la case cliquable** : en mode transparent, les cases (bonus et boîte) ont un fond
   quasi invisible (`#01000000`, comme la barre du haut) au lieu de `Transparent`, pour que
   Windows ne laisse plus passer le clic à travers les pixels transparents (cause du problème
   Charpentier : marteau très fin sur fond rendu transparent).

## Non-objectifs
- Pas de changement visuel (tailles fixes 120 px, couleurs identiques).
- Overlay ouvert sans tracker (lecture du fichier) : reste en lecture seule, comme aujourd'hui.

## Approches envisagées
- **Retenue** : calquer sur les bonus — accès en direct à l'état du tracker (`_owner`) + méthode
  `ToggleBoxFromOverlay`. Même source de vérité, sync immédiate.
- Écarté : écrire dans save.json depuis l'overlay (deux écrivains sur le même fichier, risque
  de conflit et de perte d'état).

## Détails
- `MainWindow` : exposer `CurrentBoxLocationsForOverlay`, `BoxSelectedForOverlay`,
  `BoxVisitsForOverlay`, `LastBoxLocationForOverlay`, `ToggleBoxFromOverlay(location)` ;
  `ToggleBox` / `FinishBoxCycle` / resets appellent `RefreshOverlayIfOpen()`.
- `OverlayWindow` : `BuildBoxCardsLive` quand `_owner != null`, sinon `BuildBoxCards` actuel.
  Cartes boîte cliquables (curseur main).
- Fond des cases en mode transparent : `#01000000` (bonus live, bonus fichier, boîte).
