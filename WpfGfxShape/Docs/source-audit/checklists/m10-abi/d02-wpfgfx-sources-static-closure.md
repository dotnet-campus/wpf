# M10 D02 — 主图形 DLL sources 静态收口

[原账](checklist-002.md#d02-task) · [物理键](../../inventory/m10-abi/files-001.md#L42) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-d02-closeout-next)。

唯一原键 `core/dll/dllsources.inc:1–71` 的全文件对照回链 [P01](d02-p01-dll-sources.md)：注释、变量赋值和续行，零本地方法、无显式架构或配置分流。`SOURCES_USED` 记录自身而非导入；SDK、出口相关库及内部链接表分开，`av.lib` 的重叠不当作已发生的重复链接。

生产／消费边只到外部变量需求和历史注释；既有搜索未定位实际调用者，不能判失效。[D07](d07-wpfgfx-project-static-closure.md) 的独立库表、项目引用和 DEF 目标不能证明消费本 `.inc`，也不能消除其 `$(O)` 等变量的有效取值缺口。

<a id="d02-disposition"></a>
静态父项可勾：1 原键、零本地方法，配置项、声明边及未解析的实际导入边界已处置。正式 `NeedsEvidence`：实际导入者、外部变量求值、有效链接输入和产物。方法 +0／+0，M10 **562／562**，四格 `NotRun`，`Stage3=GlobalLocked`。
