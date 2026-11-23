# R05/D01：CompositionNotifier 有限既有文档对账

[计划](../../plans/m01-av/stage2-reconciliation.md) · [D 队列](../../plans/m01-av/queue-d.md) · [物理库存](../../inventory/m01-av/files-001.md#L23) · [方法库存](../../inventory/m01-av/methods-001.md) · [类型](../../inventory/m01-av/types-001.md) · [真实框](../../checklists/m01-av/methods-d01.md) · [I001](../../issues/m01-av/M01-AV-I001.md)。只核既有文档。物理定义 owner 为 M01/F012 `core/av/CompositionNotifier.cpp`，均 default（方法体内无显式条件分支，非实际配置结论）；h 为 F013 `CompositionNotifier.h`。以下为报告中的路径/行，不是本轮源码读取；cs 为候选 `Core/Av/CompositionNotifier.cs`。

| F012 键及完整签名 | cpp / h | 专属报告及记录边界 |
|---|---|---|
| M001 `CompositionNotifier::CompositionNotifier(void)` | 12–19 / 28–30 | [B001](M01-B001.md)：cs:11–20 构造切片，Init 仅调用边。 |
| M002 `CompositionNotifier::~CompositionNotifier(void)` | 21–30 / 32–34 | [B002](M01-B002.md)：cs:9–108 无直接销毁入口；Unmapped，不由 GC 或 Dispose 代配。 |
| M003 `HRESULT CompositionNotifier::Init(__in MediaInstance* pMediaInstance)` | 41–60 / 36–39 | [B003](M01-B003.md)：cs:11–20、`MediaInstance.cs`:8–26；锁和原 owner 仅必要切片。 |
| M004 `HRESULT CompositionNotifier::RegisterResource(__in CMilSlaveVideo* pCMilSlaveVideo)` | 62–85 / 41–44 | [B004](M01-B004.md)：cs:9–46、原 `UniqueList.inl`:33–77；真实业务持有未证。 |
| M005 `void CompositionNotifier::UnregisterResource(__in CMilSlaveVideo* pCMilSlaveVideo)` | 87–104 / 46–49 | [B005](M01-B005.md)：cs:48–62；`VideoSlave.cs` 接口/注销切片不证明 provider 接入。 |
| M006 `void CompositionNotifier::NotifyComposition(void)` | 116–160 / 51–54 | [B006](M01-B006.md)：cs:64–85、字段 11–14；锁内遍历与锁外快照时序区别未作业务验收。 |
| M007 `void CompositionNotifier::InvalidateLastCompositionSampleTime(void)` | 170–195 / 56–59 | [B007](M01-B007.md)：cs:87–99、字段 11–12、接口 3–7；Scheduler/VideoSlave 仅调用切片。 |
| M008 `void CompositionNotifier::NeedUIFrameUpdate(void)` | 206–215 / 61–64 | [B008](M01-B008.md)：cs:101–107；原转发与候选 `Abi/MediaExports.cs`:79–88 为切片，slot21 实际接入未证。 |

逐键正反查：唯一库存定义 D、专属报告 R、真实 Reviewed[x] C 均为 F012 M001–M008，六向差集仅限该文档集合为空。八键皆 SourceLocated / Reviewed，7 CandidateMapped、M002 Unmapped；M001 NoneRecorded，M002–M008关联同一 I001 NeedsEvidence。旧报告当批未审/下一方法快照不作当前状态，类型页的类型级 NotReviewed 不覆盖方法框。

F013 八配对声明只回连 F012。F013-D001 `CompositionNotifier(const CompositionNotifier&)` h:70–72、D002 `CompositionNotifier& operator=(const CompositionNotifier&)` h:74–77 仅声明，跨文件定义及配置 Unknown；h:20 pragma、h:22 前置声明、h:89 模板使用及其他 owner 依赖不重计。cpp:6–7 PCH/`CompositionNotifier.tmh`、TRACEF/LogAVDataM 的 F004/F009/F028 producer/consumer、宏/生成、SDK/ABI 及实际配置 Pending / Unknown，不填零。

原→候选缺直接析构映射、合法关闭/注销/在途排空和初始化失败/异常责任；候选→原缺 `ICompositionVideoNotification`、实际 provider/slot21 业务 owner 及新增/隐式实体闭包。正式最小补证为可达的 slot21→Notifier 创建/持有/调用及 Need→Notify 调度/排空合同，另派；I001 不关闭，D01/R05/M01 正式父门不勾。有限组 +1、键 +8，组外片及 known/Reviewed/Confirmed/NotImplemented 不变。四格 NotRun；Stage3GlobalLocked。
