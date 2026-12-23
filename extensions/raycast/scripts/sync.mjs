import { writeFileSync } from "node:fs";
import { copyUrl, expectedCopy, files } from "./shared.mjs";

for (const file of files) writeFileSync(copyUrl(file), await expectedCopy(file));
