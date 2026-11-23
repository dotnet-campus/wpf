# M01 A09 类型与去重边界

[显式方法](methods-a09.md) · [宏方法](methods-a09-002.md) · [签名框](../../checklists/m01-av/methods-a09.md)

S=src/Microsoft.DotNet.Wpf/src/WpfGfx/。真实owner：F015=core/av/DummyPlayer.cpp，F016=core/av/DummyPlayer.h；本轮完整读取cpp:1–306、h:1–137（截断尾另读125–137）。revision/hash Unknown。

唯一具名定义类型 DummySurfaceRenderer（h:28–135），继承IAVSurfaceRenderer、CMILCOMBase。没有本地自由函数、模板、嵌套/匿名类型或另写inline体；MediaInstance、CDummySource为外部类型，不增本组类型定义。cpp的13定义与h对应声明逐签名去重；h:102–104拷贝构造、106–109赋值仅private声明，无本地定义，不伪造可执行方法或Reviewed。编译器隐式成员不计。

h:42 DECLARE_COM_BASE产生3实例（common/shared/milcom.h:53–57）；h:33 DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(DummySurfaceRenderer))产生6实例（shared/util/UtilLib/MemUtils.h:221–227），不是CLEAR宏：placement new返回pv且不清零，placement delete实际WPFFree。无NOTIMPL_METHOD实例。已知本地可执行方法22=13显式+9宏，初始全部未审，不能继承A08宏Reviewed。

cpp/h本地无#if，键default不代表实际配置闭合。av.vcxproj已读1–92：Debug/Release×arm64/Win32/x64，30–31静态库非CLR，44–46 PCH/include，75编译DummyPlayer.cpp，90–91导入targets；precomp.hpp:85包含本h。cpp:24–27 PCH、DummyPlayer.tmh、MtDefine及h:26 MtExtern/24 pragma once为支持项，不机械计零方法。tmh生成内容、TRACE/Mt/分配器调试分支、外部props/targets/SDK实际值及完整包含配置闭包Unknown，支持门未勾。

候选方法不计原分母；22仅本地展开数，不是全M01方法分母。展开后累计known292（原270+22），完整M01分母Unknown / MethodInventoryIncomplete。父支持/配置/候选双向闭包/CandidateOnly/验收Unknown不勾；x86/x64/托管NotRun，GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。本轮串行静态文档，不委派、不运行、不修改源码/expected、不整理artifacts。
