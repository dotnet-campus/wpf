# M02-S2-Q06：计量与堆支持

[方法与支持账](../../checklists/m02-composition/methods-q06.md#meter-heap-support-next) · [组门](../../checklists/m02-composition/checklist-001.md#q06) · [权威续接](../m01-av/index.md#stage2-evidence-blocker)

**范围。** 唯一 owner：M02/A/Q06。仅核下列锚点，路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。不重审运算符，不扩查配置或布局。

| 锚点 | 静态证据 |
| --- | --- |
| `core/uce/cmdbatch.cpp:26`、`core/uce/cmdbatch.h:12` | `MtDefine(CMilCommandBatch, MILRender, "CMilCommandBatch")` 与 `MtExtern(CMilCommandBatch)` 按同一 tag 配对；前者提供计量定义，后者提供声明，是否展开为符号由下列条件决定。 |
| `shared/inc/AvalonDebugP.h:192,214–218` | `#ifdef PERFMETER`：宏已定义时，`Mt(CMilCommandBatch)` 展开为 `g_mtCMilCommandBatch`；`MtExtern` 声明 `extern PERFMETERTAG g_mtCMilCommandBatch`；`MtDefine` 定义同名 `PERFMETERTAG`，以 `DbgExMtRegister("mtCMilCommandBatch", "mtMILRender", "CMilCommandBatch", 0)` 初始化。 |
| `shared/inc/AvalonDebugP.h:229–235` | `PERFMETER` 未定义时，`MtExtern`、`MtDefine` 展开为空，不产生该符号或注册初始化；`Mt(CMilCommandBatch)` 展开为 `("CMilCommandBatch",0)`，逗号表达式结果为零。 |
| `shared/util/UtilLib/MemUtils.h:240–244`、`core/uce/cmdbatch.h:41` | `MemUtils.h` 前置声明 `ProcessHeapImpl`，并外部声明 `ProcessHeapImpl * g_pProcessHeap`；`ProcessHeap` 将 `WPF::g_pProcessHeap` 以 `reinterpret_cast<WPF::Heap*>` 作为堆参数。F011:41 的 `DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CMilCommandBatch))` 同时消费堆参数与计量参数；这些行不提供全局堆指针的定义或初始化。 |

**处置。** 以上是源文本的条件证据，不确认目标构建是否定义 `PERFMETER`、实际注册或计量、堆指针绑定与初始化、运行行为或候选绑定；正式支持及映射验收仍为 NeedsEvidence。注册初始化不单列方法，六个既有运算符不按计量分支重计。

**状态。** Q06 仍 16/16 静态 Reviewed、0 未审（F010 5/5，F011 11/11）；定义、Reviewed、Confirmed、NotImplemented 净增均为 0。M02 全量方法分母 Unknown / MethodInventoryIncomplete；Q06、A、M02 和全局正式门均未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。
