# M01-S2-E05 独立方法签名框

[原queue](../../plans/m01-av/queue-e.md) · [cpp清单](../../inventory/m01-av/methods-e05-001.md) · [宏清单](../../inventory/m01-av/methods-e05-002.md) · [类型/支持](../../inventory/m01-av/types-e05.md)

E05 known15、Reviewed15；M01 known700、Reviewed700。以下为CHWMFMediaBuffer的15唯一可执行体，声明/继承已去重；F031=hwmediabuffer.cpp、F032=hwmediabuffer.h。完整M01分母Unknown。

## cpp九体
- [x] M01-F031-M001 `CHWMFMediaBuffer::CHWMFMediaBuffer(__in UINT uiID, __in LONG continuity, __in UINT uiWidth, __in UINT uiHeight, __in D3DFORMAT format, __in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice)`；cpp30–56。[独立报告已全文回读](../../reviews/m01-av/M01-E05-M001.md)，[N01待证](../../issues/m01-av/M01-E05-I001.md)。
- [x] M01-F031-M002 `CHWMFMediaBuffer::~CHWMFMediaBuffer(void)`（__override）；cpp58–82。[独立报告已全文回读](../../reviews/m01-av/M01-E05-M002.md)，[M002-N01待证](../../issues/m01-av/M01-E05-I001.md)。
- [x] M01-F031-M003 `HRESULT CHWMFMediaBuffer::GetBitmapSource(__in bool syncChannel, __in_opt CD3DDeviceLevel1 *pDisplayDevice, __deref_out IWGXBitmapSource **ppIBitmapSource)`（__override）；cpp95–142。[独立报告已全文回读](../../reviews/m01-av/M01-E05-M003.md)，[M003-N01待证](../../issues/m01-av/M01-E05-I001.md)。
- [x] M01-F031-M004 `HRESULT CHWMFMediaBuffer::DoneWithBitmap(void)`（__override）；cpp157–165。[报告已全文回读](../../reviews/m01-av/M01-E05-M004.md)，M004-N01 NeedsEvidence。
- [x] M01-F031-M005 `HRESULT CHWMFMediaBuffer::Init(void)`（__override）；cpp181–255。[报告已全文回读](../../reviews/m01-av/M01-E05-M005.md)，M005-N01 NeedsEvidence。
- [x] M01-F031-M006 `HRESULT CHWMFMediaBuffer::CreateMixerTexture(void)`（virtual）；cpp268–299。[报告已全文回读](../../reviews/m01-av/M01-E05-M006.md)，M006-N01 NeedsEvidence。
- [x] M01-F031-M007 `HRESULT CHWMFMediaBuffer::CacheTextureOnBitmap(void)`；cpp316–354。[报告已全文回读](../../reviews/m01-av/M01-E05-M007.md)，M007-N01 NeedsEvidence。
- [x] M01-F031-M008 `HRESULT CHWMFMediaBuffer::GetSurfaceDescription(__in D3DPOOL d3dPool, __out D3DSURFACE_DESC *pD3DSurfaceDesc)`；cpp365–405。[报告已全文回读](../../reviews/m01-av/M01-E05-M008.md)，M008-N01 NeedsEvidence。
- [x] M01-F031-M009 `HRESULT CHWMFMediaBuffer::CopyBitmap(__in bool fetchData)`；cpp419–519，声明默认true不另计。[独立报告已全文回读](../../reviews/m01-av/M01-E05-M009.md)，M009-N01 NeedsEvidence。

## h29宏六体（MemUtils.h229–235）
- [x] M01-F032-M001 `__allocator inline __bcount(cb) void * __cdecl CHWMFMediaBuffer::operator new(size_t cb)`；模板230。
- [x] M01-F032-M002 `__allocator inline __bcount(cb) void * __cdecl CHWMFMediaBuffer::operator new[](size_t cb)`；模板231。
- [x] M01-F032-M003 `inline void __cdecl CHWMFMediaBuffer::operator delete(void *pv)`；模板232。
- [x] M01-F032-M004 `inline void __cdecl CHWMFMediaBuffer::operator delete[](void *pv)`；模板233。
- [x] M01-F032-M005 `inline __bcount(cb) void * __cdecl CHWMFMediaBuffer::operator new(size_t cb, __bcount(cb) void *pv)`；模板234。
- [x] M01-F032-M006 `inline void __cdecl CHWMFMediaBuffer::operator delete(void *pv, void *)`；模板235。

## 父门（不随方法Reviewed自动完成）
- [x] E05完整15方法签名清单已展开、声明/继承/宏owner去重（仅清单交付）。
- [x] E05全部15方法静态Reviewed；[前三宏报告](../../reviews/m01-av/M01-E05-H001-H003.md)与[后三宏三个独立段](../../reviews/m01-av/M01-E05-H004-H006.md)均已全文回读；仅方法审查完成，不代表支持或组验收。
- [ ] E05-S001设备/基类引用与失败清理闭包（Unknown）。
- [ ] E05-S002缓存、锁、容量、线程生命周期（Unknown）。
- [ ] E05-S003候选映射、CandidateOnly与问题验收（NeedsEvidence）。
- [ ] E05-S004宏/SDK/PCH/生成/架构配置闭包（Unknown）。
- [ ] E05组、M01模块与全局验收。

当前cpp九体与宏六体均已报告全文回读并登记，M01 Reviewed700/known700、E05 15/15；新增后三体3，known不增，前三体不重复计数。下一真实queue组仅名字：E06 — swmediabuffer.cpp / swmediabuffer.h，仅读队列不展开不领取。I001待证及支持/验收门不勾。不等价、不判缺实现、不修复；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块二阶段结束且另获授权。
