# Microsoft Store listing: Svenska (Swedish)

Partner Center language: `sv`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
Git-grennamn, ett kortkommando bort. Tryck på Ctrl+Shift+B i valfri app, skriv ärendenummer och titel och kopiera ett grennamn som git godtar.
```

## Description

```text
BeNGy är en liten Windows-app i meddelandefältet för utvecklare som skapar en git-gren för varje ärende.

Tryck på Ctrl+Shift+B i valfri app. BeNGy öppnas med markören i ärendefältet. Välj ett prefix, skriv ärendenumret och en titel som en vanlig mening, så byggs grennamnet upp medan du skriver: feature/PROJ-1234_add-user-login. Tryck på Enter för att kopiera det och stänga BeNGy, och klistra sedan in det där du skapar grenen.

Namnet kontrolleras mot gits regler medan du skriver. Om git skulle avvisa det visar BeNGy vilka tecken som är problemet.

Anpassa namnen efter ditt teams konventioner:
• Prefix: feature, bugfix, hotfix, release och task finns redan. Lägg till egna och ta bort dem du inte använder.
• Titelformat: kebab-case, snake_case eller PascalCase.
• Avgränsare mellan prefix, ärende och titel: / _ - eller .

BeNGy väntar tyst i meddelandefältet, och det körs bara en instans åt gången. Slå på ”Starta med Windows” så är den redo direkt när du loggar in. Den följer ditt ljusa eller mörka tema och Windows accentfärg, och i Inställningar kan du spela in ett annat kortkommando.

BeNGy finns på 39 språk. Den använder Windows språk, och i Inställningar kan du välja ett annat.

Inget konto, ingen telemetri, inga nätverksanrop. Dina inställningar stannar på din dator.

BeNGy är gratis och har öppen källkod: https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy talar nu 39 språk. Den använder Windows språk. Om du vill välja ett annat öppnar du Inställningar > Utseende > Språk och startar om BeNGy; språken i ditt Windows står överst i listan. På arabiska, hebreiska, persiska och urdu är fönstret ordnat från höger till vänster. Grennamnen är desamma på alla språk.

BeNGy körs nu direkt på Windows-datorer med Arm-processor, utan emulering.

Åtgärdat: om både versionen från Microsoft Store och versionen från installationsprogrammet hade ”Starta med Windows” påslaget öppnades BeNGy-fönstret varje gång du loggade in. Det gör det inte längre.

Även åtgärdat: BeNGy kunde stängas av sig själv när du lämnade Inställningar, och ikonen kom inte tillbaka i meddelandefältet när aktivitetsfältet i Windows startades om.
```

## Product features

1. Öppnas från valfri app med ett globalt kortkommando (Ctrl+Shift+B som standard, kan ändras i Inställningar)
2. Bygger grennamnet medan du skriver: prefix, ärendenummer och titel
3. Kontrollerar namnet mot gits regler och pekar ut tecknen som git skulle avvisa
4. Prefixen feature, bugfix, hotfix, release och task, plus dina egna
5. Titelformat: kebab-case, snake_case eller PascalCase
6. Välj avgränsare: / _ - eller .
7. Enter kopierar och stänger, Ctrl+C kopierar och låter BeNGy vara öppen, Esc stänger utan att kopiera
8. Bor i meddelandefältet; kan starta med Windows
9. Följer ditt ljusa eller mörka tema och din accentfärg
10. 39 gränssnittsspråk; arabiska, hebreiska, persiska och urdu från höger till vänster
11. Inget konto, ingen telemetri, ingen nätverksåtkomst

## Search terms

1. git grennamn
2. grennamnsgenerator
3. git
4. utvecklarverktyg
5. jira ärende
6. kortkommando
7. urklipp

## Screenshots

In [store-screenshots/sv/](../store-screenshots/sv/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | Tryck på Ctrl+Shift+B i valfri app så öppnas BeNGy högst upp på skärmen. |
| `2-branch-name-dark.png` | Skriv ärendenummer och titel. Grennamnet byggs upp medan du skriver; Enter kopierar det. |
| `3-git-rules-light.png` | Kontrollerat mot gits regler: BeNGy visar tecknen som git skulle avvisa. |
| `4-settings-dark.png` | Välj prefix, titelformat, avgränsare, kortkommando och tema. |
| `5-settings-light.png` | Språk, ljust eller mörkt tema och Starta med Windows. |
