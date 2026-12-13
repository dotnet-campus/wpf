# D01-P01 DLL 入口首窗

Owner `M10-S2-D01` · [领取](a16-p47-reconcile.md#next) · [物理键](../../inventory/m10-abi/files-001.md#L41) · [队列](../../plans/m10-abi/queue-001.md#L28) · [签名账](checklist-001.md#d01-task) · [权威账](index.md#d01-local) · [动态](../../reviews/m01-av/index.md#m10-d01-p01-next)。

实读 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/dllentry.cpp:1–33` 至 EOF。仅一条闭合显式键 `D01:20` `extern "C" BOOL __stdcall DllMain(HINSTANCE, ULONG, CONTEXT*)`（:17–30）。:15 为 PCH 支持；:31–33 空，无跨窗定义。`MILCoreDllMain` 在此仅为调用边，不归 D01 定义数。

+1／+0，D01 **1／0**、M10 **363／362**。本包仅盘点，未审行为，不推定链接/加载器实际绑定；正式分母及验收门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D01-P02：只审 `D01:20` 的入口参数/原因转发及返回；`MILCoreDllMain` 主体只作限深支持边，不跨组计数。
