# C03 方法框004：M044–M057，头文件14体

[完整位置及宏定义清单](../../inventory/m01-av/methods-c03-004.md)；[总目录](../../inventory/m01-av/types-c03.md)；[前页](methods-c03-003.md)。DBG!=0；全项SourceLocated，M044–M057全部Reviewed（有限静态）；枚举不勾框。

- [x] M044 / M01-F027-M001 `BOOL STDMETHODCALLTYPE CFakePP::CanUseBackBuffer()` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M044.md)
- [x] M045 / M01-F027-M002 `void CFakePP::SetFrameDuration(DWORD dwFrameDuration)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M045.md)
- [x] M046 / M01-F027-M003 `void CFakePP::SetFrames(UINT uiFrames)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M046.md)
- [x] M047 / M01-F027-M004 `void CFakePP::SetVideoWidth(UINT uiVideoWidth)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M047.md)
- [x] M048 / M01-F027-M005 `void CFakePP::SetVideoHeight(UINT uiVideoHeight)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M048.md)
- [x] M049 / M01-F027-M006 `ULONG STDMETHODCALLTYPE CFakePP::AddRef(void)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M049.md)
- [x] M050 / M01-F027-M007 `ULONG STDMETHODCALLTYPE CFakePP::Release(void)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M050.md)
- [x] M051 / M01-F027-M008 `HRESULT STDMETHODCALLTYPE CFakePP::QueryInterface(REFIID riid, void **ppvObject)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M051.md)
- [x] M052 / M01-F027-M009 `__allocator inline __bcount(cb) void * __cdecl CFakePP::operator new(size_t cb)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M052.md)
- [x] M053 / M01-F027-M010 `__allocator inline __bcount(cb) void * __cdecl CFakePP::operator new[](size_t cb)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M053.md)
- [x] M054 / M01-F027-M011 `inline void __cdecl CFakePP::operator delete(void *pv)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M054.md)
- [x] M055 / M01-F027-M012 `inline void __cdecl CFakePP::operator delete[](void *pv)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M055.md)
- [x] M056 / M01-F027-M013 `inline __bcount(cb) void * __cdecl CFakePP::operator new(size_t cb, __bcount(cb) void *pv)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M056.md)
- [x] M057 / M01-F027-M014 `inline void __cdecl CFakePP::operator delete(void *pv, void *)` — Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M057.md)

前五项类内inline；COM三体调用点h49，milcom.h53–57；allocation六体调用点h37，MemUtils.h229–235。真实宏完整路径见inventory004，宏支持不另加分母。本页Reviewed14/known14、NotReviewed0；C03 Reviewed57/known57。M049–M057独立报告已各写后全文回读再勾框，支持读取不重复计数。

候选粗入口A=VideoComposition.cs、B=IndependentVideoPlaybackOwner.cs（完整路径见总目录），全项CandidateOnly / NeedsEvidence，非逐方法映射。各报告N01 NeedsEvidence、Confirmed0；不推Equivalent、Passed、不等价、缺实现、NotImplemented或确定缺陷。

- [ ] 宏配置、仅声明及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 候选映射及C03/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；不修复。C03本地57体有限静态登记收尾，不表示第二阶段父验收完成；下一真实queue组仅名称读取，不领取、不展开。
