# M01 A09 宏实例签名框及支持门

[显式签名框](methods-a09.md) · [宏inventory](../../inventory/m01-av/methods-a09-002.md) · [类型/去重](../../inventory/m01-av/types-a09.md)

owner F016 DummyPlayer.h；类型DummySurfaceRenderer；branch default，实际配置Unknown。h:42实例化common/shared/milcom.h:53–57；h:33实例化shared/util/UtilLib/MemUtils.h:221–227。宏定义外部owner不重计，本类9个实例独立计数。九实体分3+3+3三短页，各独立段写后全文回读再勾框登记：[批1](../../reviews/m01-av/M01-A09-F016-M001-M003.md)、[批2](../../reviews/m01-av/M01-A09-F016-M004-M006.md)、[批3](../../reviews/m01-av/M01-A09-F016-M007-M009.md)。Reviewed9/9只指静态文档交付。

- [x] M01-F016-M001 `ULONG STDMETHODCALLTYPE DummySurfaceRenderer::AddRef(void)` h:42 / milcom.h:54。
- [x] M01-F016-M002 `ULONG STDMETHODCALLTYPE DummySurfaceRenderer::Release(void)` h:42 / milcom.h:55。
- [x] M01-F016-M003 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::QueryInterface(REFIID riid, void **ppvObject)` h:42 / milcom.h:56–57。
- [x] M01-F016-M004 `__allocator inline __bcount(cb) void * __cdecl DummySurfaceRenderer::operator new(size_t cb)` h:33 / MemUtils.h:222。
- [x] M01-F016-M005 `__allocator inline __bcount(cb) void * __cdecl DummySurfaceRenderer::operator new[](size_t cb)` h:33 / MemUtils.h:223。
- [x] M01-F016-M006 `inline void __cdecl DummySurfaceRenderer::operator delete(void *pv)` h:33 / MemUtils.h:224。
- [x] M01-F016-M007 `inline void __cdecl DummySurfaceRenderer::operator delete[](void *pv)` h:33 / MemUtils.h:225。
- [x] M01-F016-M008 `inline __bcount(cb) void * __cdecl DummySurfaceRenderer::operator new(size_t cb, __bcount(cb) void *pv)` h:33 / MemUtils.h:226。
- [x] M01-F016-M009 `inline void __cdecl DummySurfaceRenderer::operator delete(void *pv, void *)` h:33 / MemUtils.h:227。

仅声明排除：h:102–104拷贝构造、h:106–109赋值；本地无体，不计Reviewed，外部定义/引用闭包Unknown。

- [ ] S01 支持/实际配置闭包有证据（Unknown）。
- [ ] S02 原实现到候选双向映射及CandidateOnly闭包（Unknown）。
- [ ] S03 错误消费、资源/引用所有权及生命周期闭包（Unknown）。
- [ ] S04 x86/x64/托管验收（NotRun）。
- [ ] S05 全组审查及父级门（未满足）。

A09 known22（显式13＋宏9），宏Reviewed9/9，A09 22/22已知；累计Reviewed292 / known292。配置/候选闭包仍NeedsEvidence。模块完整方法分母Unknown，父项不勾。GlobalStage3Locked直到全部13模块阶段二全审完成且另获修复授权。无子委派/终端/脚本/运行/源码修改/artifacts整理。
