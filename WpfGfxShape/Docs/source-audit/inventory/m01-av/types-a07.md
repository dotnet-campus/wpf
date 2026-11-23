# M01 A07 类型、宏与支持 inventory

owner=M01；F074/F075唯一归queue-a A07。S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/`。revision/hash Unknown。
完整读取S/core/av/WmpClientSite.h:1–96及cpp:1–478（首段截断后从116续读至EOF），无本地#if、模板、自由函数、lambda、匿名类或嵌套类型。声明与定义逐项对应，不重复计数。显式inline=0；宏生成inline另计9，NOTIMPL宏体4另计；cpp定义13，总26。default只表示这两个文件无本地分支，不代表配置闭包完成。

| ID | 读取事实/处置 |
|---|---|
| T001 | h:29–94完整类型CWmpClientSite : public CMILCOMBase, public IServiceProvider, public IWMPGraphCreation, public IOleClientSite；五字段h:89–93，无新增嵌套类型 |
| D001 | h:27 `class CEvrFilterWrapper;`仅前向声明，不计类型定义或可执行方法 |
| D002 | h:38–44,52,57–59,64–65,75,79–88共13方法声明对应cpp13定义，归F074-M001–013，不另增分母；本组无未匹配的方法仅声明 |
| S001 | h:47 DECLARE_COM_BASE；已读common/shared/milcom.h:53–57，生成AddRef/Release/QueryInterface三体，归F075-M001–003，不重复基类实现 |
| S002 | h:66–69 NOTIMPL_METHOD；已读core/av/precomp.hpp:65、94，体为RIP后RRETURN(E_NOTIMPL)，归F075-M004–007；不是仅声明，也不是候选NotImplemented结论 |
| S003 | h:36 DECLARE_METERHEAP_CLEAR(ProcessHeap,Mt(CWmpClientSite))；已读shared/util/UtilLib/MemUtils.h:229–235，生成六个运算符体，归F075-M008–013；placement及数组重载不合并 |
| S004 | h:23 pragma once、25 MtExtern；cpp:6–7 PCH/tmh、10 MtDefine，跟踪/计量支持，不新增本地可调用定义；生成来源与完整包含闭包NeedsEvidence |
| S005 | STDMETHOD/STDMETHODIMP、SAL、FAR、__cdecl、RRETURN、IFCOOM、RIP及Mt配置/SDK实际展开仍NeedsEvidence；不伪造预处理结果或重复外部宏方法。default配置键26，x86/x64 ABI及DBG/计量分支适用性Unknown |
| S006 | cpp:217图指针仅地址观察，未AddRef；不能因析构未Release它直接判泄漏。presenter/wrapper/state字段所有权须按方法证据审查 |
| S007 | C下ClientSite/SetClientSite/IWMPGraphCreation文本检索无命中；已读SystemMediaSource.cs:1–59、IndependentMediaIdentity.cs:1–74,132–175,805–870,1210–1247（首段截断只采用1–74）。候选MF身份切片不是WMP站点一一映射，mapping NeedsEvidence；CandidateOnly完整清单Unknown，不填0 |
| S008 | 包含/宏配置/候选双向映射及验收未闭合，父支持与组不勾；完整M01分母Unknown / MethodInventoryIncomplete |

[方法第一页](methods-a07.md) · [第二页](methods-a07-002.md) · [签名框](../../checklists/m01-av/methods-a07.md)。新增known26：220→246，初始Reviewed仍220。只允许首3小方法静态审查；Stage3 GlobalLocked直到全部13模块第二阶段结束且另获修复授权；x86/x64/托管NotRun。
