# C07 F025完整方法短页

F025=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/EvrPresenter.inl；h=同目录EvrPresenter.h。按inl定义顺序编号；定义含修饰/签名，体含首尾花括号。static取头声明，inl注释static不误当不同方法。全文1–140核读，恰8体；无附加宏方法。

| 键M01-F025- | 完整限定签名 | 定义；体 | h声明 | 状态 |
|---|---|---|---|---|
| M001 | `static inline bool EvrPresenter::IsSoftwareFallbackError(__in HRESULT hr)` | 25–42；31–42 | 287–291 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M001.md) |
| M002 | `static inline bool EvrPresenter::IsMandatorySoftwareFallbackError(__in HRESULT hr)` | 44–52；50–52 | 299–303 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M002.md) |
| M003 | `inline SampleScheduler & EvrPresenter::GetSampleScheduler(void)` | 54–62；60–62 | 305–309 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M003.md)／[N03 补证](../../reviews/m01-av/reconciliation-r04-c07-m003-n03.md)，CandidateOnly / NeedsEvidence，不重计 |
| M004 | `static inline HRESULT EvrPresenter::CheckForShutdown(__in RenderState::Enum renderState)` | 64–77；70–77 | 673–677 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M004.md)／[N04 补证](../../reviews/m01-av/reconciliation-r04-c07-m004-n04.md)，CandidateOnly / NeedsEvidence，不重计 |
| M005 | `inline CD3DDeviceLevel1 * EvrPresenter::AVSurfaceRenderer::CurrentRenderDevice(void)` | 82–90；88–90 | 418–422 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M005.md)／[N05 补证](../../reviews/m01-av/reconciliation-r04-c07-m005-n05.md)，CandidateOnly / NeedsEvidence，不重计 |
| M006 | `inline HRESULT EvrPresenter::AVSurfaceRenderer::FallbackToSoftwareIfNecessary(__in HRESULT hr)` | 92–105；98–105 | 462–466 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M006.md) |
| M007 | `static inline bool EvrPresenter::AVSurfaceRenderer::IsTransientError(__in HRESULT hr)` | 107–116；113–116 | 478–482 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M007.md)／[N07 补证](../../reviews/m01-av/reconciliation-r04-c07-m007-n07.md)，CandidateOnly / NeedsEvidence，不重计 |
| M008 | `static inline HRESULT EvrPresenter::TreatNonSoftwareFallbackErrorAsUnknownHardwareError(__in HRESULT hr)` | 118–138；124–138 | 293–297 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C07-M008.md)／[N08 补证](../../reviews/m01-av/reconciliation-r04-c07-m008-n08.md)，CandidateOnly / NeedsEvidence，不重计 |

known8 / Reviewed8 / NotReviewed0；本批known不变，M01 known998 / Reviewed998。M005–M008四独立报告逐文件实际写后立即全文回读，再勾真实框且已全文回读；本页同键登记。本批唯一增量4（994→998），旧994及支持不重计。C0694不重计；具体去重和支持排除见[types](types-c07.md)。每项source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；candidate入口均CandidateOnly / NeedsEvidence，尚无逐方法映射结论。真实框见[全签名清单](../../checklists/m01-av/methods-c07.md)。

- [ ] 支持/配置闭包、candidate及问题验收：Unknown / NeedsEvidence。
- [ ] C07/M01/全13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁。
完整分母Unknown / MethodInventoryIncomplete；NotRun，不修复、不推等价或缺实现。
