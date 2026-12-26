# Microsoft Store listing: Español (Spanish)

Partner Center language: `es`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
Nombres de ramas de git a un atajo de distancia. Pulsa Ctrl+Shift+B en cualquier aplicación, escribe un número de ticket y un título, y copia un nombre de rama que git aceptará.
```

## Description

```text
BeNGy es una pequeña aplicación de la bandeja de Windows para desarrolladores que crean una rama de git por cada ticket.

Pulsa Ctrl+Shift+B en cualquier aplicación. BeNGy se abre con el cursor en el campo del ticket. Elige un prefijo, escribe el número de ticket y un título como una frase normal, y el nombre de la rama se forma mientras escribes: feature/PROJ-1234_add-user-login. Pulsa Enter para copiarlo y cerrar BeNGy, y pégalo donde crees la rama.

El nombre se comprueba con las reglas de git mientras escribes. Si git lo rechaza, BeNGy te indica qué caracteres causan el problema.

Adapta los nombres a las convenciones de tu equipo:
• Prefijos: feature, bugfix, hotfix, release y task vienen incluidos. Añade los tuyos y quita los que no uses.
• Formato del título: kebab-case, snake_case o PascalCase.
• Separadores entre el prefijo, el ticket y el título: / _ - o .

BeNGy espera discretamente en la bandeja del sistema, con una sola instancia a la vez. Activa «Iniciar con Windows» para tenerlo listo al iniciar sesión. Sigue tu tema claro u oscuro y el color de énfasis de Windows, y en la configuración puedes grabar otro atajo.

BeNGy está en 39 idiomas. Usa el idioma de Windows, y puedes elegir otro en la configuración.

Sin cuenta, sin telemetría, sin solicitudes de red. Tu configuración se queda en tu PC.

BeNGy es gratuito y de código abierto: https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy ahora habla 39 idiomas. Usa el idioma de Windows. Para elegir otro, ve a Configuración > Apariencia > Idioma y reinicia BeNGy; los idiomas de tu Windows aparecen al principio de la lista. En árabe, hebreo, persa y urdu, la ventana se muestra de derecha a izquierda. Los nombres de las ramas no cambian con el idioma.

BeNGy ahora se ejecuta de forma nativa en equipos Windows con procesador Arm.

Corregido: si tenías instaladas la versión de Microsoft Store y la del instalador, ambas con «Iniciar con Windows», la ventana de BeNGy se abría cada vez que iniciabas sesión. Ya no ocurre.

También corregido: BeNGy podía cerrarse solo al salir de la configuración, y su icono no volvía a la bandeja del sistema cuando se reiniciaba la barra de tareas de Windows.
```

## Product features

1. Se abre desde cualquier aplicación con un atajo global (Ctrl+Shift+B de forma predeterminada; cámbialo en la configuración)
2. Forma el nombre de la rama mientras escribes: prefijo, número de ticket y título
3. Comprueba el nombre con las reglas de git y señala los caracteres que git rechazaría
4. Prefijos feature, bugfix, hotfix, release y task, además de los tuyos
5. Formatos del título: kebab-case, snake_case o PascalCase
6. Elige los separadores: / _ - o .
7. Enter copia y cierra, Ctrl+C copia y deja BeNGy abierto, Esc cierra sin copiar
8. Vive en la bandeja del sistema; puede iniciarse con Windows
9. Sigue tu tema claro u oscuro y tu color de énfasis
10. 39 idiomas de interfaz; árabe, hebreo, persa y urdu de derecha a izquierda
11. Sin cuenta, sin telemetría, sin acceso a la red

## Search terms

1. nombre de rama git
2. generador de nombres de rama
3. git
4. herramientas de desarrollo
5. ticket de jira
6. atajo de teclado
7. portapapeles

## Screenshots

In [store-screenshots/es/](../store-screenshots/es/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | Pulsa Ctrl+Shift+B en cualquier aplicación y BeNGy se abre en la parte superior de la pantalla. |
| `2-branch-name-dark.png` | Escribe un número de ticket y un título. El nombre de la rama se forma mientras escribes; Enter lo copia. |
| `3-git-rules-light.png` | Comprobado con las reglas de git: BeNGy señala los caracteres que git rechazaría. |
| `4-settings-dark.png` | Elige tus prefijos, el formato del título, los separadores, el atajo y el tema. |
| `5-settings-light.png` | Idioma, tema claro u oscuro e inicio con Windows. |
