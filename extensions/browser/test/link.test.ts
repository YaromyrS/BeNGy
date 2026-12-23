import assert from 'node:assert/strict';
import { test } from 'node:test';
import { appLink } from '../src/link.ts';

test('ticket, title and prefix go into the link', () =>
    assert.equal(appLink({ prefix: 'feature', ticket: 'PROJ-1', title: 'Add user login' }),
        'bengy:new?ticket=PROJ-1&title=Add%20user%20login&prefix=feature'));

test('signs with a meaning in a link are encoded', () =>
    assert.equal(appLink({ prefix: 'a/b', ticket: '', title: 'x&title=y #1 +100% вхід' }),
        'bengy:new?ticket=&title=x%26title%3Dy%20%231%20%2B100%25%20%D0%B2%D1%85%D1%96%D0%B4&prefix=a%2Fb'));
