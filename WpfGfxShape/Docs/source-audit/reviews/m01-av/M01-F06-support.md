# M01 F06 internal.h 独立支持review

## 实际读取与完整可执行范围

串行实际全文读取src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/internal.h1–111 EOF，唯一owner M01-F033。3接口、2前向声明、10纯虚及4自由函数声明已完整落盘[types](../../inventory/m01-av/types-f06.md)及[14精确签名库存](../../inventory/m01-av/methods-f06.md)，两份均写后立即全文回读。本文件显式函数体0、inline定义0、本地宏定义0，没有可另领行为review的真实体；这不推广为所有SDK/继承/配置实体0。

## 接口、宏与配置合同

27–33 IMediaDeviceConsumer含1项STDMETHOD_ PURE；35–70 IAVSurfaceRenderer : IUnknown含4项PURE及2项显式=0；72–88 IMILSurfaceRendererProvider : IUnknown含3项PURE。类型块不是函数体，纯虚不计可执行known或Reviewed；继承IUnknown不复制其实现。22仅#pragma once，无本地#if/inline/模板体。宏及注解来源SDK/PCH，未实际求值C/C++模式、调用约定、架构、生成实体或ABI；配置闭包Unknown。

## 定义owner去重与Unknown

实际读取milav.cpp21–69，AvDllInitialize90–93声明对应A05/F042 cpp33–48/M001；AvDllShutdown95–98声明对应cpp59–67/M002。[A05既有库存](../../inventory/m01-av/methods-a05.md)已登记Reviewed，不生成F033定义、不重复计数。接口实现有限继承检索定位DummySurfaceRenderer、CFakePP、EvrPresenter::AVSurfaceRenderer、CWmpPlayer、MediaDeviceConsumer；沿A09/A10/C03/C06/F11既有定义owner引用，不转移到接口头，不当全派生实现集合或逐方法行为证明。
AvDllCanUnloadNow100–103、AvDllGetClassObject105–110限定WpfGfx文本检索仅命中本头声明。定义owner Unknown / NeedsEvidence；未覆盖生成/外部链接/全部配置，不能判缺实现、删死声明或拟修复。

## 候选粗入口与结论

实际读queue-f全文，Core/Av/VideoComposition.cs、IndependentMediaIdentity.cs仅候选粗入口；本轮没有读取其正文或逐接口映射，14项支持合同全部CandidateOnly / NeedsEvidence，Confirmed0。未知不等于NotImplemented，也不推等价或不等价。

F06有限文本分类完成，非支持/配置/映射验收。新增可执行known0、定义Reviewed0；M01保持Reviewed1026/known1026，完整分母Unknown / MethodInventoryIncomplete。真实分类框仅登记已读、分类和去重，不勾父门。

- [ ] SDK/PCH/宏模式/ABI/生成及实际编译链接配置闭包：Unknown。
- [ ] 全部接口实现、两未定位自由函数定义及消费者闭包：NeedsEvidence。
- [ ] 候选逐项双向映射和F06/M01/全部13模块第二阶段父验收：Unknown / NeedsEvidence。

原/候选revision/hash/dirty=Unknown；x86/x64/托管NotRun。无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复。下一真实remaining范围为F07 / M01-F003 av.h，仅保留范围，不领取行为审查；F08/F048–049及F13 Opaque门继续待证。
