# M02-S2-Q05：F008 `THR` / `IFC` / `RRETURN` 静态补证

[方法与支持账](../../checklists/m02-composition/methods-q05.md#hresult-macro-support) · [正式待证](../../checklists/m02-composition/methods-q05.md#pending-evidence) · [组门](../../checklists/m02-composition/checklist-001.md#q05) · [权威续接](../m01-av/index.md#stage2-evidence-blocker)

**范围。** Owner M02/C/Q05；源码路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。只核 `core/uce/clipstack.cpp:60,63,82` 与直接宏分支；不展开诊断函数体，不重审方法，不追 C6 或 Q25。

| 消费或直接分支 | 源码口径 |
| --- | --- |
| F008:60（M002），`instrumentationapi.h:434–441,507–515,707` | `IFC` → `IFGOTO(Cleanup, …)`：`m_clipStack.Push(rcPrevClip)` 经 `THR` 求值一次，结果赋给 `hr`。仅 `FAILED(hr)` 时调用 `MilInstrumentationCallHRCheckFunction`（传 `hr`、配置标志、列表/长度和行号），若其返回则跳到 `Cleanup`；非失败自然落入同一标签，不走该失败检查。 |
| F008:63（M002）、:82（M003），`instrumentationapi.h:178,195–211,242–243,304–313` | `RRETURN` → `RRETURN3(…, S_OK, S_OK, S_OK)`：实参求值一次存入 `const HRESULT __hr`；`MILCHECK_RETURNVALUE` 将该值、配置标志（含 `RRETURN_ADDFLAGS`）、列表/长度、行号与三个 `S_OK` 交给 `MilCheckReturnValue`，未额外放行 `S_FALSE` 等成功码。若检查返回，宏原样返回暂存值，不将其改写为 `S_OK`。:63 用已赋的 `hr`，不重做入栈；:82 直接对 `THR(m_clipStack.Push(rcClip))` 取值，无 `IFC` 的失败跳转或检查。 |
| 两处入栈的 `THR`，`AvalonDebugP.h:675–697,729–745,775–799` | 外层条件是 C++ 且 `DBG == 1` 或 `RETAILDEBUGLIB == 1`（两者取或后再与 C++ 取且）。不满足外层条件，或满足但定义了 `_PREFAST_`，均直接展开为 `(x)`。否则经 `TraceHR((x), FALSE, #x, __FILE__, __LINE__)`：定义 `_PREFIX_` 时只保留第一个实参；未定义时转 `DbgExTraceHR`。各展开只有一处 `x` 求值，字符串化不重复求值；跟踪分支向后传的是跟踪函数返回值，不单凭宏断言其与输入恒等。 |

**待证与状态。** Win32 和 x64 原生目标的实际预处理、配置标志/列表、跟踪与检查是否触发或返回，以及故障 HRESULT 和副作用，须分别取证；本账不证明托管映射。x86 Managed / x64 Managed / x86 Native / x64 Native 均 **NotRun**；`Stage3GlobalLocked`。支持及映射仍为 `NeedsEvidence`；Q05 仍 15/15 静态 Reviewed、0 未审，定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。Q05、C 子域、M02 与全局正式门未勾。未用终端、脚本或再委派；未改源码，未构建、测试、运行或处理 artifacts。后继仅见权威续接。
