# M04/Q16 紧凑组账：填充细分

[任务](checklist-001.md#L66) · [队列](../../plans/m04-geometry/queue-001.md#L26) · [清册](../../inventory/m04-geometry/files-001.md#L40) · [权威汇总](class-progress.md)

## B01 · `CFillTessellator`：生成器接口与 sink 生命周期

- [x] F030:L45 `CFillTessellator(const CBaseMatrix *pMatrix)` — 以 `ReinterpretBase` 保存借用矩阵；DBG 置析构标志为假。
- [x] F030:L56 `virtual ~CFillTessellator()` — DBG 判断一次销毁并置位；不释放矩阵。
- [x] F030:L78 `void GetPerVertexDataType(MilVertexFormat &mvfFullyGenerated) const` — 声明生成 XY 字段。
- [x] F030:L96 `HRESULT SendGeometryModifiers(CHwPipelineBuilder *pPipelineBuilder)` — 无 AA 颜色源，正常成功但不改 pipeline。
- [x] F030:L119 `HRESULT SendLighting(CHwPipelineBuilder *pPipelineBuilder)` — 2D 无光照，成功但不改 pipeline。
- [x] F030:L135 `CFillTessellator()` — 私有诊断体，非正常构造入口。
- [x] F030:L43/01 `operator delete(void *pv)` — 交 dispenser Free。
- [x] F030:L43/02 `operator delete[](void *pv)` — 数组同样交 Free。
- [x] F030:L43/03 `operator delete(void *pv, CBufferDispenser *)` — 配对重载，按地址 Free。
- [x] F030:L43/04 `operator delete[](void *pv, CBufferDispenser *)` — 数组配对重载同样按地址 Free。

这四个宏体来自 `BufferDispenser.h`:214–236，按 F030:43 调用点计，不复计基础设施模板。

## B02 · 专用平行四边形、矩形与区域

### `CSpecialCaseFillTessellator`

- [x] F029:L45 `CSpecialCaseFillTessellator(const CBaseMatrix *pMatrix)` — 委托基类保存矩阵。
- [x] F030:L173 `virtual ~CSpecialCaseFillTessellator()` — 空体，无独立分配。
- [x] F029:L63 `HRESULT TessellateFigure(const IFigureData &figure, IGeometrySink *pgs)` — 正常可填充平行四边形按可选矩阵取得有序四点，在局部缓冲上发 `AddParallelogram`，不生成通用扫描链。

### `CRectFillTessellator`

- [x] F029:L99 `CRectFillTessellator(const IFigureData &figure, const CBaseMatrix *pMatrix)` — 借用一 figure，并传递矩阵。
- [x] F030:L208 `~CRectFillTessellator()` — 空体，不释放 figure。
- [x] F029:L120 `HRESULT SendGeometry(IGeometrySink *pgs)` — 仅一次专用 figure 输出。
- [x] F030:L199/01 `operator new(size_t cb, CBufferDispenser *pBufferDispenser)` — 用实参字节数及矩形类对齐/计量分配。
- [x] F030:L199/02 `operator new[](size_t cb, CBufferDispenser *pBufferDispenser)` — 同规则数组重载。

### `CRegionFillTessellator`

- [x] F029:L149 `CRegionFillTessellator(const IShapeData &shape, const CBaseMatrix *pMatrix)` — 借用 shape 及矩阵。
- [x] F030:L246 `~CRegionFillTessellator()` — 空体，不释放 shape。
- [x] F029:L169 `HRESULT SendGeometry(IGeometrySink *pgs)` — 按 shape 索引顺序遍历，只向 sink 发 fillable figures，未自行重新归并填充区域。
- [x] F030:L237/01 `operator new(size_t cb, CBufferDispenser *pBufferDispenser)` — 宏实参文本指定 **CRectFillTessellator** 对齐及 meter，不能改写为区域类型。
- [x] F030:L237/02 `operator new[](size_t cb, CBufferDispenser *pBufferDispenser)` — 同参数选择的数组体。

## B03 · 一般图形工作区与输出

### `CGeneralFillTessellator`

- [x] F030:L279 `CGeneralFillTessellator(const IShapeData &shape, const CBaseMatrix *pMatrix)` — 借用 shape 与矩阵，不建扫描链。
- [x] F030:L291 `virtual ~CGeneralFillTessellator()` — 空体，不为借用资源作额外释放。
- [x] F029:L204 `HRESULT SendGeometry(IGeometrySink *pgs)` — 用局部 CDoubleFPU 与 CTessellator；先算无笔变换 bounds，建工作区，退化则不发几何；正常由 shape Populate 导入填充语义与链、调用 Scan 发送分解结果。原填充规则如何转为链分类/三角形是 Q26/Q36 的消费边，本包装无独立规则改写。
- [x] F030:L277/01 `operator new(size_t cb, CBufferDispenser *pBufferDispenser)` — 一般类对齐与 meter 分配。
- [x] F030:L277/02 `operator new[](size_t cb, CBufferDispenser *pBufferDispenser)` — 同规则数组重载。

六个 new 宏体来自 `BufferDispenser.h` 同一模板 :193–212，按三处调用点分别计；实际堆、对齐与调试配置待证。

**Q16-NE01**：候选 `Direct3D9PathFillPipeline.cs`:3–33 提供委托发送和幂等 Dispose 包装，不能据此断言原借用对象、单次 Release、XY 顶点输出等价。进一步核四边形点序、区域跳过不可填充图形、一般填充规则和退化工作区，以及 sink 的消费顺序；Q19/Q26/Q36 不重计。

<a id="q16-closeout"></a>

组末 **28 条 / 5 类**：基类 10，专用基类 3，矩形 5，区域 5，一般 5；18 显式体＋10 宏体，配对声明、meter 与 DBG 分支不另计。仅文本静态交付，Q16-NE01 保留；正式门未勾，四格 NotRun，Stage3GlobalLocked。
