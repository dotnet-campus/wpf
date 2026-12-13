# A16-P27 自然尺寸与媒体时长

Owner `M10-S2-A16` · [领取](a16-p26-media-tracks.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p27-next)。仅 `A16:361`、`:372`、`:383`。

- 原 `core/api/exports.cpp:360–390`、`core/dll/wpfgfx.def:39–41`：空媒体 `E_INVALIDARG` 且不写槽；否则依次对应自然高度/宽度的 `UINT*` 与媒体长度的 `LONGLONG*`，传给同名虚方法并返回 HRESULT。包装器不验或清出参，不算尺寸或换时长单位。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9,70–77,92`：同名 Stdcall，空对象短路，两个 `uint*` 分别传槽 18、19，`long*` 传槽 20；直接回 `int`，不证明元数据语义或导出绑定。

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。未就绪媒体的返回值、失败写槽、尺寸/时长单位及两架构绑定仍归原组；影响布局与进度显示。另领从实际媒体对象与客户端导入/消费核取。+0／+3，A16 **57／27**、M10 **353／323**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P28：仅 `:393`、`:403`、`:412` 的 UI 帧更新、关闭媒体系统与进程退出通知包装器，不展开真实会话或退出行为。
