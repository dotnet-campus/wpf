# M10／A／A03-P25 径向渐变无 factory 创建包装

<a id="a03-p25-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p25-next) · [P24 登记范围](a03-p24-radial-getters.md#a03-p25-radial-create-wrapper-scope) · [原签名账](checklist-001.md#a03-p25-radial-create-wrapper) · [M10 权威账](index.md#a03-p25-local)。仅审[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window)一个既有键。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03b=core/api/api_brush.h`；按物理路径、限定签名及局部条件去重。

<a id="a03-p25-create"></a>

- **`A03b:156–160` `HRESULT CMILBrushRadialGradient::Create(CMILBrushRadialGradient **ppRadialGradientBrush)`**：类内静态单参重载，无显式局部预处理条件或运行分支；`RRETURN(Create(NULL, ppRadialGradientBrush))` 向双参重载传空 factory，原样传输出位置并返回其结果。本体不分配、不检查或改写输出，也不操作引用。[P21 双参重载](a03-p21-radial-lifetime.md#a03-p21-create)仅回链：成功写输出并交付引用，显式分配失败路径不写输出；不把被调体行为、`RRETURN` 或分配宏重计，也不据调用点推定有效诊断配置。

<a id="a03-p25-ne01"></a>

该键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。已有支持只回链，不扩候选；有效配置、生产绑定、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+1 有限静态 Reviewed**（1 头）；A03 **115／67 → 115／68**（未审 **48 → 47**），M10 **150／102 → 150／103**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p26-radial-com-forwarders-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p26-next)。仅登记[第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window) `A03b:177` 的 `AddRef`、`Release`、`QueryInterface` 三个既有键，拟核 `DECLARE_MIL_OBJECT` 的直接展开和调用边；`A03b:173` 分配宏不纳入，[P23 查找](a03-p23-radial-interface.md#a03-p23-find)仅回链。本包不审后继体、不结转、不勾 Reviewed。
