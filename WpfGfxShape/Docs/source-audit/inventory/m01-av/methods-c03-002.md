# C03 方法清单 002：M016–M030

继001约定：全部DBG!=0、SourceLocated；M016–M030 Reviewed（有限静态）。M029–M030独立短报告各已实际写入并立即全文回读后登记，各N01 NeedsEvidence、Confirmed0。M024–M028五份独立短报告均实际写入并立即全文回读后登记；各N01 NeedsEvidence、Confirmed0。M019/M020既有报告已全文回读，仅补登记一次；M021–M023独立短报告各写后立即全文回读，随后登记，候选A/B入口CandidateOnly / NeedsEvidence，不等价、不推缺实现。

| C03键 / 唯一methodId | 完整限定签名 | cpp完整范围 / h声明 | 状态 |
|---|---|---|---|
| M016 / M01-F026-M016 | `HRESULT STDMETHODCALLTYPE CFakePP::GetNaturalHeight(__out_ecount(1) UINT *puiHeight)` | 493–508 / 144–146 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M016.md) |
| M017 / M01-F026-M017 | `HRESULT STDMETHODCALLTYPE CFakePP::GetNaturalWidth(__out_ecount(1) UINT *puiWidth)` | 517–532 / 148–150 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M017.md) |
| M018 / M01-F026-M018 | `HRESULT STDMETHODCALLTYPE CFakePP::SetVolume(double dblVolume)` | 541–553 / 110 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M018.md) |
| M019 / M01-F026-M019 | `HRESULT STDMETHODCALLTYPE CFakePP::SetBalance(double dblBalance)` | 562–574 / 112 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M019.md) |
| M020 / M01-F026-M020 | `HRESULT STDMETHODCALLTYPE CFakePP::SetIsScrubbingEnabled(bool isScrubbingEnabled)` | 583–587 / 114 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M020.md) |
| M021 / M01-F026-M021 | `HRESULT STDMETHODCALLTYPE CFakePP::IsBuffering(__out_ecount(1) bool *pIsBuffering)` | 591–604 / 117–119 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M021.md) |
| M022 / M01-F026-M022 | `HRESULT STDMETHODCALLTYPE CFakePP::CanPause(__out_ecount(1) bool *pCanPause)` | 607–620 / 122–124 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M022.md) |
| M023 / M01-F026-M023 | `HRESULT STDMETHODCALLTYPE CFakePP::GetDownloadProgress(__out_ecount(1) double *pProgress)` | 623–636 / 127–129 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M023.md) |
| M024 / M01-F026-M024 | `HRESULT STDMETHODCALLTYPE CFakePP::GetBufferingProgress(__out_ecount(1) double *pProgress)` | 639–653 / 132–134 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M024.md) |
| M025 / M01-F026-M025 | `HRESULT STDMETHODCALLTYPE CFakePP::GetMediaLength(__out_ecount(1) LONGLONG *pllLength)` | 663–678 / 153–155 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M025.md) |
| M026 / M01-F026-M026 | `HRESULT STDMETHODCALLTYPE CFakePP::GetPosition(__out_ecount(1) LONGLONG *pllProgress)` | 687–702 / 104（pllTime同参） | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M026.md) |
| M027 / M01-F026-M027 | `HRESULT STDMETHODCALLTYPE CFakePP::SetPosition(LONGLONG llTime)` | 711–726 / 106 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M027.md) |
| M028 / M01-F026-M028 | `HRESULT STDMETHODCALLTYPE CFakePP::GetSurfaceRenderer(__deref_out_ecount(1) IAVSurfaceRenderer **ppSurfaceRenderer)` | 735–753 / 166–168 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M028.md) |
| M029 / M01-F026-M029 | `HRESULT STDMETHODCALLTYPE CFakePP::HasVideo(__out_ecount(1) bool *pfHasVideo)` | 762–779 / 136–138 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M029.md) |
| M030 / M01-F026-M030 | `HRESULT STDMETHODCALLTYPE CFakePP::HasAudio(__out_ecount(1) bool *pfHasAudio)` | 788–805 / 140–142 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M030.md) |

支持/配置/映射及父验收Unknown / NeedsEvidence未勾；NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；不修复。
