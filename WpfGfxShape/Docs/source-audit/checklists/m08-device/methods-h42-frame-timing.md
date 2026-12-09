# H42／R／C7：窗口目标帧时序与推进

[原队列 H42](../../plans/m08-device/queue-001.md#L42) · [逐键签名框](checklist-002.md#h42-frame-timing-review) · [局部权威账](index.md#h42-frame-timing-local) · [动态索引](../../reviews/m01-av/index.md#m08-h42-frame-timing-next)

## H42 本体：普通状态、失败与回退

| 定义键 | 位置 | 状态与可观察结果 |
| --- | --- | --- |
| H42a:1284 `STDMETHODIMP CHwDisplayRenderTarget::WaitForVBlank()` | [a:1283–1304][wait]／[b:162][decl] | 默认 `WGXERR_NO_HARDWARE_DEVICE`。缓存显示状态非负且设备非空才进入设备作用域，调用 `WaitForVBlank(0)` 一次并经 `MIL_THR`／`RRETURN` 保留设备层结果。显示状态失败时返回默认信号而非缓存 HRESULT；索引 0 不是从目标成员交换链推导出的。 |
| H42a:1314 `STDMETHODIMP_(VOID) CHwDisplayRenderTarget::AdvanceFrame(UINT uFrameNumber)` | [a:1313–1324][advance]／[b:164–166][decl] | 同一门控和设备作用域，合格时原样提交帧号一次，否则不操作。无本地 HRESULT、补帧、重试或回滚；也不等待或插入 marker。 |

- 两键均不读取渲染启用位或成员交换链，不以 `IsValid()` 为门；不写缓存显示状态、不建链、不切换软件目标。构造将缓存设为 `S_OK`，既有 Present 清理及 H46 重设有显示失效写入（`hwdisplayrt.cpp:202,489–500`／`hwhwndrt.cpp:338–347`）；故不能把仅禁用渲染、失效和没有设备视作同一状态。
- 设备边只回链 [H02 B30/M003](checklist-001.md#h02-b30) 与 [B33/M001](checklist-001.md#h02-b33)。前者无 Ex、首次探测不支持、或后续等待失败均可返回无硬件；75 ms 是首测分类，不是调用超时。后者帧号相同则不做资源处理，不同则先提交帧号，再按 `EndFrame` → `DestroyReleasedResourcesFromLastFrame` → `DestroyResources(WithDelay)`。H42 不复制设备缓存或资源状态。

## 直接调度边（不新增签名）

- **等待。** [既审 M02 合成入口](../../reviews/m02-composition/M02-F013-M033.md)转交[管理器][manager]：遮挡或无 HWND 时返回无硬件；否则只试第一个 HWND，不因失败继续查找。该 [HWND 包装][hwnd]仅在渲染启用、非 zombie 且底层目标存在时转交，否则返回无硬件。随后[桌面目标][desktop]扫描启用槽，但找到任意启用槽后实际调用的是槽 **0**，并非刚找到的索引；不重试。若绑定软件或 dummy 槽，两者均返回无硬件，推进为空操作（`swhwndrt.cpp:635–653`／`dummyrt.cpp:580–592`）。这是回退信号或既有替代目标行为，不是 H42 自动选软目标。管理器呈现前的 [WaitToPresent][pace] 是独立路径：默认 `VSyncUnsupported`，有订阅时才选 DWM 或 `WaitForTarget`；后一支可按目标时间有界请求休眠（1232–1295），不是由 H42 等待失败触发的重试。
- **推进。** [管理器 Present 的清理][cleanup]即使先前步骤失败也调用 `AdvanceFrame`；[管理器][manager]先递增帧号，再派发给各 HWND。HWND 包装仍使用自己的启用/非 zombie/底层存在门控；桌面层推进遍历全部槽，不按启用位过滤。只有实际绑定 H42 且本体门控通过才到 H02，同一设备收到相同帧号由 H02 去重；呈现失败仍走清理并不保证设备实际推进。等待和推进不是互相调用的一对，也不把遮挡或等待结果当成推进成功证明。

## 候选、去重与结转

- [候选表面入口][candidate]的等待同样在显示无效时返回无硬件、进设备 guard 后传 0；两入口均显式检查 disposed，推进另要求 `_associatedDisplayIndex` 非空。对 `WpfGfxShape/Code/WpfGfxShape` 搜索两方法的点号调用，只见对下层设备的两条边，未证 HWND/桌面调度的生产绑定。不据此判缺实现或等价；仍需 C7 的生产选路、双架构原生与托管绑定、有效配置及普通/失效/无硬件状态的实际消费证据。
- 只新增 H42a `{1284,1314}`，H42b 0；局部 known／原生静态 Reviewed 各 **18 → 20**（a 19、b 1）。既有 Present、H02、外组调用、声明、宏和候选不重计。普通显式余键 H42a `{258}`，非同责；条件步进支持留 H42。组仍 `PendingExpansion`，C7 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 唯一后继仅登记 [H46／R／C7 窗口调整尺寸与交换链重设](../../reviews/m01-av/index.md#m08-h46-resize-next)。原队列归 H46，非 H42；`Resize` 与直接助手 `UpdateFlippingChain` 是同一职责，不在本批审查或记账。

[wait]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp#L1283-L1304
[advance]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp#L1313-L1324
[decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.h#L162-L166
[manager]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/rendertargetmanager.cpp#L1034-L1099
[hwnd]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/hwndtarget.cpp#L1226-L1274
[desktop]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktoprt.cpp#L1258-L1301
[pace]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/rendertargetmanager.cpp#L669-L718
[cleanup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/rendertargetmanager.cpp#L609-L655
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L808-L828
