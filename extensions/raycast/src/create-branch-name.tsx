import { homedir } from "node:os";
import { Action, ActionPanel, Color, getPreferenceValues, Icon, List } from "@raycast/api";
import { useState } from "react";
import { fromPreferences, names } from "./quickEntry";
import { appSettingsPath, readAppSettings } from "./shared/appSettings";
import { resolveSettings } from "./shared/settings";

export default function CreateBranchName() {
  const [line, setLine] = useState("");
  const [settings] = useState(() => {
    const path = appSettingsPath(process.platform, process.env, homedir());
    return resolveSettings(fromPreferences(getPreferenceValues()), path ? readAppSettings(path) : {});
  });

  return (
    <List filtering={false} onSearchTextChange={setLine} searchBarPlaceholder="PROJ-123 Add user login">
      <List.EmptyView
        icon={Icon.Text}
        title="Type a ticket and a title"
        description="The first word is the ticket when it looks like one (PROJ-123, 123). A title alone is fine too."
      />
      {names(line, settings).map(({ prefix, name, problems }) => (
        <List.Item
          key={prefix}
          title={name}
          icon={
            problems.length > 0
              ? { source: Icon.ExclamationMark, tintColor: Color.Red }
              : { source: Icon.CheckCircle, tintColor: Color.Green }
          }
          accessories={problems.map((problem) => ({ text: { value: problem, color: Color.Red } }))}
          actions={
            problems.length === 0 && (
              <ActionPanel>
                <Action.CopyToClipboard title="Copy Branch Name" content={name} />
                <Action.Paste title="Paste Branch Name" content={name} />
              </ActionPanel>
            )
          }
        />
      ))}
    </List>
  );
}
