# M02-S2-Q05：F008 `Verify` 宏诊断静态补证

[方法与支持账](../../checklists/m02-composition/methods-q05.md#verify-diagnostic-support) · [正式待证](../../checklists/m02-composition/methods-q05.md#pending-evidence) · [组门](../../checklists/m02-composition/checklist-001.md#q05) · [权威续接](../m01-av/index.md#stage2-evidence-blocker)

**范围。** owner M02/C/Q05；源码路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。仅核 `core/uce/clipstack.cpp:99,123` 和 `Verify` 的直接条件/转接。直接定义在 `shared/inc/AvalonDebugP.h`，`shared/util/UtilLib/instrumentationapi.h` 不定义或直接转接 `Verify`；本批不展开 HRESULT 宏或断言处理函数体。

- `clipstack.cpp:99`（F008:M004）：`Verify(m_clipStack.Pop(NULL))` 用 `Pop` 返回值作谓词。
- `clipstack.cpp:123`（F008:M005）：仅在非空分支用 `Verify(SUCCEEDED(m_clipStack.Top(prcClip)))` 检查读顶 HRESULT；这里不向调用者传播 HRESULT，也不在失败时另写输出。

| `AvalonDebugP.h` 条件（文件行） | 源码口径 |
| --- | --- |
| `defined(ANALYSIS)`（19–20、403–416、505–530） | 任一 `_PREFIX_` / `_PREFAST_` 定义时，头内定义 `ANALYSIS=1`；该分支测是否定义，不测数值。`Verify(x)` → `FreAssert(x)` → `__analysis_assume((x))`，是静态分析假设，不是运行时求值或断言；不能据此认定两个栈调用的副作用执行。后两处非分析定义均不覆盖它。 |
| 非分析且 `!DBG && !RETAILDEBUGLIB`（505–518） | `((x) ? 0 : 0)` 仍求值一次谓词，两分支均为 0，不报断言；不能把 `Verify` 当作同分支展开为空的 `Assert`。 |
| 非分析且 `DBG` 或 `RETAILDEBUGLIB` 非零（526–534、443–448、471–479、263–315） | `Verify` → `Assert` → `FreAssert` → `FREASSERT`；`defined(NT_FREASSERT) && 0` 使 `NT_FREASSERT` 转接不可选。该头在 `NTDDI_VERSION >= NTDDI_WINXP` 下给出 `FREASSERT`：谓词求值一次，真返回 `TRUE`，假将表达式文本、函数、文件和行传给 `AssertW`，若其返回则宏结果为 `FALSE`。不推定断言处理会中断、终止或继续。 |

**目标与状态。** x86 Native（Win32）和 x64 Native（x64）均为 **NotRun**，各自的宏值、实际预处理、调用副作用和失败诊断均未验证，互不继承。x86 Managed 与 x64 Managed 各为 **NotRun**，此原生宏文本不验证托管候选。支持与映射均为 `NeedsEvidence`；Q05 仍 15/15 静态 Reviewed、0 未审，定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。Q05、C 子域、M02 和全局正式门未勾，Stage3GlobalLocked。未用终端、脚本或再委派；未改源码，未构建、测试、运行或处理 artifacts。下一批只由权威续接登记，不自动领取。
