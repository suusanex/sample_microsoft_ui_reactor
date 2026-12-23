#:package Microsoft.UI.Reactor@0.1.0-preview.17
#:package Microsoft.Windows.SDK.BuildTools.WinApp@0.7.0
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows10.0.22621.0
#:property UseWinUI=true
#:property PublishAot=false
#:property WindowsPackageType=None

// -----------------------------------------------------------------------------
// Microsoft.UI.Reactor のタスクトレイ（通知領域）アプリサンプル
// -----------------------------------------------------------------------------
// 実行方法: dotnet run --file tray/tray.cs
// デフォルトウィンドウを作らず通知領域にアイコンだけを表示し、左クリックで
// Reactor のフライアウトを開く最小構成の例。
//
// 先頭の #: ディレクティブは counter.cs と同じ構成（File-based apps 形式）。
// -----------------------------------------------------------------------------

using Microsoft.UI.Reactor;
using static Microsoft.UI.Reactor.Factories;

// 最後のトレイアイコンを閉じると、アプリも終了するように設定。
// （OnLastSurfaceClosed は、最後のウィンドウと最後のトレイアイコンの両方が閉じたときに終了するポリシー）
ReactorApp.ShutdownPolicy = ShutdownPolicy.OnLastSurfaceClosed;

// WinUI を起動し、UI スレッドで通知領域にアイコンを登録する。
// この ReactorApp.Run(Action<ReactorAppContext>) オーバーロードはデフォルトウィンドウを自動作成しない。
ReactorApp.Run(_ =>
{
    // 通知領域アイコンのアイコン画像とツールチップ（アクセシビリティ名にも使われる）を定義する。
    var spec = new TrayIconSpec(
        Icon: CreateTrayIcon(),
        Tooltip: "Reactor Tray Sample");
    // UI スレッド上でシステムトレイアイコンを登録し、操作用ハンドルを取得する。
    var trayIcon = ReactorApp.OpenTrayIcon(spec);

    // 左クリックしたときだけ、Reactor で組み立てた小さなパネルを開く。
    trayIcon.Click += (_, _) =>
    {
        var message = TextBlock("Hello from the tray!");

        // アイコンを通知領域から取り除く。上の終了ポリシーに従い、アプリも終了する。
        var exitButton = Button("Exit", () => trayIcon.Close());

        // 余白 12・要素間隔 8 の縦並びパネルをフライアウトとして表示する。
        // （外側をクリックするか Esc キーを押すと自動で閉じる）
        var flyout = VStack(8, message, exitButton).Padding(12);
        trayIcon.ShowFlyout(flyout);
    };
});

// 手軽にコード単体で実験するためのアイコン作成コード。外部の .ico ファイルを用意せずに済むよう、メモリ上の RGBA バイト配列からアイコンを生成する。
static WindowIcon CreateTrayIcon()
{
    // 16×16 ピクセルの画像をメモリ上で作る。1 ピクセルは赤・緑・青・不透明度の順に 4 バイト。
    const int size = 16;
    const int bytesPerPixel = 4;
    var pixels = new byte[size * size * bytesPerPixel];

    // 中央を青く塗り、周囲の 2 ピクセルは透明のまま残す。
    for (int y = 2; y < size - 2; y++)
    {
        for (int x = 2; x < size - 2; x++)
        {
            int offset = (y * size + x) * bytesPerPixel;
            pixels[offset] = 36;
            pixels[offset + 1] = 117;
            pixels[offset + 2] = 220;
            pixels[offset + 3] = 255;
        }
    }

    // ストレートアルファの RGBA8 ピクセルバッファを WindowIcon に変換して返す。
    return WindowIcon.FromRgba(pixels, size, size);
}
