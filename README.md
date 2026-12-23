# sample_microsoft_ui_reactor

[Microsoft.UI.Reactor](https://www.nuget.org/packages/Microsoft.UI.Reactor) の最小限実装を確認するためのサンプルコード集です。

すべて .NET の **File-based apps** 形式（`.cs` 単体で、`#:package` / `#:property` ディレクティブにより依存パッケージとビルド設定を記述）で構成しています。

バージョン等は動作確認した時点のままです。動作確認が取れた最小限のコードをそのまま紹介することを目的としているため、あえてそのままにしてあります。

## サンプル一覧

| ファイル | 内容 | 実行コマンド |
| --- | --- | --- |
| [`minimum.cs`](./minimum.cs) | `ReactorApp.Run<MyApp>` と `Component` 継承、`VStack` / `Button` だけを使った最小構成 | `dotnet run --file minimum.cs` |
| [`counter.cs`](./counter.cs) | `minimum.cs` に `UseState` フックと `Heading` / `HStack` を加えたカウンターアプリ | `dotnet run --file counter.cs` |
| [`tray.cs`](./tray.cs) | ウィンドウを開かず通知領域にアイコンを登録し、左クリックでフライアウトを表示するタスクトレイアプリ | `dotnet run --file tray.cs` |

## 前提環境

- Windows（WinUI 3 が動作する環境）
- .NET 10 SDK 以降（File-based apps 対応 SDK）

NuGet パッケージ（`Microsoft.UI.Reactor@0.1.0-preview.17` / `Microsoft.Windows.SDK.BuildTools.WinApp@0.7.0`）は各 `.cs` ファイル先頭の `#:package` ディレクティブで指定されています。

## 実行・ビルド確認

```powershell
# 実行
dotnet run --file minimum.cs
dotnet run --file counter.cs
dotnet run --file tray.cs

# 起動せずにビルド確認のみ行う場合
dotnet publish minimum.cs
dotnet publish counter.cs
dotnet publish tray.cs
```

## 各サンプルの `#:` ディレクティブについて

- 共通で指定している項目
  - `#:package Microsoft.UI.Reactor@0.1.0-preview.17` : Microsoft.UI.Reactor 本体
  - `#:package Microsoft.Windows.SDK.BuildTools.WinApp@0.7.0` : WinUI 3 / Windows App SDK ビルド用ツール
  - `#:property OutputType=WinExe` : コンソールを出さない GUI アプリとして出力
  - `#:property TargetFramework=net10.0-windows10.0.22621.0` : WinUI 3 ターゲットフレームワーク
  - `#:property UseWinUI=true` : WinUI 3 を有効化
- `counter.cs` / `tray.cs` に含まれる追加項目（当時の動作確認状態をそのまま維持）
  - `#:property PublishAot=false` : Native AOT を無効化
  - `#:property WindowsPackageType=None` : 非パッケージ（Unpackaged）アプリとして構成

## ライセンス

[Unlicense](./LICENSE)（パブリックドメイン）
