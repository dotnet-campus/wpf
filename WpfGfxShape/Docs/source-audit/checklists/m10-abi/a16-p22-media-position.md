# A16-P22 媒体位置读写

Owner `M10-S2-A16` · [领取](a16-p21-media-lifecycle.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p22-next)。仅 `A16:230`、`:241`。

- 原 `core/api/exports.cpp:229–237,240–248`、`core/dll/wpfgfx.def:27–28`：两出口仅验对象，空即 `E_INVALIDARG`；Get 原样转发 `LONGLONG*`（不预清、不验证出参），Set 原样传有符号 64 位值（不换算、不截断或钳位），均返回对象方法 HRESULT。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9,34–38`：同名 Stdcall，空对象短路，分别将 `long*` 和 `long` 传槽 6、7，返回其 `int`；出口未引入时间单位转换。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际位置单位、失败写槽、定位边界和两架构调用绑定留原组；影响读取时间及跳转。另领对照真实媒体对象和导入调用链。+0／+2，A16 **57／14**、M10 **353／310**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P23：仅 `:252`、`:263`、`:274` 媒体三个 `double` 设置出口。
