import { branchName, problemsWith } from '../../vscode/src/naming.ts';
import { appLink } from './link.ts';
import { collectPage } from './page.ts';
import { loadSettings } from './storage.ts';
import { problemTexts, text, translatePage } from './texts.ts';
import { readTicket, type Ticket } from './ticket.ts';

const element = <T extends HTMLElement>(id: string) => document.getElementById(id) as T;
const prefix = element<HTMLSelectElement>('prefix');
const ticket = element<HTMLInputElement>('ticket');
const title = element<HTMLInputElement>('title');
const name = element<HTMLOutputElement>('name');
const message = element('message');
const copy = element<HTMLButtonElement>('copy');

async function start(): Promise<void> {
    translatePage();
    const [settings, tab] = await Promise.all([loadSettings(), activeTab()]);
    const found = await ticketOn(tab);
    const texts = problemTexts();

    prefix.replaceChildren(...settings.prefixes.map(value => new Option(value, value)));
    ticket.value = found.ticket;
    title.value = found.title;

    const input = () => ({ prefix: prefix.value, ticket: ticket.value, title: title.value });
    const show = () => {
        name.value = branchName(input(), settings);
        const problems = name.value ? problemsWith(name.value, texts) : [];
        message.textContent = name.value ? problems.join(text('Validation_ErrorSeparator')) : text('nothingFound');
        copy.disabled = !name.value || problems.length > 0;
        copy.textContent = text('Copy_Copy');
    };
    const copyName = async () => {
        if (!copy.disabled) copy.textContent = text(await writeToClipboard(name.value) ? 'Copy_Copied' : 'Copy_Failed');
    };

    element('form').addEventListener('input', show);
    element('form').addEventListener('submit', event => {
        event.preventDefault();
        void copyName();
    });
    element('settings').addEventListener('click', () => void chrome.runtime.openOptionsPage());
    element('open').addEventListener('click', () => void openInApp(tab, appLink(input())));

    show();
    (found.ticket ? title : ticket).focus();
    title.setSelectionRange(0, 0);   // a long title is read from its start
    await copyName();
}

async function activeTab(): Promise<chrome.tabs.Tab | undefined> {
    const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
    return tab;
}

async function ticketOn(tab: chrome.tabs.Tab | undefined): Promise<Ticket> {
    const nothing = { ticket: '', title: '' };
    if (tab?.id === undefined) return nothing;
    try {
        const [result] = await chrome.scripting.executeScript({ target: { tabId: tab.id }, func: collectPage });
        return result?.result ? readTicket(result.result) : nothing;
    } catch {
        return nothing;   // the browser's own pages and its store let no extension in
    }
}

/**
 * The name is copied without a click, and a popup that has only just opened may not
 * have the focus the clipboard API wants; the older command does without it.
 */
async function writeToClipboard(value: string): Promise<boolean> {
    try {
        await navigator.clipboard.writeText(value);
        return true;
    } catch {
        const area = document.body.appendChild(document.createElement('textarea'));
        const focused = document.activeElement as HTMLElement | null;
        area.value = value;
        area.select();
        const copied = document.execCommand('copy');
        area.remove();
        focused?.focus();
        return copied;
    }
}

/** In the page's own tab: the browser asks there and the page stays as it is. */
async function openInApp(tab: chrome.tabs.Tab | undefined, link: string): Promise<void> {
    if (tab?.id === undefined) await chrome.tabs.create({ url: link });
    else await chrome.tabs.update(tab.id, { url: link });
}

void start();
