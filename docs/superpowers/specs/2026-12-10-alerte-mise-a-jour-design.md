# Alerte « nouvelle version disponible »

## Pourquoi
Chaque push sur `main` publie un nouvel exe dans la Release GitHub « latest », mais l'appli installée
ne le sait pas : les utilisateurs restent sur une vieille version sans le savoir.

## Objectifs
- Chaque compilation GitHub porte un numéro `1.0.<numéro de build>`, écrit dans l'exe et dans le nom
  de la Release (« Dernière version — v1.0.N »).
- Au lancement, l'appli lit le nom de la Release « latest » (API GitHub publique), compare à sa version,
  et si c'est plus récent affiche un bandeau lavande sous l'en-tête : « Nouvelle version disponible (v1.0.N) »
  + bouton TÉLÉCHARGER (ouvre la page de la Release) + ✕. Revient au prochain lancement tant que pas à jour.

## Non-objectifs / anti-objectifs
- Pas de téléchargement ni de remplacement automatique de l'exe.
- Ne jamais bloquer ni ralentir le démarrage ; aucune erreur affichée si pas d'internet / GitHub indisponible.
- Pas de bandeau sur les compilations locales (Visual Studio, version 1.0.0).
- Aucune donnée personnelle envoyée (User-Agent générique « BlackOpsTracker »).

## Approches
- **Retenue : numéro dans le nom de la Release** — simple, une seule source.
- Écartée : comparer des dates (fausse alerte à chaque recompilation).
- Écartée : fichier `version.txt` séparé (un fichier de plus à maintenir).

## Limite connue
Les versions déjà installées n'ont pas cette vérification : un téléchargement manuel est nécessaire une fois.

## Décisions de réalisation (mes calls)
- Nouveau fichier `UpdateChecker.cs` (vérification isolée) ; délai max 5 s.
- Bandeau dans la 3e ligne de l'en-tête de `MainWindow.xaml`, masqué par défaut.
- Textes ajoutés à `Loc.cs` (FR/EN).
