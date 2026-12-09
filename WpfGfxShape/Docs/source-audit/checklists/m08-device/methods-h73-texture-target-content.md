# M08 H73 普通纹理渲染目标：绘制、内容失效与位图缓存刷新

<a id="h73-texture-target-content-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h73-lifetime)领取 [H73／R／C7](../../plans/m08-device/queue-001.md#L73)，只审 [H73a／H73b](../../inventory/m08-device/files-002.md#L70-L71) 中 `CHwTextureRenderTarget` 的普通显式定义余项。沿同一绘制→内容状态→导出链收尾本类的直接入口；不展开基类、缓存、设备或消费者的所属包。勾选仅指原生有限静态 `SourceLocated / Reviewed`；定义首行沿用前片物理键约定。

## 绘制：先标记，后转发

下列七条统一先把 `m_fInvalidContents` 置 `true`，再原样传参给 `CHwSurfaceRenderTarget` 的同名方法，以 `RRETURN` 返回基类结果。不检查是否真正改写像素，不因失败或空操作回滚标记，不在此处即时刷新、释放或替换设备位图。

- [x] H73a:593 · [`HRESULT DrawBitmap(CContextState *, IWGXBitmapSource *, IMILEffectList *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L592-L604) · h80–84；转交位图及可选效果。
- [x] H73a:607 · [`HRESULT DrawMesh3D(CContextState *, BrushContext *, CMILMesh3D *, CMILShader *, IMILEffectList *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L606-L622) · h86–92；转交网格、可选画刷上下文、着色器及效果。
- [x] H73a:625 · [`HRESULT DrawPath(CContextState *, BrushContext *, IShapeData *, CPlainPen *, CBrushRealizer *, CBrushRealizer *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L624-L642) · h94–101；转交形状、画笔、描边及填充实现器。
- [x] H73a:645 · [`HRESULT DrawInfinitePath(CContextState *, BrushContext *, CBrushRealizer *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L644-L656) · h103–107；直接转发无限路径，不在派生层合成普通形状。
- [x] H73a:659 · [`HRESULT ComposeEffect(CContextState *, CMILMatrix *, CMilEffectDuce *, UINT, UINT, IMILRenderTargetBitmap *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L658-L677) · h109–116；转交缩放、效果、宽高及可选隐式输入，也标内容失效。
- [x] H73a:680 · [`HRESULT DrawGlyphs(DrawGlyphsParameters &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L679-L686) · h118–120；参数按原引用送入基类。
- [x] H73a:689 · [`HRESULT DrawVideo(CContextState *, IAVSurfaceRenderer *, IWGXBitmapSource *, IMILEffectList *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L688-L702) · h122–127；可选渲染器、位图源和效果照传，本层不选择视频后端。

## 位图出口：首次建立与复用刷新

- [x] H73a:434 · [`HRESULT GetBitmap(IWGXBitmap ** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L433-L520) · h171–173。矩形固定为全表面 `(0,0,width,height)`。首次在设备作用域创建同尺寸／格式的 `CDeviceBitmap`，要求缓存条目存在（`fSetResourceRequired=true`），为现有显存纹理建立色源，再以空共享句柄注册到位图。三类临时引用在共同出口归还；首错在发布前跳清理，本层不预清调用者输出、不提交位图成员、不清失效标志。成功先 `AddUpdateRect`，清标记并接管局部位图引用；已缓存且失效时只再报一次全表面更新并清标志，干净时不报。每次成功返回同一缓存对象的一份新引用。本体没有另行 `IsValid` 检查；复用刷新不走首次创建的设备作用域。
- [x] H73a:534 · [`HRESULT GetCacheableBitmapSource(IWGXBitmapSource ** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L533-L539) · h167–169；直接返回 `GetBitmapSource` 的结果，不复制像素、创建第二对象或追加引用。
- [x] H73a:549 · [`HRESULT GetBitmapSource(IWGXBitmapSource ** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L548-L565) · h163–165；局部 `IWGXBitmap*` 先置空，`GetBitmap` 成功后移交其引用并清局部；失败走共同归还出口，无调用者输出写入。

直接边（不计入 H73）：[色源创建边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitmapCache.cpp#L924-L952)成功后缓存持另一引用；[位图注册边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/bitmapofdevicebitmaps.cpp#L199-L232)可因分配失败返回，先于 H73 位图成员提交。[`AddUpdateRect`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/bitmapofdevicebitmaps.cpp#L249-L310)更新脏矩形及有效区域的账，不同步复制像素；不返回 HRESULT，不能把 H73 清标志等同于下游更新无失败或所有消费者已刷新。

## 同类直接入口收尾：不设置派生内容失效标志

- [x] H73a:237 · [`HRESULT HrFindInterface(REFIID, void **)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L236-L259) · h71–74；空输出地址返回 `E_INVALIDARG`，位图目标 IID 返回相应子对象指针及 `S_OK`，其余转给基类。本钩子不自行 `AddRef`，不等同于完整 COM 查询。
- [x] H73a:365 · [`void GetBounds(MilRectF * const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L364-L370) · h133–135；仅转发边界输出，无本地边界计算。
- [x] H73a:380 · [`HRESULT Clear(const MilColorF *, const CAliasedClip *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L379-L386) · h137–140；原样转交颜色和裁剪并返回结果，不设本层失效标志。不能由此推导不改像素；[基类](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L116-L200)在有效、非空颜色且裁剪相交时可实际清目标。
- [x] H73a:396 · [`HRESULT Begin3D(const MilRectF &, MilAntiAliasMode::Enum, bool, FLOAT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L395-L404) · h142–147；边界、抗锯齿及 Z 参数照传，不在本层建立额外缓存状态。
- [x] H73a:414 · [`HRESULT End3D()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L413-L418) · h149；无额外条件直接转发；[基类](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L447-L501)可能回拷 3D 表面并恢复边界，本层不依据回拷结果另设失效标志。
- [x] H73a:575 · [`HRESULT GetNumQueuedPresents(UINT *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L574-L582) · h175–177；只转发输出及 HRESULT；[直接基类](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L2765-L2786)在有设备且目标有效时进设备作用域查询，否则写零。

## 边界核对与 C7 候选

- H73a 余键为 `237, 365, 380, 396, 414, 434, 534, 549, 575, 593, 607, 625, 645, 659, 680, 689`；与[前片七键](methods-h73-texture-target-lifetime.md#h73-texture-target-lifetime-review) `26, 94, 151, 176, 212, 225, 270` 互斥，并集覆盖 CPP 至 704 行的类自有普通显式定义。[H73b](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.h#L22-L186)只有配对方法声明，无普通显式函数体。`MtExtern`／`MtDefine`、分配宏、[COM 宏的三条内部转发](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/milcom.h#L53-L57)、步进渲染条件支持、字段、继承及隐式成员不入本地普通账。
- [候选绘制入口](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L202-L257)和[公用失效步骤](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L500-L515)先置目标标记，并立即把已有位图包装的 `HasValidContents` 置假，然后转发；这多于原生本层单标记。候选纹理目标未见直接 `ComposeEffect`，但[候选表面目标](../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L2215)有该名入口，实际是否旁路纹理目标及其缓存状态尚待证；不判缺实现。[候选基础转发](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L160-L200)有处置守卫；`FindInterface` 直接交给表面目标，形状不同于原生派生层特判 IID。
- [候选位图出口](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L423-L498)预清输出并拒绝无效纹理；首次保留现有纹理并交给可注入工厂，失败按可见 HRESULT／异常分支归还临时包装。复用时清标志并调用 [`ValidateContents`](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L9-L65)，每次成功取得包装引用；这些出口不建原生必需色源缓存，也没有全幅 `AddUpdateRect` 的可见对应。布尔状态恢复不能证明脏区或有效区域传播等价。
- `NeedsEvidence`：有效配置／宏支持、生产绘制和效果委托、只有 `Clear` 或 3D 回拷时的实际缓存消费、设备丢失及首次缓存失败的引用／输出、更新区域在实际消费者的传播、C7 完整映射与验收。仅静态证据：组及子门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h73-texture-target-content-local)。
