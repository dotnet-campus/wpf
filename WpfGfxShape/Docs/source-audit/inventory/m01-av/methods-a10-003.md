# A10 方法3/3：F079 九宏实例

[类型](types-a10.md) · [前页](methods-a10-002.md) · [九签名框](../../checklists/m01-av/methods-a10-003.md)
owner=M01-F079；WmpPlayer.h:35/46，default。宏实例定义去重后9项；外部宏owner不重复计。source SourceLocated；mapping/finding NeedsEvidence，执行NotRun。M001–M003 Reviewed / RelatedCandidate，独立证据见[M030–M032](../../reviews/m01-av/M01-A10-M030-M032.md)对应段；M004–M006 Reviewed / RelatedCandidate，独立证据见[M033–M035](../../reviews/m01-av/M01-A10-M033-M035.md)对应段；M007–M009 Reviewed / RelatedCandidate，独立证据见[M036–M038](../../reviews/m01-av/M01-A10-M036-M038.md)对应段。累计Reviewed330 / known330，A10 38/38仅已知方法，非全M01完整。支持不重计；Reviewed仅有限静态审查。

| methodId | 完整签名 | 宏定义 |
|---|---|---|
| M01-F079-M001 | ULONG STDMETHODCALLTYPE CWmpPlayer::AddRef(void) | common/shared/milcom.h:54 |
| M01-F079-M002 | ULONG STDMETHODCALLTYPE CWmpPlayer::Release(void) | common/shared/milcom.h:55 |
| M01-F079-M003 | HRESULT STDMETHODCALLTYPE CWmpPlayer::QueryInterface(REFIID riid, void **ppvObject) | common/shared/milcom.h:56–57 |
| M01-F079-M004 | __allocator inline __bcount(cb) void * __cdecl CWmpPlayer::operator new(size_t cb) | shared/util/UtilLib/MemUtils.h:230 |
| M01-F079-M005 | __allocator inline __bcount(cb) void * __cdecl CWmpPlayer::operator new[](size_t cb) | MemUtils.h:231 |
| M01-F079-M006 | inline void __cdecl CWmpPlayer::operator delete(void *pv) | MemUtils.h:232 |
| M01-F079-M007 | inline void __cdecl CWmpPlayer::operator delete[](void *pv) | MemUtils.h:233 |
| M01-F079-M008 | inline __bcount(cb) void * __cdecl CWmpPlayer::operator new(size_t cb, __bcount(cb) void *pv) | MemUtils.h:234 |
| M01-F079-M009 | inline void __cdecl CWmpPlayer::operator delete(void *pv, void *) | MemUtils.h:235 |

COM分别转InternalAddRef/InternalRelease/InternalQueryInterface；CLEAR普通/数组分配转WPFAllocClear，普通/数组释放转WPFFree，placement new转memset，placement delete转WPFFree。九实例均已有限静态Reviewed，但不代表合同等价或支持验收；配置/计量/ABI/WPP支持闭包Unknown，父项不勾，GlobalStage3Locked。
