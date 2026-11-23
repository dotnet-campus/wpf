# M01 A10：CWmpPlayer 类型与去重

范围：F078=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/WmpPlayer.cpp`（1–967全文分段读取）；F079=同目录`WmpPlayer.h`（1–175全文分段读取）。revision/hash Unknown。

类型：`class CWmpPlayer : public IMILMedia, public IMILSurfaceRendererProvider, public CMILCOMBase`，h:30–175。`class UpdateState;`只是前置声明，不在本组重复计类型实现。SharedState值成员及UpdateState/CWmpStateEngine/MediaInstance指针为依赖，不把依赖方法计入本组。

本地完整显式定义29（构造1、析构1、静态工厂1、其余26），h声明与cpp定义逐名称/参数配对，只计F078一次。h没有手写inline体，没有本地仅声明而未配对的显式成员；不虚构复制/赋值声明。编译器隐式特殊成员不造手写方法键。

h:35 DECLARE_METERHEAP_CLEAR实例6体，来自shared/util/UtilLib/MemUtils.h:229–235；h:46 DECLARE_COM_BASE实例3体，来自common/shared/milcom.h:53–57。实例归F079，宏定义owner不重计。CLEAR不是ALLOC，placement new清零，placement delete仍释放第一参数。枚举不等于已审。

[显式1/2](methods-a10.md) · [显式2/2](methods-a10-002.md) · [宏实例](methods-a10-003.md) · [完整签名框/支持](../../checklists/m01-av/methods-a10.md)

已知新增38，known292→330，仅局部known，不替代全M01分母Unknown。初始38均NotReviewed；后续状态只依方法页和review索引。

配置分类：两个文件无显式#if方法分支，当前手写default集合已枚举；WmpPlayer.tmh/WPP、precomp包含、SDK STDMETHOD/调用约定及构建配置展开闭包Unknown，不能称全配置InventoryComplete。MtExtern/MtDefine为计量支持，不造方法；TRACE/IFC/RRETURN等调用宏不是本地独立方法。CandidateOnly及完整双向映射Unknown。

所有父/支持门不勾；x86/x64/托管NotRun。全部13模块第二阶段完成且另获修复授权前GlobalStage3Locked。不修改源码、expected或artifacts。
