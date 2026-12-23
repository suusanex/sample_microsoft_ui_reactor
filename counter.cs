#:package Microsoft.UI.Reactor@0.1.0-preview.17
#:package Microsoft.Windows.SDK.BuildTools.WinApp@0.7.0
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows10.0.22621.0
#:property UseWinUI=true
#:property PublishAot=false
#:property WindowsPackageType=None

// -----------------------------------------------------------------------------
// Microsoft.UI.Reactor のカウンターサンプル（UseState による状態管理）
// -----------------------------------------------------------------------------
// 実行方法: dotnet run --file counter.cs
// minimum.cs をベースに、UseState フックで状態を保持しボタン操作で再描画する例。
//
// 先頭の #: ディレクティブの役割（minimum.cs からの追加分）:
//   - #:property PublishAot=false          ... Native AOT を無効化
//   - #:property WindowsPackageType=None   ... MSIX パッケージ化しない非パッケージアプリとして構成
// -----------------------------------------------------------------------------

using Microsoft.UI.Reactor;
using Microsoft.UI.Reactor.Core;
using static Microsoft.UI.Reactor.Factories;

// 指定したウィンドウタイトルで WinUI 3 ウィンドウを作成し、MyApp をルートコンポーネントとして起動する
ReactorApp.Run<MyApp>("Hello Reactor");

// Component を継承して状態付き UI コンポーネントを定義する
class MyApp : Component
{
    // 状態が変化するたびに Render() が再実行され、差分だけが実際の WinUI コントロールに反映される
    public override Element Render()
    {
        // 初期値 0 の状態（count）と、値を更新して再描画を起こす関数（setCount）を取得する
        var (count, setCount) = UseState(0);

        // 縦方向コンテナ（VStack）に現在のカウント表示と、横並びの操作ボタン群を配置する
        return VStack(
            // 現在のカウント値を見出しテキストとして表示
            Heading($"Count: {count}"),
            // 要素間隔 8 の横方向コンテナ（HStack）で "-" / "+" ボタンを並べる
            HStack(8,
                // クリック時に count を 1 減らして再描画する
                Button("-", () => setCount(count - 1)),
                // クリック時に count を 1 増やして再描画する
                Button("+", () => setCount(count + 1))
            )
        );
    }
}
