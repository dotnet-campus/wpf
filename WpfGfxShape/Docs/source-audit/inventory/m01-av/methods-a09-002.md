# M01 A09 方法 inventory 2/2：宏实例

[类型](types-a09.md) · [显式页](methods-a09.md) · [宏签名框](../../checklists/m01-av/methods-a09-002.md)

owner F016；类型DummySurfaceRenderer；branch default，配置Unknown。h:42引用common/shared/milcom.h:53–57三COM体；h:33引用shared/util/UtilLib/MemUtils.h:221–227六ALLOC体。宏定义外部owner不重计，类实例独立计数9。source SourceLocated，mapping/finding NeedsEvidence，execution NotRun。

| methodId | 完整签名 | h调用 / 宏定义行 | review |
|---|---|---|---|
| M01-F016-M001 | ULONG STDMETHODCALLTYPE DummySurfaceRenderer::AddRef(void) | 42 / milcom.h:54 | Reviewed；[第1批独立段](../../reviews/m01-av/M01-A09-F016-M001-M003.md)写后全文回读；NeedsEvidence(I012) |
| M01-F016-M002 | ULONG STDMETHODCALLTYPE DummySurfaceRenderer::Release(void) | 42 / milcom.h:55 | Reviewed；第1批M002独立段已回读；NeedsEvidence(I012) |
| M01-F016-M003 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::QueryInterface(REFIID riid, void **ppvObject) | 42 / milcom.h:56–57 | Reviewed；第1批M003独立段已回读；NeedsEvidence(I012) |
| M01-F016-M004 | __allocator inline __bcount(cb) void * __cdecl DummySurfaceRenderer::operator new(size_t cb) | 33 / MemUtils.h:222 | Reviewed；[第2批独立段](../../reviews/m01-av/M01-A09-F016-M004-M006.md)写后全文回读；NeedsEvidence(I012) |
| M01-F016-M005 | __allocator inline __bcount(cb) void * __cdecl DummySurfaceRenderer::operator new[](size_t cb) | 33 / MemUtils.h:223 | Reviewed；第2批M005独立段已回读；NeedsEvidence(I012) |
| M01-F016-M006 | inline void __cdecl DummySurfaceRenderer::operator delete(void *pv) | 33 / MemUtils.h:224 | Reviewed；第2批M006独立段已回读；NeedsEvidence(I012) |
| M01-F016-M007 | inline void __cdecl DummySurfaceRenderer::operator delete[](void *pv) | 33 / MemUtils.h:225 | Reviewed；[第3批独立段](../../reviews/m01-av/M01-A09-F016-M007-M009.md)写后全文回读；NeedsEvidence(I012) |
| M01-F016-M008 | inline __bcount(cb) void * __cdecl DummySurfaceRenderer::operator new(size_t cb, __bcount(cb) void *pv) | 33 / MemUtils.h:226 | Reviewed；第3批M008独立段已回读；NeedsEvidence(I012) |
| M01-F016-M009 | inline void __cdecl DummySurfaceRenderer::operator delete(void *pv, void *) | 33 / MemUtils.h:227 | Reviewed；第3批M009独立段已回读；NeedsEvidence(I012) |

仅声明排除（非方法审查完成项）：DummySurfaceRenderer::DummySurfaceRenderer(__in const DummySurfaceRenderer &) h:102–104；DummySurfaceRenderer &DummySurfaceRenderer::operator=(__in const DummySurfaceRenderer &) h:106–109。是否存在外部定义/引用属于支持闭包Unknown；本地无体不造Reviewed。不把宏读取当审查，不继承A08状态；本页9/9 Reviewed；三批独立段均写后全文回读再登记，累计Reviewed292 / known292，A09 22/22已知（显式13＋宏9），不是完整M01分母已闭合。全M01分母Unknown，父项不勾，GlobalStage3Locked。
