# Q14：双文件定义定位索引（展开中）

[切片进度](q14-expansion-progress.md) · [权威续接](../m01-av/index.md#stage2-evidence-blocker)。唯一 owner M02/C/Q14；原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`，只覆盖 F025/F026。不登记方法 ID、分母或审查结果。本页的 F025 行号是文本索引**命中处**，不一定是完整定义首行。按名称族拆搜索以减轻单文件 20 条输出截断；不能证明没有漏掉非标准拼写、分行签名、自由/局部定义。完整签名用头声明辅助，与类外源码签名实读配对，不要求逐字复读大型方法体。

## F025 `drawingcontext.cpp` 后段候选

| 范围/用途 | 命中位置（重载分行号） |
| --- | --- |
| 601–1233 基本图元与形状 | 601 DrawLine；658 DrawRectangle；736 DrawRoundedRectangle；833 DrawEllipse；886 DrawGeometry；953 GetStrokeBounds；1045 DrawShape；1157 FillOrStrokeShape；1233 FillAndStrokeShapeForBounds |
| 1302–2037 图片、位图、视频和字形 | 1302 DrawImage；1398 DrawBitmap；1522 GetClippedWorldSpaceBounds；1572 FillShapeWithBitmap；1658 DrawDrawing；1718 DrawVideo；1838 DrawBitmap；1900 DrawGlyphRun；2037 DrawDrawing |
| 2070–2640 栈操作 | 2070 PushClip；2102 PushImageEffect；2134 PushOpacityMask；2158 PushClipRect；2189 PushExactClip；2223 PushClipStackState；2263 PopClip；2295 PushOpacity；2331 / 2384 PushTransform；2432 PushTransformPostOffset；2462 PushTransformStackStateAndInvalidate；2511 PopTransform；2540 / 2588 PushGuidelineCollection；2640 PopGuidelineCollection |
| 2666–4298 图层、效果与恢复 | 2666 PushEffects；2785 PopEffects；2934 CreateAndFillLayer；3012 PushNoModificationLayer；3030 PushLayer；3556 PopLayer；3695 SetupEffectTransform；3748 CalculateEffectTextureLimits；3816 DrawEffectLayer；3895 DrawLayer；4126 PushOffset；4152 PushRenderOptions；4251 PopRenderOptions；4298 Pop |
| 4367–5493 树遍历及效果 | 4367 DrawVisualTree；4447 DrawCacheVisualTree；4531 CanUseCacheAsEffectInput；4617 DrawEffect；4737 PreSubgraph；5098 PostSubgraph；5211 PushDummyLayer；5232 PopLayerIfDummy；5266 CheckEffectSupport；5335 DetermineEffectCompositionMode；5451 DrawRectangle；5493 GetBrushRealizer |
| 5548–EOF 上下文、渲染与查询 | 5548 GetBitmapSource；5594 ChangeRenderTarget；5622 GetWorldTransform；5629 GetState；5635 Get3DBrushContext；5661 PreCompute；5721 Render3D；5856 DbgReadControlFlags；5888 Render；6047 GetUninflatedDirtyRegions；6068 GetDirtyRegionCount；6089 DrawRectangleOverlay；末括号 6112，EOF 6117 |

**本轮直接实读**：601–612 确认 DrawLine 的完整签名与起始括号；2533–2599 确认 `PushGuidelineCollection(CMilGuidelineSetDuce*)` 与 `PushGuidelineCollection(CGuidelineCollection*, bool&)` 为不同定义，对应 h:143–145 与 138–141。4294–4311、4326–4354 确认 Pop 入口及其 `DBG` / else 分支（4341–4345）；5589–5670 确认 ChangeRenderTarget、GetWorldTransform、GetState、Get3DBrushContext 的定义和 PreCompute 签名，ChangeRenderTarget 的参数宏和 5607–5614 `DBG_ANALYSIS` 同属一个定义。6040–6117 确认两个脏区查询与叠加绘制的完整签名及文件末尾。其他候选仅索引定位，未逐一实读。前段 F025:1–600 见进度页。后段条件文本索引命中的两处已核，尚不以其替代非条件宏/自由函数/局部体覆盖检查。

## F026 `drawingcontext.h` 后段（源码实读）

216–679 已实读至文件末尾；与既有 1–215 合并后完成头文件文本核读。以下类内体另列，不与 cpp 定义重复：

- 253–256 `override BOOL CDrawingContext::IsBounding()`。
- 340–345 `VOID CDrawingContext::InvalidateClipRealization()`；347–352 `VOID CDrawingContext::InvalidateTransformRealization()`。
- 375–378 `CContentBounder* CDrawingContext::GetContentBounder()`；380–383 `inline void CDrawingContext::UpdateDpiProvider(IDpiProvider* pDpiProvider)`。
- 390–396 `__out_xcount(m_renderedRegionCount) const CMilRectF* CDrawingContext::GetRenderedRegions(__out_ecount(1) UINT* renderedRegionCount) const`。
- 452–455 `virtual MilAntiAliasMode::Enum CDrawingContext::GetDefaultAntiAliasMode()`。
- 既有 197–200 `__override virtual bool CDrawingContext::IsOfType(MIL_RESOURCE_TYPE type) const`；186 的六个 `DECLARE_METERHEAP_CLEAR` 本类实例仍按共享宏来源配对，不计其他类。

其余后段方法声明用于配对：BeginFrame h:259–262、EndFrame h:264、GetCurrentVisual h:266、Begin3D/End3D h:458–463；PushTransform 新重载 h:385 不同于 h:134–136；DrawBitmap h:282–292、DrawDrawing h:106–108/294–297、DrawRectangle h:54–59/305–308、PushGuidelineCollection h:138–145 均不能按名称合并。默认参数见 h:264、272、279、315、385、411；不另计。h:324 常量、469–474 效果枚举、518–676 成员状态/内部栈与布局；h:582–591 嵌套结构为数据、无显式方法；h:644–649 `#ifdef DBG` 与 672–676 `#if DBG_ANALYSIS` 是布局支持，不计方法。

## 已复核切片与剩余

[601–1034 签名与定义边界](q14-verified-signatures-601-1034.md)已落盘并回读。补出非类成员 `GetPenAndItsBrush`（定义 1008–1034），不得漏计。该次列首筛选只提供交叉线索，不覆盖分行、缩进、局部体和宏。

F026 的实读完成，不等于双文件展开完成。[1044–1634 签名与定义边界](q14-verified-signatures-1044-1634.md)已落盘回读，确认并配对七个类外定义。[1658–2279 签名与定义边界](q14-verified-signatures-1658-2279.md)已落盘：12 个成员配对并确认边界，两个未归属空隙补读为注释。[2295–2655 签名与定义边界](q14-verified-signatures-2295-2655.md)已落盘回读：9 个成员配对及首尾核对，定义间隙已实读。[2666–4283 签名与定义边界](q14-verified-signatures-2666-4283.md)已落盘：13 个成员首尾、头反查及定义间隙，未读方法内不作覆盖。[4298–EOF 签名与定义边界](q14-verified-signatures-4298-eof.md)已落盘：25 个成员首尾、头反查与定义间隙。现有索引候选已核至 EOF；仍须用不依赖 `CDrawingContext::` 的文件级定义边界检查交叉排除遗漏（含自由函数、局部体及宏），再做双向配对、支持归类及分批。不得以本索引估算分母或领取首批。Q25/Q30/Q35 不扩审。正式门未勾、四格 NotRun、Stage3GlobalLocked。
