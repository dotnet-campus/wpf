# M07 D-perf：整组定义、支持与候选对账

<a id="d-perf-reconciliation"></a>

[物理账](../../inventory/m07-text/files-001.md#L24) ↔ [原队列](../../plans/m07-text/queue-001.md#L18) ↔ [组页](checklist-001.md#d-perf-task) ↔ [独立签名与 P1–P3](methods-d-perf.md#d-perf-local)。旧方法只回链。

- **定义覆盖。** F010:25–37 含导出签名的两个互斥体，F011:37–198 启用分支含十个独立定义：外层累加器三项、嵌套登记器四项、计数源一项、作用域对象两项。禁用分支仅空宏，外部 `apifunc.cpp:18` 只声明，不重计。十二个既有定义均已静态 Reviewed，无未展开显式定义、重复键或另一个自由函数。
- **支持链。** F010:23→`precomp.h`→`glyph.h:28`→F011；F010:30 静态登记器是对象定义，F011:141 是声明。F011:39 的采样数宏在下述原范围仅命中定义，无已见执行体依赖；190–196 的宏启用时用字符串化标题声明全局累加器、构造作用域采样对象，禁用时不求值实参。原 `WpfGfx` 实查 `SIMPLE_PERF_SAMPLES_NUM|\bDumpInstrumentationData\b|\bDeclarePerfAcc\s*\(|\bMeasurePerf\s*\(`：可见实际宏用点为 `bilinearspan.cpp:48,651`，导出端只另见上述声明，未定位显式调用；不排除异名或外部入口。原支持分支已展开，不推实际定义、初始化顺序或日志文件已生成。
- **候选与阶段边界。** `WpfGfxShape/Code/WpfGfxShape` 实查 `SIMPLE_PERF_SAMPLES_NUM|DeclarePerfAcc|MeasurePerf|perfDump\.txt|DumpInstrumentationData|ColorSource_Image_ScanOp` 无命中；沿用 [C3](../../plans/m07-text/mapping.md#L13) 与[计数源](d-perf-counter-review.md#d-perf-counter)证据，不判缺实现/等价。P1 由原组核有效宏、平台与候选入口；P2 核绑定目标的登记/输出/销毁次序；P3 核实际返回 ABI 与计数及串行合同。当前未取得目标产物和执行证据，源码差集为空不替代正式验收。

F010/F011 本地支持及候选排查范围均已记账，定义/Reviewed 净增 0；正式门不变，四格 NotRun，Stage3GlobalLocked。
