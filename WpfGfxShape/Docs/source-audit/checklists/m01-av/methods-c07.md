# C07 F025真实全签名框

完整定义/体/声明边界及跨C06去重见[inventory](../../inventory/m01-av/methods-c07.md)与[types](../../inventory/m01-av/types-c07.md)。source=SourceLocated；candidate入口均CandidateOnly / NeedsEvidence，方法Reviewed不表示验收。M005–M008四独立报告各实际写入并立即全文回读后，本页才勾选。

- [x] M01-F025-M001 `static inline bool EvrPresenter::IsSoftwareFallbackError(__in HRESULT hr)` — inl25–42，体31–42；h287–291；Reviewed（有限静态），[报告及M001-N01](../../reviews/m01-av/M01-C07-M001.md)既有登记。
- [x] M01-F025-M002 `static inline bool EvrPresenter::IsMandatorySoftwareFallbackError(__in HRESULT hr)` — inl44–52，体50–52；h299–303；Reviewed（有限静态），[报告及M002-N02](../../reviews/m01-av/M01-C07-M002.md)既有登记。
- [x] M01-F025-M003 `inline SampleScheduler & EvrPresenter::GetSampleScheduler(void)` — inl54–62，体60–62；h305–309；Reviewed（有限静态），[报告](../../reviews/m01-av/M01-C07-M003.md)和[N03 定向补证](../../reviews/m01-av/reconciliation-r04-c07-m003-n03.md)已落盘回读；CandidateOnly / NeedsEvidence，窄门不勾，不重计。
- [x] M01-F025-M004 `static inline HRESULT EvrPresenter::CheckForShutdown(__in RenderState::Enum renderState)` — inl64–77，体70–77；h673–677；Reviewed（有限静态），[报告](../../reviews/m01-av/M01-C07-M004.md)和[N04 定向补证](../../reviews/m01-av/reconciliation-r04-c07-m004-n04.md)已落盘回读；CandidateOnly / NeedsEvidence，窄门不勾，不重计。
- [x] M01-F025-M005 `inline CD3DDeviceLevel1 * EvrPresenter::AVSurfaceRenderer::CurrentRenderDevice(void)` — inl82–90，体88–90；h418–422；Reviewed（有限静态），[独立报告](../../reviews/m01-av/M01-C07-M005.md)及[N05 定向补证](../../reviews/m01-av/reconciliation-r04-c07-m005-n05.md)已落盘回读；CandidateOnly / NeedsEvidence，窄门不勾，不重计。
- [x] M01-F025-M006 `inline HRESULT EvrPresenter::AVSurfaceRenderer::FallbackToSoftwareIfNecessary(__in HRESULT hr)` — inl92–105，体98–105；h462–466；Reviewed（有限静态），[独立报告及M006-N06](../../reviews/m01-av/M01-C07-M006.md)已实际写后全文回读；CandidateOnly / NeedsEvidence。
- [x] M01-F025-M007 `static inline bool EvrPresenter::AVSurfaceRenderer::IsTransientError(__in HRESULT hr)` — inl107–116，体113–116；h478–482；Reviewed（有限静态），[独立报告及M007-N07](../../reviews/m01-av/M01-C07-M007.md)和[定向补证](../../reviews/m01-av/reconciliation-r04-c07-m007-n07.md)已落盘回读；CandidateOnly / NeedsEvidence，窄门不勾，不重计。
- [x] M01-F025-M008 `static inline HRESULT EvrPresenter::TreatNonSoftwareFallbackErrorAsUnknownHardwareError(__in HRESULT hr)` — inl118–138，体124–138；h293–297；Reviewed（有限静态），[独立报告](../../reviews/m01-av/M01-C07-M008.md)和[N08 定向补证](../../reviews/m01-av/reconciliation-r04-c07-m008-n08.md)已落盘回读；CandidateOnly / NeedsEvidence，窄门不勾，不重计。

- [ ] 支持/配置/声明闭包验收：Unknown。
- [ ] candidate映射/问题验收：NeedsEvidence，Confirmed0。
- [ ] C07/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁、不修复。
known8 / Reviewed8 / NotReviewed0；本批唯一增量4，M01 Reviewed994→998 / known998；旧994及支持不重计。完整分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun。不推等价、不等价或缺实现；queue不改。
