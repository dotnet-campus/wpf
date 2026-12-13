# M10／A／A02-P12 基础梯度画刷构造与析构

<a id="a02-p12-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L81) · [原组逐签名框](checklist-001.md#a02-p12-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审 `A02a:225,245`。原生锚相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选锚相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 原签名与对象初末状态

- **`A02a:225`** `CMILBrushGradient::CMILBrushGradient(__in_ecount_opt(1) CMILFactory *pFactory)`（`core/api/api_basebrushes.cpp:225–236`）；`A02b core/api/api_basebrushes.h:121–125` 为 protected 配对声明。可空工厂指针原样交给 `CMILObject(pFactory)`，本层不检查、不取得工厂引用，也不建立自身首个持有引用。构造体对三个端点成员分别 `ZeroMemory`，然后设置环绕 `Extend`、颜色插值 `SRgbLinearInterpolation`；这是本基类构造体完成时的状态，不外推到派生构造后的状态。
- **`A02a:245`** `CMILBrushGradient::~CMILBrushGradient()`（同 CPP `:245–247`）；`A02b:121–127` 中声明为 protected、virtual。体为空，没有显式 `Clear`、缓存释放或工厂释放；正常完整销毁仍先按逆声明顺序销毁成员，再按逆顺序销毁 `CObjectUniqueness`、`CMILBrushWithCache`、`CMILObject`。这不是空清理，也不证明实际末次释放入口。两定义体无局部显式预处理分支、无 HRESULT 失败出口；不据此断言外层构造、分配或生产引用路径不会失败。

## 基类与成员寿命（只作支持边）

- `A02b:116–119,210–217`：按 `CMILObject` → `CMILBrushWithCache` → `CObjectUniqueness` 的基类声明顺序，再按成员声明顺序初始化，随后进入构造体。`CMILObject` 保存可空工厂地址，构析的 DLL 使用诊断见 [A01 既有寿命证据](a01-com-lifetime.md#a01-com-lifetime-evidence)；不重审 A01。`common/shared/milcom.h:65–71` 的 uniqueness 构造将计数置 1，不由本层构造体推进。[P07](a02-p07-gradient-properties.md#a02-p07-evidence) 的属性及 token 方法只回链。
- `A02b:55–59` 的缓存基类经 `CMILBrushWithCache` 隐式构析；`common/shared/ResourceCache.cpp:316–344` 条件初始化调用计数，析构遍历现存槽并对非空资源调用 `CacheRelease()`。`A02b:108–109,214` 的内嵌 `m_ColorData` 正常默认构造两个 `DynArray`，初始计数为零且无初始分配（`common/shared/dynarray.h:30–41`）；正常析构经 `DynArrayImpl` 对不同于初始存储的缓冲调用 `WPFFree`（`common/shared/dynarrayimpl.cpp:111–120`），不等同于 [P02 `Clear`](a02-basebrushes-inventory.md#a02-p02-evidence)。共享体、隐式成员、配对声明及实例均不新增定义键；不追缓存消费者、派生类或有效模板实例闭包。

<a id="a02-p12-ne01"></a>

## 限深候选与待证

- 在 `WpfGfxShape/Code` 按原标识符 `CMILBrushGradient|CMILBrushWithCache|CGradientColorData` 检索未见命中；仅核 K3 邻近 `Core/GeneratedBrushResources.cs:149–164,183–186`。托管梯度协议基类构造转发资源类型并将 `Stops` 初始化为空数组；具体线性／径向构造仅向基类传各自资源类型。所见类窗口无显式析构，不能由空停靠点或没有析构体推定原生端点、环绕、插值、token、工厂或缓存释放等价，也不穷尽间接、生成或继承映射。
- 两个原键均为 `source=SourceLocated / review=Reviewed`，不重计定位；`mapping=NeedsEvidence / finding=NeedsEvidence` 留 A02。待另获授权后核实际生产对象的创建、初末持有及销毁绑定，核默认状态和成员／缓存清理是否由候选承接，并在真实边界核有效宏、模板、生成配置及 x86/x64 ABI。未判等价、缺实现或缺陷。不改正式门；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
