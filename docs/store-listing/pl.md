# Microsoft Store listing: Polski (Polish)

Partner Center language: `pl`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
Nazwy gałęzi git na jeden skrót klawiszowy. Naciśnij Ctrl+Shift+B w dowolnej aplikacji, wpisz numer zgłoszenia i tytuł, a potem skopiuj nazwę gałęzi, którą git zaakceptuje.
```

## Description

```text
BeNGy to mała aplikacja dla Windows w obszarze powiadomień, przeznaczona dla programistów, którzy dla każdego zgłoszenia tworzą osobną gałąź git.

Naciśnij Ctrl+Shift+B w dowolnej aplikacji. BeNGy otworzy się z kursorem w polu zgłoszenia. Wybierz prefiks, wpisz numer zgłoszenia i tytuł zwykłym zdaniem, a nazwa gałęzi powstaje w trakcie pisania: feature/PROJ-1234_add-user-login. Naciśnij Enter, aby ją skopiować i zamknąć BeNGy, a potem wklej ją tam, gdzie tworzysz gałąź.

Nazwa jest sprawdzana według reguł git już w trakcie pisania. Jeśli git by ją odrzucił, BeNGy wskaże znaki, które sprawiają problem.

Dopasuj nazwy do konwencji swojego zespołu:
• Prefiksy: feature, bugfix, hotfix, release i task są wbudowane. Dodaj własne i usuń te, których nie używasz.
• Format tytułu: kebab-case, snake_case lub PascalCase.
• Separatory między prefiksem, zgłoszeniem i tytułem: / _ - lub .

BeNGy czeka cicho w obszarze powiadomień i zawsze działa tylko jedna jego instancja. Włącz „Uruchamiaj razem z systemem Windows”, a BeNGy będzie gotowy zaraz po zalogowaniu. Dostosowuje się do jasnego lub ciemnego motywu i koloru akcentu Windows, a w ustawieniach możesz nagrać inny skrót.

BeNGy jest dostępny w 39 językach. Używa języka Windows, a w ustawieniach możesz wybrać inny.

Bez konta, bez telemetrii, bez żądań sieciowych. Twoje ustawienia zostają na Twoim komputerze.

BeNGy jest darmowy i ma otwarty kod źródłowy: https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy mówi teraz w 39 językach. Używa języka Windows. Aby wybrać inny, otwórz Ustawienia > Wygląd > Język i uruchom BeNGy ponownie; języki Twojego Windows są na początku listy. Po arabsku, hebrajsku, persku i w urdu okno jest ułożone od prawej do lewej. Nazwy gałęzi są takie same w każdym języku.

BeNGy działa teraz natywnie na komputerach z Windows i procesorem Arm.

Naprawiono: jeśli wersja ze sklepu Microsoft Store i wersja z instalatora miały włączone „Uruchamiaj razem z systemem Windows”, okno BeNGy otwierało się przy każdym logowaniu. Już tak nie jest.

Naprawiono też: przy wychodzeniu z ustawień program mógł się sam zamknąć, a jego ikona nie wracała do obszaru powiadomień po ponownym uruchomieniu paska zadań Windows.
```

## Product features

1. Otwiera się z dowolnej aplikacji globalnym skrótem (domyślnie Ctrl+Shift+B, zmienisz go w ustawieniach)
2. Składa nazwę gałęzi w trakcie pisania: prefiks, numer zgłoszenia i tytuł
3. Sprawdza nazwę według reguł git i wskazuje znaki, które git by odrzucił
4. Prefiksy feature, bugfix, hotfix, release i task oraz Twoje własne
5. Formaty tytułu: kebab-case, snake_case lub PascalCase
6. Wybór separatorów: / _ - lub .
7. Enter kopiuje i zamyka, Ctrl+C kopiuje i zostawia BeNGy otwarty, Esc zamyka bez kopiowania
8. Działa w obszarze powiadomień; może uruchamiać się razem z Windows
9. Dostosowuje się do jasnego lub ciemnego motywu i koloru akcentu
10. 39 języków interfejsu; arabski, hebrajski, perski i urdu od prawej do lewej
11. Bez konta, bez telemetrii, bez dostępu do sieci

## Search terms

1. nazwa gałęzi git
2. generator nazw gałęzi
3. git
4. narzędzia programisty
5. zgłoszenie jira
6. skrót klawiszowy
7. schowek

## Screenshots

In [store-screenshots/pl/](../store-screenshots/pl/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | Naciśnij Ctrl+Shift+B w dowolnej aplikacji, a BeNGy otworzy się u góry ekranu. |
| `2-branch-name-dark.png` | Wpisz numer zgłoszenia i tytuł. Nazwa gałęzi powstaje w trakcie pisania; Enter ją kopiuje. |
| `3-git-rules-light.png` | Sprawdzane według reguł git: BeNGy wskazuje znaki, które git by odrzucił. |
| `4-settings-dark.png` | Wybierz prefiksy, format tytułu, separatory, skrót i motyw. |
| `5-settings-light.png` | Język, jasny lub ciemny motyw i uruchamianie razem z Windows. |
