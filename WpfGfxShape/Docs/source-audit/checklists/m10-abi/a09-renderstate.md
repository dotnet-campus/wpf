# A09 渲染状态有限证据账

Owner `M10-S2-A09` · [原队列](../../plans/m10-abi/queue-001.md#L20) · [物理清单](../../inventory/m10-abi/files-001.md#L29-L30) · [签名账](checklist-001.md#a09-task) · [权威账](index.md#a09-local)。源码前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A09a=`api_renderstate.cpp`，A09b=`api_renderstate.h`。

<a id="p01"></a>
## P01 源／头首窗：仅盘点

[领取](a08-mesh3d.md#p15-next) · [动态](../../reviews/m01-av/index.md#m10-a09-p01-next)。实读两文件各 :1–80。

| 键（范围） | 原签名 |
|---|---|
| A09a:23（23–26） | `CMILRenderState::CMILRenderState(__in_ecount_opt(1) CMILFactory *pFactory)` |
| A09a:28（28–30） | `CMILRenderState::~CMILRenderState()` |
| A09a:40（39–57） | `__checkReturn HRESULT CMILRenderState::Create(__in_ecount_opt(1) CMILFactory *pFactory, __deref_out_ecount(1) CMILRenderState ** const ppRenderState)` |
| A09a:59（59–76） | `HRESULT CMILRenderState::SetSourceRectangle(__in_ecount_opt(1) const MilPointAndSizeL *prc)` |
| A09b:59（59–77） | `CRenderState::CRenderState()`，类内定义，和 A09a:23 是不同类。 |

A09a:15/17 是预编译包含及 `MtDefine`；:78–80 仅弃用说明注释跨窗，未见下一声明/体。A09b:15 是 pragma；:17–21 位域结构、:27–57 状态类型与成员，:80 是 `MtExtern`，均不计方法。五行 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+5／+0，不迁移 A08 原待证。

<a id="p01-next"></a>
唯一后继 A09-P02：仅盘点 A09a:81–160、161–167（EOF）及 A09b:81–144（EOF），接注释、声明与共享宏线索；先闭合文本窗再拆审查片，不审其他文件。

<a id="p02"></a>
## P02 源／头尾窗：仅盘点

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a09-p02-next)。实读 A09a:81–167、A09b:81–144，均到 EOF。

| 键（定义范围） | 原签名与头入口 |
|---|---|
| A09a:84（84–103） | `HRESULT CMILRenderState::SetLocalTransform(__in_ecount(1) const D3DMATRIX *pMatrix)`；头 :112，形参名不同；源 :82–83/105 是告警 pragma，不另计。 |
| A09a:108（108–121） | `HRESULT CMILRenderState::SetInterpolationMode(MilBitmapInterpolationMode::Enum interpolationMode)`；头 :125。 |
| A09a:123（123–136） | `HRESULT CMILRenderState::SetAntiAliasMode(MilAntiAliasMode::Enum antiAliasMode)`；头 :130。 |
| A09a:140（139–143） | `__out_ecount(1) CRenderState *CMILRenderState::GetRenderStateInternal()`；头 :137。 |
| A09a:149（149–163） | `HRESULT CMILRenderState::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`；头 :109 为宏声明入口线索。 |

A09b:86–88 是外层类和两基类；:92–99、117 分别与首窗创建、构析和矩形定义配对，不另计；:104/109 是计量堆和 COM 支持线索；:122/135 只是 moved-to-testdll 注释，不追、不计；:140 是内嵌状态。源 :161–167 仅闭合 :149，无新增键。+5／+0，至 EOF 合计源九、头一；均 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，有效宏、生产配置和映射未核，不替代正式完整性门。

<a id="p02-next"></a>
唯一后继 A09-P03：仅内部状态 `A09b:59 CRenderState::CRenderState()` 的默认值／表示，配 A09b:17–78，并按 K1/K3 有界查候选；外层 CMILRenderState 构析不并入。

<a id="p03"></a>
## P03 内部状态默认值

[领取](#p02-next) · [原签名](#p01)。实读 A09b:17–78。`A09b:59 CRenderState::CRenderState()` 用 `LocalTransform(true)` 构造带坐标域的矩阵；显式清源矩形有效位但未给 `SourceRect` 写值，初始状态不得把矩形数据当作已有效。关闭预滤波而预置 `REAL_SQRT_2` 门限；组合 `SourceOver`、插值 `Linear`、抗锯齿 `EightByEight`、文本渲染和提示均 `Auto`。没有 HRESULT、输出引用转移、锁或显式失败分支。矩阵布尔实参与位域不据猜测断言生产布局。

<a id="a09-ne01"></a>
**A09-NE01**：在 `WpfGfxShape/Code/WpfGfxShape/Abi` 检索 `CRenderState|CMILRenderState|SourceRectValid|PrefilterThreshold|EightByEight|TextHintingMode`，实际命中 `BitmapRenderTargetExports.Drawing.cs` 的预滤波字段/消费；读 :212–219，候选按绘图上下文给抗锯齿、组合、插值及预滤波，门限缺省合并为零，不能视为原构造入口或据此判默认行为不等价。留 A09 待证：候选上游默认值、字段布局、矩阵表示、文本状态和预滤波边界；下一步从候选上下文初始化及消费者追同一输入下的有效状态。+0／+1。

<a id="p03-next"></a>
唯一后继 A09-P04：仅外层构析与创建 `A09a:23/28/40`，配头 :86–109，内部状态默认回链 P03；按 K1/K3 有界核候选创建与寿命。

<a id="p04"></a>
## P04 外层构析与创建

[领取](#p03-next) · [原签名](#p01)。实读 A09a:20–57、A09b:86–109；内嵌状态默认见 [P03](#p03)。

| 键 | 有限静态合同 |
|---|---|
| A09a:23 | 将可选 factory 转交 `CMILObject`；构造体空，另外的基类和成员按 C++ 默认初始化。 |
| A09a:28 | 头声明为虚析构，体为空，不等于没有基类或成员析构。 |
| A09a:40 | 创建后先经 `IFCOOM`，再赋出参并 `AddRef`；没有预清出参或显式空指针检查。失败宏和基类引用机制未在此片展开；无显式锁。 |

<a id="a09-ne02"></a>
**A09-NE02**：Abi 根查 `CreateRenderState|CMILRenderState|CRenderState|RenderStateHandle` 无命中；K1 `BitmapRenderTargetExports.cs:62–91` 命中工厂本身和位图目标创建，不是独立渲染状态对象；K3 仅为布局线索，不能填补对象入口。留 A09 待证：对象绑定、分配失败时出参、引用和 factory 生存期；下一步从真实调用边追实例绑定、失败和释放，不将无词命中视为缺实现。+0／+3。

<a id="p04-next"></a>
唯一后继 A09-P05：仅 `A09a:59/84/108/123` 四个状态设置入口，配头声明及 K1/K3 候选状态消费；内部取值与接口查询留后片。

<a id="p05"></a>
## P05 四个状态设置

[领取](#p04-next) · [首窗签名](#p01)／[尾窗签名](#p02)。实读 A09a:59–136、A09b:110–133；四体无显式锁及引用交接。

| 键 | 有限静态合同 |
|---|---|
| A09a:59 | null 只清有效位，不清矩形字节；非空按值复制后置有效。两支都更新唯一计数，返回 `S_OK`，不核矩形范围。 |
| A09a:84 | null 经 `MIL_THR(E_INVALIDARG)`，按 `SUCCEEDED(hr)` 门控矩阵赋值和计数更新；无显式相等、有限值或矩阵范围检查。 |
| A09a:108 | 插值不同才赋值并更新计数，重复值不动；无显式枚举验证，`S_OK`。 |
| A09a:123 | 抗锯齿模式不同才赋值并更新计数，重复值不动；无显式枚举验证，`S_OK`。 |

<a id="a09-ne03"></a>
**A09-NE03**：Abi 根查四方法名及 `UpdateUniqueCount` 无命中；K1 `BitmapRenderTargetExports.Drawing.cs:212–238` 按绘图上下文投影抗锯齿／插值状态，另按 `WorldToDevice` 捕获形状边界，未显示原对象 setter 或唯一计数；K3 的画刷布局不能证明状态实例一致。待证：配置进入绘制的绑定、矩形失效、矩阵拒绝及重复设值时缓存行为；后续追绘图上下文初始化和缓存消费者，不判等价或缺实现。+0／+4。

<a id="p05-next"></a>
唯一后继 A09-P06：仅 `A09a:140/149` 内嵌状态借用与接口查询，配 A09b:109/137–140；共享宏和生产配置另片。

<a id="p06"></a>
## P06 内部取值与接口查询

[领取](#p05-next) · [签名](#p02)。实读 A09a:139–163、A09b:109/137–140。`:140` 返回内嵌 `m_RenderState` 的可写地址，不复制、不 `AddRef`，地址寿命随外层对象；`:149` 对空输出返回 `E_INVALIDARG`，非空原样转交基类并返回其 HRESULT，本体不预清输出、不匹配 IID、不显式加引用或加锁。原 WpfGfx 根查 `GetRenderStateInternal\(` 仅见声明和定义；这不是所有调用形态的排除证明。

<a id="a09-ne04"></a>
**A09-NE04**：Abi 根查 `GetRenderStateInternal|NativeRenderState|HrFindInterface`，命中 K1 `BitmapRenderTargetExports.Drawing.cs:14–37/94–112`，绘图从外部上下文取指针、判空后按值读取顺序布局快照，不是返回内嵌地址；`BitmapRenderTargetExports.cs:128–149` 的 Query 对工厂/位图目标清输出、识别 IID 并增加引用，不是此类入口。留 A09 待证：上下文指针生产和寿命、结构偏移、真正的 IID/输出及引用合同；后续追上下文生产者和原基类委派。+0／+2。

<a id="p06-next"></a>
唯一后继 A09-P07：只读 A09 共享 COM／计量堆／失败和唯一计数支持，区分宏入口与方法，生产配置不从文本猜定。

<a id="p07"></a>
## P07 共享支持

[领取](#p06-next)。仅闭合直接文本边，不扩大共享实现 owner 或将宏线索计入显式 A09 方法数。

| 原入口 | 所读支持与静态处置 |
|---|---|
| A09b:109 | `core/api/api_base.h:23–49` → `common/shared/milcom.h:23–57`：三个 COM 内联转发体另列宏线索；`HrFindInterface` 声明与 A09a:149 配对。`milcom.cpp:20–103` 显示引用从零开始、原子增减、归零销毁；QI 单独处理 IUnknown，成功加引用、失败清有效输出，与直接调用 `HrFindInterface` 不同。 |
| A09a:23/28/149 | `core/api/api_base.cpp:22–52` 保存 factory 指针、构析进入／退出 DLL 使用计量，本层未对 factory 加减引用；非空输出的基类查找为 `E_NOINTERFACE`，不写输出。 |
| A09b:104 | `shared/util/UtilLib/MemUtils.h:221–227/242–245`：计量堆宏给出 6 个分配／释放重载体，普通及数组分别调 WPFAlloc／WPFFree，placement new 回传原址；列为宏线索，不当成六个已结算显式方法。 |
| A09a:49/94 与 setter | `instrumentationapi.h:32–44/242–243/479–488/897`：所见定义使空分配转 `E_OUTOFMEMORY` 并跳 Cleanup，`MIL_THR` 赋 hr，`RRETURN` 包装返回；`milcom.h:65–95` 的共享计数从 1 开始、递增跳过 0，函数体无原子操作。 |

<a id="a09-ne05"></a>
**A09-NE05**：留 A09 待证：3 个 COM 转发和 6 个分配／释放宏体的有效配置、归属去重、生成后 ABI；调试检查、计量堆及调用侧同步合同尚未验收。下一步静态核 API 项目、PCH 及架构宏有效绑定，区分共享基类与按类展开，再核 x86/x64 布局。+0／+0；不转移 NE01–04。

<a id="p07-next"></a>
唯一后继 A09-P08：仅 A09a/A09b 物理键、10 个显式签名、P03–P06 审查链接、共享支持及待证的双向对账；正式门另保留。

<a id="p08"></a>
## P08 有限双向对账

[领取](#p07-next)。按原队列 :20、物理清单 :29–30 和签名账 A09 区互核：A09a/A09b 均为域 A、owner A09，各恰一行；P01/P02 中首尾窗均已读到 EOF，源 9 键、头内联 1 键。头声明不重复计源定义。

| 审查回链 | 去重显式键 |
|---|---|
| [P03](#p03) | A09b:59 |
| [P04](#p04) | A09a:23/28/40 |
| [P05](#p05) | A09a:59/84/108/123 |
| [P06](#p06) | A09a:140/149 |

从盘点到签名／审查及反向差集均为 0，重复键和缺审查回链也均为 0；A09 **10／10**、M10 **263／263**（定位／有限静态 Reviewed），本包 +0／+0。[P07](#p07) 九个宏体线索不入显式数；[NE01](#a09-ne01)、[NE02](#a09-ne02)、[NE03](#a09-ne03)、[NE04](#a09-ne04)、[NE05](#a09-ne05) 均留 A09。此对账不是正式覆盖或验收：A09 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="p08-next"></a>
唯一后继 A10-P01：按[原队列 A10](../../plans/m10-abi/queue-001.md#L21)与[物理键](../../inventory/m10-abi/files-001.md#L31-L32)，仅盘点 `api_shader.cpp` 与 `api_shader.h` 各 :1–80（遇 EOF 即止），不进入方法静态审查。
