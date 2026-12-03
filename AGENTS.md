## 發版規範
- 當我要求發版時，請先執行 `git status` 確認工作區乾淨（若有未提交的變更，先依 Commit 規範完成 commit 並 push 到遠端分支）。
- 執行 `git tag --sort=-v:refname` 查看目前的最新版本號，並檢視自上一版以來的 commit 紀錄。
- 若我未明確指定版號，請先列出這次預計發佈的更新摘要與建議版號（`vX.Y.Z`）向我確認，我同意後再執行 `git tag vX.Y.Z` 與 `git push origin vX.Y.Z`。
- 若電腦有安裝 `gh` CLI，推送 Tag 後可順便執行 `gh run list --limit 1` 確認 GitHub Actions 是否順利開始執行。