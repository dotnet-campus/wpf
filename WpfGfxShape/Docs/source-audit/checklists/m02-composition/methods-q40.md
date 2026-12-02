# M02-S2-Q40：旧版 ETW 数据清单

[组](checklist-002.md#q40-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L24) · [物理登记](../../inventory/m02-composition/files-002.md#L37) · [组账](../../reviews/m02-composition/q40-schedule-manifest.md)。owner M02/F/Q40。

F074 `core/uce/schedule-manifest.xml:1–350` 全文为 XML 事件数据，无本地可执行定义。按物理范围拆独立支持片；各事件不是独立方法。

- [x] <a id="q40-s01"></a>S01 · F074:1–91 容器、VBlank 等待/统计起始布局。[证据](../../reviews/m02-composition/q40-schedule-manifest.md#q40-s01)
- [x] <a id="q40-s02"></a>S02 · F074:92–204 帧处理、渲染、呈现及速率统计布局（独占）。[证据](../../reviews/m02-composition/q40-schedule-manifest.md#q40-s02)
- [x] <a id="q40-s03"></a>S03 · F074:206–350 帧时间、方案、抖动和复位布局（独占）。[证据](../../reviews/m02-composition/q40-schedule-manifest.md#q40-s03)
- [x] <a id="q40-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q40-schedule-manifest.md#q40-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
