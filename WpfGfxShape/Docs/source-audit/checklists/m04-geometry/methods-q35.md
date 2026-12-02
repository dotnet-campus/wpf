# M04/Q35：描边扩展职责账

[任务](checklist-002.md#L62) · [队列](../../plans/m04-geometry/queue-001.md#L45) · [权威计数](class-progress.md)

F055 `strokefigure.cpp`、F056 `strokefigure.h`。按物理定义计，声明、其他组引用及条件分支不复计。当前为部分范围，不把已登记数作为全组分母。

<a id="q35-sink-interface"></a>

## B01 · `CWideningSink` 默认输出合同

- [x] F056:L1667 `CWideningSink()`、L1668 `virtual ~CWideningSink()` — 两个空体，基类不持有或释放 rail。
- [x] F056:L1742 `virtual HRESULT CapFlat(const GpPointR *, RAIL_SIDE)` — 默认无输出并成功，派生可覆盖。
- [x] F056:L1762 `virtual HRESULT AddFigure()` — 默认成功但不建 figure。
- [x] F056:L1777 `virtual bool Aborted()` — 默认不中止。

F056:1670–1775 的 11 条纯虚声明不计；分别涵盖起点、两个 QuadTo、曲线楔、Bezier 端帽、当前点对、内角、三角端帽、折线楔、交换 rail 及填充。不能从签名证明生命周期、特殊 sink 或 HRESULT 的实际消费。五个本地定义完成；派生 sink 尚未核。

<a id="q35-widener-state"></a>

## B02 · `CWidener` 初态及目标绑定

- [x] F055:L361 `CWidener(GpReal rTolerance)` — 保存容差，初态首尾 Flat、连接 Round；内部 pen 为目标，线段/cubic 使用相同容差，dasher 接内部 pen。
- [x] F056:L1490 `const CPen &GetPen() const` — 借用内部 pen。
- [x] F056:L1495 `void SetTarget(CPenInterface *pTarget)` — 同一目标指针写入 widener 及两个段对象，不执行描边。

<a id="q35-widener-init"></a>

## B03 · 输入笔初始化（复杂独占）

- [x] F055:L387 `HRESULT Initialize(const CPlainPen &pen, CWideningSink *pSink, const CMILMatrix *pMatrix, const CMILSurfaceRect *prcViewable, bool &fEmpty)` — 复制端帽/虚线帽及连接，单位阵归空；可选视域先外扩，内部笔初始化的反值作为空笔输出。实线指向笔，其他样式接 dasher 并初始化它；条件复合笔走 E_NOTIMPL，未验证实际开关。

<a id="q35-widener-segment"></a>

## B04 · 当前段及裁剪参数（复杂独占）

- [x] F055:L485 `bool SetSegmentForWidening(const IFigureData &oFigure, GpPointR &ptFirst, const CMILMatrix *pMatrix) const` — 仅 `GetCurrentSegment` 返回真时使用末端裁剪并判裁剪区间是否空；按段种类准备 cubic 或线段并记录指针。此处消费的是 figure 返回值，不能仅按“最后一段”注释解释；Q13 的返回合同是 stop。

<a id="q35-widener-figure"></a>

## B05 · 图形级入口（复杂独占）

- [x] F055:L530 `HRESULT Widen(const IFigureData &oFigure, CStartMarker *pStartMarker, CEndMarker *pEndMarker) const` — 空 figure 不描边；非空先初始化落笔实际/预期状态和 [0,1] 裁剪，再按闭合派发；标记只交开放路径。仅起点与空 figure 区分。

**Q35-NE01**：候选 `GeneratedStrokeGeometry.cs`:18–35/84–109 的形状分派及可选 dash/widen 消费尚不证明原 pen 目标、视域、裁剪 stop、闭合分支或 rail 回调等价。实际配置、产物和兼容性待证。B01–B05 计 11 条（CWideningSink 5、CWidener 6），前者本地完成、后者部分；正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="q35-widener-traversal"></a>

## B06–B09 · `CWidener` 遍历（复杂体各独立）

- [x] **B06** F055:L589 `HRESULT WidenOpenFigure(const IFigureData &oFigure, CStartMarker *pStartMarker, CEndMarker *pEndMarker) const` — 起始帽默认用首帽；标记配置可先处理尾再首并裁剪，首标记可留下起步游标，否则显式定位首段。首段为 gap 则改虚线帽，循环分派 gap/实段并维护 smooth；正常有待收束笔划才 EndStrokeOpen。出口重置 figure stop。
- [x] **B07** F055:L693 `HRESULT WidenClosedFigure(const IFigureData &oFigure) const` — 无段早退；无 gap 时真正闭合，记录首个有效段起点/方向用于闭合连接。含 gap 时按开放笔划处理，首段 gap 用虚线帽，否则用可拼接平帽并在末尾处理接合。无 gap 且未实际起笔的退化路径用双圆帽的开放收束，不等同空 figure。
- [x] **B08** F055:L865 `HRESULT DoGap(const IFigureData &oFigure) const` — 若前一段仍预期描边，以虚线帽结束既有笔划，再清预期和实际落笔；本体不读 figure 参数。
- [x] **B09** F055:L900 `HRESULT DoSegment(const IFigureData &oFigure) const` — 首段或 gap 后取变换过的段起点；按 trim 准备段，空裁剪早退。无有效首切向记录跳过状态；有效且已落笔先补连接，否则开始笔划并可记闭合起点、清首端裁剪；Widen 后更新来向及跳过状态。

**Q35-NE02**：候选 `SoftwareStrokeWidening.cs` 及 `GeneratedStrokeGeometry.cs`:101–109 只作入口对照；仍须分开核开放/闭合、有 gap、退化切向及首末帽次序，不能用“绘制同样的轮廓”替代消费证据。B06–B09 新增 4 条，B09 末 CWidener 10 条、组 15 条。

<a id="q35-widener-aux"></a>

## B10 · `CWidener` 视域与标记辅助

- [x] F056:L1505 `HRESULT GetViewableInflated(const CMILSurfaceRect *prcViewable, const CPlainPen &pen, const CMILMatrix *pMatrix, CMilRectF *prcViewableInflated)` — 取笔 extents 构成等分量向量，可选矩阵仅按向量变换并取分量绝对值，再向两侧扩视域。不等同于实际描边边界。
- [x] F055:L997 `HRESULT SetForLineShape(const CWidener &other, const CLineShape &shape, CWideningSink *pSink, bool &fEmpty)` — 启用标记时，覆盖笔则用标记几何及原 widener 矩阵/容差初始化，否则复用原帽/连接并复制原笔状态到新 sink；两路都直接绑定 pen，不接 dasher。禁用分支不实现标记路线。
- [x] F055:L1053 `HRESULT WidenLineShape(const CShape &shape, const CMILMatrix *pMatrix)` — 保存定位矩阵，逐 figure 调 Widen，显式不嵌套首尾标记。

**Q35-NE03**：`NativeStrokeReader.cs`:36–42 的候选入口不消费非空标记槽，不能外推全部托管入口；正常视域外扩、定位矩阵及复用笔的消费仍待证。F056:1409–1601 本地 CWidener 对账 **13 条**，B10 新增 3，批末组局部 18。配置与产物待证。

<a id="q35-rail-output"></a>

## B11–B15 · `CRail` 存储与拼接

- [x] F056:L1620 `CRail()`、L1621 `virtual ~CRail()` — 两空体，图形数据由 Q13 基类维护。
- [x] F056:L1623/01 `operator new(size_t)`、/02 `operator new[](size_t)` — 计量 ProcessHeap 单体及数组分配。
- [x] F056:L1623/03 `operator delete(void *)`、/04 `operator delete[](void *)` — 同堆归还。
- [x] F056:L1623/05 `operator new(size_t, void *)`、/06 `operator delete(void *, void *)` — 返回 placement 地址及配对同堆释放。六体按 `MemUtils.h`:221–227 在本调用点计。
- [x] F055:L2803 `HRESULT ExtendTo(const GpPointR &ptTo, const GpPointR &vec, const GpPointR &pt1, const GpPointR &pt2, const GpPointR &ptSpine, CShape &shape)` — 偏移向量与来向点积为负时，先附加覆盖折线，再在 rail 经过脊点；最后到目标。复杂体独占。
- [x] F055:L2847 `HRESULT SetCurrentPoint(const GpPointR &P)` — 非空调用 `P.Set(m_rgPoints.Last())` 写末点，空则返回 E_UNEXPECTED。const 形参的 Set 合同另归点类型。
- [x] F055:L2866 `HRESULT ReverseJoin(const CRail &other)` — 不足一段跳过；假定两 rail 末点重合，跳过对方末点，逆序追加其点与类型，不改来源。复杂体独占。

<a id="q35-shape-sink"></a>

## B16–B21 · `CShapeWideningSink` 输出与所有权

- [x] F055:L2921 `CShapeWideningSink(CShape &oShape)` — 借用输出，关闭拟合、左右 rail 为空。
- [x] F055:L2936 `~CShapeWideningSink()` — 删除尚持有的两 rail。
- [x] F055:L2948 `HRESULT StartWith(const GpPointR *ptOffset)` — 建两个 rail，两者都用右偏移点起步，左侧因此可开始端帽；失败删除并清槽。
- [x] F055:L2989 `HRESULT QuadTo(const GpPointR *ptOffset)` — 简单线段向左右各添对应点，先左后右。
- [x] F055:L3016 `HRESULT QuadTo(const GpPointR *ptOffset, const GpPointR &vecSeg, const GpPointR &ptSpine, const GpPointR &ptSpinePrev)` — 曲线两侧分别 ExtendTo，传不同顺序的补片顶点以及同一来向/脊点，避免把此重载视作直接 QuadTo。
- [x] F055:L3054 `HRESULT CurveWedge(RAIL_SIDE side, const GpPointR &ptBez_1, const GpPointR &ptBez_2, const GpPointR &ptBez_3)` — 指定侧添加一 cubic。
- [x] F055:L3075 `HRESULT BezierCap(const GpPointR &, const GpPointR &pt0_1, const GpPointR &pt0_2, const GpPointR &ptMid, const GpPointR &pt1_1, const GpPointR &pt1_2, const GpPointR &ptEnd)` — 两 arc 均添到左 rail，忽略首参。
- [x] F055:L3108 `HRESULT SetCurrentPoints(const GpPointR *P)` — 左右分别覆盖当前末点。
- [x] F055:L3129 `HRESULT DoInnerCorner(RAIL_SIDE side, const GpPointR &ptCenter, const GpPointR *ptOffset)` — 内侧先到角中心，再到该侧新偏移点。
- [x] F055:L3154 `HRESULT CapTriangle(const GpPointR &ptStart, const GpPointR &ptApex, const GpPointR &ptEnd)` — 起点已在左 rail，以两条边经过顶点至末点。
- [x] F055:L3183 `HRESULT CapFlat(const GpPointR *ppt, RAIL_SIDE side)` — 将左 rail 末点置为对边起点，再连至指定侧端点。
- [x] F055:L3215 `HRESULT AddFill(const CShape &oShape, const CMILMatrix &matrix)` — 仅可填 figure 复制到目标再变换，不执行真正并集或导入子填充规则。
- [x] F055:L3249 `HRESULT AddFigure()` — 左 rail 接右 rail 的逆序并删除右 rail；有段才 Close 并向 CShape 转移所有权，成功后清左引用。
- [x] F055:L3276 `HRESULT SwitchSides()` — 保留原左末点，各自画到另一侧；不是交换 rail 指针。
- [x] F055:L3295 `HRESULT PolylineWedge(RAIL_SIDE side, UINT count, const GpPointR *pPoints)` — 向一侧依序追加线段。
- [x] F056:L1905 `const GpPointR GetCurrentPoint(RAIL_SIDE side) const` — 以值返回指定 rail 末点。

**Q35-NE04**：候选 `GeneratedStrokeGeometry.cs`:23–77 及其通用 widen 调用只作轮廓对照；未验证原两 rail 逆序拼接、折返补片、左 rail 端帽及 AddFigure 所有权合同。CRail 11 条、CShapeWideningSink 16 条已本地对账；本片合计新增 27 条／2 类，B21 末 Q35 局部 45 条。

<a id="q35-bounds-sink"></a>

## B22–B25 · `CStrokeBoundsSink` 边界累积

并排条目按各定义计数；本类仅收形状界，不建轮廓。

- [x] F056:L1935 `CStrokeBoundsSink()`、L1939 `~CStrokeBoundsSink()` — 空体，由累加器管理起始状态。
- [x] F056:L1947 `HRESULT StartWith(const GpPointR *ptOffset)` — 右偏移点纳界，同时初始化两侧当前点为它。
- [x] F056:L1959 `HRESULT QuadTo(const GpPointR *ptOffset)`、L1968 `HRESULT QuadTo(const GpPointR *ptOffset, const GpPointR &, const GpPointR &, const GpPointR &)` — 两者都只纳两个偏移点；不消费来向和脊点。
- [x] F056:L1983 `HRESULT CurveWedge(RAIL_SIDE side, const GpPointR &ptBez_1, const GpPointR &ptBez_2, const GpPointR &ptBez_3)` — 用该侧当前点作曲线首点累界，推进到末点。
- [x] F056:L2003 `HRESULT BezierCap(const GpPointR &ptStart, const GpPointR &pt0_1, const GpPointR &pt0_2, const GpPointR &ptMid, const GpPointR &pt1_1, const GpPointR &pt1_2, const GpPointR &ptEnd)` — 用左当前点而非 ptStart 作为首弧起点，两弧依序累界，再推进左当前点。
- [x] F056:L2026 `HRESULT SetCurrentPoints(const GpPointR *P)` — 两点同时纳界并改当前值。
- [x] F056:L2035 `HRESULT DoInnerCorner(RAIL_SIDE side, const GpPointR &, const GpPointR *ptOffset)` — 只换该侧当前点，不立即扩界，也不读内角中心。
- [x] F056:L2048 `HRESULT CapFlat(const GpPointR *pPt, RAIL_SIDE side)` — 所选端点纳界并更新左当前点。
- [x] F056:L2060 `HRESULT CapTriangle(const GpPointR &ptStart, const GpPointR &ptApex, const GpPointR &ptEnd)` — 纳顶点和终点，左当前点置终点；首点未用。
- [x] F056:L2075 `HRESULT PolylineWedge(RAIL_SIDE side, UINT count, const GpPointR *pPoints)` — 依次纳界，有点才推进该侧。
- [x] F056:L2095 `HRESULT AddFill(const CShape &oShape, const CMILMatrix &matrix)` — 委托仅填充项、带变换的 UpdateBounds；不是向 shape 添加轮廓。
- [x] F056:L2105 `HRESULT SwitchSides()` — 交换两个当前点，不扩界。
- [x] F056:L2114 `HRESULT SetRect(CMilRectF &rect)`、L2122 `BOOL NotUpdated() const` — 读取累加器矩形与未更新状态，具体累加器体归 Q37。
- [x] F056:L2129 `void UpdateWith2Points(const GpPointR *P)` — 左右都纳界，再更新两侧当前位置。

**Q35-NE05**：`GeneratedStrokeGeometry.cs`:59–77 的矩形偏移界和候选 widen 边界不能证明原曲线极值、内角只改游标、端帽尖点及 Q29 的未更新单点回退一致。B22–B25 新增 **17 条／1 类**，本地 CStrokeBoundsSink 完成；B25 末组局部 62 条。

<a id="q35-hit-sink"></a>

## B26–B31 · `CHitTestSink` 命中分解与双侧游标

- [x] F056:L2189 `CHitTestSink(CHitTest &tester)`、L2198 `virtual ~CHitTestSink()` — 借用测试器并清两命中位；析构空体。
- [x] F055:L4598 `HRESULT StartWith(const GpPointR *ptOffset)` — 两侧当前点同设右偏移，不先判命中。
- [x] F055:L4619 `HRESULT QuadTo(const GpPointR *ptOffset)` — 测旧右→旧左→新左→新右→旧右的四边，横向内边的命中计 inside，轮廓两边计 near；未提前结束再用 winding 非零确定内部，出口推进两侧。
- [x] F056:L2213 `HRESULT QuadTo(const GpPointR *ptOffset, const GpPointR &, const GpPointR &, const GpPointR &)` — 忽略额外来向/脊点，走同一四边测试。
- [x] F055:L4656 `HRESULT CurveWedge(RAIL_SIDE side, const GpPointR &ptBez_1, const GpPointR &ptBez_2, const GpPointR &ptBez_3)` — 以对侧当前点作楔心，辐射边计 inside，曲边计 near；未提前结束用 winding，出口更新该侧末点。
- [x] F055:L4694 `HRESULT BezierCap(const GpPointR &ptStart, const GpPointR &pt0_1, const GpPointR &pt0_2, const GpPointR &ptMid, const GpPointR &pt1_1, const GpPointR &pt1_2, const GpPointR &ptEnd)` — 从左当前点测试两弧，闭线按内部边；非早退时记 winding，出口置左末端。实际不读 ptStart。
- [x] F055:L4736 `HRESULT SetCurrentPoints(const GpPointR *P)` — 走 QuadTo，更新同时判命中，不是纯赋值。
- [x] F055:L4754 `HRESULT DoInnerCorner(RAIL_SIDE side, const GpPointR &, const GpPointR *ptOffset)` — 仅换内侧游标，不发命中测试。
- [x] F055:L4778 `HRESULT CapTriangle(const GpPointR &ptStart, const GpPointR &ptApex, const GpPointR &ptEnd)` — 从左当前点经尖与末点测 near，回起点边测 inside；未早退算 winding，出口写左末点。实际不读 ptStart。
- [x] F055:L4812 `HRESULT CapFlat(const GpPointR *pPt, RAIL_SIDE side)` — 两基点之间测 near，出口左点取所选端。
- [x] F055:L4840 `HRESULT AddFill(const CShape &oShape, const CMILMatrix &matrix)` — 暂换 tester 矩阵，调用 Q29 仅填充 figure 测试，正常返回后才恢复矩阵；写 near 位并合并 winding 内部判定。不同于其他体的正命中累加约定，实际消费仍待证。
- [x] F055:L4872 `HRESULT SwitchSides()` — 先测左右连线近边，再在出口交换当前点。
- [x] F055:L4896 `HRESULT PolylineWedge(RAIL_SIDE side, UINT count, const GpPointR *pPoints)` — 对侧为楔心，辐射边测 inside、折线边测 near，未早退再查 winding；有点才更新该侧。
- [x] F056:L2305 `const GpPointR GetCurrentPoint(RAIL_SIDE side) const` — 按值读指定侧。
- [x] F056:L2313 `bool Aborted() const`、L2319 `bool WasHit() const`、L2324 `bool WasHitNear() const` — 前二同为两命中位之或，最后只读 near。派生 Aborted 带 const，基类 F056:1777 不带 const；不当作覆写或据此推出经基类能提前停止。

**Q35-NE06**：F055 的 `QUIT_IF_NEAR/INSIDE` 是语句宏，不另计；它们将 tester 早退区分成轮廓近边和内部拼接。候选覆盖判断不证明相同分解、矩阵恢复或提前退出。Q15 的 DoBezierR 及 Q29 的调用仅引用。B26–B31 新增 **18 条／1 类**，CHitTestSink 本地完成；B31 末组局部 80 条。

<a id="q35-pen-state"></a>

## B32–B40 · 笔接口、几何配置与偏移

- [x] F056:L290 `HRESULT CPenInterface::AcceptPointAndTangent(const GpPointR &pt, const GpPointR &vec, bool fLast)` — 将展平点、切向与末点标志传 AcceptCurvePoint；线点由另一入口接收。其余七条纯虚声明不计；本类本地一体。
- [x] F055:L1089 `CPen::CPen()`、F056:L500 `virtual ~CPen()`、L523 `GpReal GetRadius() const` — 分别建立默认 Round、半径/阈值等基本值，空析构和只读半径；不把构造当有效笔配置。
- [x] F055:L1113 `bool CPen::Set(const CPenGeometry &geom, const CMILMatrix *pMatrix, GpReal rTolerance, const MilRectF *prcViewableInflated)` — 先核可用笔形，保存线性 world→device、连接和斜接限制，限制乘半径并保留平方；视域按值复制或取消有效位。
- [x] F055:L1167 `void CPen::Copy(const CPen &pen)` — 复制所列基础量；源码先给 m_oMatrix 赋原笔形矩阵，随后又给 m_oMatrix 赋原 world→device 矩阵，并未在该句写 m_oWToDMatrix。按实际赋值登记，不称逐位复制或判定运行缺陷。
- [x] F055:L1208 `bool CPen::SetPenShape(const CPenGeometry &geom, const CMILMatrix *pMatrix, GpReal rTolerance)` — 用半宽半高和角建立形状，折入可选变换，估是否过细；各向同性归入圆半径，其他走 Finalize/逆变换和单位半径；细化阈值乘半径平方供点积比较。复杂体独占。
- [x] F055:L1332 `GpReal CPen::ComputeRefinementThreshold(GpReal rMaxRadiusBound, GpReal rTolerance)` — 半径界小于容差时取 −2 禁用余弦触发，否则取 `2*(1−tolerance/r)^2−1`。
- [x] F055:L1368 `HRESULT CPen::AcceptCurvePoint(const GpPointR &point, const GpPointR &vecTangent, bool fLast)` — 正常近零切向沿用上个半径向量；细化须同时满足点积阈值和可见性，先圆顺旧切向到弦、处理新点再圆顺至新切向，末点额外刷新内侧；其他直接更新偏移并处理点。出口总记前一点及切向。复杂体独占。
- [x] F055:L1489 `HRESULT CPen::ComputeRadiusVector(const GpPointR &vecDirection, GpPointR &vecRad) const` — 非圆先逆变换，有限非零范数才归一到笔空间半径。
- [x] F055:L1546 `void CPen::SetRadiusVector(const GpPointR &vecRad)`、L1567 `HRESULT CPen::UpdateOffset(const GpPointR &vecDirection)` — 前者写已有半径向量再求偏移，后者先由方向算半径向量再更新偏移。
- [x] F055:L1591 `void CPen::GetOffsetVector(const GpPointR &vecRad, GpPointR &vecOffset) const`、L1613 `GpPointR CPen::GetPenVector(const GpPointR &vecRad) const` — 前者先右转再对非圆施正矩阵，后者只作非圆正变换，不交换两者职责。
- [x] F055:L1644 `void CPen::GetSqWidth(const GpPointR &V, GpReal &rNumerator, GpReal &rDenominator) const` — 圆笔返回直径平方/1，椭圆按 V 的垂向经矩阵列变换求分子，方向长度平方作分母，避免本层开根和除法。
- [x] F055:L1712 `bool CPen::GetTurningInfo(const GpPointR &vecIn, const GpPointR &vecOut, GpReal &rDet, GpReal &rDot, RAIL_SIDE &side, bool &f180Degrees) const` — 点积和 determinant 比例阈值区分几乎共线，同向返回无转弯，反向报告 180°，其余取 determinant 符号定外侧。

**Q35-NE07**：`NativeStrokeReader.cs`:18–31 提供椭圆变换候选，不证明原空笔阈值、原地复制行为、非圆逆变换、可见性细化及末点刷新等价。Q11 笔元数据、Q07 展平器及后继 CSimplePen 消费不重计；RoundTo/ProcessCurvePoint 在 CPen 仅纯虚。新增 16 条／2 类（CPenInterface 1、CPen 15），B40 末局部 96 条。

<a id="q35-simple-stroke"></a>

## B41–B44 · `CSimplePen` 初始化、偏移输出与收束

以下均为 `CSimplePen` 成员；Q35 仍未到组末，连接算法另片。

- [x] F056:L666 `CSimplePen()`、L691 `virtual ~CSimplePen()` — 初始目的 sink 为空；析构空体，不接管借用 sink。
- [x] F056:L671 `bool Initialize(const CPenGeometry &geom, const CMILMatrix *pMatrix, GpReal rTolerance, const MilRectF *prcViewableInflated, CWideningSink *pSink)`、L693 `void SetFrom(const CPen &pen, CWideningSink *pSink)` — 一路先绑 sink 再委托 Set，另一路先复制 CPen 基础状态再绑 sink；不能视作同一配置合同。
- [x] F055:L1773 `HRESULT SetCurrentPoints(const GpPointR &ptLeft, const GpPointR &ptRight)` — 保存双侧并转发 sink，转发前已更新本地状态。
- [x] F055:L1847 `HRESULT StartFigure(const GpPointR &pt, const GpPointR &vecSeg, bool, MilPenCap::Enum eCapType)` — 非零来向先算偏移，记录始点和方向，建立左右偏移并 StartWith，再以反向来向发首帽；本体不读闭合参数。
- [x] F055:L1887 `HRESULT AcceptLinePoint(const GpPointR &point)`、L1905 `HRESULT ProcessCurvePoint(const GpPointR &point, const GpPointR &vecSeg)` — 均按当前偏移给双侧点；线点更新前一点后走简单 QuadTo，曲线把弦向、当前和先前脊点传扩展 QuadTo，不在本体推进前一点。
- [x] F055:L2705 `HRESULT EndStrokeOpen(bool fStarted, const GpPointR &ptEnd, const GpPointR &vecEnd, MilPenCap::Enum eEndCap, MilPenCap::Enum eStartCap)` — 预期有描边但未起笔时，以变换后的横向作为单点描边方向开图，再输出末帽并委托 AddFigure。
- [x] F055:L2747 `HRESULT EndStrokeClosed(const GpPointR &ptEnd, const GpPointR &vecEnd)` — 以平帽桥接后提交图形；与图形闭合角的计算分开。
- [x] F055:L2775 `bool Aborted()` — 通过基类 sink 指针调用 Aborted；不将 CHitTestSink 带 const 的同名成员当作此处已验证的覆盖。

<a id="q35-simple-caps"></a>

## B45–B47 · `CSimplePen` 端帽（复杂体各独立）

- [x] F055:L1925 `HRESULT DoBaseCap(RAIL_TERMINAL whichEnd, const GpPointR &ptCenter, const GpPointR &vec, MilPenCap::Enum type)` — Square/Round 各走对应助手；Flat 用当前两侧点及端别，Triangle 用正变换半径向量朝外构造顶点并传双基点。vec 在本体不参与几何。
- [x] F055:L1976 `HRESULT DoSquareCap(RAIL_TERMINAL whichEnd, const GpPointR &ptCenter)` — 首端先保存原点及偏移、沿笔向后推，再平帽并填至原偏移，正常恢复推进状态；末端顺笔向延长后平帽。ptCenter 未参与体内计算。
- [x] F055:L2023 `HRESULT DoRoundCap(RAIL_TERMINAL whichEnd, const GpPointR &ptCenter)` — 由当前双侧点选有序起止，首端翻转沿向，在中心外构造弧中点，用 ARC_AS_BEZIER 生成两段 cubic 交 sink。

**Q35-NE08**：候选 `GeneratedStrokeGeometry.cs`:97–113 可对照单厚度、开放路径和方帽脊线延伸，但未证明原非圆笔端帽、双 cubic、退化单点收束与 rail 状态等价。B41–B47 新增 **14** 条，CSimplePen 部分，B47 末组局部 **110**。

<a id="q35-simple-joins"></a>

## B48–B55 · `CSimplePen` 连接（复杂体各独立）

- [x] F055:L2060 `HRESULT DoCorner(const GpPointR &ptCenter, const GpPointR &vecIn, const GpPointR &vecOut, MilLineJoin::Enum eLineJoin, bool fSkipped, bool fRound, bool fClosing)` — smooth 强制 Round；跨过退化段且非 Round 时暂用限制 1 的 Miter，出口恢复。取得出向偏移并判外侧；平直不产生连接。MiterClipped 超限走 Bevel，Miter 超限走有限斜接，两者在反向时分别交换侧与外移后交换；Round 委托圆弧。正常处理后更新前点、切向及偏移。
- [x] F055:L1793 `HRESULT MiterTo(RAIL_SIDE side, const GpPointR &ptMiter, const GpPointR &ptNextStart, bool fExtended)` — 常态仅发斜接点，闭合需桥接时再发下一段偏移起点。成功推进该侧游标。
- [x] F055:L2562 `bool GetMiterPoint(const GpPointR &vecRad, GpReal rDet, const GpPointR &ptIn, const GpPointR &vecIn, const GpPointR &ptNext, const GpPointR &vecOut, GpReal &rDot, GpPointR &ptMiter)` — 以行列式确认外侧延伸方向及有效除法，再求交点并在笔空间检查限制；近共线平滑方向可直接采用下一偏移点。
- [x] F055:L2293 `HRESULT DoLimitedMiter(const GpPointR &ptIn, const GpPointR &ptNext, GpReal rDot, const GpPointR &vecRadNext, RAIL_SIDE side)` — 从笔空间角度比例得到两截点，经正变换产生三点楔形及下一偏移。比例不满足阈值时不发楔；实际以该侧当前点作起始偏移。
- [x] F055:L2352 `HRESULT Do180DegreesMiter()` — 两点沿笔向外移至名义斜接限制，再让 sink 接换侧输出。
- [x] F055:L2372 `HRESULT BevelCorner(RAIL_SIDE side, const GpPointR &ptNext)` — 该侧直接到下一偏移，发单点折线楔。
- [x] F055:L2401 `HRESULT RoundCorner(const GpPointR &ptCenter, const GpPointR &ptIn, const GpPointR &ptNext, const GpPointR &vecRad, RAIL_SIDE side)` — 半径点积判断用直线、单 cubic 或双 cubic；双段在笔空间选中间半径方向，再将中点及控制向量带到输出空间。出口记录该侧下一点。
- [x] F055:L3326 `HRESULT RoundTo(const GpPointR &vecRad, const GpPointR &ptCenter, const GpPointR &vecIn, const GpPointR &vecOut)` — 根据行列式选外侧，调用 RoundCorner，不发内侧连接；成功后推进半径、偏移及前一点。

**Q35-NE09**：F056:782 `CSimplePen::DoInnerCorner` 仅见声明，原 WpfGfx 树中未定位限定定义；实际连接调用的是 sink 同名成员，两者不合计。候选取向及圆帽路径不能证明原非圆笔空间限制、闭合补楔或退化连接等价。新增 8 条；CSimplePen 本地文本完成 **22** 条，B55 末 Q35 局部 **118**。

<a id="q35-dash-buffer"></a>

## B56–B61 · `CDasher::CSegData` 与 `CDasher::CSegments` 缓冲

- [x] F056:L1095 `CSegData()` — 位置 0、非线标志；不视作一条完整可消费段。
- [x] F055:L3429 `CSegData(bool fIsALine, const GpPointR &ptEnd, const GpPointR &vecTangent, const GpPointR &vecSeg, GpReal rLocation, GpReal rDashScaleFactor, bool fBezierEnd)` — 按值保存端点、切向、段向、累计长度、尺度与标签。
- [x] F056:L1140 `CSegments()` — 游标从 1 起，逆二次型初值单位阵。
- [x] F055:L3466 `HRESULT Initialize(const CMILMatrix *pMatrix)` — 非空矩阵求逆二次型，空矩阵不重设已保存系数。
- [x] F055:L3490 `HRESULT StartWith(const GpPointR &ptStart, const GpPointR &vecTangent)` — 空缓冲前提下先写零位置首记录，非待绘段。
- [x] F055:L3517 `HRESULT Add(const GpPointR &ptEnd, const GpPointR *pTangent, bool fBezierEnd)` — 由逆二次型估变换前长度，小于 FUZZ 不追加；其余保存累计原长度、设备/原长度比、按原长度归一的弦向及线/曲标签。复杂体独占。
- [x] F056:L1164 `GpReal GetLength() const`、L1169 `bool IsAtALine() const`、L1174 `bool IsAtBezierEnd() const` — 读末累计长度、当前线段与当前 Bézier 末段标签。
- [x] F056:L1179 `bool IsLast() const`、L1184 `bool IsEmpty() const` — 判断当前是否末记录、是否尚无可处理段；单首记录也为空。
- [x] F056:L1190 `GpReal GetCurrentEnd() const`、L1195 `GpReal GetCurrentDashScaleFactor() const`、L1200 `GpPointR GetCurrentDirection() const` — 读当前累计位置、尺度与切向（非必为弦向）。
- [x] F056:L1205 `bool Increment()` — 先推进游标，到界返回真。
- [x] F055:L3567 `void Reset()` — 清段缓冲、游标归 1，保留二次型。
- [x] F055:L3580 `void ProbeAt(GpReal rLoc, GpPointR &pt, GpPointR &vecTangent, bool fAtSegEnd) const` — 到末或超过本段时取末点/切向；内部从前累计位置算偏移、负值夹零，按弦线性定位，曲线样本再线性插两端切向。复杂体独占。

**Q35-NE10**：候选 `SoftwareStrokeDashes.cs` 的分段输出不证明原 transform 前长度、丢弃短段、切向插值或末段游标合同等价。只交付两嵌套数据/缓冲类；样式序列与 flush 不计入本片。新增 **17** 条／2 类，B61 末组局部 **135**。

<a id="q35-dash-sequence"></a>

## B62 · `CDasher::CDashSequence` 初始化相位（复杂体独占）

- [x] F055:L3674 `HRESULT Initialize(const CPlainPen &pen)` — 以笔宽高绝对值最大者把偶数虚线/间隔及偏移换算为长度；累积为 `count+1` 个端点，起点先为零，总长过短时放大并夹紧端点。将偏移约束到周期（必要时模运算，仍不在范围则归零），找包含该偏移的首区间，再把全序列平移至起始相位；当前 dash 也设为初始槽。

## B63–B65 · 周期推进及坐标映射

- [x] F055:L3662 `CDashSequence()` — 初始 dash 槽 1，当前长度位置、边零点、迭代及周期长均零。
- [x] F055:L3800 `void Reset()` — 恢复初始 dash 槽、当前位置零，不清数组或迭代。
- [x] F055:L3780 `void Increment()` — 先移至当前右端再进槽；到末回槽 1、迭代加一并取平移后槽零坐标。
- [x] F056:L1265 `bool IsOnDash() const` — 当前槽奇数为虚线实段。
- [x] F056:L1270 `GpReal GetStep() const` — 当前端点减相位位置。
- [x] F056:L1275 `GpReal GetNextEndpoint() const` — 将当前区间端点换到边空间。
- [x] F056:L1280 `void PrepareForNewEdge()` — 清迭代，以当前相位作为新边空间零点，不重启 dash 序列。
- [x] F056:L1292 `void AdvanceTo(GpReal rEdgeSpaceLoc)` — 按当前周期对边位置反算相位；不自行跨槽。
- [x] F056:L1312 `GpReal GetLengthOfNextDash() const` — 取两相邻累计端点之差，末槽之后从零槽取下一区间。
- [x] F056:L1330 `GpReal DashToEdgeSpace(GpReal rDashSpaceLoc) const` — 相位减边零点、非首周期加迭代总长度。
- [x] F056:L1349 `GpReal EdgeToDashSpace(GpReal rEdgeSpaceLoc) const` — 逆映射；两方向都在迭代零时跳过周期乘积。

**Q35-NE11**：候选 `SoftwareStrokeDashes.cs` 的虚线点流不能据此证明原笔宽缩放、累积相位、边间保持和短周期处理等价。B62–B65 共新增 12 条，`CDashSequence` 本地文本完成，Q35 在 B65 末为 147。实际配置与逐段输出仍待证。

<a id="q35-dasher-output"></a>

## B66–B74 · `CDasher` 图形入口、冲刷及收束

- [x] F056:L952 `CDasher()`、L963 `virtual ~CDasher()` — 私有默认路径只预置空 pen；析构空，不接管借用 pen。
- [x] F055:L3814 `CDasher(CPen *pPen)` — 保存借用笔、默认 Flat 虚线帽，清落笔、首帽待接、忽略与视域标志。
- [x] F055:L3830 `HRESULT Initialize(const CPlainPen &pen, const CMILMatrix *pMatrix, const MilRectF *prcViewableInflated)` — 取虚线帽、可选视域值，先初始化样式序列，再按矩阵初始化段缓冲。
- [x] F055:L3869 `HRESULT StartFigure(const GpPointR &pt, const GpPointR &vec, bool fClosed, MilPenCap::Enum eCapType)` — 重置相位，按起始 dash/gap 设置笔状态。闭合且在 dash 时首帽平接等待尾部；记录缓冲首点。
- [x] F055:L3913 `HRESULT AcceptLinePoint(const GpPointR &point)`、L3928 `HRESULT AcceptCurvePoint(const GpPointR &point, const GpPointR &vecTangent, bool fLast)` — 各向缓冲追加，后者保留切向及曲线结束标签，不立即成形。
- [x] F055:L3947 `HRESULT DoCorner(const GpPointR &pt, const GpPointR &vecIn, const GpPointR &vecOut, MilLineJoin::Enum eLineJoin, bool fSkipped, bool fRound, bool fClosing)` — 先冲刷前边，仅落笔时转发连接，再用角点及出向开始下边的缓冲。
- [x] F055:L3992 `HRESULT EndStrokeOpen(bool fStarted, const GpPointR &ptEnd, const GpPointR &vecEnd, MilPenCap::Enum eEndCap, MilPenCap::Enum eStartCap)` — 最后一边冲刷；落笔或退化未起但相位为实段时，将首尾帽及 fStarted 交笔收束。源码注释的 ignored 不代表实参未用。
- [x] F055:L4028 `HRESULT EndStrokeClosed(const GpPointR &ptEnd, const GpPointR &vecEnd)` — 依待接首帽选择最后冲刷参数；末 dash 可平接首 dash，起始 gap 则用虚线帽。首帽待接而无末 dash 且非平帽时，附一个零长笔划完成首尾。
- [x] F055:L4080 `HRESULT StartANewDash(GpReal rLoc, GpReal rWorldSpaceLength, bool fAtVertex)` — 探位置与切向，以虚线预计设备长度扩大可见判断；进入时起笔，否则标忽略本 dash。
- [x] F055:L4123 `HRESULT ExtendCurrentDash(GpReal rLoc, bool fAtVertex)` — 非忽略时采样，按线/曲线转发，保留曲线结束标签。
- [x] F055:L4159 `HRESULT TerminateCurrentDash(GpReal rLoc, bool fAtVertex)` — 非忽略时采样并发虚线帽，曲线点强制末点标签；正常结束解除落笔/忽略状态。
- [x] F055:L4207 `HRESULT Flush(bool fLastEdge)` — 空缓冲直接清理；非空先同步相位与落笔，再以两类端点的较近者决定移动。末段与相位端接近则交边终点助手；段先到则延伸、推进段与相位并按需更新偏移；相位先到则收束或启新 dash 并进周期。出口重置段缓冲。复杂体独占。
- [x] F055:L4334 `HRESULT DoDashOrGapEndAtEdgeEnd(bool fLastEdge, bool fIsOnDash)` — 图形末端恰在 gap 结束可启动零长 dash 让最终端帽接手；非最后边则角处结束实段，gap 不在角上立刻起笔，并推进相位。
- [x] F056:L1041 `bool Aborted()` — 委托 pen，不新增判断。

**Q35-NE12**：候选虚线输出尚未证明闭合首末接合、视域忽略、角处相位同步及短段收束一致。16 条均属外层 CDasher，嵌套缓冲/周期不复计；B66–B74 后本类文本完成，B74 末 Q35 局部 163。

<a id="q35-segments"></a>

## B75–B81 · 段对象、裁剪与回调

- [x] **CSegment（2）** F056:L321 `CSegment()`、L324 `virtual ~CSegment()` — 两空体，无自有数据；Widen/GetFirstTangent 两纯虚不计。
- [x] **CLineSegment 初始（4）** F056:L356 `CLineSegment()`、L362 `CLineSegment(GpReal rTolerance)` — 空目标，分别按最小/传入容差乘 SQ_LENGTH_FUZZ。L371 `virtual ~CLineSegment()` 空体；L375 `void SetTarget(CPenInterface *pTarget)` 写借用目标。
- [x] F056:L373/01 `operator new(size_t)`、/02 `operator new[](size_t)`、/03 `operator delete(void *)`、/04 `operator delete[](void *)`、/05 `operator new(size_t, void *)`、/06 `operator delete(void *, void *)` — 六个 `CLineSegment` 调用点宏体：单体/数组分配及释放走计量 ProcessHeap；placement 返回地址，配对释放走同堆。
- [x] F055:L4399 `void CLineSegment::Set(double rStart, double rEnd, GpPointR &ptFirst, const MilPoint2F &ptLast, const CMILMatrix *pMatrix)` — 先变换末点，以未裁剪弦给方向，再用原弦分别裁起止，不缩放方向槽。
- [x] F055:L4439 `HRESULT CLineSegment::Widen(GpPointR &ptEnd, GpPointR &vecEnd)`、L4458 `HRESULT CLineSegment::GetFirstTangent(GpPointR &vecTangent) const` — 前者写末点与方向再通知线点；后者写弦向并按平方阈值判退化。
- [x] **CCubicSegment 初始（4）** F056:L428 `CCubicSegment()`、L433 `CCubicSegment(GpReal rTolerance)` — 内置展平器用空目标、最小或指定容差；L441 `virtual ~CCubicSegment()` 空体；L443 `void SetTarget(CPenInterface *pTarget)` 转交展平器。
- [x] F055:L4493 `void CCubicSegment::Set(double rStart, double rEnd, GpPointR &ptFirst, const MilPoint2F *ppt, const CMILMatrix *pMatrix)` — Q15 SetPoints 裁剪，首端裁过才以展平器首点改写调用方点。
- [x] F055:L4526 `HRESULT CCubicSegment::Widen(GpPointR &ptEnd, GpPointR &vecEnd)`、F056:L470 `HRESULT GetFirstTangent(GpPointR &vecTangent) const` — 前者带切向展平成功后取末点/末切向；后者直接转发首切向。Q07/Q15 不复计。

**Q35-NE13**：候选点流不证明保留未裁剪方向、首点回写、切向阈值及有切向回调等价。段职责新增 22 条／3 类（2＋13＋7）；Q35 局部 185 条。

<a id="q35-closeout"></a>

## B82–B87 · 矩阵线性部分与自由助手

- [x] **CMatrix22 构析（4）** F056:L123 `CMatrix22()` 委托单位化；F055:L49 `CMatrix22(const CMatrix22 &other)` 复制四项；F056:L133 `CMatrix22(const CMILMatrix &oMatrix)` 仅取线性四项；L142 `~CMatrix22()` 空体。
- [x] F055:L65 `void Reset()`、L78 `void Set(GpReal rM11, GpReal rM12, GpReal rM21, GpReal rM22)` — 单位化或按值写四项。
- [x] F055:L97 `void Prepend(const CMILMatrix *pMatrix)` — 非空时按当前两行乘输入的线性部分，平移值不参与。
- [x] F055:L157 `bool Finalize(GpReal rEmptyThresholdSquared, CMatrix22 &oInverse)` — 绝对行列式低于阈值返回假；负时原地消除 X 反射，再写修正矩阵的逆。与纯 Invert 区分。
- [x] F055:L205 `bool IsIsotropic(GpReal &rSqMax) const` — 线性元素精确匹配才算各向同性，报该行平方和；否则加另一行作为界。
- [x] F055:L230 `HRESULT Invert()` — 行列式零或倒数非有限时报错，不进入四项覆写；其他情况原地求逆。
- [x] F055:L276 `HRESULT GetInverseQuadratic(GpReal &rCxx, GpReal &rCxy, GpReal &rCyy)` — 先原地 Invert，再计算逆阵两行平方及双倍点积系数；不是只读访问器。
- [x] F055:L304 `void TransformColumn(GpPointR &P) const`、L321 `void Transform(GpPointR &P) const` — 列/行两种乘法，先存结果 X 以保留原输入参与 Y 计算。
- [x] F055:L337 `void PreFlipX()` — 仅取反第一行。
- [x] F056:L108 `MIL_FORCEINLINE RAIL_SIDE TERMINAL2SIDE(RAIL_TERMINAL x)`、L109 `MIL_FORCEINLINE RAIL_SIDE OPPOSITE_SIDE(RAIL_SIDE x)` — 按 0/1 约定端别转侧别与对侧，两个自由助手。

**Q35-NE14**：候选 `NativeStrokeReader.cs`:18–31 的矩阵路径不证明原反射归一、逆二次型长度或笔空间与设备空间的线性顺序等价，实际调用及 ABI 待证。常量/跟踪/命中语句宏、枚举、meter 及配对声明不另计。B82–B87 新增 16 条（矩阵 14、自由 2）；**Q35 文本组末 201 条／17 类**，Q35-NE01–14 保留，正式门未勾、四格 NotRun、Stage3GlobalLocked。
