# M06 C-FlushMemory：普通块与对象接口整组对账

<a id="c-flush-memory-reconciliation"></a>

[原组及既有四键](checklist-004.md#c-flush-memory-task)。只审普通存储记录、块所有权及失败返回；平台分配器作为接口，不审执行权限、生成或真实运行。

## 块生命周期（3 个新增定义）

- [x] F097:27–79 ↔ F098:60 `__bcount(cbSize) UINT8* CFlushMemory::Alloc(UINT32 cbSize)`：剩余大小足够时从当前剩余区域划给调用者，推进指针并扣减长度。空间不足且未标为溢出才请求新块；成功把块加到链头、以实际容量扣除头部建立剩余范围。容量估算归零或分配失败会置标记，空间仍不足则返回空；已有可用空间并不因标记而一律拒绝。实际容量足够的断言不作发布态校验；不从本接口推出任意对象对齐、零长度可用地址或对象析构语义。
- [x] F097:90–103 ↔ F098:62 `void CFlushMemory::Flush()`：沿链先保存后继，再向平台接口释放本块；结束清剩余指针、大小和溢出标记。空链也重置这些状态；不逐项调用其中对象的析构，也不维持既有块引用有效。
- [x] F098:55–58 `CFlushMemory::~CFlushMemory()`：委托本类 `Flush`，不重复计其实现；移交后源已回到空态，见原构造键。

## 放置及诊断接口（6 个新增定义）

- [x] F098:69–73 `__bcount(cbSize) void* __cdecl CFlushMemory::CChunk::operator new(size_t cbSize, void *pvMemory)`：忽略请求大小，原样返回提供的存储地址，不验证大小或对齐。
- [x] F098:74–77 `void __cdecl CFlushMemory::CChunk::operator delete(void*, void*)`：接口正文调用 `WarpError`，不释放块；不推断宏实际效果。
- [x] F098:112–115 `void __cdecl CFlushObject::operator delete(void*)`：调用 `WarpError`；不向块分配器返还存储。
- [x] F098:116–119 `void __cdecl CFlushObject::operator delete[](void*)`：数组版本，同为诊断，不遍历或释放块。
- [x] F098:123–127 `__bcount(cbSize) void* __cdecl CFlushObject::operator new(size_t cbSize, void *pvMemory)`：原样返回给定地址，不分配、不检查缓冲区。
- [x] F098:128–131 `void __cdecl CFlushObject::operator delete(void*, void*)`：放置版诊断，不回收存储；与普通释放签名分开。

F098:110–111 的两个私有普通 `new`／`new[]` 仅声明，注释明示设计为无实现；不计定义或 NotImplemented。F097:1–105 两定义、F098:1–134 十一定义（既有 4 + 此次 7），累计 13/13；无本地条件定义，显式定义及直接支持差集为零。项目/PCH 与外组平台接口不重计。实际配置、对齐、生命周期、消费者及 C4 映射仍待证；四格 NotRun，Stage3GlobalLocked。
