# I01-P07 通道闭批、提交、同步刷新与呈现

Owner `M10-S2-I01` · [领取](i01-p06-channel-lifetime.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p07-next)。原 `WpfGfx/include/exports.cs:423–503,533–546`，四个 `DUCE.Channel` 实例本体不受条件指令包围；不重计 P02 导入或 P06 的 Close。

| 原定义键／独立签名 | 有限静态合同 |
|---|---|
| `I01:431` `internal void DUCE.Channel.Commit()` | 零通道句柄直接返回；否则调用 `MilConnection_CommitChannel` 并检查 HRESULT，无额外闭批或等待。 |
| `I01:460` `internal void DUCE.Channel.CloseBatch()` | 零通道句柄直接返回；否则调用 `MilConnection_CloseBatch` 并检查 HRESULT，无额外提交。 |
| `I01:487` `internal void DUCE.Channel.SyncFlush()` | 零通道句柄直接返回；否则通过 `MilCoreApi.MilComposition_SyncFlush` 转交句柄、检查 HRESULT。包装本体没有独立等待、超时或重试；阻塞语义需下游证据。 |
| `I01:543` `internal void DUCE.Channel.Present()` | 直接传 `_pConnection` 到 `WgxConnection_SameThreadPresent` 并检查 HRESULT，不检查 `_hChannel` 或 `_isSynchronous`。不能把注释的异步 no-op 说成包装内分支。 |

在 `WpfGfxShape/Code` 以内文四个对应入口名定位 `Abi/UceChannelExports.cs:80–119,433–484`，仅记底层候选支持边：CloseBatch 校验生命周期后转交；Commit 区分直接提交与调度器入队；SyncFlush 闭批后直提或入 barrier，调度线程调用返回错误，等待在锁外；Present 校验连接线程、拒绝调度器连接及重入，再遍历根分区。包装的零句柄短路与候选入口对无效身份的拒绝处于不同层，不能直接判差异；候选对调度器连接返回错误，原注释的异步 no-op 须另核原生入口与调用者。实际解析、同步完成点、提交失败传播和可观察呈现仍 `NeedsEvidence`，后续对照原生入口、批队列与调用约束。

有限方法 +4／+4，支持包和导入不增。I01 `PendingExpansion`，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P08：核 `exports.cs:548–685` 的资源创建／加引用、复制、释放与计数四个 `Channel` 包装；复用 P01/P04 声明，不再计导入。
