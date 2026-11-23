# M01 E03 独立完整签名框

[类型及支持](../../inventory/m01-av/types-e03.md) · [001](../../inventory/m01-av/methods-e03-001.md) · [002](../../inventory/m01-av/methods-e03-002.md) · [真实queue](../../plans/m01-av/queue-e.md)

M003既有报告及M004新工厂报告均全文回读后登记：M01 Reviewed672/known685；E03 4/16余12、E04关联0/1。本次仅新增审查M004，M003补既有登记。17唯一physical owner保留（E03 16定义，E04唯一inline 1），不跨组混计。下列F034/F035/F036前缀均M01-。仅Reviewed静态交付可勾，不代表Equivalent或验收。

- [x] F034-M001 `CMFMediaBuffer::CMFMediaBuffer(UINT uiID, LONG continuity, UINT uiWidth, UINT uiHeight, D3DFORMAT format, CD3DDeviceLevel1 *pRenderDevice)`
- [x] F034-M002 `virtual CMFMediaBuffer::~CMFMediaBuffer()`
- [x] F034-M003 `HRESULT CMFMediaBuffer::Init(IDirect3DSurface9 *pIDecodeSurface)`
- [x] F034-M004 `static HRESULT CMFMediaBuffer::Create(UINT uiID, LONG continuity, UINT uiWidth, UINT uiHeight, D3DFORMAT format, CD3DDeviceLevel1 *pRenderDevice, CD3DDeviceLevel1 *pMixerDevice, D3DDEVTYPE deviceType, CMFMediaBuffer **ppMFMediaBuffer)`
- [x] F034-M005 `HRESULT CMFMediaBuffer::Lock(BYTE **ppbBuffer, DWORD *pcbMaxLength, DWORD *pcbCurrentLength)` — [独立M005段](../../reviews/m01-av/M01-E03-M005-M009.md#m005--m01-f034-m005-lock)，NeedsEvidence。
- [x] F034-M006 `HRESULT CMFMediaBuffer::Unlock()` — [独立M006段](../../reviews/m01-av/M01-E03-M005-M009.md#m006--m01-f034-m006-unlock)，NeedsEvidence。
- [x] F034-M007 `HRESULT CMFMediaBuffer::GetCurrentLength(DWORD *pcbCurrentLength)` — [独立M007段](../../reviews/m01-av/M01-E03-M005-M009.md#m007--m01-f034-m007-getcurrentlength)，NeedsEvidence。
- [x] F034-M008 `HRESULT CMFMediaBuffer::SetCurrentLength(DWORD cbCurrentLength)` — [独立M008段](../../reviews/m01-av/M01-E03-M005-M009.md#m008--m01-f034-m008-setcurrentlength)，NeedsEvidence。
- [x] F034-M009 `HRESULT CMFMediaBuffer::GetMaxLength(DWORD *pcbMaxLength)` — [独立M009段](../../reviews/m01-av/M01-E03-M005-M009.md#m009--m01-f034-m009-getmaxlength)，NeedsEvidence。

当前完成节点覆盖页首历史：五独立段报告已写入并全文分段回读后才勾上方五框；M01 Reviewed677/known685，E03 9/16余7，E04关联0/1，17唯一physical owner不变。本轮新审5、M004仅补既有登记；I001仍NeedsEvidence/Confirmed0。下一M010未领取。完整分母及支持/映射/配置/父验收Unknown且未勾；NotRun；Stage3GlobalLocked至全13模块二阶段结束且另获授权。
最新节点覆盖以上历史：四段[独立方法报告](../../reviews/m01-av/M01-E03-M010-M013.md)已全文分段回读后才勾以下四框。新增4，M01 Reviewed681/known685、E03 13/16余3、E04关联0/1；17唯一physical owner不变。M010–M013-N01归I001 NeedsEvidence、Confirmed0；局部candidate未证。后3个F035 COM宏留E04 inline支持续接，本轮不审不勾不重计；F036保持E04唯一owner。支持/配置/映射及父门Unknown未勾，NotRun，Stage3GlobalLocked，不修复。
- [x] F034-M010 `virtual void CMFMediaBuffer::InvalidateCachedResources(void)` — [独立M010段](../../reviews/m01-av/M01-E03-M010-M013.md#m010--m01-f034-m010-invalidatecachedresources)，NeedsEvidence。
- [x] F034-M011 `HRESULT CMFMediaBuffer::GetService(REFGUID guidService, REFIID riid, LPVOID *ppvObject)` — [独立M011段](../../reviews/m01-av/M01-E03-M010-M013.md#m011--m01-f034-m011-getservice)，NeedsEvidence。
- [x] F034-M012 `HRESULT CMFMediaBuffer::GetDevice(CD3DDeviceLevel1 **ppD3DDevice)` — [独立M012段](../../reviews/m01-av/M01-E03-M010-M013.md#m012--m01-f034-m012-getdevice)，NeedsEvidence。
- [x] F034-M013 `HRESULT CMFMediaBuffer::HrFindInterface(REFIID riid, void **ppvObject)` — [独立M013段](../../reviews/m01-av/M01-E03-M010-M013.md#m013--m01-f034-m013-hrfindinterface)，NeedsEvidence。
最新685节点覆盖上述681历史：[四方法独立短段报告](../../reviews/m01-av/M01-E03-COM-E04-inline.md)已按1–12、13–22、23–30全文回读后登记下列四框。新增Reviewed4，M01 Reviewed685/known685；E03 16/16，E04 1/1，17唯一physical owner不变。I001四N01仍NeedsEvidence，Confirmed0；支持/映射/配置/验收及父门Unknown不勾。NotRun，Stage3GlobalLocked，不修复。下一真实queue仅名字：E05 — hwmediabuffer.cpp / hwmediabuffer.h。
- [x] F035-M001 `STDMETHODIMP_(ULONG) CMFMediaBuffer::AddRef(void)` — [独立AddRef段](../../reviews/m01-av/M01-E03-COM-E04-inline.md#f035-m001-addref)，NeedsEvidence。
- [x] F035-M002 `STDMETHODIMP_(ULONG) CMFMediaBuffer::Release(void)` — [独立Release段](../../reviews/m01-av/M01-E03-COM-E04-inline.md#f035-m002-release)，NeedsEvidence。
- [x] F035-M003 `STDMETHODIMP CMFMediaBuffer::QueryInterface(REFIID riid, void **ppvObject)` — [独立QI段](../../reviews/m01-av/M01-E03-COM-E04-inline.md#f035-m003-queryinterface)，NeedsEvidence。
- [x] F036-M001 `inline LONG CMFMediaBuffer::GetContinuity(void) const` — [独立inline段](../../reviews/m01-av/M01-E03-COM-E04-inline.md#f036-m001-getcontinuity)，E04关联唯一owner，不重复计数；NeedsEvidence。

- [ ] E03支持/映射/配置验收（Unknown，见types支持四项）。
- [ ] E03全部方法验收、M01及全13模块第二阶段父门。

完整分母Unknown；NotRun；Stage3GlobalLocked。仅先完成清单落盘回读，再领取首1–3方法；未审项不勾。
