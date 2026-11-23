# M01-S2-E02 完整独立签名框

[queue](../../plans/m01-av/queue-e.md) · [类型及支持](../../inventory/m01-av/types-e02.md) · [显式清单](../../inventory/m01-av/methods-e02-001.md) · [宏清单](../../inventory/m01-av/methods-e02-002.md)
首批领取前全部21框未勾；声明定义去重，known21，完整分母Unknown。ID及定义定位以两个inventory为准；宏不是仅声明。每框只代表静态交付，不代表Equivalent。

## F017 显式12
- [x] M001 `CDXVAManagerWrapper::CDXVAManagerWrapper(UINT uiID)` — [报告](../../reviews/m01-av/M01-E02-M001.md)已写后全文回读；仅静态Reviewed，mapping NeedsEvidence，[I001](../../issues/m01-av/M01-E02-I001.md)未验收。
- [x] M002 `virtual CDXVAManagerWrapper::~CDXVAManagerWrapper()` — [报告及E02-M002-N01](../../reviews/m01-av/M01-E02-M002.md)已写后全文回读；仅静态Reviewed，生命周期映射/失败清理待证。
- [x] M003 `HRESULT CDXVAManagerWrapper::Initialize()` — [独立报告](../../reviews/m01-av/M01-E02-M003.md)已写后全文回读；静态Reviewed，mapping/finding NeedsEvidence，初始化及失败guard边界待证。
- [x] M004 `static HRESULT CDXVAManagerWrapper::Create(UINT uiID, UINT* resetToken, __deref_out_ecount(1) CDXVAManagerWrapper **ppDXVAManagerWrapper)` — [既有完整报告](../../reviews/m01-av/M01-E02-M004.md)已全文回读后登记；静态Reviewed，M004-N01 NeedsEvidence，非重复新审。
- [x] M005 `STDMETHODIMP CDXVAManagerWrapper::ResetDevice(IDirect3DDevice9 *pDevice, UINT resetToken)` — [独立shortreport](../../reviews/m01-av/M01-E02-M005.md)已写后全文分段回读1–31；仅静态Reviewed，设备/token/锁/HRESULT及引用合同NeedsEvidence，父门未验收。
- [x] M006 `STDMETHODIMP CDXVAManagerWrapper::OpenDeviceHandle(HANDLE *phDevice)` — [独立报告](../../reviews/m01-av/M01-E02-M006.md)已写后全文回读；仅静态Reviewed，句柄/失败输出/候选NeedsEvidence。
- [x] M007 `STDMETHODIMP CDXVAManagerWrapper::CloseDeviceHandle(HANDLE hDevice)` — [独立报告](../../reviews/m01-av/M01-E02-M007.md)已写后全文回读；仅静态Reviewed，关闭/引用/失败合同NeedsEvidence。
- [x] M008 `STDMETHODIMP CDXVAManagerWrapper::TestDevice(HANDLE hDevice)` — [独立报告](../../reviews/m01-av/M01-E02-M008.md)已写后全文回读；仅静态Reviewed，句柄有效性/错误/并发合同NeedsEvidence。
- [x] M009 `STDMETHODIMP CDXVAManagerWrapper::LockDevice(HANDLE hDevice, IDirect3DDevice9 **ppDevice, BOOL fBlock)` — [独立报告](../../reviews/m01-av/M01-E02-M009.md)已写后全文分段回读1–15及16–23；仅静态Reviewed，入口竞争/底层锁序/输出引用NeedsEvidence。
- [x] M010 `STDMETHODIMP CDXVAManagerWrapper::UnlockDevice(HANDLE hDevice, BOOL fSaveState)` — [独立报告](../../reviews/m01-av/M01-E02-M010.md)已写后全文分段回读1–14及15–23；仅静态Reviewed，状态保存/设备锁owner/失败合同NeedsEvidence。
- [x] M011 `STDMETHODIMP CDXVAManagerWrapper::GetVideoService(HANDLE hDevice, REFIID riid, void **ppAccelServices)` — [既有shortreport](../../reviews/m01-av/M01-E02-M011.md)已全文回读1–22；仅静态Reviewed，服务/IID/输出引用合同NeedsEvidence，非本轮新审。

当前登记（覆盖下方历史）：M011旧登记658节点已补齐；M012独立报告写后全文回读1–13、14–21后才勾框。M01 Reviewed659/known668，E02 Reviewed12/known21余9，显式12/12、宏0/9。本轮仅1新方法；完整分母Unknown，支持/映射/父门Unknown且未勾，Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。后9宏另派，不扩。
- [x] M012 `STDMETHODIMP CDXVAManagerWrapper::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` — [独立shortreport](../../reviews/m01-av/M01-E02-M012.md)已写后全文回读1–21；仅静态Reviewed，QI钩子/外层引用与错误合同、候选身份映射NeedsEvidence。

## F018 宏实例9
- [x] M001 `__allocator inline __bcount(cb) void * __cdecl CDXVAManagerWrapper::operator new(size_t cb)` — [独立段报告](../../reviews/m01-av/M01-E02-H001-H003.md)全文回读，静态Reviewed/NeedsEvidence。
- [x] M002 `__allocator inline __bcount(cb) void * __cdecl CDXVAManagerWrapper::operator new[](size_t cb)` — 同报告独立段全文回读，静态Reviewed/NeedsEvidence。
- [x] M003 `inline void __cdecl CDXVAManagerWrapper::operator delete(void * pv)` — 同报告独立段全文回读，静态Reviewed/NeedsEvidence。

最新662节点：M01 Reviewed662/known668，E02 15/21、宏3/9；父门未勾，完整分母Unknown。
- [x] M004 `inline void __cdecl CDXVAManagerWrapper::operator delete[](void * pv)` — [三独立段报告](../../reviews/m01-av/M01-E02-H004-H006.md)全文回读，静态Reviewed/NeedsEvidence。
- [x] M005 `inline __bcount(cb) void * __cdecl CDXVAManagerWrapper::operator new(size_t cb, __bcount(cb) void * pv)` — 同报告独立段全文回读，静态Reviewed/NeedsEvidence。
- [x] M006 `inline void __cdecl CDXVAManagerWrapper::operator delete(void* pv, void*)` — 同报告独立段全文回读，静态Reviewed/NeedsEvidence。

最新665节点覆盖662：M01 Reviewed665/known668，E02 18/21、宏6/9；父门未勾，完整分母Unknown。
- [x] M007 `STDMETHOD_(ULONG, CDXVAManagerWrapper::AddRef)(void)` — [独立short段](../../reviews/m01-av/M01-E02-H007-H009.md)写后全文回读；静态Reviewed，E02-H007-N01 NeedsEvidence。
- [x] M008 `STDMETHOD_(ULONG, CDXVAManagerWrapper::Release)(void)` — 同报告独立short段写后全文回读；静态Reviewed，E02-H008-N01 NeedsEvidence。
- [x] M009 `STDMETHOD(CDXVAManagerWrapper::QueryInterface)(REFIID riid, void **ppvObject)` — 同报告独立short段写后全文回读；静态Reviewed，E02-H009-N01 NeedsEvidence。

最新668节点覆盖以上历史：M01 Reviewed668/known668，E02 Reviewed21/known21，显式12/12、宏9/9；本批仅新增3宏。已知方法静态交付完成不代表支持/映射/问题验收，完整分母Unknown；下方所有支持/验收/父框保持未勾，I001仍NeedsEvidence。下一真实queue组仅读名称：E03 mediabuffer.cpp / mediabuffer.h，不展开。x86/x64/托管NotRun，Stage3GlobalLocked至全部13模块二阶段完成且另获授权。

## 支持/验收/父门（不是方法分母）
- [ ] E02-S001 外部COM基类定义owner/引用初值与删除路径。
- [ ] E02-S002 分配、meter/WPP/PCH/SDK/配置闭包Unknown。
- [ ] E02-S003 逐方法候选映射及COM/设备/句柄/锁/错误参数验收待证。
- [ ] E02-S004 CandidateOnly、跨M08/M11及双向覆盖对账。
- [ ] 所有21方法Reviewed及问题/待证验收。
- [ ] E02组、M01及全部13模块第二阶段全局门。

历史657节点（不覆盖上方659当前登记）：先核回读M007旧报告、已勾框及inventory，将index/I001补齐至M01 654/known668、E02 7/known21；再依次交付M008、M009、M010三独立报告，每份写后全文回读才勾框并同步登记。现F017-M001–M010仅静态Reviewed，M01 Reviewed657/known668，E02 Reviewed10/known21余11，显式10/12、宏0/9；本轮新审3，M007旧登记不重复计数，known不增，支持不另计。M011/M012及宏未审，不自动继续。上方“首批领取前”仅历史基线。三方法source=SourceLocated，有限候选已核读，mapping/finding=NeedsEvidence；非Equivalent/Confirmed/NotImplemented。映射/支持/父门全部未勾，完整分母Unknown，父支持Unknown不代表已完成；x86/x64/托管NotRun。无子委派、终端脚本、执行或源码修改。Stage3GlobalLocked，全部13模块第二阶段结束前不修复不解锁，之后仍须独立授权。
