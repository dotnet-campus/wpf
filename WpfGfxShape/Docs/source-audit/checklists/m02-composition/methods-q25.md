# M02-S2-Q25：绘图上下文接口

[组](checklist-001.md#q25-expansion-next) · [队列](../../plans/m02-composition/queue-001.md#L36) · [物理登记](../../inventory/m02-composition/files-001.md#L57) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q25。

F045 `core/uce/idrawingcontext.h:1–154`：一个显式虚内联，17 条纯虚声明（9 个绘图、7 个栈操作、1 个 ApplyRenderState）。无本地宏生成体或预处理条件。Q14 的覆盖实现按其物理定义，仅在支持片回连；默认内联不是 Q14 的 override。候选比较边不计入原分母。

- [x] <a id="q25-b01"></a>B01 · **F045:M001** `virtual BOOL IDrawingContext::IsBounding()` · 136–139。[证据](../../reviews/m02-composition/q25-drawing-interface.md#q25-b01)
- [x] <a id="q25-s01"></a>S01 · F045:12–30,36–98，前置类型与九条绘图纯虚合同。[证据](../../reviews/m02-composition/q25-drawing-interface.md#q25-s01)
- [x] <a id="q25-s02"></a>S02 · F045:103–130,141–149，七条栈操作及 ApplyRenderState 纯虚合同。[证据](../../reviews/m02-composition/q25-drawing-interface.md#q25-s02)
- [x] <a id="q25-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q25-drawing-interface.md#q25-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收：`mapping=NeedsEvidence / finding=NeedsEvidence`；四格 NotRun，Stage3GlobalLocked。
