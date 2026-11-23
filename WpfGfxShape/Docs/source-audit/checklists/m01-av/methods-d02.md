# M01-S2-D02：eventproxy 独立方法复选框

[组页](checklist-002.md) · [模块](index.md) · [规则](../rules.md) · [方法清单](../../inventory/m01-av/methods-002.md)
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；F019=core/av/eventproxy.cpp，F020=core/av/eventproxy.h。
18个已知可执行实体，沿用原ID/批号；声明定义合并，不是全组生成/配置闭包或全模块分母。default仅表示本地无显式条件分支。Checked只表示有限静态交付，非Equivalent/Passed。

## 完整签名框（先展开，后领有限批）

- [x] M01-F019-M001 / B009 · `CEventProxyDescriptor::CEventProxyDescriptor()`；cpp:33–38/h:33；[review](../../reviews/m01-av/M01-B009.md)：SourceLocated / CandidateMapped / Reviewed / NoneRecorded。
- [x] M01-F019-M002 / B010 · `CEventProxy::CEventProxy()`；cpp:45–66/h:55；[review](../../reviews/m01-av/M01-B010.md)：SourceLocated / CandidateMapped / Reviewed / Issue I002 NeedsEvidence。
- [x] M01-F019-M003 / B011 · `CEventProxy::~CEventProxy()`；cpp:73–125/h:56 virtual；[review](../../reviews/m01-av/M01-B011.md)：SourceLocated / NeedsEvidence(mapping) / Reviewed / Issue I002 NeedsEvidence。
- [x] M01-F019-M004 / B012 · `static HRESULT CEventProxy::Create(__in_ecount(1) const CEventProxyDescriptor &epd, __deref_out_ecount(1) CEventProxy **ppEventProxy)`；cpp:132–151/h:66–69；[review](../../reviews/m01-av/M01-B012.md)：SourceLocated / CandidateMapped / Reviewed / Issue I002 NeedsEvidence。
- [x] M01-F019-M005 / B013 · `HRESULT CEventProxy::RaiseEvent(BYTE *pb, ULONG cb)`；cpp:158–174/h:87–90 STDMETHOD；[review](../../reviews/m01-av/M01-B013.md)：SourceLocated / CandidateMapped / Reviewed / Issue I002 D项 NeedsEvidence。
- [x] M01-F019-M006 / B014 · `void CEventProxy::Shutdown(void)`；cpp:181–200/h:92–95；[review](../../reviews/m01-av/M01-B014.md)：SourceLocated / CandidateMapped / Reviewed / Issue I002 D项 NeedsEvidence。
- [x] M01-F019-M007 / B015 · `ULONG CEventProxy::AddRef()`；cpp:206–209/h:81–82 STDMETHOD_；[review](../../reviews/m01-av/M01-B015.md)：SourceLocated / CandidateMapped / Reviewed / Issue I002 E项 NeedsEvidence。
- [x] M01-F019-M008 / B016 · `ULONG CEventProxy::Release()`；cpp:211–222/h:84–85 STDMETHOD_；[review](../../reviews/m01-av/M01-B016.md)：SourceLocated / CandidateMapped / Reviewed / Issue I002 B项 NeedsEvidence。
- [x] M01-F019-M009 / B017 · `HRESULT CEventProxy::QueryInterface(REFIID riid, void **ppvObject)`；cpp:224–251/h:76–79 LPVOID*声明；[review](../../reviews/m01-av/M01-B017.md)：SourceLocated / CandidateMapped / Reviewed / Issue I002 F项 NeedsEvidence。
- [x] M01-F019-M010 / B018 · `HRESULT CEventProxy::Init(__in_ecount(1) const CEventProxyDescriptor &epd)`；cpp:253–266/h:58–61；[review](../../reviews/m01-av/M01-B018.md)：SourceLocated / NeedsEvidence(mapping) / Reviewed / Issue I002 C项 NeedsEvidence。
- [x] M01-F019-M011 / B019 · `CEventProxy::~CEventProxy()::<ExceptionFilter>::operator()(LPEXCEPTION_POINTERS exInfo) const -> DWORD`；cpp:82–102；[review](../../reviews/m01-av/M01-B019.md)：SourceLocated / Unmapped / Reviewed / Issue I002 B项 NeedsEvidence。
- [x] M01-F019-M012 / B020 · `CEventProxy::~CEventProxy()::<Dispose>::operator()(CEventProxyDescriptor& epd) const -> void`；cpp:112–122；捕获&ExceptionFilter；[review](../../reviews/m01-av/M01-B020.md)：SourceLocated / Unmapped / Reviewed / Issue I002 B项 NeedsEvidence。
- [x] M01-F020-M001 / B021（D02 M013） · `CEventProxy::__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)`；h:64→shared/util/UtilLib/MemUtils.h:222；[独立review](../../reviews/m01-av/M01-B021-M001.md)：Unmapped / Reviewed，支持待证。
- [x] M01-F020-M002 / B021（D02 M014） · `CEventProxy::__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)`；h:64→MemUtils.h:223；[独立review](../../reviews/m01-av/M01-B021-M002.md)：Unmapped / Reviewed，支持待证。
- [x] M01-F020-M003 / B022（D02 M015） · `CEventProxy::inline void __cdecl operator delete(void * pv)`；h:64→MemUtils.h:224；[独立review](../../reviews/m01-av/M01-B022-M003.md)：Unmapped / Reviewed；UnmappedNeedsEvidence，支持验收待证。
- [x] M01-F020-M004 / B022（D02 M016） · `CEventProxy::inline void __cdecl operator delete[](void * pv)`；h:64→MemUtils.h:225；[独立review](../../reviews/m01-av/M01-B022-M004.md)：Unmapped / Reviewed；UnmappedNeedsEvidence，支持验收待证。
- [x] M01-F020-M005 / B023（D02 M017） · `CEventProxy::inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void * pv)`；h:64→MemUtils.h:226；[独立review](../../reviews/m01-av/M01-B023-M005.md)：Unmapped / Reviewed；UnmappedNeedsEvidence，支持验收待证。
- [x] M01-F020-M006 / B024（D02 M018；历史规划B023） · `CEventProxy::inline void __cdecl operator delete(void* pv, void*)`；h:64→MemUtils.h:227；[独立review](../../reviews/m01-av/M01-B024-M006.md)：Unmapped / Reviewed；UnmappedNeedsEvidence，调用WPFFree(ProcessHeap,pv)，非空操作，支持验收待证。

## 已知展开与未知支持（不得混为零方法）

- [x] 已有18实体完整签名转录，F019:1–267/F020:1–107及MemUtils.h:218–230回读核对；本项不表示行为已审。
- [ ] precomp.hpp/eventproxy.tmh、WPP_INIT_TRACING/LogAVDataX：producer/consumer、生成实体数、配置及架构适用性Unknown；关联F004/F009/F028和M11/M12，不能填零。
- [ ] MtExtern/MtDefine、DECLARE_METERHEAP_ALLOC及STDMETHOD/STDMETHOD_：六个已定位运算符保留，完整SDK/计量分支、ABI配置Unknown；不复制M11宏定义物理归属。
- [ ] CandidateOnly新增/隐式实体全清单与原定义去重、跨架构布局/调用约定支持证据；尚未完成，不加原分母。
- [ ] 全组完整定义/支持闭包展开完成；18 known list不替代此门。
- [ ] 全部纳入方法及支持静态排查完成；未审方法不勾，Unmapped不推NotImplemented。
- [ ] 全组最终文档双向对账、父条件同步并回读；有限批交付不替代此门。

CEventProxyDescriptor h:29–46仅有显式构造和三个字段；本组全文及WpfGfx根CEventProxyDescriptor文本搜索未见显式析构定义，不创建析构methodId或review。不把编译器隐式平凡析构当已审显式方法；搜索不证明所有外部配置闭包。
本轮lambda逐方法独立交付见上方方法框与review；累计、剩余及下一实体只引用[唯一真源索引](../../reviews/m01-av/index.md)。I002关闭SEH/运行时及所有权合同保持待证；后续实体定位见[规划](../../plans/m01-av/d02-remaining.md)，定位不代替审查。每方法同步后实际回读，有限交付不闭合父门。
D01两仅声明及宏配置仍Unknown、父门不勾；D02/D子域/M01父门亦未完成。Stage3=GlobalLocked；x86/x64/托管=NotRun。
