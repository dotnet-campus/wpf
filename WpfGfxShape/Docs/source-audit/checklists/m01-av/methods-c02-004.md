# C02 完整签名框004：宏inline

[inventory位置/真实宏体](../../inventory/m01-av/methods-c02-004.md)；[前](methods-c02-003.md)。F022:28；default；逐项候选SystemMediaSource.cs:12–29及IndependentMediaIdentity.cs必要分配/释放局部，CandidateOnly / NeedsEvidence；当前Reviewed6/known6。

- [x] M01-F022-M001/H001 `__allocator inline __bcount(cb) void * __cdecl CEvrFilterWrapper::operator new(size_t cb)`；[M026/N026完整报告已全文回读](../../reviews/m01-av/M01-C02-M022-M026.md#m026--operator-new真实id-m01-f022-m001h001)。
- [x] M01-F022-M002/H002 `__allocator inline __bcount(cb) void * __cdecl CEvrFilterWrapper::operator new[](size_t cb)`；[M027/N027](../../reviews/m01-av/M01-C02-M027-M031.md#m027--new-array)。
- [x] M01-F022-M003/H003 `inline void __cdecl CEvrFilterWrapper::operator delete(void *pv)`；[M028/N028](../../reviews/m01-av/M01-C02-M027-M031.md#m028--delete)。
- [x] M01-F022-M004/H004 `inline void __cdecl CEvrFilterWrapper::operator delete[](void *pv)`；[M029/N029](../../reviews/m01-av/M01-C02-M027-M031.md#m029--delete-array)。
- [x] M01-F022-M005/H005 `inline __bcount(cb) void * __cdecl CEvrFilterWrapper::operator new(size_t cb, __bcount(cb) void *pv)`；[M030/N030](../../reviews/m01-av/M01-C02-M027-M031.md#m030--placement-new)。
- [x] M01-F022-M006/H006 `inline void __cdecl CEvrFilterWrapper::operator delete(void *pv, void *)`；[M031/N031](../../reviews/m01-av/M01-C02-M027-M031.md#m031--placement-delete)。

M027–M031既有报告已完整实读1–68并与上述真实签名逐项核对；仅登记有限静态Reviewed，不等于行为等价或验收通过。N027–N031仍NeedsEvidence，不修复。

- [ ] 宏/配置/支持/映射闭包及C02/M01/全13模块父验收：Unknown / NeedsEvidence。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。
