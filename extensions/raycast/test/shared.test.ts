import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { copyUrl, expectedCopy, files } from "../scripts/shared.mjs";

for (const file of files) {
  test(`${file} is still the VS Code extension's (npm run sync)`, async () => {
    const copy = readFileSync(copyUrl(file), "utf8").replaceAll("\r\n", "\n");
    assert.equal(copy, await expectedCopy(file));
  });
}
