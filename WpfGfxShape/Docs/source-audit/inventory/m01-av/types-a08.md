# M01 A08 类型、定义与支持边界

[组框](../../checklists/m01-av/checklist-001.md) · [方法1](methods-a08.md) · [方法2](methods-a08-002.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`。原fileId不变：F072=core/av/Wmp11ClientSite.cpp，F073=core/av/Wmp11ClientSite.h。两文件实际全文核读：cpp:1–214、h:1–89。revision/hash Unknown。

唯一具名定义类型 Wmp11ClientSite（h:30–87），基类 CMILCOMBase、IServiceProvider、IWMPRemoteMediaServices、IOleClientSite；CEvrFilterWrapper（h:28）仅前置声明，不造类型定义/方法。无本地自由函数、模板、嵌套/匿名类型或另写inline定义；不把编译器隐式特殊成员伪作显式方法。

显式cpp定义9项，声明h与cpp逐签名去重。h:47 DECLARE_COM_BASE产生3体；h:57/58/67–70 NOTIMPL_METHOD产生6体；h:37 DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(Wmp11ClientSite))产生6体。共24个本地已知可执行方法实例（9+15），全部已展开签名框；与A07是不同类实例，不能继承Reviewed。外部基类实现/共享宏定义仅引用其owner，不另计A08方法。

分支：h/cpp本地无#if；记default不代表所有配置相同。precomp.hpp:65定义NOTIMPL_METHOD，:95包含本h；common/shared/milcom.h:53–57定义三COM体；shared/util/UtilLib/MemUtils.h:229–235定义六分配体，placement new实际memset，placement delete实际WPFFree。宏内RIP/RRETURN及分配器调试/计量分支尚未在本组闭合。

配置核读 av.vcxproj:1–78：Debug/Release×arm64/Win32/x64，:44–46使用precomp.hpp及中间目录，:61列cpp；外部导入WpfCppProps与SDK实际取值Unknown，不能把列出配置称为运行通过。cpp:6–9包含PCH、Wmp11ClientSite.tmh及MtDefine；h:24 pragma once、:26 MtExtern、:86 UINT数据成员非新增方法。tmh生成实体/TRACEF、Mt实际展开及完整包含闭包Unknown，不能机械填零。

支持验收、实际配置/生成内容、候选双向映射/CandidateOnly尚未闭合，父组未勾；完整M01分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun；GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。仅静态文档，无运行或源码修改。
