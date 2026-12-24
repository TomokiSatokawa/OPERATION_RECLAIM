# AGENTS.md

## プロジェクト概要
- Unity 6.3 LTS / C#
- 使用ライブラリ: R3, DOTween, UniTask など
- 自作ライブラリ: CoreKitLibrary（Packages配下）

## 基本方針
- 可読性を最優先とする
- 1クラス1責務を徹底する
- 保守性・拡張性を意識して実装する
- 本規約に従い、プロジェクト全体で統一する
- 依頼されていないリファクタリングや、無関係なファイルの変更はしない
- 仕様が曖昧なときは、実装前に質問する

## クラス設計（重要）
- 1クラス1責務。クラスの `<summary>` に責務を1文で書けなければ分割する
- 目安: 1クラス200行以内、1メソッド40行以内。超えそうなら分割を検討する
- MonoBehaviourは「Unityとの接点」だけを担当する
  （SerializeField参照、ライフサイクル、View更新）。判定・計算・状態管理のロジックは
  純粋なC#クラスに切り出す
- 次の責務は同じクラスに混ぜない
  - 入力受付 / ロジック / 表示(UI・演出) / データ保持 / 永続化
- 新しい機能を足すとき、既存の巨大クラスにメソッドを追加して済ませない。
  まず「どのクラスの責務か」を考え、該当しなければ新規クラスを作る
- 新規クラス作成前に、似た責務の既存クラスがないか検索して確認する
- 継承より委譲（コンポジション）を優先する
- 分割したら、依存方向が一方向（上位→下位）になっているか確認する
- クラスを分けた場合は、回答に「分割した理由と各クラスの責務」を簡潔に書く

## 入力
- Input Systemを直接使わず、独自の `InputService` を経由する
- 新しい入力が必要なら、InputServiceに追加する（各クラスで直接読まない）

## 参照の取得
- GetComponentは必要最低限にする
- 基本は `[SerializeField] private` でインスペクタから参照を渡す
- Update内で `GetComponent` / `Find` 系は使わない

## 命名規則
| 対象 | 規則 | 例 |
|---|---|---|
| クラス | PascalCase・名詞 | `PlayerController` |
| メソッド | PascalCase・動詞始まり | `Initialize()` |
| privateメンバ | `_camelCase` | `_score` |
| ローカル変数・引数 | camelCase | `player` |
| Property | PascalCase | `Score { get; private set; }` |
| 定数 | PascalCase | `MoveSpeed` |

## Namespace・コメント
- Namespaceは必ず記述する。`プロジェクト名.機能名` 形式、共通機能は `Common`
  ```csharp
  namespace RhythmGame.Stage;
  ```
- すべてのクラスに `<summary>` で責務を記述する
  ```csharp
  /// <summary>
  /// プレイヤーの入力受付と移動処理を管理するクラス
  /// </summary>
  public class PlayerController
  {
  }
  ```

## 記述順序
1. 定義: Const → Static Field → SerializeField → Field → Property → Event → Constructor
2. Unityイベント: Awake → OnEnable → Start → Update → FixedUpdate → LateUpdate → OnDisable → OnDestroy
3. メソッド: Initialize → Public → Protected → Private → Callback → Local Function

## 書き方のルール
- アクセス修飾子は必ず明示する
- `var` は型が明確な場合のみ使う
- `switch` には必ず `default` を書く
- マジックナンバーは定数化する（例: `private const float MoveSpeed = 3.5f;`）
- 未使用の `using` を残さない
- nullチェックを適切に行う

## ログ
- `Debug.Log` は基本的に残さない
- 例外発生時や値が異常なときは、`Debug.LogError` を必ず記述する
- 形式は `[機能名] エラー内容`
- 異常な値・特定条件のエラーは、その値や状態もログに出す
  ```csharp
  Debug.LogError($"[Stage] 不正なステージレベル: {level}");
  ```

## UniTask
- `CancellationToken` を受け取れる設計にする
- `CancellationTokenSource` は必ず `Dispose` する

## シーン・Prefab
- 編集してよい
- ただし「元に戻して」と指示されたらすぐ戻せるようにする
  - 編集前にバックアップを取る（例: 元ファイルを `Backup/` にコピー、またはgitで差分を確認できる状態にする）
  - 変更したファイルの一覧を回答に書く
- `.meta` ファイルは手動で編集・削除しない

## プレイ動画の送信
- 「プレイ動画を送って」と指示されたら、Unity Recorderで録画する
- 録画したファイルはGoogleドライブに格納する
  https://drive.google.com/drive/folders/120e9Ve2yiWdPu-RooiPJXZ8gXPMm_DDM?usp=sharing

## 提出前のセルフレビュー
- [ ] 命名規則を守っている
- [ ] namespaceが適切
- [ ] summaryが記述されている
- [ ] クラスの責務が単一
- [ ] メソッドの順番が規約通り
- [ ] マジックナンバーがない
- [ ] nullチェックが適切
- [ ] 不要なusingがない
- [ ] CancellationToken・Dispose漏れがない
- [ ] 可読性を損なう実装になっていない
- [ ] コンパイルエラーがない

## PRレビュー
- PR内のタイトル・説明・レビューコメント・返信は日本語で記述する
- PRレビューではGitHub APIを使い、マウス操作を行わずにレビュー内容を確認・投稿する
- レビュー質問にはコードや仕様の根拠を確認して日本語で回答し、必要な修正を対象PRブランチに反映する
