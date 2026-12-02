# M04/Q33：源项清单

[任务](checklist-002.md#L54) · [队列](../../plans/m04-geometry/queue-001.md#L43) · [Q18 项目输入](support-q18.md#q18-closeout)

<a id="q33-closeout"></a>

F052 `sources.inc`:1–35 全文只读确认无本地方法。:6 上层 include，:8 声明累加 `SOURCES_USED`，:10 文本替换 warning level 的 W4→W3，:12–34 为本地 `SOURCES` 声明；没有求值或执行。

22 个源名按序回连 F059/F019/F025/F023/F029/F047/F045/F055/F008/F042/F057/F015/F027/F001/F003/F021/F035/F017/F010/F012/F053/F005，与 F032 `Geometry.vcxproj`:55–76 的普通项文本相同（去掉 `..\` 前缀和续行/空白）；F032 另含 F040 PCH Create，不能从 F052 未列 PCH 推断最终不存在。`..\` 的实际解析基准及文件名大小写以有效构建上下文为准，不作为新的物理 owner。

**Q33-NE01**：上层 include、有效宏/平台、相对路径解析、实际编译项和产物仍待证（Q18/M13）。声明配置与实际输出分开，不复计源码定义；类/Reviewed 增量零。正式门不勾，四格 NotRun，Stage3GlobalLocked。
