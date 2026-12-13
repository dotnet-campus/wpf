# M10／A／A03-P22 径向渐变原点读写

<a id="a03-p22-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p22-next) · [P21 登记范围](a03-p21-radial-lifetime.md#a03-p22-radial-origin-scope) · [原签名账](checklist-001.md#a03-p22-radial-origin) · [M10 权威账](index.md#a03-p22-local)。仅审[第八窗](a03-remainder-eighth-window.md)的两个既有键。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03a=core/api/api_brush.cpp`，`A03b=core/api/api_brush.h`。两体无显式局部预处理分支；运行分支不拆键。

<a id="a03-p22-set"></a>

- **`A03a:887–903` `void CMILBrushRadialGradient::SetGradientOrigin(BOOL fHasSeparateOriginFromCenter, __in_ecount(1) const MilPoint2F *pptGradientOrigin)`**：真分支断言指针、解引用复制点，再将独立原点标志置 `TRUE`；无显式空指针回退或错误返回。假分支只置 `FALSE`，不解引用输入，不改写缓存原点或中心。`A03b:186–189` 声明首参拼写为 `fHasSeperateOriginFromCenter`，类型匹配，不另计；不据 `Assert` 推断有效诊断配置。

<a id="a03-p22-get"></a>

- **`A03a:905–920` `const MilPoint2F &CMILBrushRadialGradient::GetGradientOrigin() const`**：按 `HasSeparateOriginFromCenter()` 选择独立点 `m_ptGradientOrigin` 或基类中心 `m_ptStartPointOrCenter`，两路都返回成员的常量引用，不复制、不写成员、不延长对象寿命。`A03b:200` 仅配对；`A03b:198` 是该调用的见证，不在本包审计或计数。[P21 构造](a03-p21-radial-lifetime.md#a03-p21-ctor)只回链：初始标志为假，不据此判定中心坐标已赋值。

<a id="a03-p22-ne01"></a>

两个既有键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。未扩候选，既有支持仅回链，配置、映射、绑定和双架构 ABI 保留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。**+0 已定位／+2 有限静态 Reviewed**（2 CPP）；A03 **115／60 → 115／62**（未审 **55 → 53**），M10 **150／95 → 150／97**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p23-radial-interface-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p23-next)。仅登记[第八窗](a03-remainder-eighth-window.md) `A03a:930–950` 的径向 `HrFindInterface`，`A03b:177` 只配对宏声明；不纳入三个 COM 转发体。本包未审后继体、不结转、不勾 Reviewed。
