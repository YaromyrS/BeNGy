import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { branchName, problemsWith } from '../src/naming';

interface Example {
    prefix?: string; ticket: string; title: string; format?: string;
    prefixTicketSeparator?: string; ticketTitleSeparator?: string;
    name: string; problems?: string[];
}

// The app's own tests read the same file (tests/BeNGy.Tests/NamingExamplesTests.cs).
const file = join(__dirname, '../../../../tests/naming-examples.json');
const examples = JSON.parse(readFileSync(file, 'utf8')) as Example[];

test('there are examples', () => assert.ok(examples.length > 30));

for (const example of examples) {
    test(`${JSON.stringify(example.ticket)} ${JSON.stringify(example.title)} -> ${example.name}`, () => {
        const name = branchName(
            { prefix: example.prefix ?? 'feature', ticket: example.ticket, title: example.title },
            {
                titleFormat: example.format ?? 'kebab-case',
                prefixTicketSeparator: example.prefixTicketSeparator ?? '/',
                ticketTitleSeparator: example.ticketTitleSeparator ?? '_',
            });
        assert.equal(name, example.name);
        assert.deepEqual(problemsWith(name), example.problems ?? []);
    });
}
