# M01 E06 方法清单002：h宏六体

[类型](types-e06.md) · [cpp七体](methods-e06-001.md) · [签名框](../../checklists/m01-av/methods-e06.md)
Owner M01-F063=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/swmediabuffer.h` 的DECLARE_METERHEAP_CLEAR；模板S/shared/util/UtilLib/MemUtils.h229–235已读取。下表保留inline/__cdecl及SAL，实参pheap=ProcessHeap、mt=Mt(CSWMFMediaBuffer)，无本地分支；外部配置Unknown。

| 稳定ID | 完整限定签名 | 模板行/本类实际体 | 状态 |
|---|---|---|---|
| M01-F063-M001 | `__allocator inline __bcount(cb) void * __cdecl CSWMFMediaBuffer::operator new(size_t cb)` | 230；return WPFAllocClear((ProcessHeap), Mt(CSWMFMediaBuffer), cb) | Reviewed；H001 |
| M01-F063-M002 | `__allocator inline __bcount(cb) void * __cdecl CSWMFMediaBuffer::operator new[](size_t cb)` | 231；同上清零数组分配 | Reviewed；H002 |
| M01-F063-M003 | `inline void __cdecl CSWMFMediaBuffer::operator delete(void *pv)` | 232；WPFFree((ProcessHeap), pv) | Reviewed；H003 |
| M01-F063-M004 | `inline void __cdecl CSWMFMediaBuffer::operator delete[](void *pv)` | 233；WPFFree((ProcessHeap), pv) | Reviewed；H004 |
| M01-F063-M005 | `inline __bcount(cb) void * __cdecl CSWMFMediaBuffer::operator new(size_t cb, __bcount(cb) void *pv)` | 234；return memset(pv, 0, cb) | Reviewed；H005 |
| M01-F063-M006 | `inline void __cdecl CSWMFMediaBuffer::operator delete(void *pv, void *)` | 235；WPFFree(ProcessHeap, pv) | Reviewed；H006 |

[前三宏报告](../../reviews/m01-av/M01-E06-H001-H003.md)全文回读后先补齐710节点；[后三宏报告](../../reviews/m01-av/M01-E06-H004-H006.md)三个独立段1–20已全文写后回读，再登记后三Reviewed3。E06 Reviewed13/known13，余0；M01 Reviewed713/known713，known不增。六体只归本类一次，不新增模板支持分母；CLEAR placement new执行memset，placement delete调用WPFFree，均非no-op。完整分母及支持/配置/映射/父验收Unknown未勾，NeedsEvidence、Confirmed0，NotRun、Stage3GlobalLocked，不修复。
