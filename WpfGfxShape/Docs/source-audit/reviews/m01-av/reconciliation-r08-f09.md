# R08/F09 有限既有文档对账：F064–F065

[队列](../../plans/m01-av/queue-f.md#L16)与[物理库存](../../inventory/m01-av/files-002.md#L28-L29)正反对应 F064 `UniqueList.cpp`、F065 `UniqueList.h`。物理状态 NE/P/待建是旧登记，不覆盖以下方法证据。[声明映射](../../inventory/m01-av/methods-f09.md)记 F064 cpp6 include、cpp8 MtDefine，非本地定义；F065 h33 是 DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(UniqueListNode)) 唯一实例点。实例 owner M01，宏体 owner M11，只引用；不同 Type 实参不复制键。

[签名库存](../../inventory/m01-av/methods-f09-001.md)与[真实框](../../checklists/m01-av/methods-f09.md)的完整签名逐键与下列报告专属段一致，均既有 Reviewed。共同限定 `template <typename Type> UniqueList<Type>::Node`；以下编号均为 M01-F065 前缀。

| methodId 后缀 | 完整签名（共同模板限定见上） | 报告及证据界限 |
|---|---|---|
| M001 | `__allocator inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new(size_t cb)` | [首段](M01-F09-M001-M003.md#m01-f065-m001--单对象分配)，MemUtils.h222；候选仅注册/入队局部 |
| M002 | `__allocator inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new[](size_t cb)` | [次段](M01-F09-M001-M003.md#m01-f065-m002--数组分配)，h223；候选快照非 Node[] |
| M003 | `inline void __cdecl UniqueList<Type>::Node::operator delete(void * pv)` | [末段](M01-F09-M001-M003.md#m01-f065-m003--单对象释放)，h224；候选引用移除非堆释放 |
| M004 | `inline void __cdecl UniqueList<Type>::Node::operator delete[](void * pv)` | [首段](M01-F09-M004-M006.md#m01-f065-m004--数组存储释放)，h225；候选快照/移除不证数组释放 |
| M005 | `inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new(size_t cb, __bcount(cb) void * pv)` | [次段](M01-F09-M004-M006.md#m01-f065-m005--placement分配)，h226；非 CLEAR，候选容器不证 placement |
| M006 | `inline void __cdecl UniqueList<Type>::Node::operator delete(void* pv, void*)` | [末段](M01-F09-M004-M006.md#m01-f065-m006--placement匹配释放)，h227；非 no-op，候选不证失败释放 |

反查两报告的六专属段和六真实框，仅有上述六键，双向差集均空（仅既有文档）。首报告末尾 M004–M006 NotReviewed 是历史批次边界，与当前库存不同，不重置框。F065 七条配对声明（构造、析构、AddHead、Remove、Node 构造、IsEmpty、GetHead）定义留 F066/F10；字段、隐式成员、共享分配器、F10 引用片段均不重计。

最小待证：实际分配器配置/模板实例、数组与 placement 调用及失败配对、Type 所有权和双向候选闭包；两个候选文件仅 CandidateOnly。完整分母 Unknown / MethodInventoryIncomplete；正式父门不动，四格 NotRun，Stage3GlobalLocked；新增 known/Reviewed/Confirmed/NotImplemented 均 0。下一组 F10/F066。
