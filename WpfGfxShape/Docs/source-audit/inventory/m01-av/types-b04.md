# B04 UpdateState：完整文件/类型边界

原[queue-b](../../plans/m01-av/queue-b.md)与[files-002](files-002.md)核对，非猜测fileId。S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。

| fileId | 原路径 | 全文核读与分类 |
|---|---|---|
| M01-F067 | S/UpdateState.cpp | 1–526；手写，16个显式成员定义，唯一owner F067；包含precomp.hpp、UpdateState.tmh不展开重复计数 |
| M01-F068 | S/UpdateState.h | 1–136；一个UpdateState类，继承CStateThreadItem、CMILCOMBase；16个对应显式声明，不重计 |

无本地自由函数、嵌套类型、lambda、显式模板定义、显式inline体或本地#if分支；不伪造隐式特殊成员。STDMETHOD/HrFindInterface及STDMETHODIMP为同一显式接口方法，不重计。DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(UpdateState))可能引入可执行成员，展开位置/定义集合NeedsEvidence，绝不机械判零；MtExtern、Mt、WPP/tmh、precomp传递配置与SDK ABI也未闭包。IFC/IFCOOM/TRACE/EXPECT/RRETURN及接口引用工具为支持依赖，不作为本地新增显式方法。宏生成/配置总分母Unknown，本页InventoryComplete只限手写显式本地定义。

成员含锁、两个接口指针、事件句柄、8个Optional目标、3个bool标志与2个LONGLONG票号；Optional/锁/基类支持不新增owner。声明与定义逐一对应16，不存在另计的仅声明显式普通方法；宏声明仍待展开。

候选C0=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`及`StateThread.cs`，仅来自queue-b的真实文件级入口，每个精确方法映射NeedsEvidence，不按名称等同。CandidateOnly反向闭包Unknown。

[方法1/2](methods-b04.md) · [方法2/2](methods-b04-002.md) · [完整签名框及支持门](../../checklists/m01-av/methods-b04.md)。首次清单落盘时16项全部NotReviewed，新增known16：累计Reviewed377 / known393。模块总分母仍Unknown；支持/实例/配置/验收父项不勾。执行NotRun，全部13模块阶段二全审完且另获授权前Stage3GlobalLocked；唯一串行，不委派、不终端/脚本/运行，不修改源码/expected，不整理artifacts。当前交付状态以方法首页和review索引为准。
