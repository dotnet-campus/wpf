# F09 六个唯一宏真实Reviewed框

共同`template <typename Type>`，owner=M01，F065 UniqueList.h33；共享定义MemUtils.h221–227属M11只引用。框只表示有限source/candidate静态审查已写报告并全文回读，不表示行为等价或验收通过。

- [x] M01-F065-M001 `__allocator inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new(size_t cb)` — MemUtils.h222；Reviewed，[报告M001](../../reviews/m01-av/M01-F09-M001-M003.md)。
- [x] M01-F065-M002 `__allocator inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new[](size_t cb)` — MemUtils.h223；Reviewed，[报告M002](../../reviews/m01-av/M01-F09-M001-M003.md)。
- [x] M01-F065-M003 `inline void __cdecl UniqueList<Type>::Node::operator delete(void * pv)` — MemUtils.h224；Reviewed，[报告M003](../../reviews/m01-av/M01-F09-M001-M003.md)。
- [x] M01-F065-M004 `inline void __cdecl UniqueList<Type>::Node::operator delete[](void * pv)` — MemUtils.h225；Reviewed，[报告M004](../../reviews/m01-av/M01-F09-M004-M006.md)。
- [x] M01-F065-M005 `inline __bcount(cb) void * __cdecl UniqueList<Type>::Node::operator new(size_t cb, __bcount(cb) void * pv)` — MemUtils.h226；Reviewed，[报告M005](../../reviews/m01-av/M01-F09-M004-M006.md)。
- [x] M01-F065-M006 `inline void __cdecl UniqueList<Type>::Node::operator delete(void* pv, void*)` — MemUtils.h227；Reviewed，[报告M006](../../reviews/m01-av/M01-F09-M004-M006.md)。

[唯一目录](../../inventory/m01-av/methods-f09.md)及[六宏库存](../../inventory/m01-av/methods-f09-001.md)。末三宏报告已按1–20、21–44全文写后回读，之后才勾本轮三框；前三框保持不重计。当前计数仅见[唯一review index](../../reviews/m01-av/index.md)。F066/F10七体及M11共享定义不重计。完整分母Unknown / MethodInventoryIncomplete。

- [ ] 支持/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F09/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁、不修复。

x86/x64/托管NotRun；仅串行静态文档，无子委派、终端脚本、运行、源码修改或artifacts整理。不推等价、不等价或缺实现。
