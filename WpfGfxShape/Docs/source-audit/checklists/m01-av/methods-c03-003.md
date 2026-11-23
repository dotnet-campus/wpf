# C03 方法框003：M031–M043

[完整位置清单](../../inventory/m01-av/methods-c03-003.md)；[总目录](../../inventory/m01-av/types-c03.md)；[前页](methods-c03-002.md) / [后页](methods-c03-004.md)。DBG!=0；全项SourceLocated；M031–M043 Reviewed（有限静态）。枚举不勾框。

- [x] M031 / M01-F026-M031 `HRESULT STDMETHODCALLTYPE CFakePP::NeedUIFrameUpdate()` — [报告](../../reviews/m01-av/M01-C03-M031.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M032 / M01-F026-M032 `HRESULT STDMETHODCALLTYPE CFakePP::Shutdown()` — [报告](../../reviews/m01-av/M01-C03-M032.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M033 / M01-F026-M033 `HRESULT STDMETHODCALLTYPE CFakePP::ProcessExitHandler()` — [报告](../../reviews/m01-av/M01-C03-M033.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M034 / M01-F026-M034 `HRESULT STDMETHODCALLTYPE CFakePP::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` — [报告](../../reviews/m01-av/M01-C03-M034.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M035 / M01-F026-M035 `HRESULT STDMETHODCALLTYPE CFakePP::BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pbFrameReady)` — [报告](../../reviews/m01-av/M01-C03-M035.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M036 / M01-F026-M036 `HRESULT CFakePP::CreateDevice(__deref_out CD3DDeviceLevel1 **ppD3DDevice)` — [报告](../../reviews/m01-av/M01-C03-M036.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M037 / M01-F026-M037 `HRESULT STDMETHODCALLTYPE CFakePP::BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_out_ecount(1) IWGXBitmapSource **ppWGXBitmapSource)` — [报告](../../reviews/m01-av/M01-C03-M037.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M038 / M01-F026-M038 `HRESULT STDMETHODCALLTYPE CFakePP::EndRender()` — [报告](../../reviews/m01-av/M01-C03-M038.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M039 / M01-F026-M039 `HRESULT STDMETHODCALLTYPE CFakePP::EndComposition(__in CMilSlaveVideo *pCaller)` — [报告](../../reviews/m01-av/M01-C03-M039.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M040 / M01-F026-M040 `HRESULT STDMETHODCALLTYPE CFakePP::GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent)` — [报告](../../reviews/m01-av/M01-C03-M040.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M041 / M01-F026-M041 `HRESULT STDMETHODCALLTYPE CFakePP::GetContentRect(__out_ecount(1) MilPointAndSizeL *prcContent)` — [报告](../../reviews/m01-av/M01-C03-M041.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M042 / M01-F026-M042 `HRESULT STDMETHODCALLTYPE CFakePP::RegisterResource(__in CMilSlaveVideo *pSlaveVideo)` — [报告](../../reviews/m01-av/M01-C03-M042.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M043 / M01-F026-M043 `HRESULT STDMETHODCALLTYPE CFakePP::UnregisterResource(__in CMilSlaveVideo *pSlaveVideo)` — [报告](../../reviews/m01-av/M01-C03-M043.md)，Reviewed（有限静态），映射NeedsEvidence。

候选粗入口A=VideoComposition.cs、B=IndependentVideoPlaybackOwner.cs（完整路径见总目录），全部CandidateOnly / NeedsEvidence，非逐方法映射。M031–M038既有登记不重复计数；本次逐份完整回读M039–M043五份既有独立报告，核对完整限定签名、methodId及库存003已有Reviewed行后补齐五勾和报告链接，仅登记收尾，不新增行为结论。各报告自含N01 NeedsEvidence、Confirmed0，无悬空问题引用，必要支持局部不新增Reviewed。本页Reviewed13/known13，NotReviewed0。

- [ ] 宏配置、仅声明及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 候选映射及C03/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；不修复，不推Equivalent/Passed/NotImplemented或缺实现。
