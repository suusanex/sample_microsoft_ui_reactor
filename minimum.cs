#:package Microsoft.UI.Reactor@0.1.0-preview.17
#:package Microsoft.Windows.SDK.BuildTools.WinApp@0.7.0
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows10.0.22621.0
#:property UseWinUI=true

// -----------------------------------------------------------------------------
// Microsoft.UI.Reactor の最小サンプル（File-based apps 形式）
// -----------------------------------------------------------------------------
// 実行方法: dotnet run --file minimum.cs
//
// 先頭の #: ディレクティブの役割:
//   - #:package Microsoft.UI.Reactor       ... 宣言的 WinUI 3 UI ライブラリ本体
//   - #:package Microsoft.Windows.SDK.BuildTools.WinApp ... WinUI 3 / Windows App SDK ビルド用ツール
//   - #:property OutputType=WinExe         ... コンソールを開かず GUI アプリとして起動
//   - #:property TargetFramework=...       ... Windows 10/11 (WinUI 3 対応 TFM) を指定
//   - #:property UseWinUI=true             ... WinUI 3 を有効化
// -----------------------------------------------------------------------------

using Microsoft.UI.Reactor;
using Microsoft.UI.Reactor.Core;
using static Microsoft.UI.Reactor.Factories;

// 指定したウィンドウタイトルで WinUI 3 ウィンドウを作成し、MyApp をルートコンポーネントとして起動する
ReactorApp.Run<MyApp>("Hello Reactor");

// Component を継承して UI コンポーネントを定義する
class MyApp : Component
{
    // 画面に表示する UI ツリー（Element）を返す
    public override Element Render()
    {
        // 子要素を縦方向に並べるコンテナ（VStack）の中に、何もしないボタンを 1 つ配置する
        return VStack(
                Button("ボタン", () => {})
        );
    }
}
