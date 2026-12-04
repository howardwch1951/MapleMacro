# MapleMacro

MapleMacro 是以 MapleStoryTools 為基底重構的 Windows 鍵盤與滑鼠腳本工具。主視窗管理執行模式、熱鍵與即時狀態。腳本編輯器管理指令、座標與備註。

## 建置與啟動

在 Windows 安裝 .NET 8 SDK，或使用支援 .NET 8 的 Visual Studio 2022 與「.NET 桌面開發」工作負載。開啟 `MapleMacro.sln`，或執行：

```powershell
dotnet build -c Release
dotnet publish MapleMacro/MapleMacro.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish
```

MapleMacro 必須以系統管理員身分執行。從一般權限啟動時，Windows 會要求確認 UAC 或輸入系統管理員認證。取消 UAC 就會結束啟動。若要使用 Visual Studio 偵錯，請以系統管理員身分開啟 Visual Studio。

自動更新需透過 Velopack 安裝版或完整解壓縮的 Velopack 可攜版啟動。

腳本儲存為 `.mmscript`，內容仍是 JSON，包含格式版本、指令清單、執行設定、熱鍵與編輯器選項。「開啟腳本」支援 `.mmscript` 與舊版 `.json`。偵測到舊格式時，確認後會升級原本的 `.mmscript`，或將 `.json` 轉存為同資料夾的同名 `.mmscript`。舊檔缺少的設定會採用預設值。

「匯入舊版腳本」使用相同的格式判斷，但會讓你選擇另存位置。取消另存時，匯入內容會保留在編輯器中。

目前鎖定的目標視窗，以及尚未加入清單的滑鼠、按鍵、文字與等待時間，只在本次使用期間保留。加入清單後，這些值才會成為腳本指令的一部分。

預設腳本資料夾為 `Script`。安裝版在 `%AppData%\MapleMacro\Script`，可攜版在解壓縮根目錄的 `Data\Script`，開發時則在執行檔旁。若同一位置只有舊的 `ScriptsCommand` 資料夾，啟動時會嘗試將它更名為 `Script`。啟動先讀取 INI，開啟新版腳本後會套用該腳本的設定。

## 熱鍵與滑鼠座標

全域快捷鍵排除 Esc、PrtSc、ScrLk、Pause 和 Num Lock。開始、停止與設定座標的預設值依序為 F7、F8、F9。各熱鍵必須使用不同的按鍵。腳本內的鍵盤指令可照常使用字母、數字及其他按鍵。

按下「設定座標」熱鍵時，腳本編輯器會擷取當下的滑鼠座標並填入 X、Y。按「加入」即可用該座標建立滑鼠指令。按「鎖定」後，點選目標視窗或按 Esc 取消。

## 專案與表單

- `MapleMacro/Forms` 放主視窗、腳本編輯器與其他表單。同一張表單的程式、Designer 和資源檔放在一起。
- `Scripts` 放腳本格式、讀寫與排程。 `Input` 放鍵鼠掛鉤與輸入，`Windows` 放視窗吸附與圓角。
- `Settings` 放 INI 設定，`Updates` 放發行來源與更新檢查。

## 發行新版

更新來源為 `howardwch1951/MapleMacro` 的 GitHub Releases，`packId` 固定為 `MapleMacro`。程式顯示目前與最新版本，使用者確認並處理未儲存的腳本後，Velopack 會下載、安裝並重新啟動。

將本方案與 `.github/workflows/release.yml` 放在 GitHub 倉庫根目錄並提交後，選擇尚未使用、且大於上一版的版本號：

```powershell
git tag -a v2.0.0 -m "MapleMacro 2.0.0"
git push origin v2.0.0
```

手動執行可用 `gh workflow run release.yml --ref v2.0.0`，工作流程須已存在於預設分支。首次沒有 Velopack 發行時會產生完整包，後續有前一版可下載時才會產生差異更新。註解標籤的內容會用作應用程式內的更新日誌。

首次使用請從 GitHub Releases 下載 `MapleMacro-win-Portable.zip`，完整解壓縮後執行根目錄的 `MapleMacro.exe`。新版只提供可攜版和 Velopack 更新檔。



