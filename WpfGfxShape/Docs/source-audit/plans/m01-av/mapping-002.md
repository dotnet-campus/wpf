# M01 候选定位 002：eventproxy（阶段一）

## 范围与已读证据

本页仅F019/F020完整逻辑组；revision/dirty/hash=Unknown，未冻结二进制或运行环境。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。
- S+core/av/eventproxy.h:1–107、cpp:1–267分段完整读取，没有把4000字符截断当EOF。
- C+Core/Av/EventProxy.cs:1–176、Abi/EventProxyExports.cs:1–118完整读取。
- C+Core/Av/MediaInstance.cs:1–36完整读取；MediaEventProxy.cs仅1–97（97行只见finally起始），非全文。
- S+shared/util/UtilLib/MemUtils.h已读170–252（252行截断），本页只引用完整可见221–227宏。
- S+shared/inc/AvalonDebugP.h:205–243已读，只引用214–235计量声明/定义分支，不声称读完外部文件。
- 候选根正则搜索`EventProxy\.Create|AttachNativeIdentity|proxy\.Shutdown`命中ABI、EventProxy、IndependentMediaIdentity、MediaEventProxy、MediaInstance；搜索命中不等于调用链全文完成。

## 映射事实（不是行为审查）

| 原methodId | 实际候选切片 | 定位依据与状态 |
|---|---|---|
| F019-M001 | EventProxy.cs:5–11 descriptor字段 | 原显式零初始化构造，对应候选struct默认值只属线索；NeedsEvidence |
| F019-M002 | EventProxy.cs:16–29字段与private构造 | 实际构造位置已读；CandidateMapped，不推定追踪计数对应 |
| F019-M003 | EventProxy.cs:101–135 Release零引用分支 | descriptor回调/释放落点，非独立析构；NeedsEvidence |
| F019-M004 | EventProxy.cs:31–51 Create；EventProxyExports.cs:38–72 Create | ABI入口51调用工厂、56关联身份；CandidateMapped |
| F019-M005 | EventProxyExports.cs:111–117 → EventProxy.cs:145–167 | 114行转发byte*/length到回调路径；CandidateMapped |
| F019-M006 | MediaInstance.cs:33 → MediaEventProxy.cs:73–80 → EventProxy.cs:169–175 | 已读Shutdown实际转接；CandidateMapped |
| F019-M007/M008 | EventProxyExports.cs:96–108 → EventProxy.cs:89–135 | ABI计数方法实际转发；各CandidateMapped，合计2 |
| F019-M009 | EventProxyExports.cs:78–93 | IID判断、对象身份及AddRef位置已读；CandidateMapped |
| F019-M010 | EventProxy.cs:31–51工厂内部初始化 | 无独立Init映射；初始化拆并/失败路径待证；NeedsEvidence |
| F019-M011/M012 | Unmapped | SEH过滤lambda与Dispose包装未定位独立候选；不推缺实现 |
| F020-M001–M006 | Unmapped | 原分配宏inline运算符未定位对应；不能用GC自动填表 |

所有ID前缀均M01-，完整签名/正交状态见[methods-002](../../inventory/m01-av/methods-002.md)。
方法映射7，NeedsEvidence3，Unmapped8，NotImplemented0；全部NotReviewed/NoneRecorded/双架构NotRun。
类型具名2均CandidateMapped；匿名闭包2均Unmapped，与方法分母分开。

## 候选实际连接与新增边界

ABI CreateVtable:27–35将QI/AddRef/Release/RaiseEvent四入口写表；Create:51建立EventProxy，56 AttachNativeIdentity。
GetTarget:74–75从NativeObject.Root取托管owner，四入口转接不作为四个额外原方法重复计数。
MediaInstance.Create:19–26 → MediaEventProxy.Create:28–40 → proxy.AddRef与StateThread.Acquire，是已读候选连接线索。
MediaEventProxy.RaiseEvent:42–44 → Enqueue:46–71 → EventItem创建与_thread.AddItem；完整EventItem/StateThread尚未读，不延伸为完整映射。
IndependentMediaIdentity.cs搜索命中59 CreateCom与166 MediaEventProxy.Create，仅行命中，未全文核读；留A子域/续接D补证。
CandidateOnly适配线索：NativeObject/VtableOwner、CreateVtable/GetTarget、AttachNativeIdentity、CreateCom、ReleaseCom、RaiseCom及span包装重载。
这些不增加原方法分母；候选新增完整清单Unknown，未声明覆盖候选全根。

## 宏与未知

DECLARE_METERHEAP_ALLOC实际展开6个inline运算符，均按F020:64实例登记，不把宏名本身计第7方法。
STDMETHOD/STDMethod_此处仅作声明，使用cpp具名定义去重；精确预处理配置、调用约定/ABI仍NeedsEvidence。
MtExtern/MtDefine已读分支是变量或空；WPP_INIT_TRACING、LogAVDataX、eventproxy.tmh生成实体/条件分支仍Unknown。
后续证据须补av.targets/frewpp.ini/avtrace.h及外部宏owner引用，不能因禁止运行而宣称生成实体0。

## 未决、影响、下一步及未运行

定位置信度高；构造/Init拆并、析构/SEH、分配与ABI等价没有结论。CandidateMapped绝非Equivalent。
阶段一只定位；阶段二另核线程、重入、引用、释放、失败和SEH合同，当前不确证Issue、不修复。
M01-P02本次仅eventproxy收口；mediaeventproxy头仅读1–135/166，cpp未读，StateThread/WmpEventHandler未读。
上述未完成定位转入[第二阶段D队列](queue-d.md)，正式小批审查前补详细清单；旧M01-P02-R1不再阻塞阶段一。当前下一唯一M02 core/uce，见[queue](queue.md)。
所有批次[002](batches-002.md) GateClosed；十三模块计划与M13全根对账前第二阶段关闭。
未运行：终端/脚本/构建/测试/发布/程序/子委派全部无；未改生产/测试源码，未整理artifacts。
