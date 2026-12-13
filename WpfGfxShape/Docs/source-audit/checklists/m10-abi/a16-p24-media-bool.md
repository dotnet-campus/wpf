# A16-P24 媒体布尔控制与查询

Owner `M10-S2-A16` · [领取](a16-p23-media-double.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p24-next)。仅 `A16:284`、`:295`、`:306`。

- 原 `core/api/exports.cpp:283–313`、`core/dll/wpfgfx.def:31,35–36`：空媒体均 `E_INVALIDARG`；非空分别传开关 `bool`、缓冲或可暂停 `bool*` 至同名虚方法，返回其 HRESULT。查询不额外判空或写出参；空媒体分支不触碰出参。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9,49–56,90`：同名 Stdcall，空对象短路，分别按槽 11、12、13 转发 `byte` 或 `byte*`，不另初始化、不重写输出。只记录源码载体，不认定实际托管与原生 ABI 一致。

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。开关实际生效、查询写回与失败语义及两架构布尔绑定留原组；影响拖动和客户端状态。另领按实际媒体对象、布尔导入与失败出参核取。+0／+3，A16 **57／20**、M10 **353／316**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P25：仅 `:317`、`:328` 媒体下载与缓冲进度查询。
