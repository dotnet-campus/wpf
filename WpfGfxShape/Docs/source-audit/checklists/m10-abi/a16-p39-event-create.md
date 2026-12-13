# A16-P39 事件代理创建

Owner `M10-S2-A16` · [领取](a16-p38-stream-exports.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p39-next)。仅 `:895`。

原 `core/api/exports.cpp:894–909`、`core/dll/wpfgfx.def:44`：先验出参再验描述符，空为 `E_INVALIDARG`，不写槽；通过后把解引用描述符与输出槽交给 `CEventProxy::Create`，经 IFC/RRETURN 返回；本层无另外引用调整或预清。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/EventProxyExports.cs:37–72`：同名 Stdcall，空参数返回 `PointerError` 不写槽；先分配原生载体及 GCHandle，再执行代理创建、绑定身份并发布；失败通过 `finally` 清未移交资源，有额外异常转换。未将代理体计为 A16 键。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。描述符布局、回调保活、所有权转移、失败槽与真实导出留原组；另领从实际生产和通知/释放使用方核取。+0／+1，A16 **57／53**、M10 **353／349**。正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P40：仅 `:932` 系统参数更新调度出口。
