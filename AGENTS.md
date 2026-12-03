## Git Commit 規範
- 當我請你幫忙 commit 時，請先執行 `git status` 與 `git diff` 檢查所有變更。
- Commit 標題請使用「繁體中文」，寫得簡潔且讓一般使用者也看得懂（例如：`新增：自動補血延遲設定`、`修正：視窗鎖定偶發失效`），因為這些標題會自動作為 GitHub Release 的版本更新說明。
- 若一次修改了多個不相關的功能，可視情況拆成多筆 commit 或在標題摘要重點。
- 確認沒有誤加 `bin/`、`obj/`、`.vs/` 或敏感設定檔後，再執行 `git add`、`git commit` 與 `git push`。
