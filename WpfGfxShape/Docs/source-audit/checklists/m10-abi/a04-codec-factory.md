# A04 codec factory：有限盘点与审查证据

Owner `M10-S2-A04` · [队列](../../plans/m10-abi/queue-001.md#L15) · [物理清单](../../inventory/m10-abi/files-001.md#L18-L19) · [原账](checklist-001.md#a04-task) · [权威账](index.md#a04-local)。源码前缀：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A04a `api_codecfactory.cpp`，A04b `api_codecfactory.h`。

<a id="a04-first-location"></a>

## 首窗：仅定位

范围接 [A03-P40](a03-p40-shader-placement-reconciliation.md#a04-first-location-scope)；实际读取 A04b:1–52（EOF）、A04a:1–80。唯一闭合定义为 A04a:45–68 `BOOL CodecDll::EnsureLoaded()`，局部条件 `#ifdef COMMENTED_OUT_FOR_DEC_REVERSE_INTEGRATION`（A04a:22）；A04b:46 为私有静态配对声明，不重计。登记 `A04a:45`：`SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，两架构 `NotRun`。

A04a:70–80 的 `MILCreateImagingFactory` 体切断，仅回接；A04b:41–43 是其静态声明。A04b:24–50 同名守卫内含 `#pragma once`、A04b:27–29 函数指针 typedef、A04b:47–48 静态数据声明；A04a:30–31 是数据定义，非方法。A04a:15 的共享预编译头未展开；同名 `#ifdef` 只是文本条件，不证明配置启用或排除，也不证明任何生产绑定。K2 仅候选，未核候选源码。

本包 **+1 已定位／+0 Reviewed**，不勾方法或正式门。完整方法分母 `Unknown / MethodInventoryIncomplete`，`PendingExpansion`、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a04-tail-scope"></a>

登记范围：A04a:81–160（若不足至 EOF），仅定位；回接 :70–80，核对守卫闭合、其余定义和头源去重，不审方法或支持绑定。

<a id="a04-tail-location"></a>

## 尾窗：仅定位与本地键对账

实读 A04a:81–114（EOF），配合首窗 A04a:1–80、A04b:1–52。新增下列闭合键，均处于 A04a:22–112 的 `#ifdef COMMENTED_OUT_FOR_DEC_REVERSE_INTEGRATION`；状态 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，两架构 `NotRun`。

| 键 | 完整签名与定义范围 | 去重 |
|---|---|---|
| A04a:70 | `HRESULT WINAPI CodecDll::MILCreateImagingFactory(UINT SDKVersion, __deref_out IMILImagingFactory **ppIImagingFactory)`，70–81 | A04b:41–43 的静态声明不另计；:27–29 是函数指针类型 |
| A04a:83 | `STDMETHODIMP CMILFactory::GetImagingFactory(OUT IMILImagingFactory **ppIImagingFactory)`，83–110 | A04b 无其声明；类声明和 `STDMETHODIMP`／`MIL_THR` 的有效展开待证，不以宏拼写增加键 |

A04a:45、:70、:83 是两文件文本窗口内的三个显式定义键；A04b 无显式方法体。数据、声明和守卫不重复计；有效配置、外部包含与支持处置未完成，不把文本对账当作有效方法分母或审查。**+2 定位／+0 Reviewed**；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a04-codecdll-review-scope"></a>

唯一后继：A04 `CodecDll` 整类有限静态审查，限 A04a:22–81、A04b:24–50 两个已定位方法及其局部状态；按队列 K2 在候选映射限定路径作有边界核读。A04a:83 只作调用者回链，不结转。

<a id="a04-codecdll-reviewed"></a>

## CodecDll：装载及创建转发

核读 A04a:22–81、A04b:24–50，沿首窗／尾窗的两个独立签名，条件仍为 `COMMENTED_OUT_FOR_DEC_REVERSE_INTEGRATION`。

- `A04a:45` `BOOL CodecDll::EnsureLoaded()`（45–68）：从 `Uninitialized` 先写 `LoadFailed`，在 `FPUStateSandbox` 对象词法作用域内装载系统组件，再按名称取函数指针；句柄与函数指针均非空才置 `Loaded`。失败后本体没有重试或卸载；`Loaded` 状态直接返回真。无显式锁、原子量或线程/调用方串行保证；只能认定本体未提供同步，不能推定有效路径存在竞争或确定实际模块寿命。FPU guard 的实际恢复合同待支持证据。
- `A04a:70` `HRESULT WINAPI CodecDll::MILCreateImagingFactory(UINT SDKVersion, __deref_out IMILImagingFactory **ppIImagingFactory)`（70–81）：装载未就绪返回 `E_FAIL`，不在本体写输出；就绪按同签名 typedef 转发版本和输出地址、原样返回 HRESULT。本体无空指针校验、输出预清理或显式引用增减；下游对空值、失败输出、接口身份及所有权的承诺不能从 SAL 注解推定。`WINAPI` 是文本 ABI 线索，非双架构有效绑定证据。

候选有界核对：[K2](../../plans/m10-abi/mapping.md#L13) 的 `Abi/BitmapSourceExports.cs:9–42` 接收已有 source，从查询路径失败时进入 `Abi/BitmapFormatConverter.cs:31–46`；该现场通过 :8–9 的 `CoCreateInstance` 获取局部工厂并于 `finally` 释放，未转发原 SDKVersion 或返回 `IMILImagingFactory`。在候选 `Abi/` 查 `CodecDll|MILCreateImagingFactory|GetImagingFactory|WindowsCodecs|CoCreateInstance`，显示命中仅该转换器的 `CoCreateInstance`；只说明实际有界范围与已读分支，不能判缺实现。候选所见是资源转换边，不是条件装载、版本转发或缓存接口生命周期的一一映射。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，两架构 `NotRun`；**+0 定位／+2 有限静态 Reviewed**。调用者 A04a:83 不重计。

<a id="a04-ne01"></a>

**A04-NE01，owner M10-S2-A04，验收待证：** 有效宏配置与翻译单元、实际工厂入口及调用线程、Win32 函数指针 ABI、失败输出/引用及 DLL 生命周期未证。影响失败重试、输出责任与调用约定，不能判等价或缺实现。下一证据为原构建包含/宏链、调用者和释放链；候选沿实际入口确认是否确有同合同（有授权后才做冻结双架构验证）。不作静态验收处置决定。

<a id="a04-cmil-review-scope"></a>

登记范围：A04a:83 的 `CMILFactory::GetImagingFactory` 有限静态审查。限该体及 A05 中同名声明／缓存成员初始化、释放的直接支持回链；候选只核 K2 的邻近工厂获取与引用证据，A05 方法不计入 A04。

<a id="a04-cmil-reviewed"></a>

## GetImagingFactory：缓存、失败与返回引用

`A04a:83` `STDMETHODIMP CMILFactory::GetImagingFactory(OUT IMILImagingFactory **ppIImagingFactory)`，定义 :83–110，局部条件 `#ifdef COMMENTED_OUT_FOR_DEC_REVERSE_INTEGRATION`（:22–112）。空输出地址保留 `E_INVALIDARG`；非空且冷缓存时，以 `WINCODEC_SDK_VERSION_WPF` 和缓存成员地址调用[已审创建包装](#a04-codecdll-reviewed)。`shared/util/UtilLib/instrumentationapi.h:32–44` 的 `MIL_THR` 文本将结果赋给局部 `hr` 并传给 `MilCheckHR`；有效配置下的诊断效果未证。热缓存直接设 `S_OK`。仅在 `SUCCEEDED(hr)` 时写调用者输出并对返回接口 `AddRef`；失败分支不预清零输出，也不在本体回滚缓存。成功分支依赖缓存非空，方法体没有额外非空检查或同步；缓存所有权、失败时下游写入及外部串行约束不能由该体推出。

原支持回链：在原 `core/api` 搜索 `m_pIImagingFactory|GetImagingFactory`，命中仅 A04a；A05b `api_factory.h:26–136` 的类体未见同名声明或缓存成员。A05a `api_factory.cpp:106–129` 的构析证据指向 display set 和设备管理器，不证明 imaging factory 的初始化或释放，也不证明有效配置中不存在其它绑定。A05 只回链，不纳入本包定位或审查。

候选回链：K2 `Abi/BitmapSourceExports.cs:9–42` 的已有 bitmap source 包装路径在查询失败时调用 `Abi/BitmapFormatConverter.cs:31–46`；后者得到并在 `finally` 释放局部工厂，输出 bitmap，而非缓存 factory 接口的 `AddRef` 引用。该边仅作有界反证，不推定等价或缺实现。

本键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，两架构 `NotRun`。只结转 **+0 定位／+1 有限静态 Reviewed**。缓存声明、初始化、释放、实际调用与线程、成功非空／失败输出，以及 `STDMETHODIMP` 的有效 ABI 均归 [A04-NE01](#a04-ne01)；继续由有效配置与接口绑定追到构析和调用方，验证引用增减及输出责任。不作验收处置决定。

<a id="a04-finite-reconciliation"></a>

## A04 有限键双向对账

按物理路径、完整限定签名、局部条件比较 [首窗](#a04-first-location)／[尾窗](#a04-tail-location)的定位集合和已交付审查证据；以下用 fileId 和定义首行简记完整键。

| 定位键 | 独立有限审查证据 |
|---|---|
| `A04a:45` | [CodecDll](#a04-codecdll-reviewed) |
| `A04a:70` | [CodecDll](#a04-codecdll-reviewed) |
| `A04a:83` | [GetImagingFactory](#a04-cmil-reviewed) |

结转后两集合各 **3** 个互异键：重复 **0**、定位未审 **0**、已审无定位 **0**。A04b 的声明、typedef、共享宏与数据及跨组支持不重计。对账不增键，不证明有效生产配置、支持闭包或完整方法分母。A04 **3／2 → 3／3**，M10 **153／152 → 153／153**；仍 **51 组／70 文件**，完整方法分母 `Unknown / MethodInventoryIncomplete`。A04 保持 `PendingExpansion`，[A04-NE01](#a04-ne01)及所有正式父门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a05-first-location-scope"></a>

唯一后继（仅登记，未启动）：依[队列 A05](../../plans/m10-abi/queue-001.md#L16)与[物理清单](../../inventory/m10-abi/files-001.md#L20-L21)，[A05 factory 首窗](../../reviews/m01-av/index.md#m10-a05-first-location-next)仅盘点 `core/api/api_factory.h`（A05b）和 `core/api/api_factory.cpp`（A05a）各 :1–80（若不足至 EOF）。区分定义、声明、共享宏和切断体，K1/K2 仅作候选线索；本包的 A05 支持回链不构成 A05 盘点或审查，不迁移 A04 待证。
