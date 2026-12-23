import { readdirSync, readFileSync } from 'node:fs';

const resources = new URL('../../../src/BeNGy.Core/Resources/', import.meta.url);

/** The app's texts the extension shows too; their translations stay in one place. */
const fromApp = [
    'Common_Settings', 'Palette_PrefixPicker', 'Palette_TicketNumber', 'Palette_BranchTitle',
    'Copy_Copy', 'Copy_Copied', 'Copy_Failed',
    'Settings_Prefixes', 'Settings_DefaultPrefix', 'Settings_TitleFormat', 'Settings_PrefixTicketSeparator', 'Settings_TicketTitleSeparator',
    'Validation_Empty', 'Validation_InvalidChars', 'Validation_Space', 'Validation_ListSeparator', 'Validation_ErrorSeparator',
    'Validation_ConsecutiveDots', 'Validation_ReflogSequence', 'Validation_DotEdge', 'Validation_SlashEdge',
    'Validation_ConsecutiveSlashes', 'Validation_LockSuffix',
];

/** texts.json's, in its order. */
const own = ['description', 'openInApp', 'nothingFound'];

/** Browsers' names where they aren't the app's. Some know Norwegian as "no", some as "nb". */
const browserNames = { pt: ['pt_BR', 'pt_PT'], nb: ['nb', 'no'], 'zh-Hans': ['zh_CN'], 'zh-Hant': ['zh_TW'] };

/**
 * _locales: for each language the messages.json of the extension.
 * @returns {Record<string, Record<string, { message: string }>>}
 */
export function locales() {
    const texts = JSON.parse(readFileSync(new URL('../texts.json', import.meta.url), 'utf8'));
    const result = {};
    for (const file of readdirSync(resources)) {
        const language = file.match(/^Strings(?:\.(.+))?\.resx$/);
        if (!language) continue;
        const name = language[1] ?? 'en';
        const app = readResources(new URL(file, resources));
        const messages = {};
        own.forEach((key, index) => messages[key] = { message: required(texts[name]?.[index], key, name) });
        for (const key of fromApp) messages[key] = { message: required(app[key], key, name) };
        for (const browserName of browserNames[name] ?? [name]) result[browserName] = messages;
    }
    return result;
}

function required(text, key, language) {
    if (!text) throw new Error(`${language} has no ${key}`);
    return text;
}

function readResources(file) {
    const texts = {};
    for (const [, key, value] of readFileSync(file, 'utf8').matchAll(/<data name="([^"]+)"[^>]*>\s*<value>([^<]*)<\/value>/g))
        texts[key] = value.replace(/&(lt|gt|quot|apos|amp);/g, (_, entity) => ({ lt: '<', gt: '>', quot: '"', apos: "'", amp: '&' })[entity]);
    return texts;
}
