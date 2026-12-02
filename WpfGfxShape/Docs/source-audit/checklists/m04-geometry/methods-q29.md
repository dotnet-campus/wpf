# M04/Q29：形状基类职责账

[任务](checklist-002.md#L38) · [队列](../../plans/m04-geometry/queue-001.md#L39) · [权威汇总](class-progress.md)

范围 F047 `shapebase.cpp`、F048 `ShapeBase.h`。以物理定义计；接口声明和派生体不重计。

<a id="q29-entry"></a>

## B01 · 默认接口与便捷入口

- [x] F048:L45 `CShapeBase()` — 空构造，具体集合及缓存由派生类维护。
- [x] F048:L49 `virtual ~CShapeBase()` — 空体，不在本层销毁 figure。
- [x] F048:L86 `virtual bool IsARegion() const` — 默认假，不凭边界推断区域。
- [x] F048:L92 `virtual HRESULT GetTightBounds(CMilRectF &rect) const` — 转通用入口，未提供笔与矩阵。
- [x] F048:L130 `HRESULT GetTightBoundsNoBadNumber(CMilRectF &rect) const` — 同样以空笔和矩阵转发，不在便捷体自行转换错误。

F048:58–78 九条纯虚声明分别覆及图形信息和边界缓存，不算方法体。Q28 的被调实现不归本组。B01 五条已审。

<a id="q29-bounds"></a>

## B02 · 填充、缓存与逐图形合界

- [x] F047:L1394 `HRESULT GetFillBounds(CMilRectF &rect, bool fFillOnly, const CMILMatrix *pMatrix) const` — 临时累加器先更新，再写成矩形。
- [x] F047:L1423 `HRESULT UpdateBounds(CBounds &bounds, bool fFillOnly, const CMILMatrix *pMatrix) const`（以声明名定位）— 按 figure 枚举，按参数决定是否排除不可填充项；通过 Q14 `CFigureBase` 累加至同一 bounds。
- [x] F047:L1524 `HRESULT GetCachedBounds(CMilRectF &rect) const` — 派生缓存未命中才计算含不可填充图形的范围，随后写回缓存；不是只读缓存查询。

**Q29-NE01**：候选 `GeneratedGeometryBounds.cs` 的资源边界路线不因产出矩形就等同原派生缓存、Q14 遍历或 hollow 过滤；须对照实际消费者。B02 三条已审，前两片累计八条。

<a id="q29-tight"></a>

## B03 · 通用紧边界（独占复杂体）

- [x] F047:L1307 `HRESULT GetTightBounds(CMilRectF &rect, const CPlainPen *pPen, const CMILMatrix *pMatrix, double rTolerance, bool fRelative, bool fSkipHollows) const` — 有笔先换算绝对容差并取描边界。无笔、描边未算或笔报告填充可能超出时再求填充界；无矩阵或仅平移/缩放且无 hollows 可取缓存，其他情况按 `fSkipHollows` 求图形界。两者都需要时作 inclusive union，保持零跨度边界。独立计一条。

<a id="q29-stroke"></a>

## B04 · 描边边界（独占复杂体）

- [x] F047:L1461 `HRESULT GetStrokeBounds(CMilRectF &rect, bool *pfNotCalculated, const CPlainPen &pen, const CMILMatrix *pMatrix, double rTolerance) const` — 零容差取默认，非零走最小值夹紧；以无 clip 的 bounds sink 消费 widen 结果，保留是否短路的输出。sink 未更新时尝试加入形状上单点，再输出矩形。独立计一条。

<a id="q29-bound-status"></a>

## B05 · 边界返回约定

- [x] F047:L1252 `HRESULT GetTightBoundsNoBadNumber(CMilRectF &rect, const CPlainPen *pPen, const CMILMatrix *pMatrix, double rTolerance, bool fRelative, bool fSkipHollows) const` — 仅 BADNUMBER 转成成功及四边 QNaN；其他结果保持原约定。

**Q29-NE02**：`GeneratedStrokeGeometry.cs`:84–113 的可选描边和局部点变换仅作候选对照；实际应分别核空描边与单点、非轴对齐矩阵、hollow、默认/绝对容差以及 BADNUMBER 调用者。B01–B05 暂计 **11** 个独立定义，`CShapeBase` 仍部分；正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="q29-tolerance"></a>

## B06 · 保守边界、容差与单点取样

- [x] F047:L1189 `HRESULT GetLooseBounds(CMilRectF &rect, const CPlainPen *pPen, const CBaseMatrix *pMatrix) const` — 先取缓存的几何界；非空才用笔 extents 等量外扩后变换盒，不重算实际描边轮廓，最后判有效值。
- [x] F047:L1560 `HRESULT GetAbsoluteTolerance(double rTolerance, bool fRelative, const CPlainPen *pPen, const CBaseMatrix *pMatrix, double &rAbsolute) const` — 由 loose bounds 的最大跨度换算，宽高先提升 double；相对值先夹 FUZZ_DOUBLE 后乘跨度，绝对值以跨度乘 FUZZ_DOUBLE 作下限。
- [x] F047:L1612 `BOOL GetPointOnShape(MilPoint2F *point) const` — 找首个非空 figure，复制其首点，不插值也不变换；全部空则假、不写目标。

<a id="q29-populate"></a>

## B07 · 图形生产与变换

- [x] F047:L354 `HRESULT Populate(IPopulationSink *scanner, const CBaseMatrix *pMatrix) const` — 先设形状填充规则，只向 sink 发送 fillable figures；把可选矩阵交 Q14 的逐 figure 消费。不是直接逐段写控制点的本地实现。
- [x] F047:L82 `HRESULT FlattenToShape(double rTolerance, bool fRelative, IShapeBuilder &flattened, const CMILMatrix *pMatrix) const` — 先求无笔绝对容差，再组合适配器及展平 sink，调用 Populate 逐图形输出。候选仅具展平采样不能证明填充模式、hollow 与失败传播等价。
- [x] F047:L119 `HRESULT WidenToShape(const CPlainPen &pen, double rTolerance, bool fRelative, CShape &widened, const CMILMatrix *pMatrix, const CMILSurfaceRect *prcViewable) const` — 用带笔保守界换算容差，再让 shape widening sink 附加结果；不 Reset 输出，原样传可选裁剪。

**Q29-NE03**：`SoftwareBezierFlattener.cs` 提供候选点流，`NativeGeneratedPath.cs` 提供快照；不能据此证明源边界估算、hollow 过滤、填充模式设置顺序、变换前/后的容差及结果附加合同等价。B06/B07 新增 6 条，累计 17，类仍部分；widen 分派、细分选择与命中/几何操作仍待审。

<a id="q29-widen-dispatch"></a>

## B08 · 描边分派（复杂体）

- [x] F047:L153 `HRESULT WidenToSink(const CPlainPen &pen, const CMILMatrix *pMatrix, double rTolerance, CWideningSink &sink, const CMILSurfaceRect *prcViewable, bool *pfPenEmpty) const` — 空视区直接退出，此时不据此报告空笔；笔本身空或 widener 初始化判空时不消费 figure。`LINE_SHAPES_ENABLED` 下构造并配置首尾标记，最后交 widener 处理各 figure；清理统一写可选空笔标志和释放条件标记。Q11/Q22/Q35 实现不重计。

<a id="q29-fill-selection"></a>

## B09 · 填充细分选择（复杂体）

- [x] F047:L270 `HRESULT SetupFillTessellator(const CBaseMatrix *pMatrix, CBufferDispenser *pBufferDispenser, CFillTessellator **ppTessellator) const` — 输出先置空；region 优先走区域生成器。否则只数到两个 fillable figure；零个报告空填充，一个且为平行四边形选矩形路径，其他选一般生成器。只建立生成器，不执行 Q16 的 SendGeometry。

**Q29-NE04**：候选 `GeneratedStrokeGeometry.cs`:18–35/84–109 的形状/笔分派和 `Direct3D9PathFillPipeline.cs`:3–33 的发送委托不证明原空视区与空笔区别、标记所有权或 region 优先的分支合同等价。B08/B09 新增 2 条，Q29 在 B09 末累计 19，仍部分。

<a id="q29-hit"></a>

## B10–B12 · 命中（每体独立）

- [x] **B10** F047:L949 `HRESULT HitTestFill(const MilPoint2F &ptHit, double rThreshold, bool fRelative, const CMILMatrix *pMatrix, BOOL &fHit, BOOL &fIsNear) const` — 用无笔保守界换阈值，构造 tester 后初始化输出；近边使两输出为真，非近时按 Winding 非零或 Alternate 奇偶定填充命中。
- [x] **B11** F047:L1006 `HRESULT HitTestFiguresFill(CHitTest &tester) const` — 只处理非空且可填 figure；先测首点，再向前遍历，有近边即停；未闭合 figure 另以首点作隐式闭合末段。不在本层决定最终奇偶结果。
- [x] **B12** F047:L1065 `HRESULT HitTestStroke(const CPlainPen &pen, const MilPoint2F &ptHit, double rThreshold, bool fRelative, const CMILMatrix *pMatrix, BOOL &fHit, BOOL &fIsNear) const` — 阈值仍以无笔界换算；测试器用于 hit sink，widen 使用默认展平容差而不是命中阈值，最后分别读取命中与近边。

<a id="q29-area"></a>

## B13 · 面积（独占复杂体）

- [x] F047:L1117 `HRESULT GetArea(double rTolerance, bool fRelative, const CMILMatrix *pMatrix, double &result) const` — 轴对齐矩形取 double 绝对面积乘可选矩阵行列式绝对值；一般路径求无笔绝对容差和紧界，建立 CArea 工作区，再 Populate/Scan 后取面积。退化工作区早退不写结果，不与矩形零面积一概而论。

**Q29-NE05**：候选 `SoftwareBooleanContours.cs`:135–146 的射线规则仅可对照 winding/奇偶，不证明原近边阈值、隐式闭合、widen 命中或 CArea 的扫描面积一致。待核正常开放图形、空/单点、矩形与一般轮廓的变换及实际调用。Q02/Q15/Q35 的消费定义不重计。B10–B13 新增 4 条，批末累计 23。

<a id="q29-operations"></a>

## B14–B19 · 几何操作（每体独占）

- [x] **B14** F047:L432 `HRESULT Outline(IShapeBuilder &result, double rTolerance, bool fRelative, const CMILMatrix *pMatrix, bool fRetrieveCurves) const` — 设 double FPU，以无笔绝对容差和紧界配置 COutline；退化不填充，正常 Populate 后 Scan，清理恢复调试跟踪。曲线恢复标志传 Q09。
- [x] **B15** F047:L490 `HRESULT ClipWithParallelogram(const IShapeData *pShape, const CParallelogram *pClipParallelogram, IShapeBuilder *pResult, const CMatrix<CoordinateSpace::Shape, CoordinateSpace::Device> *pShapeTransform, double rTolerance, bool fRelative)` — 用四角推两对平行边的法向及截距，以两级条带连接 builder 适配器；输入形状可变换，裁剪边已在目标坐标。
- [x] **B16** F047:L591 `HRESULT ClipWithRect(const IShapeData *pShape, const CRectF<CoordinateSpace::Device> *prcClip, IShapeBuilder *pResult, const CMatrix<CoordinateSpace::Shape, CoordinateSpace::Device> *pShapeTransform, double rTolerance, bool fRelative)` — 以绝对容差建轴对齐双条带；Populate 先过 Y 范围、再 X 范围、最后适配器，不将构造书写顺序当消费次序。Q03/Q24/Q34 实现不重计。
- [x] **B17** F047:L644 `HRESULT Combine(const IShapeData *pFirst, const IShapeData *pSecond, MilCombineMode::Enum eOperation, bool fRetrieveCurves, IShapeBuilder *pResult, const CMILMatrix *pFirstTransform, const CMILMatrix *pSecondTransform, double rTolerance, bool fRelative)` — Intersect 且双矩形先试快路；未处理则由变换后紧界联合估跨度算容差，设置布尔工作区，逐个输入，中间以 SetNext 区分，再 Scan；退化不输出。
- [x] **B18** F047:L754 `HRESULT IntersectAxisAlignedRectangles(const CShapeBase &first, const CShapeBase &second, IShapeBuilder *pResult, const CMILMatrix *pFirstTransform, const CMILMatrix *pSecondTransform, BOOL *pfPerformedIntersect)` — 矩阵同一或字节一致时先在源空间求交，再按是否保轴附加结果；不同但各自保轴则在目标空间求交。空交也算已处理，其他矩阵组合不标处理。
- [x] **B19** F047:L877 `HRESULT GetRelation(const IShapeData &data, double rTolerance, bool fRelative, MilPathsRelation::Enum &eResult) const` — 包含式边界相交才建工作区；这时使用自身无笔界算容差、联合界设工作区。退化设 Overlap，否则依次输入两形状后扫描得关系；边界分离直接 Disjoint。

**Q29-NE06**：候选 `SoftwareBooleanContours.cs`:36–46/75–107 及 `GeometryExports.cs`:222–241 使用有向轮廓及空集判别，不证明原双条带坐标角色、矩形快捷分支、关系退化或曲线恢复等价。B14–B19 新增 6 条，Q29 累计 29；路径输出、诊断及头内余体见下批。

<a id="q29-closeout"></a>

## B20 · 路径输出、便捷边界及诊断

- [x] F047:L49 `HRESULT ConvertToGpPath(DynArray<MilPoint2F> &rgPoints, DynArray<BYTE> &rgTypes, bool fStroking) const` — 依序向外部点/类型数组附加；填充跳过不可填 figure，描边让 Q14 逐 figure 转换时跳 gap。本层不重置输出集合。
- [x] F048:L297 `HRESULT GetRelativeTightBoundsNoBadNumber(CMilRectF &rect, const CPlainPen *pPen, const CMILMatrix *pMatrix, double rRelativeTolerance) const` — 便捷入口默认 0.001，传相对标志 true，沿 NoBadNumber 合同。
- [x] F048:L307 `HRESULT GetRelativeTightBounds(CMilRectF &rect, const CPlainPen *pPen, const CMILMatrix *pMatrix, double rRelativeTolerance) const` — 同一默认相对值，转普通紧界入口，不吞 BADNUMBER。
- [x] F047:L1642 `void Dump() const` — DBG 输出规则，再以临时借用 figure 包装委托诊断；无几何输出。

**Q29-NE07**：正常兼容性需核 legacy 图形起点、段类型、跳 gap 和边界状态的实际消费者。F047:378–421 的跟踪变量/语句宏不作为独立函数；纯虚与配对声明不复计。实际配置、宏展开与 ABI 待证。B20 新增 4 条。Q29 组末 **33 条／1 类**（F047 26、F048 7），Q29-NE01–07 保留；正式门未勾、四格 NotRun、Stage3GlobalLocked。
