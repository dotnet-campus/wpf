# M09／D／M02 — 普通渲染与呈现派发

<a id="m02-render-present-evidence"></a>

[物理归属](../../inventory/m09-targets/files-001.md#L28-L29) · [原组签名](checklist-001.md#m02-render-present-reviewed) · [权威账](index.md#m02-local)。`a`、`b` 分别是 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktoprt.cpp`、`desktoprt.h`。本轮只核四个普通入口；`Present` 内部的 `DBG` 分支属于同一定义，不计新键。五个独立的 `#if DBG` 绘制转发不并入：它们另有条件边界及绘制调用合同，且四键加五键超过普通有限批上限。

## 逐键静态证据

- **`M02a:552` `Clear`（a:551–560 ↔ b:116–119）。** `Ready` 是断言，不是本层 HRESULT 校验。可空颜色和裁剪指针原样转给 `CMetaRenderTarget::Clear`，原样返回；本层不写入裁剪、不更新槽内容边界。基类按启用槽派发，局部复制传入裁剪（空指针采用默认无裁剪），失败即停；开启累积时，子调用非失败后才为该槽更新有效内容边界；无启用槽返回 `S_OK`。见 [M13 Clear](m13-drawing-dispatch.md)。
- **`M02a:572` `Begin3D`（a:571–582 ↔ b:121–126）。** 同一 `Ready` 断言；边界引用、抗锯齿模式、Z 缓冲开关和 Z 值不经改写地传给 M13，本层不记成功槽也不另做失败回收。基类无启用槽返回 `S_OK`；有槽时以调整后的边界逐槽开始。发生失败时仅尝试结束此前已成功范围内仍启用的槽，收尾结果不覆盖原失败。见 [M13 3D 配对](m13-3d-dispatch.md#m13-3d-dispatch-evidence)。
- **`M02a:585` `End3D`（a:584–591 ↔ b:128–129）。** 无参，`Ready` 断言后直接返回 M13 结果；本层不检查 Begin 配对或记录。本页回链的基类行为是访问当时启用的全部槽，遇失败继续并保留首败；全禁用或全部非失败时返回 `S_OK`。不能用这一首败规则解释下方 `Present` 的最近失败规则。
- **`M02a:605` `Present`（a:605–785 ↔ b:133–134）。** 无参，矩形取 `m_rcSurfaceBounds`（a:605–635）；`Ready` 是断言。只呈现启用且与本地槽呈现边界相交的槽，以负槽偏移换算坐标；有效内容包含关系仅在累积模式下断言（a:639–666）。普通失败继续，保留最近的失败；失败后检测到显示变更则改为 `WGXERR_DISPLAYSTATEINVALID`，该码（含子目标直接返回）使其进入 `NeedRecreate` 并停止扫槽。遮挡仅在累计结果仍为成功时提升为 `S_PRESENT_OCCLUDED`，不覆盖失败（a:668–701）。清理先按需更新帧计数；若非 `NeedRecreate`，对全部启用槽清失效矩形，即便该槽本次未呈现，清理结果不改主返回。零个相交槽亦走清理；最终 `RRETURN1` 允许遮挡成功码（a:756–785）。
- **`Present` 的内联调试分支（同键）。** 有请求时打开内存监控并清标记；子呈现非失败且启用清屏标签时，暂时关闭原先开启的步进标签，尝试清屏、忽略结果并恢复标签；正常走完循环后才翻转清屏颜色，显示失效直接跳转清理时不翻转（a:611–621、633–635、702–754）。此处不推实际配置是否启用这些分支。

## 共享边界与待证

前三键不新持有引用、不加锁、不截获基类 HRESULT；呈现同步使用既有槽及借用的 HWND 目标，依赖启用槽在调用时有效，不由此推定线程安全或设备寿命保证。M13 派发、已审 `TransitionToState`、[M01 派生呈现](m01-hwnd-position-size.md#m01-hwnd-present-evidence)和子目标只回链，不另计定义。静态控制流证据仅适用于所读源码，不证明候选映射或行为等价。

<a id="m02-render-present-ne"></a>

- [ ] **M02-NE：普通派发的生产绑定与兼容验收。** 四键 `source=SourceLocated`、`review=Reviewed`（有限原生静态），`mapping=NeedsEvidence`、`finding=NeedsEvidence`。另获授权后核对生产工厂、HWND／聚合接口与双架构有效配置，区分基类和派生层的呈现结果；验收覆盖空或禁用槽、清除局部裁剪、3D 部分开始失败及收尾、呈现坐标转换、普通失败与遮挡的顺序、显示失效跳过失效矩形清理。未判 `Equivalent`、`Confirmed` 或 `NotImplemented`；既有待证保留，四格 `NotRun`，`Stage3=GlobalLocked`。
