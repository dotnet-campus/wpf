# H42／R／C7：窗口目标清屏与 3D 会话交接

[队列 H42](../../plans/m08-device/queue-001.md#L42) · [签名框](checklist-002.md#h42-clear-3d-review) · [权威账](index.md#h42-clear-3d-local) · [动态入口](../../reviews/m01-av/index.md#m08-h42-clear-3d-next)

只审同一 `CHwDisplayRenderTarget` 的三个原生入口。H42a＝[`hwdisplayrt.cpp`][a]，H42b＝[`hwdisplayrt.h`][b]；键取函数名行，头文件三处仅配对声明。

| 定义键 | 位置 | 入口门控、结果与状态 |
| --- | --- | --- |
| H42a:277 `STDMETHODIMP CHwDisplayRenderTarget::Clear(const MilColorF *, const CAliasedClip *)` | [a:276–295][a]／[b:122–125][b] | 初值 `S_OK`；`AssertNoDeviceEntry` 只作入口诊断。禁用时不转交、不更新标记；启用时两可空参数原样交基类，`IFC` 保留结果并在失败时跳过 `DbgSetValidContents`；非失败才走标记，经 `RRETURN` 返回。 |
| H42a:306 `STDMETHODIMP CHwDisplayRenderTarget::Begin3D(MilRectF const &, MilAntiAliasMode::Enum, bool, FLOAT)` | [a:305–324][ab]／b:127–132 | 同一入口诊断及渲染开关；禁用直接 `S_OK`，不建会话。启用限定名转交四个参数，直接 `return hr`，本层不写内容标记。 |
| H42a:334 `STDMETHODIMP CHwDisplayRenderTarget::End3D()` | [a:333–348][ae]／b:134–135 | 同一诊断和开关；启用直接返回基类结果，本层不写标记。禁用返回 `S_OK`，不会执行基类退出或恢复边界；不能从返回值推断已退出。 |

## 同一次目标状态交接

- **调用方。** [桌面目标][desktop]先断言 `Ready` 再转 meta。[meta Clear][mc]借用迭代目标、传颜色及调整后的裁剪；启用累计时在非失败返回后更新自己的有效内容边界，并非 H42 内容标记。[meta Begin3D][mb]调整边界后派发；若后续槽失败，对先前成功范围内仍启用的槽调用 `End3D`，忽略回退结果，且不把子目标非失败等同于已建立会话。[meta End3D][me]遍历启用槽，用 `MIL_THR_SECONDARY` 收集结果，不因一次失败停止派发。仅当槽绑定 H42 才形成这些边；槽启用、H42 渲染开关、目标 `IsValid` 和基类会话位是不同判据。[绘制上下文][dc]也有自己的 `In3D`，目标 Begin 非失败后置位，End 先清本地位再转交。
- **清颜色与内容标记。** [基类 Clear][sc]取得设备作用域；无效目标、空颜色或无裁剪交集均无颜色提交，仍可非失败返回，H42 仍可设置 [DBG 标记][dbg]（非 DBG 为空体）。有交集时先绑定目标，再设裁剪，最后 `Clear(0, NULL, D3DCLEAR_TARGET, color, 0, 0)`；颜色按目标格式选是否预乘。裁剪用当前 `m_rcBounds`，[绑定][bind]按 `m_fIn3D` 选普通面或 3D 面，因此清颜色入口不等于只允许会话外执行，也不等于 Begin 内清深度。无颜色提交与标记、实际写入和成功呈现不可互推；禁用或失败不重置旧标记。
- **进入 3D。** [基类 Begin][sb]在已进入时拒绝嵌套且不覆盖保存边界；否则先保存 `m_rcBoundsPre3D`，再求交并更新当前边界。有交集才进入[准备路径][si]取得设备作用域；无效目标把边界置空并返回非失败。[深度准备][sz]先绑定 3D 面、设当前裁剪，再按请求准备深度并用 `D3DCLEAR_ZBUFFER` 清到 `rZ`。准备遇显存不足且请求了多重采样时尝试降到无多重采样；在走到不同表面的复制分支时，从普通面拷入 3D 面。Begin 按准备结果处理：失败恢复原边界；非失败才置 `m_fIn3D`，即使交集为空。降级成功且实际级别不同才记录多重采样失败。这里只证会话位和边界，不把失败恢复等同于回滚所有设备状态。
- **退出并恢复普通边界。** [基类 End][se]拒绝无活动会话；活动会话仅在边界非空且 3D 面不同于普通面时取得设备作用域并反向复制。进入公共清理后，即使复制失败仍清 `m_fIn3D`、恢复 `m_rcBoundsPre3D`，没有在这里清深度启用位，也没有显式重新绑定普通面。后续普通 `Clear` 的绑定选择才按已退出的位走普通面。上述是同一目标的条件顺序，不是运行轨迹，也不假定三次独立入口的渲染开关恒定。

## 去重、映射与余项

- 已有设备边仅回链：[H02 B03 多重采样](checklist-001.md#h02-b03)、[B08 目标绑定](checklist-001.md#h02-b08)、[B09 深度绑定](checklist-001.md#h02-b09)、[B10 裁剪](checklist-001.md#h02-b10)、[B12 清屏提交](checklist-001.md#h02-b12)、[B21 矩形复制](checklist-001.md#h02-b21)。基类、meta、作用域宏、诊断内联、配对声明、候选及既审[绘制](methods-h42-draw-dispatch.md)等十五键均不重计。
- 候选只比对 `Direct3D9SurfaceRenderTarget.cs` 的 [Clear][cc]、[Begin3D][cb]、[End3D][ce]：也有禁用返回、空边界进入和恢复边界次序；但 Clear 的 `_hasValidContents` 不是原生仅 `DBG` 的标记，Begin 有可选委托及资源存在性门，End 的 `finally` 另清 `_isActiveDepthBufferEnabled`。保留 C7 `NeedsEvidence`：需生产调用槽／实际候选绑定、x86/x64 原生与托管签名、有效 DBG／步进配置，以及同次门控、空边界、失败后恢复和标记消费的实际证据；不判等价或缺实现。
- 新增仅 H42a `{277,306,334}`，H42b 0；局部 known／原生静态 Reviewed 各 **15 → 18**（a 17、b 1）。普通显式余键仅 H42a `{258,1284,1314}`；下一主要职责仅登记窗口目标帧时序／步进 `WaitForVBlank` 与 `AdvanceFrame`（`{1284,1314}`），接口及条件步进支持不领。H42 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组及三个子门、子域、模块和全局门不变，四格 `NotRun`，`Stage3=GlobalLocked`。

[a]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp#L276-L295
[ab]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp#L305-L324
[ae]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp#L333-L348
[b]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.h#L122-L135
[dbg]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.h#L207-L220
[desktop]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktoprt.cpp#L552-L591
[mc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L382-L434
[mb]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L454-L523
[me]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L536-L554
[dc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/drawingcontext.cpp#L307-L350
[sc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L116-L200
[sb]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L210-L285
[sz]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L294-L351
[si]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L361-L438
[se]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L447-L501
[bind]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L3090-L3125
[cc]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L4537-L4577
[cb]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L4096-L4152
[ce]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L4154-L4193
