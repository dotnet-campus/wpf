# M03/B/Q11 画刷中间实现基类

[任务](checklist-001.md#q11-expansion) · [队列](../../plans/m03-resources/queue-001.md#L21) · [物理](../../inventory/m03-resources/files-001.md#L31) · [组账](../../reviews/m03-resources/q11-intermediate-realizer.md)。全读 F020 `BrushIntermediateRealizer.cpp:1–219`、F021 `BrushIntermediateRealizer.h:1–72`。F020 两定义，F021 仅配对声明及支持；无局部条件增减、函数宏、自由/匿名体或模板。F021:29 常量宏不计定义。隐式成员与派生定义不迁入。

- [x] <a id="q11-b01"></a>B01 · F020:M001 `CBrushIntermediateRealizer::CBrushIntermediateRealizer(__in_ecount(1) const BrushContext* pBrushContext, __in_ecount(1) const CMILMatrix* pmatContentToViewport, __in_ecount(1) const CMILMatrix* pmatViewportToWorld, __in_ecount(1) const MilPointAndSizeD* prcdViewport, __in_ecount_opt(1) const BrushCachingParameters* pCachingParams)` · F020:107–128，F021:45–51。[证据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-b01)
- [x] <a id="q11-b02"></a>B02 · F020:M002 `HRESULT CBrushIntermediateRealizer::CreateSurfaceAndContext(UINT uSurfaceWidth, UINT uSurfaceHeight, MilTileMode::Enum tileMode, __deref_out_ecount(1) IMILRenderTargetBitmap** ppIRenderTarget, __deref_out_ecount(1) CDrawingContext** ppDrawingContext)` · F020:139–215，F021:55–61 protected；独占。[证据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-b02)

- [x] <a id="q11-s01"></a>S01 · F020:1–106,129–138,216–219 · PCH 与坐标空间合同，无额外方法。[证据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-s01)
- [x] <a id="q11-s02"></a>S02 · F021:1–72 · 声明配对、尺寸上限、借用字段及包含；零本地方法。[证据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-s02)

<a id="q11-open-evidence"></a>

- [ ] B01 借用及坐标精度；[判据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-b01)。
- [ ] B02 中间面标记、双输出失败及引用；[判据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-b02)。
- [ ] S01 实际包含及空间顺序；[判据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-s01)。
- [ ] S02 实际部署上限、布局及包含；[判据](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-s02)。
- [x] <a id="q11-reconciliation"></a>[局部双向对账](../../reviews/m03-resources/q11-intermediate-realizer.md#q11-reconciliation)（不替代正式验收）。
