# Microsoft Store listing: 繁體中文 (Chinese (Traditional))

Partner Center language: `zh-hant`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
一個快速鍵，產生 git 分支名稱。在任何應用程式中按下 Ctrl+Shift+B，輸入工單編號和標題，就能複製 git 會接受的分支名稱。
```

## Description

```text
BeNGy 是常駐在 Windows 系統匣的小程式，專為每張工單都要建立一個 git 分支的開發人員設計。

在任何應用程式中按下 Ctrl+Shift+B，BeNGy 就會開啟，游標已在工單欄位中。選擇前綴，輸入工單編號，再像平常寫句子一樣輸入標題，分支名稱就會隨著輸入產生：feature/PROJ-1234_add-user-login。按下 Enter 即可複製並關閉 BeNGy，然後貼到你建立分支的地方。

輸入時，名稱會依 git 的規則即時檢查。如果 git 會拒絕這個名稱，BeNGy 會指出是哪些字元有問題。

讓名稱符合團隊的命名慣例：
• 前綴：內建 feature、bugfix、hotfix、release 和 task。你可以新增自己的前綴，也可以移除用不到的。
• 標題格式：kebab-case、snake_case 或 PascalCase。
• 前綴、工單和標題之間的分隔符號：/ _ - 或 .

BeNGy 安靜地待在系統匣中，一次只會執行一個。開啟「隨 Windows 啟動」，登入後就能使用。它會配合你的淺色或深色佈景主題以及 Windows 輔色，你也可以在設定中錄製其他快速鍵。

BeNGy 支援 39 種語言。它預設使用 Windows 的語言，你也可以在設定中選擇其他語言。

不需要帳戶，沒有遙測，不發出任何網路要求。你的設定只會保存在你的電腦上。

BeNGy 免費且開放原始碼：https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy 現在支援 39 種語言。它預設使用 Windows 的語言。若要選擇其他語言，請前往 設定 > 外觀 > 語言，然後重新啟動 BeNGy；你的 Windows 語言會排在清單最前面。阿拉伯文、希伯來文、波斯文和烏爾都文的視窗採用由右至左的版面配置。分支名稱在任何語言下都保持不變。

BeNGy 現在可在搭載 Arm 處理器的 Windows 電腦上原生執行。

修正：如果同時安裝了 Microsoft Store 版本和安裝程式版本，而且兩者都開啟了「隨 Windows 啟動」，每次登入時都會開啟 BeNGy 視窗。現在不會再這樣了。

另外修正了兩個問題：離開設定時 BeNGy 可能會自行關閉；Windows 工作列重新啟動後，系統匣圖示不會恢復。
```

## Product features

1. 在任何應用程式中用全域快速鍵開啟（預設為 Ctrl+Shift+B，可在設定中變更）
2. 邊輸入邊產生分支名稱：前綴、工單編號和標題
3. 依 git 規則檢查名稱，並指出 git 會拒絕的字元
4. 內建 feature、bugfix、hotfix、release 和 task 前綴，也能加入你自己的前綴
5. 標題格式：kebab-case、snake_case 或 PascalCase
6. 可選擇分隔符號：/ _ - 或 .
7. Enter 複製並關閉，Ctrl+C 複製並保持 BeNGy 開啟，Esc 不複製直接關閉
8. 常駐系統匣，可選擇隨 Windows 啟動
9. 配合淺色或深色佈景主題以及輔色
10. 39 種介面語言，阿拉伯文、希伯來文、波斯文和烏爾都文由右至左
11. 不需要帳戶，沒有遙測，不存取網路

## Search terms

1. git 分支名稱
2. 分支名稱產生器
3. git
4. 開發人員工具
5. jira 工單
6. 快速鍵
7. 剪貼簿

## Screenshots

In [store-screenshots/zh-Hant/](../store-screenshots/zh-Hant/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | 在任何應用程式中按下 Ctrl+Shift+B，BeNGy 會在螢幕上方開啟。 |
| `2-branch-name-dark.png` | 輸入工單編號和標題。分支名稱會隨著輸入產生；按 Enter 即可複製。 |
| `3-git-rules-light.png` | 依 git 規則檢查：BeNGy 會指出 git 會拒絕的字元。 |
| `4-settings-dark.png` | 選擇前綴、標題格式、分隔符號、快速鍵和佈景主題。 |
| `5-settings-light.png` | 語言、淺色或深色佈景主題，以及隨 Windows 啟動。 |
