import type { BranchInput } from '../../vscode/src/naming.ts';

/** Opens the installed app with these fields filled in (AppLink in src/BeNGy.Core reads it). */
export function appLink({ prefix, ticket, title }: BranchInput): string {
    return `bengy:new?ticket=${encodeURIComponent(ticket)}&title=${encodeURIComponent(title)}&prefix=${encodeURIComponent(prefix)}`;
}
