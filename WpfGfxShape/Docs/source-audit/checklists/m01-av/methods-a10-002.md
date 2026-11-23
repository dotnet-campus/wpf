# A10 完整签名框2/3

[前页](methods-a10.md) · [宏页](methods-a10-003.md) · [inventory](../../inventory/m01-av/methods-a10-002.md)
M016–M020已有独立review；M021–M025五独立段shortreview已写入并全文回读后勾选；M026独立shortreport已全文回读后勾选；M027已核报告落盘并全文回读后勾选；M028既有报告已全文回读并登记；M029独立report已写入并全文回读后勾选。候选映射NeedsEvidence，不等价、不推断缺实现。

- [x] M01-F078-M016 `HRESULT STDMETHODCALLTYPE CWmpPlayer::GetPosition(__out LONGLONG *pllTime)` — [独立review](../../reviews/m01-av/M01-A10-M016.md)已全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M017 `HRESULT STDMETHODCALLTYPE CWmpPlayer::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppSurfaceRenderer)` — [shortreport](../../reviews/m01-av/M01-A10-M017.md)已全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M018 `HRESULT STDMETHODCALLTYPE CWmpPlayer::RegisterResource(__in CMilSlaveVideo *pSlaveVideo)` — [shortreport](../../reviews/m01-av/M01-A10-M018.md)已全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M019 `HRESULT STDMETHODCALLTYPE CWmpPlayer::UnregisterResource(__in CMilSlaveVideo *pSlaveVideo)` — [shortreport](../../reviews/m01-av/M01-A10-M019.md)已全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M020 `HRESULT STDMETHODCALLTYPE CWmpPlayer::IsBuffering(__out bool *pIsBuffering)` — [shortreport](../../reviews/m01-av/M01-A10-M020.md)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M021 `HRESULT STDMETHODCALLTYPE CWmpPlayer::CanPause(__out bool *pCanPause)` — [独立段shortreview](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m021--canpausebool)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M022 `HRESULT STDMETHODCALLTYPE CWmpPlayer::GetDownloadProgress(__out double *pProgress)` — [独立段shortreview](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m022--getdownloadprogressdouble)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M023 `HRESULT STDMETHODCALLTYPE CWmpPlayer::GetBufferingProgress(__out double *pProgress)` — [独立段shortreview](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m023--getbufferingprogressdouble)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M024 `HRESULT STDMETHODCALLTYPE CWmpPlayer::HasVideo(__out bool *pfHasVideo)` — [独立段shortreview](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m024--hasvideobool)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M025 `HRESULT STDMETHODCALLTYPE CWmpPlayer::HasAudio(__out bool *pfHasAudio)` — [独立段shortreview](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m025--hasaudiobool)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M026 `HRESULT STDMETHODCALLTYPE CWmpPlayer::NeedUIFrameUpdate()` — [独立shortreport](../../reviews/m01-av/M01-A10-M026.md)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M027 `HRESULT STDMETHODCALLTYPE CWmpPlayer::Shutdown()` — [已核证据报告](../../reviews/m01-av/M01-A10-M027.md)已全文回读；RelatedCandidate / NeedsEvidence（I013），仅落盘登记，不确认违约。
- [x] M01-F078-M028 `HRESULT STDMETHODCALLTYPE CWmpPlayer::ProcessExitHandler()` — [独立report](../../reviews/m01-av/M01-A10-M028.md)已全文回读；RelatedCandidate / NeedsEvidence（I013）。
- [x] M01-F078-M029 `HRESULT STDMETHODCALLTYPE CWmpPlayer::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` — [独立report](../../reviews/m01-av/M01-A10-M029.md)已全文回读；RelatedCandidate / NeedsEvidence（I013），source差异不确认候选违约。

本页14框M016–M029已审；A10累计29/38，余9项宏NotReviewed。支持闭包Unknown，父项不勾；全部13模块第二阶段完成且另获授权前GlobalStage3Locked；执行NotRun。
