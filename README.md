# Inventory System (MVC Architecture)

MVC（Model-View-Controller）デザインパターンに基づき、データ管理とUI表示を完全に分離して実装したインベントリ（倉庫）システムです。

---

## 1. MVC設計パターンによる役割分担
拡張性と保守性を高めるため、システムの機能を3つの役割に明確に分離しました。

* **Model（モデル：データ管理）**  
  `InventorySystem` や `InventorySlot`、`ItemData` などが該当します。「どのアイテムを何個所持しているか」という純粋なデータのみを管理し、UIの処理には一切依存しない設計にしています。
* **View（ビュー：UI表示）**  
  `DynamicInventoryDisplay` などのUIスクリプトが該当します[cite: 14]。モデルから受け取ったデータをもとに、画面上のアイコンや所持数の表示を更新します[cite: 14]。
* **Controller（コントローラー：入力・制御）**  
  `InventoryUIController` や `MouseItemData` が該当します[cite: 18, 22]。キーボードやマウスの入力を受け取り、UIの開閉やアイテムの移動命令を制御します[cite: 18, 22]。

---

## 2. 各スクリプトの機能と実装（Controller / View）
実際のコードでは、イベント駆動と動的なUI生成を組み合わせて効率的に動作させています。

* **UIの開閉とイベント制御（`InventoryUIController`）**  
  `OnEnable` で `OnDynamicInventoryDisplayRequested` イベントを監視し、宝箱や倉庫にアクセスした際（イベント発火時）にUIをアクティブ化して中身を表示します[cite: 18]。また、`Update` 内でBキーの入力を検知し、インベントリを閉じる処理を実装しています[cite: 18]。
* **スロットの動的生成と更新（`DynamicInventoryDisplay`）**  
  `RefreshDynamicInventory` が呼ばれると、既存のUIスロットをすべて削除（`ClearSlots`）した上で、`InventorySystem` の容量（`InventorySize`）に合わせてスロットのプレハブ（`slotPrefab`）を動的に生成（`Instantiate`）し、`Dictionary` でデータと紐づけて管理しています[cite: 14]。
* **マウス操作とドラッグ＆ドロップ（`MouseItemData`）**  
  アイテムをクリックした際、`UpdateMouseSlot` でアイテムのアイコン（`ItemData.Icon`）と個数（`StackSize`）をマウスカーソルにセットします[cite: 22]。保持中は `Update` でマウス座標（`Mouse.current.position`）に追従し、配置後は `ClearSlot` で表示とデータをリセットします[cite: 22]。

---

## 3. 倉庫・マウスの状態管理（ステート遷移）
複雑な条件分岐を避けるため、Unityのイベントシステムとデータの有無を利用して2つの状態（ステート）をシンプルに管理しています。

* **倉庫UIのステート遷移**  
  「非表示（待機）状態」 ⇄ イベント発生で「表示（アクティブ）状態」へ遷移 ⇄ Bキー入力で「非表示状態」へ復帰[cite: 18]。
* **マウスカーソルのステート遷移**  
  「空（クリア）状態」 ⇄ アイテム選択で「アイテム保持（ドラッグ）状態」へ遷移 ⇄ ドロップ・クリア処理で「空状態」へ復帰[cite: 22]。
