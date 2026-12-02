# M04/Q26：扫描器职责账

[任务](checklist-002.md#L26) · [队列](../../plans/m04-geometry/queue-001.md#L36) · [权威计数](class-progress.md)

范围只含 F042 `scanner.cpp`、F044 `scanner.h`。F043 `Scanner.doc` 独归 Q27，不在本组读取、展开或计数。以下按物理定义起始行计，头中有配对声明不重复；当前分母未知，未交付的嵌套类和条件体不计。

<a id="q26-workspace"></a>

## B01 · CScanner 寿命、工作区与输入点

- [x] F042:L3324 `CScanner::CScanner()` — 私有构造：junction 绑定分类器和交点池、回指自身；中心为零、比例与逆比例为 1、未结束、默认容差、不缓存曲线。
- [x] F042:L3344 `CScanner::CScanner(double rTolerance)` — 同样初始化工作状态，保留显式容差，配 F044:1906。
- [x] F044:L1908 `virtual CScanner::~CScanner()` — 派生层空体，成员按自身寿命释放，不在本体输出扫描结果。
- [x] F042:L3367 `HRESULT CScanner::SetWorkspaceTransform(const CMilRectF &rect, bool &fDegenerate)` :3367–3400 — double 量最大跨度，非有限值返回 BADNUMBER；小于 FLT_MIN 只标退化、不改工作区；其他设置中心、2^26/跨度及逆变换。
- [x] F044:L1983 `HRESULT CScanner::ConvertToInteger30(const GpPointR &ptIn, GpPointR &ptOut)` :1983–2009 — 减中心缩放再 CDoubleFPU::Round，写出后核两轴 Integer30 合同；失败不等于未写 ptOut。
- [x] F044:L1927 `virtual HRESULT CScanner::StartFigure(const GpPointR &pt)` — 转工作区后交链表起步；成功才存未变换的最后输入点。
- [x] F044:L1943 `virtual HRESULT CScanner::AddLine(const GpPointR &ptNew)` — 工作区转换、链顶点追加成功后更新最后原坐标。

**Q26-NE01**：`SoftwareBooleanContours.cs`:15–34/118 的有限性、中心、`67108863 / extent` 和 `Math.Round` 可作工作区对照；不能推出 Integer30 拒值、实际 FPU 舍入或退化时状态等价。B01 新增 7 条，CScanner 部分。

<a id="q26-input-finish"></a>

## B02 · 曲线、输入状态与图形结束

- [x] F042:L4241 `HRESULT CScanner::AddCurve(const GpPointR *ptNew)` ↔ F044:1959–1960 — 可选缓存原始曲线，容差按工作区比例缩放；当前链点为首点，余三输入先经 Integer30 转换，再无切向展平；展平回调仍须处理新产生的非整点。成功更新原坐标的末点，清理时总撤销当前曲线关联。展平器本体归 Q07。
- [x] F044:L1920 `virtual void CScanner::SetFillMode(MilFillMode::Enum eFillMode)` — 转交链集合，不立刻扫描。
- [x] F044:L1963 `virtual void CScanner::SetCurrentVertexSmooth(bool val)` — 转交链集合当前顶点，不增加段。
- [x] F044:L1968 `virtual void CScanner::SetStrokeState(bool val)` — 明示忽略；不是 Q24 适配器的延迟描边状态。
- [x] F044:L1973 `virtual HRESULT CScanner::EndFigure(bool fClosed)` — 将链集合的当前工作区点及关闭标记交 EndFigure，返回其 HRESULT，不在本体补边。

**Q26-NE02**：Q14 `FigureBase.cpp`:109–145 的生产顺序能够解释这些入口何时消费当前顶点和闭合标志，但不证明候选 `SoftwareBooleanContours.cs`:120–132 的点轮廓保存曲线、平滑状态或闭合语义。B02 新增 5 条，B02 末类及组暂计 12 条。

<a id="q26-events"></a>

## B03 · 扫描循环与事件分流

- [x] F042:L3411 `HRESULT CScanner::Scan()` — 重置 done，每轮交 MoveOn，失败走 HRESULT 返回，正常以 done 收束。
- [x] F042:L3582 `HRESULT CScanner::MoveOn()` — 在未激活链头与已激活候选边尖间择先；同点且候选是尾则优先尾，否则弹链头激活。仅有一方就消费它，两者皆空才置 done。
- [x] F042:L3447 `HRESULT CScanner::ProcessCandidate(CChain *pChain)` — 末边交 junction 尾事件；其他先弹堆推进游标，左右邻边各试拆分并扩到重合链，非冗余才派发当前顶点回调，最后再入候选堆。拆分实现留后续。
- [x] F042:L3542 `HRESULT CScanner::Activate(CChain *pChain)` — 在活跃表找左右邻居和右链相接标志，再交 junction 头事件。
- [x] F042:L3510（定义名；返回类型在上一行） `void CScanner::TerminateBatch(CChain *pLeft, CChain *pRight)` — 先从活跃表摘批，再沿保留的右链接逐条移出堆，到右界止，不等同释放链。
- [x] F042:L3650 `void CScanner::InsertCandidate(CChain *pChain)` — 用于已入活跃表的链；插堆失败时报警并从活跃表移除，不返回 HRESULT。
- [x] F042:L2023 `CScanner::CChain *CScanner::GrabInactiveCoincidentChain(const CVertex *pV)` — 只比较下一未激活链头，重合才弹出，不遍历整个集合。
- [x] F042:L4105 `void CScanner::ActivateBatch(CChain *pLeft, CChain *pRight, CChain *pPrevious, CChain *pNext)` — 先把非空批接入指定邻居之间，再沿右链接插堆至右界。

**Q26-NE03**：`SoftwareBooleanContours.cs`:48–90/92–107 先遍历边切分，再用有向集合接环，不证明原候选堆、同点尾优先、回调次序或拆分后双表状态一致。待证正常头尾同点、没有事件和冗余候选；本批不扩审池、链、junction 或边判定。B03 新增 8 条，批末 Q26 局部 20 条、均为 CScanner。正式门不勾；四格 NotRun，Stage3GlobalLocked。

<a id="q26-chain-build"></a>

## B04 · `CScanner::CChainList` 图形构建、展平点接收与收束

- [x] F042:L2234 `CChainList()` ↔ F044:1537 — 首链和当前链初始为空，顶点池关联曲线池；跟踪宏调用不额外计体。
- [x] F042:L2253 `HRESULT StartFigure(const GpPointR &pt)` ↔ F044:1563–1565 — 写首点和当前点，分配链并用首点起步。
- [x] F042:L2283 `HRESULT AddVertex(const GpPointR &ptNew, const CBezierFragment *pFragment)` ↔ F044:1567–1572 — 相同工作区点不增长；转向时保留首链待收束，其余链先入堆，再以旧末顶点副本开始新链，按上升方向标记反向并插入新点。当前点在清理出口写入。
- [x] F042:L2340 `HRESULT AcceptPoint(const GpPointR &ptNew, GpReal t, bool &fAbort)` ↔ F044:1575–1580 — 展平样本再舍入并检查 Integer30，正常不请求中止，以前后参数形成片段交 AddVertex；出口记录 t，即便去重也不是保持旧参数。
- [x] F042:L2394 `HRESULT EndFigure(const GpPointR &ptCurrent, bool fClosed)` ↔ F044:1589–1593 — 未闭合标记则追加回到首点；只剩一链时按退化早退，未走末尾指针清空。正常多链时，方向一致则按方向合并首尾并把被并链归还池，否则分别入堆；之后清首/当前链引用。本体不读形参 ptCurrent。
- [x] F042:L2457 `HRESULT Insert(CChain *pNew)` ↔ F044:1595–1597 — 先送入链头堆，成功再 Reset 链游标；不是复制或释放链。

**Q26-NE04**：`SoftwareBooleanContours.cs`:120–132 以点序取模闭合并跳过零长边，不证明原舍入后去重、转向拆链、首尾合并或片段参数保留。正常相容性需比实际消费的闭合边、退化图形输出以及拐点/切向处的段边界。B04 新增 6 条，`CChainList` 部分；B04 末组局部 26 条（CScanner 20、CChainList 6）。

<a id="q26-chain-state"></a>

## B05 · `CScanner::CChainList` 队列、曲线状态与调试辅助

- [x] F044:L1539 `void SetFillMode(MilFillMode::Enum eFillMode)` — 交链池设填充模式，不重新标记已建链。
- [x] F044:L1546 `HRESULT SetNext()` — 转交链池下一输入，原样返回状态，不等同弹堆。
- [x] F044:L1551 `CChain *GetNextChain()` — 空堆返回空，非空仅取堆顶借用，未弹出。
- [x] F044:L1561 `void Pop()` — 委托弹堆，不在本体释放链。
- [x] F044:L1583 `void SetCurrentVertexSmooth(bool val)` — 有当前链为前提，标志转交该链。
- [x] F044:L1599 `const CBezier *GetCurrentCurve() const` — 取曲线池当前视图，不克隆或转交所有权。
- [x] F044:L1604 `const GpPointR &GetCurrentPoint() const` — 借用当前工作区点，不返回原输入坐标。
- [x] F044:L1609 `void SetNoCurve()` — 撤销当前曲线关联委托池，不在本体决定池元素寿命。
- [x] F044:L1614 `HRESULT AddCurve(const GpPointR &ptFirst, const GpPointR *pPt)` — 先把前序参数归零，交曲线池处理四点；不直接展平。
- [x] F042:L2488 `void Dump() const` ↔ F044:1626 — DBG 下打印主表标签并委托堆诊断。
- [x] F042:L2508 `void Validate() const` ↔ F044:1627 — DBG 下调用堆顺序校验，不产生几何输出。

**Q26-NE05**：候选 `SoftwareBooleanContours.cs`:12–17/36–46/92–109 按两组边及各自填充规则组织数据；没有从此证据建立链池当前图形、非破坏读堆顶、曲线缓存及调试合同的等价。F044:1533–CChainList 类末的本地体已分列，池、堆所调体仍待各自切片。B05 新增 11 条（含 DBG 两条），CChainList 文本静态完成 17 条；B05 末 Q26 局部 37 条。

<a id="q26-active-list"></a>

## B06 · `CScanner::CActiveList` 定位、插摘与诊断

- [x] F044:L1828 `CActiveList()` — 左端为空。
- [x] F044:L1833 `~CActiveList()` — 空体，不拥有链存储。
- [x] F044:L1867 `CChain *GetLeftmost()` — 借用左端，空表可为空。
- [x] F042:L2532 `bool Locate(const CChain *pNew, CChain *&pLeft, CChain *&pRight)` — 从左端向右，越过位于新链头左侧的链，到首个非 RIGHT 停止；输出两邻位置，只在新链头落于当前右链时返回真。
- [x] F042:L2577 `void Insert(CChain *pLeft, CChain *pRight, CChain *pPrevious, CChain *pNext)` — 批内部已有链接；仅拼接两外侧，若无前邻则更新左端。本体不改候选堆。
- [x] F042:L2614 `void Remove(CChain *pFirst, CChain *pLast)` — 重接批的外侧邻居或更新左端，清被摘批外露的两端链接，保留批内部链路供后续遍历；不释放。
- [x] F042:L2658 `bool Includes(const CChain *pChain) const` — DBG 按右链接找同一地址。
- [x] F042:L2682 `void AssertConsistentWith(const CCandidateHeap &list) const` — DBG 检活跃链是否都在候选堆，首个不符时转诊断；这不是反向包含检查。
- [x] F042:L2714 `void Dump(bool fBooleanOperation) const` — DBG 依链序委托打印，传布尔操作模式。
- [x] F042:L2739 `void Validate(const CVertex *pV) const` — DBG 检链、双向链接、当前边与事件位置，以及相邻水平重合或左右顺序。边界检查依源码赋值顺序，不将诊断证明为正式运行不变量。

**Q26-NE06**：F044:1837/1841 `InsertHead`、`MoveOn` 是声明；原 WpfGfx 树按 `CActiveList::(InsertHead|MoveOn)` 查无对应限定定义，不计且不判缺实现。候选点边集合未展示同样的邻接表约束；正常待核头接触、同点水平重合、摘批内部链接及与候选堆的同步。B06 新增 10 条（含 DBG 四条），CActiveList 文本静态完成；B06 末 Q26 局部 47。

<a id="q26-junction"></a>

## B07 · `CScanner::CJunction` 头尾收集、分类与提交

- [x] F042:L2853 `void Initialize()` — 清头/尾两端、左右邻和代表顶点；不在此释放链或改分类器。
- [x] F042:L2932 `void InsertHead(CChain *pNew)` — 同点、未激活前提下，以新链首边尖比较现有链方向，插到相邻链之间并维护左右端。首个头直接建立两端。
- [x] F042:L2997 `HRESULT ProcessAtHead(CChain *pHead, CChain *pLeft, CChain *pRight, bool fIsOnRightChain)` — 设置代表点和外邻；若在右链上则依重合链逐条于代表点拆出新头，再收集未激活的同点链头，交 Flush。与 MoveOn 同点尾优先配合，不在场景正常路径重复收尾。
- [x] F042:L3106 `HRESULT ProcessAtTail(CChain *pTail, CChain *pLeft, CChain *pRight)` — 从尾点建立事件，沿两邻收同点尾并留下外围邻，追加主表中同点新头后 Flush；借用对象不因收集而释放。
- [x] F042:L3180 `void Classify()` — 先委托任务分类器，再从非冗余头中找相邻重合对并抵消；不将原填充分类与候选独立采样视作同一算法。
- [x] F042:L2872 `HRESULT Flush()` — 先摘尾；有头则与邻链拆交后分类，无头就检测即将相邻的一对；再派发任务回调，成批激活新头，成功才重置 junction。前序调用出错不会走到末尾重置，不外推成功状态。

**Q26-NE07**：候选 `SoftwareBooleanContours.cs`:75–107 用子边两侧状态选有向边后按端点接环，未证明与原同点头尾收集、成对抵消或分类/激活次序等价。正常同点多边、相触和重叠仍需按消费者核对。B07 新增 6 条，CJunction 部分；B07 末 Q26 局部 53 条。F043 仍独归 Q27；正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="q26-junction-access"></a>

## B08 · `CScanner::CJunction` 借用状态与诊断

- [x] F044:L1695 `CJunction(CClassifier *pClassifier, CIntersectionPool &refIntersectionPool)` — 借用交点池，初始化事件字段后保存分类器；owner 另由 scanner 设置。
- [x] F044:L1702 `~CJunction()` — 空体，不释放借用对象。
- [x] F044:L1706 `void SetOwner(CScanner *pScanner)` — 存回指，不接管 scanner。
- [x] F044:L1716 `CChain *GetLeftmostHead(WORD wRedundantMask)` — 从左头向右跳过指定冗余；不改链接。
- [x] F044:L1721 `CChain *GetRightmostHead(WORD wRedundantMask)` — 从右头向左过滤。
- [x] F044:L1726 `CChain *GetLeftmostTail(WORD wRedundantMask)` — 从左尾向右过滤。
- [x] F044:L1731 `CChain *GetRightmostTail(WORD wRedundantMask)` — 从右尾向左过滤。
- [x] F044:L1736 `CChain *GetLeft() const` — 外围左邻向左跳过冗余或抵消链，固定掩码，不借用调用方筛选值。
- [x] F044:L1741 `CChain *GetRight() const` — 外围右邻向右按同一固定掩码过滤。
- [x] F044:L1746 `bool IsEmpty() const` — 同时无左头、无左尾时为空；不看代表点。
- [x] F044:L1751 `const GpPointR &GetPoint() const` — 借用代表顶点的近似坐标，不声明其为精确谓词坐标。
- [x] F044:L1756 `void SetClassifier(CClassifier *pClassifier)` — 只替换后续分类指针，不马上重新分类。
- [x] F042:L3223 `void Dump() const` ↔ F044:1794 — DBG 下两段循环都走头链并打印近似坐标，按实际体记录，不说第二段遍历尾链。

**Q26-NE08**：这些访问器委托 CChain 的过滤体，空端点合同待与其核对；候选 `SoftwareBooleanContours.cs`:89–107 按端点找后继，不提供同样的过滤视图或代表顶点。F044:1785 `Populate` 是声明，原 WpfGfx 树查 `CJunction::Populate` 无命中，不计定义也不判缺实现。新增 13 条，CJunction 本地文本完成 19 条；B08 末 Q26 局部 66 条。

<a id="q26-chain-cursor"></a>

## B09 · `CScanner::CChain` 初始化、顶点与游标

- [x] F042:L1189 `void Initialize(CVertexPool *pVertexPool, CChainPool *pChainPool, MilFillMode::Enum eFillMode, WORD wFlags)` — 接入两池，清端点、邻居、任务槽及 winding/堆索引，保存给定 flags；按 Winding/Alternate 选择分类及续接方法。
- [x] F042:L1236 `void Reset()` — 游标复位到头，清第一任务槽及左右邻；不是完整 Initialize，不清第二任务槽。
- [x] F042:L1255 `HRESULT StartWith(const GpPointR &pt)` — 空链从池建端点，成功后三个引用均指它。
- [x] F042:L1286 `HRESULT StartWithCopyOf(const CVertex *pVertex)` — 空链从池复制起点，自身的头尾与游标均指副本。
- [x] F042:L1311 `HRESULT InsertVertexAt(const GpPointR &pt, const CBezierFragment *pFragment)` — 分配端点并更新游标；反向时片段标记给原头、将新点接为头，正向时标记给新点并接尾，保持信息在边下方。
- [x] F042:L1375 `HRESULT TryAdd(const GpPointR &ptNew, const CBezierFragment *pFragment, bool &fAscending, bool &fAdded)` — 第二点决定趋势，后续仅同趋势插入；趋势冲突以未添加报告，正常由链集合另开链。去重已见 B04，不由本体注释推出它另做去重。
- [x] F042:L1429 `void SetReversed(bool reversed)` — 单顶点前提下置/清反向位。
- [x] F042:L1459 `void MoveOn()` — 游标直接取下一顶点；不作另一次事件定位。
- [x] F042:L1476 `void LinkLeftRight(CChain *pLeft, CChain *pRight)` — 各非空一侧写对方作邻居，允许单边断链。
- [x] F042:L1504 `void InsertBetween(CChain *pLeft, CChain *pRight)` — 自身保存两邻并回写两邻至自身。
- [x] F042:L1536 `void Append(CChain *pOther)` — 同向且端点重合时接双方链，保留自己原尾的边信息，将重复的对方头归还顶点池、采用对方尾；本体不归还对方链对象。

**Q26-NE09**：候选 `SoftwareBooleanContours.cs`:75–107 的有向边接环不是原单调链，也不证明转向、片段落槽、邻接或池存储寿命等价。按正常同向首尾合并、反向输入与换趋势对照。B09 新增 11 条，CChain 部分；B09 末 Q26 局部 77 条。

<a id="q26-chain-split"></a>

## B10 · `CScanner::CChain` 拆链与端点分流

- [x] F042:L1576 `HRESULT SplitAtVertex(CVertex *pvt, CChain *&pSplit)` — 头尾不拆，输出空。内部点复制成下段头，沿用分类分派与继承掩码；原点截成上段尾、后继交下段，副本清 smooth。按本地控制流区分原有顶点与新链所有权。
- [x] F042:L1631 `HRESULT SplitAtIntersection(const CIntersectionResult &result, CChain *&pSplit)` — 有当前边时，交在尖端仅非末边才拆；边内按精确坐标或近似位置及交点上下文分配顶点，清被细分边的旧曲线信息，接入后按顶点拆。边基交点是上游排除前提。
- [x] F042:L1711 `HRESULT SplitAtExactPoint(const GpPointR &pt, CChain *&pSplit)` — 先分配精确点，若重合边尖则归还临时顶点，内部边尖复用、链尾不拆；否则插入新点再拆。此体不含上一体的显式 ClearCurve 调用。
- [x] F042:L1938 `bool CoincidesWith(const CChain *pOther) const` — 已知头重合且重合点已拆分，要求两链各只一条边并且尾重合，不是任意多段折线等价判定。
- [x] F042:L1967 `HRESULT SplitAtIncidentVertex(const CVertex *pVertex, CIntersectionPool &refPool, CChain *&pSplit)` — 精确点走 SplitAtExactPoint；非精确借其两条原支撑线，先试交叉段，未交再试所在段，以获得可用于自身边的交点上下文后拆分。谓词及扫描器重挂队列留后续。

**Q26-NE10**：`SoftwareBooleanContours.cs`:48–89 收参数、舍入、跳过零长子边，未证明有原端点不拆/复用、上下链继承、曲线标记或精确上下文合同。正常对照优先区分边尖、末尾、内部精确点与近似交点。新增 5 类成员；CChain 累计 16、仍部分，B10 末 Q26 局部 82。F043 未展开、仍归 Q27。

<a id="q26-neighbor-split"></a>

## B11 · `CScanner` 邻链相交与候选重挂

- [x] F042:L3675 `HRESULT SplitChainAtIntersection(CChain *pChain, const CIntersectionResult &result)` — 非尾交点前提下委托拆链，将下段放入未激活链堆；不重挂原链。
- [x] F042:L3708 `HRESULT SplitChainAtCurrentEdgeTip(CChain *pChain)` — 按当前边尖拆分，仅有下段时入堆。
- [x] F042:L3741 `HRESULT SplitChainAtIncidentVertex(CChain *pChain, const CVertex *pVertex)` — 用交点池协助按关联点拆，非空下段入堆。
- [x] F042:L3772 `HRESULT SplitChainAtSegmentIntersection(CChain *pChain, const CVertex *pSegmentBase)` — 从池取交点记录，与指定支撑段求交；正常交点不是链尾时才拆。
- [x] F042:L3819 `HRESULT SplitCandidate(CChain *pChain, const CIntersectionResult &result)`（定义名行）— 原链先移出候选堆，拆分后以更新的候选边尖重挂。
- [x] F042:L3847 `HRESULT SplitNeighbor(CChain *pChain, CChain *pNeighbor, bool &fSplitNeighbor)` — 无邻居不动作；有邻居共享一个交点记录、两份各自位置结果。非尾才拆，只有已在候选堆的邻居走重挂；双方未拆时归还交点记录。
- [x] F042:L3911 `HRESULT SplitCoincidentChainsLeftOf(CChain *pChain)` — 沿左侧连续重合链逐一摘堆，用原链新尾点拆后各自重挂。
- [x] F042:L3945 `HRESULT SplitCoincidentChainsRightOf(CChain *pChain)` — 向右沿重合标记传播，同样以原链新尾点拆及重挂。
- [x] F042:L3980 `HRESULT SplitPairAtIntersection(CChain *pLeft, CChain *pRight)` — 两邻都存在才判交；两方都是候选，非尾者各自拆并向外围传播。确认相交但双方无需拆时执行 Free，不外推每条路径均立即归还记录。
- [x] F042:L4053 `HRESULT SplitAtIntersections(CChain *pLeft, CChain *pRight, CChain *pPrevious, CChain *pNext)` — 新头批左右边界分别与已激活邻居判交，再沿批内部处理相邻同头重合；内部尚未激活，不走候选重挂。
- [x] F042:L4157 `HRESULT SplitAtCoincidentIntersection(CChain *pChain)` — 同头边用支撑线侧判定确认共线，比较边尖，按短边尖细分双方，并在右边更短时向左传播已重合链；相同边尖各按尖处理，最后设置右重合标记。

**Q26-NE11**：候选 `SoftwareBooleanContours.cs`:48–90 对每条边收全局切分参数，再量化端点；这是对正常交点及重合区间的候选对照，不证明原尾端保留、邻接传播、交点共享寿命或候选堆重排。B11 新增 11 条，批末 CScanner 31、Q26 93。

<a id="q26-chain-classify"></a>

## B12 · `CScanner::CChain` 填充分类与过滤

- [x] F042:L1779 `void ClassifyWinding(const CChain *pLeft)` — 以左邻 winding（缺省 0）为基值，依反向位减一或加一；从非零到零标右边，两侧皆非零为冗余，从零到非零保留默认左边。
- [x] F042:L1830 `void ContinueWinding(const CChain *pChain)` — 同向沿用上链 winding 及自分类位；反向调整 ±2，再按上链自分类和新 winding 选择右边或冗余，不混入布尔翻转位。
- [x] F044:L1165 `void ClassifyAlternate(const CChain *pLeft)` — 有左邻且其自侧非右时置右；否则保留原默认状态。
- [x] F044:L1179 `void ContinueAlternate(const CChain *pChain)` — 合入上链自分类位，不复制全部 flags。
- [x] F044:L1276 `void Classify(CChain *pLeft)` — 由 Initialize 所选成员指针派发，分类合同依原填充模式。
- [x] F044:L1281 `void Continue(CChain *pChain)` — 按对应成员指针续接上链。
- [x] F044:L1010 `bool IsSideRight() const` — 自右侧位与布尔翻转位异或。
- [x] F044:L1016 `bool IsSelfSideRight() const` — 只读自右侧位。
- [x] F044:L1021 `void SetSideRight()` — 置自右侧位。
- [x] F044:L1027 `void FlipBoolSide()` — 切换布尔翻转位，保留自侧。
- [x] F044:L1032 `bool IsRedundant(WORD wRedundantMask) const` — 调用方掩码与 flags 有交即为真。
- [x] F044:L1040 `bool IsSelfRedundant() const` — 只读自冗余位。
- [x] F044:L1045 `void SetRedundant()` — 置自冗余位。
- [x] F044:L1050 `void CancelWith(CChain *pOther)` — 给双方置抵消位，不拆或释放链。
- [x] F044:L1057 `void SetCoincidentWithRight()` — 有右邻时置右重合标志，不重新计算几何。
- [x] F044:L1063 `bool CoincidesWithRight() const` — 只读上述标志。
- [x] F044:L1068 `void SetBoolRedundant()` — 置布尔冗余位。
- [x] F044:L1073 `bool IsBoolRedundant() const` — 只读布尔冗余位。
- [x] F044:L1078 `WORD GetShape() const` — 掩出输入 shape 编号，不遍历图形集合。
- [x] F042:L1892 `CChain *GoLeftWhileRedundant(WORD wRedundantMask)` — 从当前引用向左过滤，遇首个不匹配或空即停。
- [x] F042:L1915 `CChain *GoRightWhileRedundant(WORD wRedundantMask)` — 对称右向过滤。
- [x] F044:L994 `CChain *GetRelevantLeft(WORD wRedundantMask) const` — 从左邻启动上述过滤，而非从自身开始。
- [x] F044:L1002 `CChain *GetRelevantRight(WORD wRedundantMask) const` — 从右邻启动上述过滤。B08 的空端待证仍在；循环虽检查局部指针，调用形式不能直接当作已证的可空接口合同。

**Q26-NE12**：候选 `SoftwareBooleanContours.cs`:135–146 以射线 winding 的非零或奇偶判断填充；与原横向链状态、续接反向、布尔翻转和重合抵消是不同的职责边，不能据共用规则名声明相同。B12 新增 23 条；CChain 累计 39 条，B12 末 Q26 局部 116。

<a id="q26-chain-access"></a>

## B13 · `CScanner::CChain` 构析、访问与相交转发

下列并排条目按各自行号分别计体，均限定 `CChain`。

- [x] F044:L854 `CChain(const CChain &)`、L859 `void operator=(const CChain &)` — 两个独立私有诊断体，不是复制入口。
- [x] F044:L865 `CChain()`、L866 `~CChain()` — 两空体，和池显式 Initialize 分开。
- [x] F044:L901 `CVertex *GetHead() const`、L906 `CVertex *GetTail() const` — 借用两端指针。
- [x] F044:L911 `const GpPointR &GetCurrentExactPoint() const`、L916 `const GpPointR &GetCurrentApproxPoint() const` — 分别委托游标取精确或近似视图。
- [x] F044:L921 `GpPointR GetCurrentSegmentTipPoint() const`、L928 `GpPointR GetCurrentEdgeApproxTipPoint() const` — 前者从支撑段取尖点，后者从下一顶点取近似尖点；按值返回。
- [x] F044:L935 `const CVertex *GetCurrentVertex() const`、L940 `const CVertex *GetPreviousVertex() const` — 读游标和其前驱。
- [x] F044:L946 `const CVertex *GetCurrentSegmentBase() const`、L952 `const CVertex *GetCurrentSegmentTip() const` — 委托游标取支撑段两端。
- [x] F044:L958 `const CVertex *GetCurrentEdgeBase() const`、L964 `const CVertex *GetCurrentEdgeTip() const` — 当前细分边以游标及后继为两端，不等同支撑段。
- [x] F044:L970 `bool IsReversed() const` — 读反向位。
- [x] F044:L975 `CChain *GetLeft() const`、L980 `CChain *GetRight() const` — 读原始两邻，不做冗余过滤。
- [x] F044:L1100 `SCANNER_LOCATION LocateVertex(const CVertex *pVt) const` — 将点相对边定位交给游标。
- [x] F044:L1107 `bool IsVertexOnRight(const CVertex *pvt) const`、L1115 `bool IsVertexOnChain(const CVertex *pvt) const` — 同一定位结果分别比 RIGHT 与 INCIDENT；要求活动边。
- [x] F044:L1133 `HRESULT SplitAtCurrentEdgeTip(CChain *&pSplit)` — 委托游标的后继顶点拆链。
- [x] F044:L1189 `void SetRight(CChain *pChain)`、L1196 `void SetLeft(CChain *pChain)` — 各只改自身单侧引用，不补反向链接。
- [x] F044:L1203 `void *GetTaskData()`、L1208 `void SetTaskData(void *pData)` — 第一任务槽读/写。
- [x] F044:L1213 `void *GetTaskData2()`、L1218 `void SetTaskData2(void *pData)` — 第二任务槽独立读/写。
- [x] F044:L1223 `void AssumeTask(CChain *pOther)` — 只转移第一槽并清来源，不接管第二槽。
- [x] F044:L1230 `HRESULT Intersect(const CChain *pOther, bool &fIntersect, CIntersectionResult &isectOnThis, CIntersectionResult &isectOnOther) const` — 用双方游标交底层判定并透传两份结果。
- [x] F044:L1245 `HRESULT IntersectWithSegment(const CVertex *pOther, bool &fIntersect, CIntersectionResult &isect) const` — 游标相对指定支撑段求交，只透传本边结果。
- [x] F044:L1256 `bool IsAtTail() const`、L1261 `bool IsAtItsLastEdge() const` — 分别以游标、当前边尖和尾相等判定。
- [x] F044:L1267 `bool IsATailIntersection(const CIntersectionResult &result) const` — 必须交在边末且该边是末边。
- [x] F044:L1286 `void SetCurrentVertexSmooth(bool val)` — 转发游标的 smooth 写入。
- [x] F044:L1292 `const GpPointR &GetTailPoint() const`、L1298 `const GpPointR &GetHeadPoint() const` — 借用两端的近似坐标。
- [x] F044:L1304 `UINT GetCandidateHeapIndex() const`、L1309 `void SetCandidateHeapIndex(UINT index)` — 读写索引，不单独修改堆。
- [x] F042:L2055 `void ValidateActiveLinks() const` — DBG 检两侧非空邻居的回指。
- [x] F042:L2079 `void Dump(bool fBooleanOperation) const` — DBG 打印坐标、winding 及自分类；布尔模式追加 shape 与布尔分类。
- [x] F042:L2139 `void Validate() const` — DBG 检至少两个顶点并沿后继判断递降顺序。

**Q26-NE13**：按 F044:850–1353 与 F042 关联定义去重；候选点边遍历不证明原游标、支撑段、近似点与任务槽的适用期一致。CVertex 具体谓词另审，不重复计数。B13 新增 43 条（40 头内体，3 DBG 体），CChain 本地静态完成共 82，Q26 在 B13 末为 159 条；正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="q26-vertex-model"></a>

## B14 · `CScanner::CVertex` 表示、链接与访问

F044:496–773 将细分边的前后链接与原支撑段链接分开；端点和精确交点的值可按精确坐标消费，普通交点的精确身份来自两支撑段，不以近似坐标替代。下列并排行分别计定义。

- [x] F042:L354 `void InitializeAtPoint(const GpPointR &pt, bool fIsEndpoint)` — 写坐标，清前后链接和 smooth；端点用支撑尖端槽，精确交点用支撑基点槽并置边位置未定。
- [x] F042:L388 `void InitializeAtIntersection(const CEdgeIntersection &refEdgeIntersect, const GpPointR &pt)` — 复制交点上下文，边位置归未定，保存近似点并清链接及 smooth。
- [x] F042:L413 `void InitializeAsCopy(const CVertex &pOther)` — 值复制后断开前后链并清曲线片段；不作为整条边的复制合同。
- [x] F042:L437 `void InsertAsHead(CVertex *&pHead)` — 双方为端点时接旧头作为后继及支撑尖端，回写旧头前驱与调用方头指针。
- [x] F042:L465 `void InsertAsTail(CVertex *&pTail)` — 旧尾指向新尾并以其作段尖，新尾清后继和段尖，回写调用方尾指针。
- [x] F042:L492 `void LinkEdgeTo(CVertex *pNext)` — 写后继及反链，沿后继的交点重接支撑基点，遇原端点时回写支撑尖端。
- [x] F042:L529 `void Attach(CVertex *pHead)` — 重合端点处用当前尾接对方头的后继和段尖，重指向前驱；末尾交点关联的循环不由本次正常端点拼接比较外推。重复头归池发生在 CChain::Append，不在本体。
- [x] F044:L518 `~CVertex()` — 空体，池另管理存储。
- [x] F044:L540 `CVertex *GetNext() const`、L545 `CVertex *GetPrevious() const` — 读细分边相邻顶点。
- [x] F044:L550 `const CVertex *GetSegmentBase() const`、L727 `CVertex *GetSegmentBase()` — 两重载；端点基点是自身，交点从联合槽读支撑基点。
- [x] F044:L555 `const CVertex *GetSegmentTip() const` — 端点直接取段尖，交点先经支撑基点间接取段尖。
- [x] F044:L561 `const CVertex *GetCrossSegmentBase() const` — 非精确顶点通过交点上下文取另一支撑段基点。
- [x] F044:L568 `bool IsSmoothJoin() const`、L573 `void SetSmoothJoin(bool val)` — 读写接合属性，不变更坐标或关系。
- [x] F044:L580 `const GpPointR &GetApproxCoordinates() const`、L586 `const GpPointR &GetExactCoordinates() const` — 借用同一槽，后者要求精确类型。
- [x] F044:L592 `GpPointR GetSegmentBasePoint() const`、L597 `GpPointR GetSegmentTipPoint() const` — 按值取支撑段两端的精确坐标，不取当前细分边坐标。
- [x] F044:L604 `bool IsSegmentEndpoint() const`、L610 `bool IsExactIntersection() const`、L616 `bool IsExact() const` — 分别查端点、精确交点、两者之并。
- [x] F044:L621 `void SetCurveInfo(const CBezierFragment *pFragment)`、L632 `bool HasCurve() const`、L637 `const CBezierFragment &GetCurve() const`、L642 `void ClearCurve()` — 复制片段描述、查是否关联、借用描述、解除关联；片段对应本顶点结束的上方边，不由此证明曲线对象所有权。
- [x] F044:L648 `double GetAreaContribution() const` — 非尾顶点用本点与后继的坐标叉积，可为负。
- [x] F044:L709 `const GpPointR &GetPoint() const` — 直接借用点槽，不附精确性保证。
- [x] F044:L715 `GpPointR GetSegmentVector() const` — DBG，用支撑段两精确端点形成向量。

**Q26-NE14**：候选 `SoftwareBooleanContours.cs`:75–107 的点身份由工作区舍入与端点匹配表示，不能证明原链与支撑段的双层链接或曲线片段、精确交点上下文的正常结果等价。B14 新增 30 条（F042 七、F044 二十三），CVertex 部分，B14 末 Q26 局部 189。

<a id="q26-vertex-predicates"></a>

## B15 · `CScanner::CVertex` 排序、侧别与边相交

- [x] F042:L561 `COMPARISON CompareWith(const CVertex *pOther) const` — 双精确点直接作 YX；混合类型用交点上下文比较精确点，必要时反转顺序；双近似点仍比较交点上下文而非舍入后的点。
- [x] F044:L660 `bool IsHigherThan(const CVertex *pOther) const`、L667 `bool CoincidesWith(const CVertex *pOther) const` — 同一谓词分别查严格大于、相等。
- [x] F042:L615 `SCANNER_LOCATION LocateVertex(const CVertex *v) const` — 精确点对支撑线判侧；普通交点若另一支撑段基点就是本支撑段基点，保持 Incident，否则委托横截交点侧判定。此处是相对整条支撑线，不是半开细分边范围判断。
- [x] F042:L667 `HRESULT Intersect(const CVertex *pOther, bool &fIntersect, CIntersectionResult &refOnThis, CIntersectionResult &refOnOther) const` — 先求支撑段横截，形成对侧结果，再各自将位置限定于当前细分边；两边均接受才报告相交。
- [x] F042:L738 `HRESULT IntersectWithSegment(const CVertex *pSegmentBase, bool &fIntersect, CIntersectionResult &result) const` — 只在本细分边设置位置，不检查对方细分边；正常调用预期交点确在本边。
- [x] F042:L799 `bool QueryAndSetEdgeIntersection(CLineSegmentIntersection::LOCATION eLocation, CIntersectionResult &result) const` — 整段重合于当前边时沿用支撑段位置；否则以精确点或同段交点比较筛掉边基及其上方、边尖下方；包含边尖并标 Last，其余为 Open。
- [x] F042:L965 `GpPointR EvalIntersectApproxCoordinates(const CEdgeIntersection &isect) const` — 从支撑段基点加比例乘支撑向量，产生显示/输出近似值，不覆盖精确身份。
- [x] F042:L1024 `void AssertValid() const` — DBG 检查下游交点的支撑基点和存在时的段尖；交点转其支撑基点核查，不改变状态。

**Q26-NE15**：正常端点接触、双边内部交点及同一支撑线多次切分须区分半开边归属和坐标近似。候选 `SoftwareBooleanContours.cs`:48–90 的浮点参数过滤与舍入未证明原上下文排序等价。Q21 谓词定义不重计。新增 9 条，CVertex 文本完成共 39 条；B15 末 Q26 局部 198 条。

<a id="q26-pools-heaps"></a>

## B16 · 池与候选堆支撑

下列并排列举按独立行号计。TMemBlockBase/CHeap 的继承定义不计入本组。

- [x] **CCurvePool（5）**：F044:L409 `CCurvePool()`、L414 `virtual ~CCurvePool()` 初始化当前为空/空析构；L418 `void SetNoCurve()` 清当前指针而非释放，L429 `const CBezier *GetCurrentCurve() const` 借用。F042:L990 `HRESULT AddCurve(const GpPointR &ptFirst, const GpPointR *pPt)` 分配记录并初始化四点副本。
- [x] **CVertexPool（6）**：F044:L793 `CVertexPool(CCurvePool &pool)` 借用曲线池、计数归零，L801 `virtual ~CVertexPool()` 空体。F042:L1069 `HRESULT AllocateVertex(CVertex *&pNew)` 在计数门内委托 Allocate；L1098 `HRESULT AllocateVertexAtPoint(const GpPointR &pt, bool fEndpoint, CVertex *&pNew)` 成功后按点初始化；L1127 `HRESULT AllocateVertexAtIntersection(const CEdgeIntersection &isect, const GpPointR &pt, CVertex *&pNew)` 成功且非空则写交点状态；L1153 `HRESULT CopyVertex(const CVertex *pvt, CVertex *&pNew)` 另走计数门和副本初始化。这些体只见计数读取，不外推实际记账。
- [x] **CChainPool（5）**：F044:L1369 `CChainPool()` 默认 winding、shape0，DBG id0；L1378 `virtual ~CChainPool()` 空体；L1386 `void SetFillMode(MilFillMode::Enum eFillMode)` 写未来分配模式。F042:L2175 `CChain *AllocateChain(CVertexPool &refVertexPool)` 按当前规则/shape 初始化池链，DBG 增 id；L2203 `HRESULT SetNext()` 只从 0 到 1，不接受第三输入。
- [x] **CIntersectionPool（3）**：F044:L220 `CIntersectionPool()` 仅 DBG id1，L227 `virtual ~CIntersectionPool()` 空体；F042:L73 `HRESULT AllocateIntersection(CLineSegmentIntersection *&pNew)` 分配后显式 Initialize，DBG 给 id。
- [x] **CChainHolder（4）**：F044:L1405 `CChainHolder(CChain *pChain)` 保存借用指针，L1410 `operator CChain const *() const`、L1415 `operator CChain *()` 返回同址，L1420 `bool operator==(const CChainHolder &other) const` 比身份。
- [x] **CCandidateChain（5）**：F044:L1432 `CCandidateChain(CChain *pChain)` 转基类；L1434 `bool IsGreaterThan(const CCandidateChain &other) const` 比当前边尖高度；L1441 `UINT GetIndex() const`、L1446 `void SetIndex(UINT index)` 转链的索引；L1451 `void Dump() const` 体总在，DBG 内委托打印。
- [x] **CMasterChain（3）**：F044:L1462 `CMasterChain(CChain *pChain)` 转基类；L1464 `bool IsGreaterThan(const CMasterChain &other) const` 比链头而非当前边尖；L1471 `void Dump() const` 体总在，DBG 内打印。
- [x] **CMasterHeap（2）**：F044:L1483 `HRESULT Insert(CChain *pChain)` 包成主链入堆；L1488 `CChain *GetTop()` 空则无对象，非空借用堆顶。
- [x] **CCandidateHeap（2）**：F044:L1504 `HRESULT Insert(CChain *pChain)` 包成候选链入堆；L1509 `CChain *GetTop()` 不弹出，空堆返回空。

**Q26-NE16**：候选 `SoftwareBooleanContours.cs`:48–90/92–107 的有向边集合不确定原两种堆键、shape 切换、对象池和片段借用寿命等价；这些是正常路径静态职责，实际构建/DBG 及内存合同留待证。B16 新增 35 条／9 类，B16 末 Q26 局部 233 条。

<a id="q26-intersection-records"></a>

## B17 · 交点上下文与半开支撑段

### `CScanner::CEdgeIntersection`

- [x] F042:L109 `void Initialize()` — 段角色及边位置置未定，交点与交叉段指针清空。
- [x] F042:L132 `void Copy(const CEdgeIntersection &other)` — 复制角色、位置与两个引用，不深拷贝交点记录。
- [x] F044:L265 `void SetEdgeLocation(CLineSegmentIntersection::LOCATION loc)`、L271 `CLineSegmentIntersection::LOCATION GetEdgeLocation() const` — 操作细分边位置槽，不改支撑段参数。
- [x] F044:L276 `const CLineSegmentIntersection &GetIntersection() const` — 借用池记录。
- [x] F044:L282 `bool IsUnderlyingSegmentAB() const` — 已知角色时判断是否 AB。
- [x] F044:L288 `const CVertex *GetCrossSegmentBase() const` — 借用交叉支撑段基点。
- [x] F042:L152 `double GetParameterAlongSegment() const` — 按 AB/CD 选相应近似参数。
- [x] F044:L296 `COMPARISON CompareWithIntersection(const CEdgeIntersection &other) const` — 同一记录直接相等，不同记录走 Q21 全局 YX 排序。
- [x] F044:L306 `COMPARISON CompareWithPoint(const GpPointR &pt) const` — 将坐标交 Q21 交点与点排序。
- [x] F042:L182 `COMPARISON CompareWithSameSegmentIntersection(const CEdgeIntersection &other) const` — 按双方 AB/CD 角色选择共段配对；支撑方向自上往下，故反转 Q21 参数排序结果以匹配 YX。

### `CScanner::CIntersectionResult`

- [x] F044:L354 `CIntersectionResult()` — 私有空体，不供正常无记录构造。
- [x] F044:L357 `CIntersectionResult(CLineSegmentIntersection *pIntersection)` — 存池记录指针，不接管所有权。
- [x] F044:L384 `bool IsExact() const`、L386 `GpPointR GetExactCoordinates() const` — 查精确标志，满足时按值取点。
- [x] F042:L251 `bool IntersectSegments(const CVertex *pABBase, const CVertex *pCDBase, CLineSegmentIntersection::LOCATION &eLocationOnAB, CLineSegmentIntersection::LOCATION &eLocationOnCD)` — 汇集两支撑段精确端点，仅接受横截且两边皆非首端；AB 记录借用 CD 基点。交在任一段尖时保留精确点，内部只标非精确。
- [x] F042:L329 `void FormDualIntersectionOnCD(const CIntersectionResult &refOnAB, const CVertex *pABBase)` — 复制已有状态并改成 CD 角色和 AB 交叉基点；不重算也不独立分配求交记录。

**Q26-NE17**：F044:363–365 的显式拷贝构造仅有声明，原 WpfGfx 内查限定定义无命中，不计、不判缺实现。候选的参数切分没有证明与原同记录身份、AB/CD 双视图、半开起点排除及端点精确回取等价；Q21 谓词本体不重计。B17 新增 17 条／2 类，B17 末 Q26 局部 250；分类器及扫描输出余体留下一片。

<a id="q26-closeout"></a>

## B18 · 默认分类、派发边界与组末

- [x] F044:L1658 `CScanner::CClassifier::CClassifier()` — 空体，不持有图形。
- [x] F044:L1662 `virtual CScanner::CClassifier::~CClassifier()` — 空体，未新增资源清理。
- [x] F042:L3273 `void CScanner::CClassifier::Classify(CChain *pLeftmostTail, CChain *pLeftmostHead, CChain *pLeft)` ↔ F044:1666–1671 — 有尾时令首头续接左尾，此后逐头用当前左邻分类；无尾时从首头和外围左邻开始。重合抵消留给 CJunction 第二遍，布尔分类器实现归 Q09。
- [x] F044:L2129 `virtual bool CScanner::IsBooleanOperation() const` — DBG 默认假，仅选择诊断视图。
- [x] F042:L4291 `void CScanner::Trace(PCWSTR pStr, int id) const` ↔ F044:2119–2122 — DBG 跟踪开启时记录事件和链号，依次打印主表、活跃表和候选堆，非几何输出。
- [x] F042:L4322 `void CScanner::ValidateAt(const CVertex *pVertex) const` ↔ F044:2125–2126 — DBG 先校验主表和候选堆，有事件点才校验活跃表位置，并检查活跃表与候选堆双向包含。
- [x] F044:L124 `MIL_FORCEINLINE bool AreAscending(const GpPointR &ptFirst, const GpPointR &ptSecond)` — 按 Y、再 X 严格上升；相等返回假，不采用注释中的 ≤。
- [x] F044:L149 `MIL_FORCEINLINE COMPARISON ComparePoints(const GpPointR &ptFirst, const GpPointR &ptSecond)` — 对正常有限点按 Y 再 X 三值比较，交点上下文比较不在本体。

**Q26-NE18**：F044:2111–2115 仅声明任务纯虚输出 `ProcessTheJunction`/`ProcessCurrentVertex`，不计本组定义；具体消费看 Q02/Q09/Q36。候选 `SoftwareBooleanContours.cs`:75–107/135–146 的采样与接环不能证明原填充规则续接或回调次序等价。F042:26 的 PCH、:32–56 调试变量/链位掩码/上限及 F044:26–106 的诊断、条件、侧别转换宏均为支持，未把展开点当独立函数；实际编译宏、浮点合同、消费与产物未验收。无体声明与已在其他物理组登记的调用不重计。

B18 新增 **8 条**：分类器 3、扫描器诊断 3、自由顺序助手 2。F042/F044 局部文本组末累计 **258 条（256 成员＋2 自由）／18 类**，其中 `CScanner` 34 条。Q26-NE01–18 保留，F043 仍独归 Q27。正式门未勾，四格 NotRun，Stage3GlobalLocked。
