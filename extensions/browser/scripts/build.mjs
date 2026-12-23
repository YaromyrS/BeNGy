import { cpSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { build } from 'esbuild';
import { locales } from './locales.mjs';

// dist/ is the whole extension, for every browser.
const root = fileURLToPath(new URL('..', import.meta.url));
rmSync(`${root}/dist`, { recursive: true, force: true });
cpSync(`${root}/static`, `${root}/dist`, { recursive: true });
for (const [name, messages] of Object.entries(locales())) {
    mkdirSync(`${root}/dist/_locales/${name}`, { recursive: true });
    writeFileSync(`${root}/dist/_locales/${name}/messages.json`, JSON.stringify(messages, null, 2));
}
await build({
    absWorkingDir: root,
    entryPoints: ['src/popup.ts', 'src/options.ts'],
    outdir: 'dist',
    bundle: true,
    format: 'iife',
    target: ['chrome120', 'firefox140'],
    charset: 'utf8',
});
