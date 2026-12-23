import * as vscode from 'vscode';

/** The part of VS Code's built-in Git extension that BeNGy uses (its API, version 1). */
export interface Repository {
    readonly rootUri: vscode.Uri;
    readonly ui: { readonly selected: boolean };
    getBranch(name: string): Promise<unknown>;
    createBranch(name: string, checkout: boolean): Promise<void>;
}

interface GitApi {
    readonly state: 'uninitialized' | 'initialized';
    readonly onDidChangeState: vscode.Event<string>;
    readonly repositories: Repository[];
    getRepository(uri: vscode.Uri): Repository | null;
}

interface GitExtension {
    readonly enabled: boolean;
    getAPI(version: 1): GitApi;
}

/** Undefined when Git is turned off in VS Code or not installed. */
export async function gitApi(): Promise<GitApi | undefined> {
    const git = await vscode.extensions.getExtension<GitExtension>('vscode.git')?.activate();
    if (!git?.enabled) return undefined;

    const api = git.getAPI(1);
    // Right after a window opens the repositories are still being looked for.
    if (api.state !== 'initialized')
        await new Promise<void>(resolve => {
            const listener = api.onDidChangeState(() => { listener.dispose(); resolve(); });
        });
    return api;
}

export async function branchExists(repository: Repository, name: string): Promise<boolean> {
    try {
        await repository.getBranch(name);
        return true;
    } catch {
        return false;   // that is how the API says "no such branch"
    }
}
