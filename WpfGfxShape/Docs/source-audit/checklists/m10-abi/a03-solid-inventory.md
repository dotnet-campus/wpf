# M10／A03：`CMILBrushSolid` 首片启动盘点（未审）

<a id="a03-solid-inventory"></a>

[原队列 A03](../../plans/m10-abi/queue-001.md#L14) · [物理归属](../../inventory/m10-abi/files-001.md#L17-L18) · [原签名账](checklist-001.md#a03-task) · [M10 权威账](index.md#a03-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)

唯一 owner `M10-S2-A03`。原生根为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；`A03a` = `core/api/api_brush.cpp`（1–1081），`A03b` = `core/api/api_brush.h`（1–559）。本片逐行核读边界仅 `A03a:1–150`、`A03b:1–88`，覆盖 `A03b:32–86` 的 `CMILBrushSolid` 类定义和对应 CPP 实现块。`A03a:151–1081`、`A03b:89–559` 仍待盘点；此前只见边界、零星文本和搜索线索，不据此统计剩余方法或类型。

## 显式定义（10）与声明配对（7）

定义键为原物理路径＋限定类型＋完整签名＋局部预处理条件。表中 `fileId:行` 是原签名账的定位简称；本表十项均无局部显式条件，运行时分支不拆键。SAL、`__override` 和 `override` 保留源拼写，未据此认定有效 ABI。

| 位置 | `CMILBrushSolid` 完整签名 | A03b 声明边（不重计） |
|---|---|---|
| `A03a:35` | `CMILBrushSolid::CMILBrushSolid(__in_ecount_opt(1) CMILFactory *pFactory)` | `55`（默认 `NULL` 仅在声明） |
| `A03a:40` | `CMILBrushSolid::~CMILBrushSolid()` | `56`（`virtual`） |
| `A03a:44` | `HRESULT CMILBrushSolid::Create(__in_ecount_opt(1) CMILFactory *pFactory, __in_ecount_opt(1) const MilColorF *pColor, __deref_out_ecount(1) CMILBrushSolid **ppSolidBrush)` | `47–50`（`static`） |
| `A03a:95` | `void CMILBrushSolid::GetColor(__out_ecount(1) MilColorF *pColor) const` | `79` |
| `A03a:103` | `void CMILBrushSolid::SetColor(__in_ecount(1) const MilColorF *pColor)` | `80` |
| `A03a:111` | `BOOL CMILBrushSolid::HasZeroAlpha() const` | `77` |
| `A03a:131` | `HRESULT CMILBrushSolid::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | `63` → `api_base.h:45–48` 的 `STDMETHOD` 声明；SDK 展开与有效调用约定待证 |
| `A03b:40` | `static HRESULT CMILBrushSolid::Create(__deref_out_ecount(1) CMILBrushSolid **ppSolidBrush)` | 本地内联体；不同重载，转发至 `A03a:44` |
| `A03b:67` | `__override BrushTypes CMILBrushSolid::GetType() const` | 本地内联体 |
| `A03b:72` | `BOOL CMILBrushSolid::ObviouslyHasZeroAlpha() const override` | 本地内联体；调用 `A03a:111` |

## 类内宏展开定义（9；文本展开口径）

键仍取 A03b 物理路径＋`CMILBrushSolid` 限定签名＋局部条件，另记录展开调用点和实际宏来源。下列各行共用两个调用点，但不是两个定义键，也不把共享宏源文件行号当作 A03 的唯一键。两调用点均无局部显式条件；表为可从盘上宏文本确定的九个类内体，有效配置/SDK 语义不作结论。

| 调用点 | 独立限定签名 | 宏体来源 |
|---|---|---|
| `A03b:63` | `ULONG STDMETHODCALLTYPE CMILBrushSolid::AddRef(void)` | `common/shared/milcom.h:54` |
| `A03b:63` | `ULONG STDMETHODCALLTYPE CMILBrushSolid::Release(void)` | `common/shared/milcom.h:55` |
| `A03b:63` | `HRESULT STDMETHODCALLTYPE CMILBrushSolid::QueryInterface(REFIID riid, void **ppvObject)` | `common/shared/milcom.h:56–57` |
| `A03b:59` | `void * __cdecl CMILBrushSolid::operator new(size_t cb)` | `shared/util/UtilLib/MemUtils.h:222` |
| `A03b:59` | `void * __cdecl CMILBrushSolid::operator new[](size_t cb)` | `MemUtils.h:223` |
| `A03b:59` | `void __cdecl CMILBrushSolid::operator delete(void *pv)` | `MemUtils.h:224` |
| `A03b:59` | `void __cdecl CMILBrushSolid::operator delete[](void *pv)` | `MemUtils.h:225` |
| `A03b:59` | `void * __cdecl CMILBrushSolid::operator new(size_t cb, void *pv)` | `MemUtils.h:226` |
| `A03b:59` | `void __cdecl CMILBrushSolid::operator delete(void *pv, void *)` | `MemUtils.h:227` |

COM 表沿用 [A01 签名拼写](a01-com-lifetime.md#a01-com-lifetime-evidence)；源为 `STDMETHOD_`/`STDMETHOD`，分配源含 `__allocator`、`inline`、`__bcount(cb)`，这些不作为独立重载键。宏包装的 `HrFindInterface` 只有声明，已在显式配对表归 `A03a:131`；不作第十个宏体。共享实现、继承方法、隐式成员及同一头被包含多次均不另计。

<a id="a03-solid-support"></a>

## 支持、局部分母与未知项

- 文本可见性：`A03a:20` → `core/api/precomp.hpp:46` → `api_include.h:74–75`（先 A02b 后 A03b）；`api.vcxproj:58` 列 `A03a`。`A03b:32–34` 继承 `CMILObject`、`CMILBrush`，分别回链 [A01 寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)和 [A02 基础表示](a02-basebrushes-inventory.md#a02-inventory)，不重审、不转 owner。
- COM：`A03b:63` → `api_base.h:45–48` → `milcom.h:53–57`；三条转发在本类有独立签名，`Internal*` 共享被调体不计入。`A03a:145` 对 `CMILObject::HrFindInterface` 的调用只作共享边。
- 分配及计量：`A03b:59` → `MemUtils.h:221–227,244`，指向 `WPFAlloc`、`WPFFree` 和 `ProcessHeap`。`A03b:30` 的 `MtExtern(CMILBrushSolid)` 与 `A03a:22` 的 `MtDefine` 配对；`shared/inc/AvalonDebugP.h:192,214–218,229–235` 显示 `PERFMETER` 下声明/初始化计量对象，否则相应宏为空。该条件影响计量参数/支持，不产生额外 `CMILBrushSolid` 方法变体；对象初始化也不是本类方法。CPP 头部其他计量标记仅辨认作余片支持线索。
- 首片局部：**2 个物理文件的窗口、1 个具名类、10 个显式定义（7 CPP＋3 头）＋9 个可查类内宏展开定义＝19 个互异定位键，7 条配对声明净增 0，Reviewed 0**。19 键均 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，本次未搜索候选，不推 `NotImplemented`。
- **A03-NE01**（原组待证）：未盘点余窗，完整类型/方法分母保持 `Unknown / MethodInventoryIncomplete`，正式组 `PendingExpansion`。有效 PCH/宏/SDK、生成类型布局、生产调用与寿命绑定以及 [K3](../../plans/m10-abi/mapping.md#L13) 的候选映射和双架构 ABI 未闭合；后续按有界包核原/候选入口与失败、所有权路径，生产配置和 ABI 留独立验收。没有运行证据：x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`；`Stage3=GlobalLocked`。

<a id="a03-solid-create-lifetime"></a>

## 有界分包（边界记录，不是调度源）

| 范围 | 独占键及排除 |
|---|---|
| `A03-P01` 创建与生灭 | **仅 `A03a:35,40,44`、`A03b:40`**；体窗口 `A03a:35–91`、`A03b:40–45`。允用同类声明、分配/引用转发及 A01 基类作支持，不把它们当逐签名审查目标。排除颜色存取、alpha、类型报告、接口查找、九个宏体、A03 剩余窗口和其他组。仅登记、未启动。 |
| 首片后续职责，未领取 | 颜色/alpha 与类型报告：`A03a:95,103,111`、`A03b:67,72`；COM 身份/引用：`A03a:131` 和 `A03b:63` 的三签名；分配支持：`A03b:59` 的六签名。仅分隔职责，不登记后继。 |
| 原组余片，未盘点 | `A03a:151–1081`、`A03b:89–559`。以后按类及创建/状态/失败回滚职责窗口继续，不在本轮领取。 |
