import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { fromPreferences, names, split } from "../src/quickEntry.ts";
import { defaults } from "../src/shared/settings.ts";

// The app's own tests read the same file (tests/BeNGy.Tests/CommandLine/QuickEntryTests.cs).
const examples = JSON.parse(
  readFileSync(new URL("../../../tests/quick-entry-examples.json", import.meta.url), "utf8"),
) as { line: string; ticket: string; title: string }[];

test("there are examples", () => assert.ok(examples.length > 10));
for (const { line, ticket, title } of examples)
  test(`${JSON.stringify(line)} is ticket ${JSON.stringify(ticket)}, title ${JSON.stringify(title)}`, () =>
    assert.deepEqual(split(line), { ticket, title }));

test("one name per prefix, in the order of the settings", () => {
  assert.deepEqual(names("PROJ-1 Add login", { ...defaults, prefixes: ["bugfix", "feature"] }), [
    { prefix: "bugfix", name: "bugfix/PROJ-1_add-login", problems: [] },
    { prefix: "feature", name: "feature/PROJ-1_add-login", problems: [] },
  ]);
});

test("says what git would refuse", () =>
  assert.deepEqual(names("Why?", { ...defaults, prefixes: ["feature"] })[0].problems, ["Invalid characters: '?'"]));

test("nothing typed, no names", () => assert.deepEqual(names("  ", defaults), []));

test("empty preferences leave the app its settings", () =>
  assert.deepEqual(
    fromPreferences({ prefixes: " , ", defaultPrefix: " ", titleFormat: "", prefixTicketSeparator: "" }),
    {},
  ));

test("preferences that are set are used", () =>
  assert.deepEqual(
    fromPreferences({
      prefixes: "feature, spike,",
      defaultPrefix: " spike ",
      titleFormat: "snake_case",
      prefixTicketSeparator: "-",
      ticketTitleSeparator: "/",
    }),
    {
      prefixes: ["feature", "spike"],
      defaultPrefix: "spike",
      titleFormat: "snake_case",
      prefixTicketSeparator: "-",
      ticketTitleSeparator: "/",
    },
  ));
