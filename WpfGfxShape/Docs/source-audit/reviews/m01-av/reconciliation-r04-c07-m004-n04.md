# R04/C07 / M01-F025-M004 / N04 静态补证

仅核原版媒体类型查询的 shutdown 返回，以及候选本地 Close 的同步返回、命令接纳和异步清理。支持调用不另计；不重开 N06/N07/N08，不扩外部 renderer、硬件取帧或目标媒体分支。

**原版同步查询**（`src/Microsoft.DotNet.Wpf/src/WpfGfx`）：`core/av/evrpresenter.cpp:201–223` 先 `CHECKPTRARG(ppIMediaType)`，空指针走 `E_INVALIDARG`，先于 shutdown 判断；非空时在 `m_csEntry` 的 guard 内调用 `IFC(CheckForShutdown(m_renderState))`。`core/av/EvrPresenter.inl:64–77` 只按枚举返回 `MF_E_SHUTDOWN` 或 `S_OK`，并不执行关闭；shutdown 失败跳 `Cleanup`，不运行 `SetInterface`，不写该输出槽，`RRETURN(hr)` 返回失败值。非 shutdown 路径才执行 `SetInterface`，不能由此推所有非 shutdown 状态都业务可用。`shared/util/UtilLib/instrumentationapi.h:242–243,304–313,479–488,507–515,673,707` 支持该控制流和返回；`shared/inc/AvalonDebugP.h:680–697,729–742` 与 `shared/debug/DebugLib/DebugLib.cxx:433–436` 可见传值/跟踪分支，不声称已验证实际预处理配置或 SDK 数值。

**候选同步 Close**（`WpfGfxShape/Code/WpfGfxShape/Core/Av`）：`IndependentMediaIdentity.cs:18,132–150,819–863,957–960,1219–1227,1243` 的本地槽 5 是 Stdcall `Close`，不是槽 22 的 `Shutdown`。注册表不解析该指针时返回 `ClosedError`（`0x80000013`）；命中时首次在身份锁内标记停止/关闭、摘除 owner/事件、置 Closed 并保存清理任务，重复 Close 不重新启动该链。正常同步路径在锁外执行事件 Dispose（如果有）后返回 `0`，不等待清理任务；入口没有把同步异常换成 HRESULT 的 catch，也不读取异步结果。`ClosedError` 不是本处对已关闭但仍可解析身份的查询结果。

**候选命令接纳**：`IndependentVideoPlaybackOwner.cs:90–106,305–318,327–365` 的 `Enqueue` 与 `CloseAsync` 共用 owner 锁；关闭后新入队同步抛 `ObjectDisposedException`。关闭前入队只表示接纳：委托运行时若看见 `_closing` 则取消其 Task，否则运行并以成功或异常结算；通过检查的在途委托不能仅因随后关闭就算已取消。`CloseAsync` 首次置 `_closing`、停时钟、请求 reader 取消、停止接纳并唤醒；正常退出循环后排空已接纳队列。命令 Task 的取消/错误不是 Close 的同步 HRESULT，也不自动就是 owner 清理错误。

**候选异步结算**：owner 的 `Run` finally 保存并释放 reader、释放帧，尝试取消未结算的 play/preroll/seek，再释放命令队列和唤醒句柄；所收集的释放异常以单个异常或 `AggregateException` 使 `_closed` fault，否则成功。owner `_completion` 等 `_closed`，并在 finally `Join` 后结算（`IndependentVideoPlaybackOwner.cs:81–88,321–325,364–387`）。`IndependentMediaIdentity.cs:89,375–382,856,892–895,920–945` 的 `CompleteCloseAsync` 聚合 owner、前序操作/退出事件/旧清理、音频退役及被摘除的事件代理完成任务，保存在 `_operation` / `_cleanup`；`Completion` 暴露当前 `_operation`。末次 Release 的异步释放路径观察该任务、记录错误并释放身份；Release 的同步返回是引用计数，不是清理 HRESULT。

**处置 / 真实阻碍**：静态可见边界已定位，但未定位承担同一媒体类型查询职责的候选入口，或证明其关闭状态、输出与调用方可见 HRESULT 的绑定；因此不能将查询拒绝、Close 接纳、命令取消和资源清理判为等价，也不反推不等价或缺实现。N04 保持 `CandidateOnly / NeedsEvidence`、Confirmed0；要推进正式验收，需另获同职责调用边及合同证据，不能以重读本地 Close 链代替。本轮无后续启动。既有有限 Reviewed 保留，方法、覆盖和发现净增 0；窄门及父门不勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 `NotRun`；`Stage3GlobalLocked`。
