# Microsoft Store listing: 日本語 (Japanese)

Partner Center language: `ja`. Translated by Claude from the
[English listing](../store-listing.md), which also holds the fields that
stay the same in every language (product name, copyright, properties).
Not reviewed by a native speaker.

Each block is pasted as is: one line per paragraph, an empty line between paragraphs.

## Short description

```text
git のブランチ名を、ホットキーひとつで。どのアプリからでも Ctrl+Shift+B を押し、チケット番号とタイトルを入力して、git が受け付けるブランチ名をコピーできます。
```

## Description

```text
BeNGy は、チケットごとに git のブランチを作る開発者のための、Windows の通知領域に常駐する小さなアプリです。

どのアプリからでも Ctrl+Shift+B を押すと、カーソルがチケット欄にある状態で BeNGy が開きます。プレフィックスを選び、チケット番号とタイトルを普通の文章のように入力すると、入力に合わせてブランチ名ができあがります: feature/PROJ-1234_add-user-login。Enter を押すとコピーして BeNGy が閉じるので、ブランチを作る場所に貼り付けてください。

名前は入力中から git のルールでチェックされます。git が受け付けない名前なら、どの文字が問題なのかを BeNGy が示します。

名前をチームの命名ルールに合わせられます:
• プレフィックス: feature、bugfix、hotfix、release、task が最初から入っています。独自のものを追加したり、使わないものを削除したりできます。
• タイトルの形式: kebab-case、snake_case、PascalCase。
• プレフィックス、チケット、タイトルの区切り文字: / _ - または .

BeNGy は通知領域で静かに待機し、同時に動くのは常に 1 つだけです。「Windows の起動時に開始」をオンにすれば、サインイン直後から使えます。ライト テーマとダーク テーマ、Windows のアクセント カラーに合わせて表示され、設定で別のショートカットを登録することもできます。

BeNGy は 39 の言語に対応しています。Windows の言語で表示され、設定で別の言語を選ぶこともできます。

アカウント不要、テレメトリなし、ネットワーク通信なし。設定はお使いの PC の中だけに保存されます。

BeNGy は無料のオープンソース ソフトウェアです: https://github.com/YaromyrS/BeNGy
```

## What's new in this version

```text
BeNGy が 39 の言語に対応しました。Windows の言語で表示されます。別の言語を選ぶには、[設定] > [外観] > [言語] を開いて BeNGy を再起動してください。お使いの Windows の言語はリストの先頭に表示されます。アラビア語、ヘブライ語、ペルシア語、ウルドゥー語では、ウィンドウが右から左のレイアウトになります。ブランチ名はどの言語でも変わりません。

Arm プロセッサ搭載の Windows PC で、BeNGy がネイティブに動作するようになりました。

修正: Microsoft Store 版とインストーラー版の両方で「Windows の起動時に開始」をオンにしていると、サインインのたびに BeNGy のウィンドウが開いていました。この問題は解消されました。

その他の修正: 設定から戻るときに BeNGy が勝手に終了することがある問題と、Windows のタスク バーが再起動したあとに通知領域のアイコンが戻らない問題を解消しました。
```

## Product features

1. どのアプリからでもグローバル ショートカットで開ける (既定は Ctrl+Shift+B、設定で変更可能)
2. プレフィックス、チケット番号、タイトルから、入力に合わせてブランチ名を作成
3. 名前を git のルールでチェックし、git が受け付けない文字を表示
4. プレフィックス feature、bugfix、hotfix、release、task に加え、独自のものも使える
5. タイトルの形式: kebab-case、snake_case、PascalCase
6. 区切り文字を選べる: / _ - または .
7. Enter でコピーして閉じる、Ctrl+C でコピーして開いたまま、Esc でコピーせずに閉じる
8. 通知領域に常駐。Windows の起動時に開始することも可能
9. ライト テーマ、ダーク テーマとアクセント カラーに対応
10. 39 の表示言語。アラビア語、ヘブライ語、ペルシア語、ウルドゥー語は右から左
11. アカウント不要、テレメトリなし、ネットワーク アクセスなし

## Search terms

1. git ブランチ名
2. ブランチ名 生成
3. git
4. 開発者ツール
5. jira チケット
6. ショートカット
7. クリップボード

## Screenshots

In [store-screenshots/ja/](../store-screenshots/ja/), the app in this language, in this order:

| File | Caption |
|---|---|
| `1-desktop-light.png` | どのアプリからでも Ctrl+Shift+B を押すと、画面の上のほうに BeNGy が開きます。 |
| `2-branch-name-dark.png` | チケット番号とタイトルを入力すると、ブランチ名ができあがります。Enter でコピー。 |
| `3-git-rules-light.png` | git のルールでチェック: git が受け付けない文字を BeNGy が示します。 |
| `4-settings-dark.png` | プレフィックス、タイトルの形式、区切り文字、ショートカット、テーマを選べます。 |
| `5-settings-light.png` | 言語、ライトまたはダーク テーマ、Windows の起動時に開始。 |
