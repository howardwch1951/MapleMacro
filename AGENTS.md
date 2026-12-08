## Git Commit 規範
- 當我請你幫忙 commit 時，請先執行 `git status` 與 `git diff` 檢查所有變更。
- Commit 標題請使用「繁體中文」，寫得簡潔且讓一般使用者也看得懂（例如：`新增：自動補血延遲設定`、`修正：視窗鎖定偶發失效`），因為這些標題會自動作為 GitHub Release 的版本更新說明。
- 若一次修改了多個不相關的功能，可視情況拆成多筆 commit 或在標題摘要重點。
- 確認沒有誤加 `bin/`、`obj/`、`.vs/` 或敏感設定檔後，再執行 `git add`、`git commit` 與 `git push`。

## 發版規範
- 當我要求發版時，請先執行 `git status` 確認工作區乾淨（若有未提交的變更，先依 Commit 規範完成 commit 並 push 到遠端分支）。
- 執行 `git tag --sort=-v:refname` 查看目前的最新版本號，並檢視自上一版以來的 commit 紀錄。
- 若我未明確指定版號，請先列出這次預計發佈的更新摘要與建議版號（`vX.Y.Z`）向我確認，我同意後再執行 `git tag vX.Y.Z` 與 `git push origin vX.Y.Z`。
- 若電腦有安裝 `gh` CLI，推送 Tag 後可順便執行 `gh run list --limit 1` 確認 GitHub Actions 是否順利開始執行。