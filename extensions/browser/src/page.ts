import type { PageFacts } from './ticket.ts';

/** Runs inside the page: must not use anything from outside its own body. */
export function collectPage(): PageFacts {
    // What only a ticket's title is marked with, checked on the live sites:
    // Jira Cloud, Jira Server, YouTrack, GitHub, Redmine; and Azure DevOps.
    const ticketTitles = [
        '[data-testid="issue.views.issue-base.foundation.summary.heading"]', '#summary-val', '[data-test="ticket-summary"]',
        '[data-testid="issue-title"]', '.issue .subject h3', '.work-item-form-title input, .work-item-form-title textarea, input[aria-label="Title field"]',
    ];
    const read = (selector: string) => Array.from(document.querySelectorAll<HTMLElement>(selector), element =>
        element instanceof HTMLInputElement || element instanceof HTMLTextAreaElement ? element.value : element.textContent ?? '')
        .filter(text => text.trim() !== '')
        .slice(0, 5);
    return {
        url: location.href,
        title: document.title,
        ticketTitles: ticketTitles.flatMap(read),
        headings: read('h1'),
        selection: getSelection()?.toString() ?? '',
    };
}
