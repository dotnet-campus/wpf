# A10 方法2/3：F078 M016–M029

[前页](methods-a10.md) · [宏页](methods-a10-003.md) · [类型](types-a10.md) · [完整签名框续页](../../checklists/m01-av/methods-a10-002.md)
原路径/去重/配置规则同前页。定位为cpp包含完整方法的读取区间（不是精确首尾token）；source SourceLocated，default。M016–M029已Reviewed / RelatedCandidate，mapping/finding NeedsEvidence（I013）；A10累计29/38，余9项宏NotReviewed。全部执行NotRun，不推NotImplemented。

| methodId | 完整签名 | cpp读取区间 |
|---|---|---|
| M01-F078-M016 | HRESULT STDMETHODCALLTYPE CWmpPlayer::GetPosition(__out LONGLONG *pllTime) | 532–575；[Reviewed](../../reviews/m01-av/M01-A10-M016.md)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M017 | HRESULT STDMETHODCALLTYPE CWmpPlayer::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppSurfaceRenderer) | 576–590；[Reviewed](../../reviews/m01-av/M01-A10-M017.md)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M018 | HRESULT STDMETHODCALLTYPE CWmpPlayer::RegisterResource(__in CMilSlaveVideo *pSlaveVideo) | 591–610；[Reviewed](../../reviews/m01-av/M01-A10-M018.md)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M019 | HRESULT STDMETHODCALLTYPE CWmpPlayer::UnregisterResource(__in CMilSlaveVideo *pSlaveVideo) | 611–632；[Reviewed](../../reviews/m01-av/M01-A10-M019.md)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M020 | HRESULT STDMETHODCALLTYPE CWmpPlayer::IsBuffering(__out bool *pIsBuffering) | 633–657；[Reviewed](../../reviews/m01-av/M01-A10-M020.md)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M021 | HRESULT STDMETHODCALLTYPE CWmpPlayer::CanPause(__out bool *pCanPause) | 664–686；[Reviewed](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m021--canpausebool)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M022 | HRESULT STDMETHODCALLTYPE CWmpPlayer::GetDownloadProgress(__out double *pProgress) | 693–723；[Reviewed](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m022--getdownloadprogressdouble)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M023 | HRESULT STDMETHODCALLTYPE CWmpPlayer::GetBufferingProgress(__out double *pProgress) | 730–761；[Reviewed](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m023--getbufferingprogressdouble)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M024 | HRESULT STDMETHODCALLTYPE CWmpPlayer::HasVideo(__out bool *pfHasVideo) | 770–793；[Reviewed](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m024--hasvideobool)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M025 | HRESULT STDMETHODCALLTYPE CWmpPlayer::HasAudio(__out bool *pfHasAudio) | 802–824；[Reviewed](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m025--hasaudiobool)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M026 | HRESULT STDMETHODCALLTYPE CWmpPlayer::NeedUIFrameUpdate() | 825–853；[Reviewed](../../reviews/m01-av/M01-A10-M026.md)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M027 | HRESULT STDMETHODCALLTYPE CWmpPlayer::Shutdown() | 854–900（精确完整体860–895）；[Reviewed：已核证据落盘](../../reviews/m01-av/M01-A10-M027.md)，RelatedCandidate / NeedsEvidence（I013）；完成/错误/线程合同待证，不确认违约 |
| M01-F078-M028 | HRESULT STDMETHODCALLTYPE CWmpPlayer::ProcessExitHandler() | 901–924（完整体905–918）；[Reviewed](../../reviews/m01-av/M01-A10-M028.md)，RelatedCandidate / NeedsEvidence（I013） |
| M01-F078-M029 | HRESULT STDMETHODCALLTYPE CWmpPlayer::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject) | 925–967（完整体928–965）；[Reviewed](../../reviews/m01-av/M01-A10-M029.md)，RelatedCandidate / NeedsEvidence（I013）；独立if及基类失败清输出已核，source差异不确认候选违约 |

M016–M029均在h有同签名声明，不新增声明键。h没有额外仅声明成员。此页完整枚举14项，不把未审写作Unknown方法数。支持闭包仍Unknown，父项不勾，GlobalStage3Locked。
