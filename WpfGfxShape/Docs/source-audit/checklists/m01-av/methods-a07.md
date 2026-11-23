# M01 A07 精确签名框 1/2

[inventory](../../inventory/m01-av/methods-a07.md) · [宏体框续页](methods-a07-002.md)。所有项SourceLocated / mapping NeedsEvidence / finding NeedsEvidence；default。勾选仅静态交付，不是等价、运行通过或修复。父组/支持不随方法勾选。

- [x] M01-F074-M001 `CWmpClientSite::CWmpClientSite(__in UINT uiID, __in CWmpStateEngine *pPlayerState)`
- [x] M01-F074-M002 `virtual CWmpClientSite::~CWmpClientSite()`
- [x] M01-F074-M003 `static HRESULT CWmpClientSite::Create(__in UINT uiID, __deref_out CWmpClientSite **ppSetup, __in CWmpStateEngine *pPlayerState)`
- [x] M01-F074-M004 `HRESULT STDMETHODCALLTYPE CWmpClientSite::QueryService(REFGUID guidService, REFIID riid, void **ppv)`
- [x] M01-F074-M005 `HRESULT STDMETHODCALLTYPE CWmpClientSite::GetGraphCreationFlags(DWORD *pdwFlags)`
- [x] M01-F074-M006 `HRESULT STDMETHODCALLTYPE CWmpClientSite::GraphCreationPostRender(IUnknown *pShouldBeAFilterGraph)`
- [x] M01-F074-M007 `HRESULT STDMETHODCALLTYPE CWmpClientSite::GraphCreationPreRender(IUnknown *pShouldBeAFilterGraph, IUnknown *pReserved)`
- [x] M01-F074-M008 `HRESULT CWmpClientSite::HasMedia(IFilterGraph *pGraph, bool *pfAudio, bool *pfVideo)`
- [x] M01-F074-M009 `HRESULT CWmpClientSite::FilterHasMedia(IBaseFilter *pFilter, bool *pfAudio, bool *pfVideo)`
- [x] M01-F074-M010 `HRESULT CWmpClientSite::PinHasMedia(IPin *pPin, bool *pfAudio, bool *pfVideo)`
- [x] M01-F074-M011 `HRESULT STDMETHODCALLTYPE CWmpClientSite::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`
- [x] M01-F074-M012 `HRESULT STDMETHODCALLTYPE CWmpClientSite::GetContainer(LPOLECONTAINER FAR *ppContainer)`
- [x] M01-F074-M013 `HRESULT STDMETHODCALLTYPE CWmpClientSite::GetMoniker(DWORD dwAssign, DWORD dwWhichMoniker, IMoniker **ppmk)`

- [ ] 支持S001–S008及配置、包含、CandidateOnly与候选双向映射闭包。
- [ ] A07全部方法和验收完成（完整模块分母Unknown；Stage3 GlobalLocked）。
