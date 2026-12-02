# M03/S/Q51 · F097 生成成员归属与分片

[物理 F097](../../inventory/m03-resources/files-002.md#L34) · [队列](../../plans/m03-resources/queue-002.md#L22) · [组任务](../../checklists/m03-resources/checklist-003.md#q51-expansion)。物理定义键只归 F097；类状态以限定名回接原声明及手写本体。映射行只是定位，不增加 known / Reviewed；别处的调用、模板实例、生成数据布局和历史回链不重复登记。

`U` = ProcessUpdate，`R` = RegisterNotifiers，`D` = UnRegisterNotifiers，`A` = SynchronizeAnimatedFields，`G` = GetResource。表列 F097 签名起始行（范围行注明）。F097 已顺序闭合至 EOF；本表是本文件归属，不是 M03 完整分母。交付列的完成/部分是各生成片交付时的类状态；当前以[类账](../../checklists/m03-resources/class-progress.md)为准。

| 类型 | 原类组 | F097 成员定位 | 交付 |
|---|---|---|---|
| 非成员 `UnmarshalResourceArray` | 无 | 模板 15–55；非模板 57–183 | [首片已审](q51-resource-array.md) |
| `CMilAxisAngleRotation3DDuce` | Q03/F006 | U185 R261 D273 A280 | [M003–M006；显式本体完成](q51-rotation-members.md) |
| `CMilQuaternionRotation3DDuce` | Q73/F141 | U297 R353 D364 A370 | [M007–M010；类部分](q51-rotation-members.md) |
| `CMilPerspectiveCameraDuce` | Q67/F129 | U383 R559 D576 A588 | [M011–M014；类部分](q51-camera-members.md) |
| `CMilOrthographicCameraDuce` | Q63/F121 | U621 R797 D814 A826 | [M015–M018；类部分](q51-camera-members.md) |
| `CMilMatrixCameraDuce` | Q55/F105 | U859 R917 D928 | [M019–M021；类部分](q51-camera-members.md) |
| `CMilModel3DGroupDuce` | Q59/F113 | U933 R1006 D1018 | [M022–M024；类部分](q51-model-group-lights.md) |
| `CMilAmbientLightDuce` | Q02/F004 | U1031 R1107 D1119 A1126 | [M025–M028；显式本体完成](q51-model-group-lights.md) |
| `CMilDirectionalLightDuce` | Q23/F044 | U1139 R1235 D1248 A1256 | [M029–M032；显式本体完成](q51-model-group-lights.md) |
| `CMilPointLightDuce` | Q69/F133 | U1273 R1449 D1466 A1478 | [M033–M036；类部分](q51-point-spot-lights.md) |
| `CMilSpotLightDuce` | Q90/F171 | U1511 R1747 D1767 A1782 | [M037–M040；类部分](q51-point-spot-lights.md) |
| `CMilGeometryModel3DDuce` | Q38/F073 | U1827 R1943 D1957 | [M041–M043；显式本体完成](q51-model-mesh-material-group.md) |
| `CMilMeshGeometry3DDuce` | Q57/F109 | U1965 R2124 D2136 | [M044–M046；类部分](q51-model-mesh-material-group.md) |
| `CMilMaterialGroupDuce` | Q53/F101 | U2172 R2225 D2236 G2248 | [M047–M050；类部分](q51-model-mesh-material-group.md) |
| `CMilDiffuseMaterialDuce` | Q22/F042 | U2253 R2311 D2322 | [M051–M053；显式本体完成](q51-surface-materials.md) |
| `CMilSpecularMaterialDuce` | Q89/F169 | U2327 R2385 D2396 | [M054–M056；类部分](q51-surface-materials.md) |
| `CMilEmissiveMaterialDuce` | Q32/F061 | U2401 R2458 D2469 | [M057–M059；显式本体完成](q51-surface-materials.md) |
| `CMilTransform3DGroupDuce` | Q95/F181 | U2474 R2527 D2538 G2550 | [M060–M063；部分](q51-transform3d-members.md) |
| `CMilTranslateTransform3DDuce` | Q98/F187 | U2555 R2651 D2664 A2672 | [M064–M067；部分](q51-transform3d-members.md) |
| `CMilScaleTransform3DDuce` | Q85/F161 | U2693 R2849 D2865 A2876 | [M068–M071；部分](q51-transform3d-members.md) |
| `CMilRotateTransform3DDuce` | Q82/F155 | U2909 R3025 D3039 A3048 | [M072–M075；部分](q51-transform3d-members.md) |
| `CMilMatrixTransform3DDuce` | Q56/F107 | U3069 R3106 D3115 | [M076–M078；部分](q51-transform3d-members.md) |
| `CMilPixelShaderDuce` | Q68/F131 | U3120 R3191 D3200 | [M079–M081；部分](q51-effect-members.md) |
| `CMilImplicitInputBrushDuce` | Q47/F090 | U3212 R3308 D3321 | [M082–M084；完成](q51-effect-members.md) |
| `CMilBlurEffectDuce` | Q07/F014 | U3328 R3386 D3397 | [M085–M087；完成](q51-effect-members.md) |
| `CMilDropShadowEffectDuce` | Q29/F055 | U3402 R3539 D3554 | [M088–M090；完成](q51-effect-members.md) |
| `CMilShaderEffectDuce` | Q86/F163 | GeneratedProcessUpdate3563 R3867 D3886 | [M091–M093；部分](q51-shader-image-transform-group.md) |
| `CMilDrawingImageDuce` | Q28/F053 | U3955 R4011 D4022 | [M094–M096；完成](q51-shader-image-transform-group.md) |
| `CMilTransformGroupDuce` | Q96/F183 | U4027 R4080 D4091 G4103 | [M097–M100；部分](q51-shader-image-transform-group.md) |
| `CMilTranslateTransformDuce` | Q97/F185 | U4108 R4184 D4196 A4203 | [M101–M104；部分](q51-transform2d-members.md) |
| `CMilScaleTransformDuce` | Q84/F159 | U4220 R4336 D4350 A4359 | [M105–M108；部分](q51-transform2d-members.md) |
| `CMilSkewTransformDuce` | Q87/F165 | U4384 R4500 D4514 A4523 | [M109–M112；部分](q51-transform2d-members.md) |
| `CMilRotateTransformDuce` | Q81/F153 | U4548 R4644 D4657 A4665 | [M113–M116；部分](q51-transform2d-members.md) |
| `CMilMatrixTransformDuce` | Q54/F103 | U4686 R4742 D4753 | [M117–M119；部分](q51-transform2d-members.md) |
| `CMilLineGeometryDuce` | Q50/F096 | U4758 R4854 D4867 | [M120–M122；完成](q51-basic-geometries.md) |
| `CMilRectangleGeometryDuce` | Q75/F145 | U4874 R4990 D5004 | [M123–M125；部分](q51-basic-geometries.md) |
| `CMilEllipseGeometryDuce` | Q31/F059 | U5012 R5128 D5142 | [M126–M128；完成](q51-basic-geometries.md) |
| `CMilGeometryGroupDuce` | Q37/F071 | U5150 R5224 D5236 G5249 | [M129–M132；完成](q51-basic-geometries.md) |
| `CMilCombinedGeometryDuce` | Q16/F031 | U5254 R5351 D5364 G5371 | [M133–M136；完成](q51-combined-path-solid.md) |
| `CMilPathGeometryDuce` | Q64/F123 | U5376 R5466 D5478 | [M137–M139；部分](q51-combined-path-solid.md) |
| `CMilSolidColorBrushDuce` | Q88/F167 | U5491 R5607 D5621 | [M140–M142；部分](q51-combined-path-solid.md) |
| `CMilLinearGradientBrushDuce` | Q49/F094 | U5629 R5801 D5817 | [M143–M145；完成](q51-gradient-brush-members.md) |
| `CMilRadialGradientBrushDuce` | Q74/F143 | U5834 R6046 D6064 | [M146–M148；部分](q51-gradient-brush-members.md) |
| `CMilImageBrushDuce` | Q44/F085 | U6083 R6248 D6264 | [M149–M151；完成](q51-image-drawing-brush-members.md) |
| `CMilDrawingBrushDuce` | Q26/F049 | U6274 R6439 D6455 | [M152–M154；完成](q51-image-drawing-brush-members.md) |
| `CMilVisualBrushDuce` | Q105/F201 | U6465 R6630 D6646 G6656 | [M155–M158；部分](q51-visual-cache-dash.md) |
| `CMilBitmapCacheBrushDuce` | Q04/F008 | GeneratedProcessUpdate6661 R6797 D6812 G6821 | [M159–M162；完成](q51-visual-cache-dash.md) |
| `CMilDashStyleDuce` | Q19/F037 | U6826 R6915 D6927 | [M163–M165；完成](q51-visual-cache-dash.md) |
| `CMilPenDuce` | Q66/F127 | U6940 R7041 D7054 | [M166–M168；部分](q51-pen-drawing-members.md) |
| `CMilGeometryDrawingDuce` | Q36/F069 | U7061 R7157 D7170 | [M169–M171；完成](q51-pen-drawing-members.md) |
| `CMilGlyphRunDrawingDuce` | Q39/F075 | U7177 R7253 D7265 | [M172–M174；完成](q51-pen-drawing-members.md) |
| `CMilImageDrawingDuce` | Q45/F087 | U7271 R7347 D7359 | [M175–M177；完成](q51-pen-drawing-members.md) |
| `CMilVideoDrawingDuce` | Q100/F191 | U7365 R7441 D7453 | [M178–M180；部分](q51-pen-drawing-members.md) |
| `CMilDrawingGroupDuce` | Q27/F051 | U7459 R7615 D7631 G7648 | [M181–M184；完成](q51-tail-reconciliation.md) |
| `CMilGuidelineSetDuce` | Q43/F083 | U7653 R7753 D7763 | [M185–M187；完成](q51-tail-reconciliation.md) |
| `CMilBitmapCacheDuce` | Q05/F010 | U7783 R7841 D7852 | [M188–M190；完成](q51-tail-reconciliation.md) |

<a id="q51-next"></a>
**F097 已至 EOF，无组内后继。** [末片及物理对账](q51-tail-reconciliation.md)；实际生成绑定、正式映射仍待证。历史后继 Q52 不再调度，现行续接见[动态索引](../m01-av/index.md#stage2-evidence-blocker)。四格 NotRun，Stage3GlobalLocked。
