# M02-S2-Q45：UCE 工程配置

[组](checklist-002.md#q45-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L29) · [物理登记](../../inventory/m02-composition/files-002.md#L45) · [证据账](../../reviews/m02-composition/q45-uce-project.md)。owner M02/F/Q45。

F082 `core/uce/uce.vcxproj:1–99` 为声明式配置；无本地方法、内嵌任务或命令体，引用外部 targets 不计入本文件。只读，不求值或运行。

- [x] <a id="q45-s01"></a>S01 · 架构、输出与导入合同（1–41、98–99）。[证据](../../reviews/m02-composition/q45-uce-project.md#q45-s01)
- [x] <a id="q45-s02"></a>S02 · PCH、编译单元及生成物边界（42–97）。[证据](../../reviews/m02-composition/q45-uce-project.md#q45-s02)
- [x] <a id="q45-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q45-uce-project.md#q45-reconciliation)，不代替正式验收。
- [ ] 正式配置及映射验收；四格 NotRun，Stage3GlobalLocked。
