# M09／D／M02 — 桌面目标滚动判断、派发与相邻失效入口

<a id="m02-scroll-evidence"></a>

[原组签名](checklist-001.md#m02-scroll-reviewed) · [物理归属](../../inventory/m09-targets/files-001.md#L28-L29) · [权威账](index.md#m02-local)。仅核 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/` 中 M02a `desktoprt.cpp:793–968,1340–1391` 与 M02b `desktoprt.h:136–143,161–163`。`Invalidate` 是同一 HWND 接口窗、紧邻 `ScrollBlt` 的普通派发入口；与滚动共用槽呈现边界及坐标交接，但不是 `ScrollBlt` 的内部调用。

- `M02a:1341` · `STDMETHODIMP CDesktopRenderTarget::CanAccelerateScroll(__out_ecount(1) bool *pfCanAccelerateScroll)`（a:1340–1391；b:161–163）：先写 `true`，取当前显示集的显示数并释放引用，再按该数准备全 `false` 的掩码并读取已启用显示。只查询启用显示的交集，遇到第二个非空交集才写 `false` 并停止；成功路径上零个或一个非空交集保留 `true`。数组准备和掩码读取的失败经 HRESULT 返回，初始输出不能当作成功资格。
- `M02a:793` · `STDMETHODIMP CDesktopRenderTarget::ScrollBlt(__in_ecount(1) const RECT *prcSource, __in_ecount(1) const RECT *prcDest)`（a:793–879；b:136–139）：源／目的宽高不一致触发 `FreAssert`，该分支没有单独的 HRESULT 返回。只对启用且呈现边界与源矩形相交的槽派发；交集只作门控，实际传入的是原源／目的矩形的副本，均减去该槽内部目标偏移。无派发时保留 `S_OK`。普通子调用失败按最近一次失败保留并继续，后续成功不覆盖；失败时若检测到显示变化则改为 `WGXERR_DISPLAYSTATEINVALID`，遇到该错误转 `NeedRecreate` 并立即收尾。注释掉的单槽断言不是生效门控。
- `M02a:890` · `STDMETHODIMP CDesktopRenderTarget::Invalidate(__in_ecount_opt(1) MilRectF const *prc)`（a:890–968；b:141–143）：有输入先与表面范围求交，不相交直接返回；空指针选完整表面范围。对每个启用槽将失效范围与槽呈现边界相交，非空交集减去该槽偏移；槽内无交集时仍派发空区域，表示发生了失效通知。与滚动的继续策略不同，子 `InvalidateRect` 首次失败经 `IFC` 停止并返回。

只作交接回链：`core/uce/drawingcontext.cpp:5924–5969` 的调用点先筛软件目标、消费资格与预计算滚动标志，再调用 `ScrollBlt`；[M13 显示掩码](m13-enabled-slots.md#m13-enabled-slots-evidence)、[M01 显示交集与失效交接](m01-hwnd-position-size.md#m01-position-size-evidence)、[M02 状态及显示变化旧键](checklist-001.md#m02-hwnd-present-properties-reviewed)只作边证。配对声明、子目标、诊断条件和前批呈现节奏均不重计。

<a id="m02-scroll-ne"></a>

- [ ] **滚动与相邻失效派发待证（M09／D／M02）**：三键为 `SourceLocated / Reviewed`（有限原生静态）。有效显示配置与掩码对应、候选生产绑定及兼容验收仍 `NeedsEvidence`；多显示交集门控、坐标交接、空失效通知及显示失效状态传播只记静态合同。本轮不追运行证据，`Confirmed`／`NotImplemented` 净增 0，四格 `NotRun`，`Stage3=GlobalLocked`。
