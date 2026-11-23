# A10 完整签名框1/3

[类型](../../inventory/m01-av/types-a10.md) · [inventory](../../inventory/m01-av/methods-a10.md) · [续页](methods-a10-002.md) · [宏页](methods-a10-003.md)
当前M001–M015已review全文回读，A10 15/38；其余23项NotReviewed。M011–M015见[五独立段报告](../../reviews/m01-av/M01-A10-M011-M015.md)，已先写后完整回读。勾框仅代表有限静态交付，mapping/finding NeedsEvidence（[I013](../../issues/m01-av/M01-AV-I013.md)），非等价/通过。完整M01分母Unknown。

- [x] M01-F078-M001 `CWmpPlayer::CWmpPlayer(__in MediaInstance *pMediaInstance)` — [独立review](../../reviews/m01-av/M01-A10-M001.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M002 `CWmpPlayer::~CWmpPlayer()` — [独立review](../../reviews/m01-av/M01-A10-M002.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M003 `static HRESULT STDMETHODCALLTYPE CWmpPlayer::Create(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __deref_out CWmpPlayer **ppPlayer)` — [独立review](../../reviews/m01-av/M01-A10-M003.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M004 `HRESULT CWmpPlayer::Init(__in bool canOpenAnyMedia)` — [独立review](../../reviews/m01-av/M01-A10-M004.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M005 `HRESULT STDMETHODCALLTYPE CWmpPlayer::Open(__in LPCWSTR pwszURL)` — [独立review](../../reviews/m01-av/M01-A10-M005.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M006 `HRESULT STDMETHODCALLTYPE CWmpPlayer::Stop()` — [独立review](../../reviews/m01-av/M01-A10-M006.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M007 `HRESULT STDMETHODCALLTYPE CWmpPlayer::Close()` — [独立review](../../reviews/m01-av/M01-A10-M007.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M008 `HRESULT STDMETHODCALLTYPE CWmpPlayer::SetRate(__in double dRate)` — [独立review](../../reviews/m01-av/M01-A10-M008.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M009 `HRESULT STDMETHODCALLTYPE CWmpPlayer::GetNaturalHeight(__out UINT *puiHeight)` — [独立review](../../reviews/m01-av/M01-A10-M009.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M010 `HRESULT STDMETHODCALLTYPE CWmpPlayer::GetNaturalWidth(__out UINT *puiWidth)` — [独立review](../../reviews/m01-av/M01-A10-M010.md)，全文回读；mapping/finding NeedsEvidence（I013）。
- [x] M01-F078-M011 `HRESULT STDMETHODCALLTYPE CWmpPlayer::SetVolume(__in double dblVolume)` — [review](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m011--setvolumedouble)，全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M012 `HRESULT STDMETHODCALLTYPE CWmpPlayer::SetBalance(__in double dblBalance)` — [review](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m012--setbalancedouble)，全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M013 `HRESULT STDMETHODCALLTYPE CWmpPlayer::SetIsScrubbingEnabled(__in bool isScrubbingEnabled)` — [review](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m013--setisscrubbingenabledbool)，全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M014 `HRESULT STDMETHODCALLTYPE CWmpPlayer::GetMediaLength(__out LONGLONG *pllLength)` — [review](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m014--getmedialengthlonglong)，全文回读；NeedsEvidence（I013）。
- [x] M01-F078-M015 `HRESULT STDMETHODCALLTYPE CWmpPlayer::SetPosition(__in LONGLONG llTime)` — [review](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m015--setpositionlonglong)，全文回读；NeedsEvidence（I013）。

## 支持/父门（未知不勾）
- [ ] S01 WmpPlayer.tmh/WPP、TRACE与Mt计量配置/生成闭包。
- [ ] S02 precomp包含、SDK STDMETHOD/ABI及x86/x64配置闭包。
- [ ] S03 SharedState默认构造、CMILCOMBase/引用宏及依赖寿命完整支持处置。
- [ ] S04 CandidateOnly及候选双向映射、未映射责任处置。
- [ ] S05 全38签名review与问题验收完成；静态Reviewed不等价。
- [ ] A10父组全部完成。

x86/x64/托管NotRun；全部13模块第二阶段完成且另获授权前GlobalStage3Locked。
