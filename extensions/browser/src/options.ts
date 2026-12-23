import { branchName, problemsWith } from '../../vscode/src/naming.ts';
import { onlyUsable, resolveSettings, type Settings } from '../../vscode/src/settings.ts';
import { loadSettings, saveSettings } from './storage.ts';
import { problemTexts, text, translatePage } from './texts.ts';

const element = <T extends HTMLElement>(id: string) => document.getElementById(id) as T;
const prefixes = element<HTMLTextAreaElement>('prefixes');
const defaultPrefix = element<HTMLSelectElement>('defaultPrefix');
const titleFormat = element<HTMLSelectElement>('titleFormat');
const prefixTicketSeparator = element<HTMLInputElement>('prefixTicketSeparator');
const ticketTitleSeparator = element<HTMLInputElement>('ticketTitleSeparator');
const message = element('message');

async function start(): Promise<void> {
    translatePage();
    const texts = problemTexts();
    const settings = await loadSettings();

    prefixes.value = settings.prefixes.join('\n');
    titleFormat.value = settings.titleFormat;
    prefixTicketSeparator.value = settings.prefixTicketSeparator;
    ticketTitleSeparator.value = settings.ticketTitleSeparator;

    const show = (current: Settings) => {
        defaultPrefix.replaceChildren(...current.prefixes.map(value => new Option(value, value)));
        defaultPrefix.value = current.defaultPrefix;
        const example = branchName({ prefix: current.defaultPrefix, ticket: 'PROJ-123', title: 'Add user login' }, current);
        element<HTMLOutputElement>('name').value = example;
        message.textContent = problemsWith(example, texts).join(text('Validation_ErrorSeparator'));
    };

    show(settings);
    element('form').addEventListener('submit', event => event.preventDefault());
    element('form').addEventListener('input', () => {
        const current = entered();
        show(current);
        void saveSettings(current);
    });
}

function entered(): Settings {
    const lines = [...new Set(prefixes.value.split(/[\n,]/).map(line => line.trim()).filter(Boolean))];
    return resolveSettings(onlyUsable({
        prefixes: lines,
        defaultPrefix: lines.includes(defaultPrefix.value) ? defaultPrefix.value : lines[0],
        titleFormat: titleFormat.value,
        prefixTicketSeparator: prefixTicketSeparator.value,
        ticketTitleSeparator: ticketTitleSeparator.value,
    }), {});
}

void start();
