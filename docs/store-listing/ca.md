# Microsoft Store listing: Català (Catalan)

Partner Center language: `ca`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
Noms de branques de git a una drecera de distància. Premeu Ctrl+Shift+B en qualsevol aplicació, escriviu el número del tiquet i un títol, i copieu un nom de branca que git acceptarà.
```

## Description

```text
BeNGy és una aplicació petita per al Windows a l’àrea de notificació, pensada per als desenvolupadors que creen una branca de git per a cada tiquet.

Premeu Ctrl+Shift+B en qualsevol aplicació. BeNGy s’obre amb el cursor al camp del tiquet. Trieu un prefix, escriviu el número del tiquet i un títol com una frase normal, i el nom de la branca es construeix mentre escriviu: feature/PROJ-1234_add-user-login. Premeu Enter per copiar-lo i tancar BeNGy, i enganxeu-lo allà on creeu la branca.

El nom es comprova amb les regles de git mentre escriviu. Si és un nom que git rebutjaria, BeNGy indica quins caràcters són el problema.

Adapteu els noms a les convencions del vostre equip:
• Prefixos: feature, bugfix, hotfix, release i task ja hi són. Afegiu-hi els vostres i traieu els que no feu servir.
• Format del títol: kebab-case, snake_case o PascalCase.
• Separadors entre el prefix, el tiquet i el títol: / _ - o .

BeNGy espera en silenci a l’àrea de notificació, i només se n’executa una instància alhora. Activeu «Inicia amb el Windows» perquè estigui a punt tan bon punt inicieu la sessió. Segueix el tema clar o fosc i el color d’èmfasi del Windows, i a la Configuració podeu enregistrar una altra drecera.

BeNGy està disponible en 39 llengües. Fa servir la llengua del Windows, i a la Configuració en podeu triar una altra.

Sense compte, sense telemetria, sense sol·licituds de xarxa. La vostra configuració es queda al vostre ordinador.

BeNGy és gratuït i de codi obert: https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy ara parla 39 llengües. Fa servir la llengua del Windows. Per triar-ne una altra, obriu Configuració > Aparença > Llengua i reinicieu BeNGy; les llengües del vostre Windows apareixen al principi de la llista. En àrab, hebreu, persa i urdú, la finestra es disposa de dreta a esquerra. Els noms de les branques no canvien amb la llengua.

BeNGy ara s’executa de manera nativa als ordinadors amb Windows i processador Arm.

Corregit: si tant la versió de la Microsoft Store com la de l’instal·lador tenien activat «Inicia amb el Windows», la finestra de BeNGy s’obria cada vegada que iniciàveu la sessió. Ja no passa.

També corregit: BeNGy es podia tancar tot sol en sortir de la Configuració, i la seva icona no tornava a l’àrea de notificació quan es reiniciava la barra de tasques del Windows.
```

## Product features

1. S’obre des de qualsevol aplicació amb una drecera global (Ctrl+Shift+B per defecte, es pot canviar a la Configuració)
2. Construeix el nom de la branca mentre escriviu: prefix, número del tiquet i títol
3. Comprova el nom amb les regles de git i assenyala els caràcters que git rebutjaria
4. Prefixos feature, bugfix, hotfix, release i task, i també els vostres
5. Formats del títol: kebab-case, snake_case o PascalCase
6. Trieu els separadors: / _ - o .
7. Enter copia i tanca, Ctrl+C copia i deixa BeNGy obert, Esc tanca sense copiar
8. Viu a l’àrea de notificació; es pot iniciar amb el Windows
9. Segueix el tema clar o fosc i el color d’èmfasi
10. 39 llengües d’interfície; l’àrab, l’hebreu, el persa i l’urdú de dreta a esquerra
11. Sense compte, sense telemetria, sense accés a la xarxa

## Search terms

1. nom de branca git
2. generador de noms de branca
3. git
4. eines per a desenvolupadors
5. tiquet jira
6. drecera de teclat
7. porta-retalls

## Screenshots

In [store-screenshots/ca/](../store-screenshots/ca/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | Premeu Ctrl+Shift+B en qualsevol aplicació i BeNGy s’obre a la part de dalt de la pantalla. |
| `2-branch-name-dark.png` | Escriviu el número del tiquet i un títol. El nom de la branca es construeix mentre escriviu; Enter el copia. |
| `3-git-rules-light.png` | Comprovat amb les regles de git: BeNGy indica els caràcters que git rebutjaria. |
| `4-settings-dark.png` | Trieu els prefixos, el format del títol, els separadors, la drecera i el tema. |
| `5-settings-light.png` | Llengua, tema clar o fosc i Inicia amb el Windows. |
