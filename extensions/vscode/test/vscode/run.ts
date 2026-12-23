import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { runTests } from '@vscode/test-electron';

// Opens a real VS Code on a new Git repository and runs suite.ts in it. It takes
// over the desktop: CI only. VSCODE_VERSION picks the version (default: stable).
async function main(): Promise<void> {
    const repository = mkdtempSync(join(tmpdir(), 'bengy-repo-'));
    const git = (...args: string[]) => execFileSync('git', args, { cwd: repository });
    git('init', '-q', '-b', 'main');
    git('-c', 'user.name=Test', '-c', 'user.email=test@example.com', 'commit', '-q', '--allow-empty', '-m', 'First');
    try {
        await runTests({
            version: process.env.VSCODE_VERSION || 'stable',
            extensionDevelopmentPath: resolve(__dirname, '../../..'),
            extensionTestsPath: resolve(__dirname, 'suite.js'),
            launchArgs: [repository, '--disable-extensions', '--disable-workspace-trust'],
        });
    } finally {
        rmSync(repository, { recursive: true, force: true, maxRetries: 5 });
    }
}

main().catch(error => {
    console.error(error);
    process.exit(1);
});
