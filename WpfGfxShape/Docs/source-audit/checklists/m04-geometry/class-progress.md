# M04 类级静态进度（权威汇总）

[模块验收](index.md) · [Q01 紧凑组账](methods-q01.md) · [唯一领取入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)

模块约 106 类仅为[排程估值](../../inventory/module-class-scale.md)，不是实证分母。模块方法完整分母仍为 Unknown / MethodInventoryIncomplete；下列仅按已落盘的独立原定义行统计，不把候选、声明、模板或预核数计入。

| 原组 | 限定类型 | 类静态状态 | 已勾独立方法 | 仍缺证据 |
|---|---|---|---:|---|
| Q01 | `CAnimationPath` | 静态完成 | 14 | 展开产物、堆配置、ABI 及 NE01–04 验收 |
| Q01 | `CAnimationSegment` | 静态完成 | 25 | 未配对声明、堆/产物及数值合同验收 |
| Q01 | `CAnimationSegment::CSquaredSpeedDerivative` | 静态完成 | 3 | 极值求根数值边界验收 |
| Q02 | `CArea` | 静态完成 | 6 | 数值、支持与映射验收 |
| Q03 | [`CAxisAlignedStripClipper`](methods-q03.md) | 静态完成 | 3 | 数值、通用形状消费、展开及 ABI |
| Q05 | [`HfdBasis32`](methods-q05.md) | 静态完成 | 10 | 定点舍入、移位与断言 |
| Q05 | [`Bezier32`](methods-q05.md) | 静态完成 | 2 | 阈值、clip、缓冲续传 |
| Q05 | [`HfdBasis64`](methods-q05.md) | 静态完成 | 8 | 逆换基、整数精度与窄化 |
| Q05 | [`Bezier64`](methods-q05.md) | 静态完成 | 2 | 双层步进、clip 与满批 |
| Q05 | [`CMILBezier`](methods-q05.md) | 静态完成 | 2 | 模式切换、末点与消费链 |
| Q06 | [`CBezier`](methods-q06.md) | 静态完成 | 15 | 二阶槽缩放及切分退化 |
| Q06 | [`CBezierFragment`](methods-q06.md) | 静态完成 | 7 | 父寿命、反向重建与失败输出 |
| Q07 | [`CFlatteningSink`](methods-q07.md) | 静态完成 | 5 | 派生调用、回调及中止合同 |
| Q07 | [`CBezierFlattener`](methods-q07.md) | 静态完成 | 11 | 容差、切向与部分输出 |
| Q09 | [`CBoolean`](methods-q09.md#q09-modes) | 静态完成 | 4 | 原构建的 DBG 参与及候选消费 |
| Q09 | [`CBoolean::CBooleanClassifier`](methods-q09.md#q09-modes) | 静态完成 | 5 | 共边、取向及填充兼容性 |
| Q09 | [`COutline::CPreFigure`](methods-q09.md#q09-prefigures) | 静态完成 | 7 | 预图形端点转移与环序 |
| Q09 | [`COutline::CPreFigurePool`](methods-q09.md#q09-prefigures) | 静态完成 | 3 | 与候选有向边组织的对应 |
| Q09 | [`COutline`](methods-q09.md#q09-junction) | 静态完成 | 28 | 拼接、闭环与曲线输出兼容性 |
| Q09 | [`CRelation`](methods-q09.md#q09-closeout) | 静态完成 | 5 | 接触、重合、包含及 DBG 配置 |
| Q10 | [`CCompactFigure`](methods-q10.md#q10-compact-figure) | 静态完成 | 11 | 派生枚举、候选表示及 DBG |
| Q10 | [`CCompactShape`](methods-q10.md#q10-compact-shape) | 静态完成 | 8 | 单图形、填充与边界缓存兼容性 |
| Q10 | [`CRectangleFigure`](methods-q10.md#q10-rectangle-figure) | 静态完成 | 25 | 枚举、曲直线与仿射 bounds 兼容性 |
| Q10 | [`CRectangle`](methods-q10.md#q10-rectangle-shape) | 静态完成 | 17 | 描边边界、图形借用及堆配置 |
| Q10 | [`CParallelogramFigure`](methods-q10.md#q10-parallelogram-figure) | 静态完成 | 27 | 仿射点序、边界与包含兼容性 |
| Q10 | [`CParallelogram`](methods-q10.md#q10-parallelogram) | 静态完成 | 20 | Figure 借用、包含与堆配置 |
| Q10 | [`CLineFigure`](methods-q10.md#q10-closeout) | 静态完成 | 22 | 线段枚举、端点借用与变换 |
| Q10 | [`CLine`](methods-q10.md#q10-closeout) | 静态完成 | 8 | 单图形原地更新与 bounds |
| Q11 | [`CPenGeometry`](methods-q11.md#q11-pen-geometry) | 静态完成 | 23 | 椭圆笔、复制虚线帽及边界兼容性 |
| Q11 | [`CPlainPen`](methods-q11.md#q11-plain-state) | 静态完成 | 56 | 笔状态、虚线、条件标记及配置 |
| Q12 | [`RobustIntersections::CZBase`](methods-q12.md#q12-zbase) | 静态完成 | 11 | 多字表示、候选谓词及借用合同 |
| Q12 | [`RobustIntersections::CZ64`](methods-q12.md#q12-signed-arithmetic) | 静态完成 | 4 | 比较、单槽乘法与 DBG |
| Q12 | [`RobustIntersections::CZ128`](methods-q12.md#q12-signed-arithmetic) | 静态完成 | 5 | 两槽幅值及乘法 |
| Q12 | [`RobustIntersections::CZ192`](methods-q12.md#q12-signed-arithmetic) | 静态完成 | 7 | 进位、异号抵消及减法状态 |
| Q13 | [`CFigureData`](methods-q13.md#q13-figure-lifetime) | 静态完成 | 75 | 数据导入、图元点序及配置 |
| Q13 | [`CFigure`](methods-q13.md#q13-closeout) | 静态完成 | 24 | 包装、克隆、借用与堆配置 |
| Q14 | [`CFigureBase`](methods-q14.md#q14-closeout) | 静态完成 | 12 | 遍历消费、无体声明及实际配置 |
| Q15 | [`CFigureTask`](methods-q15.md) | 静态完成 | 6 | 前后向派发、中止及配置 |
| Q15 | [`CMILBezierFlattener`](methods-q15.md) | 静态完成 | 4 | 子区间与变换顺序 |
| Q15 | [`CBoundsTask`](methods-q15.md) | 静态完成 | 5 | 曲线边界与借用 |
| Q15 | [`CHitTest`](methods-q15.md) | 静态完成 | 16 | 阈值、winding 与消费 |
| Q15 | [`CFigureDumper`](methods-q15.md) | 静态完成（DBG 文本） | 3 | 实际 DBG 配置 |
| Q16 | [`CFillTessellator`](methods-q16.md) | 静态完成 | 10 | sink、XY 与 dispenser |
| Q16 | [`CSpecialCaseFillTessellator`](methods-q16.md) | 静态完成 | 3 | 四点输出与矩阵 |
| Q16 | [`CRectFillTessellator`](methods-q16.md) | 静态完成 | 5 | 矩形输出与借用 |
| Q16 | [`CRegionFillTessellator`](methods-q16.md) | 静态完成 | 5 | 区域过滤与计量 |
| Q16 | [`CGeneralFillTessellator`](methods-q16.md) | 静态完成 | 5 | 工作区、填充规则与扫描 |
| Q20 | [`RobustIntersections::CIntegralInterval`](methods-q20.md#q20-closeout) | 静态完成 | 14 | 外扩、区间未定及精确回退 |
| Q21 | [`RobustIntersections::CLineSegmentIntersection`](methods-q21.md#q21-input) | 静态完成 | 71 | 数值排序、侧判定、条件审计与实际配置 |
| Q22 | [`CLineShape`](methods-q22.md) | 静态完成（条件文本） | 20 | 克隆、范围及实际配置 |
| Q22 | [`CMarker`](methods-q22.md) | 静态完成（条件文本） | 2 | 其余声明实现与消费待证 |
| Q22 | [`CStartMarker`](methods-q22.md) | 静态完成（条件文本） | 8 | 起端锚点、遍历与实际配置 |
| Q22 | [`CEndMarker`](methods-q22.md) | 静态完成（条件文本） | 8 | 止端锚点与实际配置 |
| Q23 | [`IPopulationSink`](methods-q23.md#q23-closeout) | 静态完成 | 2 | 派生回调、生产者及 ABI |
| Q24 | [`CPopulationSinkAdapter`](methods-q24.md#q24-closeout) | 静态完成 | 10 | 延迟冲刷、状态与失败传播 |
| Q26 | [`CScanner`](methods-q26.md#q26-workspace) | 静态完成 | 34 | 派生回调消费、DBG 及实际配置 |
| Q26 | [`CScanner::CChainList`](methods-q26.md#q26-chain-build) | 静态完成 | 17 | 曲线片段、堆及实际 DBG 配置 |
| Q26 | [`CScanner::CActiveList`](methods-q26.md#q26-active-list) | 静态完成 | 10 | 邻接/候选同步及 DBG |
| Q26 | [`CScanner::CJunction`](methods-q26.md#q26-junction) | 静态完成 | 19 | 空端点过滤、Populate 声明及配置 |
| Q26 | [`CScanner::CChain`](methods-q26.md#q26-chain-cursor) | 静态完成 | 82 | 顶点谓词、借用时点与 DBG 配置 |
| Q26 | [`CScanner::CVertex`](methods-q26.md#q26-vertex-model) | 静态完成 | 39 | 半开边、精确上下文及 DBG 配置 |
| Q26 | `CCurvePool` | 静态完成 | 5 | 曲线借用 |
| Q26 | `CVertexPool` | 静态完成 | 6 | 分配、计数门 |
| Q26 | `CChainPool` | 静态完成 | 5 | 输入 shape 与填充规则 |
| Q26 | `CIntersectionPool` | 静态完成 | 3 | 初始化与 DBG |
| Q26 | `CChainHolder` | 静态完成 | 4 | 地址借用 |
| Q26 | `CCandidateChain` | 静态完成 | 5 | 边尖排序与索引 |
| Q26 | `CMasterChain` | 静态完成 | 3 | 链头排序 |
| Q26 | `CMasterHeap` | 静态完成 | 2 | 包装及堆顶 |
| Q26 | `CCandidateHeap` | 静态完成 | 2 | 包装及候选堆顶 |
| Q26 | [`CScanner::CEdgeIntersection`](methods-q26.md#q26-intersection-records) | 静态完成 | 11 | 记录借用与排序合同 |
| Q26 | [`CScanner::CIntersectionResult`](methods-q26.md#q26-intersection-records) | 静态完成 | 6 | 半开判交、复制声明及配置 |
| Q26 | [`CScanner::CClassifier`](methods-q26.md#q26-closeout) | 静态完成 | 3 | 默认续接与派生分类消费 |
| Q28 | [`CShape`](methods-q28.md#q28-shape-lifetime) | 静态完成 | 49 | 构建兼容性、无体声明与配置 |
| Q28 | [`CCompoundShapeNoRef`](methods-q28.md#q28-closeout) | 静态完成 | 22 | 子形状借用及预计算适用性 |
| Q29 | [`CShapeBase`](methods-q29.md#q29-entry) | 静态完成 | 33 | 派生消费、变换/边界及实际配置 |
| Q31 | [`IFigureData`](methods-q31.md#q31-closeout) | 静态完成 | 2 | 借用、枚举和 ABI |
| Q32 | [`CShapeFlattener`](methods-q32.md#q32-closeout) | 静态完成 | 11 | 展平采样、属性转发及借用 |
| Q34 | [`CStripClipper`](methods-q34.md#q34-closeout) | 静态完成 | 15 | 交点、曲线与 sink 输出 |
| Q35 | [`CWideningSink`](methods-q35.md#q35-sink-interface) | 静态完成 | 5 | 派生 rail 消费 |
| Q35 | [`CWidener`](methods-q35.md#q35-widener-state) | 静态完成 | 13 | 标记配置、视域与逐段消费 |
| Q35 | [`CRail`](methods-q35.md#q35-rail-output) | 静态完成 | 11 | 逆序与补片 |
| Q35 | [`CShapeWideningSink`](methods-q35.md#q35-shape-sink) | 静态完成 | 16 | 双 rail、端帽与所有权 |
| Q35 | [`CStrokeBoundsSink`](methods-q35.md#q35-bounds-sink) | 静态完成 | 17 | 边界累加及游标 |
| Q35 | [`CHitTestSink`](methods-q35.md#q35-hit-sink) | 静态完成 | 18 | 近边/内部、游标及多态消费 |
| Q35 | [`CPenInterface`](methods-q35.md#q35-pen-state) | 静态完成 | 1 | 线／曲线回调合同 |
| Q35 | [`CPen`](methods-q35.md#q35-pen-state) | 静态完成 | 15 | 矩阵、偏移及复制兼容性 |
| Q35 | [`CSimplePen`](methods-q35.md#q35-simple-stroke) | 静态完成 | 22 | 端帽、连接限制、圆顺与配置 |
| Q35 | [`CDasher::CSegData`](methods-q35.md#q35-dash-buffer) | 静态完成 | 2 | 端点、切向及尺度记录 |
| Q35 | [`CDasher::CSegments`](methods-q35.md#q35-dash-buffer) | 静态完成 | 15 | 长度度量、缓冲和插值 |
| Q35 | [`CDasher::CDashSequence`](methods-q35.md#q35-dash-sequence) | 静态完成 | 12 | 相位、周期及缩放 |
| Q35 | [`CDasher`](methods-q35.md#q35-dasher-output) | 静态完成 | 16 | 虚线冲刷、相位与首尾帽 |
| Q35 | [`CSegment`](methods-q35.md#q35-segments) | 静态完成 | 2 | 基类构析 |
| Q35 | [`CLineSegment`](methods-q35.md#q35-segments) | 静态完成 | 13 | 裁剪、方向与回调 |
| Q35 | [`CCubicSegment`](methods-q35.md#q35-segments) | 静态完成 | 7 | 裁剪、展平与切向 |
| Q35 | [`CMatrix22`](methods-q35.md#q35-closeout) | 静态完成 | 14 | 线性矩阵、逆及二次型 |
| Q36 | [`CTessellator::CVertexRef`](methods-q36.md#q36-vertex-ref) | 静态完成 | 18 | 链接、索引借用及诊断 |
| Q36 | [`CTessellator::CVertexRefPool`](methods-q36.md#q36-vertex-ref) | 静态完成 | 3 | 分配与源顶点寿命 |
| Q36 | [`CTessellator`](methods-q36.md#q36-interface) | 静态完成 | 17 | 索引、事件与失败次序 |
| Q37 | [`GpPointR`](methods-q37.md#q37-points) | 静态完成 | 26 | 精度转换及 DBG 配置 |
| Q37 | [`CMilPoint2F`](methods-q37.md#q37-points) | 静态完成 | 14 | 布局、非有限值与单位化 |
| Q37 | [`CBounds`](methods-q37.md#q37-bounds) | 静态完成 | 12 | NaN、空矩形与曲线极值 |
| Q37 | [`CRealFunction`](methods-q37.md#q37-roots) | 静态完成 | 3 | 纯虚回调及失败根合同 |
| Q37 | [`CIncreasingFunction`](methods-q37.md#q37-roots) | 静态完成 | 3 | 括区、单调前提及残差 |

[Q04 支持组末](methods-q04.md#q04-closeout)：5 个已审自由函数，计入方法总数，不计入类数；Q04-NE01–02 保留。

[Q05 组末](methods-q05.md#q05-closeout)：另 2 个边界自由函数，只计入方法总数；Q05-NE01–03 保留。

[Q06 组末](methods-q06.md#q06-closeout)：Q06-NE01–03 保留。

[Q07 组末](methods-q07.md#q07-closeout)：Q07-NE01–03 保留。

[Q08 支持范围记录](support-q08.md#q08-closeout)：路径及引用边已对账，正文/方法分母待证；类与 Reviewed 不增，不填零方法。

[Q09 组末](methods-q09.md#q09-closeout)：另 1 条 DBG 自由函数，只计入方法总数；Q09-NE01–06 保留。

[Q10 组末](methods-q10.md#q10-closeout)：138 条（126 显式＋12 宏体），Q10-NE01–06 保留。

[Q11 组末](methods-q11.md#q11-closeout)：另 4 条条件自由函数，只计入定义总数；Q11-NE01–04 保留。

[Q12 组末](methods-q12.md#q12-closeout)：另 11 条自由函数，计入定义总数；Q12-NE01–03 保留。

[Q13 组末](methods-q13.md#q13-closeout)：另 2 条自由函数；Q13-NE01–06 保留。

[Q14 组末](methods-q14.md#q14-closeout)：Q14-NE01–02 保留。

[Q15 组末](methods-q15.md#q15-closeout)：Q15-NE01–03 保留。

[Q16 组末](methods-q16.md#q16-closeout)：Q16-NE01 保留。

[Q17 支持组末](support-q17.md#q17-closeout)：本地零定义，传递定义留原 owner；Q17-NE01 保留。

[Q18 支持组末](support-q18.md#q18-closeout)：六项声明配置与 23 个文本编译项，零本地方法；产物未证。

[Q19 接口支持组末](support-q19.md#q19-closeout)：两接口 12 条纯虚声明，零本地定义；Q19-NE01 保留。

[Q20 组末](methods-q20.md#q20-closeout)：另 2 条自由助手，Q20-NE01 保留。

[Q21 组末](methods-q21.md#q21-closeout)：另 6 条自由助手，只计入定义总数；Q21-NE01–06 保留。

[Q22 组末](methods-q22.md#q22-closeout)：Q22-NE01 保留。

[Q25 支持组末](support-q25.md#q25-closeout)：两文件零本地定义，实际 PCH 配置及产物待证。

[Q26 组末](methods-q26.md#q26-closeout)：F042/F044 共 258 条（另含 2 自由助手），Q26-NE01–18 保留。

[Q27 支持范围](support-q27.md#q27-closeout)：仅可辨认片段及源码引用；正文/图示待证，定义计数不增。

[Q28 组末](methods-q28.md#q28-closeout)：71 条／2 类，Q28-NE01–03 保留。

[Q29 组末](methods-q29.md#q29-closeout)：33 条／1 类，Q29-NE01–07 保留。

[Q30 支持组末](support-q30.md#q30-closeout)：六声明、一个别名，无本地体；Q30-NE01 保留。

[Q33 支持组末](support-q33.md#q33-closeout)：22 个文本源项，零本地定义；Q33-NE01 保留。

[Q34 组末](methods-q34.md#q34-closeout)：Q34-NE01 保留。

[Q35 组末](methods-q35.md#q35-closeout)：201 条／17 类，含两自由助手；Q35-NE01–14 保留。

[Q36 组末](methods-q36.md#q36-closeout)：39 条／3 类，含 1 自由函数。[Q37 组末](methods-q37.md#q37-closeout)：78 条／5 类，含 20 自由定义；Q37-NE01–03 保留。范围和正式门见[模块局部对账](reconciliation.md)。

静态完成类 104，部分 0，仅定位 0；方法 Reviewed 1458 / 已登记 1458，Confirmed 0 / NotImplemented 0。已交付 [B01](methods-q01.md#q01-path-state) 至 [B08](methods-q01.md#q01-segment-helper)；[Q01 组末与支持处置](methods-q01.md#q01-closeout)已登记；Q01-NE01–09 保留，Q01 父及三个正式子门不勾。[Q02 静态组末](methods-q02.md#q02-closeout)已交付，正式门未勾、Q02-NE01–03 保留。不把已交付静态职责当作映射等价、支持验收或完整类覆盖。

x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun；Stage3GlobalLocked。
