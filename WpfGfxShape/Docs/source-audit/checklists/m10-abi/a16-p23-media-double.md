# A16-P23 媒体速率、音量与平衡

Owner `M10-S2-A16` · [领取](a16-p22-media-position.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p23-next)。仅 `A16:252`、`:263`、`:274`。

- 原 `core/api/exports.cpp:251–281`、`core/dll/wpfgfx.def:29–30,32`：均仅验对象，空即 `E_INVALIDARG`；否则分别原样转交 `double` 至 `SetRate`、`SetVolume`、`SetBalance` 并返回 HRESULT。出口不判 NaN/无穷或范围，不缩放、不钳位，不能由此推知对象接受这些值。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9,40–47,89`：同名 Stdcall，共用 helper 判空后按槽 8／9／10 传 `double`，原样回 `int`；helper 不另计原键。

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；实际对象的范围、异常输入、失败对状态的影响与两架构绑定留原组。另领沿真实媒体槽及参数来源核取。+0／+3，A16 **57／17**、M10 **353／313**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P24：仅 `:284`、`:295`、`:306` 的拖动开关、缓冲与可暂停布尔出口。
