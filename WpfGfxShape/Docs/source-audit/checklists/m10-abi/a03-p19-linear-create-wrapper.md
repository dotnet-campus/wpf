# M10／A／A03-P19 线性渐变无 factory 创建包装

<a id="a03-p19-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p19-next)领取 [P18 登记范围](a03-p18-linear-type.md#a03-p19-linear-create-wrapper-scope)，仅审[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window)一个既有键。[原签名账](checklist-001.md#a03-p19-linear-create-wrapper) · [M10 权威账](index.md#a03-p19-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重。

<a id="a03-p19-create"></a>

- **`A03b:102–106` `HRESULT CMILBrushLinearGradient::Create(CMILBrushLinearGradient **ppLinearGradientBrush)`**：类内静态单参重载，无显式局部预处理条件或本地运行分支。经 `RRETURN(Create(NULL, ppLinearGradientBrush))` 返回双参重载的结果，显式传空 factory，原样转发输出位置；包装体不另外验证、写入或清空输出，也不分配对象或操作引用。[P15 双参重载](a03-p15-linear-lifetime.md#a03-p15-create)仅回链：成功才写输出并交付引用，显式失败路径不写输出。该行为来自被调体，不是包装的附加处理；不由 `RRETURN` 调用点推定有效诊断配置，不重计双参重载或宏。

<a id="a03-p19-ne01"></a>

## 候选边界与待证

未扩读候选、调用者或宏实际配置；不据空 factory 转发判候选等价或缺实现。有效宏／SDK 配置、生产绑定、候选映射及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。

该键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。**+0 已定位／+1 有限静态 Reviewed**（1 头）；A03 **115／53 → 115／54**（未审 **62 → 61**），M10 **150／88 → 150／89**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p20-linear-com-forwarders-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p20-next)。A03-P20 线性渐变 COM 转发，仅登记[第一窗](a03-p06-bitmap-lifetime.md#a03-remainder-first-window) `A03b:122` 三个既有未审键 `AddRef`、`Release`、`QueryInterface`，拟核 `DECLARE_MIL_OBJECT` 的直接展开及调用边；不纳入 `A03b:118` 的分配宏或重审 [P17 的 `HrFindInterface`](a03-p17-linear-interface.md#a03-p17-find-interface)。本包未审后继体、不结转、不勾 Reviewed。
