/**
 * BeNGy's naming rules: BranchNameGenerator, StringTransformers and GitValidator
 * of src/BeNGy.Core once more, so the extension needs nothing installed.
 * tests/naming-examples.json holds both to the same names.
 */

export interface BranchInput {
    prefix: string;
    ticket: string;
    title: string;
}

export interface NameFormat {
    titleFormat: string;
    prefixTicketSeparator: string;
    ticketTitleSeparator: string;
}

/** Empty when there is neither a ticket nor a title. */
export function branchName(input: BranchInput, format: NameFormat): string {
    const hasTicket = !isBlank(input.ticket);
    if (!hasTicket && isBlank(input.title)) return '';

    let name = input.prefix;
    if (hasTicket) name += format.prefixTicketSeparator + input.ticket;

    // Whatever directly follows the prefix gets the prefix separator.
    const title = transformTitle(input.title, format.titleFormat);
    if (title) name += (hasTicket ? format.ticketTitleSeparator : format.prefixTicketSeparator) + title;
    return name;
}

/** The texts' names in src/BeNGy.Core/Resources/Strings.resx, where all languages are. */
export const englishProblems = {
    Validation_Empty: 'Branch name cannot be empty',
    Validation_InvalidChars: 'Invalid characters: {0}',
    Validation_Space: 'space',
    Validation_ListSeparator: ', ',
    Validation_ConsecutiveDots: 'Cannot contain consecutive dots (..)',
    Validation_ReflogSequence: 'Cannot contain @{ sequence',
    Validation_DotEdge: 'Cannot start or end with a dot',
    Validation_SlashEdge: 'Cannot start or end with a slash',
    Validation_ConsecutiveSlashes: 'Cannot contain consecutive slashes',
    Validation_LockSuffix: 'Cannot end with .lock',
};

/** Why git would refuse the name; empty when it wouldn't. */
export function problemsWith(name: string, texts: typeof englishProblems = englishProblems): string[] {
    if (isBlank(name)) return [texts.Validation_Empty];

    const problems: string[] = [];
    const invalid = [' ', '~', '^', ':', '?', '*', '[', '\\'].filter(character => name.includes(character))
        .map(character => character === ' ' ? texts.Validation_Space : `'${character}'`);
    if (invalid.length > 0) problems.push(texts.Validation_InvalidChars.replace('{0}', () => invalid.join(texts.Validation_ListSeparator)));
    if (name.includes('..')) problems.push(texts.Validation_ConsecutiveDots);
    if (name.includes('@{')) problems.push(texts.Validation_ReflogSequence);
    // Every part between slashes counts: ".NET upgrade" would make "feature/.net-upgrade".
    if (name.startsWith('.') || name.includes('/.') || name.endsWith('.')) problems.push(texts.Validation_DotEdge);
    if (name.startsWith('/') || name.endsWith('/')) problems.push(texts.Validation_SlashEdge);
    if (name.includes('//')) problems.push(texts.Validation_ConsecutiveSlashes);
    if (name.endsWith('.lock') || name.includes('.lock/')) problems.push(texts.Validation_LockSuffix);
    return problems;
}

// What .NET calls white space. JavaScript's \s has U+FEFF too and lacks U+0085.
const space = '\\t-\\r\\u0085\\p{Z}';
const edges = new RegExp(`^[${space}]+|[${space}]+$`, 'gu');

function trim(text: string): string {
    return text.replace(edges, '');
}

function isBlank(text: string): boolean {
    return trim(text) === '';
}

function transformTitle(title: string, format: string): string {
    const text = trim(title);
    switch (format) {
        case 'snake_case':
            return toLower(splitCamelCase(text.replace(new RegExp(`[${space}\\-]+`, 'gu'), '_'), '_'));
        case 'PascalCase':
            return text.split(new RegExp(`[${space}_\\-]+`, 'u'))
                .map(word => toUpper(word.slice(0, 1)) + toLower(word.slice(1)))
                .join('');
        default:
            return toLower(splitCamelCase(text.replace(new RegExp(`[${space}_]+`, 'gu'), '-'), '-'));
    }
}

function splitCamelCase(text: string, separator: string): string {
    return text.replace(/([a-z])([A-Z])/g, `$1${separator}$2`);
}

// .NET's invariant culture changes one character into one character, whatever
// stands around it, and leaves the Turkish dotted and dotless i alone.
function toLower(text: string): string {
    return changeCase(text, 'İ', character => character.toLowerCase());
}

function toUpper(text: string): string {
    return changeCase(text, 'ı', character => character.toUpperCase());
}

function changeCase(text: string, unchanged: string, change: (character: string) => string): string {
    return Array.from(text, character => {
        const changed = change(character);
        return character === unchanged || Array.from(changed).length !== 1 ? character : changed;
    }).join('');
}
