# F09 六个宏生成方法：唯一库存

共同限定类型`template <typename Type> UniqueList<Type>::Node`，实例位置F065 core/av/UniqueList.h33；宏定义shared/util/UtilLib/MemUtils.h221–227，物理owner=M11只引用，以下实例owner均M01。限定名中的operator为类内静态分配/释放运算符，不另造包装方法；签名保留源码注解及调用约定。

| 唯一methodId | 完整限定签名 | 宏体位置 | 状态/报告 |
|---|---|---|---|
| M01-F065-M001 | `__allocator inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new(size_t cb)` | MemUtils.h222 | Reviewed，[M001报告](../../reviews/m01-av/M01-F09-M001-M003.md) |
| M01-F065-M002 | `__allocator inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new[](size_t cb)` | MemUtils.h223 | Reviewed，[M002报告](../../reviews/m01-av/M01-F09-M001-M003.md) |
| M01-F065-M003 | `inline void __cdecl UniqueList<Type>::Node::operator delete(void * pv)` | MemUtils.h224 | Reviewed，[M003报告](../../reviews/m01-av/M01-F09-M001-M003.md) |
| M01-F065-M004 | `inline void __cdecl UniqueList<Type>::Node::operator delete[](void * pv)` | MemUtils.h225 | Reviewed，[M004报告](../../reviews/m01-av/M01-F09-M004-M006.md) |
| M01-F065-M005 | `inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new(size_t cb, __bcount(cb) void * pv)` | MemUtils.h226 | Reviewed，[M005报告](../../reviews/m01-av/M01-F09-M004-M006.md) |
| M01-F065-M006 | `inline void __cdecl UniqueList<Type>::Node::operator delete(void* pv, void*)` | MemUtils.h227 | Reviewed，[M006报告](../../reviews/m01-av/M01-F09-M004-M006.md) |

候选统一仅文件级入口：WpfGfxShape/Code/WpfGfxShape/Core/Av/StateThread.cs、CompositionNotifier.cs；逐方法映射尚Unknown，CandidateOnly / NeedsEvidence，非一对一实现声明。必要候选签名、行号及存储所有权证据见两份报告的各独立段。真实Reviewed框见[checklist](../../checklists/m01-av/methods-f09.md)。末三宏报告已按1–20、21–44全文写后回读，再勾框并登记本表；前三宏不重计。当前计数仅见[唯一review index](../../reviews/m01-av/index.md)。F066七体仅交叉定位；M11不重计。

支持/配置/模板实例/声明闭包及所有父验收Unknown，candidate和问题验收NeedsEvidence，Confirmed0；均未勾。完整分母Unknown / MethodInventoryIncomplete。不推等价、不等价或缺实现。x86/x64/托管NotRun；Stage3GlobalLocked至全13模块第二阶段结束且另获授权。仅静态文档，不运行、不修复。
