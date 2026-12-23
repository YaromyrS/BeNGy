import { onlyUsable, resolveSettings, type Settings } from '../../vscode/src/settings.ts';

export async function loadSettings(): Promise<Settings> {
    return resolveSettings(onlyUsable(await chrome.storage.sync.get()), {});
}

export async function saveSettings(settings: Settings): Promise<void> {
    await chrome.storage.sync.set({ ...settings });
}
