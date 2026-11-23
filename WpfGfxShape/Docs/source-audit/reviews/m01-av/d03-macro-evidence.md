# D03 十二宏算符共享真实定义证据

本任务唯一执行者串行；M025–M036是显示顺序别名，唯一键仍为M01-F061-M001–M012，不重复计数。四批各3实体，各实体独立review小页、完整签名框/结论/source+candidate。M024已先交付B048。

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。

## 实读与六项分配

S+core/av/StateThread.h:20–120实读：34在CStateThreadItem public调用DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CStateThreadItem))；116在CStateThread public调用DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CStateThread))。每类真实6项：标量new、数组new[]、标量delete、数组delete[]、placement new、placement delete。不是额外数组placement重载，不是禁复制声明，也不虚构DEFINE配对。

S+shared/util/UtilLib/MemUtils.h:20–78、195–245实读：229–235为CLEAR真实宏；230/231用WPFAllocClear，232/233用WPFFree，234返回memset(pv,0,cb)，235忽略第二形参但调用WPFFree(pheap,pv)。244 ProcessHeap=reinterpret_cast<WPF::Heap*>(WPF::g_pProcessHeap)。new/new[]保留__allocator与__bcount(cb)，placement返回/缓冲形参保留__bcount(cb)，所有算符inline/__cdecl；限定签名在各实体页独列。

WPFAllocClear有ZeroInit annotation并转WPF::AllocClear；WPFFree转WPF::Free，不是空实现。MemUtils.inl:1–110实读：PERFMETER分支AllocClear:30–33向Heap::AllocClear传mt/cbSize，非PERFMETER:80–84只传cbSize；Free:41–45及92–96均转Heap::Free(pv)。未继续进入Heap实现，不据包装确定零尺寸、空指针free、OOM返回/抛出、底层计量故障或线程安全。

## 关键边界

new/new[]本体只分配清零存储，不运行构造；new[]的cb是调用者传入总字节数，不擅断数组cookie/元素数。delete/delete[]本体释放存储，不是析构体，不擅断空指针安全；与引用计数、Dispose是不同层。

placement new明确memset外来缓冲区cb字节并返回pv，不分配、也绝非标准“不改存储”placement语义。缓冲可写容量、对齐、null/0输入契约由调用边/库配置另证，不虚构安全检查。匹配placement delete明确WPFFree(ProcessHeap,pv)，不是no-op；第二参数未使用，也不表示保存/恢复缓冲。它涉及匹配placement构造失败时的存储回收选择；是否真实调用、异常/new编译选项及缓冲来源须证，不能将潜在错误释放直接确认为本移植缺陷。

## candidate实读与状态

C+Core/Av/StateThread.cs:1–171实读：9–12为IDisposable接口，21–29托管事件/线程字段及构造，44创建StateThread；88–107、161–168释放线程关联资源。C+Core/Av/MediaEventProxy.cs:100–155实读：110 EventItem托管类、135–146 Dispose释放proxy/计数，非类存储的WPFFree。候选接口没有这些原生运算符；托管默认清零不自动承接ProcessHeap/Mt、数组布局/ABI或placement的外来存储合同。候选切片未建立逐项映射，十二项mapping=Unmapped，而非NotImplemented；finding=NeedsEvidence，review=Reviewed仅表示有限静态记录完成，不声明等价。

缺证影响：分配域、计量、清零范围、失败传播/构造失败回收和外部缓冲所有权兼容。下一证据为真实数组/placement使用边、候选分配域与适用配置；本任务不沿这些边扩源，不新增Confirmed问题。沿用I003作为D03验收关联，I003仍NeedsEvidence，问题总数不增加。

## 支持闭包另账

PERFMETER/DBG/Mt、SAL/SDK/__cdecl/size_t、异常/new选项、WPP/tmh及包含者/生成数量Unknown；只记录到D03-S001/S002/S004未勾，不由读到宏包装关闭配置门。D001–D005仅声明5项已由[后续声明支持小批](d03-declaration-support.md)独立处置并勾，不计方法Reviewed；派生/配置完整闭包仍待证，D03-S001–S005未勾，父门未完成、完整方法分母Unknown。known62仅局部分母。x86/x64/托管NotRun，revision/dirty/hash Unknown；Stage3=GlobalLocked。不委派，不用终端/脚本/运行/构建/测试，不改源码。
