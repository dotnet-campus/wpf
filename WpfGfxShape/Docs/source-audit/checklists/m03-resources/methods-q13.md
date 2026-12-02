# M03/B/Q13 画刷坐标工具签名及支持

[任务](checklist-001.md#q13-expansion) · [物理](../../inventory/m03-resources/files-001.md#L35) · [队列](../../plans/m03-resources/queue-001.md#L23) · [证据](../../reviews/m03-resources/q13-brush-type-utils.md)。F024 `BrushTypeUtils.cpp:1–328` 分段全读，F025 `BrushTypeUtils.h:1–55` 全读。F024 恰有两个静态成员及两个自由定义，无本地条件、宏函数、匿名或模板定义；F025 均为声明。共享类型、隐式成员和候选不入分母。

- [x] <a id="q13-b01"></a>B01 · F024:M001 `VOID CBrushTypeUtils::GetBrushTransform(__in_ecount_opt(1) const CMILMatrix* pmatRelative, __in_ecount_opt(1) const CMILMatrix* pmatTransform, __in_ecount(1) const MilPointAndSizeD* pBoundingBox, __out_ecount(1) CMILMatrix* pResultTransform)` · 46–121，F025:27–32 static；独占。[证据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-b01)
- [x] <a id="q13-b02"></a>B02 · F024:M002 `VOID CBrushTypeUtils::ConvertRelativeTransformToAbsolute(__in_ecount(1) const MilPointAndSizeF* pBoundingBox, __in_ecount(1) const CMILMatrix* pRelativeTransform, __out_ecount(1) CMILMatrix* pConvertedTransform)` · 155–244，F025:34–38 static；独占。[证据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-b02)
- [x] <a id="q13-b03"></a>B03 · F024:M003 `VOID AdjustRelativePoint(__in const MilPointAndSizeD* pBoundingBox, __inout MilPoint2F* pt)` · 264–286，F025:42–46。[证据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-b03)
- [x] B03 · F024:M004 `VOID AdjustRelativeRectangle(__in const MilPointAndSizeD* prcBoundingBox, __inout MilPointAndSizeD* prcAdjustRectangle)` · 305–325，F025:48–52。[证据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-b03)

- [x] <a id="q13-s01"></a>S01 · F024 余段：PCH、计量、分隔及坐标约定；无额外定义。[证据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-s01)
- [x] <a id="q13-s02"></a>S02 · F025 全部：声明配对及包含；零本地定义。[证据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-s02)

<a id="q13-open-evidence"></a>

- [ ] B01 组合顺序、退化与消费；[判据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-b01)。
- [ ] B02–B03 精度、退化及实际坐标消费；[判据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-b02)。
- [ ] S01/S02 目标配置、计量和包含；[判据](../../reviews/m03-resources/q13-brush-type-utils.md#q13-s01)。
- [x] <a id="q13-reconciliation"></a>[局部双向对账](../../reviews/m03-resources/q13-brush-type-utils.md#q13-reconciliation)（不替代正式验收）。
