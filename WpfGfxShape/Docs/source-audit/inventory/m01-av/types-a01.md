# M01 A01 类型、声明与支持边界

当前补记（优先于下文历史进度/下一项）：D001–D004已按[逐项支持证据](../../reviews/m01-av/a01-declaration-support.md)核实为私有、非纯虚的禁拷贝/禁赋值仅声明；全树名称及src参数/限定operator搜索未定位对应体。四个独立支持框已勾，仅认证声明分类，不增加定义Reviewed/known，不推NotImplemented。所有配置/继承/COM/M10/CandidateOnly闭包及父门仍Unknown未勾。已按queue-a转入A02完整枚举，见[types-a02](types-a02.md)与[methods-a02](methods-a02.md)；累计Reviewed166 / known193，A02全27项NotReviewed。下文“仍待支持处置”“下一为支持处置”及166/166只描述本次补记前历史，不再调度。

owner=M01；[queue-a A01](../../plans/m01-av/queue-a.md)；[物理表](files-001.md)；[方法表](methods-a01.md)；[签名框](../../checklists/m01-av/methods-a01.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。revision/hash=Unknown。
完整实读F001=S+core/av/activate.cpp:1–344、F002=同目录activate.h:1–138。仅本地定义枚举完成；继承/配置/生成闭包Unknown，M01完整分母Unknown / MethodInventoryIncomplete。

| 稳定typeId | 实体与来源 | 定义/分类与去重 |
|---|---|---|
| M01-F002-T001 | MFLockWrapper : public CCriticalSection，h:26–68 | cpp五定义；h五匹配声明不另计；无本地inline |
| M01-F002-T002 | MFActivate : public CMFAttributesImpl<IMFActivate, MFLockWrapper>，h:74–137 | cpp八定义；h八匹配声明不另计；h:78宏另有六可执行inline |
| M01-F002-T003 | class MFActivate，h:70 | 前向声明，与T002同实体，不新增类型分母 |
| M01-F002-T004 | typedef RealComObject<MFActivate, NoDllRefCount> MFActivateObj，h:72 | 别名/模板实例入口，不新增手写方法；继承/实例化闭包待证 |

## 全文件分类

F001共13显式定义：锁包装5、激活对象8；F002本地手写方法体0，但宏生成6，不能记为零方法文件。合计known19唯一本地可执行方法，声明/定义不重复。顺序按cpp物理定义，再h宏实体；编号F001-M001–M013、F002-M001–M006已核现有审查文档无碰撞。
两文件没有自由函数、模板函数体、匿名/嵌套可执行体或显式条件编译方法变体。不是宣称预处理配置无变体；STDMETHOD/STDMETHODIMP和SAL来自共享SDK，宏以实际签名展开保留STDMETHODCALLTYPE。

仅声明项（不计known19；仍待支持处置）：
- M01-F002-D001 `MFLockWrapper::MFLockWrapper(__in const MFLockWrapper &)` h:58–60。
- M01-F002-D002 `MFLockWrapper & MFLockWrapper::operator=(__in const MFLockWrapper &)` h:62–65。
- M01-F002-D003 `MFActivate::MFActivate(__in const MFActivate &)` h:120–122。
- M01-F002-D004 `MFActivate & MFActivate::operator=(__in const MFActivate &)` h:124–127。
这些私有声明注释意为禁复制；A01 cpp无对应体，未证明全树/其他配置无定义，不能据此认定缺实现。

## 宏与共享定义

实读S+shared/util/UtilLib/MemUtils.h:212–244：DECLARE_METERHEAP_CLEAR定义229–235，F002:78实例化六方法。new/new[]→WPFAllocClear；delete/delete[]→WPFFree；placement new→memset(pv,0,cb)；placement delete→WPFFree，非no-op。均inline/__cdecl，六签名见方法表；共享宏定义不另增加A01分母。ProcessHeap:244；PERFMETER/DBG计量分支闭包未证。
F001:25 MtDefine、F002:24 MtExtern属于计量支持；TRACEF/TRACEFID、IFC/IFCOOM、ReleaseInterface/SetInterface、EXPECT_SUCCESS/RRETURN及activate.tmh/precomp.hpp属于共享调用/生成支持，不能冒充额外本地自由函数，也不能宣称无可执行展开。生成/config闭包Unknown，支持框保持未勾。
实读S+Shared路径以仓库实际位置`src/Microsoft.DotNet.Wpf/src/Shared/internal/multimedia/inc/attributesbase.h`:50–140、225–283；及S+shared/util/UtilLib/Locks.h:1–140，仅为首方法必要上下文，不将继承方法或CCriticalSection重计为A01已审。

## 候选与有限拆分

候选入口SystemMediaModule.cs:1–2是退役占位，无可调用loader/fallback。IndependentMediaIdentity.cs:6–85、123–195、890–925、1219–1247实读，未建立原MFActivate/锁包装对应；Core/Av范围搜索MFActivate/MFLockWrapper无命中，不能推出NotImplemented。
候选Create、Query、BuildVtable等仅RelatedCandidate上下文；无原方法映射前不计原分母，不在本轮另审CandidateOnly全量闭包。
当前收尾：M013既有报告、方法框及inventory已实际回读，累计补至160/166、A01 13/19；随后F002六宏按3+3各自独立段写后完整回读并同步真实方法框、inventory、I006及index。现A01 19/19已知本地实体全静态已审，M01 Reviewed166/known166；全部UnmappedNeedsEvidence，I006仍NeedsEvidence，非等价/通过或缺实现。完整分母Unknown；四声明和配置/继承/COM/M10/候选闭包未完成，父门不勾。下一为支持处置，不授权扩审或修复。下段首批计数和下一项仅历史。

首批F001-M001构造与M002析构已交付[独立方法报告](../../reviews/m01-av/M01-A01-M001-002.md)并实际回读，随后两个签名框及inventory已同步Reviewed；均UnmappedNeedsEvidence，独立问题M01-AV-I006 NeedsEvidence。A01已审2/known19；累计Reviewed149 / known166，完整分母Unknown。下一唯一F001-M003 `HRESULT MFLockWrapper::Init(void) const`仍NotReviewed；M006/Create与M009/ActivateObject复杂各独占；其余仍逐签名有限领取，不由本页授权扩审。
支持、声明处置、M10导出引用、COM包装身份/继承配置和候选闭包均未完成；A01父门不勾。x86/x64/托管=NotRun；Stage3=GlobalLocked；仅静态文档，不修复。
