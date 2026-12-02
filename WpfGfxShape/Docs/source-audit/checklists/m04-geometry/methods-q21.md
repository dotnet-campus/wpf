# M04/Q21 紧凑组账：线段相交

[任务](checklist-002.md#L6) · [队列](../../plans/m04-geometry/queue-001.md#L31) · [清册](../../inventory/m04-geometry/files-001.md#L46) · [权威汇总](class-progress.md)

<a id="q21-input"></a>

## B01 · `RobustIntersections::CLineSegmentIntersection` 输入分类和结果状态（部分）

F035 `LineSegmentIntersection.cpp`、F036 `LineSegmentIntersection.h`。F036:52–62 的前提是端点互异、坐标为 double 表示的 Integer30；闭段包含端点。KIND、LOCATION、REGION 等枚举单列为状态，不计类或方法。以下只登记本片，F035/F036 的剩余谓词、近似坐标、诊断和支持未完成。

- [x] F035:L248 `CLineSegmentIntersection()` ↔ F036:130 — 委托 Initialize，不要求先计算坐标。
- [x] F035:L266 `void Initialize()` ↔ F036:140 — 为绕过构造的分配路径设置 Kind / Locations 为未定；枚举值对应由静态断言约束，审计配置可加实例计数。
- [x] F035:L305 `~CLineSegmentIntersection()` ↔ F036:136 — 非虚空体，不释放输入缓冲，区别于初始化可被显式调用的路径。
- [x] F035:L1205 `void Reset()` — 清结果分类，行列式精确标志置假及符号置零；不清位移/近似数值槽，未定状态不得当成已算结果。
- [x] F035:L321 `KIND PairwiseIntersect(const Integer30 ab[4], const Integer30 cd[4], LOCATION &eLocationAB, LOCATION &eLocationCD)` :321–563 ↔ F036:148–159 — 正常先用闭范围筛除分离，才存 A 与 AB/DC/AC 位移。平行时查共线并将 C、D 投影分类；同在首端之前/末端之后为分离，否则有非横截交集。非平行时以三个行列式符号及比一比较判断两参数是否落在闭区间；只对横截结果记录两侧首端/内部/末端，并回填两个输出。DBG 输入检查与审计计数不另计定义。
- [x] F035:L1511 `REGION ComputeRegionWhenPointPIsOnAB(double xAB, double yAB, double xAP, double yAP)` :1511–1627 — 已知共线与非零段的前提下，优先用非零 X，否则 Y；依方向把投影分成首前、首端、开段、末端、末后，不用距离容差。
- [x] F035:L582 `bool IsEqual(const CLineSegmentIntersection &efgh) const` ↔ F036:165 — 比 A 和三个有向位移，不重排端点，也不是仅比较交点位置；范围筛除早退没有重写这些槽，留调用前提待证。
- [x] F036:L168 `KIND GetKind() const` — 读取最近分类。
- [x] F036:L171 `LOCATION GetLocationAB() const` — 读 AB 位置，非横截保持未定。
- [x] F036:L174 `LOCATION GetLocationCD() const` — 同理读 CD 位置。
- [x] F036:L177 `bool IntersectionIsNotEmpty() const` — 只横截或非横截为真，未定不视作有交集。
- [x] F036:L184 `bool IntersectionIsTransverse() const` — 仅横截为真。
- [x] F036:L191 `bool IntersectionIsNonTransverse() const` — 仅非横截为真。
- [x] F036:L198 `bool IntersectionIsTransverseOnOpenSegments() const` — 需横截且两处皆为开段内部，按代码而非上方 non transverse 注释登记。
- [x] F036:L420 `bool KindAndLocationsAreValid() const` — DBG 下核 Kind 非未定，且横截才允许两位置均有效；非横截或无交集两位置须未定。

**Q21-NE01**：`SoftwareBooleanContours.cs`:48–74 以 determinant、t/u 和共线的投影切分轮廓；切分要求当前段参数严格在内部，且不产出原 KIND/LOCATION 状态。正常兼容性分开核同端接触、共线单点与区间重叠、两段内部横截及段交换；精确谓词留下一片。B01 新增 **15 条**（F035 七体、F036 八体），本类仍部分；正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="q21-determinants"></a>

## B02 · 行列式符号与比一谓词

- [x] F035:L64 `inline bool DeterminantIsExactDouble(double a, double b, double c, double d)` — 整数前提下以各操作数绝对值不超过 2^26 作为双精度可精确计算的充分条件；超出不意味着每个行列式都不精确。
- [x] F035:L90 `inline SIGNINDICATOR ComputeDeterminantExactSign(double a, double b, double c, double d, double *r)` — Integer31 路径总写浮点差的近似值；浮点乘积不等时直接取符号，等且在 2^53 内判零，否则以 Q12 CZ64 比精确乘积。精确符号不保证近似输出也变为精确。
- [x] F035:L150 `inline SIGNINDICATOR ComputeDeterminantExactSign(double a, double b, double c, double d)` — Integer33 无近似输出重载；同样先以浮点分离或可精确相等闭合，否则用 CZ128 比乘积。
- [x] F035:L1333 `COMPARISON CLineSegmentIntersection::CompareDeterminantABDCandDeterminantACDC()` — 两缓存标记皆精确则直接比；否则对 AC−AB 与 DC 的分量重组，先判结构性零和两积异号，再比可分离双精度积，同值时以 CZ64 补判。配合 B01 分母符号决定 lambda 与 1 的顺序。
- [x] F035:L1422 `COMPARISON CLineSegmentIntersection::CompareDeterminantABDCandDeterminantABAC()` — 相同层次但用 DC−AC 与 AB；调用者再按分母符号处理 mu 的闭区间边界。条件计数器不另计定义。

**Q21-NE02**：候选 `SoftwareBooleanContours.cs`:48–74 的浮点 determinant/参数切分没有显示这两个 helper 的精确整数回退；只在该消费点作比较。正常兼容性待核缓存是否精确、近似差为零但精确符号不零、lambda/mu 恰为 1 与方向反转时的分类。新增 5 条，其中 2 类成员、3 自由助手；B02 末 Q21 局部已审 20，类成员 17。

<a id="q21-coordinates"></a>

## B03 · 交点参数、范围与端点/共线退化

- [x] F035:L212 `double ClampToZeroOne(double v)` — 有限标量夹到闭区间；只修改近似参数，不产生几何分类。为自由助手。
- [x] F035:L612 `double CLineSegmentIntersection::ParameterAlongAB() const` ↔ F036:209 — 横截且缓存近似分母非零时，首/末端直接给 0/1，内部用 ACDC/ABDC 近似商夹紧；否则源码返回 −1。精确符号不替代这一非零分母守卫。
- [x] F035:L655 `double CLineSegmentIntersection::ParameterAlongCD() const` ↔ F036:215 — 相同守卫及端点合同，内部用 ABAC/ABDC 近似商。
- [x] F035:L1229 `void CLineSegmentIntersection::ComputeIntersectionPointXCoordinateInterval(double &rMin, double &rMax) const` — 开段横截且两个相关 determinant 已精确时，从正比例的相邻浮点值构造范围，乘 AB.X 后再加 A.X，各步向外扩大；AB.X 为零时退为 A.X 单点，负时交换两端来源。
- [x] F035:L1282 `void CLineSegmentIntersection::ComputeIntersectionPointYCoordinateInterval(double &rMin, double &rMax) const` — 同合同用于 Y；零分量给 A.Y，负分量交换上下界，避免把有向步长当正值。
- [x] F035:L1828 `void CLineSegmentIntersection::GetTransverseIntersectionYSpan(Integer30 y[2]) const` ↔ F036:233 — 由缓存差值复原 B/C/D 的 Y，取两条段 Y 投影的重叠；这不是上面的细化坐标区间。
- [x] F035:L1861 `bool CLineSegmentIntersection::GetTransverseIntersectionWhenNotOnOpenSegments(Integer30 p[2]) const` — 横截且接端时依 A、B、C、D 顺序优先从缓存恢复精确整数坐标。两边都内部或非横截返回假，不写目标。
- [x] F035:L2448 `COMPARISON CLineSegmentIntersection::SortCDAlongAB() const` ↔ F036:271 — 非横截且平行前提下从 AC−DC 复原 AD；按 AB 非零投影和方向比较 C/D；其余分类返回 Undefined。相等分支不改变整体互异端点前提。

**Q21-NE03**：候选 `SoftwareBooleanContours.cs`:48–90 先按浮点比值加入分割参数，再将子边端点舍入到工作区，不直接提供原端点精确回取或两种坐标区间。待核正常内部近端、水平/垂直、负方向、同端或重叠，以及为何原排序消费选择粗范围或外扩细范围。B03 新增 8 条（7 成员、1 自由）；B03 末 Q21 局部已审 28，类内 24。

<a id="q21-yx"></a>

## B04 · 横截交点的 YX 排序

- [x] F035:L230 `COMPARISON YXComparePoints(double xA, double yA, double xB, double yB)` — 先 Y 后 X；双坐标相同才相等。自由助手。
- [x] F035:L905 `COMPARISON YXSortTransverseIntersectionPair(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efgh)` — 粗 Y 范围不重合即决；双开段且相关 determinant 精确时先试细 Y 区间，其余按条件转区间、精确或端点分支。
- [x] F035:L1646 `COMPARISON YXSortTransverseIntersectionPairUsingIntervalArithmetic(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efgh)` — 分母乘积符号确定时按共同分母比较 Y；仅证实 Y 相等才比较 X，负分母反转比较，未定留回退。
- [x] F035:L1728 `COMPARISON YXSortTransverseIntersectionPairUsingExactArithmetic(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efgh)` — 用 CZ192 重建两组 determinant 和共同分母，按其符号先定 Y、再在 Y 相等时定 X；不依赖近似坐标舍入。
- [x] F035:L1915 `COMPARISON YXSortSpecificPosition(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efgh)` — 双端点直接比较坐标；单端点转为交点与点，必要时反转结果顺序。
- [x] F035:L1024 `COMPARISON YXSortTransverseIntersectionAndPoint(const CLineSegmentIntersection &abcd, const Integer30 e[2])` — 粗 Y 范围先筛；缓存精确时试交叉乘积，按分母符号定序。只有 Y 已精确相等才设仅比 X；未决走区间后精确。
- [x] F035:L1978 `COMPARISON YXSortTransverseIntersectionAndPointUsingIntervalArithmetic(const CLineSegmentIntersection &abcd, const Integer30 e[2], bool fXComparisonOnly)` — 分母区间不得含零；可跳过已证相等的 Y，否则 Y 严格可分则完成，Y 相等再比 X；按分母符号反向。
- [x] F035:L2050 `COMPARISON YXSortTransverseIntersectionAndPointUsingExactArithmetic(const CLineSegmentIntersection &abcd, const Integer30 e[2], bool fXComparisonOnly)` — CZ192 重建分母与分子；可选先比 Y，Y 相等或跳过才比 X，负分母反向。

**Q21-NE04**：候选 `SoftwareBooleanContours.cs`:48–90 按当前边参数排序切分及量化端点，非全局 YX 事件排序。正常兼容性须区分同 Y 不同 X、端点与开段混排、区间重叠但实际不等；不将候选切分顺序认作排序等价。B04 新增 8 条（7 成员、1 自由）；B04 末 Q21 局部 36，类内 31。

<a id="q21-common-side"></a>

## B05 · 共段有向排序与侧判定

以下签名均为 `CLineSegmentIntersection` 成员。共段排序按同向公共段的参数，而非全局 YX。

- [x] F035:L2133 `COMPARISON SortTransverseIntersectionsAlongCommonLineSegment(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efgh, PAIRING pairing)` — 同槽直接走 AB/CD 专用排序，异槽先交换第二个交点的段角色再比较；同向为前提。
- [x] F035:L2777 `void SetToSwappedTransverseIntersection(const CLineSegmentIntersection &other)` — 新起点为旧 C；互换并翻转相关向量及 determinant，交换两位置和精确标志对应槽，保留横截种类；DBG id 单独设哨兵。
- [x] F035:L2213 `COMPARISON LambdaABSortTransverseIntersectionPair(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &abef)` — 优先按端点状态定序；精确缓存可用时比较绝对值交叉乘积，有舍入同值疑义转 CZ128；缓存条件不足则先区间再精确。
- [x] F035:L2332 `COMPARISON LambdaCDSortTransverseIntersectionPair(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efcd)` — 同层筛选，使用 CD 端点状态和 ABAC 分子，不混作 AB 参数。
- [x] F035:L2528 `COMPARISON LambdaABSortTransverseIntersectionPairUsingIntervalArithmetic(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &abef)` — 用 ACDC/ABDC 区间做交叉乘积；仅两分母符号都确定才比较，异号反向，未定交回调用者。
- [x] F035:L2577 `COMPARISON LambdaABSortTransverseIntersectionPairUsingExactArithmetic(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &abef)` — CZ192 重建，统一取幅值；当分子和分母的序已足以定比值先决，否则交叉乘积定序。
- [x] F035:L2659 `COMPARISON LambdaCDSortTransverseIntersectionPairUsingIntervalArithmetic(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efcd)` — 使用 ABAC/ABDC；区间分母符号不定则不作确定比较，分母异号反向。
- [x] F035:L2713 `COMPARISON LambdaCDSortTransverseIntersectionPairUsingExactArithmetic(const CLineSegmentIntersection &abcd, const CLineSegmentIntersection &efcd)` — CZ192 重建 ABAC/ABDC，以有符号交叉乘积比较，异号反向；按定义而非上方误写的 AB 注释归属。
- [x] F035:L1157 `SIDEINDICATOR LocatePointRelativeToLine(const Integer30 c[2], const Integer30 ab[4])` — AB 非零为前提，以 AB/AC 行列式符号给右/在线/左；安全双精度路径或精确符号重载，不从近似位置推侧别。
- [x] F035:L705 `SIDEINDICATOR LocateTransverseIntersectionRelativeToLine(const Integer30 ef[4]) const` — 双开段横截时，先以 AB、再以 CD 两端的侧别解决同侧或一端在线；两段均跨 EF 时比较沿 AB 的两个交点参数，先区间后 CZ192，以 A 侧/B 侧/在线返回。

**Q21-NE05**：候选轮廓切分 `SoftwareBooleanContours.cs`:48–90 的参数集合与边两侧采样不证明共段有向次序、反转配对或三值侧判定等价。原区间未定出口与精确路径见 Q12/Q20，不重计。B05 新增 10 类成员；B05 末累计 46 定义、41 类成员。

<a id="q21-closeout"></a>

## B06 · 缓存访问与条件审计支持

- [x] F036:L308 `bool LambdaIsZero() const` — 读 AB 首端状态。
- [x] F036:L313 `bool LambdaIsOne() const` — 读 AB 末端状态。
- [x] F036:L318 `bool MuIsZero() const` — 读 CD 首端状态。
- [x] F036:L323 `bool MuIsOne() const` — 读 CD 末端状态。以上四体要求横截，不比较舍入参数。
- [x] F036:L329 `bool DeterminantABDCIsExact() const` — 分母精确标记。
- [x] F036:L330 `bool DeterminantACDCIsExact() const` — AB 参数分子精确标记。
- [x] F036:L331 `bool DeterminantABACIsExact() const` — CD 参数分子精确标记。
- [x] F036:L333 `double DeterminantABDC() const` — 分母缓存值。
- [x] F036:L334 `double DeterminantACDC() const` — AB 分子缓存值。
- [x] F036:L335 `double DeterminantABAC() const` — CD 分子缓存值。
- [x] F036:L337 `SIGNINDICATOR SignDeterminantABDC() const` — 独立分母符号。
- [x] F036:L338 `SIGNINDICATOR SignDeterminantACDC() const` — 独立 AB 分子符号。
- [x] F036:L339 `SIGNINDICATOR SignDeterminantABAC() const` — 独立 CD 分子符号。值、精确标志与符号不是可互换的查询。
- [x] F035:L43 `inline bool DoubleIsInteger(double v)` — 用 `modf` 比较小数部分与零；只作整数前提断言的自由助手，不认证范围或有限性。

`LSI_AUDITING` 条件体（F036:28 的本地宏示例为注释，不证明外部配置关闭）：

- [x] F035:L2836 `void ResetAuditCounters()` — 清全部槽。
- [x] F035:L2845 `void ReportAuditCounters(PCSTR reportTitle, PCSTR reportPrefix, PCSTR outputFileName)` — 文本转交 `ReportAudit`、名称和计数表；调用行末未见分号，实际预处理/能否编译未验收，不运行。
- [x] F036:L493 `static void IncrementFpa()` — 浮点结论槽加一。
- [x] F036:L498 `static void DecrementFpa()` — 同槽减一。
- [x] F036:L503 `static void IncrementIa()` — 区间结论槽加一。
- [x] F036:L508 `static void DecrementIa()` — 同槽减一。
- [x] F036:L513 `static void IncrementEa()` — 精确结论槽加一。
- [x] F036:L520 `static void IncrementTotalInstanceCount()` — 实例槽加一。
- [x] F036:L525 `static void IncrementPairwiseIntersectCount()` — 配对入口槽加一。
- [x] F036:L530 `static void IncrementPairwiseIntersectNoIntersection()` — 范围筛除路径所用槽加一，不据名称外推所有空结果。
- [x] F036:L535 `static void IncrementParameterAlongAB()` — AB 参数调用槽加一。
- [x] F036:L540 `static void IncrementParameterAlongCD()` — CD 参数调用槽加一。
- [x] F036:L545 `static void IncrementLocateTransverseIntersectionRelativeToLine()` — 横截交点侧判定槽加一。
- [x] F036:L550 `static void IncrementYXSortTransverseIntersectionPair()` — 交点对排序槽加一。
- [x] F036:L555 `static void IncrementEqualArgumentsToYXSortTransverseIntersectionPair()` — 相同输入统计槽加一；调用还受 DBG 分支控制。
- [x] F036:L560 `static void IncrementYXSortTransverseIntersectionAndPoint()` — 交点与点排序槽加一。
- [x] F036:L565 `static void IncrementLocatePointRelativeToLine()` — 点侧判定槽加一。

**Q21-NE06**：F035:25 PCH，`geometry.h`:40 聚合 F036，`Geometry.vcxproj`:71 与 `sources.inc` 只作项目输入候选；实际 DBG/LSI 宏、报告符号、产物与候选 ABI 未验收。作用域枚举、计数表、DBG id、隐式复制及无体声明不计。B06 新增 31 条（30 成员、1 自由），组末 **77 条／1 类**：71 成员、6 自由，其中独立 `LSI_AUDITING` 17 体和 DBG 1 体。正式门不勾，Q21-NE01–06 保留；四格 NotRun，Stage3GlobalLocked。
