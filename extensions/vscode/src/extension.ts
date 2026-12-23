import { homedir } from 'node:os';
import { basename } from 'node:path';
import * as vscode from 'vscode';
import { branchExists, gitApi, type Repository } from './git';
import { branchName, problemsWith } from './naming';
import { appSettingsPath, readAppSettings } from './appSettings';
import { defaults, onlyUsable, resolveSettings, type Settings } from './settings';

export function activate(context: vscode.ExtensionContext): void {
    context.subscriptions.push(vscode.commands.registerCommand('bengy.newBranch', newBranch));
}

/** Returns the new branch's name, undefined when none was made. */
async function newBranch(source?: { rootUri?: vscode.Uri }): Promise<string | undefined> {
    const git = await gitApi();
    if (!git) {
        void vscode.window.showErrorMessage('BeNGy needs Git: it is turned off in VS Code or not installed.');
        return undefined;
    }
    const repository = await chooseRepository(git.repositories, git.getRepository.bind(git), source?.rootUri);
    if (!repository) return undefined;

    const name = await askForName(currentSettings(repository.rootUri));
    if (!name) return undefined;

    if (await branchExists(repository, name)) {
        void vscode.window.showErrorMessage(`The branch ${name} already exists.`);
        return undefined;
    }
    try {
        await repository.createBranch(name, true);
    } catch (error) {
        void vscode.window.showErrorMessage(`Git did not create ${name}: ${gitMessage(error)}`);
        return undefined;
    }
    vscode.window.setStatusBarMessage(`$(git-branch) Switched to ${name}`, 5000);
    return name;
}

/** The one the command was started from, the open file's, the only one, or the one picked. */
async function chooseRepository(
    repositories: Repository[], repositoryOf: (uri: vscode.Uri) => Repository | null, source?: vscode.Uri,
): Promise<Repository | undefined> {
    if (repositories.length === 0) {
        void vscode.window.showErrorMessage('BeNGy found no Git repository in this window. Open a folder that has one.');
        return undefined;
    }
    if (repositories.length === 1) return repositories[0];

    const started = source && repositoryOf(source);
    if (started) return started;

    const open = vscode.window.activeTextEditor && repositoryOf(vscode.window.activeTextEditor.document.uri);
    const current = open ?? repositories.find(repository => repository.ui.selected);
    const items = [...repositories]
        .sort((a, b) => Number(b === current) - Number(a === current))
        .map(repository => ({ label: basename(repository.rootUri.fsPath), description: repository.rootUri.fsPath, repository }));
    return (await vscode.window.showQuickPick(items, { title: 'New branch: repository', placeHolder: 'Where to create the branch' }))?.repository;
}

async function askForName(settings: Settings): Promise<string | undefined> {
    const prefix = await vscode.window.showQuickPick(settings.prefixes, {
        title: 'New branch (1/3): prefix', placeHolder: 'What kind of branch is it?',
    });
    if (prefix === undefined) return undefined;

    const nameWith = (ticket: string, title: string) => branchName({ prefix, ticket: ticket.trim(), title }, settings);

    const ticket = await vscode.window.showInputBox({
        title: 'New branch (2/3): ticket', placeHolder: 'PROJ-123', prompt: 'Leave it empty when there is no ticket',
        ignoreFocusOut: true,
        validateInput: value => value.trim() ? preview(nameWith(value, '')) : undefined,
    });
    if (ticket === undefined) return undefined;

    const title = await vscode.window.showInputBox({
        title: 'New branch (3/3): title', placeHolder: 'Add user login', prompt: nameWith(ticket, '') || undefined,
        ignoreFocusOut: true,
        validateInput: value => value.trim() || ticket.trim() ? preview(nameWith(ticket, value)) : undefined,
    });
    if (title === undefined) return undefined;

    const name = nameWith(ticket, title);
    if (name === '') void vscode.window.showInformationMessage('No branch: it needs a ticket or a title.');
    return name || undefined;
}

/** The name while it is being typed. A name git would refuse can't be accepted. */
function preview(name: string): vscode.InputBoxValidationMessage {
    const problems = problemsWith(name);
    return problems.length > 0
        ? { message: `${name}: ${problems.join('; ')}`, severity: vscode.InputBoxValidationSeverity.Error }
        : { message: name, severity: vscode.InputBoxValidationSeverity.Info };
}

function currentSettings(folder: vscode.Uri): Settings {
    const configuration = vscode.workspace.getConfiguration('bengy', folder);
    const own: Record<string, unknown> = {};
    for (const key of Object.keys(defaults)) {
        const found = configuration.inspect(key);
        // The default of package.json is no choice: the app's setting goes before it.
        own[key] = found?.workspaceFolderValue ?? found?.workspaceValue ?? found?.globalValue;
    }
    const path = appSettingsPath(process.platform, process.env, homedir());
    return resolveSettings(onlyUsable(own), path ? readAppSettings(path) : {});
}

function gitMessage(error: unknown): string {
    const { stderr, message } = (error ?? {}) as { stderr?: string; message?: string };
    return (stderr || message || String(error)).trim();
}
