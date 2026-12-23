import { branchName, problemsWith } from "./shared/naming.ts";
import { onlyUsable, type Settings } from "./shared/settings.ts";

export interface Entry {
  prefix: string;
  name: string;
  /** Why git would refuse the name; empty when it wouldn't. */
  problems: string[];
}

/**
 * The first word is the ticket when it is a project key, a hyphen and a number
 * (PROJ-123) or only a number: QuickEntry in src/BeNGy.Core once more.
 */
export function split(line: string): { ticket: string; title: string } {
  const text = line.trim();
  const ticket = /^(\p{L}[\p{L}\p{N}_]*-\p{Nd}+|\p{Nd}+)(?!\S)/u.exec(text)?.[0] ?? "";
  return { ticket, title: text.slice(ticket.length).trim() };
}

/** The name with every prefix; none for an empty line. */
export function names(line: string, settings: Settings): Entry[] {
  const { ticket, title } = split(line);
  if (!ticket && !title) return [];
  return settings.prefixes.map((prefix) => {
    const name = branchName({ prefix, ticket, title }, settings);
    return { prefix, name, problems: problemsWith(name) };
  });
}

/** An empty field of the extension's preferences means "not set". */
export function fromPreferences(preferences: Record<string, string | undefined>): Partial<Settings> {
  const set: Record<string, unknown> = {};
  for (const [key, value] of Object.entries(preferences)) {
    const text = value?.trim();
    if (text) set[key] = key === "prefixes" ? text.split(",").map((prefix) => prefix.trim()) : text;
  }
  return onlyUsable(set);
}
