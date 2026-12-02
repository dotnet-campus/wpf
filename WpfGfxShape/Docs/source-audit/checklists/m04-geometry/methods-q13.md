# M04/Q13 紧凑组账：figure 与段存储

[任务](checklist-001.md#L54) · [原队列](../../plans/m04-geometry/queue-001.md#L23) · [清册](../../inventory/m04-geometry/files-001.md#L34) · [权威汇总](class-progress.md)

<a id="q13-figure-lifetime"></a>

## B01 · `CFigureData` 寿命与初始状态（部分）

F024 `figure.h`:49–155 是本次类片；F023 `figure.cpp` 的构建方法留下一片。F024:60 只见私有无体声明，不算定义；私有拷贝构造有显式体，不遗漏。下列状态约束只比较正常建造与复用。

- [x] F024:L56 `CFigureData(const CFigureData &other)` — 私有，有断言体而不复制数组；不是正常复制入口。
- [x] F024:L63 `CFigureData()` — flags、点/段游标清零，stop 设 `UINT_MAX`；数组成员负责自身初始化。
- [x] F024:L70 `virtual ~CFigureData()` — 本体空，数组随对象结束寿命，不从外部收取指针。
- [x] F024:L96 `virtual void SetFillable(BOOL fValue)` — 真清 NoFill，假置 NoFill，保留其他状态。
- [x] F024:L108 `virtual void SetStrokeState(BOOL fValue)` — 真清 GapState，假置 GapState；是构建状态，不是删除旧段。
- [x] F024:L120 `void Reset(bool shrink=FALSE)` — flags 归零，两个数组分别按 `shrink` 重置；不在本体重置游标或 stop。
- [x] F024:L128 `virtual bool IsEmpty() const` — 据点数；DBG 对零点时的零段作额外断言，非独立体。
- [x] F024:L140 `virtual bool HasNoSegments() const` — 依据段类型计数，单有起点不等于空 figure。
- [x] F024:L145 `virtual HRESULT GetCountsEstimate(UINT &cSegments, UINT &cPoints) const` — 分别输出类型与点实际存储计数，正常返回 `S_OK`。

F024:52 `DECLARE_METERHEAP_ALLOC` 据 `MemUtils.h`:221–227 按调用点计六体，不复计模板。

- [x] F024:L52/01 `operator new(size_t)` — 单体 ProcessHeap 分配。
- [x] F024:L52/02 `operator new[](size_t)` — 数组用同堆。
- [x] F024:L52/03 `operator delete(void *)` — 单体归还同堆。
- [x] F024:L52/04 `operator delete[](void *)` — 数组归还同堆。
- [x] F024:L52/05 `operator new(size_t, void *)` — 直接返回 placement 地址。
- [x] F024:L52/06 `operator delete(void *, void *)` — 配对释放体归还同堆。

**Q13-NE01**：`NativeGeneratedPath.cs`:10–50/113–135 持有快照的点、控制点与类型、接合及 gap 数组，释放所有权集中在外层 Dispose。它不是可重用 `CFigureData` builder；不能以同字段证明 Reset 容量、空/无段、游标及释放时点等价。后续核段写入与消费，实际构建宏及 ABI 待证。B01 新增 15 条（9 显式＋6 宏体）；`CFigureData` 部分、无新完成类。正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="q13-segment-storage"></a>

## B02 · `CFigureData` 段存储（部分）

以下为正常构建顺序：先写起点，后为每个直线追加一个点、每个三次曲线追加三个点，类型数组按段记录。头中声明与 F023 定义只计一次；闭合与枚举另片。

- [x] F023:L75 `HRESULT StartAt(REAL x, REAL y)` — 空 figure 前提下追加首点，不写类型。
- [x] F024:L340 `HRESULT StartAtPtR(const GpPointR UNALIGNED &pt)` — 窄化坐标后走 StartAt。
- [x] F024:L347 `HRESULT StartAtPtF(const MilPoint2F UNALIGNED &pt)` — 按值转交首点坐标。
- [x] F023:L95 `HRESULT LineTo(REAL x, REAL y, bool fSmoothJoin)` — 未闭合且已起步时，先写端点再写单个直线类型，并传递 smooth 标志。
- [x] F024:L354 `HRESULT LineToPtR(const GpPointR &pt)` — 窄化并使用默认接合标志。
- [x] F024:L361 `HRESULT LineToPtF(const MilPoint2F UNALIGNED &pt)` — 转发点坐标，使用默认接合标志。
- [x] F023:L771 `HRESULT LinesTo(const MilPoint2F *rgPoints, INT count)` — 正常批量以点数为段数，走 AddSegments 的默认 smooth。
- [x] F023:L807 `HRESULT BezierTo(REAL x1, REAL y1, REAL x2, REAL y2, REAL x3, REAL y3, bool fSmoothJoin)` — 两控制点及末点为三槽，写单个曲线段后置 Curved。
- [x] F023:L855 `HRESULT BeziersTo(const MilPoint2F *rgPoints, INT count)` — 三点一组，正常整组三次曲线依序写入，再置 Curved。
- [x] F023:L679 `HRESULT AddSegments(int cPoints, int cSegs, const MilPoint2F *pPt, MilCoreSeg::Flags eSegType, bool fSmooth)` — 先复制点再写重复类型；点段关系由调用方保证，不能把它视为校验入口。
- [x] F023:L644 `HRESULT AddAndSetTypes(int count, MilCoreSeg::Flags type, bool fSmooth)` — GapState 同时影响累计 HasGaps 与本批类型 gap 位；smooth 叠加到类型后再批量写入。
- [x] F024:L291 `HRESULT AddPoints(int cPoints, MilPoint2F *&pData)` — 扩点数组并返回新增区域供调用者填充，不转移所有权。
- [x] F024:L300 `HRESULT AddPoint(MilPoint2F pt)` — 值追加，不保留调用方引用。
- [x] F024:L305 `HRESULT AddTypes(int count, BYTE *&pData)` — 扩类型数组、交还区域；有 GapState 则置 HasGaps，但本体不替调用者填单段标志。
- [x] F024:L334 `VOID SetCurved()` — 只置 Curved，不重扫描数组。

**Q13-NE02**：候选 `NativeGeneratedPath.cs`:51–92 从已形成快照创建点数组及独立按段控制槽，接合标志写 `j+1`、gap 写 `j`，不是原 builder 的突变过程。正常对照须核混合直线/三次、smooth/gap、闭合输出及内嵌缓冲借用，不能用存储字段证明等价。B02 新增 15 条，批末 `CFigureData` 已审 30 条。

<a id="q13-closure-traversal"></a>

## B03 · `CFigureData` 闭合与枚举

- [x] F023:L133 `HRESULT Close()` :133–151 — 多于一点且未关闭时，只有首尾坐标不完全相同才追加直线；随后置闭合。已闭合或仅起点时无新段。
- [x] F024:L324 `void SetClosed()` — 断言首尾一致并置标志；不补段，区别于 Close。
- [x] F024:L157 `bool IsClosed() const` — 读 Closed，不以坐标相等推断。
- [x] F024:L162 `bool HasCurve() const` — 读 Curved，不扫描类型。
- [x] F024:L167 `bool IsAtASmoothJoin() const` — 读当前段的 smooth 位。
- [x] F024:L172 `bool HasGaps() const` — 查累计 HasGaps，不等于当前段是否 gap。
- [x] F024:L177 `bool IsAtAGap() const` — 查当前段 gap 位。
- [x] F024:L182 `bool IsFillable() const` — NoFill 未置时为真。
- [x] F023:L164 `bool SetToFirstSegment() const` :164–176 — 有段才设段索引 0、后续点起始索引 1；无段不改游标。
- [x] F023:L189 `bool SetToNextSegment() const` :189–216 — 已定位时根据当前段的跨度 1/3 推进点索引，再递增段索引；无后继不动。
- [x] F023:L227 `bool SetToLastSegment() const` :227–255 — `LINE_SHAPES_ENABLED` 时定位最后类型及末尾 1/3 点的首槽；否则是诊断分支，返回假。
- [x] F023:L266 `bool SetToPreviousSegment() const` :266–292 — 同一条件下先退段再按目标段跨度后退点索引；首段不退；禁用配置返回假。
- [x] F023:L308 `bool GetCurrentSegment(BYTE &bType, const MilPoint2F *&pt) const` :308–320 — 输出掩码后的类型与内嵌点借用，从索引判断是否达到或越过 stop，不报告是否末段。
- [x] F024:L225 `const MilPoint2F &GetCurrentSegmentStart() const` — 借用当前点索引前一槽，即本段起点。
- [x] F024:L231 `const MilPoint2F &GetStartPoint() const` — 非空时借用首槽。
- [x] F024:L237 `const MilPoint2F &GetEndPoint() const` — 非空时借用末槽。
- [x] F024:L250 `void SetStop() const` — 捕获当前段索引作为停止位置。
- [x] F024:L255 `void ResetStop() const` — 还原 `UINT_MAX` 哨兵。
- [x] F024:L260 `bool IsStopSet() const` — 查询哨兵是否已替换，不判断是否已到该段。
- [x] F024:L495 `BYTE GetType(UINT u) const` — `TypeMask` 去掉接合/gap 等属性位，只留段种类。

**Q13-NE03**：`NativeGeneratedPath.cs`:51–59/209–238 消费快照 Closed，单段索引定位固定控制槽，`Segment` 返回是否末段；其 Stop 只有布尔值，不保存段索引。记录为静态接口差项，实际影响取决于具体调用者是否读取返回/stop，不宣告等价或运行结论。保留正常混合段双向定位、精确闭合点序与 stop 生命周期待证。B03 新增 20 条，`CFigureData` 累计 50 条、仍部分；其他读取、形状初始化与 `CFigure` 包装留后续。

<a id="q13-geometry-access"></a>

## B04 · `CFigureData` 矩形查询、坐标更新及存储视图

- [x] F024:L191 `bool IsAParallelogram() const` — 读 Rectangle 标志，表达来源，不重新做几何判定。
- [x] F024:L271 `void SetAsRectangle()` — 只置 Rectangle 标志，不写点或类型。
- [x] F023:L333 `bool IsAxisAlignedRectangle() const` :333–369 — 检查闭合、五点四段及前四点两种轴顺序；不是单看 Rectangle 标志，也不重新读取每段类型。
- [x] F023:L383 `void GetAsRectangle(MilRectF &rect) const` :383–396 — 从槽 0、2 写对角矩形，不重新排序。
- [x] F023:L467 `void GetAsWellOrderedRectangle(MilRectF &rect) const` :467–496 — 按 X/Y 分别排序两个对角；相等坐标仍可给零跨度。
- [x] F023:L407 `void GetParallelogramVertices(MilPoint2F *pVertices, const CMILMatrix *pMatrix) const` :407–434 — 按原序复制前四点或逐点变换到调用方，不改自身。
- [x] F023:L444 `void GetRectangleCorners(MilPoint2F *pVertices) const` :444–454 — 在轴对齐前提下复制槽 0、2，不暴露数组地址。
- [x] F023:L620 `HRESULT Copy(const CFigureData &other)` :620–635 — 正常不同对象间，按容量是否大于来源计数两倍选择收缩，复制 flags 及两数组，不复制游标或 stop。
- [x] F023:L716 `void Reverse()` :716–742 — 分别反转点和整字节类型序列，属性随各类型字节移动；不改 flags 或重置游标。
- [x] F023:L753 `void Transform(const CBaseMatrix &matrix)` :753–760 — 按现有点数原地变换，保留段类型、flags 及游标。
- [x] F024:L443 `MilPoint2F *GetRawPoints() const` — 借用可写的点缓冲，不能把 const 方法当作深只读或持有独立数组。
- [x] F024:L448 `UINT GetPointCount() const` — 读点存储计数。
- [x] F024:L454 `BYTE *GetRawTypes() const` — 借用可写类型缓冲，不屏蔽属性位。
- [x] F024:L459 `UINT GetSegCount() const` — 读类型存储计数。

**Q13-NE04**：候选 `NativeGeneratedPath.cs`:51–92 从快照另建数组，:209–215 提供快照属性回调（含固定假回调），不是原矩形识别、原地 Reverse/Transform 或 Copy 的实现证据。正常兼容性须区分矩形来源标志与反射后对角排序，并核变换前后点序和借用时点。B04 新增 14 条，`CFigureData` 累计 64 条、仍部分；`SetFrom`、原始数据导入、图元初始化与 `CFigure` 留后续。

<a id="q13-import"></a>

## B05 · `CFigureData` 导入与图元初始化

- [x] F023:L512 `HRESULT SetFrom(const IFigureData &other, const CMILMatrix *pMatrix)` — 非自别名的正常路径重置点/段数组但不统一清 flags；将来源 Rectangle/NoFill 按条件置位，复制首点并遍历段，变换（若提供）按 1/3 点处理，记录 Curved、smooth 与 gap。以 `SetToNextSegment` 控制遍历，不消费 `GetCurrentSegment` 的 stop 返回；来源闭合时置标志而不补段。
- [x] F023:L1345 `HRESULT InitFromRawData(UINT cPoints, UINT cSegments, MilPoint2D *pPoints, byte *pTypes, CMILMatrix *pMatrix)` — 正常非空段数据按 double→float→可选变换顺序追加点，仅剥首类型的 Closed 位，并把它迁至 figure 标志；直接复制其余类型，不走 AddAndSetTypes，亦不重算 Curved/HasGaps。DBG 计数检查不是运行期解析器。
- [x] F024:L374 `HRESULT BezierToPtR(const GpPointR &pt1, const GpPointR &pt2, const GpPointR &pt3)` — 窄化三点后转发，接合使用默认值。
- [x] F024:L390 `HRESULT BezierToPtF(const MilPoint2F &pt1, const MilPoint2F &pt2, const MilPoint2F &pt3)` — 直接转发三点坐标，接合使用默认值。
- [x] F023:L911 `HRESULT ArcTo(FLOAT xRadius, FLOAT yRadius, FLOAT rRotation, BOOL fLargeArc, BOOL fSweepUp, FLOAT xEnd, FLOAT yEnd)` — 从已开始未闭合的末点调 ArcToBezier；零片走直线，多片时先追加 `pt+3` 的 smooth 批、再追加 `pt` 的非强制 smooth 单片，按实际消费顺序登记；正常结束置 Curved，不以是否写了曲线段作唯一条件。
- [x] F023:L1011 `void InitBufferWithRectanglePoints(MilPoint2F *pts, const MilRectF &rect)` — 向外部四槽按左上、右上、右下、左下写点，不附带闭合点。
- [x] F023:L1037 `void InitBufferWithRoundedRectanglePoints(MilPoint2F *pts, const CMilRectF &rect, REAL rRadiusX, REAL rRadiusY)` — 半径分别夹到对应半边长，按 `1−ARC_AS_BEZIER` 写十六槽曲直段点，不持有外部缓冲。
- [x] F023:L1082 `HRESULT InitAsRectangle(const CMilRectF &rect)` — 空 figure 正常写四角及重复首点、四个直线类型，置 Closed 和 Rectangle。
- [x] F023:L1125 `HRESULT InitAsEllipse(REAL rCenterX, REAL rCenterY, REAL rRadiusX, REAL rRadiusY)` — 右侧极点起步，十三点、四个 smooth cubic，置 Curved/Closed；点序为原专用 tessellation 依赖。
- [x] F023:L1179 `HRESULT InitAsRoundedRectangle(const CMilRectF &rect, REAL rRadiusX, REAL rRadiusY)` — 十七点、八段从左上弧开始交替 cubic/line，复制闭合点，两种类型皆 smooth 并随 GapState 附加 gap；置 Curved/Closed。
- [x] F023:L1260 `HRESULT InitAsBeveledRectangle(const CMilRectF &rect, REAL rBevelOffset)` — 斜角偏移夹在零到较短边一半，九点八直线，继承 gap 而非强制 smooth，置 Closed。

**Q13-NE05**：候选 `NativeGeneratedPath.cs`:51–92 复制已生成的形状/控制点快照，不能证明原 `SetFrom` 对已有 flags 的保留、Closed 位迁移、圆弧片序或专用 tessellation 点序等价。以正常点段序列、相同有效输入的闭合和变换顺序为待证，不由 DBG 判断推出配置结论。B05 新增 11 条，`CFigureData` 累计 75 条，显式类体及宏体对账完成；自由助手、`CFigure` 及组末另片。

<a id="q13-closeout"></a>

## B06 · `CFigure` 包装与组末

- [x] F024:L541 `CFigure()` — 将内嵌 `m_oData` 绑定给 `CFigureBase`，不是外置共享数据。
- [x] F024:L546 `virtual ~CFigure()` — 空体，内嵌数据随对象析构。
- [x] F024:L551 `virtual HRESULT StartAt(REAL x, REAL y)` — 转发起点。
- [x] F024:L557 `virtual HRESULT LineTo(REAL x, REAL y, bool fSmoothJoin)` — 转发直线与 smooth。
- [x] F024:L566 `virtual HRESULT BezierTo(REAL x2, REAL y2, REAL x3, REAL y3, REAL x4, REAL y4, bool fSmoothJoin)` — 按参数次序转发三点与接合位。
- [x] F024:L579 `virtual HRESULT Close()` — 委托 B03，不再单独补端点。
- [x] F024:L584 `virtual void SetStrokeState(BOOL fValue)` — builder 接口入口，委托数据状态。
- [x] F024:L589 `VOID SetFillable(BOOL fValue)` — 委托数据的 fillable 标志。
- [x] F024:L594 `VOID Reset(bool shrink=FALSE)` — 原样传 shrink，无独立游标清理。
- [x] F024:L601 `virtual bool IsClosed() const` — 委托数据查询。
- [x] F024:L606 `virtual const MilPoint2F &GetEndPoint() const` — 借用内嵌末点，不是副本。
- [x] F024:L611 `const CFigureData &GetData() const` — 同样借用内嵌数据。
- [x] F023:L1422 `HRESULT Clone(CFigure *&pClone) const` ↔ F024:616–617 — 分配新包装，正常用 `SetFrom` 重建数据后才交出；不是原点数组或枚举状态的逐位复制。
- [x] F024:L620 `VOID SetStrokeState(bool fValue)` — bool 重载，独立体；转到同一数据标志。
- [x] F024:L625 `HRESULT BeziersTo(const MilPoint2F *rgPoints, INT count)` — 透传批曲线。
- [x] F024:L634 `HRESULT LinesTo(const MilPoint2F *rgPoints, INT count)` — 透传批直线。
- [x] F024:L643 `HRESULT ArcTo(FLOAT xRadius, FLOAT yRadius, FLOAT rRotation, BOOL fLargeArc, BOOL fSweepUp, FLOAT xEnd, FLOAT yEnd)` — 透传半径、旋转、弧标志与终点，不重排底层段。
- [x] F024:L656 `void Reverse()` — 委托原地反转，不建替代数据。

F024:531 的堆宏按 `MemUtils.h`:221–227 本调用点记六体；F024:538 私有赋值无定义不计。

- [x] F024:L531/01 `operator new(size_t)` — 单体 ProcessHeap 分配。
- [x] F024:L531/02 `operator new[](size_t)` — 同堆数组分配。
- [x] F024:L531/03 `operator delete(void *)` — 单体归还同堆。
- [x] F024:L531/04 `operator delete[](void *)` — 数组归还同堆。
- [x] F024:L531/05 `operator new(size_t, void *)` — 直接返回 placement 地址。
- [x] F024:L531/06 `operator delete(void *, void *)` — 配对释放体归还同堆。

另有 F023 自由定义，不计类：

- [x] F023:L48 `void DumpXY(PCWSTR pStr, double x, double y)` — DBG 条件体，跟踪开关开启才输出文字与坐标；DUMP_XY 调用不重计。
- [x] F023:L985 `void ClampRoundedRectangleRadius(REAL rDimension, REAL &rRadius)` — 正常非负参数下单轴半径超过半边长才修改，供 B05 点集助手用。

**Q13-NE06**：`NativeGeneratedPath.cs`:42–92/113–135 所有权集中在快照包装，不能直接等同于内嵌 `CFigureData`、借用末点、`Clone` 或原堆的生命周期。基类行为留 Q14，shape 消费留 Q31；实际 DBG、LINE_SHAPES 与堆配置/ABI 待证。F023:24 PCH、:28–31 meter、:33–40 flags、:43–61 调试开关/转发宏均为相关支持，不增体。B06 新增 26 条（CFigure 18 显式＋6 堆宏＋2 自由定义）。Q13 组末 **101 条 / 2 类**，类体 CFigureData 75、CFigure 24，另 2 个自由函数；正式门未勾、Q13-NE01–06 保留，四格 NotRun，Stage3GlobalLocked。
