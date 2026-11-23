# M01 F06 internal.h 类型与配置完整文本分类

[声明精确签名唯一库存](methods-f06.md) · [独立支持review](../../reviews/m01-av/M01-F06-support.md) · [分类框](../../checklists/m01-av/methods-f06.md)

唯一物理owner M01-F033，src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/internal.h1–111 EOF已全文实际读取；仅本文件文本范围完整，不称模块类型分母完整。

| 类型/实体 | 行 | 分类 |
|---|---|---|
| CD3DDeviceLevel1 | 24 | class前向声明，非本地类型定义；外部设备owner待证，不归F06 |
| CMilSlaveVideo | 25 | class前向声明，非本地类型定义；跨模块消费者owner待证，不归F06 |
| IMediaDeviceConsumer | 27–33 | interface定义，1项PURE；无本地函数体 |
| IAVSurfaceRenderer : IUnknown | 35–70 | DECLARE_INTERFACE_接口，6项纯虚，其中2项显式=0；无本地函数体 |
| IMILSurfaceRendererProvider : IUnknown | 72–88 | DECLARE_INTERFACE_接口，3项PURE；无本地函数体 |
| AvDll四自由函数 | 90–110 | 仅声明，精确签名与定义去重见methods-f06 |

共3个本地接口定义、2个前向声明；无本地enum/typedef/数据常量/类内函数体/inline定义/模板体/宏定义。接口不是可执行方法；隐式/继承IUnknown实体不按本地文本臆造计数。

## 宏与配置边界

22为#pragma once；本文件没有#if分支。interface、DECLARE_INTERFACE_、STDMETHOD/STDMETHOD_、THIS_、PURE、IN/OUT、__in/__deref_out等由包含环境/SDK提供，本轮未展开定义，不求值调用约定或C/C++宏模式。原始宏声明均以分号结束，类型大括号不当函数体；PURE与=0保留分类。未发现本地inline生成体，不将SDK可能实体当作已穷尽0。实际SDK/PCH、架构、ABI和生成实体配置闭包Unknown。

## 唯一owner与候选

AvDllInitialize/Shutdown实际重读milav.cpp21–69，定义唯一归A05/F042 M001/M002，沿[既有库存](methods-a05.md)引用、不重审不重计。接口派生实现引用A09、A10、C03、C06、F11已有组，见methods-f06的owner表述；实现继承搜索仅作定位，非全实现闭包或新行为审查。AvDllCanUnloadNow/GetClassObject限定WpfGfx文本搜索仅见声明，定义owner Unknown / NeedsEvidence，不能判缺实现。
queue-f的Core/Av/VideoComposition.cs、IndependentMediaIdentity.cs仅为粗入口，本轮未读取候选正文或完成接口逐项映射；CandidateOnly / NeedsEvidence，Confirmed0。

新增可执行known0、定义Reviewed0；完整方法/类型分母Unknown / MethodInventoryIncomplete。支持/配置/映射及F06/M01/全部13模块第二阶段父验收Unknown未勾。x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权；不修复、不推等价、不等价或缺实现。
