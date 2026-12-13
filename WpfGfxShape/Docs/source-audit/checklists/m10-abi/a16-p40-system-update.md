# A16-P40 系统参数更新调度

Owner `M10-S2-A16` · [领取](a16-p39-event-create.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p40-next)。仅 `:932`。

原 `core/api/exports.cpp:931–936`、`core/dll/wpfgfx.def:55`：无参数、无出参，调用全局显示管理器的 `ScheduleUpdate` 后无条件返回 `S_OK`。`core/common/display.cpp:681–691` 仅原子递增外部更新计数，不在出口同步刷新显示集。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/SystemPolicyExports.cs:20–21` 同名 Stdcall，调用 `Core/ProcessRenderPolicy.cs:25` 的锁内代际递增后返回 0。两边有调度信号，不能据此推定消费者观察同一状态或刷新时机。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。真实消费者、并发/代际观察、两架构出口仍归原组；影响显示设置生效，另领沿实际显示集和候选策略读取点取证。+0／+1，A16 **57／54**、M10 **353／350**。正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P41：`:948`、`:976`、`:1002` 三个 WIC 颜色上下文代理，最后三条已盘点显式键。
