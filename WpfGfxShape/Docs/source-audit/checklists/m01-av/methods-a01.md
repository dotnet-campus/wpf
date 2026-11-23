# M01 A01 方法签名检查框

[方法清单](../../inventory/m01-av/methods-a01.md) · [类型与支持](../../inventory/m01-av/types-a01.md) · [进度唯一真源](../../reviews/m01-av/index.md)。
框仅表示该签名的静态审查报告已交付并回读，不表示候选等价、运行通过或问题关闭。沿用现有ID；19个本地实体，4个仅声明不计方法分母。完整分母Unknown。

## 19个方法

- [x] M01-F001-M001 `MFLockWrapper::MFLockWrapper(void)` — [报告已交付回读](../../reviews/m01-av/M01-A01-M001-002.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M002 `MFLockWrapper::~MFLockWrapper(void)` — [报告已交付回读](../../reviews/m01-av/M01-A01-M001-002.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M003 `HRESULT MFLockWrapper::Init(void) const` — [报告已交付回读](../../reviews/m01-av/M01-A01-M003.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M004 `void MFLockWrapper::Lock(void)` — [报告已交付回读](../../reviews/m01-av/M01-A01-M004.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M005 `void MFLockWrapper::Unlock(void)` — [报告已交付回读](../../reviews/m01-av/M01-A01-M005.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M006 `static HRESULT MFActivate::Create(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine, __deref_out MFActivateObj **ppMFActivateObj)` — [独占报告已交付回读](../../reviews/m01-av/M01-A01-M006.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M007 `HRESULT STDMETHODCALLTYPE MFActivate::DetachObject(void)` — [独立报告已交付完整回读](../../reviews/m01-av/M01-A01-M007.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M008 `HRESULT STDMETHODCALLTYPE MFActivate::ShutdownObject(void)` — [独立报告已完整回读](../../reviews/m01-av/M01-A01-M008.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M009 `HRESULT STDMETHODCALLTYPE MFActivate::ActivateObject(__in REFIID riid, __deref_out void **ppv)` — [复杂独占页已完整回读](../../reviews/m01-av/M01-A01-M009.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M010 `void * MFActivate::GetInterface(__in REFIID riid)` — [独立报告已完整回读](../../reviews/m01-av/M01-A01-M010.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M011 `MFActivate::MFActivate(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine)` — [独立报告已完整回读](../../reviews/m01-av/M01-A01-M011.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M012 `MFActivate::~MFActivate(void)` — [独立报告已完整回读](../../reviews/m01-av/M01-A01-M012.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F001-M013 `HRESULT MFActivate::Init(void)` — [独立报告已完整回读](../../reviews/m01-av/M01-A01-M013.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F002-M001 `__allocator inline __bcount(cb) void * __cdecl MFActivate::operator new(size_t cb)` — [独立段已交付回读](../../reviews/m01-av/M01-A01-F002-M001-003.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F002-M002 `__allocator inline __bcount(cb) void * __cdecl MFActivate::operator new[](size_t cb)` — [独立段已交付回读](../../reviews/m01-av/M01-A01-F002-M001-003.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F002-M003 `inline void __cdecl MFActivate::operator delete(void * pv)` — [独立段已交付回读](../../reviews/m01-av/M01-A01-F002-M001-003.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F002-M004 `inline void __cdecl MFActivate::operator delete[](void * pv)` — [独立段已交付回读](../../reviews/m01-av/M01-A01-F002-M004-006.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F002-M005 `inline __bcount(cb) void * __cdecl MFActivate::operator new(size_t cb, __bcount(cb) void * pv)` — [独立段已交付回读](../../reviews/m01-av/M01-A01-F002-M004-006.md)，UnmappedNeedsEvidence / I006。
- [x] M01-F002-M006 `inline void __cdecl MFActivate::operator delete(void * pv, void *)` — [独立段已交付回读](../../reviews/m01-av/M01-A01-F002-M004-006.md)，UnmappedNeedsEvidence / I006。

## 4个仅声明支持门（不是可执行方法完成框）

- [x] M01-F002-D001 `MFLockWrapper::MFLockWrapper(__in const MFLockWrapper &)`：私有非纯虚禁拷贝声明；[逐项支持证据已回读](../../reviews/m01-av/a01-declaration-support.md)，不计定义Reviewed。
- [x] M01-F002-D002 `MFLockWrapper & MFLockWrapper::operator=(__in const MFLockWrapper &)`：私有非纯虚禁赋值声明；[逐项支持证据已回读](../../reviews/m01-av/a01-declaration-support.md)，不计定义Reviewed。
- [x] M01-F002-D003 `MFActivate::MFActivate(__in const MFActivate &)`：私有非纯虚禁拷贝声明；[逐项支持证据已回读](../../reviews/m01-av/a01-declaration-support.md)，不计定义Reviewed。
- [x] M01-F002-D004 `MFActivate & MFActivate::operator=(__in const MFActivate &)`：私有非纯虚禁赋值声明；[逐项支持证据已回读](../../reviews/m01-av/a01-declaration-support.md)，不计定义Reviewed。

四框仅认证当前可见源码的声明分类/跨文件搜索处置，不认证配置闭包、不推NotImplemented；配置与Unknown父门继续未勾。

## A01支持与父门

- [ ] 宏/生成、PERFMETER/DBG/SDK配置闭包证据完成。
- [ ] 继承、模板实例、COM身份及M10导出引用处置完成。
- [ ] CandidateOnly完整清单与逐方法映射证据完成。
- [ ] A01全方法及声明/支持闭包完成。

x86/x64/托管=NotRun；Stage3=GlobalLocked。缺少同名候选仅保留UnmappedNeedsEvidence，不推NotImplemented。
