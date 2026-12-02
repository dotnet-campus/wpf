# M03 类级静态进度（轻量）

[方法权威汇总](index.md#m03-stage2-summary) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。按原类型及其定义归属记状态，不从方法数折算。已完成 = 本类显式本体静态对账已闭环，不是正式验收；部分 = 有已审本体但仍有未入账定义；未知 = 未作整类归属对账，不等于已有方法未审。

| 口径 | 原类型/范围 | 状态与证据 |
|---|---|---|
| hand-written | Q18 `CMilD3DImageDuce` | **已完成**。[签名/证据](methods-q18.md#q18-class)：头内声明与十个外置定义配齐，另有两内联、六个类内分配宏实例；原 WpfGfx 限域类限定名搜索无额外本体。工厂、包分派、基类及候选不属于本类；无生成成员待回挂。 |
| hand-written | Q19 `CMilDashStyleDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q19-dash-style.md)与 [Q51 三成员](../../reviews/m03-resources/q51-visual-cache-dash.md)均对账。 |
| hand-written | Q21 `CDeviceAlignedIntermediateRealizer` | **已完成**。[组账](../../reviews/m03-resources/q21-device-aligned.md)：F040 五声明与 F039 五定义一一配对；原 WpfGfx 限域类限定名搜索无其他本体；基类和调用者不重计，无生成成员待回挂。 |
| hand-written | Q22 `CMilDiffuseMaterialDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q22-diffuse-material.md)及 [Q51 生成三成员](../../reviews/m03-resources/q51-surface-materials.md)已对账；布局归 Q20/F038。 |
| hand-written | Q23 `CMilDirectionalLightDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q23-directional-light.md)与 [Q51 四生成成员](../../reviews/m03-resources/q51-model-group-lights.md)均已对账；布局归 Q20/F038。 |
| hand-written | Q24 `CMilSlaveDoubleBufferedBitmap` | **已完成**。[组账](../../reviews/m03-resources/q24-double-buffered-bitmap.md)已闭合 F045/F046；头/实现逐条配对，原 WpfGfx 类限定名无其他本体，无生成成员回挂。 |
| hand-written | Q25 `CMilDrawingDuce` | **已完成**。[组账](../../reviews/m03-resources/q25-drawing.md)已闭合 F047；纯虚 Draw 与派生本体不计入此类，未见生成成员回挂。 |
| hand-written | Q26 `CMilDrawingBrushDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q26-drawing-brush.md)及 [Q51 三成员](../../reviews/m03-resources/q51-image-drawing-brush-members.md)均已对账，布局归 Q20/F038。 |
| hand-written | Q27 `CMilDrawingGroupDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q27-drawing-group.md)与 [Q51 四成员](../../reviews/m03-resources/q51-tail-reconciliation.md)均对账，布局归 Q20/F038。 |
| hand-written | Q28 `CMilDrawingImageDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q28-drawing-image.md)与[生成三条](../../reviews/m03-resources/q51-shader-image-transform-group.md)均已对账，布局归 Q20/F038。 |
| hand-written | Q29 `CMilDropShadowEffectDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q29-drop-shadow-effect.md)及 [Q51 三成员](../../reviews/m03-resources/q51-effect-members.md)均已对账；布局归 Q20/F038。 |
| hand-written | Q30 `CMilEffectDuce` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q30-effect.md)已闭合 F056/F057，无生成本体回挂；三条 cache 声明未搜到本类定义或调用，目标配置待证、不计定义。 |
| hand-written | Q31 `CMilEllipseGeometryDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q31-ellipse-geometry.md)与 [Q51 三成员](../../reviews/m03-resources/q51-basic-geometries.md)均已对账，布局归 Q20/F038。 |
| hand-written | Q32 `CMilEmissiveMaterialDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q32-emissive-material.md)及 [Q51 生成三成员](../../reviews/m03-resources/q51-surface-materials.md)已对账，布局归 Q20/F038。 |
| hand-written | Q33 `CSlaveEtwEventResource` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q33-etw-resource.md)已闭合 F062/F063，无 Q51 本体回挂，provider/实际输出待证。 |
| hand-written | Q34 `CMilGeometryDuce` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q34-geometry.md)已闭合 F064/F065，无生成本体回挂；纯虚与派生定义不计。 |
| hand-written | Q35 `CMilGeometry3DDuce` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q35-geometry3d.md)；无生成本体，纯虚及派生本体不计。 |
| hand-written | Q36 `CMilGeometryDrawingDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q36-geometry-drawing.md)与 [Q51 三成员](../../reviews/m03-resources/q51-pen-drawing-members.md)均已对账，布局归 Q20/F038。 |
| hand-written | Q37 `CMilGeometryGroupDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q37-geometry-group.md)与 [Q51 四成员](../../reviews/m03-resources/q51-basic-geometries.md)均已对账，布局归 Q20/F038。 |
| hand-written | Q38 `CMilGeometryModel3DDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q38-geometry-model3d.md)与 [Q51 三生成成员](../../reviews/m03-resources/q51-model-mesh-material-group.md)均已对账，布局归 Q20/F038。 |
| hand-written | Q39 `CMilGlyphRunDrawingDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q39-glyph-run-drawing.md)与 [Q51 三成员](../../reviews/m03-resources/q51-pen-drawing-members.md)均已对账。 |
| hand-written | Q40 `CGlyphRunGeometrySink` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q40-glyph-run-geometry-sink.md)；轮廓、Close、CLEAR/COM 俱已对账，无生成本体回挂。 |
| hand-written | Q41 `CGlyphRunResource` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q41-glyph-run-resource.md)；本类 31 定义，无生成本体回挂；同组实现类另列。 |
| hand-written | Q41 `CGlyphRunResource::CDWriteFontFaceCache` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q41-glyph-run-resource.md)；独立嵌套执行类 3 定义，纯数据 `FontFaceCacheEntry` 不计。 |
| hand-written | Q41 `CGlyphRunRealization` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q41-glyph-run-realization.md)；35 定义，无生成本体回挂，alpha 失败与设备寿命待证。 |
| hand-written | Q42 `CMilGradientBrushDuce` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q42-gradient-brush.md)；DBG 与模板各按物理定义计，无生成本体回挂。 |
| hand-written | Q43 `CMilGuidelineSetDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q43-guideline-collection.md)与 [Q51 三成员](../../reviews/m03-resources/q51-tail-reconciliation.md)均对账。 |
| hand-written | Q43 `DoublePair` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q43-guideline-collection.md)；组内独立执行 struct 的比较本体已审。 |
| hand-written | Q44 `CMilImageBrushDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q44-image-brush.md)及 [Q51 三成员](../../reviews/m03-resources/q51-image-drawing-brush-members.md)均已对账。 |
| hand-written | Q45 `CMilImageDrawingDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q45-image-drawing.md)与 [Q51 三成员](../../reviews/m03-resources/q51-pen-drawing-members.md)均已对账。 |
| hand-written | Q46 `CMilImageSource` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q46-image-source.md)；纯虚和派生本体不计，无生成回挂。 |
| hand-written | Q47 `CMilImplicitInputBrushDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q47-implicit-input-brush.md)及 [Q51 三成员](../../reviews/m03-resources/q51-effect-members.md)均已对账。 |
| hand-written | Q48 `CMilLightDuce` | **已完成（显式本体）**。[组账](../../reviews/m03-resources/q48-light.md)；派生本体不计，无生成回挂。 |
| hand-written | Q49 `CMilLinearGradientBrushDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q49-linear-gradient-brush.md)及 [Q51 三成员](../../reviews/m03-resources/q51-gradient-brush-members.md)均已对账。 |
| hand-written | Q50 `CMilLineGeometryDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q50-line-geometry.md)与 [Q51 三成员](../../reviews/m03-resources/q51-basic-geometries.md)均已对账。 |
| hand-written | Q03 `CMilAxisAngleRotation3DDuce` | **已完成（显式本体）**。[手写](methods-q03.md) 10 定义；[Q51 回挂](../../reviews/m03-resources/q51-rotation-members.md) 4 定义。 |
| hand-written | Q73 `CMilQuaternionRotation3DDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q73-quaternion-rotation3d.md)与 [Q51 四键](../../reviews/m03-resources/q51-rotation-members.md)均已对账。 |
| hand-written | Q67 `CMilPerspectiveCameraDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q67-perspective-camera.md)和 [Q51 四键](../../reviews/m03-resources/q51-camera-members.md)均已对账。 |
| hand-written | Q63 `CMilOrthographicCameraDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q63-orthographic-camera.md)及 [Q51 四生成键](../../reviews/m03-resources/q51-camera-members.md)均已对账。 |
| hand-written | Q55 `CMilMatrixCameraDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q55-matrix-camera.md)与 [Q51 三键](../../reviews/m03-resources/q51-camera-members.md)已对账。 |
| hand-written | Q59 `CMilModel3DGroupDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q59-model3d-group.md)与 [Q51 三键](../../reviews/m03-resources/q51-model-group-lights.md)已对账。 |
| hand-written | Q02 `CMilAmbientLightDuce` | **已完成（显式本体）**。[手写账](methods-q02.md)与 [Q51 四生成成员](../../reviews/m03-resources/q51-model-group-lights.md)均已对账。 |
| hand-written | Q69 `CMilPointLightDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q69-point-light.md)与 [Q51 四键](../../reviews/m03-resources/q51-point-spot-lights.md)均已对账。 |
| hand-written | Q90 `CMilSpotLightDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q90-spot-light.md)与 [Q51 四键](../../reviews/m03-resources/q51-point-spot-lights.md)均已对账。 |
| hand-written | Q57 `CMilMeshGeometry3DDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q57-mesh-geometry3d.md)与 [Q51 三键](../../reviews/m03-resources/q51-model-mesh-material-group.md)已对账。 |
| hand-written | Q53 `CMilMaterialGroupDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q53-material-group.md)与 [Q51 四键](../../reviews/m03-resources/q51-model-mesh-material-group.md)已对账。 |
| hand-written | Q89 `CMilSpecularMaterialDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q89-specular-material.md)与 [Q51 三键](../../reviews/m03-resources/q51-surface-materials.md)均已对账。 |
| hand-written | Q95 `CMilTransform3DGroupDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q95-transform3d-group.md)与 [Q51 四键](../../reviews/m03-resources/q51-transform3d-members.md)均已对账。 |
| hand-written | Q98 `CMilTranslateTransform3DDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q98-translate-transform3d.md)与 [Q51 四键](../../reviews/m03-resources/q51-transform3d-members.md)均已对账。 |
| hand-written | Q85 `CMilScaleTransform3DDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q85-scale-transform3d.md)及 [Q51 四键](../../reviews/m03-resources/q51-transform3d-members.md)均已对账。 |
| hand-written | Q82 `CMilRotateTransform3DDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q82-rotate-transform3d.md)及 [Q51 四键](../../reviews/m03-resources/q51-transform3d-members.md)均已对账。 |
| hand-written | Q56 `CMilMatrixTransform3DDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q56-matrix-transform3d.md)与 [Q51 三键](../../reviews/m03-resources/q51-transform3d-members.md)已对账。 |
| hand-written | Q68 `CMilPixelShaderDuce` | **部分**。[22 个本地定义](../../reviews/m03-resources/q68-pixel-shader.md)与 [Q51 三键](../../reviews/m03-resources/q51-effect-members.md)已审；`GetResource` 声明未找到本类定义，实际归属待证。 |
| hand-written | Q07 `CMilBlurEffectDuce` | **已完成（显式本体）**。[本地物理覆盖](../../reviews/m03-resources/q07-blur-coverage.md#q07-reconciliation)及 [Q51 三成员](../../reviews/m03-resources/q51-effect-members.md)均已对账。 |
| hand-written | Q86 `CMilShaderEffectDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q86-shader-effect.md) 33 定义与 [Q51 三键](../../reviews/m03-resources/q51-shader-image-transform-group.md)均对账。 |
| hand-written | Q96 `CMilTransformGroupDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q96-transform-group.md)已对账；[Q51 四键](../../reviews/m03-resources/q51-shader-image-transform-group.md)亦已对账。 |
| hand-written | Q97 `CMilTranslateTransformDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q97-translate-transform.md)与 [Q51 四键](../../reviews/m03-resources/q51-transform2d-members.md)均已对账。 |
| hand-written | Q84 `CMilScaleTransformDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q84-scale-transform.md)及 [Q51 四键](../../reviews/m03-resources/q51-transform2d-members.md)均已对账。 |
| hand-written | Q87 `CMilSkewTransformDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q87-skew-transform.md)及 [Q51 四键](../../reviews/m03-resources/q51-transform2d-members.md)均已对账。 |
| hand-written | Q81 `CMilRotateTransformDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q81-rotate-transform.md)和 [Q51 四键](../../reviews/m03-resources/q51-transform2d-members.md)均对账。 |
| hand-written | Q54 `CMilMatrixTransformDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q54-matrix-transform.md)与 [Q51 三键](../../reviews/m03-resources/q51-transform2d-members.md)已对账。 |
| hand-written | Q75 `CMilRectangleGeometryDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q75-rectangle-geometry.md)及 [Q51 三键](../../reviews/m03-resources/q51-basic-geometries.md)均已对账。 |
| hand-written | Q16 `CMilCombinedGeometryDuce` | **已完成（显式本体）**。[手写](methods-q16.md)与 [Q51 四成员](../../reviews/m03-resources/q51-combined-path-solid.md)均已对账。 |
| hand-written | Q64 `CMilPathGeometryDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q64-path-geometry.md)及 [Q51 三键](../../reviews/m03-resources/q51-combined-path-solid.md)均已对账。 |
| hand-written | Q88 `CMilSolidColorBrushDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q88-solid-color-brush.md)与 [Q51 三键](../../reviews/m03-resources/q51-combined-path-solid.md)均已对账。 |
| hand-written | Q74 `CMilRadialGradientBrushDuce` | **已完成（显式本体）**。[手写账](../../reviews/m03-resources/q74-radial-gradient-brush.md)及 [Q51 三键](../../reviews/m03-resources/q51-gradient-brush-members.md)均已对账。 |
| hand-written | Q04 `CMilBitmapCacheBrushDuce` | **已完成（显式本体）**。[手写](methods-q04.md)及 [Q51 四成员](../../reviews/m03-resources/q51-visual-cache-dash.md)已对账。 |
| hand-written | Q105 `CMilVisualBrushDuce` | **已完成（显式本体）**。[手写类账](../../reviews/m03-resources/q105-visual-brush.md) 20 定义及 [Q51 四键](../../reviews/m03-resources/q51-visual-cache-dash.md)均已对账。 |
| hand-written | Q66 `CMilPenDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q66-pen.md)与 [Q51 三键](../../reviews/m03-resources/q51-pen-drawing-members.md)均对账。 |
| hand-written | Q100 `CMilVideoDrawingDuce` | **已完成（显式本体）**。[手写](../../reviews/m03-resources/q100-video-drawing.md)与 [Q51 三键](../../reviews/m03-resources/q51-pen-drawing-members.md)均已对账。 |
| hand-written | Q05 `CMilBitmapCacheDuce` | **已完成（显式本体）**。[手写](methods-q05.md)及 [Q51 三成员](../../reviews/m03-resources/q51-tail-reconciliation.md)已对账。 |
| hand-written | Q52 `CMilMaterialDuce` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q52-material.md)；纯虚、派生及生成定义不计。 |
| hand-written | Q58 `CMilModel3DDuce` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q58-model3d.md)，无生成回挂。 |
| hand-written | Q60 `CModelRenderWalker` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q60-model-render-walker.md)已对账，无生成回挂；遍历失败恢复待证。 |
| hand-written | Q61 `CModelWalker` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q61-model-walker.md)：14 定义，无生成回挂。 |
| hand-written | Q61 `CModelIterator` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q61-model-walker.md)：8 定义，无生成回挂；不把失败撤访问标记当作回调补发。 |
| hand-written | Q62 `CMilVisual` | **已完成（显式本体）**。[F118/F119 类账](../../reviews/m03-resources/q62-visual-node.md)：58 定义，无生成回挂。 |
| hand-written | Q65 `PathFigureData` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q65-path-geometry-wrapper.md) 41 定义。 |
| hand-written | Q65 `PathGeometryData` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q65-path-geometry-wrapper.md) 22 定义，缓存及游标消费待证。 |
| hand-written | Q66 `CMilPenRealization` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q66-pen.md)：6 内联，独立执行 struct。 |
| hand-written | Q71 `CPrerenderWalker` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q71-prerender-walker.md)，初始压栈失败和深度/光照消费待证。 |
| hand-written | Q72 `CMilProjectionCameraDuce` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q72-projection-camera.md)：11 成员，非成员及派生不计类。 |
| hand-written | Q76 `CMilSlaveRenderData` | **已完成（显式本体）**。[Q76 手写](../../reviews/m03-resources/q76-render-data.md) 17 定义与 [Q77 GetHandles](../../reviews/m03-resources/q77-render-data-generated.md) 1 生成键均已对账。 |
| hand-written | Q76 `CRenderDataDrawFrame` | **已完成（显式本体）**。[帧账](../../reviews/m03-resources/q76-render-data.md)：16 定义。 |
| hand-written | Q83 `CMilRotation3DDuce` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q83-rotation3d.md)，派生和生成不计。 |
| hand-written | Q86 `CMilShaderEffectDuce::SamplerData` | **已完成（显式本体）**。[独立嵌套类型](../../reviews/m03-resources/q86-shader-effect.md) 10 定义，私有构造声明不计。 |
| hand-written | Q91 `CMilTileBrushDuce` | **已完成（显式本体）**。[本地类账](../../reviews/m03-resources/q91-tile-brush.md) 18 定义，无 Q51 回挂；`BrushCachingParameters` 仅数据。 |
| hand-written | Q92 `CTileBrushUtils` | **已完成（显式本体）**。[本地类账](../../reviews/m03-resources/q92-tile-brush-utils.md) 5 静态定义，无 Q51 回挂。 |
| hand-written | Q93 `CMilTransformDuce` | **已完成（显式本体）**。[本地类账](../../reviews/m03-resources/q93-transform.md) 11 定义，无 Q51 回挂；纯虚核不计。 |
| hand-written | Q94 `CMilTransform3DDuce` | **已完成（显式本体）**。[本地类账](../../reviews/m03-resources/q94-transform3d.md) 8 定义，无 Q51 回挂；纯虚契约不计。 |
| hand-written | Q99 `TMilSlaveValue<TValue, TCommand, ResType>` | **已完成（显式本体）**。[模板账](../../reviews/m03-resources/q99-value-resource.md) 14 定义；实例化和别名不增类型，无 Q51 回挂。 |
| hand-written | Q101 `CMilSlaveVideo` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q101-video-slave.md) 16 定义，无 Q51 回挂；登记与失败消费待正式验证。 |
| hand-written | Q102 `CMilViewport3DVisual` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q102-viewport3d-visual.md) 17 定义，无 Q51 回挂。 |
| hand-written | Q103 `CViewportAlignedIntermediateRealizer` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q103-viewport-aligned-intermediate-realizer.md)：9/9 定义静态 Reviewed，无 Q51 回挂。 |
| hand-written | Q104 `CMilVisual3D` | **已完成（显式本体）**。[类账](../../reviews/m03-resources/q104-visual3d.md) 29 定义，无 Q51 回挂。 |
| hand-written | 其余尚未在本页确证的类型（含 Q01–Q17） | **未知**；保留既有方法 Reviewed，不重审、不推断类分母。约 100（90–110）仅[供排程](../../inventory/module-class-scale.md#m03-resources)。 |
| generated | Q20/F038 的 55 个既有 `_Data` struct | **声明布局局部已完成**，[单列支持批](../../reviews/m03-resources/q20-generated-data.md)；不是 55 个执行类批，不混入手写类。实际布局、生成绑定和消费待证；其他宏/生成产物总体未知。 |

**本表逐行对账（Q51/F097 至 EOF；本地队列已对账至 Q105，Q78–Q80 仅支持）**：95 个已单列的手写执行类型＝94 个显式本体已完成＋1 个部分（Q68 `GetResource` 归属待证）。不含未知行、Q20 纯数据布局或 Q51 非成员函数；不以排程估值推算未覆盖类数。

所有正式门未勾，四格 NotRun，Stage3GlobalLocked。
