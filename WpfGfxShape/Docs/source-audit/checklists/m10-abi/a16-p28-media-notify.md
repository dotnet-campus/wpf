# A16-P28 媒体帧更新、关闭与退出通知

Owner `M10-S2-A16` · [领取](a16-p27-media-metadata.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p28-next)。仅 `A16:393`、`:403`、`:412`。

- 原 `core/api/exports.cpp:392–418`、`core/dll/wpfgfx.def:42–43,45`：均只判媒体对象是否为空（`E_INVALIDARG`）；否则各调用一次同名虚方法，并经 `RRETURN` 返回 HRESULT；出口不直接调度帧、不释放对象、不结束进程。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:79–88`：同名 Stdcall，共用 helper 判空，按槽 21、22、23 调用并返回槽结果；不据此认证实际媒体对象的清理或通知行为。

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际通知时序、资源排空/引用寿命、两架构绑定归原组；影响退出与重复通知时的行为，另领从调用方、媒体生产对象和实际槽取证。+0／+3，A16 **57／30**、M10 **353／326**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P29：仅 `:425` 软件双缓冲位图创建出口，核格式转换、失败传播与出参。
