# M04/Q28：形状所有权、集合与构建

[任务](checklist-002.md#L34) · [队列](../../plans/m04-geometry/queue-001.md#L38) · [清册](../../inventory/m04-geometry/files-001.md#L56) · [权威汇总](class-progress.md)

F045 `shape.cpp`、F046 `shape.h`；按物理定义计数，配对声明不复计。Q13 的图形数据及 Q29 的基类不移入本组。

<a id="q28-shape-lifetime"></a>

## B01 · `CShape` 寿命、集合及缓存（部分）

- [x] F046:L56 `CShape()` — 默认 Winding、后续 figure 可填充，初始零边界标有效。
- [x] F045:L50 `~CShape()` ↔ F046:64 — 逐个删除堆 figure，跳过内嵌首 figure。
- [x] F045:L222 `void Reset(bool shrink)` — 恢复 Winding，重置内嵌 figure、删除堆 figure、重置数组并使缓存失效；不改填充状态字段。
- [x] F045:L249 `HRESULT Copy(const CShape &other)` — 正常不同对象间先 Reset，再复制填充规则与各 figure 数据，不共享数组；不是逐位复制 shape 状态。
- [x] F045:L147 `HRESULT AddFigure(CFigureData *&pOutFigure)` — 空集合复用内嵌 figure，否则建堆对象；追加成功后失效缓存、应用当前填充状态，输出的是被 shape 持有的对象。
- [x] F045:L196 `HRESULT AddNewFigure(IFigureBuilder *&pInterface)` — 转交 AddFigure 的 builder 视图，不创建第二对象。
- [x] F045:L281 `HRESULT AddAndTakeOwnership(CFigureData *pFigure)` — 将原地址入列，无复制；本体无条件应用填充状态并使缓存失效，返回实际追加结果，不从名称推出失败时也接管。
- [x] F045:L810 `void Abort()` — 撤最后一个建设中 figure：堆对象删除，内嵌仅移出数组计数，不再修改缓存标志。
- [x] F045:L74 `bool HasGaps() const`、L98 `bool HasHollows() const`、L123 `bool IsEmpty() const` — 分别遍历测试任一 gap、任一 no-fill、所有 figure 为空；不是注释所述的缓存命中。
- [x] F046:L83 `UINT GetFigureCount() const`、L88 `const IFigureData &GetFigure(UINT index) const`、L117 `const CFigureData &GetFigureData(int index) const` — 计数及两个借用视图，不克隆。
- [x] F046:L95 `MilFillMode::Enum GetFillMode() const`、L129 `void SetFillMode(MilFillMode::Enum eMode)` — 读写独立的形状填充规则。
- [x] F046:L134 `bool GetFillState() const`、L139 `void SetFillState(BOOL fValue)` — 读写供后续 figure 使用的可填充状态，字面 TRUE 才设真；不遍历既有图形。
- [x] F046:L100 `bool IsAxisAlignedRectangle() const` — 仅单 figure 且其矩形判定为真。
- [x] F045:L768 `CFigureData &GetModifyFigure(UINT index)` — 返回可写借用前使缓存失效。
- [x] F045:L786 `void Transform(const CBaseMatrix *pMatrix)` — 非空非单位时逐 figure 通过可写入口原地变换。
- [x] F045:L305 `void InvalidateCache()` — 只清缓存状态位。
- [x] F045:L916 `bool GetCachedBoundsCore(MilRectF &rect) const`、L939 `void SetCachedBounds(const MilRectF &rect) const` — 仅有效时写输出；设置入口复制矩形后置有效位。

F046:66 `DECLARE_METERHEAP_ALLOC` 按调用点计六体（`MemUtils.h`:221–227）：

- [x] F046:L66/01 `operator new(size_t)`、/02 `operator new[](size_t)` — 单体、数组走计量 ProcessHeap。
- [x] F046:L66/03 `operator delete(void *)`、/04 `operator delete[](void *)` — 各归原堆。
- [x] F046:L66/05 `operator new(size_t, void *)`、/06 `operator delete(void *, void *)` — 前者返回 placement 地址，后者配对归同堆。

**Q28-NE01**：`FrozenGeometry.cs`:34–56 的资源取值与递归复制并非原内嵌首 figure、其余堆所有权或原地缓存失效合同；`NativeGeneratedPath.cs`:113–135 集中释放快照也不等于 Reset/Abort。正常待核空与单点、复位后可填充状态、复制独立性及变换后边界。B01 新增 **30 条**（24 显式＋6 宏体），类仍部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="q28-construction"></a>

## B02 · `CShape` 路径、图元与合入既有形状

- [x] F045:L636 `HRESULT AddCopyOf(const CFigure &figure)` — 新增 figure 后经 SetFrom 重建，再使用目的 shape 的当前 fill state。
- [x] F045:L662 `HRESULT ConstructFromGpPath(MilFillMode::Enum eMode, INT count, const MilPoint2F *pPoints, const BYTE *pTypes)` — Reset 后仅对 Alternate 覆写默认；Start 开图、Line 进一项、Bezier 进三项，闭合标记在下个 Start 或末尾消费。Bezier 情形所读闭合字节是本组三点的首类型；失败走 Reset。`IsClosedType` 归 Q37。
- [x] F045:L836 `HRESULT AddRect(const MilRectF &rect, const CMILMatrix *pMatrix)` — 新 figure 初始化为矩形后可原地变换；失败撤新 figure。
- [x] F045:L874 `HRESULT AddFigureFromRawData(UINT cPoints, UINT cSegments, MilPoint2D *pPoints, byte *pTypes, CMILMatrix *pMatrix)` — 创建后交 Q13 原始数据导入；失败撤刚建 figure。
- [x] F045:L956 `HRESULT AddLine(REAL x1, REAL y1, REAL x2, REAL y2)` — 建起点和一条开放直线。
- [x] F045:L988 `HRESULT AddLines(const MilPoint2F *rgPoints, INT count)` — 首点起步，其余批量直线，不闭合。
- [x] F045:L1028 `HRESULT AddBezier(REAL x1, REAL y1, REAL x2, REAL y2, REAL x3, REAL y3, REAL x4, REAL y4)` — 从首点建单三次段。
- [x] F045:L1062 `HRESULT AddBeziers(const MilPoint2F *rgPoints, INT count)` — 首点起步，余项交 BeziersTo 作三点一组；不把本入口计数门当所有分组条件。
- [x] F045:L1101 `HRESULT AddRectangle(REAL x, REAL y, REAL width, REAL height)` — XYWH 矩形转换后委托 AddRect。
- [x] F045:L1116 `HRESULT AddRectangles(const MilPointAndSizeF *rgRects, INT count)` — 依序逐项添加，首个不成功停止，不把批操作视为一次提交。
- [x] F045:L1143 `HRESULT AddEllipse(REAL centerX, REAL centerY, REAL radiusX, REAL radiusY, CR crParameters)` — 取双轴半径绝对值后用 Q13 初始化闭图形，标记参数不参与计算。
- [x] F045:L1183 `HRESULT AddEllipse(REAL x, REAL y, REAL width, REAL height, OWH owhParameters)` — 由绝对半宽/半高确定中心；转交中心重载时两轴实参均为 radiusX（:1201），按字面登记，与一般椭圆合同的实际消费者待证。
- [x] F045:L1218 `HRESULT AddRoundedRectangle(const MilPointAndSizeF &rect, REAL radiusX, REAL radiusY)` — 正常可构建时任一半径零走普通矩形，否则使用绝对半径；不合适尺寸返回不添加。
- [x] F045:L1276 `HRESULT AddBeveledRectangle(const MilPointAndSizeF &rect, REAL rBevelOffset)` — 正常可构建时偏移零走矩形，否则委托斜角图形；不合适输入不添加。
- [x] F045:L1323 `HRESULT AddPolygon(const MilPoint2F *rgPoints, INT count)` — 首点起步、余点直线，再经 Close 按需补末边。
- [x] F045:L1363 `HRESULT AddShape(const CShape &shape)` — 追加各 figure 的数据副本，不改目的填充规则，也不是布尔 Combine。
- [x] F045:L1391 `HRESULT AddShapeData(const IShapeData &shape, const CMILMatrix *pMatrix)` — 按接口枚举并以 SetFrom 复制及可选变换；与同类 Copy 构造方式不同。
- [x] F046:L249 `static const CShape *EmptyShape()` — 借用静态空 shape。
- [x] F046:L271 `void operator=(const CShape &)` — 受保护空体，不执行复制。

**Q28-NE02**：`GeneratedPrimitiveGeometry.cs`:18–64 把图元命令变成资源，不证明原 figure 构建、legacy Close 类型处理、OWH 半径传递及失败撤销一致。F046 的 DBG `Dump`、私有 `IntersectAxisAlignedRectangles` 在本组未见定义，避免与基类同名职责合算，实际定义/配置仍待证。B02 新增 19 条，CShape 本地文本完成共 49 条；复合形状另批。

<a id="q28-closeout"></a>

## B03 · `CCompoundShapeNoRef` 借用、集合汇聚与消费

- [x] F046:L335 `CCompoundShapeNoRef()` — 初始 Winding、空边界及未设置缓存，DBG 预计算标志为假；正常读聚合属性以前先设置子形状。
- [x] F045:L361 `HRESULT SetShapeDatasNoRef(IShapeData **rgpNewShapes, UINT uNumShapes)` — 一次设置合同；跳过空指针，按输入顺序保存地址，不复制形状或延寿，再预计算属性。
- [x] F045:L409 `HRESULT WalkShapesAndPrecomputeProperties()` — 计算计数、gaps、hollows、empty、矩形及 region，再取边界；边界成功后才标有效及 DBG 完成。
- [x] F045:L323 `const IFigureData &GetFigure(UINT index) const` — 逐子形状扣减图形计数，借用命中子形状的本地索引；保留原子序，不合并几何。
- [x] F045:L444 `UINT GetFigureCountInternal() const` — 相加各子形状计数。
- [x] F045:L467 `HRESULT GetFillBoundsInternal(MilRectF *prcBoundsShapeSpace) const` — 从空矩形开始联合子形状紧边界，正常写总和；不计算布尔并集轮廓。
- [x] F045:L502 `bool HasGapsInternal() const`、L529 `bool HasHollowsInternal() const` — 分别在首个任一真时停止。
- [x] F045:L556 `bool IsEmptyInternal() const` — 空集合或全部子形状为空。
- [x] F045:L586 `bool IsARegionInternal() const` — 全部子形状均为 region（空集合默认真）。
- [x] F045:L613 `bool IsAxisAlignedRectangleInternal() const` — 仅一个子形状且它为轴对齐矩形。
- [x] F046:L348 `bool HasGaps() const`、L357 `bool HasHollows() const`、L366 `bool IsEmpty() const`、L375 `UINT GetFigureCount() const` — 读已预计算的对应值，不重新扫描子形状。
- [x] F046:L386 `MilFillMode::Enum GetFillMode() const`、L391 `void SetFillMode(MilFillMode::Enum eMode)` — 读写聚合自身规则，不改子规则。
- [x] F046:L396 `bool IsAxisAlignedRectangle() const`、L405 `bool IsARegion() const` — 读预计算的各自分类。
- [x] F046:L414 `bool GetCachedBoundsCore(MilRectF &rcBoundsShapeSpace) const` — 断言已缓存，复制边界并返回真，不懒计算。
- [x] F046:L423 `void SetCachedBounds(const MilRectF &rect) const` — 诊断体，不替换已预计算边界。
- [x] F046:L481 `MIL_FORCEINLINE MilFillMode::Enum GetDefaultFillMode() const` — 固定 Winding，不读可变填充模式。

**Q28-NE03**：F046:308–328 的合同限于互不重叠的借用形状，不等同布尔合并。候选 `FrozenGeometry.cs`:46–56 递归生成子资源快照，不证明聚合借用期、图形顺序或只预计算一次的边界合同。Q28-NE01–03 与实际条件及 ABI 保留。B03 新增 22 条／1 类（12 头内、10 源定义）；Q28 文本组末 **71 条／2 类**（CShape 49、CCompoundShapeNoRef 22）。正式门不勾，四格 NotRun，Stage3GlobalLocked。
