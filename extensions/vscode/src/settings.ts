export interface Settings {
    prefixes: string[];
    defaultPrefix: string;
    titleFormat: string;
    prefixTicketSeparator: string;
    ticketTitleSeparator: string;
}

/** The app's defaults (PreferenceKeys in src/BeNGy.Core), and package.json's. */
export const defaults: Readonly<Settings> = {
    prefixes: ['feature', 'bugfix', 'hotfix', 'release', 'task'],
    defaultPrefix: 'feature',
    titleFormat: 'kebab-case',
    prefixTicketSeparator: '/',
    ticketTitleSeparator: '_',
};

/** What was set in VS Code comes first, then the installed app's settings, then the defaults. */
export function resolveSettings(own: Partial<Settings>, app: Partial<Settings>): Settings {
    const settings = { ...defaults, ...app, ...own };
    const others = settings.prefixes.filter(prefix => prefix !== settings.defaultPrefix);
    return { ...settings, prefixes: [settings.defaultPrefix, ...others] };
}

/** What settings.json holds can be of any kind: keeps the values that can be used. */
export function onlyUsable(values: Record<string, unknown>): Partial<Settings> {
    const usable: Partial<Settings> = {};
    for (const key of ['defaultPrefix', 'titleFormat', 'prefixTicketSeparator', 'ticketTitleSeparator'] as const) {
        const value = values[key];
        if (typeof value === 'string') usable[key] = value;
    }
    if (Array.isArray(values.prefixes)) {
        const prefixes = values.prefixes.filter((prefix): prefix is string => typeof prefix === 'string' && prefix.trim() !== '');
        if (prefixes.length > 0) usable.prefixes = prefixes;
    }
    return usable;
}
