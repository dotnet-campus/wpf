# B05 WmpStateEngineProxy：边界与B06去重

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。fileId来自[queue-b](../../plans/m01-av/queue-b.md)及[物理inventory](files-002.md)，不是按名称新分配。

| fileId/queue owner | 全文实读 | 分类及去重 |
|---|---|---|
| M01-F083 / B05 | WmpStateEngineProxy.cpp:1–23 | 仅precomp.hpp与MtDefine(WmpStateEngineProxyItem, Mem, "WmpStateEngineProxyItem")；无手写函数体，不据此认宏零方法 |
| M01-F084 / B05 | WmpStateEngineProxy.h:1–127 | 一个类模板WmpStateEngineProxyItem<Class, Datatype>、命名空间WmpStateEngineProxy；7成员声明、2自由函数模板声明；126包含inl |
| M01-F085 / B06 | WmpStateEngineProxy.inl:1–363 | 9显式模板定义。作为B05声明闭包在此展开，唯一方法owner仍F085/B06，B06续接复用，不重复新增known |

9=构造1+析构1+普通成员5+自由函数2。Method是HRESULT (Class::*)(Datatype)类型别名，不是方法定义。无本地lambda、额外嵌套类、显式实例化或本地#if；隐式特殊成员不伪造为已知体。h的inline声明与inl同体仅计一次；STDMETHOD(HrFindInterface)/STDMETHODIMP归同一体。模板实例化全集Unknown，不把每种实例再计方法。

DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(WmpStateEngineProxyItem))、MtExtern/MtDefine、CMILCOMBase及CStateThreadItem继承、precomp传递宏/配置、SDK ABI、THR/IFC/IFCOOM/EXPECT_SUCCESSINL(ID)/RRETURN/RIP/ReleaseInterface均为待闭包支持；声明生成的方法集合Unknown，绝不用显式9代替完整分母。

候选入口来自queue-b：`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`、`StateThread.cs`；仅RelatedCandidate/NeedsEvidence，非直接proxy等价证明。CandidateOnly反向闭包Unknown。

[方法1/2](methods-b05.md) · [方法2/2](methods-b05-002.md) · [真实完整签名框](../../checklists/m01-av/methods-b05.md)。首次落盘9项NotReviewed：继承Reviewed393/known393，新增known9，得到Reviewed393/known402；完整模块分母Unknown。当前状态以方法首页与[真源review索引](../../reviews/m01-av/index.md)为准。

父支持Unknown不勾；x86/x64/托管NotRun。全部13模块二阶段完成且另获授权前Stage3GlobalLocked。不委派，不终端/脚本/运行/源码修改/artifacts整理。
