# A10 完整签名框3/3

[前页](methods-a10-002.md) · [首页](methods-a10.md) · [inventory](../../inventory/m01-av/methods-a10-003.md)
M001–M009 Reviewed（仅已知方法有限静态交付）；映射NeedsEvidence。宏实例不等价于候选实现，独立review写后全文回读才勾；框只代表有限静态审查，不代表支持验收。

- [x] M01-F079-M001 `ULONG STDMETHODCALLTYPE CWmpPlayer::AddRef(void)` — [M030](../../reviews/m01-av/M01-A10-M030-M032.md#m030--m01-f079-m001) Reviewed / NeedsEvidence
- [x] M01-F079-M002 `ULONG STDMETHODCALLTYPE CWmpPlayer::Release(void)` — [M031](../../reviews/m01-av/M01-A10-M030-M032.md#m031--m01-f079-m002) Reviewed / NeedsEvidence
- [x] M01-F079-M003 `HRESULT STDMETHODCALLTYPE CWmpPlayer::QueryInterface(REFIID riid, void **ppvObject)` — [M032](../../reviews/m01-av/M01-A10-M030-M032.md#m032--m01-f079-m003) Reviewed / NeedsEvidence
- [x] M01-F079-M004 `__allocator inline __bcount(cb) void * __cdecl CWmpPlayer::operator new(size_t cb)` — [M033](../../reviews/m01-av/M01-A10-M033-M035.md#m033--m01-f079-m004) Reviewed / NeedsEvidence
- [x] M01-F079-M005 `__allocator inline __bcount(cb) void * __cdecl CWmpPlayer::operator new[](size_t cb)` — [M034](../../reviews/m01-av/M01-A10-M033-M035.md#m034--m01-f079-m005) Reviewed / NeedsEvidence
- [x] M01-F079-M006 `inline void __cdecl CWmpPlayer::operator delete(void *pv)` — [M035](../../reviews/m01-av/M01-A10-M033-M035.md#m035--m01-f079-m006) Reviewed / NeedsEvidence
- [x] M01-F079-M007 `inline void __cdecl CWmpPlayer::operator delete[](void *pv)` — [M036](../../reviews/m01-av/M01-A10-M036-M038.md#m036--m01-f079-m007) Reviewed / NeedsEvidence
- [x] M01-F079-M008 `inline __bcount(cb) void * __cdecl CWmpPlayer::operator new(size_t cb, __bcount(cb) void *pv)` — [M037](../../reviews/m01-av/M01-A10-M036-M038.md#m037--m01-f079-m008) Reviewed / NeedsEvidence
- [x] M01-F079-M009 `inline void __cdecl CWmpPlayer::operator delete(void *pv, void *)` — [M038](../../reviews/m01-av/M01-A10-M036-M038.md#m038--m01-f079-m009) Reviewed / NeedsEvidence

本页9框仅清单补齐，与前两页合计38框；支持闭包Unknown，父项不勾，GlobalStage3Locked；执行NotRun。
