# M01 E02 宏实例方法清单002

[类型/支持](types-e02.md) · [显式页](methods-e02-001.md) · [签名框](../../checklists/m01-av/methods-e02.md)
F018=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/dxvamanagerwrapper.h`。实例owner M01/F018/CDXVAManagerWrapper；M11宏模板只交叉引用，不复制owner。已读MemUtils.h229–235及milcom.h53–57。default无宏定义内#if；底层配置仍Unknown。
本页known9 / Reviewed9。M001–M003见[第一批](../../reviews/m01-av/M01-E02-H001-H003.md)，M004–M006见[第二批](../../reviews/m01-av/M01-E02-H004-H006.md)，M007–M009见[最后三COM宏独立short段](../../reviews/m01-av/M01-E02-H007-H009.md)；最后报告写后全文回读1–11、12–17后勾独立签名框，三方法均Reviewed。原基类InternalAddRef/Release/QI及有限候选真实入口/引用/身份/错误合同已核读；E02-H007-N01–H009-N01及[I001](../../issues/m01-av/M01-E02-I001.md)仍NeedsEvidence。全部source=SourceLocated、mapping/finding=NeedsEvidence、x86/x64/托管=NotRun，候选CandidateOnly；非Equivalent/Confirmed/NotImplemented，不修复。本批仅新增3宏，支持不另计；M01 Reviewed668/known668、E02 Reviewed21/known21（显式12/12、宏9/9），完整分母/支持/配置/映射Unknown，所有支持及父门未勾。下一真实queue组仅读名称：E03 mediabuffer.cpp / mediabuffer.h，不展开。Stage3GlobalLocked至全部13模块二阶段完成且另获授权。

| methodId | 完整实例签名 | 实例/模板位置 |
|---|---|---|
| M01-F018-M001 | `__allocator inline __bcount(cb) void * __cdecl CDXVAManagerWrapper::operator new(size_t cb)` | h34 / MemUtils.h230 |
| M01-F018-M002 | `__allocator inline __bcount(cb) void * __cdecl CDXVAManagerWrapper::operator new[](size_t cb)` | h34 / MemUtils.h231 |
| M01-F018-M003 | `inline void __cdecl CDXVAManagerWrapper::operator delete(void * pv)` | h34 / MemUtils.h232 |
| M01-F018-M004 | `inline void __cdecl CDXVAManagerWrapper::operator delete[](void * pv)` | h34 / MemUtils.h233 |
| M01-F018-M005 | `inline __bcount(cb) void * __cdecl CDXVAManagerWrapper::operator new(size_t cb, __bcount(cb) void * pv)` | h34 / MemUtils.h234 |
| M01-F018-M006 | `inline void __cdecl CDXVAManagerWrapper::operator delete(void* pv, void*)` | h34 / MemUtils.h235 |
| M01-F018-M007 | `STDMETHOD_(ULONG, CDXVAManagerWrapper::AddRef)(void)` | h43 / milcom.h54 |
| M01-F018-M008 | `STDMETHOD_(ULONG, CDXVAManagerWrapper::Release)(void)` | h43 / milcom.h55 |
| M01-F018-M009 | `STDMETHOD(CDXVAManagerWrapper::QueryInterface)(REFIID riid, void **ppvObject)` | h43 / milcom.h56–57 |

- [x] 六分配宏实例及三COM宏实例逐方法有限静态审查已交付，三批报告均有独立段；仅Reviewed，不代表映射/支持/问题验收。
- [ ] 外部Internal方法定义owner、ABI/SDK/配置及类型页支持验收；父门未勾。
