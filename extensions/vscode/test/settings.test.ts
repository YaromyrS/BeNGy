import assert from 'node:assert/strict';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { after, test } from 'node:test';
import { appSettingsPath, readAppSettings } from '../src/appSettings';
import { defaults, onlyUsable, resolveSettings } from '../src/settings';

const folder = mkdtempSync(join(tmpdir(), 'bengy-'));
after(() => rmSync(folder, { recursive: true, force: true }));

function file(content: string): string {
    const path = join(folder, `${Math.random()}.json`);
    writeFileSync(path, content);
    return path;
}

test('the settings of the Linux and macOS app', () => {
    const path = file('{ "default_prefix": "task", "title_format": "snake_case", "prefix_ticket_separator": "_", "ticket_title_separator": "/", "branch_prefixes": "task, fix,,task" }');
    assert.deepEqual(readAppSettings(path), {
        defaultPrefix: 'task', titleFormat: 'snake_case', prefixTicketSeparator: '_', ticketTitleSeparator: '/', prefixes: ['task', 'fix'],
    });
});

test('the settings of the Windows app are one level deeper', () =>
    assert.deepEqual(readAppSettings(file('{ "": { "title_format": "PascalCase" } }')), { titleFormat: 'PascalCase' }));

for (const content of ['', '{', '[]', 'null', '"text"', '{ "": 5 }', '{ "default_prefix": 5, "branch_prefixes": "," }'])
    test(`a damaged file counts as no settings: ${JSON.stringify(content)}`, () =>
        assert.deepEqual(readAppSettings(file(content)), {}));

test('no file, no settings', () => assert.deepEqual(readAppSettings(join(folder, 'missing')), {}));

test('VS Code comes before the app, the app before the defaults', () =>
    assert.deepEqual(
        resolveSettings({ titleFormat: 'PascalCase' }, { titleFormat: 'snake_case', prefixTicketSeparator: '-' }),
        { ...defaults, titleFormat: 'PascalCase', prefixTicketSeparator: '-' }));

test('an empty separator is a choice, not a missing value', () =>
    assert.equal(resolveSettings({ ticketTitleSeparator: '' }, {}).ticketTitleSeparator, ''));

test('values of the wrong kind in settings.json are left out', () =>
    assert.deepEqual(
        onlyUsable({ prefixes: 'feature', defaultPrefix: 5, titleFormat: null, ticketTitleSeparator: '-', prefixTicketSeparator: undefined }),
        { ticketTitleSeparator: '-' }));

test('prefixes that are no text, or empty, are left out', () =>
    assert.deepEqual(onlyUsable({ prefixes: ['a', 5, ' ', 'b'] }), { prefixes: ['a', 'b'] }));

test('without any usable prefix the others stay', () => assert.deepEqual(onlyUsable({ prefixes: [5] }), {}));

test('the default prefix is always among the prefixes, and first', () => {
    assert.deepEqual(resolveSettings({ defaultPrefix: 'hotfix' }, {}).prefixes, ['hotfix', 'feature', 'bugfix', 'release', 'task']);
    assert.deepEqual(resolveSettings({ defaultPrefix: 'mine', prefixes: ['a'] }, {}).prefixes, ['mine', 'a']);
});

test('where each system keeps the app settings', () => {
    assert.equal(appSettingsPath('win32', { LOCALAPPDATA: 'C:\\L' }, 'C:\\U')?.replaceAll('/', '\\'),
        'C:\\L\\YaromyrS\\YaromyrS.BeNGy\\Settings\\preferences.dat');
    assert.equal(appSettingsPath('darwin', {}, '/U')?.replaceAll('\\', '/'), '/U/Library/Application Support/BeNGy/settings.json');
    assert.equal(appSettingsPath('linux', {}, '/U')?.replaceAll('\\', '/'), '/U/.config/bengy/settings.json');
    assert.equal(appSettingsPath('linux', { XDG_CONFIG_HOME: '/X' }, '/U')?.replaceAll('\\', '/'), '/X/bengy/settings.json');
    assert.equal(appSettingsPath('linux', { XDG_CONFIG_HOME: 'relative' }, '/U')?.replaceAll('\\', '/'), '/U/.config/bengy/settings.json');
    assert.equal(appSettingsPath('win32', {}, 'C:\\U'), undefined);
});
