# M03 第二阶段检查清单

[总入口](../index.md) · [规则/父完成定义](../rules.md) · [原计划](../../plans/m03-resources/index.md)
范围 core/resources/**；105 组/201 物理文件，创建完成不是审查完成。四格 x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。

<a id="m03-stage2-summary"></a>

## 阶段二权威汇总

原队列 Q01–Q105 均已局部物理对账。待做[模块级文档、所有权与覆盖差集核对](../coverage-003-m03.md#m03-stage2-module-reconciliation)，不以局部对账代替模块验收。M03 全量方法分母仍 Unknown / MethodInventoryIncomplete；已登记 known 1707、静态 Reviewed 1707，新增 Confirmed / NotImplemented 均为 0。

- Q105 [VisualBrush](../../reviews/m03-resources/q105-visual-brush.md)：20 本地定义、2 支持片，回连 Q51 四键，显式本体完成。

- Q104 [Visual3D](../../reviews/m03-resources/q104-visual3d.md)：29 定义、2 支持片，无 Q51 回挂，显式本体完成。

- Q103 [ViewportAlignedIntermediateRealizer](../../reviews/m03-resources/q103-viewport-aligned-intermediate-realizer.md)：9/9 本地定义已静态审查、2 支持片；M003–M005 只结转 Reviewed，无 Q51 回挂。

- Q102 [Viewport3DVisual](../../reviews/m03-resources/q102-viewport3d-visual.md)：17 手写定义、2 支持片，无 Q51 回挂，显式本体完成。

- Q101 [VideoSlave](../../reviews/m03-resources/q101-video-slave.md)：16 手写定义、2 支持片，无 Q51 回挂，显式本体完成。

- Q100 [VideoDrawing](../../reviews/m03-resources/q100-video-drawing.md)：10 手写定义、2 支持片，复用 Q51 三键，显式本体完成。

- Q99 [ValueResource](../../reviews/m03-resources/q99-value-resource.md)：14 手写模板定义、2 支持片；8 个显式实例化与 9 个别名不新增键，执行模板本体完成。

- Q98 [TranslateTransform3D](../../reviews/m03-resources/q98-translate-transform3d.md)：12 手写定义、2 支持片，复用 Q51 四键，显式本体完成。

- Q97 [TranslateTransform](../../reviews/m03-resources/q97-translate-transform.md)：12 手写定义、2 支持片，复用 Q51 四键，显式本体完成。

- Q96 [TransformGroup](../../reviews/m03-resources/q96-transform-group.md)：10 手写定义、2 支持片，复用 Q51 四键，显式本体完成。

- Q95 [Transform3DGroup](../../reviews/m03-resources/q95-transform3d-group.md)：12 手写定义、2 支持片，复用 Q51 四键，显式本体完成。

- Q94 [Transform3D](../../reviews/m03-resources/q94-transform3d.md)：8 手写定义、2 支持片，无 Q51 回挂，显式本体完成。

- Q93 [Transform](../../reviews/m03-resources/q93-transform.md)：11 手写定义、2 支持片，无 Q51 生成回挂，显式本体完成。

- Q92 [TileBrushUtils](../../reviews/m03-resources/q92-tile-brush-utils.md)：5 手写定义、2 支持片，无 Q51 生成回挂，工具类显式本体完成。

- Q91 [TileBrush](../../reviews/m03-resources/q91-tile-brush.md)：18 手写定义、2 支持片，无 Q51 生成回挂，显式本体完成。

- Q90 [SpotLight](../../reviews/m03-resources/q90-spot-light.md)：13 手写定义、2 支持片，复用 Q51 四键，显式本体完成。

- Q89 [SpecularMaterial](../../reviews/m03-resources/q89-specular-material.md)：12 手写定义、2 支持片，复用 Q51 三键，显式本体完成。

- Q88 [SolidColorBrush](../../reviews/m03-resources/q88-solid-color-brush.md)：14 手写定义、2 支持片，复用 Q51 三键，显式本体完成。

- Q18 [类回挂与局部对账](methods-q18.md#q18-reconciliation)已闭合，不新增计数；Q19 [DashStyle](../../reviews/m03-resources/q19-dash-style.md)新增 10 定义、2 支持片，生成外置留 Q51；Q20 [生成布局](../../reviews/m03-resources/q20-generated-data.md)0 定义、1 支持片；Q21 [设备对齐实现器](../../reviews/m03-resources/q21-device-aligned.md)新增 5 定义、2 支持片。类口径见[轻量进度](class-progress.md)。
- Q22 [DiffuseMaterial](../../reviews/m03-resources/q22-diffuse-material.md)新增 12 定义、2 支持片；Q23 [DirectionalLight](../../reviews/m03-resources/q23-directional-light.md)新增 13 定义、2 支持片。两类生成外置已在 Q51 对账，整类显式本体完成。
- Q24 [DoubleBufferedBitmap](../../reviews/m03-resources/q24-double-buffered-bitmap.md)新增 18 定义、2 支持片，无生成本体待回挂。
- Q25 [Drawing](../../reviews/m03-resources/q25-drawing.md)新增 2 定义、1 支持片，纯虚声明不计。
- Q26 [DrawingBrush](../../reviews/m03-resources/q26-drawing-brush.md)本地 18 定义、2 支持片；Q51 三成员已对账，显式本体完成。
- Q27 [DrawingGroup](../../reviews/m03-resources/q27-drawing-group.md)新增 11 定义、2 支持片；四个生成成员留 Q51，整类部分；求界限失败清理及遍历对照待证。
- Q28 [DrawingImage](../../reviews/m03-resources/q28-drawing-image.md)本地 13 定义、2 支持片；Q51 三成员已对账，显式本体完成。
- Q29 [DropShadowEffect](../../reviews/m03-resources/q29-drop-shadow-effect.md)本地 28 定义、2 支持片；Q51 三成员已对账，显式本体完成；奇异变换与软件分配失败清理待证。
- Q30 [Effect](../../reviews/m03-resources/q30-effect.md)新增 18 定义、2 支持片；无生成本体，三条 cache 声明不计、目标配置待证。
- Q31 [EllipseGeometry](../../reviews/m03-resources/q31-ellipse-geometry.md)本地 10 定义、2 支持片；Q51 三成员已对账，显式本体完成。
- Q32 [EmissiveMaterial](../../reviews/m03-resources/q32-emissive-material.md)本地 12 定义、2 支持片；Q51 三生成成员已对账，整类显式本体完成。
- Q33 [ETW Resource](../../reviews/m03-resources/q33-etw-resource.md)新增 12 定义、2 支持片；无生成本体回挂，provider/flush 对照待证。
- Q34 [Geometry](../../reviews/m03-resources/q34-geometry.md)新增 14 定义、2 支持片；无生成本体回挂，缓存、边界和路径采样对照待证。
- Q35 [Geometry3D](../../reviews/m03-resources/q35-geometry3d.md)新增 8 定义、2 支持片；无生成本体回挂。
- Q36 [GeometryDrawing](../../reviews/m03-resources/q36-geometry-drawing.md)新增 10 定义、2 支持片；三个生成成员留 Q51，整类部分。
- Q37 [GeometryGroup](../../reviews/m03-resources/q37-geometry-group.md)本地 10 定义、2 支持片；Q51 四成员已对账，显式本体完成。
- Q38 [GeometryModel3D](../../reviews/m03-resources/q38-geometry-model3d.md)本地 12 定义、2 支持片；Q51 三生成成员已对账，整类显式本体完成。
- Q39 [GlyphRunDrawing](../../reviews/m03-resources/q39-glyph-run-drawing.md)新增 10 定义、2 支持片；三个生成成员留 Q51，整类部分。
- Q40 [GlyphRunGeometrySink](../../reviews/m03-resources/q40-glyph-run-geometry-sink.md)共 27 定义、2 支持片；原 7 定义不重计，轮廓、Close、CLEAR/COM 净增 20 定义，显式本体已对账。
- Q41 [GlyphRunResource](../../reviews/m03-resources/q41-glyph-run-resource.md)外层 31、嵌套缓存 3、[实现类](../../reviews/m03-resources/q41-glyph-run-realization.md) 35，合计 69 定义、2 支持片；三个执行类型显式本体各自对账。
- Q42 [GradientBrush](../../reviews/m03-resources/q42-gradient-brush.md)新增 12 定义、2 支持片；无生成本体回挂。
- Q43 [GuidelineCollection](../../reviews/m03-resources/q43-guideline-collection.md)新增 13 定义、2 支持片；资源类部分，`DoublePair` 显式本体已对账，三个生成成员留 Q51。
- Q44 [ImageBrush](../../reviews/m03-resources/q44-image-brush.md)：本地 25 定义、2 支持片；Q51 三成员已对账，显式本体完成。
- Q45 [ImageDrawing](../../reviews/m03-resources/q45-image-drawing.md)：10 定义、2 支持片；三个生成成员留 Q51，整类部分。
- Q46 [ImageSource](../../reviews/m03-resources/q46-image-source.md)：6 内联、1 支持片；显式本体完成，无生成回挂。
- Q47 [ImplicitInputBrush](../../reviews/m03-resources/q47-implicit-input-brush.md)：本地 11 定义、2 支持片；Q51 三成员已对账，显式本体完成。
- Q48 [Light](../../reviews/m03-resources/q48-light.md)：8 定义、2 支持片；显式本体完成。
- Q49 [LinearGradientBrush](../../reviews/m03-resources/q49-linear-gradient-brush.md)：本地 15 定义、2 支持片；Q51 三成员已对账，显式本体完成。
- Q50 [LineGeometry](../../reviews/m03-resources/q50-line-geometry.md)：本地 10 定义、2 支持片；Q51 三成员已对账，显式本体完成。
- Q51 [生成成员映射](../../reviews/m03-resources/q51-generated-member-map.md)起账；[首个解包片](../../reviews/m03-resources/q51-resource-array.md)2 个非成员定义；[旋转片](../../reviews/m03-resources/q51-rotation-members.md) 8 个生成成员。[相机片](../../reviews/m03-resources/q51-camera-members.md)再增 11 个生成成员。[模型组与光源片](../../reviews/m03-resources/q51-model-group-lights.md)再增 11 个生成成员。[点光与聚光片](../../reviews/m03-resources/q51-point-spot-lights.md)再增 8 个生成成员。[模型、网格、材质组片](../../reviews/m03-resources/q51-model-mesh-material-group.md)再增 10 个生成成员。[表面材质片](../../reviews/m03-resources/q51-surface-materials.md)再增 9 个生成成员。[三维变换片](../../reviews/m03-resources/q51-transform3d-members.md)再增 19 个生成成员。[效果片](../../reviews/m03-resources/q51-effect-members.md)再增 12 个生成成员。[ShaderEffect、DrawingImage、二维变换组片](../../reviews/m03-resources/q51-shader-image-transform-group.md)再增 10 个生成成员。[二维变换片](../../reviews/m03-resources/q51-transform2d-members.md)再增 19 个生成成员。[基本形状与几何组片](../../reviews/m03-resources/q51-basic-geometries.md)再增 13 个生成成员。[组合几何、路径、实色片](../../reviews/m03-resources/q51-combined-path-solid.md)再增 10 个生成成员。[渐变片](../../reviews/m03-resources/q51-gradient-brush-members.md)再增 6 个生成成员。[图像和 Drawing 画刷片](../../reviews/m03-resources/q51-image-drawing-brush-members.md)再增 6 个生成成员。[Visual/缓存画刷及 DashStyle 片](../../reviews/m03-resources/q51-visual-cache-dash.md)再增 11 个生成成员。[笔及单体 Drawing 片](../../reviews/m03-resources/q51-pen-drawing-members.md)再增 15 个生成成员。[末片与物理对账](../../reviews/m03-resources/q51-tail-reconciliation.md)再增 10 定义、1 支持片。Q51 至 EOF 共 190 定义（188 成员、2 非成员）、1 支持片；类状态以类账为准。
- Q52 [Material](../../reviews/m03-resources/q52-material.md)：新增 8 定义、2 支持片，显式本体完成。
- Q53 [MaterialGroup](../../reviews/m03-resources/q53-material-group.md)：新增 12 定义、2 支持片，与 Q51 四键闭合整类静态本体。
- Q54 [MatrixTransform](../../reviews/m03-resources/q54-matrix-transform.md)：新增 10 定义、2 支持片，与 Q51 三键闭合整类静态本体。
- Q55 [MatrixCamera](../../reviews/m03-resources/q55-matrix-camera.md)：新增 13 定义、2 支持片，与 Q51 三键闭合整类静态本体。
- Q56 [MatrixTransform3D](../../reviews/m03-resources/q56-matrix-transform3d.md)：新增 12 定义、2 支持片，与 Q51 三键闭合整类静态本体。
- Q57 [MeshGeometry3D](../../reviews/m03-resources/q57-mesh-geometry3d.md)：新增 16 定义、2 支持片，与 Q51 三键闭合显式本体；复制失败的引用余额待证。
- Q58 [Model3D](../../reviews/m03-resources/q58-model3d.md)：新增 12 定义、2 支持片，显式本体完成，无生成回挂。
- Q59 [Model3DGroup](../../reviews/m03-resources/q59-model3d-group.md)：新增 12 定义、2 支持片，与 Q51 三键闭合显式本体。
- Q60 [ModelRenderWalker](../../reviews/m03-resources/q60-model-render-walker.md)：首片 3 定义，续片新增 12 定义、2 支持片，合计 15 定义，显式本体完成。
- Q61 [ModelWalker 与 ModelIterator](../../reviews/m03-resources/q61-model-walker.md)：22 定义、2 支持片，两类显式本体完成。
- Q62 [Visual 职责片](../../reviews/m03-resources/q62-visual-node.md)：F118 44 定义、F119 14 定义，共 58 定义、2 支持片；显式本体完成。
- Q63 [OrthographicCamera](../../reviews/m03-resources/q63-orthographic-camera.md)：新增 14 定义、2 支持片；复用 Q51 四键，显式本体完成。
- Q64 [PathGeometry](../../reviews/m03-resources/q64-path-geometry.md)：新增 16 定义（含 1 非成员）、2 支持片；复用 Q51 三键，显式本体完成。
- Q65 [PathGeometryWrapper](../../reviews/m03-resources/q65-path-geometry-wrapper.md)：PathFigureData 41、PathGeometryData 22，共 63 定义、2 支持片，两类显式本体完成。
- Q66 [Pen 与 PenRealization](../../reviews/m03-resources/q66-pen.md)：新增 17 定义、2 支持片，两类显式本体完成，复用 Q51 三键。
- Q67 [PerspectiveCamera](../../reviews/m03-resources/q67-perspective-camera.md)：新增 15 定义、2 支持片，复用 Q51 四键，显式本体完成。
- Q68 [PixelShader](../../reviews/m03-resources/q68-pixel-shader.md)：本地 22 定义、2 支持片；复用 Q51 三键。GetResource 本体归属待证，整类部分。
- Q69 [PointLight](../../reviews/m03-resources/q69-point-light.md)：13 本地定义、2 支持片，复用 Q51 四键，显式本体完成。
- Q70 [资源 PCH](../../reviews/m03-resources/q70-resource-pch.md)：0 定义、2 支持片，不计类。
- Q71 [PrerenderWalker](../../reviews/m03-resources/q71-prerender-walker.md)：16 手写定义、2 支持片，无生成回挂。
- Q72 [ProjectionCamera](../../reviews/m03-resources/q72-projection-camera.md)：12 手写定义（含 1 非成员）、2 支持片，无生成回挂。
- Q73 [QuaternionRotation3D](../../reviews/m03-resources/q73-quaternion-rotation3d.md)：10 手写定义、2 支持片，复用 Q51 四键。
- Q74 [RadialGradientBrush](../../reviews/m03-resources/q74-radial-gradient-brush.md)：18 手写定义、2 支持片，复用 Q51 三键，显式本体完成。
- Q75 [RectangleGeometry](../../reviews/m03-resources/q75-rectangle-geometry.md)：10 手写定义、2 支持片，复用 Q51 三键，显式本体完成。
- Q76 [RenderData](../../reviews/m03-resources/q76-render-data.md)：本地共 33 手写定义、2 支持片；帧类完成，RenderData 与 Q77 闭合显式本体。
- Q77 [RenderData 生成指令](../../reviews/m03-resources/q77-render-data-generated.md)：新增 1 生成定义、1 支持片，回挂 Q76，不重计类或手写本体。
- Q78 [资源聚合](../../reviews/m03-resources/q78-resources-aggregate.md)：0 定义、1 支持片，不计类。
- Q79 [Resources 工程配置](../../reviews/m03-resources/q79-resources-project.md)：0 定义、1 支持片，不计类。
- Q80 [生成前置声明](../../reviews/m03-resources/q80-resources-forward-declarations.md)：0 定义、1 支持片，不计类。
- Q81 [RotateTransform](../../reviews/m03-resources/q81-rotate-transform.md)：10 手写定义、2 支持片，复用 Q51 四键，显式本体完成。
- Q82 [RotateTransform3D](../../reviews/m03-resources/q82-rotate-transform3d.md)：12 手写定义、2 支持片，复用 Q51 四键，显式本体完成。
- Q83 [Rotation3D](../../reviews/m03-resources/q83-rotation3d.md)：9 手写定义、2 支持片，无生成回挂，显式本体完成。
- Q84 [ScaleTransform](../../reviews/m03-resources/q84-scale-transform.md)：10 手写定义、2 支持片，复用 Q51 四键，显式本体完成。
- Q85 [ScaleTransform3D](../../reviews/m03-resources/q85-scale-transform3d.md)：12 手写定义、2 支持片，复用 Q51 四键，显式本体完成。
- Q86 [ShaderEffect](../../reviews/m03-resources/q86-shader-effect.md)：43 手写定义、2 支持片，复用 Q51 三键；外层及嵌套执行类型显式本体完成。
- Q87 [SkewTransform](../../reviews/m03-resources/q87-skew-transform.md)：10 手写定义、2 支持片，复用 Q51 四键，显式本体完成。

**Q01–Q18 既有明细（非调度）**：Q01：2 个物理文件，已分配 8 个独立定义键、2 个支持片；B01–B05 已交付，支持静态账已交付 2/2，组末局部对账已交付。Q02：2 文件、13 定义、2 支持片；B01–B09 已交付，支持静态账 2/2、组末局部对账已交付，[组签名](methods-q02.md)与[组账](../../reviews/m03-resources/q02-ambient-light.md)。Q03：2 文件、10 定义、2 支持片；B01–B07 已交付，支持静态账 2/2、组末局部对账已交付，[组签名](methods-q03.md)与[组账](../../reviews/m03-resources/q03-axis-angle.md)。Q04：2 文件、14 定义、2 支持片；B01–B11 已交付，支持静态账 2/2、组末局部对账已交付，[组签名](methods-q04.md)与[组账](../../reviews/m03-resources/q04-bitmap-cache-brush.md)。Q05：2 文件、15 定义、2 支持片；B01–B09 已交付，支持静态账 2/2、组末局部对账已交付，[组签名](methods-q05.md)与[组账](../../reviews/m03-resources/q05-bitmap-cache-mode.md)。Q06：2 文件、17 定义、2 支持片；B01–B13 已交付，支持静态账 2/2、组末局部对账已交付，[组签名](methods-q06.md)与[组账](../../reviews/m03-resources/q06-bitmap-resource.md)。Q07：2 文件、38 个定义、2 个支持片，B01–B33 已交付，支持静态账 2/2、组末局部对账已交付；[签名](methods-q07.md)与[组账](../../reviews/m03-resources/q07-blur-effect.md)。Q08：2 文件、22 定义、2 支持片；B01–B11 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q08.md)和[组账](../../reviews/m03-resources/q08-brush.md)。Q09：1 文件、0 定义、1/1 支持片已交付，[局部对账](../../reviews/m03-resources/q09-brush-context.md#q09-reconciliation)已交付。Q10：2 文件、16 个定义、2 支持片；B01–B13 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q10.md)及[组账](../../reviews/m03-resources/q10-brush-cache.md)。Q11：2 文件、2 定义、2 支持片；B01–B02 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q11.md)与[组账](../../reviews/m03-resources/q11-intermediate-realizer.md)。Q12：2 文件、49 个定义、2 支持片（2/2 已交付）；B01–B35 及组末局部对账已交付，[签名](methods-q12.md)与[组账](../../reviews/m03-resources/q12-brush-realizer.md)。Q13：2 文件、4 定义、2 支持片；B01–B03 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q13.md)与[组账](../../reviews/m03-resources/q13-brush-type-utils.md)。Q14：2 文件、9 定义、2 支持片；B01–B05 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q14.md)与[组账](../../reviews/m03-resources/q14-cache-mode.md)。Q15：2 文件、9 定义、2 支持片；B01–B06 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q15.md)与[组账](../../reviews/m03-resources/q15-camera.md)。Q16：2 文件、10 定义、2 支持片；B01–B08 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q16.md)及[组账](../../reviews/m03-resources/q16-combined-geometry.md)。Q17：2 文件、13 定义、2 支持片；B01–B08 已交付，支持静态账 2/2、组末局部对账已交付，[签名](methods-q17.md)与[组账](../../reviews/m03-resources/q17-current-value.md)。Q18：2 文件、18 定义、2 支持片；B01–B12 已交付，支持静态账 2/2，[签名](methods-q18.md)与[组账](../../reviews/m03-resources/q18-d3dimage.md)。mapping / 验收仍 NeedsEvidence，所有正式父门未勾。见[签名与待证](methods-q01.md)、[组账](../../reviews/m03-resources/q01-affine-transform3d.md)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

## 子域（以逐组页域键为互斥归属）

- [ ] S 生成/值/追踪/构建支持：Q17、Q20、Q33、Q51、Q70、Q77–Q80、Q99；10组/14文件。
- [ ] T 二维/三维变换：Q01、Q03、Q54、Q73、Q81–Q85、Q87、Q93–Q98；16组/32文件。
- [ ] G 几何/笔/guideline/sink：Q16、Q19、Q31、Q34、Q37、Q40、Q43、Q50、Q64–Q66、Q75；12组/24文件。
- [ ] B 画笔/缓存/realizer：Q04–Q05、Q08–Q14、Q21、Q26、Q42、Q44、Q49、Q74、Q88、Q91–Q92、Q103、Q105；20组/39文件。
- [ ] I 图像/字形/媒体资源：Q06、Q18、Q24、Q28、Q41、Q46、Q101；7组/13文件。
- [ ] V 绘制/节点/视觉：Q25、Q27、Q36、Q39、Q45、Q62、Q76、Q100、Q102、Q104；10组/19文件。
- [ ] D 三维场景/遍历：Q02、Q15、Q22–Q23、Q32、Q35、Q38、Q48、Q52–Q53、Q55–Q61、Q63、Q67、Q69、Q71–Q72、Q89–Q90；24组/48文件。
- [ ] E 效果/shader：Q07、Q29–Q30、Q47、Q68、Q86；6组/12文件。

## 分页与原始对账

- [checklist-001](checklist-001.md)：Q01–Q21，21组/40文件。
- [checklist-002](checklist-002.md)：Q22–Q42，21组/41文件。
- [checklist-003](checklist-003.md)：Q43–Q63，21组/40文件。
- [checklist-004](checklist-004.md)：Q64–Q84，21组/38文件。
- [checklist-005](checklist-005.md)：Q85–Q105，21组/42文件。

逐组原queue链接及确切fileId集合在分页，不按文件数猜分组。原[queue-001](../../plans/m03-resources/queue-001.md)37组/71文件 ↔ [files-001](../../inventory/m03-resources/files-001.md)；[queue-002](../../plans/m03-resources/queue-002.md)36组/70文件 ↔ [files-002](../../inventory/m03-resources/files-002.md)；[queue-003](../../plans/m03-resources/queue-003.md)32组/60文件 ↔ [files-003](../../inventory/m03-resources/files-003.md)。
五页21×5=105唯一任务，40+41+40+38+42=201文件；96对+9单，单组Q09/Q20/Q25/Q46/Q51/Q77/Q78/Q79/Q80。M03-F001–M03-F201各恰一次，与实际queue/inventory一致；子域合计105/201，无孤立/重复/遗漏。分页跨原queue边界不改owner或方法分母，候选/风险/合同顺序回连原queue；历史续接不作为当前调度。

## 执行约束及模块验收门

各组展开均须包含自由函数、构析、运算符、模板、宏、内联、嵌套/匿名体，完整签名、定义行、条件分支及原methodId；声明/定义/包含者及CandidateOnly去重。原queue的合同切片只用于有限排程，禁止整类/整文件打钩。每个方法静态证据覆盖正常/边界/失败、错误/ABI、所有权、锁/回调/设备寿命及候选调用链。

- [ ] 全部105组完整展开；每个文件有方法或支持处置路径，方法分母核实，PendingExpansion为零。
- [ ] 所有纳入原方法独立签名框静态Reviewed，每批1–5方法、复杂独占；条件分支、共享定义及CandidateOnly去重完成。
- [ ] 非方法/生成/配置/数据/追踪支持逐项有来源/读取位置、零方法证据（若适用）、producer/consumer、适用分支及处置；不可解析保持NeedsEvidence，不机械填零。
- [ ] Unmapped/疑似缺实现逐项记录实际搜索边界、原/候选调用边、反证与下一取证动作；问题/待证唯一owner、影响及证据完整，不因无同名命中推定缺实现。
- [ ] NeedsEvidence逐项补证或按rules明确静态交付处置；无明确决定者保持验收待证，不能冒充Equivalent/Passed或运行通过。
- [ ] inventory ↔ queue ↔ 105任务 ↔ 方法/支持 ↔ review/issues双向对账，无漏项/重复/未分派审查路径；父项依子项重算并实际回读。

全部子域及验收门达成才可勾总表M03；创建C03不勾模块父。唯一清单后继见总入口C05；本任务不开展任何方法审查。
