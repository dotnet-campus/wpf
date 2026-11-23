# R04/C07 / M01-F025-M003 / N03 静态补证

仅核 `inline SampleScheduler & EvrPresenter::GetSampleScheduler(void)` 的暂停 seek/scrub 责任：一条原版状态引擎→调度器链，对一条候选本地视频 seek→owner→帧发布链。沿用[既有方法报告](M01-C07-M003.md)及 F025 owner；调用者、宏和运行配置不另计方法。排除初始打开、音频 seek、外部 renderer、设备回退和全量调度调用者；不重开 N04/N06–N08。

**原版**（`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av`）：`wmpstateengine.cpp:4168–4209` 的 seek 后路径要求多层状态均为 Pause、has-video 且启用 scrub，先等 Pause，再排 `BeginScrubArc`；`3000–3073` 可在缓存位置接近时跳过重做，否则调用 `PresenterWrapper::BeginScrub` 后请求 play，并进入等待样本的后续弧。`PresenterWrapper.cpp:39–61` 在 wrapper 锁内取本地 presenter 引用，锁外非空才借 getter 调度，随后释放；`shared/util/UtilLib/UtilMisc.h:67–68` 的宏文本是非空 AddRef/Release，支持该局部持有，不证明实际预处理产物。`EvrPresenter.inl:54–62` / `EvrPresenter.h:695–708` 显示 getter 仅借用宿主值成员，不自行加引用或加锁。`samplescheduler.cpp:724–750,360–426` 显示调度器在合成锁内进冻结模式并等待新混合样本；归还样本后，在等待且已 flush 时清等待标记，重选合成样本、在 state engine 非空时异步投递 `ScrubSampleComposited`，并通知合成。不把投递当成回调已完成。

**候选**（`WpfGfxShape/Code/WpfGfxShape/Core/Av`）：`IndependentMediaIdentity.cs:1229,1233,966–970,1008–1021,761–771,788–817` 的本地 Stdcall 槽 11 `Scrub` 仅记录开关，不调度；槽 7 `Seek` 进入 `BeginSeek`。已打开且有视频 owner 的非音频路径（本地 owner 并不代替原版 has-video 门），仅启用 scrub、目标非 Playing、非 stop 才请求 scrub；无时长时先返回失败，已有 seek 时仅存待处理意图，新提交返回 0 并保存观察任务。`IndependentVideoPlaybackOwner.cs:197–291,328–362,376–378`：命令校验、启动 flush，owner 再用自身 `!_playing` 门；普通 seek 在 flush/定位成功后完成，scrub 则继续读样本，只有像素非空且时间戳不早于目标才可走发布。在 owner 锁内检查未关闭、发布帧，退出锁后清 scrub 并尝试通知，随后结算 seek；无可用帧遇流结束时失败，Pump 异常传给 seek Task，退出清理尝试取消未结算 seek。同步 0 不是发布或最终成功。

**owner 边界**：`IndependentMediaIdentity.cs:158–190,624–637,663–695` 在身份锁内替换 `_owner`，将旧 owner 与先前 `_operation` 交给清理；观察任务持有提交时的 owner，await 后在锁内检查未关闭且仍为当前 owner，才续处理 pending seek 或提交结束状态；异步失败经 `OnFailed` 同样检查当前身份并记录/通知。该检查保护身份状态提交，不证明旧 owner 上所有发布/通知都与原版等价。

**处置**：已补本地候选直接调度边和局部持有证据；一侧借宿主调度器并以 flush/新混合样本触发通知，另一侧由 owner 消费 seek 并以目标时间戳过滤、发布后结算。仍缺同一暂停 seek 输入下，目标接入对槽 11/7 的实际调用顺序，以及原版通知至最终暂停/持帧与候选已发布帧的消费/持帧边界对照；影响为重复 seek 或替换 owner 时向调用方可见的帧和完成次序尚未证实。只证源码局部，实际部署配置 Unknown；保留 `CandidateOnly / NeedsEvidence`、Confirmed0，不判等价、不等价或缺实现。既有 Reviewed 保留，方法/覆盖/发现净增 0；N03、C07 及正式父门不勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 `NotRun`，`Stage3GlobalLocked`。

**历史续接**：本短账原登记的 C07 M005-N05 已交付[静态补证](reconciliation-r04-c07-m005-n05.md)，不再重复分派；当前续接只见[唯一动态索引](index.md#stage2-evidence-blocker)。
