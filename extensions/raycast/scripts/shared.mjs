import { readFileSync } from "node:fs";
import { format, resolveConfig } from "prettier";

// The Raycast Store takes this folder alone, so the naming rules and the settings
// are copies of the VS Code extension's files, in the formatting Raycast checks.
export const files = ["naming.ts", "settings.ts", "appSettings.ts"];

export const copyUrl = (file) => new URL(`../src/shared/${file}`, import.meta.url);

export async function expectedCopy(file) {
  const source = readFileSync(new URL(`../../vscode/src/${file}`, import.meta.url), "utf8");
  return format(source, { ...(await resolveConfig(copyUrl(file))), parser: "typescript" });
}
