# H06：Paint 混合、画刷与绘制状态／InspectBrush

有限静态证据；owner M08/H06。a/b = `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphpainter.cpp` / `.h`（[物理账](../../inventory/m08-device/files-001.md#L24-L25)）。[入口分片](h06-painter-entry.md)独立保留；设备状态、刷实现及模板仅记直接边。

## Paint a:99–145（分片，不结转 a:44）

- a:99 只在推荐模式为 `ClearType` 且目标支持时选 ClearType；否则走灰度。a:105 先 `IFC(InspectBrush(...))`，成功后按颜色源槽是否为空分纯色／纹理。纯色转换后的 alpha 为零即以成功跳到 `Cleanup`，不设本片绘制状态、不进循环；`flAlphaScale == 1` 是断言，不是运行时补偿（a:107–117）。

| 分支 | `sc_pfnDrawRectangle_` 后缀 | 设备状态设置及输入 |
| --- | --- | --- |
| 纯色 ClearType，PS 2.0 可用／不可用（a:119–125） | `CVertM1_CT_1Pass`／`CVertM3_1Pass` | `SetRenderState_Text_ClearType_SolidBrush`；颜色、gamma 索引 |
| 纯色灰度（a:127–130） | `CVertM1_1Pass` | `SetRenderState_Text_GreyScale_SolidBrush`；颜色、gamma 索引 |
| 纹理 ClearType（a:135–138） | `CVertBM_3Pass` | `SetRenderState_Text_ClearType_TextureBrush`；gamma 索引、`flAlphaScale` |
| 纹理灰度（a:140–143） | `CVertBM_1Pass` | `SetRenderState_Text_GreyScale_TextureBrush`；gamma 索引、`flAlphaScale` |

- 各分支先保存成员函数指针，再用 `IFC` 设状态；刷检查或状态调用的失败均直达 a:219–221 返回，未到循环或绘制提交。PS 2.0 能力只参与纯色 ClearType 分派（`core/hw/d3drenderstate.h:538`）；四个状态调用的定义入口见 `core/hw/d3drenderstate.cpp:1691,1782,1824,1909`，不复核其内部状态或计键。a:681–687 的五个指针初始化在 `#ifndef _PREFIX_` 下，分别指向 `TDrawRectangle` 的相应顶点类型及 `CRenderFan1Pass`／`CRenderFan3Pass`；这里只确认选路与绑定，不结转模板、实例或条件支持项，也不推断实际配置。

## 完整定义：InspectBrush（1 项）

- H06a `HRESULT CD3DGlyphRunPainter::InspectBrush(DrawGlyphsParameters &pars, MilPixelFormat::Enum fmtTargetSurface)`（a:312–391，名行键 **313**；b:112–115 仅声明）。初始化 `S_OK` 与 `fUseBorder = FALSE`；借用已经实现的画刷，显式不将 NULL 变成透明刷，非空靠断言（a:318–324）。`BrushSolid` 将 scRGB 浮点色转换成 sRGB 字节色写 `m_data.color`，不取纹理颜色源，直接结束分支（a:326–334）。
- `BrushBitmap` 以 `HasSourceClip()` 决定是否强制边框；请求边框时只断言设备支持及裁剪覆盖整个源，不新增 HRESULT 分支，然后显式落入默认路径（a:336–352）。默认路径重解释 2D `WorldToDevice` 为 BaseSampling→Device，以目标格式、允许回退标志和 `pars.rcBounds.Device()` 建硬件画刷采样上下文（a:358–369）；该标志不等同于调用方已执行软件回退。
- 原颜色源槽必须为空（断言）。先派生到 `m_data.m_pHwColorSource`，成功才 `Realize()`，两步各自 `IFC`；再按需要 `ForceBorder()`，最后取 Device→Texture UV 变换写 `xfBrushRT`（a:371–385）。任何 `IFC` 失败经 a:389–391 传回本状态，不继续设置边框或变换；本体不清颜色源槽，若已经取得引用则由已计 H06 析构归还（a:29–32）。无局部条件编译包围；`MIL_FORCEINLINE` 与配对声明不另计。未定位既有独立 methodId，不新造。

## 结转边界与待证

- 只新增 H06a `{313}`，与 a `{24,29,238,275,396}`、b `{92,93,94}` 互斥。本片不计 `Paint` a:44；该键只在 [a:151–221 循环与收尾批](h06-painter-loop.md)合并全体分片后结转。
- 托管候选（未运行）：在 `WpfGfxShape/Code` 按 `InspectBrush|SetRenderState_Text_|CanDrawTextUsingPS20|DeriveHWTexturedColorSource` 未命中；`Direct3D9SurfaceRenderTarget.cs:3276–3305` 可见硬件画刷实现委托和 ClearType 双条件，但绘制仍交 `PaintRealization`；:3318–3341 生产入口将目标支持传给 `CreateHardwareRenderer`，后由 renderer 绘制并释放。尚未证明绑定后的纯色零 alpha、PS 2.0 分派、纹理透明度与边框／采样范围、失败退出及引用释放顺序等价，不能据检索判缺实现。
- 待有效配置、x86/x64 ABI 与 HRESULT／所有权映射，验收区分纯色零 alpha、ClearType 能力组合、位图有／无源裁剪、派生／实现／状态设置分别失败。仅静态证据，不新增确认问题。
