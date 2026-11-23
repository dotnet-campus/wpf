# C02 方法004：六个宏内联体

[类型/规则](types-c02.md)；[上一页](methods-c02-003.md)。调用点F022:28；真实定义`src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h`:229–235。default文本键，各宏体只计一次；类型内定义隐式static分配操作符，保留inline/__cdecl。__allocator/__bcount为注解非重载键。候选A=SystemMediaSource.cs:12–29（完整路径见001），C=同目录IndependentMediaIdentity.cs必要分配/释放局部；仅候选存储职责，CandidateOnly / NeedsEvidence。

| ID / alias | 完整签名（SAL尺寸注解保留） | 宏定义行 / 可见体摘要 | candidate / review |
|---|---|---|---|
| M01-F022-M001 / H001 | __allocator inline __bcount(cb) void * __cdecl CEvrFilterWrapper::operator new(size_t cb) | 230 / return WPFAllocClear(ProcessHeap, Mt(CEvrFilterWrapper), cb) | C构造132–137/Create139–145/FreeIdentity948；A.Create / Reviewed；[M026/N026](../../reviews/m01-av/M01-C02-M022-M026.md#m026--operator-new真实id-m01-f022-m001h001) |
| M01-F022-M002 / H002 | __allocator inline __bcount(cb) void * __cdecl CEvrFilterWrapper::operator new[](size_t cb) | 231 / 同上 | C构造132–137/Create139–145；A.Create / Reviewed；[M027/N027](../../reviews/m01-av/M01-C02-M027-M031.md#m027--new-array) |
| M01-F022-M003 / H003 | inline void __cdecl CEvrFilterWrapper::operator delete(void *pv) | 232 / WPFFree(ProcessHeap, pv) | C.Create143/Release920–933/FreeIdentityAsync935–946/FreeIdentity948；A.Create / Reviewed；[M028/N028](../../reviews/m01-av/M01-C02-M027-M031.md#m028--delete) |
| M01-F022-M004 / H004 | inline void __cdecl CEvrFilterWrapper::operator delete[](void *pv) | 233 / WPFFree(ProcessHeap, pv) | C构造132–137/Create143/FreeIdentity948；A.Create / Reviewed；[M029/N029](../../reviews/m01-av/M01-C02-M027-M031.md#m029--delete-array) |
| M01-F022-M005 / H005 | inline __bcount(cb) void * __cdecl CEvrFilterWrapper::operator new(size_t cb, __bcount(cb) void *pv) | 234 / return memset(pv, 0, cb) | C构造132–137；A.Create / Reviewed；[M030/N030](../../reviews/m01-av/M01-C02-M027-M031.md#m030--placement-new) |
| M01-F022-M006 / H006 | inline void __cdecl CEvrFilterWrapper::operator delete(void *pv, void *) | 235 / WPFFree(ProcessHeap, pv) | C.Create139–145/FreeIdentity948；A.Create / Reviewed；[M031/N031](../../reviews/m01-av/M01-C02-M027-M031.md#m031--placement-delete) |

known6 / Reviewed6。M026既有完整报告及M027–M031报告1–68均已全文实读，真实签名核对后登记H001–H006；本次仅H002–H006贡献Reviewed+5、known+0，C02 Reviewed31/known31。必要支持不另计Reviewed。分配器内部/配置、数组和placement消费者及候选映射闭包仍NeedsEvidence；Reviewed不等于Equivalent或验收通过，N027–N031不修复。支持/映射/配置及C02/M01/全部13模块父验收Unknown未勾；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。
