import assert from 'node:assert/strict';
import { test } from 'node:test';
import { locales } from '../scripts/locales.mjs';

const all = locales();

test('every language of the app is there, under the name browsers use', () => {
    assert.equal(Object.keys(all).length, 41);   // 39, Portuguese and Norwegian under two names each
    for (const name of ['en', 'uk', 'pt_BR', 'pt_PT', 'zh_CN', 'zh_TW', 'nb', 'no']) assert.ok(all[name], name);
});

for (const [name, messages] of Object.entries(all))
    test(`${name} has every text`, () => {
        assert.deepEqual(Object.keys(messages), Object.keys(all.en));
        for (const [key, { message }] of Object.entries(messages)) assert.ok(message.trim(), key);
        assert.ok(messages.description.message.length <= 132, 'the Chrome Web Store takes 132 characters');
        // Chrome reads "$name$" in a message as a placeholder.
        for (const { message } of Object.values(messages)) assert.ok(!message.includes('$'), message);
    });

test('a text of the app and a text of its own', () => {
    assert.equal(all.uk.Copy_Copy.message, 'Копіювати');
    assert.equal(all.uk.openInApp.message, 'Відкрити в BeNGy');
    assert.equal(all.en.Validation_InvalidChars.message, 'Invalid characters: {0}');
});
