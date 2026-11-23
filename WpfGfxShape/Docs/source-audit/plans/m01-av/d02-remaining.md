# D02：B017后剩余九实体取证规划（非review）

## 范围与定位证据

仅规划，不授予后续审查；九实体全部NotReviewed、不勾。保留原methodId及B018–B023；唯一待另派入口B018。S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`；E=Core/Av/EventProxy.cs，A=Abi/EventProxyExports.cs，候选路径均拼接C。
本次定位核读S+core/av/eventproxy.cpp:73–125（匿名体）、253–266（Init），core/av/eventproxy.h:1–107（64宏调用点），shared/util/UtilLib/MemUtils.h:205–233（221–227完整宏定义）；候选E:1–176/A:1–118。只记录入口，不完成九方法行为对照、失败/配置调查。原匿名体在本次读取1–127响应内完整显示至125；不声称该次读完cpp全文。

## 实际签名、原展开与候选入口

| methodId / 批次 | 实际签名和原位置（均本地default） | 候选入口/映射边界 | 下一有限取证 |
|---|---|---|---|
| F019-M010 / B018 | `HRESULT CEventProxy::Init(__in_ecount(1) const CEventProxyDescriptor &epd)` cpp:253–266/h:58–61 | E:31–51 `internal static int Create(in EventProxyDescriptor descriptor, out EventProxy? proxy)`及16–29锁/字段初始化；A:38–72发布/失败收尾；NeedsEvidence(mapping) | 独占1方法：核Init拆并、描述符接管与锁Init失败；沿I002 B/C，不能重计Create |
| F019-M011 / B019 | `CEventProxy::~CEventProxy()::<ExceptionFilter>::operator()(LPEXCEPTION_POINTERS exInfo) const -> DWORD` cpp:82–102，无捕获 | Unmapped；E:101–135零引用释放、A:104–108异常屏障仅搜索线索 | 独占1实体：完整异常记录/参数/返回常量及支持运行时；不能把catch当已映射SEH |
| F019-M012 / B020 | `CEventProxy::~CEventProxy()::<Dispose>::operator()(CEventProxyDescriptor& epd) const -> void` cpp:112–122，捕获&ExceptionFilter | Unmapped；E:121–131 Dispose/finally、A:104–108仅线索 | 独占1实体：SEH包装/回调/筛选依赖B019；不重计析构本体 |
| F020-M001 / B021 | `CEventProxy::__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` h:64→MemUtils.h:222 | Unmapped；E:41–43托管对象/descriptor分配、A:48–50身份/root分配仅线索 | 与M002最多2实体；核WPFAlloc(ProcessHeap, Mt(CEventProxy), cb)及失败合同，不把NativeMemory自动映射 |
| F020-M002 / B021 | `CEventProxy::__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` h:64→MemUtils.h:223 | Unmapped；同上，未定位对应数组入口 | 核数组使用/计量/异常及调用者；无同名不推NotImplemented |
| F020-M003 / B022 | `CEventProxy::inline void __cdecl operator delete(void * pv)` h:64→MemUtils.h:224 | Unmapped；E:125–130及A:66–70仅清理线索 | 与M004最多2实体；核WPFFree(ProcessHeap,pv)、对象存储与descriptor存储区别 |
| F020-M004 / B022 | `CEventProxy::inline void __cdecl operator delete[](void * pv)` h:64→MemUtils.h:225 | Unmapped；同上，数组释放入口未定位 | 数组配对/调用者独立核证，不借M003完成勾选 |
| F020-M005 / B023 | `CEventProxy::inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void * pv)` h:64→MemUtils.h:226 | Unmapped；E:41–43/A:48无已定位placement入口 | 与M006最多2实体；展开体`return pv; cb;`及调用者/配置另核 |
| F020-M006 / B023 | `CEventProxy::inline void __cdecl operator delete(void* pv, void*)` h:64→MemUtils.h:227 | Unmapped；E:125–130/A:66–70仅失败清理线索 | 展开体`WPFFree(ProcessHeap,pv)`；核placement构造失败匹配与所有权，不能假设no-op |

methodId均补前缀M01-；匿名体限定名是文档锚，不是编译器ABI名。宏实参在h:64为ProcessHeap、Mt(CEventProxy)，定义键保留F020调用点+限定类型+展开签名+default，宏定义物理owner仍M11；不重复计定义文件分母。六个已定位运算符不代表完整配置闭包。

## 未知支持及门

WPP_INIT_TRACING/LogAVDataX、precomp.hpp/eventproxy.tmh producer/consumer、生成实体数，MtExtern/MtDefine/Mt、SDK的STDMETHOD/STDMETHOD_与布局/调用约定、计量分支、CandidateOnly去重仍Unknown。不是零方法，不勾D02完整展开/支持/最终对账；不因候选入口线索而改八个Unmapped或M010映射状态。
B017后D02 Reviewed9/已知18、余9；M01已审17，模块分母Unknown。后续批即使定位足够也须逐方法独立review、勾选、同步回读；本轮不追加B018审查。D01/D02/D子域/M01父门未满；Stage3=GlobalLocked。x86/x64/托管=NotRun，仅文档，无运行或源码/expected/artifacts改动。
