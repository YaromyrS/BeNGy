# Microsoft Store listing: Français (French)

Partner Center language: `fr`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
Des noms de branches git à un raccourci près. Appuyez sur Ctrl+Shift+B dans n’importe quelle application, saisissez un numéro de ticket et un titre, puis copiez un nom de branche que git acceptera.
```

## Description

```text
BeNGy est une petite application de la zone de notification Windows, pour les développeurs qui créent une branche git par ticket.

Appuyez sur Ctrl+Shift+B dans n’importe quelle application. BeNGy s’ouvre avec le curseur dans le champ du ticket. Choisissez un préfixe, saisissez le numéro de ticket et un titre comme une phrase ordinaire : le nom de la branche se construit au fil de la frappe, par exemple feature/PROJ-1234_add-user-login. Appuyez sur Entrée pour le copier et fermer BeNGy, puis collez-le là où vous créez la branche.

Le nom est vérifié selon les règles de git pendant que vous tapez. Si git le refuse, BeNGy indique quels caractères posent problème.

Adaptez les noms aux conventions de votre équipe :
• Préfixes : feature, bugfix, hotfix, release et task sont intégrés. Ajoutez les vôtres et supprimez ceux dont vous ne vous servez pas.
• Format du titre : kebab-case, snake_case ou PascalCase.
• Séparateurs entre le préfixe, le ticket et le titre : / _ - ou .

BeNGy attend discrètement dans la zone de notification, une seule instance à la fois. Activez « Lancer au démarrage de Windows » pour l’avoir sous la main dès l’ouverture de session. Il suit votre thème clair ou sombre et la couleur d’accentuation de Windows, et vous pouvez enregistrer un autre raccourci dans les paramètres.

BeNGy est disponible en 39 langues. Il utilise la langue de Windows, et vous pouvez en choisir une autre dans les paramètres.

Aucun compte, aucune télémétrie, aucune requête réseau. Vos paramètres restent sur votre PC.

BeNGy est gratuit et open source : https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy parle désormais 39 langues. Il utilise la langue de Windows. Pour en choisir une autre, ouvrez Paramètres > Apparence > Langue, puis redémarrez BeNGy ; les langues de votre Windows figurent en tête de liste. En arabe, en hébreu, en persan et en ourdou, la fenêtre s’affiche de droite à gauche. Les noms de branches restent les mêmes dans toutes les langues.

BeNGy fonctionne désormais en natif sur les PC Windows à processeur Arm.

Corrigé : si la version du Microsoft Store et celle de l’installateur étaient toutes deux installées avec « Lancer au démarrage de Windows », la fenêtre de BeNGy s’ouvrait à chaque ouverture de session. Ce n’est plus le cas.

Également corrigé : BeNGy pouvait se fermer tout seul lorsque vous quittiez les paramètres, et son icône ne revenait pas dans la zone de notification après un redémarrage de la barre des tâches de Windows.
```

## Product features

1. S’ouvre depuis n’importe quelle application avec un raccourci global (Ctrl+Shift+B par défaut, modifiable dans les paramètres)
2. Construit le nom de la branche au fil de la frappe : préfixe, numéro de ticket et titre
3. Vérifie le nom selon les règles de git et signale les caractères que git refuserait
4. Préfixes feature, bugfix, hotfix, release et task, plus les vôtres
5. Formats de titre : kebab-case, snake_case ou PascalCase
6. Séparateurs au choix : / _ - ou .
7. Entrée copie et ferme, Ctrl+C copie et laisse BeNGy ouvert, Échap ferme sans copier
8. Reste dans la zone de notification ; lancement au démarrage de Windows en option
9. Suit votre thème clair ou sombre et votre couleur d’accentuation
10. 39 langues d’interface ; l’arabe, l’hébreu, le persan et l’ourdou s’affichent de droite à gauche
11. Aucun compte, aucune télémétrie, aucun accès réseau

## Search terms

1. nom de branche git
2. générateur de noms de branche
3. git
4. outils de développement
5. ticket jira
6. raccourci clavier
7. presse-papiers

## Screenshots

In [store-screenshots/fr/](../store-screenshots/fr/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | Appuyez sur Ctrl+Shift+B dans n’importe quelle application : BeNGy s’ouvre en haut de l’écran. |
| `2-branch-name-dark.png` | Saisissez un numéro de ticket et un titre. Le nom de la branche se construit au fil de la frappe ; Entrée le copie. |
| `3-git-rules-light.png` | Vérifié selon les règles de git : BeNGy signale les caractères que git refuserait. |
| `4-settings-dark.png` | Choisissez vos préfixes, le format du titre, les séparateurs, le raccourci et le thème. |
| `5-settings-light.png` | Langue, thème clair ou sombre et lancement au démarrage de Windows. |
