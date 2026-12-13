# M10／A／A03-P24 径向渐变分类与中心访问

<a id="a03-p24-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p24-next) · [P23 登记范围](a03-p23-radial-interface.md#a03-p24-radial-getters-scope) · [原签名账](checklist-001.md#a03-p24-radial-getters) · [M10 权威账](index.md#a03-p24-local)。仅审[第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)四个既有键。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03b=core/api/api_brush.h`；四体都是类内定义，无显式局部预处理条件或运行分支，不由签名推定槽位。

<a id="a03-p24-type"></a>

- **`A03b:181–184` `BrushTypes CMILBrushRadialGradient::GetType() const`**：固定返回 `BrushGradientRadial`，不读写状态，不以原点模式区分类型。

<a id="a03-p24-radial"></a>

- **`A03b:193` `BOOL CMILBrushRadialGradient::IsRadial()`**：非 `const` 签名，固定返回 `TRUE`，不读写状态。

<a id="a03-p24-separate"></a>

- **`A03b:198` `BOOL CMILBrushRadialGradient::HasSeparateOriginFromCenter() const`**：直接按值读取 `m_fHasSeparateOriginFromCenter`，不比较坐标。[P21 初始化](a03-p21-radial-lifetime.md#a03-p21-ctor)和 [P22 原点读写](a03-p22-radial-origin.md#a03-p22-evidence)仅回链，不重计。

<a id="a03-p24-center"></a>

- **`A03b:202` `const MilPoint2F &CMILBrushRadialGradient::GetGradientCenter() const`**：直接返回基类成员 `m_ptStartPointOrCenter` 的常量引用；不复制、不延长对象寿命，并且不按独立标志选择 `m_ptGradientOrigin`，区别于 [P22 原点读取](a03-p22-radial-origin.md#a03-p22-get)。

<a id="a03-p24-ne01"></a>

四键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。既有支持只回链，不计成员、声明或候选；有效配置、生产绑定、候选映射、双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+4 有限静态 Reviewed**（4 头）；A03 **115／63 → 115／67**（未审 **52 → 48**），M10 **150／98 → 150／102**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p25-radial-create-wrapper-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p25-next)。仅登记[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window) `A03b:156–160` 的无 factory `Create` 包装；有 factory 重载只回链，不纳入 COM 或分配宏。本包不审后继体、不结转、不勾 Reviewed。
