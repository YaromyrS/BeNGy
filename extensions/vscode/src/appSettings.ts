import { readFileSync } from 'node:fs';
import { isAbsolute, join } from 'node:path';
import type { Settings } from './settings';

/**
 * Where the installed app keeps its settings, like SettingsFile in src/BeNGy.Core.
 * The Microsoft Store version has them inside its package, out of reach.
 */
export function appSettingsPath(platform: string, env: NodeJS.ProcessEnv, home: string): string | undefined {
    switch (platform) {
        case 'win32':
            return env.LOCALAPPDATA && join(env.LOCALAPPDATA, 'YaromyrS', 'YaromyrS.BeNGy', 'Settings', 'preferences.dat');
        case 'darwin':
            return join(home, 'Library', 'Application Support', 'BeNGy', 'settings.json');
        default: {
            const config = env.XDG_CONFIG_HOME;
            return join(config && isAbsolute(config) ? config : join(home, '.config'), 'bengy', 'settings.json');
        }
    }
}

/** Only what is there and makes sense; nothing for a missing or damaged file. */
export function readAppSettings(path: string): Partial<Settings> {
    let values: unknown;
    try {
        values = JSON.parse(readFileSync(path, 'utf8'));
    } catch {
        return {};   // no app, or its file is being written: the defaults do
    }
    // MAUI on Windows groups the values by store; the default one has no name.
    if (isObject(values) && '' in values) values = values[''];
    if (!isObject(values)) return {};

    const settings: Partial<Settings> = {};
    const { default_prefix, title_format, prefix_ticket_separator, ticket_title_separator, branch_prefixes } = values;
    if (typeof default_prefix === 'string') settings.defaultPrefix = default_prefix;
    if (typeof title_format === 'string') settings.titleFormat = title_format;
    if (typeof prefix_ticket_separator === 'string') settings.prefixTicketSeparator = prefix_ticket_separator;
    if (typeof ticket_title_separator === 'string') settings.ticketTitleSeparator = ticket_title_separator;
    if (typeof branch_prefixes === 'string') {
        const prefixes = [...new Set(branch_prefixes.split(',').map(prefix => prefix.trim()).filter(Boolean))];
        if (prefixes.length > 0) settings.prefixes = prefixes;
    }
    return settings;
}

function isObject(value: unknown): value is Record<string, unknown> {
    return typeof value === 'object' && value !== null && !Array.isArray(value);
}
