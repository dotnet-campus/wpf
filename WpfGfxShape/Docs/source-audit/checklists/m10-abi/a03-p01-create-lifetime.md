# M10／A／A03-P01 `CMILBrushSolid` 创建与生灭

<a id="a03-p01-evidence"></a>

唯一 owner `M10-S2-A03`。[原分包](a03-solid-inventory.md#a03-solid-create-lifetime) · [原签名账](checklist-001.md#a03-p01-create-lifetime) · [权威账](index.md#a03-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。

独占体窗口为 `core/api/api_brush.cpp`（A03a）`:35–91` 与 `core/api/api_brush.h`（A03b）`:40–45`。四键沿用物理路径＋限定签名＋局部条件；均无局部显式预处理条件。声明、基类、宏及下述引用边仅作支持。颜色存取、alpha、类型报告、接口查找、九个类内宏体及原组余窗均不审。

## 原签名与合同

<a id="a03-p01-ctor"></a>

- **`A03a:35`** `CMILBrushSolid::CMILBrushSolid(__in_ecount_opt(1) CMILFactory *pFactory)`（`:35–38`；头 `:55` 是 protected 声明，默认 `NULL` 仅在声明）。传可空地址给 `CMILObject(pFactory)`，`CMILBrush` 隐式默认初始化；空体不写 `m_SolidColor`，不能把工厂函数赋的零色归为构造保证。A01 基类只存工厂地址、不取得工厂引用；初始 COM 计数为零，不在此构造体取得首引用。无本地 HRESULT 出口。

<a id="a03-p01-dtor"></a>

- **`A03a:40`** `CMILBrushSolid::~CMILBrushSolid()`（`:40–42`；头 `:56` 为 protected、virtual）。空体不显式释放工厂或颜色资源，正常销毁仍经成员和逆序基类 `CMILBrush` → `CMILObject`；后者有 DLL 使用诊断离开边。无本地 HRESULT 出口；对象销毁与释放堆存储是两步，不能由空体推定没有清理。

<a id="a03-p01-create"></a>

- **`A03a:44`** `HRESULT CMILBrushSolid::Create(__in_ecount_opt(1) CMILFactory *pFactory, __in_ecount_opt(1) const MilColorF *pColor, __deref_out_ecount(1) CMILBrushSolid **ppSolidBrush)`（`:44–91`；头 `:47–50` 为 public、static 声明）。本地 `hr` 从 `S_OK` 起；分配成功取得首个持有引用，非空颜色经 `UNALIGNED` 读后值拷贝，无空指针以外的颜色校验、转换或对齐探测；空颜色由 `CMilColorF()` 写入 RGBA 全零。仅成功时写出同一对象地址并清局部指针，移交一份持有引用，调用方负责归还；不读或释放调用方原输出槽值。可空 `pFactory` 不代表可空 `ppSolidBrush`。
- 分配返回 `NULL` 时记录并返回 `E_OUTOFMEMORY`，跳过颜色与写出：有效输出槽原值不变，不保证清零；不会取得引用。末尾对仍非空的局部指针 `Release`，但当前成功路径已转移、已知失败路径无对象，不额外宣称存在取得引用后的失败分支。成功路径要求有效可写输出槽；无 `E_POINTER` 检查，非空 `pColor` 亦须指向可读对象，不能把非法指针或未核的异常配置当作 HRESULT 分支。

<a id="a03-p01-create-default"></a>

- **`A03b:40`** `static HRESULT CMILBrushSolid::Create(__deref_out_ecount(1) CMILBrushSolid **ppSolidBrush)`（内联 `:40–45`）。以两个 `NULL` 转发并返回三参重载的 HRESULT；成功得到无工厂关联、RGBA 全零、带一个持有引用的对象；分配返回空时同样不写出，不新增输出校验或回滚。

## 支持边（不计定义）

- `A03b:32–34,55–63,83–84` 的基类、声明、宏调用和成员；`api_base.cpp:22–33` 与 [A01 既有寿命证据](a01-com-lifetime.md#a01-com-lifetime-evidence)：`AddRef`／`Release` 经转发到共享引用计数，末次正常释放经虚析构；`DBG` 下 DLL 活对象诊断不等于 COM 计数。`A03b:59` → `shared/util/UtilLib/MemUtils.h:221–227,244`，只取标量分配／释放的 `WPFAlloc`／`WPFFree` 与 `ProcessHeap` 文本边，不审分配运算符或有效配置。
- `common/shared/pixelformatutils.h:56–71` 证实缺省颜色四分量为零；`shared/util/UtilLib/instrumentationapi.h:38–45,242–243` 为 `MIL_THR` 写 `hr` 与 `RRETURN` 返回的文本支持。`src` 中检索 `CMILBrushSolid\s*::\s*Create|new\s+CMILBrushSolid\b` 的显示结果仅见 `A03a:44,53`；内联转发另由 A03b 确认。不推断生产未用。`core/resources/BrushRealizer.h:118–120` 明示嵌入的 `LocalMILObject<CMILBrushSolid>` 是另一寿命线索，不算这两个堆创建入口的消费者，不展开实例。

## K3 限深候选与未决

- 在候选生产根检索 `CMILBrushSolid|NativeImmediateSolidRealization|CreateSolidBrush`，显示命中用于定位 immediate realizer 及其邻近边，未见原类名或原两种 `Create` 合同的直接签名。本批只核 [K3](../../plans/m10-abi/mapping.md#L13) 的 `Abi/NativeImmediateSolidRealization.cs:10–19,122–186,205–219,230–236,254–256`，其邻近 `Abi/NativeResourceBrushRealization.cs:106–113`、`Core/SoftwareBrushRealization.cs:11–31,86–94,96–112,164–185`；未穷尽生成入口、间接绑定或 K3 的其他类型。
- `Capture` 的空资源或实色 → `SoftwareBrushRealization` 构造 → `NativeImmediateSolidRealization.Create(MilColorF?)`：候选将可空颜色按值交付，以零分配初始化 owner、设置 `IsNull`，有色时填四分量，首个持有由 realizer 表槽 0 取得，返回 `nint` owner。实色前端另有限值检查及 opacity 处理。`Create` 本身无工厂参数、HRESULT／输出槽、原 `UNALIGNED` 输入或本地 OOM 到 HRESULT 的转换；不能用候选零初始化证明空颜色与原默认重载等价：`GetBrush`／`GetBrushCore` 对 `IsNull` 的可见性分支不同，前者可请求透明视图。
- `FreeRealizationResources` 先清 owner 字段再 `ReleaseOwner`；realizer 表槽 1 递减，归零 `Destroy` 并释放存储；`Delete` 是另一个带 flags 的文本入口。内嵌 solid 视图取 `&BrushTable`，引用槽是返回固定 `1` 的 `BorrowedReference`；邻近资源 realizer 也只借用该视图。这些支持首末持有与借用的局部比较，不证明它是原堆 `CMILBrushSolid` 对象、能独立持有或承接工厂及基类清理。

<a id="a03-p01-ne01"></a>

四个原键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不另派。待另获授权后沿实际调用、输出消费与末次释放确认对象身份及工厂/分配器绑定；核实有效宏、生成布局与 x86/x64 ABI，分别核对显式/缺省颜色、OOM HRESULT 与原输出槽不变、首引用移交及末次销毁。没有据有限邻近路径判等价、缺实现或故障。组仍 `PendingExpansion`；正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
