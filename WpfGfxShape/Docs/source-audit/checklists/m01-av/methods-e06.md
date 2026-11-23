# M01 E06 独立完整签名框

[类型/父门](../../inventory/m01-av/types-e06.md) · [cpp清单](../../inventory/m01-av/methods-e06-001.md) · [宏清单](../../inventory/m01-av/methods-e06-002.md)
仅方法静态报告实际写入并全文回读后勾Reviewed；不表示映射/支持/验收通过。CPP owner F062；h宏owner F063；条件分支及SAL见清单。

- [x] M01-F062-M001 `CSWMFMediaBuffer::CSWMFMediaBuffer(__in UINT uiID, __in LONG continuity, __in UINT uiWidth, __in UINT uiHeight, __in D3DFORMAT format, __in CD3DDeviceLevel1 *pRenderDevice)`
- [x] M01-F062-M002 `CSWMFMediaBuffer::~CSWMFMediaBuffer(void)`（__override）
- [x] M01-F062-M003 `HRESULT CSWMFMediaBuffer::GetBitmapSource(__in bool syncChannel, __in_opt CD3DDeviceLevel1 *pDisplayDevice, __deref_out IWGXBitmapSource **ppIBitmapSource)`（__override）
- [x] M01-F062-M004 `HRESULT CSWMFMediaBuffer::DoneWithBitmap(void)`（__override）
- [x] M01-F062-M005 `HRESULT CSWMFMediaBuffer::Init(void)`（__override）
- [x] M01-F062-M006 `HRESULT CSWMFMediaBuffer::CreateCompositionObjects(void)`
- [x] M01-F062-M007 `HRESULT CSWMFMediaBuffer::AliasBitmap(__in CClientMemoryBitmap *pClientBitmap, __in bool initializing)`
- [x] M01-F063-M001 `__allocator inline __bcount(cb) void * __cdecl CSWMFMediaBuffer::operator new(size_t cb)`
- [x] M01-F063-M002 `__allocator inline __bcount(cb) void * __cdecl CSWMFMediaBuffer::operator new[](size_t cb)`
- [x] M01-F063-M003 `inline void __cdecl CSWMFMediaBuffer::operator delete(void *pv)`
- [x] M01-F063-M004 `inline void __cdecl CSWMFMediaBuffer::operator delete[](void *pv)`
- [x] M01-F063-M005 `inline __bcount(cb) void * __cdecl CSWMFMediaBuffer::operator new(size_t cb, __bcount(cb) void *pv)`
- [x] M01-F063-M006 `inline void __cdecl CSWMFMediaBuffer::operator delete(void *pv, void *)`

- [ ] E06支持/配置/候选映射/问题验收及组完成（Unknown/NeedsEvidence）。
- [ ] M01父验收及全部13模块第二阶段全局门。

当前E06 Reviewed13/known13，余0；M01 Reviewed713/known713，完整分母Unknown。[前三宏短页](../../reviews/m01-av/M01-E06-H001-H003.md)1–20已全文回读并补齐710节点登记；[后三宏三个独立段](../../reviews/m01-av/M01-E06-H004-H006.md)1–12、13–20已全文写后回读，再勾F063-M004–M006，新增Reviewed3、known0。六宏N01归I001 NeedsEvidence、Confirmed0。下一queue组仅仅读名字，不展开不领取。Reviewed仅有限静态审查；支持/配置/CandidateOnly映射及父门Unknown或NeedsEvidence未勾，x86/x64/托管NotRun，不推Equivalent/NotImplemented、不修复。Stage3GlobalLocked至全部13模块第二阶段全审完成且另获授权。
