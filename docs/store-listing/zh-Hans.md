# Microsoft Store listing: 简体中文 (Chinese (Simplified))

Partner Center language: `zh-hans`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
一键生成 Git 分支名。在任意应用中按 Ctrl+Shift+B，输入工单号和标题，即可复制一个 Git 认可的分支名。
```

## Description

```text
BeNGy 是一款小巧的 Windows 托盘应用，专为每个工单都要建一个 Git 分支的开发者设计。

在任意应用中按 Ctrl+Shift+B，BeNGy 随即打开，光标已在工单号输入框中。选择前缀，输入工单号，再像平常写句子一样输入标题，分支名会随着输入实时生成：feature/PROJ-1234_add-user-login。按 Enter 即可复制并关闭 BeNGy，然后粘贴到你创建分支的地方。

输入时，分支名会按照 Git 的规则实时检查。如果 Git 会拒绝这个名称，BeNGy 会指出是哪些字符出了问题。

让分支名符合团队的命名约定：
• 前缀：内置 feature、bugfix、hotfix、release 和 task。你可以添加自己的前缀，也可以删除用不到的。
• 标题格式：kebab-case、snake_case 或 PascalCase。
• 前缀、工单号和标题之间的分隔符：/ _ - 或 .

BeNGy 安静地待在系统托盘中，同一时间只运行一个实例。开启“随 Windows 启动”，登录后即可随时使用。它会跟随你的浅色或深色主题以及 Windows 强调色，你还可以在设置中录制其他快捷键。

BeNGy 支持 39 种语言。它默认使用 Windows 的语言，你也可以在设置中选择其他语言。

无需账户，没有遥测，不发出任何网络请求。你的设置只保存在你的电脑上。

BeNGy 免费且开源：https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy 现在支持 39 种语言。它默认使用 Windows 的语言。要选择其他语言，请前往 设置 > 外观 > 语言，然后重启 BeNGy；你的 Windows 语言会排在列表最前面。阿拉伯语、希伯来语、波斯语和乌尔都语界面采用从右到左的布局。分支名在任何语言下都保持不变。

BeNGy 现在可在搭载 Arm 处理器的 Windows 电脑上原生运行。

修复：如果同时安装了 Microsoft Store 版本和安装程序版本，并且两者都开启了“随 Windows 启动”，每次登录时 BeNGy 窗口都会自动打开。现在不会了。

另外修复了两个问题：离开设置时 BeNGy 可能会自行关闭；Windows 任务栏重启后，系统托盘图标不会恢复。
```

## Product features

1. 在任意应用中用全局快捷键打开（默认 Ctrl+Shift+B，可在设置中更改）
2. 边输入边生成分支名：前缀、工单号和标题
3. 按 Git 规则检查分支名，并指出 Git 会拒绝的字符
4. 内置 feature、bugfix、hotfix、release 和 task 前缀，也可添加你自己的前缀
5. 标题格式：kebab-case、snake_case 或 PascalCase
6. 可选分隔符：/ _ - 或 .
7. Enter 复制并关闭，Ctrl+C 复制并保持 BeNGy 打开，Esc 不复制直接关闭
8. 常驻系统托盘，可选随 Windows 启动
9. 跟随浅色或深色主题以及强调色
10. 39 种界面语言，阿拉伯语、希伯来语、波斯语和乌尔都语采用从右到左布局
11. 无需账户，没有遥测，不访问网络

## Search terms

1. git 分支名
2. 分支名生成器
3. git
4. 开发者工具
5. jira 工单
6. 快捷键
7. 剪贴板

## Screenshots

In [store-screenshots/zh-Hans/](../store-screenshots/zh-Hans/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | 在任意应用中按 Ctrl+Shift+B，BeNGy 会在屏幕上方打开。 |
| `2-branch-name-dark.png` | 输入工单号和标题，分支名随输入实时生成；按 Enter 即可复制。 |
| `3-git-rules-light.png` | 按 Git 规则检查：BeNGy 会指出 Git 会拒绝的字符。 |
| `4-settings-dark.png` | 选择前缀、标题格式、分隔符、快捷键和主题。 |
| `5-settings-light.png` | 语言、浅色或深色主题，以及随 Windows 启动。 |
