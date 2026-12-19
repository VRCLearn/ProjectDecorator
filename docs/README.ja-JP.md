<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.projectdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <strong>日本語</strong> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ja-JP/overview.svg" width="100%" alt="ProjectDecorator · フォルダーの色、アイコン、ガイド線。 ブックマークと移動履歴。"></h1>

<p align="center">
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
  <a href="https://github.com/VRCLearn/ProjectDecorator/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="https://vrclearn.github.io/ProjectDecorator/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="#installation">インストール</a> &nbsp; · &nbsp; <a href="#usage">使い方</a></p>

## 主な機能

### フォルダーの色とアイコン

ツリー、一覧、グリッドで **フォルダーを Alt＋クリック** し、色やアイコンを選びます。各グループの先頭で色とアイコンを個別に解除できます。

<p align="center"><img src="assets/demos/ja-JP/folders.svg" alt="フォルダーの色とアイコン"></p>

### ブックマークと履歴

フォルダーをツールバーにドラッグします。ブックマークをクリックして開き、**戻る・進む** でそのプロジェクトウィンドウの履歴を移動します。

<p align="center"><img src="assets/demos/ja-JP/navigation.svg" alt="ブックマークと履歴"></p>

### 階層の色分けとガイド線

**Alt を押しながら色を選ぶ** とツリーの子孫にも色が付きます。内側に別の色を付けても外側の帯が残ります。Alt なしで選ぶとそのフォルダーだけに戻ります。

<p align="center"><img src="assets/demos/ja-JP/regions.svg" alt="階層の色分けとガイド線"></p>

<a id="installation" name="installation"></a>

## インストール

**Unity 2022.3 以降**が必要です。プロジェクトごとに 1 つだけインストールしてください。エディター内でのみ動作します。

<a id="install-via-git" name="install-via-git"></a>

### Git でインストール

Package Manager で **Add package from git URL** を選び、次の URL を入力します。バージョンを固定するには末尾に `#` と[リリースタグ](https://github.com/VRCLearn/ProjectDecorator/releases)を付けます。

```text
https://github.com/VRCLearn/ProjectDecorator.git?path=/Packages/com.vrclearn.projectdecorator
```

ローカルに取得済みの場合は **Add package from disk** を選び、`Packages/com.vrclearn.projectdecorator/package.json` を指定します。

### VPM & UnityPackage

**VCC または ALCOMD3 をお使いの場合**は、[VPM リポジトリを追加](https://vrclearn.github.io/ProjectDecorator/)し、プロジェクトに **ProjectDecorator** をインストールします。VPM では [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 以降も一緒にインストールされます。

<details>
<summary><strong>VPM リポジトリを手動で追加する</strong></summary>

次の URL をパッケージマネージャーに貼り付けます。

```text
https://vrclearn.github.io/ProjectDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage を直接ダウンロードする</strong></summary>

[最新リリース](https://github.com/VRCLearn/ProjectDecorator/releases/latest)から `.unitypackage` をダウンロードし、Unity にインポートします。ファイルは `Assets/VRCLearn/ProjectDecorator` に配置されます。

または `Editor` フォルダーとその `.meta` ファイルを次の場所にコピーします。 `Assets/VRCLearn/ProjectDecorator`

</details>

**UPM と UnityPackage** では VPM の依存パッケージはインストールされません。他の Decorator ツールや VRCIcons がなくても単独で使えます。

<a id="usage" name="usage"></a>

## 使い方

**Tools → UnityDecorator → ProjectDecorator → Settings** を開くか、Preferences で **UnityDecorator → ProjectDecorator** を選びます。

<details>
<summary><strong>フォルダーの色とアイコン</strong></summary>

行やサムネイルを Alt＋クリックすると、選択を変えずにペインやタイルの右側にパレットが開きます。画面外にはみ出さないように位置を調整します。通常のクリック、ダブルクリック、ドラッグはそのまま使えます。

標準色は 8 色です。ホバーでプレビューし、クリックで適用して閉じます。ツリーでは行の背景、一覧・グリッド・ブックマークではフォルダー自体に色が付きます。アイコンはどの表示でも右下に小さく重なります。各グループの先頭で色とアイコンを個別に解除できます。変更は Undo と Redo に対応します。

色の **+** で Unity のカラーピッカーを開き、閉じて登録してから色見本をクリックします。アイコンの **+** でプロジェクトのテクスチャを選ぶと共有パレットに追加して適用し、閉じます。キャンセルでパレットに戻ります。Esc または外側のクリックで閉じます。

Alt を押しながら色を選ぶと子孫の背景が淡くなります。最も近い領域が優先され、個別の行の色があればそちらを使います。親の色帯はインデント部分に残ります。継承は一覧やブックマークに影響しません。通常の選択で単独の色に戻ります。

選択中も行の色と親の帯が残り、フォーカスの有無を区別できます。交互の背景はツリーだけに適用されます。名前の変更欄は標準表示です。設定は個人用で、名前、インポーター、`.meta` は変更しません。領域は起点に記録され、子に設定を複製せず現在の階層に追従します。

</details>

<details>
<summary><strong>ブックマークと移動履歴</strong></summary>

履歴はウィンドウごとにそのセッション中だけ保持されます。左の矢印で戻る・進む、右のブックマークでフォルダーを開きます。標準のお気に入りも使えます。「一般」でナビゲーションバーを切り替えられます。

複数のフォルダーをドラッグするか **Assets → ProjectDecorator → Bookmark Folder** を選びます。ファイル、シーンのオブジェクト、重複は無視されます。1 列表示ではクリックで対象を表示して展開します。バー内のドラッグで並べ替え、外で離すとキャンセルします。

右クリックで開く、装飾、先頭への移動、解除ができます。中クリックは登録だけを外します。追加・並べ替え・解除は Undo と Redo に対応します。移動や改名には GUID で追従し、見つからない項目も解除できます。

**»** で名前やパスを検索し、**+** で作成メニューを開きます。虫眼鏡または **Ctrl/Cmd+F** で標準の検索とフィルターを表示します。検索を消して入力欄を離れるとバーに戻ります。

</details>

<details>
<summary><strong>任意の表示機能とショートカット</strong></summary>

以下は既定でオフです。「外観 → フォルダーアイコンの自動設定」は直下で最も多いメインアセットの種類を使います。どの表示でも手動アイコンが優先されます。「内容の種類を表示」は余白に最大 3 種類を表示します。ホバーで種類と件数を確認できます。少しずつ走査し、プロジェクトが変わるまでキャッシュします。

「グリッド名を2行で表示」は長い名前を折り返し、収まらなければ末尾を省略します。改名欄は変わりません。ガイド線は親子を実線で結び、下に兄弟が続く上位階層を破線にします。すべて実線にしたり、色、不透明度、横線の有無を調整したりできます。

「一般 → フォルダーショートカットを有効化」で **E** は選択フォルダーの開閉、**Shift+E** はその枝だけを展開、**Ctrl/Cmd+Shift+E** は全階層を閉じます。プロジェクトウィンドウにフォーカスがあり、検索・文字入力中でない場合に動作します。

</details>

<details>
<summary><strong>環境設定とデータ</strong></summary>

「一般」でブックマークとキー操作、「外観」でアイコン、名前、線を設定します。ヘッダーからリポジトリを開けます。Preferences の UnityDecorator でバージョン確認、各設定や GitHub への移動、共通言語の変更ができます。自動判定は OS に従い、非対応なら英語を使います。英語、日本語、韓国語、中国語の簡体字・繁体字を選べます。

表示設定は `UserSettings/UnityDecorator/ProjectDecorator.Settings.asset`、ブックマーク、色、アイコンは `UserSettings/UnityDecorator/ProjectDecorator.Data.asset` に保存します。設定を復元しても個人データは残り、アンインストールでもファイルは消えません。通常 Git で除外する UserSettings に保存され、シーン、プレハブ、ランタイムコンポーネントは追加されません。領域を指定しない色は対象だけに適用されます。

HierarchyDecorator、ProjectDecorator、AnimationDecorator は `UserSettings/UnityDecorator/UnityDecorator.Palette.json` を通じてカスタム色見本と最後に選んだ色を共有します。HierarchyDecorator と ProjectDecorator はカスタムテクスチャの GUID も共有します。各パッケージは単独でも使えます。追加した色見本やアイコンを右クリックするとパレットから削除できます。適用済みの色やアイコンは残ります。パレットの変更と最後に選んだ色はすぐ保存され、Unity の Undo 履歴には入りません。Undo と Redo の対象はフォルダーに適用した色やアイコンです。

> **異なるバージョンを併用する場合**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0、AnimationDecorator 1.0.0 はパレット全体を Undo に記録します。古い操作を取り消すと、更新後に追加した色見本やアイコンまで消える場合があります。編集前にパレットを共有するすべてのツールを更新してください。

</details>

<details>
<summary><strong>一時プロジェクトでの検証</strong></summary>

検証専用のプロジェクトでのみ実行してください。以下のファイルを `Tests~/Editor` から `Assets/Editor` にコピーし、Unity の `-executeMethod` で指定のメソッドを呼び出します。

- `ProjectDecoratorSmokeProbe.cs` → `ProjectDecoratorValidation.SmokeProbe.Run` · フォルダー限定の登録、重複、並べ替え、色とアイコンの個別解除、保存、移動、サブアセットの除外を検証します。設定を戻し、生成したアセットだけを削除して呼び出し元に戻ります。

以下は `ProjectSettings/StyleParity.enabled` を空ファイルとして作成し、GUI 付きエディターで実行します。テスト用アセットは残り、終了時にエディターが閉じます。

- `ProjectNavigationProbe.cs` → `ProjectNavigationProbe.Run` · スモークテストも必要です。ドロップ、並べ替え、履歴、検索、両レイアウト、ウィンドウ間の独立性、自動アイコン、折り返し、キー操作を検証します。 `Logs/ProjectNavigation`
- `ProjectDecoratorInputProbe.cs` → `ProjectInputProbe.Run` · ツリー、一覧、サムネイルの Alt＋クリックを検証します。 `Logs/ProjectInput/final.json`
- `ProjectDecoratorRegionProbe.cs` → `ProjectRegionProbe.Run` · パッケージとして導入し、入れ子、行の上書き、選択色、改名、Packages と狭いツリーを検証します。 `Logs/ProjectRegions`
- `ProjectDecoratorSelectionProbe.cs` → `ProjectSelectionProbe.Run` · HierarchyDecorator 2.x も導入して、フォーカスと背景別に選択行を比較します。実行時の依存は増えません。 `Logs/ProjectSelection`

</details>

## UnityDecorator ツールセット

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## ライセンス

[MIT](../LICENSE-MIT.md) または [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）を選べます。許諾範囲は [NOTICE.md](../NOTICE.md) をご覧ください。
