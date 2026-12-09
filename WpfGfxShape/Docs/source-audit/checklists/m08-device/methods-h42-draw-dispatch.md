# H42／R／C7：窗口目标六个普通绘制入口派发

[物理账](../../inventory/m08-device/files-001.md#L67-L68) · [原队列](../../plans/m08-device/queue-001.md#L42) · [逐键签名框](checklist-002.md#h42-draw-dispatch-review) · [权威局部账](index.md#h42-draw-dispatch-local) · [动态入口](../../reviews/m01-av/index.md#m08-h42-draw-next)

H42a＝[`hwdisplayrt.cpp`][a]，H42b＝[`hwdisplayrt.h`][b]。同一包核六个入口的门控、同次目标状态和直接调用边；键取函数名行。H68 表面基类、H02 设备、H46 窗口子类、meta 调用方、候选及宏只取接缝，不开组、不计键。

<a id="h42-draw-common"></a>

## 共用合同：同一次请求的顺序

1. **调用方与目标身份。** [`desktoprt.cpp` 424–448][desktop] 将硬件显示目标赋给 `pInternalRT`（另一支为软件目标），元数据持引用；[`metaiterator.cpp` 191–207][iterator] 对启用项先做设备调整，成功才借出该槽，不另加引用。下表六条 meta 虚调用，只有在槽绑定到此硬件窗口目标时才接到 H42；meta 的迭代启用位不是 H42 的 `m_fEnableRendering`。各调用点用 `IFC`，失败停止后续迭代并进入各自清理，不凭接口名证明生产选路。
2. **入口门控。** 六体均先设 `hr = S_OK`，再执行 `AssertNoDeviceEntry`，随后读取 `m_fEnableRendering`。设备宏检查入口诊断及未进入设备，不是 H42 取得绘制设备作用域，也不是 HRESULT 门；见 [`d3ddevice.h` 213–224][device]。禁用时跳过基类与内容标记，返回 `S_OK`，不读绘制输入或返回缓存显示错误。启用时按原参限定名调用 `CHwSurfaceRenderTarget`；不是再次虚派发同名入口，无本地引用移交或资源清理。表面层或其内部助手取得设备／使用上下文作用域；H42 入口不直接验链或调用 `Present`。
3. **返回和内容状态。** [`IFC`／`IFGOTO`][ifc] 将调用结果经 `THR` 存入 `hr`，`FAILED(hr)` 跳转 `Cleanup`，跳过 `DbgSetValidContents`；非失败才标记。`RRETURN` 诊断检查后返回该值，不把非 `S_OK` 的成功值改成 `S_OK`（[宏 242–243、304–313][ret]）；也不把异常诊断当成正常返回合同。两条未标记路径均不清除既有标记。H42b:207–220 的 `DBG` 分支写 `m_fDbgInvalidContents = TRUE`（名称虽为 Invalid，勿倒读），非 `DBG` 为空体。标记只说明基类返回非失败，不证明画过像素：如 Bitmap 的目标不可用、Mesh3D 的空边界都可无绘制成功。标记不是脏区登记、链有效位、渲染开关或呈现结果。
4. **目标状态的生产／消费边。** 既审[生命周期](methods-h42-display-target-create.md)和[失效状态](methods-h42-invalidation.md)只回链：建立时内容标记清除，零尺寸禁止绘制；[H46 重设接缝 281–354][resize] 零尺寸禁用，建链／借后备缓冲的失败路径可禁用，正常路径方启用；清失效矩形失败直接退出，不将该边混同为开关更新。退出 H42 绘制失败不自行改开关或缓存 HRESULT；[既审 Present](checklist-002.md#h42-present-caller) 在准备实际呈现且链非空后才读取 DBG 内容标记（a:398–423），自身失败路径另行禁用渲染（a:479–501）。不可从绘制返回码推断提交、遮挡或资源回收。

<a id="h42-draw-keys"></a>

## 逐键实证

所有键均适用[同次共用合同](#h42-draw-common)。定义范围含 `STDMETHODIMP`；声明只是配对。`meta` 为 `CMetaRenderTarget`，`surf` 为 H68 `hwsurfrt.cpp`，`候选` 为 `Direct3D9SurfaceRenderTarget.cs` 的同名委托入口，只定位形状，不认定绑定。

| 新增键／完整签名 | 定义／配对声明 | 直接调用边与本键差异 | 候选定位 |
|---|---|---|---|
| H42a:1079 `STDMETHODIMP CHwDisplayRenderTarget::DrawBitmap(CContextState *, IWGXBitmapSource *, IMILEffectList *)` | a:1078–1102／b:78–82 | [meta:650–656][m1] → 原参交基类 a:1091–1095 → [surf:516–545][s1] 取设备作用域再查 `IsValid()`；不可用直接清理，可在未取画刷时成功返回。 | [919][c1] |
| H42a:1112 `STDMETHODIMP CHwDisplayRenderTarget::DrawMesh3D(CContextState *, BrushContext *, CMILMesh3D *, CMILShader *, IMILEffectList *)` | a:1111–1139／b:84–90 | [meta:723–736][m2] → 原参交基类 a:1126–1132 → [surf:661–706][s2] 有 3D 会话断言，在设备作用域内因空边界或禁用 3D 提前退出，`IsValid()` 在此为断言，不是 Bitmap 式运行分支。H42 不建立或结束会话。 | [1263][c2] |
| H42a:1149 `STDMETHODIMP CHwDisplayRenderTarget::DrawPath(CContextState *, BrushContext *, IShapeData *, CPlainPen *, CBrushRealizer *, CBrushRealizer *)` | a:1148–1178／b:92–99 | [meta:800–821][m3] → 形状、笔及两画刷原参交基类 a:1164–1171 → [surf:1444–1463][s3] 由基类取 `WorldToDevice` 交 `DrawPathInternal`；[助手:1298–1326][si] 才进入设备作用域并验目标。 | [1970][c3] |
| H42a:1188 `STDMETHODIMP CHwDisplayRenderTarget::DrawInfinitePath(CContextState *, BrushContext *, CBrushRealizer *)` | a:1187–1211／b:101–105 | [meta:878–891][m4] → 原参交基类 a:1200–1204 → [surf:1473–1498][s4] 用当前 `m_rcBounds` 造形，传空变换、笔和描边给同一[助手][si]，不经 H42 的 `DrawPath`。 | [2213][c4] |
| H42a:1222 `STDMETHODIMP CHwDisplayRenderTarget::DrawGlyphs(DrawGlyphsParameters &)` | a:1221–1239／b:107–109 | [meta:1006–1021][m5] 先调整边界再传 `pars`、清理时恢复 → a:1232 原引用交基类 → [surf:1941–1968][s5] 进入设备作用域、验目标后才查硬件文字能力；H42 不复制参数或挑选 painter。 | [3232][c5] |
| H42a:1250 `STDMETHODIMP CHwDisplayRenderTarget::DrawVideo(CContextState *, IAVSurfaceRenderer *, IWGXBitmapSource *, IMILEffectList *)` | a:1249–1274／b:111–116 | [meta:1529–1549][m6] → a:1263–1267 同传渲染器与位图槽；正文无注释所称的直接后备缓冲分支。位图／渲染器选择及配对清理由 [surf:2801–2876][s6] 执行；其位图调用限定到表面基类，不触发 H42 `DrawBitmap` 的第二次标记。无位图可成功退出，仍非实际绘制证明。 | [3554][c6] |

## 映射、去重与待证

- 候选定位仅限 `WpfGfxShape/Code/WpfGfxShape/Core` 的六个同名委托入口及[共用助手 3711–3733][cc]。助手先检查已处置，再按禁用返回零；启用时在助手内取得设备／使用上下文作用域、调用委托，并在结果非负后更新 `_hasValidContents`。原生 H42 不在本层取得这些绘制作用域，且内容标记仅 `DBG` 有体。候选文本可比对门控与结果顺序，不足以证明生产选中这些重载、委托对端、状态消费或等价；不判缺实现。C7 待证仍归 H42：需逐键补生产调用方到实际重载／委托的绑定、x86/x64 原生槽与托管签名、有效 DBG／步进配置，以及同次禁用、非失败无绘制、失败三路的实际返回与标记消费；不启动取证。
- 仅新增 H42a `{1079,1112,1149,1188,1222,1250}`，H42b 0；既审[呈现](checklist-002.md#h42-present-caller)、[生命周期](methods-h42-display-target-create.md)和[失效](methods-h42-invalidation.md)九键只回链。局部 known／原生静态 Reviewed 各 **9 → 15**（a 14、b 1）。诊断内联、配对声明、继承定义、宏、候选和跨组边不增账。
- 普通显式余键 H42a `{258,277,306,334,1284,1314}`，H42b 无；余键只定位，不审。`Clear`／3D 会话、帧时序、接口及步进余项均未在本批领取；排程只见动态入口。H42 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`；组及三个子门、子域、模块及全局门不变，四格 `NotRun`，`Stage3=GlobalLocked`。

[a]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp
[b]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.h
[desktop]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktoprt.cpp#L424-L448
[iterator]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metaiterator.cpp#L191-L207
[device]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L213-L224
[ifc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L507-L515
[ret]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L242-L313
[resize]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwhwndrt.cpp#L281-L354
[m1]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L650-L656
[m2]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L723-L736
[m3]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L800-L821
[m4]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L878-L891
[m5]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L1006-L1021
[m6]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L1529-L1549
[s1]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L516-L545
[s2]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L661-L706
[s3]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L1444-L1463
[s4]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L1473-L1498
[s5]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L1941-L1968
[s6]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L2801-L2876
[si]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L1298-L1326
[c1]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L919
[c2]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L1263
[c3]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L1970
[c4]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L2213
[c5]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L3232
[c6]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L3554
[cc]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L3711-L3733
