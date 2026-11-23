# C03 方法框002：M016–M030

[完整位置清单](../../inventory/m01-av/methods-c03-002.md)；[总目录](../../inventory/m01-av/types-c03.md)；[前页](methods-c03-001.md) / [后页](methods-c03-003.md)。DBG!=0；全项SourceLocated；M016–M030 Reviewed（有限静态）。枚举不勾框。

- [x] M016 / M01-F026-M016 `HRESULT STDMETHODCALLTYPE CFakePP::GetNaturalHeight(__out_ecount(1) UINT *puiHeight)` — [报告](../../reviews/m01-av/M01-C03-M016.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M017 / M01-F026-M017 `HRESULT STDMETHODCALLTYPE CFakePP::GetNaturalWidth(__out_ecount(1) UINT *puiWidth)` — [报告](../../reviews/m01-av/M01-C03-M017.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M018 / M01-F026-M018 `HRESULT STDMETHODCALLTYPE CFakePP::SetVolume(double dblVolume)` — [报告](../../reviews/m01-av/M01-C03-M018.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M019 / M01-F026-M019 `HRESULT STDMETHODCALLTYPE CFakePP::SetBalance(double dblBalance)` — [报告](../../reviews/m01-av/M01-C03-M019.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M020 / M01-F026-M020 `HRESULT STDMETHODCALLTYPE CFakePP::SetIsScrubbingEnabled(bool isScrubbingEnabled)` — [报告](../../reviews/m01-av/M01-C03-M020.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M021 / M01-F026-M021 `HRESULT STDMETHODCALLTYPE CFakePP::IsBuffering(__out_ecount(1) bool *pIsBuffering)` — [报告](../../reviews/m01-av/M01-C03-M021.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M022 / M01-F026-M022 `HRESULT STDMETHODCALLTYPE CFakePP::CanPause(__out_ecount(1) bool *pCanPause)` — [报告](../../reviews/m01-av/M01-C03-M022.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M023 / M01-F026-M023 `HRESULT STDMETHODCALLTYPE CFakePP::GetDownloadProgress(__out_ecount(1) double *pProgress)` — [报告](../../reviews/m01-av/M01-C03-M023.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M024 / M01-F026-M024 `HRESULT STDMETHODCALLTYPE CFakePP::GetBufferingProgress(__out_ecount(1) double *pProgress)` — [报告](../../reviews/m01-av/M01-C03-M024.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M025 / M01-F026-M025 `HRESULT STDMETHODCALLTYPE CFakePP::GetMediaLength(__out_ecount(1) LONGLONG *pllLength)` — [报告](../../reviews/m01-av/M01-C03-M025.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M026 / M01-F026-M026 `HRESULT STDMETHODCALLTYPE CFakePP::GetPosition(__out_ecount(1) LONGLONG *pllProgress)` — [报告](../../reviews/m01-av/M01-C03-M026.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M027 / M01-F026-M027 `HRESULT STDMETHODCALLTYPE CFakePP::SetPosition(LONGLONG llTime)` — [报告](../../reviews/m01-av/M01-C03-M027.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M028 / M01-F026-M028 `HRESULT STDMETHODCALLTYPE CFakePP::GetSurfaceRenderer(__deref_out_ecount(1) IAVSurfaceRenderer **ppSurfaceRenderer)` — [报告](../../reviews/m01-av/M01-C03-M028.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M029 / M01-F026-M029 `HRESULT STDMETHODCALLTYPE CFakePP::HasVideo(__out_ecount(1) bool *pfHasVideo)` — [报告](../../reviews/m01-av/M01-C03-M029.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M030 / M01-F026-M030 `HRESULT STDMETHODCALLTYPE CFakePP::HasAudio(__out_ecount(1) bool *pfHasAudio)` — [报告](../../reviews/m01-av/M01-C03-M030.md)，Reviewed（有限静态），映射NeedsEvidence。

M019/M020既有报告已全文回读并核对签名及methodId，仅补登记，不重复审查；M021–M023三份独立短报告各实际写入并立即全文回读后才勾框，支持读取不额外计Reviewed。候选粗入口A=VideoComposition.cs、B=IndependentVideoPlaybackOwner.cs（完整路径见总目录），CandidateOnly / NeedsEvidence，非逐方法映射闭包；累计仅见[唯一索引](../../reviews/m01-av/index.md)。

- [ ] 宏配置、仅声明及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 候选映射及C03/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；不修复，不推Equivalent/NotImplemented。

M024–M028五份独立短报告各实际写入并立即全文回读后登记五勾；各N01 NeedsEvidence、Confirmed0，不扩范围。

M029/M030既有独立报告已全文回读并与库存002的完整签名、methodId及Reviewed状态核对一致；本次仅补真实方法框登记，不重复审查或计数，各N01 NeedsEvidence、Confirmed0。

本页最后计数：Reviewed15/known15，NotReviewed0；累计仅见[唯一索引](../../reviews/m01-av/index.md)。
