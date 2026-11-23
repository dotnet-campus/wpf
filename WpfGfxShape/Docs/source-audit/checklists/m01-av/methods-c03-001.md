# C03 方法框001：M001–M015

[完整位置清单](../../inventory/m01-av/methods-c03-001.md)；[总目录](../../inventory/m01-av/types-c03.md)；[下一页](methods-c03-002.md)。DBG!=0；全项SourceLocated；M001–M015 Reviewed（有限静态）。以下框仅代表方法行为审查，枚举不勾框。

- [x] M001 / M01-F026-M001 `CFakePP::CFakePP(MediaInstance *pMediaInstance)` — [报告](../../reviews/m01-av/M01-C03-M001.md)，映射NeedsEvidence。
- [x] M002 / M01-F026-M002 `CFakePP::~CFakePP()`（virtual） — [报告](../../reviews/m01-av/M01-C03-M002.md)，映射NeedsEvidence。
- [x] M003 / M01-F026-M003 `HRESULT CFakePP::Initialize()` — [报告](../../reviews/m01-av/M01-C03-M003.md)，映射NeedsEvidence。
- [x] M004 / M01-F026-M004 `HRESULT CFakePP::VerifyConsistency()` — [报告](../../reviews/m01-av/M01-C03-M004.md)，映射NeedsEvidence。
- [x] M005 / M01-F026-M005 `static HRESULT CFakePP::Create(__in MediaInstance *pMediaInstance, __in DWORD dwFrameDuration, __in UINT uiFrames, __in UINT uiVideoWidth, __in UINT uiVideoHeight, __deref_out_ecount(1) CFakePP **ppFakePP)` — [报告](../../reviews/m01-av/M01-C03-M005.md)，映射NeedsEvidence。
- [x] M006 / M01-F026-M006 `HRESULT CFakePP::RaiseEvent(__in AVEvent avEventType)` — [报告](../../reviews/m01-av/M01-C03-M006.md)，映射NeedsEvidence。
- [x] M007 / M01-F026-M007 `static DWORD WINAPI CFakePP::StaticThreadProc(VOID *pv)` — [报告](../../reviews/m01-av/M01-C03-M007.md)，映射NeedsEvidence。
- [x] M008 / M01-F026-M008 `void CFakePP::ThreadProc()` — [报告](../../reviews/m01-av/M01-C03-M008.md)，映射NeedsEvidence。
- [x] M009 / M01-F026-M009 `void CFakePP::NotifyVideoResource()` — [报告](../../reviews/m01-av/M01-C03-M009.md)，映射NeedsEvidence。
- [x] M010 / M01-F026-M010 `HRESULT STDMETHODCALLTYPE CFakePP::Open(__in LPCWSTR pwszURL)` — [报告](../../reviews/m01-av/M01-C03-M010.md)，映射NeedsEvidence。
- [x] M011 / M01-F026-M011 `HRESULT STDMETHODCALLTYPE CFakePP::Start()` — [报告](../../reviews/m01-av/M01-C03-M011.md)，映射NeedsEvidence。
- [x] M012 / M01-F026-M012 `HRESULT STDMETHODCALLTYPE CFakePP::Stop()` — [报告](../../reviews/m01-av/M01-C03-M012.md)，映射NeedsEvidence。
- [x] M013 / M01-F026-M013 `HRESULT STDMETHODCALLTYPE CFakePP::Close()` — [报告](../../reviews/m01-av/M01-C03-M013.md)，映射NeedsEvidence。
- [x] M014 / M01-F026-M014 `HRESULT STDMETHODCALLTYPE CFakePP::Pause()` — [报告](../../reviews/m01-av/M01-C03-M014.md)，Reviewed（有限静态），映射NeedsEvidence。
- [x] M015 / M01-F026-M015 `HRESULT STDMETHODCALLTYPE CFakePP::SetRate(double dblRate)` — [报告](../../reviews/m01-av/M01-C03-M015.md)，Reviewed（有限静态），映射NeedsEvidence。

候选粗入口A=VideoComposition.cs、B=IndependentVideoPlaybackOwner.cs（完整路径见总目录），全部CandidateOnly / NeedsEvidence，非逐方法映射。本页Reviewed15/known15；累计仅见[唯一索引](../../reviews/m01-av/index.md)。

- [ ] 宏配置、仅声明及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 候选映射及C03/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；不修复。本批后续M016–M018见002；不自动领取其他方法。
