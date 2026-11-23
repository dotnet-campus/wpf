# M01 类型分页003：D03 StateThread

[方法清单](methods-003.md) · [方法复选框](../../checklists/m01-av/methods-d03.md) · [原D03](../../plans/m01-av/queue-d.md)

owner=M01；revision/dirty/hash=Unknown。创建前已列目录确认本页及methods-003不存在；不覆盖旧编号。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。
F060=S+core/av/StateThread.cpp:1–939；F061=S+core/av/StateThread.h:1–229，均分段核读至EOF。

| typeId | 原类型/定义位置 | 候选实际符号/位置（C+） | 边界 |
|---|---|---|---|
| M01-T-F061-CStateThreadItem | class CStateThreadItem : IUnknown, ListNodeT<CStateThreadItem>；h:29–86 | Core/Av/StateThread.cs:9–12 IAvEventWorkItem : IDisposable；MediaEventProxy.cs:110–147 EventItem | NeedsEvidence；接口/唯一所有权不能直接等同可重排队基类 |
| M01-T-F061-CStateThread | class CStateThread : IUnknown；h:88–228 | Core/Av/StateThread.cs:15–171 StateThread | 部分候选映射；候选明确仅事件线程分支 |

## 定义、声明、宏及配置闭包

- cpp显式成员定义24（Item 5、StateThread 19）；声明/定义合并到F060-M001–M024。
- h无手写可执行inline、自由函数、局部lambda、嵌套/匿名类型或具名模板定义。此为两文件显式源码结论，不代表包含树无可执行实体。
- h:34、116两处DECLARE_METERHEAP_CLEAR，各产生6个inline运算符，F061-M001–M012。定义来自S+shared/util/UtilLib/MemUtils.h:229–235，已核读175–255；owner=M11定义只引用，实例归本组调用点。
- 普通new/new[]调用WPFAllocClear(ProcessHeap,Mt(类型),cb)；delete/delete[]调用WPFFree；placement new调用memset(pv,0,cb)，placement delete也调用WPFFree，均不是空体。__allocator/__bcount等注解精确配置仍待证。
- h:65–69纯虚Run及h:76–83、194–201私有copy/assignment共5个仅声明项，D001–D005单列，不冒充定义、不填Reviewed。
- IUnknown继承的Item引用计数/查询接口未在本组实现；派生类owner待定位，不复制继承方法。ListNodeT/List、CGuard/CUnGuard仅引用共享模板，不在D03重复生成实例分母。
- h:220–221两个typedef；h:208–227字段/静态数据，cpp:28–32四个静态数据定义，不计方法。
- h:24–25 MtExtern、cpp:25–26 MtDefine：已读S+shared/inc/AvalonDebugP.h:210–238，所读计量分支数据声明/初始化或空展开，非新的显式函数体；PERFMETERTAG初始化依赖归支持项。
- cpp:22 precomp.hpp、23 StateThread.tmh；TRACEFID/EXPECT_SUCCESSID/LogAVDataX、IFC/RRETURN/RIP/Assert及STDMETHOD配置依赖保留。原两文件无显式#if；default仅指所读源码，不保证DBG/PERFMETER/WPP/SDK/x86/x64闭包。
- 配置/生成方法数量Unknown，不能按零处置；关联F004 av.targets、F005 av.vcxproj、F028 frewpp.ini、F048/F049 precomp及M11/M12，未越组审查。

## 候选新增与未决

候选StateThread.cs已全文读1–171；其接口Run为声明，ThreadId有get/private set访问器；Acquire、AddItem、Release、FinalShutdown、构造、ThreadMain为显式体，无局部lambda。与原方法拆并见方法页，不新增原分母。字段初始化的托管锁/队列/事件构造不是同名原方法。
IAvEventWorkItem.Dispose合同及MediaEventProxy.EventItem为候选适配边界；仅读取后者85–155作构造映射反证，不宣称完成D04审查。候选新增完整闭包Unknown。
本组已知定义36，另仅声明5；源码方法及签名展开已落地，但支持/配置/包含者与仅声明归属未闭合，完整分母Unknown。
模块known定义62（原26+36），不是M01完整分母；进度只看[review索引](../../reviews/m01-av/index.md)。全执行NotRun；Stage3=GlobalLocked。
