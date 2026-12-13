# M10／A／A03-P18 线性渐变分类查询

<a id="a03-p18-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p18-next)领取 [P17 登记范围](a03-p17-linear-interface.md#a03-p18-linear-type-scope)，仅审[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window)两个既有键。[原签名账](checklist-001.md#a03-p18-linear-type) · [M10 权威账](index.md#a03-p18-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；两个定义均无显式局部编译条件或运行分支。

<a id="a03-p18-get-type"></a>

- **`A03b:126–129` `BrushTypes CMILBrushLinearGradient::GetType() const`**：无条件返回 `BrushGradientLinear`，不查端点、色标、变换或其他成员；不从枚举符或 `const` 断定槽位或数值 ABI。

<a id="a03-p18-is-radial"></a>

- **`A03b:139` `BOOL CMILBrushLinearGradient::IsRadial()`**：保持源签名为非 `const` 的 `BOOL`；无条件返回 `FALSE`，不调用 `GetType()`，也不读写成员。与前一键分别表达画刷类别和径向判定，不合并计数。[A02 基类声明](a02-basebrushes-inventory.md)只作背景，不重审、不计键。

<a id="a03-p18-ne01"></a>

## 候选边界与待证

未扩读候选、调用者或径向画刷，不据常量返回判断候选等价或缺实现。有效配置、生产绑定、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。

两键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。**+0 已定位／+2 有限静态 Reviewed**（2 头）；A03 **115／51 → 115／53**（未审 **64 → 62**），M10 **150／86 → 150／88**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p19-linear-create-wrapper-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p19-next)。A03-P19 线性渐变无 factory 创建包装，仅登记[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window)既有未审键 `A03b:102–106` `CMILBrushLinearGradient::Create(CMILBrushLinearGradient **)`；带 factory 的定义只回链 [P15](a03-p15-linear-lifetime.md#a03-p15-create)。本包未读后继体、不结转、不勾 Reviewed。
