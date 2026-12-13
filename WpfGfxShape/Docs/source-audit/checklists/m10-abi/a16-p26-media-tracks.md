# A16-P26 音视频存在查询

Owner `M10-S2-A16` · [领取](a16-p25-media-progress.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p26-next)。仅 `A16:339`、`:350`。

- 原 `core/api/exports.cpp:338–357`、`core/dll/wpfgfx.def:33–34`：空对象返回 `E_INVALIDARG`，不写输出；有效对象分别将 `bool*` 移交 `HasVideo`、`HasAudio`，返回 HRESULT；出口不验证指针、不预清且不自行判定轨道。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9,64–68,90`：同名 Stdcall，共用 helper 判空并原样传 `byte*` 至槽 16、17，返回 `int`；未据源码载体确认 P/Invoke 封送或真实对象槽。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。轨道语义、失败写回及两架构绑定仍在原组，影响客户端媒体能力判断；另领按实际对象与导入/消费点核取。+0／+2，A16 **57／24**、M10 **353／320**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P27：仅 `:361`、`:372`、`:383` 的自然尺寸与媒体时长查询。
