# M10／A／A03-P21 径向渐变生命周期

<a id="a03-p21-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p21-next) · [P20 登记范围](a03-p20-linear-com-forwarders.md#a03-p21-radial-lifetime-scope) · [原签名账](checklist-001.md#a03-p21-radial-lifetime) · [M10 权威账](index.md#a03-p21-local)。仅审[第七窗](a03-remainder-seventh-window.md)和[第八窗](a03-remainder-eighth-window.md)的三个既有 C++ 定义。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03a=core/api/api_brush.cpp`，`A03b=core/api/api_brush.h`。按物理路径、限定签名及局部条件去重，三体无显式局部预处理分支。

<a id="a03-p21-ctor"></a>

- **`A03a:819–823` `CMILBrushRadialGradient::CMILBrushRadialGradient(__in_ecount_opt(1) CMILFactory *pFactory)`**：将 factory 原样交 `CMILBrushGradient` 构造，本级只置 `m_fHasSeparateOriginFromCenter = FALSE`；不显式为 `m_ptGradientOrigin` 赋值，不在本级另操作 factory 引用。`A03b:168` 保护声明提供默认 `NULL`；[A02 基类](index.md#a02-local)仅回链。

<a id="a03-p21-dtor"></a>

- **`A03a:832–834` `CMILBrushRadialGradient::~CMILBrushRadialGradient()`**：`A03b:169` 为保护虚析构声明。本级空体，无自有显式清理或引用操作，不据此否定基类和成员的析构。

<a id="a03-p21-create"></a>

- **`A03a:843–875` `HRESULT CMILBrushRadialGradient::Create(CMILFactory *pFactory, CMILBrushRadialGradient **ppRadialGradientBrush)`**：`hr` 起始 `S_OK`；`new` 传 factory，空指针走 `MIL_THR(E_OUTOFMEMORY)`，非空加一次引用。成功写输出并清空临时指针以交付该引用；尾部仅对仍非空临时指针 `Release()`，最后 `RRETURN(hr)`。显式分配失败路径不写输出，成功路径没有本地输出指针校验；此处不推断实际分配或诊断配置。`A03b:163–165` 仅配对静态声明；[A01 寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)只回链，不把本类 COM 包装计入。

<a id="a03-p21-ne01"></a>

三键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。无 factory 包装和分配宏不纳入，既有支持不重计；有效配置、候选映射、生产绑定及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，未关闭。**+0 已定位／+3 有限静态 Reviewed**（3 CPP）；A03 **115／57 → 115／60**（未审 **58 → 55**），M10 **150／92 → 150／95**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p22-radial-origin-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p22-next)。仅登记[第八窗](a03-remainder-eighth-window.md) `A03a:887–903,905–920` 的 `SetGradientOrigin`／`GetGradientOrigin`，头中对应声明仅配对；其他查询、访问器和候选不纳入。本包不审后继体、不结转、不勾 Reviewed。
