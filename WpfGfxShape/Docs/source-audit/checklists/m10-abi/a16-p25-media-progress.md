# A16-P25 媒体进度查询

Owner `M10-S2-A16` · [领取](a16-p24-media-bool.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p25-next)。仅 `A16:317`、`:328`。

- 原 `core/api/exports.cpp:316–335`、`core/dll/wpfgfx.def:37–38`：空媒体 `E_INVALIDARG` 且不写槽；非空分别将 `double*` 转发给 `GetDownloadProgress`、`GetBufferingProgress` 并返回 HRESULT；不验出参、不预清、不作比例换算或归一。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9,58–62,91`：同名 Stdcall，共用 helper 判空后按槽 14、15 原样传 `double*` 并返回 `int`；不把动态媒体进度实现算作本包。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。进度取值、未知值/失败写槽、实际槽与两架构绑定仍归原组；影响 UI 进度判断。另领从生产对象及消费者、真实导入核取。+0／+2，A16 **57／22**、M10 **353／318**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P26：仅 `:339`、`:350` 媒体视频/音频存在查询。
