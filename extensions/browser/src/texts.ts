import { englishProblems } from '../../vscode/src/naming.ts';

export function text(key: string): string {
    return chrome.i18n.getMessage(key);
}

/** Fills in the page's texts and turns it around for Arabic, Hebrew, Persian and Urdu. */
export function translatePage(): void {
    document.documentElement.lang = chrome.i18n.getUILanguage();
    document.documentElement.dir = text('@@bidi_dir');
    for (const element of document.querySelectorAll<HTMLElement>('[data-text]')) element.textContent = text(element.dataset.text!);
    for (const element of document.querySelectorAll<HTMLElement>('[data-label]')) {
        element.title = text(element.dataset.label!);
        element.ariaLabel = element.title;
    }
}

export function problemTexts(): typeof englishProblems {
    const keys = Object.keys(englishProblems) as (keyof typeof englishProblems)[];
    return Object.fromEntries(keys.map(key => [key, text(key)])) as typeof englishProblems;
}
