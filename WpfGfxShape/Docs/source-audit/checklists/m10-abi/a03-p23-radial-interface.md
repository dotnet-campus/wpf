# M10／A／A03-P23 径向渐变接口查找

<a id="a03-p23-evidence"></a>

唯一 owner `M10-S2-A03`。[动态续接](../../reviews/m01-av/index.md#m10-a03-p23-next) · [P22 登记范围](a03-p22-radial-origin.md#a03-p23-radial-interface-scope) · [原签名账](checklist-001.md#a03-p23-radial-interface) · [M10 权威账](index.md#a03-p23-local)。仅审[第八窗](a03-remainder-eighth-window.md)一个既有键。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；`A03a=core/api/api_brush.cpp`，`A03b=core/api/api_brush.h`。`A03b:177` 经 `core/api/api_base.h:45–48` 只配对查找声明；不纳入三个 COM 转发体。

<a id="a03-p23-find"></a>

- **`A03a:930–950` `HRESULT CMILBrushRadialGradient::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`**：无显式局部预处理条件。`hr` 从 `S_OK` 起，空输出位置走 `MIL_THR(E_INVALIDARG)`；`SUCCEEDED(hr)` 才用限定调用将 IID 和输出槽原样传给 `CMILObject::HrFindInterface`，返回所获状态。本级无 IID 匹配、不写或清空输出、不操作引用。[A01 基类回退](a01-interface-identity.md#a01-find-interface)只回链：有效输出位置下回退给出 `E_NOINTERFACE`，不改输出。[A01 对外查询](a01-interface-identity.md#a01-query-interface)的身份快路、失败清空、成功增持不属于本体。

<a id="a03-p23-ne01"></a>

该键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。已审支持只回链，不计声明、宏或候选；有效宏／SDK、生产绑定、候选映射和双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。**+0 已定位／+1 有限静态 Reviewed**（1 CPP）；A03 **115／62 → 115／63**（未审 **53 → 52**），M10 **150／97 → 150／98**。51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a03-p24-radial-getters-scope"></a>

## 后继范围（仅登记，未启动）

[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-p24-next)。仅登记[第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window) `A03b:181–184,193,198,202` 的 `GetType`、`IsRadial`、`HasSeparateOriginFromCenter`、`GetGradientCenter` 四个既有键。原点读写不重审；本包不审后继体、不结转、不勾 Reviewed。
