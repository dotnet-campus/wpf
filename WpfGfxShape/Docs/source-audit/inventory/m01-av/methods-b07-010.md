# M01 B07 方法目录010：头宏本地生成定义

F081=WmpStateEngine.h。稳定ID按调用点owner+类型+方法名/参数类型去重，不按宏模板共用body合并不同类。既有known15，不新增。M001–M005 source/candidate=Reviewed/Reviewed，报告全文写后读再登记：[第一批](../../reviews/m01-av/M01-B07-F081-M001-M005.md)。M006–M010 source/candidate=Reviewed/Reviewed，五独立段全文写后读：[第二批](../../reviews/m01-av/M01-B07-F081-M006-M010.md)，仅限该报告实际静态窗口；M011–M015 source/candidate=Reviewed/Reviewed，五独立shortreport段已全文写后读：[最后五宏](../../reviews/m01-av/M01-B07-F081-M011-M015.md)，仅限逐项列明的source宏实例、必要支持及有限candidate窗口；mapping/finding=NeedsEvidence，candidate精确入口Unknown，x86/x64/托管NotRun。
M=src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h；C=src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/milcom.h。
M:229–235完整DECLARE_METERHEAP_CLEAR；F081:49代入(ProcessHeap, Mt(CWmpStateEngine))，F081:746代入(ProcessHeap, Mt(SubArcMethodItem))。ProcessHeap展开见M:244。下面保留原SAL/__cdecl/inline，类内operator new/delete为静态成员，不另造隐式this重载。

| ID（M01-F081-） | owner | 实际展开签名 | body证据 |
|---|---|---|---|
| M001 | CWmpStateEngine | __allocator inline __bcount(cb) void * __cdecl operator new(size_t cb) | M:230；return WPFAllocClear((ProcessHeap), Mt(CWmpStateEngine), cb); |
| M002 | CWmpStateEngine | __allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb) | M:231；return WPFAllocClear((ProcessHeap), Mt(CWmpStateEngine), cb); |
| M003 | CWmpStateEngine | inline void __cdecl operator delete(void *pv) | M:232；WPFFree((ProcessHeap), pv); |
| M004 | CWmpStateEngine | inline void __cdecl operator delete[](void *pv) | M:233；WPFFree((ProcessHeap), pv); |
| M005 | CWmpStateEngine | inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv) | M:234；return memset(pv, 0, cb); |
| M006 | CWmpStateEngine | inline void __cdecl operator delete(void *pv, void *) | M:235；WPFFree(ProcessHeap, pv); |
| M007 | CWmpStateEngine | STDMETHOD_(ULONG, AddRef)(void) | C:53–54；return InternalAddRef(); |
| M008 | CWmpStateEngine | STDMETHOD_(ULONG, Release)(void) | C:55；return InternalRelease(); |
| M009 | CWmpStateEngine | STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject) | C:56–57；return InternalQueryInterface(riid, ppvObject); |
| M010 | CWmpStateEngine::SubArcMethodStack::SubArcMethodItem | __allocator inline __bcount(cb) void * __cdecl operator new(size_t cb) | M:230；return WPFAllocClear((ProcessHeap), Mt(SubArcMethodItem), cb); |
| M011 | CWmpStateEngine::SubArcMethodStack::SubArcMethodItem | __allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb) | M:231；return WPFAllocClear((ProcessHeap), Mt(SubArcMethodItem), cb); |
| M012 | CWmpStateEngine::SubArcMethodStack::SubArcMethodItem | inline void __cdecl operator delete(void *pv) | M:232；WPFFree((ProcessHeap), pv); |
| M013 | CWmpStateEngine::SubArcMethodStack::SubArcMethodItem | inline void __cdecl operator delete[](void *pv) | M:233；WPFFree((ProcessHeap), pv); |
| M014 | CWmpStateEngine::SubArcMethodStack::SubArcMethodItem | inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv) | M:234；return memset(pv, 0, cb); |
| M015 | CWmpStateEngine::SubArcMethodStack::SubArcMethodItem | inline void __cdecl operator delete(void *pv, void *) | M:235；WPFFree(ProcessHeap, pv); |

COM调用点F081:52。上述为真实STDMETHOD宏签名及完整本地body，不擅自替换SDK调用约定；STDMETHOD/STDMETHOD_的SDK/ABI配置展开仍Unknown。其内部调用不是本地新增定义。基类CMILCOMBase的Internal*、HrFindInterface默认体C:24–42不复制计入F081；F080-M036是派生覆盖，不能与COM生成QueryInterface合并。
M:221–227是ALLOC宏，不是本头调用的CLEAR宏，不登记。MtExtern、MtDefine、Mt与WPFAllocClear/WPFFree底层配置/模板/继承及隐式成员支持仍Unknown；本页不是全支持闭包。
本轮known不变；本页Reviewed15/15；B07 known113 / Reviewed113 / 已知NotReviewed0；M01 known515 / Reviewed515 / 已知未审0。最后五宏F081-M011–M015 Reviewed+5，不重复计支持。已知清单审读完不代表完整分母已知；五项验收、完整分母及头仅声明4项/SDK/ABI/配置/候选支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown，Stage2及全部父框不勾，Stage3GlobalLocked直至全部13模块二阶段完成且另获授权。精确mapping Unknown，mapping/finding=NeedsEvidence；Confirmed新增0、NotImplemented新增0。下一仅队列名：B07支持闭包补证 / B08。
[checklist](../../checklists/m01-av/methods-b07-010.md) · [头闭包](b07-header-closure.md)。未运行、未构建测试、未修改源码。
