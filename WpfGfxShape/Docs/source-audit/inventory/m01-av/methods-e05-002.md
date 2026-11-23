# M01 E05 方法清单 002：meterheap六体

[cpp九定义](methods-e05-001.md) · [类型/支持](types-e05.md) · [签名框](../../checklists/m01-av/methods-e05.md)

唯一owner M01-F032=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/hwmediabuffer.h:29`，CHWMFMediaBuffer实例化DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CHWMFMediaBuffer))。真实模板`shared/util/UtilLib/MemUtils.h:229–235`本轮核读；本类六体各计一次，模板支持不新增分母，无本地条件分支。SAL保留如下，inline为展开限定。

| 稳定方法ID | 完整限定签名 | 模板行 / 局部体 | 状态 |
|---|---|---|---|
| M01-F032-M001 | `__allocator inline __bcount(cb) void * __cdecl CHWMFMediaBuffer::operator new(size_t cb)` | 230 / WPFAllocClear(ProcessHeap, Mt(CHWMFMediaBuffer), cb) | Reviewed；[H001独立段已全文回读](../../reviews/m01-av/M01-E05-H001-H003.md) |
| M01-F032-M002 | `__allocator inline __bcount(cb) void * __cdecl CHWMFMediaBuffer::operator new[](size_t cb)` | 231 / WPFAllocClear(ProcessHeap, Mt(CHWMFMediaBuffer), cb) | Reviewed；[H002独立段已全文回读](../../reviews/m01-av/M01-E05-H001-H003.md) |
| M01-F032-M003 | `inline void __cdecl CHWMFMediaBuffer::operator delete(void *pv)` | 232 / WPFFree(ProcessHeap, pv) | Reviewed；[H003独立段已全文回读](../../reviews/m01-av/M01-E05-H001-H003.md) |
| M01-F032-M004 | `inline void __cdecl CHWMFMediaBuffer::operator delete[](void *pv)` | 233 / WPFFree(ProcessHeap, pv) | Reviewed；[H004独立段已全文回读](../../reviews/m01-av/M01-E05-H004-H006.md) |
| M01-F032-M005 | `inline __bcount(cb) void * __cdecl CHWMFMediaBuffer::operator new(size_t cb, __bcount(cb) void *pv)` | 234 / return memset(pv, 0, cb) | Reviewed；[H005独立段已全文回读](../../reviews/m01-av/M01-E05-H004-H006.md) |
| M01-F032-M006 | `inline void __cdecl CHWMFMediaBuffer::operator delete(void *pv, void *)` | 235 / WPFFree(ProcessHeap, pv) | Reviewed；[H006独立段已全文回读](../../reviews/m01-av/M01-E05-H004-H006.md) |

M001–M003回读收尾，M004–M006三个独立段全文回读后登记；不判分配/释放等价。cpp9+宏6=E05 known15、Reviewed15；M01 known700、Reviewed700；本批新增Reviewed3、known0。placement new按实际CLEAR宏清零，placement delete实际释放，均非no-op。继承COM等不重计；声明去重见types。完整M01分母Unknown，支持/配置/映射/验收Unknown未勾，NotRun，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。
