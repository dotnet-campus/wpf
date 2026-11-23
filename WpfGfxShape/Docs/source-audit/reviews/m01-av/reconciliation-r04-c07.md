# R04/C07：F025 EvrPresenter.inl 有限既有文档对账

范围：[阶段二计划](../../plans/m01-av/stage2-reconciliation.md#L113) · [队列](../../plans/m01-av/queue-c.md#L14) · [物理库存](../../inventory/m01-av/files-001.md#L36) · [完整签名库存](../../inventory/m01-av/methods-c07.md) · [类型与支持](../../inventory/m01-av/types-c07.md) · [真实框](../../checklists/m01-av/methods-c07.md)。只核既有文档；下表行号为报告记录，非本轮读取源码或候选。F025 为 `core/av/EvrPresenter.inl`；h 为 F024 `EvrPresenter.h`。revision/hash Unknown。

| M01-F025 键及完整限定签名 | F025 定义；体；F024 声明 | 专属报告记录的原方法必要支持 | 候选已记录范围及未决证据（Core/ 下的相对路径） |
|---|---|---|---|
| [M001](M01-C07-M001.md) `static inline bool EvrPresenter::IsSoftwareFallbackError(__in HRESULT hr)` | 25–42；31–42；287–291 | M002 分类，F023:2065–2145 错误保留与信号 | `Av/VideoComposition.cs` 1–58、`Av/IndependentVideoPlaybackOwner.cs` 1–77/330–370；N01 缺错误集合→设备选择及合成通知的直接链。 |
| [M002](M01-C07-M002.md) `static inline bool EvrPresenter::IsMandatorySoftwareFallbackError(__in HRESULT hr)` | 44–52；50–52；299–303 | M001 分类，F023:1874–2005 的 mandatory 分支及清理 | `Av/VideoComposition.cs` 1–58、`Av/IndependentVideoPlaybackOwner.cs` 90–106/108–128/305–375、`Av/MediaFoundationSample.cs` 284–317、`Av/IndependentVideoFrameOwner.cs` 35–75；N02 缺 SURFACELOST 到强制软件切换及续调度责任。 |
| [M003](M01-C07-M003.md) `inline SampleScheduler & EvrPresenter::GetSampleScheduler(void)` | 54–62；60–62；305–309 | h695–708 值成员，PresenterWrapper.cpp:34–68 的 scrub 调用 | `Av/IndependentVideoPlaybackOwner.cs` 1–89/90–107/150–197/300–375；N03 缺 scrub/调度直接链与宿主存活证据。 |
| [M004](M01-C07-M004.md) `static inline HRESULT EvrPresenter::CheckForShutdown(__in RenderState::Enum renderState)` | 64–77；70–77；673–677 | F023:192–226 入口锁下的状态门 | `Av/IndependentVideoPlaybackOwner.cs` 90–107/300–375；N04 缺候选关闭状态、入口结果转换及已接受命令结算契约，未核 376 以后。 |
| [M005](M01-C07-M005.md) `inline CD3DDeviceLevel1 * EvrPresenter::AVSurfaceRenderer::CurrentRenderDevice(void)` | 82–90；88–90；418–422 | h504–530 裸指针字段，F023:3455–3489 设备更新/消费 | `Av/SystemVideoSample.cs` 1–85、`Direct3D9Device.cs` 28–53；N05 缺设备身份、直接调用、持有期与线程契约。 |
| [M006](M01-C07-M006.md) `inline HRESULT EvrPresenter::AVSurfaceRenderer::FallbackToSoftwareIfNecessary(__in HRESULT hr)` | 92–105；98–105；462–466 | 报告头部读取窗口 h462–471；M001/M002，F023:2825–2880/3455–3489/3501–3540 | `Av/SystemVideoSample.cs` 1–85、`Direct3D9Device.cs` 28–48；N06 缺软件设备选择和回退结果/触发错误的转换责任。 |
| [M007](M01-C07-M007.md) `static inline bool EvrPresenter::AVSurfaceRenderer::IsTransientError(__in HRESULT hr)` | 107–116；113–116；478–482 | F023:2825–2880 的局部无新帧/成功转换 | `Av/VideoComposition.cs` 1–58、`Av/SystemVideoSample.cs` 22–65；N07 缺两类瞬态状态经 `BeginComposition` 的直接来源及转换责任。 |
| [M008](M01-C07-M008.md) `static inline HRESULT EvrPresenter::TreatNonSoftwareFallbackErrorAsUnknownHardwareError(__in HRESULT hr)` | 118–138；124–138；293–297 | M001/M002，F023:3430–3443 清理尾部 | `Direct3D9Device.cs` 28–48、`Av/SystemVideoSample.cs` 1–85、`Av/VideoComposition.cs` 32–49；N08 缺硬件操作→AV 错误策略及媒体类型未设特例。 |

D（唯一库存定义键）= R（八份专属报告标题/签名键）= C（八个真实 Reviewed `[x]`）= {F025 M001–M008}；逐键正反查，D−R、R−D、D−C、C−D、R−C、C−R 仅限既有文档为空。每键 SourceLocated，source/candidate-review 均为有限静态 Reviewed；N01–N08 均 CandidateOnly / NeedsEvidence，C07 Confirmed0，不另建问题、不判等价或缺实现。

[头目录](../../inventory/m01-av/c06-header-closure.md#L29)的八条配对声明与 h715 包含仅回连 F025；外层 5、renderer 3，静态 5、非静态 3。F023 的 `ProcessSamplesData`（M077）及 C06 其余定义/宏体不迁入，2 个普通仅声明、4 个禁复制与共享支持不增键。既有类型页未列出 F025 新类型、额外宏实例、模板或条件定义键；不把文本局部当成真实预处理/配置闭包。实际包含链、SDK/HRESULT、宏/生成、ABI 和消费者仍 Unknown。物理表 NE/P/待建、[组框](../../checklists/m01-av/checklist-002.md#L30) PendingExpansion 与方法账并存；粗入口路径和旧计数快照以专属报告及动态索引为准，不改原表/报告/真实框。

原→候选尚缺八项直接责任映射（见表）；候选→原尚缺播放命令/关闭、sample 租约、合成通知和设备状态消费者的反向 owner 与调用槽。一个具体证据卡点：M006-N06 现有材料只到负值传播和设备重建标记，缺从分类命中到候选软件设备选择的直接调用点、实际配置及返回 HRESULT 责任；未取得前不能验收 C07/R04，不把取证或 R05 当成已授权续接。

有限文档组 +1、覆盖键 +8、组外片 +0；known/Reviewed/Confirmed/NotImplemented 均 +0。累计 **24/51 组（513 键）＋B07 十二组外片（113 键）＝626 键**；余 27 组含 B07，85 物理文件尚未全核。R04 有限文档 7/7；C07 Reviewed8/known8、M01 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。

仅登记 C07 有限文档子门。C07 整组、R04、B07/B08 整组与 R03、E012/支持闭包、M01 与全 13 模块阶段二正式父门不勾；Balance/Rate 不开放，Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码或候选正文，未构建、测试或执行，未用终端脚本、未再次委派、未处理 artifacts；未启动后续任务。
