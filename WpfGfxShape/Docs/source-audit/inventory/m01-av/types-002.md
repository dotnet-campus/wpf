# M01 类型分页 002：eventproxy（M01-P02部分交付）

## 范围与已读

owner=M01；revision/dirty/hash=Unknown。前页[001](types-001.md)；本页不覆写既有清单。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。
F019=S+core/av/eventproxy.cpp:1–267，F020=S+core/av/eventproxy.h:1–107，全文分段读至EOF。
枚举完整性：本组显式类型/具名方法/lambda及已定位分配宏展开完成；WPP配置展开仍Unknown，非整个M01 InventoryComplete。
本页2个具名类型定义、2个匿名lambda闭包登记；具名类型与匿名闭包分列，不隐藏后者。

## 类型定位

| typeId | 原限定名/种类及源码位置 | 候选位置（C+） | 状态 | 方法页 |
|---|---|---|---|---|
| M01-T-F020-CEventProxyDescriptor | CEventProxyDescriptor/class；F020:29–46；构造F019:33–38 | Core/Av/EventProxy.cs:5–11 EventProxyDescriptor/struct | CandidateMapped / NotReviewed | [002](methods-002.md) |
| M01-T-F020-CEventProxy | CEventProxy/class : IMILEventProxy；F020:51–104；F019:45–266 | Core/Av/EventProxy.cs:14–176 EventProxy；Abi/EventProxyExports.cs:7–118 ABI分层 | CandidateMapped / NotReviewed | [002](methods-002.md) |
| M01-T-F019-Lambda-ExceptionFilter | 析构局部匿名闭包；F019:82–102，无具名类型声明 | Unmapped | Unmapped / NotReviewed | F019-M011 |
| M01-T-F019-Lambda-Dispose | 析构局部匿名闭包；F019:112–122，无具名类型声明 | Unmapped | Unmapped / NotReviewed | F019-M012 |

## 声明/定义与特殊实体去重

- F020:33、55–61、66–95共10个方法声明，对应F019-M001–M010；不另计仅声明方法。
- F020:35–43的pfnDispose/pfnRaiseEvent为函数指针字段，不是本地函数定义；调用约定__stdcall须后续取证，不计两个方法。
- F020:103与F019:26的ms_mediaCount为静态数据声明/定义，不是静态方法；本组静态具名方法只有Create。
- 构造2、析构1、其他具名成员7；析构内lambda调用运算符2另列；F020:64分配宏展开inline运算符6另列，共18个已知可执行实体。
- 显式自由函数0、具名模板定义0、纯虚/仅声明未定义方法0、手写inline定义0；宏inline为6，不能将其漏记为0。
- 未显式声明的编译器隐式成员/闭包构析不伪造方法行；lambda函数体单独登记，不重复析构的调用语句。
- STDMETHOD/STDMETHOD_保留COM声明写法，具名实现与声明合并；SDK宏精确配置展开/ABI仍NeedsEvidence。
- DECLARE_METERHEAP_ALLOC展开来自S+shared/util/UtilLib/MemUtils.h:221–227，owner=M11，仅引用宏定义；实例6个方法键归调用点F020:64，不在M11重复登记CEventProxy实例。
- MtExtern/MtDefine参见S+shared/inc/AvalonDebugP.h:214–235：所读分支是计量数据声明/初始化或空展开，不新增显式函数定义。
- F019:22 eventproxy.tmh、52 WPP_INIT_TRACING、LogAVDataX及其配置生成实体/变体总数Unknown；挂接F004/F009/F028及M11/M12，不以未生成推为0。
- 原组无显式#if分支；default仅表示读到的默认源码路径，不能证明x86/x64布局/调用约定一致。

## 候选新增边界

Abi/EventProxyExports.cs的NativeObject、VtableOwner为CandidateOnly结构边界，不增加原类型分母。
EventProxy.AttachNativeIdentity、CreateCom、ReleaseCom、RaiseCom、RaiseEvent(ReadOnlySpan<byte>)及ABI表构建/对象取得是候选新增/适配线索。
候选新增完整类型/方法分母Unknown；不得将托管默认值初始化自动映射为原descriptor显式构造。

## 未决、影响与续接

已知定位置信度高；候选分层、生命周期拆并仅是映射线索，未核任何行为合同。
本页具名类型映射2；匿名闭包Unmapped2；方法状态详见[方法页](methods-002.md)和[映射](../../plans/m01-av/mapping-002.md)。
M01累计具名类型3、匿名闭包2、已知可执行定义26（旧8+新18）；含生成实体的模块分母仍Unknown。
F037/F038、F060/F061、F076/F077尚未枚举；F038仅读1–135/166，不据此计任何类型或方法。
规划粒度校正：上述未知转入[第二阶段D队列](../../plans/m01-av/queue-d.md)，各小批正式审查前补详细方法清单；不再以M01-P02-R1阻塞阶段一。当前下一唯一M02 core/uce，见[总队列](../../plans/m01-av/queue.md)。
x86/x64=NotRun；静态Reviewed=0；问题单0；未使用终端/脚本/构建/测试/发布/运行/子委派，未修改源码或整理artifacts。
