# Unity Agentic Studio

**Une configuration réelle, axée sécurité, pour utiliser Claude Code comme une équipe d'agents sur un vrai jeu Unity.**

Elle est extraite de la production d'*OverExposed*, un survival horror coopératif à la première personne (Unity 6.3,
FishNet). Pendant plusieurs semaines, des agents de ce projet ont :
- refait des intérieurs de maisons et un porche américain de style Craftsman ;
- corrigé des fuites de lumière entre les pièces ;
- profilé le jeu et divisé par deux le temps de frame ;
- réorganisé le dossier Resources du build.

Ce dépôt rassemble ce qui a marché, ce qui a cassé, et les garde-fous ajoutés après chaque erreur. Vous pouvez ainsi
juger par vous-même si le développement de jeux par agents est faisable.

[English](README.md)

| | |
|:-:|:-:|
| ![avant](docs/case-studies/images/leak_before.jpg) | ![après](docs/case-studies/images/leak_after.jpg) |
| *La lumière rouge d'une chambre noire à l'étage traverse le plancher jusqu'à la salle de bain* | *Diagnostiquée lumière par lumière et corrigée par un agent, avec un journal de retour arrière* |

### Démo dans un vrai éditeur Unity : 21/21 vérifications réussies

![Démo](docs/demo/scoped-edit-demo.gif)

*Un même prefab de clôture est partagé par deux maisons et la rue. Quand on demande de peindre seulement celle de
HouseB :*
1. *le passage à blanc garde 180 objets et en refuse 380 ;*
2. *la modification ne touche que HouseB ;*
3. *le journal JSON remet la scène à l'état initial.*

*[Rapport complet](evals/results/2026-12-12-live-editor/README.md).*

## Contenu

| Dossier | Rôle |
|---|---|
| [`template/`](template/) | `CLAUDE.md` + `.claude/` prêts à copier : 7 agents, 6 règles, 8 skills, hooks de garde, permissions |
| [`packages/com.agentic-studio.unity-tools`](packages/com.agentic-studio.unity-tools/) | Package éditeur Unity (UPM) que les agents utilisent pour modifier les scènes **de façon sûre et vérifiable** |
| [`tools/blender/`](tools/blender/) | Modèle Blender headless pour des meshes procéduraux en coordonnées Unity |
| [`tests/`](tests/) | Tests de non-régression des hooks (32 cas) et compilation du package hors Unity |
| [`evals/`](evals/) | Tâches de test et grille de notation, pour mesurer une configuration d'agents au lieu de lui faire confiance |
| [`docs/`](docs/) | Architecture, garde-fous, outils, limites, étude de cas avec de vrais rendus |

## Les deux principes

1. **Les agents agissent, mais chaque action est délimitée, réversible et montrée.** Chaque modification a une racine
   de hiérarchie, un passage à blanc, un journal de retour arrière et des rendus avant/après, y compris des zones voisines.
2. **Rien n'est affirmé sans avoir été observé.** Une compilation, un test en Play Mode ou un chiffre de performance est
   soit mesuré, soit indiqué « non fait ».

## Démarrage rapide

Prérequis :
- Claude Code ;
- Git, et **Git Bash** sous Windows (les hooks sont en bash) ;
- Unity 2022.3 ou plus récent ;
- Blender en option.

```powershell
./unity-agentic-studio/scripts/install.ps1 -Project "C:\chemin\MonJeuUnity"
```

L'installateur copie `template/` sans jamais écraser un fichier existant : il crée une copie `*.agentic-new` à côté.
Remplissez ensuite :
- `CLAUDE.md` ;
- `.claude/rules/project-context.md` (version Unity, pipeline de rendu réellement assigné, réseau, racines de scène) ;
- `.claude/hooks/config.sh`.

Guide complet (en anglais) : [docs/getting-started.md](docs/getting-started.md).

## Est-ce de l'« IA agentique » ?

Oui, au sens pratique :
- le modèle planifie, utilise des outils (shell, scripts éditeur via la CLI Unity, Blender, lecture d'images), observe
  le résultat et itère ;
- il délègue à des sous-agents spécialisés.

Les humains restent dans la boucle grâce aux demandes de permission et aux confirmations. Ce n'est **pas** autonome :
voir [docs/limitations.md](docs/limitations.md).

## Licence

- MIT.
- La liste d'agents et l'approche par hooks sont adaptées de Claude-Code-Game-Studios (MIT) : voir [NOTICE.md](NOTICE.md).
- Les captures d'*OverExposed* ne sont pas couvertes par la licence MIT.
