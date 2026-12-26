# Microsoft Store listing: Norsk bokmål (Norwegian Bokmål)

Partner Center language: `nb`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
Git-grennavn, én hurtigtast unna. Trykk Ctrl+Shift+B i hvilken som helst app, skriv saksnummer og tittel, og kopier et grennavn som git godtar.
```

## Description

```text
BeNGy er en liten Windows-app i systemstatusfeltet for utviklere som lager en git-gren for hver sak.

Trykk Ctrl+Shift+B i hvilken som helst app. BeNGy åpnes med markøren i saksfeltet. Velg et prefiks, skriv saksnummeret og en tittel som en vanlig setning, så bygges grennavnet mens du skriver: feature/PROJ-1234_add-user-login. Trykk Enter for å kopiere det og lukke BeNGy, og lim det inn der du lager grenen.

Navnet kontrolleres mot gits regler mens du skriver. Hvis git ville avvist det, viser BeNGy hvilke tegn som er problemet.

Tilpass navnene til konvensjonene i teamet ditt:
• Prefikser: feature, bugfix, hotfix, release og task er innebygd. Legg til dine egne, og fjern dem du ikke bruker.
• Tittelformat: kebab-case, snake_case eller PascalCase.
• Skilletegn mellom prefiks, sak og tittel: / _ - eller .

BeNGy venter stille i systemstatusfeltet, og det kjører bare én forekomst om gangen. Slå på «Start med Windows», så er den klar med en gang du logger på. Den følger det lyse eller mørke temaet ditt og uthevingsfargen i Windows, og i Innstillinger kan du ta opp en annen hurtigtast.

BeNGy finnes på 39 språk. Den bruker språket i Windows, og i Innstillinger kan du velge et annet.

Ingen konto, ingen telemetri, ingen nettverksforespørsler. Innstillingene dine blir værende på PC-en din.

BeNGy er gratis og har åpen kildekode: https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy snakker nå 39 språk. Den bruker språket i Windows. Vil du velge et annet, åpner du Innstillinger > Utseende > Språk og starter BeNGy på nytt; språkene i Windows står øverst i listen. På arabisk, hebraisk, persisk og urdu er vinduet ordnet fra høyre mot venstre. Grennavn er de samme på alle språk.

BeNGy kjører nå direkte på Windows-PC-er med Arm-prosessor, uten emulering.

Rettet: Hvis både versjonen fra Microsoft Store og versjonen fra installasjonsprogrammet hadde «Start med Windows» slått på, åpnet BeNGy-vinduet seg hver gang du logget på. Det skjer ikke lenger.

Også rettet: BeNGy kunne lukke seg av seg selv når du gikk ut av Innstillinger, og ikonet kom ikke tilbake i systemstatusfeltet når oppgavelinjen i Windows startet på nytt.
```

## Product features

1. Åpnes fra hvilken som helst app med en global hurtigtast (Ctrl+Shift+B som standard, kan endres i Innstillinger)
2. Bygger grennavnet mens du skriver: prefiks, saksnummer og tittel
3. Kontrollerer navnet mot gits regler og peker ut tegnene git ville avvist
4. Prefiksene feature, bugfix, hotfix, release og task, pluss dine egne
5. Tittelformater: kebab-case, snake_case eller PascalCase
6. Velg skilletegn: / _ - eller .
7. Enter kopierer og lukker, Ctrl+C kopierer og lar BeNGy være åpen, Esc lukker uten å kopiere
8. Bor i systemstatusfeltet; kan starte med Windows
9. Følger det lyse eller mørke temaet og uthevingsfargen din
10. 39 språk i grensesnittet; arabisk, hebraisk, persisk og urdu fra høyre mot venstre
11. Ingen konto, ingen telemetri, ingen nettverkstilgang

## Search terms

1. git grennavn
2. grennavngenerator
3. git
4. utviklerverktøy
5. jira sak
6. hurtigtast
7. utklippstavle

## Screenshots

In [store-screenshots/nb/](../store-screenshots/nb/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | Trykk Ctrl+Shift+B i hvilken som helst app, så åpnes BeNGy øverst på skjermen. |
| `2-branch-name-dark.png` | Skriv saksnummer og tittel. Grennavnet bygges mens du skriver; Enter kopierer det. |
| `3-git-rules-light.png` | Kontrollert mot gits regler: BeNGy viser tegnene git ville avvist. |
| `4-settings-dark.png` | Velg prefikser, tittelformat, skilletegn, hurtigtast og tema. |
| `5-settings-light.png` | Språk, lyst eller mørkt tema og Start med Windows. |
