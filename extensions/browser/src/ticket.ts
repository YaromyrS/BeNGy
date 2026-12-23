/** What collectPage (page.ts) finds on a page. All of it is untrusted text. */
export interface PageFacts {
    url: string;
    title: string;
    /** From elements that only a ticket's own title has. */
    ticketTitles: string[];
    headings: string[];
    selection: string;
}

export interface Ticket {
    ticket: string;
    title: string;
}

/** Empty for what the page doesn't say. */
export function readTicket(page: PageFacts): Ticket {
    const { ticket, besideOtherContent } = ticketIn(page.url);
    const shortened: PageFacts = {
        ...page,
        title: shorten(page.title),
        ticketTitles: page.ticketTitles.map(shorten),
        headings: page.headings.map(shorten),
    };
    return { ticket, title: cleanTitle(rawTitle(shortened, ticket, besideOtherContent)) };
}

/** Longer than any real title. The patterns below take far too long on endless text. */
function shorten(text: string): string {
    return text.trim().slice(0, 500);
}

/**
 * Anyone can write a ticket, and the branch name is pasted into a terminal: of a
 * title only letters, digits, "-", "_" and "." stay. No other sign can start a
 * command there, and git takes all of these.
 */
export function cleanTitle(text: string): string {
    return text
        .replace(/['’ʼ`\p{Cf}]/gu, match => match === '`' ? ' ' : '')   // "don't" stays one word; no invisible characters
        .replace(/[^\p{L}\p{M}\p{N}._-]+/gu, ' ')
        .replace(/\.{2,}/g, '.')
        .replace(/(?<=^| )[-_.]+(?= |$)/g, ' ')   // a dash between words
        .replace(/ +/g, ' ')
        .replace(/^[-_. ]+|[-_. ]+$/g, '');
}

const key = '[A-Z][A-Z0-9_]*-\\d+';

/** By the form of the address, so that a tracker on a company's own server works too. */
function ticketIn(address: string): { ticket: string; besideOtherContent: boolean } {
    const nothing = { ticket: '', besideOtherContent: false };
    if (!URL.canParse(address)) return nothing;
    const url = new URL(address);
    if (url.protocol !== 'https:' && url.protocol !== 'http:') return nothing;

    // A ticket opened on top of a board; the tab's title is the board's.
    const panel = [
        [url.searchParams.get('selectedIssue'), new RegExp(`^(${key})$`)],     // Jira
        [url.searchParams.get('workitem'), /^(\d+)$/],                         // Azure DevOps
        [url.searchParams.get('issue'), /^[^|]+\|[^|]+\|(\d+)$/],              // GitHub projects
    ] as const;
    for (const [value, form] of panel) {
        const match = value?.match(form);
        if (match) return { ticket: match[1], besideOtherContent: true };
    }

    const own = url.pathname.match(new RegExp(`/(?:browse|issues?|tickets?|story|t)/(?:[^/]+/)?(${key})(?:/|$)`))
        ?? url.pathname.match(/\/(?:issues|pull|pulls|pull-requests|merge_requests|work_items|_workitems\/edit|story|tickets?)\/(\d+)(?:\/|$)/)
        ?? (url.pathname.endsWith('/show_bug.cgi') ? url.searchParams.get('id')?.match(/^(\d+)$/) : null);
    return { ticket: own?.[1] ?? '', besideOtherContent: false };
}

const longestSelection = 200;

function rawTitle(page: PageFacts, ticket: string, besideOtherContent: boolean): string {
    const selection = page.selection.trim();
    if (selection && selection.length <= longestSelection) return selection;

    const known = page.ticketTitles.map(text => withoutTicketAtEnd(text, ticket)).find(Boolean);
    if (known || besideOtherContent) return known ?? '';

    const headings = page.headings.map(text => withoutTicketAtEnd(text, ticket)).filter(Boolean);
    if (ticket) {
        const tab = titleInTab(page.title, ticket);
        if (tab) return headings.find(heading => tab.text.startsWith(heading)) ?? (tab.siteFollows ? withoutSite(tab.text) : tab.text);
    }
    return headings[0] ?? withoutSite(page.title);
}

function withoutTicketAtEnd(text: string, ticket: string): string {
    const oneLine = text.replace(/\s+/g, ' ');
    return ticket ? oneLine.replace(new RegExp(`(?: ?[-–])? ?#?${ticket}$`), '') : oneLine;
}

/** The part of the tab's title on the ticket's side: "[KEY-1] Title - Site" or "Title · Issue #1 · Site". */
function titleInTab(tab: string, ticket: string): { text: string; siteFollows: boolean } | undefined {
    const first = tab.match(new RegExp(`^(?:[\\p{L} ]+ )?[[#]?${ticket}\\]?(?::| -)? +(.+)$`, 'u'));
    if (first) return { text: first[1], siteFollows: true };
    const last = tab.match(new RegExp(`^(.+?) *(?:[·:|-] *(?:[\\p{L} ]+ )?|\\()#?${ticket}(?!\\w)`, 'u'));
    return last ? { text: last[1], siteFollows: false } : undefined;
}

/** "Title - Site" without the last part. */
function withoutSite(text: string): string {
    return text.replace(/ [-–—|·] (?:(?! [-–—|·] ).)+$/, '');
}
