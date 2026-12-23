import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import * as vscode from 'vscode';

type Answer = string | undefined;
type InputOptions = Omit<vscode.InputBoxOptions, 'validateInput'> & { validateInput: (value: string) => vscode.InputBoxValidationMessage | undefined };

const window = vscode.window as unknown as Record<string, unknown>;
const folder = () => vscode.workspace.workspaceFolders![0].uri.fsPath;
const git = (...args: string[]) => execFileSync('git', args, { cwd: folder(), encoding: 'utf8' }).trim();
const branch = () => git('branch', '--show-current');

let errors: string[] = [];
let inputs: InputOptions[] = [];
let prefixes: string[] = [];

/** Runs the command with these answers in place of the person's. */
async function newBranch(prefix: Answer, ticket?: Answer, title?: Answer): Promise<unknown> {
    errors = []; inputs = [];
    const answers = [ticket, title];
    window.showQuickPick = async (items: string[]) => { prefixes = items; return prefix; };
    window.showInputBox = async (options: InputOptions) => { inputs.push(options); return answers[inputs.length - 1]; };
    window.showErrorMessage = async (message: string) => { errors.push(message); };
    return vscode.commands.executeCommand('bengy.newBranch');
}

const tests: Record<string, () => Promise<void>> = {
    async 'creates the branch and switches to it'() {
        assert.equal(await newBranch('feature', ' PROJ-123 ', 'Add user login'), 'feature/PROJ-123_add-user-login');
        assert.deepEqual(errors, []);
        assert.equal(branch(), 'feature/PROJ-123_add-user-login');
        assert.equal(prefixes[0], 'feature');
    },
    async 'shows the name while typing and stops one git would refuse'() {
        await newBranch('bugfix', 'PROJ-9', undefined);
        assert.equal(inputs[0].validateInput(''), undefined);
        assert.deepEqual(inputs[0].validateInput('PROJ-9'), { message: 'bugfix/PROJ-9', severity: vscode.InputBoxValidationSeverity.Info });
        assert.deepEqual(inputs[1].validateInput('Crash'), { message: 'bugfix/PROJ-9_crash', severity: vscode.InputBoxValidationSeverity.Info });
        assert.equal(inputs[1].validateInput('Why?')?.severity, vscode.InputBoxValidationSeverity.Error);
    },
    async 'changes nothing when it is cancelled'() {
        const before = [branch(), git('branch')];
        assert.equal(await newBranch(undefined), undefined);
        assert.equal(await newBranch('feature', undefined), undefined);
        assert.equal(await newBranch('feature', 'PROJ-1', undefined), undefined);
        assert.equal(await newBranch('feature', '', ' '), undefined);
        assert.deepEqual([branch(), git('branch')], before);
    },
    async 'says so when the branch exists and stays where it is'() {
        git('switch', '-q', 'main');
        assert.equal(await newBranch('feature', 'PROJ-123', 'Add user login'), undefined);
        assert.deepEqual(errors, ['The branch feature/PROJ-123_add-user-login already exists.']);
        assert.equal(branch(), 'main');
    },
    async "shows git's own reason when it refuses"() {
        // A branch "feature/PROJ-123_add-user-login" stands in the way of "feature".
        assert.equal(await newBranch('feature/PROJ-123_add-user-login', '', 'x'), undefined);
        assert.equal(errors.length, 1);
        assert.match(errors[0], /^Git did not create feature\/PROJ-123_add-user-login\/x: ./);
        assert.equal(branch(), 'main');
    },
    async 'follows the settings'() {
        const settings = vscode.workspace.getConfiguration('bengy');
        await settings.update('titleFormat', 'snake_case', vscode.ConfigurationTarget.Global);
        await settings.update('defaultPrefix', 'task', vscode.ConfigurationTarget.Global);
        assert.equal(await newBranch('task', '', 'Tidy the docs'), 'task/tidy_the_docs');
        assert.equal(prefixes[0], 'task');
    },
};

/** Called by VS Code. */
export async function run(): Promise<void> {
    let failed = 0;
    for (const [name, test] of Object.entries(tests)) {
        try {
            await test();
            console.log(`ok   ${name}`);
        } catch (error) {
            failed++;
            console.log(`FAIL ${name}\n${(error as Error).stack}`);
        }
    }
    if (failed > 0) throw new Error(`${failed} of ${Object.keys(tests).length} tests failed`);
}
