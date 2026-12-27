



1151VR 作業八 專案製作說明




一、 專案環境與素材準備
開發環境：Unity 6（2D 專案模板），程式腳本使用 C# 撰寫。
素材匯入：將角色（站立、跳躍、正面三張動作圖）、雲朵平台圖示、終點旗幟圖示與過關畫面圖片匯入 Assets 資料夾中

二、 遊戲主場景（SampleScene）建置流程
場景與鏡頭設定：
調整 Main Camera 的 Clear Flags 為 Solid Color 設定天空背景色，並將 Projection 下的 Size 調整為適當視野大小（約 3.5）。
撰寫並掛載 CameraController.cs 於 Main Camera 上，使鏡頭的 Y 軸座標能即時跟隨角色向上移動。
玩家角色與動畫建立：
選取三張角色動作圖拖入場景 Hierarchy 建立角色物件，自動生成 Walk 動畫檔與 Animator Controller，讓角色在移動時呈現連續動作。
為角色新增 Rigidbody 2D（設定重力縮放並勾選 Freeze Rotation Z 防止角色翻倒）與 Circle Collider 2D 處理物理碰撞。
撰寫並掛載 PlayerController.cs，實作以下操作與機制：
移動與跳躍：透過 Input.GetKey（左右方向鍵）控制水平施力與移動速度上限，並依移動方向即時翻轉角色面朝方向；透過 Input.GetKeyDown(KeyCode.Space) 偵測角色垂直速度為 0 時給予向上跳躍推力。
動畫速度同步：依據角色水平移動速度動態調整 Animator.speed。
失敗重置機制：偵測角色 Y 軸座標低於 -10（掉出畫面外）時，呼叫 SceneManager.LoadScene("SampleScene") 重新載入關卡。
單向跳躍平台（雲朵）配置：
將雲朵素材拖入場景，新增 Box Collider 2D（勾選 Used By Effector）與 Platform Effector 2D（啟用單向穿透功能），讓角色能由下往上穿過雲朵並穩固站立於雲朵上方。
複製多個雲朵平台並依序交錯排列於不同高度（由底部向上延伸），建構完整的跳躍關卡路線。
終點目標與過關觸發：
在最高處雲朵上方放置終點旗幟物件，新增 Box Collider 2D 並勾選 Is Trigger 設為觸發器。
於 PlayerController.cs 中透過 OnTriggerEnter2D 偵測角色碰觸終點旗幟，觸發後呼叫 SceneManager.LoadScene("ClearScene") 切換至過關結算畫面。

三、 過關結算場景（ClearScene）與場景切換設定
建立結算畫面：
複製並建立獨立場景 ClearScene，清除關卡平台與角色物件，於畫面中央放置過關提示圖片
建立場景管理控制（ClearDirector）：
建立空物件 Director 並掛載 ClearDirector.cs，透過 Input.GetMouseButtonDown(0) 偵測玩家點擊滑鼠左鍵後，呼叫 SceneManager.LoadScene("SampleScene") 返回遊戲重新開始。
登錄場景清單（Build Profiles）：
開啟上方選單 File → Build Profiles，將 SampleScene 與 ClearScene 依序加入 Scene List 並確認勾選啟用，確保執行期間可正常跨場景切換。

四、 專案存檔與版本控制
完成全流程測試（起點跳躍 → 攀升雲朵 → 觸發終點旗幟 → 進入結算畫面 → 點擊滑鼠重玩）後，執行 Ctrl + S 與 File → Save Project 儲存完整場景與專案設定，並推送至 GitHub 儲存庫。

Youtube連結: https://youtu.be/D25hFySNOqA
Github連結: https://github.com/yorushikasuisnbuna/1151VR-HW8-414261278-wjf

<img width="959" height="517" alt="image" src="https://github.com/user-attachments/assets/7b8497d5-9b97-4f84-9242-a87917ad55e5" />
