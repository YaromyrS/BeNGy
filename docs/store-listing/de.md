# Microsoft Store listing: Deutsch (German)

Partner Center language: `de`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
Git-Branch-Namen, nur eine Tastenkombination entfernt. Drücken Sie in einer beliebigen App Ctrl+Shift+B, geben Sie Ticketnummer und Titel ein und kopieren Sie einen Branch-Namen, den Git akzeptiert.
```

## Description

```text
BeNGy ist eine kleine Windows-App im Infobereich für Entwickler, die für jedes Ticket einen eigenen Git-Branch anlegen.

Drücken Sie in einer beliebigen App Ctrl+Shift+B. BeNGy öffnet sich mit dem Cursor im Ticketfeld. Wählen Sie ein Präfix, geben Sie die Ticketnummer und einen Titel als normalen Satz ein, und der Branch-Name entsteht während der Eingabe: feature/PROJ-1234_add-user-login. Drücken Sie Enter, um ihn zu kopieren und BeNGy zu schließen, und fügen Sie ihn dort ein, wo Sie den Branch anlegen.

Der Name wird schon während der Eingabe gegen die Regeln von Git geprüft. Würde Git ihn ablehnen, nennt BeNGy die Zeichen, die das Problem sind.

Passen Sie die Namen an die Konventionen Ihres Teams an:
• Präfixe: feature, bugfix, hotfix, release und task sind schon da. Fügen Sie eigene hinzu und entfernen Sie die, die Sie nicht brauchen.
• Titelformat: kebab-case, snake_case oder PascalCase.
• Trennzeichen zwischen Präfix, Ticket und Titel: / _ - oder .

BeNGy wartet still im Infobereich, und es läuft immer nur eine Instanz. Schalten Sie „Mit Windows starten“ ein, dann ist BeNGy nach der Anmeldung sofort bereit. Es folgt Ihrem hellen oder dunklen Design und der Akzentfarbe von Windows, und in den Einstellungen können Sie eine andere Tastenkombination aufnehmen.

BeNGy gibt es in 39 Sprachen. Es verwendet die Sprache von Windows, und in den Einstellungen können Sie eine andere wählen.

Kein Konto, keine Telemetrie, keine Netzwerkanfragen. Ihre Einstellungen bleiben auf Ihrem PC.

BeNGy ist kostenlos und Open Source: https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy spricht jetzt 39 Sprachen. Es verwendet die Sprache von Windows. Um eine andere zu wählen, öffnen Sie Einstellungen > Darstellung > Sprache und starten BeNGy neu; die Sprachen Ihres Windows stehen oben in der Liste. Auf Arabisch, Hebräisch, Persisch und Urdu ist das Fenster von rechts nach links aufgebaut. Branch-Namen bleiben in jeder Sprache gleich.

BeNGy läuft jetzt nativ auf Windows-PCs mit Arm-Prozessor.

Behoben: Waren die Version aus dem Microsoft Store und die Version aus dem Installationsprogramm beide auf „Mit Windows starten“ eingestellt, öffnete sich das BeNGy-Fenster bei jeder Anmeldung. Das passiert nicht mehr.

Ebenfalls behoben: BeNGy konnte sich beim Verlassen der Einstellungen von selbst schließen, und das Symbol kehrte nach einem Neustart der Windows-Taskleiste nicht in den Infobereich zurück.
```

## Product features

1. Öffnet sich aus jeder App mit einer globalen Tastenkombination (standardmäßig Ctrl+Shift+B, in den Einstellungen änderbar)
2. Setzt den Branch-Namen während der Eingabe zusammen: Präfix, Ticketnummer und Titel
3. Prüft den Namen gegen die Regeln von Git und zeigt die Zeichen, die Git ablehnen würde
4. Präfixe feature, bugfix, hotfix, release und task, dazu Ihre eigenen
5. Titelformate: kebab-case, snake_case oder PascalCase
6. Trennzeichen nach Wahl: / _ - oder .
7. Enter kopiert und schließt, Ctrl+C kopiert und lässt BeNGy offen, Esc schließt ohne Kopieren
8. Wohnt im Infobereich; startet auf Wunsch mit Windows
9. Folgt Ihrem hellen oder dunklen Design und Ihrer Akzentfarbe
10. 39 Sprachen; Arabisch, Hebräisch, Persisch und Urdu von rechts nach links
11. Kein Konto, keine Telemetrie, kein Netzwerkzugriff

## Search terms

1. Git-Branch-Name
2. Branch-Namen-Generator
3. git
4. Entwicklertools
5. Jira-Ticket
6. Tastenkombination
7. Zwischenablage

## Screenshots

In [store-screenshots/de/](../store-screenshots/de/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | Drücken Sie in einer beliebigen App Ctrl+Shift+B, und BeNGy öffnet sich oben auf dem Bildschirm. |
| `2-branch-name-dark.png` | Ticketnummer und Titel eingeben. Der Branch-Name entsteht während der Eingabe; Enter kopiert ihn. |
| `3-git-rules-light.png` | Geprüft nach den Regeln von Git: BeNGy nennt die Zeichen, die Git ablehnen würde. |
| `4-settings-dark.png` | Wählen Sie Präfixe, Titelformat, Trennzeichen, Tastenkombination und Design. |
| `5-settings-light.png` | Sprache, helles oder dunkles Design und „Mit Windows starten“. |
