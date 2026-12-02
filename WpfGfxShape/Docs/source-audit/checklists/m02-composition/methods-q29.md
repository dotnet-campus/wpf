# M02-S2-Q29：UCE 预编译头支持

[组](checklist-002.md#q29-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L13) · [物理登记](../../inventory/m02-composition/files-002.md#L15) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q29。

实读 F052 `core/uce/precomp.cpp:1–6` 和 F053 `precomp.hpp:1–92`。本地可执行定义 0：仅包含、对象式宏、取消定义和条件。SDK/聚合头里的物理方法或 GUID 数据不计入这两个文件，跨模块只引用。

- [x] <a id="q29-s01"></a>S01 · F052 PCH 生产单元及工程 Create/Use 合同。[证据](../../reviews/m02-composition/q29-uce-pch.md#q29-s01)
- [x] <a id="q29-s02"></a>S02 · F053:20–75 SDK、宏屏蔽和渲染依赖（独占）。[证据](../../reviews/m02-composition/q29-uce-pch.md#q29-s02)
- [x] <a id="q29-s03"></a>S03 · F053:77–91 数学、GUID、UCE/资源与延迟调用（独占）。[证据](../../reviews/m02-composition/q29-uce-pch.md#q29-s03)
- [x] <a id="q29-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q29-uce-pch.md#q29-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收；四格 NotRun，Stage3GlobalLocked。
