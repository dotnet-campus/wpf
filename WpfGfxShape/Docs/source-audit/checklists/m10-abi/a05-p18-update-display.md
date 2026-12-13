# A05-P18 显示状态更新：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p17-display-set.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p18-next)。

<a id="evidence"></a>

`A05a:400` `__success(true) HRESULT CMILFactory::UpdateDisplayState(__out_ecount(1) bool *pDisplayStateChanged, __out_ecount(1) int *pDisplayCount)`（400–503；A05b:41–44,124–135 支持）。先记是否初次初始化，再经 P17 回链获取旧集；检测状态变化后才尝试新集，成功时写计数、保存结果并在 guard 内替换缓存。未取得新集，或初次且新计数为零，则读取旧集计数。零计数使结果为 `WGXERR_DISPLAYSTATEINVALID`；到达失败块时将计数清零，根据前次结果或旧集计数更新通知，并保存失败结果。

清理标签统一写 changed、过滤预期失败的诊断、释放新旧引用；`GetCurrentDisplaySet` 的 `IFC` 早退路径不能等同于进入后续失败块，不能据此保证所有失败写 count。两 out 均无本体判空；缓存替换在 guard 内不代表所有字段访问受同一锁保护。实际宏跳转、并发可见性、调用方和失效约束继续待证。

K1 `BitmapRenderTargetExports.cs:38,335–336` 槽 3 直接返回 `NotImplemented`，所读本体不写 changed/count，不执行原更新状态机；有效选路、BOOL 布局及其他入口未证，归 [A05-NE01](a05-p11-create-factory.md#a05-ne01)。**+0 定位／+1 有限静态 Reviewed**，不重计 P17；原待证、`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:202` 能力查询单签名有限审查，限 A05a:202–241、A05b:47–51,135；P17/P18 仅作状态回链。K1 限槽 4 及直接 `ChannelGraphicsCapabilities.Query` 的输出与降级边，不结转其他原键。
