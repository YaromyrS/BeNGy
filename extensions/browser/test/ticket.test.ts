import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { cleanTitle, readTicket, type PageFacts } from '../src/ticket.ts';

function page(url: string, title: string, headings: string[] = [], more: Partial<PageFacts> = {}): PageFacts {
    return { url, title, headings, ticketTitles: [], selection: '', ...more };
}

// Addresses, tab titles and headings as the sites had them on 2026-12-23.
const pages: [string, PageFacts, string, string][] = [
    ['Jira Cloud',
        page('https://hibernate.atlassian.net/browse/HHH-1000', '[HHH-1000] varchar(xxx char) not supported on Oracle8i - Hibernate JIRA',
            ['varchar(xxx char) not supported on Oracle8i']),
        'HHH-1000', 'varchar xxx char not supported on Oracle8i'],
    ['Jira Server',
        page('https://issues.apache.org/jira/browse/KAFKA-1000', '[KAFKA-1000] Inbuilt consumer offset management feature for kakfa - ASF Jira'),
        'KAFKA-1000', 'Inbuilt consumer offset management feature for kakfa'],
    ['Jira board with a ticket open',
        page('https://acme.atlassian.net/jira/software/projects/PROJ/boards/1?selectedIssue=PROJ-7', 'PROJ board - Agile board - Jira',
            ['PROJ board'], { ticketTitles: ['Add user login'] }),
        'PROJ-7', 'Add user login'],
    ['YouTrack',
        page('https://youtrack.jetbrains.com/issue/KT-1000', 'Allow a semicolon after a class : KT-1000', ['Allow a semicolon after a class']),
        'KT-1000', 'Allow a semicolon after a class'],
    ['YouTrack without a heading',
        page('https://youtrack.jetbrains.com/issue/KT-1000/Allow-a-semicolon', 'Allow a semicolon after a class : KT-1000'),
        'KT-1000', 'Allow a semicolon after a class'],
    ['GitHub issue',
        page('https://github.com/dotnet/maui/issues/16094#issuecomment-1', '[regression/8.0.0-preview.5.8529] - WinUI shadows are broken · Issue #16094 · dotnet/maui',
            ['[regression/8.0.0-preview.5.8529] - WinUI shadows are broken\n #16094']),
        '16094', 'regression 8.0.0-preview.5.8529 WinUI shadows are broken'],
    ['GitHub pull request',
        page('https://github.com/dotnet/maui/pull/30753/files', 'Fix for NavigationPage by SomeOne · Pull Request #30753 · dotnet/maui', ['Fix for NavigationPage - #30753', 'Verified']),
        '30753', 'Fix for NavigationPage'],
    ['GitHub project with an issue open',
        page('https://github.com/orgs/acme/projects/1?pane=issue&itemId=5&issue=acme%7Cshop%7C42', 'Roadmap · acme', ['Roadmap']),
        '42', ''],
    ['GitLab',
        page('https://gitlab.com/gitlab-org/cli/-/work_items/1000', 'Update README (#1000) · Issue · gitlab-org/cli', ['Update README']),
        '1000', 'Update README'],
    ['Codeberg, with the number inside the heading',
        page('https://codeberg.org/forgejo/forgejo/issues/1', '#1 - Configure Woodpecker - forgejo/forgejo - Codeberg.org', ['\n\t\tConfigure Woodpecker\t\t\t#1\n']),
        '1', 'Configure Woodpecker'],
    ['Redmine, whose heading is the site',
        page('https://www.redmine.org/issues/24533', 'Feature #24533: Change HTML title of tickets to #nr type - Redmine', ['Redmine']),
        '24533', 'Change HTML title of tickets to nr type'],
    ['Bugzilla',
        page('https://bugzilla.mozilla.org/show_bug.cgi?id=1000', '1000 - Core Dump in laysel.c', ['Bugzilla', 'Core Dump in laysel.c']),
        '1000', 'Core Dump in laysel.c'],
    ['Forgejo',
        page('https://codeberg.org/forgejo/forgejo/issues/1', '#1 - Configure Woodpecker - forgejo/forgejo - Codeberg.org', ['Configure Woodpecker\n#1']),
        '1', 'Configure Woodpecker'],
    ['Linear',
        page('https://linear.app/acme/issue/ENG-123/fix-the-login', 'ENG-123 Fix the login'),
        'ENG-123', 'Fix the login'],
    ['Azure DevOps',
        page('https://dev.azure.com/acme/Shop/_workitems/edit/123', 'User Story 123: Add a cart - Boards'),
        '123', 'Add a cart'],
    ['Azure DevOps board with an item open',
        page('https://dev.azure.com/acme/Shop/_boards/board/t/Team/Stories?workitem=123', 'Team Stories Board - Boards', [], { ticketTitles: ['Add a cart'] }),
        '123', 'Add a cart'],
];

for (const [name, facts, ticket, title] of pages)
    test(name, () => assert.deepEqual(readTicket(facts), { ticket, title }));

test('a page that is no ticket gives its heading and no ticket', () =>
    assert.deepEqual(readTicket(page('https://trello.com/c/abc123/12-add-login', 'Add login on Shop | Trello', ['Add login'])),
        { ticket: '', title: 'Add login' }));

test('what was selected for another reason is no title', () => {
    const facts = page('https://github.com/a/b/issues/5', 'x', ['Umbrella #5'], { selection: 'word '.repeat(60) });
    assert.equal(readTicket(facts).title, 'Umbrella');
});

test('selected text is the title', () =>
    assert.deepEqual(readTicket(page('https://github.com/a/b/issues/5', 'Umbrella · Issue #5 · a/b', ['Umbrella #5'], { selection: '  Only the\n first part ' })),
        { ticket: '5', title: 'Only the first part' }));

test('a word like UTF-8 in an address is no ticket', () =>
    assert.equal(readTicket(page('https://example.com/docs/UTF-8', 'Encodings')).ticket, ''));

const examples = JSON.parse(readFileSync(new URL('../../../tests/page-title-examples.json', import.meta.url), 'utf8')) as { text: string; title: string }[];
for (const { text, title } of examples)
    test(`${JSON.stringify(text)} -> ${title}`, () => assert.equal(cleanTitle(text), title));

test('browser pages give nothing', () =>
    assert.deepEqual(readTicket(page('chrome://settings/', '')), { ticket: '', title: '' }));

test('a page with an endless title is read at once', () => {
    const started = performance.now();
    for (const text of ['· a - ', 'a ', ' - ', ' ', '[#5'])
        readTicket(page('https://github.com/a/b/issues/5', text.repeat(100_000), [text.repeat(100_000)]));
    assert.ok(performance.now() - started < 500);
});
