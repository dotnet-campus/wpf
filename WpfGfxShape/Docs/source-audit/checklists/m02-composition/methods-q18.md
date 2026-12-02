# M02-S2-Q18：F031/F032 全局定义

[组](checklist-001.md#q18-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L29) · [物理登记](../../inventory/m02-composition/files-001.md#L43) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q18。

已实读 `core/uce/global.cpp:1–224`、`global.h:1–42`。F031 四个物理定义，F032 无方法定义；`global.h:27–39` 四条配对声明不重计。`cpp:15–57` 的 PCH、诊断宏、全局锁、媒体指针、两个计数、借用声明及 PRERELEASE 记录开关按支持项处理；宏展开和全局对象隐式生命周期不作为独立源码方法。F032 的前置声明及 extern（17–25）亦属支持。

- [x] <a id="q18-b01"></a>B01 · **F031:M001** `HRESULT EnsurePartitionManager(int nPriority)` · 76–124，独占。[证据](../../reviews/m02-composition/q18-global-lifecycle.md#q18-b01)
- [x] <a id="q18-b02"></a>B02 · **F031:M002** `void ReleasePartitionManager()` · 142–175，独占，PRERELEASE 额外负计数诊断。[证据](../../reviews/m02-composition/q18-global-lifecycle.md#q18-b02)
- [x] <a id="q18-b03"></a>B03 · **F031:M003** `HRESULT UpdateSchedulerSettings(int nPriority)` · 189–200。[证据](../../reviews/m02-composition/q18-global-lifecycle.md#q18-b03)
- [x] **F031:M004** `HRESULT GetCompositionEngineComposedEventId(__out_ecount(1) UINT *pcEventId)` · 209–220，同 B03。[证据](../../reviews/m02-composition/q18-global-lifecycle.md#q18-b03)
- [x] <a id="q18-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q18-global-lifecycle.md#q18-reconciliation)，不代替正式验收。

- [ ] 支持与映射验收：实际项目/PCH、诊断分支、全局对象的初始化/关闭、配置绑定及双架构 ABI；正式门未勾，四格 NotRun，Stage3GlobalLocked。
