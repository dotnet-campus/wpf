# M04/Q09 紧凑组账：布尔运算与轮廓

[任务](checklist-001.md#L38) · [原队列](../../plans/m04-geometry/queue-001.md#L19) · [清册](../../inventory/m04-geometry/files-001.md#L26) · [权威计数](class-progress.md)

F015 `Boolean.cpp` / F016 `Boolean.h`；采用物理文件＋定义起始行作稳定局部键。这里只登记已交付类，不以局部计数充当 Q09 分母；其余类与自由定义仍待登记。仅核正常静态行为/兼容性。

<a id="q09-modes"></a>

## B01 · 运算模式：`CBoolean` 与 `CBoolean::CBooleanClassifier`

- [x] F016:L393 `CBoolean::CBoolean(IShapeBuilder *pResult, MilCombineMode::Enum eOperation, bool fRetrieveCurves=true, double rTolerance=0)` :393–406 — 把输出、恢复曲线选项和容差交 COutline，给 junction 绑定同对象内的模式分类器；候选模式值随 `TryCombine` 参数传入，不构造扫描对象。
- [x] F016:L408 `virtual CBoolean::~CBoolean()` :408–410 — 派生本体空，正常析构交成员与基类；候选为静态过程，无此对象生命周期。
- [x] F016:L412 `HRESULT CBoolean::SetNext()` :412–415 — 转发到扫描链集合的下一输入；候选 `TryCombine` 一次接收两份 figure 与各自填充规则。
- [x] F016:L417 `virtual bool CBoolean::IsBooleanOperation() const` :416–421 — 仅 DBG，返回真；计独立定义，不计为候选运算模式。
- [x] F016:L360 `CBoolean::CBooleanClassifier::CBooleanClassifier()` :360–362 — 私有空体，正常 `CBoolean` 走带模式重载；不把空构造视为正常分类入口。
- [x] F015:L994 `CBoolean::CBooleanClassifier::CBooleanClassifier(MilCombineMode::Enum eOperation)` :994–1000 ↔ F016:365–366 — 保存模式，按两个操作数清零 tail、left 及 inside 状态。
- [x] F016:L368 `virtual CBoolean::CBooleanClassifier::~CBooleanClassifier()` :368–370 — 空体，指针是局部扫描状态，不在本体释放链。
- [x] F015:L1017 `void CBoolean::CBooleanClassifier::Classify(CChain *pLeftmostTail, CChain *pLeftmostHead, CChain *pLeft)` :1017–1065 ↔ F016:372–377 — 按操作数寻找首尾链与左邻，初始化内侧状态，再按从左到右遍历 head；候选在边两侧采样，不沿原 junction 顺序保存状态。
- [x] F015:L1075 `void CBoolean::CBooleanClassifier::ClassifyChain(CChain *pChain)` :1075–1157 ↔ F016:380–381 — 首条 head 可继承同形 tail，其余承接同形左邻；更新 inside 后仅对非自冗余边应用模式。Union 去另一形内部边，Intersect 去外部边；Exclude 保留 A 外露边、翻转落在 A 内的 B 边；Xor 翻转另一形内部边。

**Q09-NE01**：候选 `SoftwareBooleanContours.cs`:36–46 以两侧填充判定的 `x||y`、`x&&y`、`x&&!y`、`x!=y` 表达四模式，:75–89 定向边，:135–146 使用 winding 或奇偶。正常集合合同可对照，但共边、孔边取向及边界重合的轮廓组织不由真值表证明。需核 Q26 扫描链与候选拓扑路径；DBG 实际配置未验收。

B01 合计 2 类、9 条已审独立定义（含 1 DBG）；正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="q09-prefigures"></a>

## B02 · 轮廓拼接状态：`COutline::CPreFigure` 与 `COutline::CPreFigurePool`

- [x] F015:L47 `void COutline::CPreFigure::Initialize(CChain *pFirst, CChain *pLast)` :47–56 ↔ F016:68–71 — 登记首尾链并通过下列两个入口设置回指；无显式构析，首尾初始化由池完成。
- [x] F015:L70 `void COutline::CPreFigure::Assume(CPreFigure *pOther)` :70–78 ↔ F016:74–75 — 只转移供方尾链端点回指、清空供方两端；实际接链由上层完成，不逐个迁移中间链。
- [x] F015:L88 `HRESULT COutline::CPreFigure::AddToShape(COutline &refOutline)` :88–113 ↔ F016:77–78 — 创建并起始 figure，从首链沿后继依次输出，正常结束后清首尾；输出不是再次按坐标寻找后继。
- [x] F016:L81 `void COutline::CPreFigure::AssumeAsFirst(CChain *pChain)` :81–85 — 写链任务回指及本预图形起点。
- [x] F016:L87 `void COutline::CPreFigure::AssumeAsLast(CChain *pChain)` :87–91 — 同样设置回指并更新末端，不改起点。
- [x] F016:L95 `void COutline::CPreFigure::LinkChainTo(CChain *pChain, CChain *pNextChain)` :95–103 — 把后继写到独立的任务数据槽 2，不覆盖端点所有者槽。
- [x] F016:L105 `CChain *COutline::CPreFigure::GetNextChain(CChain *pChain)` :105–111 — 从槽 2 取后继链；用于顺链输出，非按空间排序。
- [x] F016:L135 `COutline::CPreFigurePool::CPreFigurePool()` :135–137 — 空派生体，池行为留给基类。
- [x] F016:L139 `virtual COutline::CPreFigurePool::~CPreFigurePool()` :139–141 — 空派生体，不重新遍历轮廓。
- [x] F015:L129 `COutline::CPreFigure *COutline::CPreFigurePool::AllocatePreFigure(CChain *pFirst, CChain *pLast)` :129–143 ↔ F016:143–146 — 正常取得池对象后初始化端点并返回对象；没有对应的候选池 API。

**Q09-NE02**：候选 `SoftwareBooleanContours.cs`:89–107 从有向边集合择起边，按端点相等找后继，多后继按转角续接，闭环才生成 figure。常规单环输出职责可对照；显式首尾转移、拼接顺序、闭环起点及相切多环的组织尚不能直接等同。B02 计 2 类、10 条定义；Q09 局部累计 19 条，未达组末。

<a id="q09-junction"></a>

## B03 · `COutline` 主轮廓状态与 junction 分流（部分）

- [x] F015:L161 `COutline::COutline(IShapeBuilder *pResult, bool fRetrieveCurves, double rTolerance)` :161–186 ↔ F016:161–166 — 容差交扫描器；保存结果接收方，按是否恢复曲线选择成对的顶点/闭合成员函数，未开始时 current figure 与曲线顶点为空。候选点环输出不提供此开关。
- [x] F016:L169 `virtual COutline::~COutline()` :169–171 — 派生体空；成员和基类按正常析构处理，不在本体输出图形。
- [x] F016:L176 `virtual HRESULT COutline::ProcessCurrentVertex(CChain *)` :176–181 — 普通顶点回调直接返回 `S_OK`，轮廓拼接职责集中在 junction；不要由 stub 推断轮廓未实现。
- [x] F016:L258 `void COutline::operator=(const COutline &other)` :258 — 受保护，未复制扫描、接收方或曲线状态；正常创建走构造，不把此定义当作轮廓复制合同。
- [x] F015:L208 `HRESULT COutline::ProcessTheJunction()` :208–302 ↔ F016:174 — 过滤冗余/抵消链；无有效链不输出。左空时按 head/tail 配对；左实且两者都有时先接左端再处理余项；只剩 heads 时先由两端建立预图形，只有 tails 时视左侧填充决定先接极端还是直接配对。

**Q09-NE03**：候选 `SoftwareBooleanContours.cs`:75–107 先按内外差保留有向边，再由端点与转角择续边，未显式重建 head/tail 或左侧填充状态。普通单环可比较输出环数、点序与洞方向；相切时需再核配对与图形合并规则。B03 新增 5 条定义、`COutline` 部分交付；该批结束时 Q09 累计 24 条。

<a id="q09-splice"></a>

## B04 · `COutline` 链拼接

- [x] F015:L312 `HRESULT COutline::ResetLeft(CChain *&pLeftmost, CChain *&pRightmost)` :312–333 — 消耗左界；若它也是右界则清空两端，否则左界取下一个有效链。
- [x] F015:L344 `HRESULT COutline::ResetBoth(CChain *&pLeftmost, CChain *&pRightmost)` :344–372 — 消耗两端；相邻两链消耗后置空，否则两端向内取有效邻链。
- [x] F015:L382 `HRESULT COutline::StartPreFigure(CChain *pFirst, CChain *pLast)` :382–406 — 从池取得以两个不同链为端点的预图形，再写首链后继。
- [x] F015:L417 `HRESULT COutline::AppendPairs(CChain *pLeftHead, CChain *pRightHead, CChain *pLeftTail, CChain *pRightTail)` :417–454 — 分别配对，若两侧各余一条则右端尾在前、头在后续接。
- [x] F015:L464 `HRESULT COutline::AppendHeadPairs(CChain *pLeftmost, const CChain *pRightmost, bool &fOddCount)` :464–505 — 从左向右取左右链对，以右链为首创建预图形，报告剩余奇偶。
- [x] F015:L515 `HRESULT COutline::AppendTailPairs(CChain *pLeftmost, const CChain *pRightmost, bool &fOddCount)` :515–557 — 从左向右对接尾链，左链作 leader，报告剩余奇偶。
- [x] F015:L572 `HRESULT COutline::AppendTails(CChain *pLeader, CChain *pTrailer)` :572–605 — 同 owner 时送入形状并闭合，不同 owner 时接后继并转尾；正常路径均将 trailer 对应的预图形归还池。该释放不等于释放链。
- [x] F015:L615 `void COutline::Append(CChain *pHead, CChain *pTail, bool fReverse)` :615–639 — 已有预图形从 tail 获取；反向时尾接头并替换末端，否则头接尾并替换首端。
- [x] F016:L195 `COutline::CPreFigure *COutline::GetOwnerOf(CChain *pChain)` :195–198 — 读任务槽中的预图形回指，不增所有权。
- [x] F016:L303 `void COutline::LinkChainTo(CChain *pChain, CChain *pNextChain)` :303–311 — 写任务槽 2 的链后继；与嵌套类同名体物理不同。
- [x] F016:L313 `CChain *COutline::GetNextChain(CChain *pChain)` :313–319 — 读任务槽 2；与嵌套类同名体分列。

F015 八体配 F016:200–255，不重计。候选 `SoftwareBooleanContours.cs`:92–109 通过移除已用有向边和局部点表形成闭环，不保留跨交汇点的预图形 owner 或池对象。常规环形结果可比较；触点处的拼接、环顺序及洞归属仍沿 Q09-NE02/03 待证。B04 新增 11 条，彼时 Q09 累计 35，`COutline` 部分 16。

<a id="q09-output"></a>

## B05 · `COutline` 结果构建

- [x] F015:L650 `HRESULT COutline::AddOutlineFigure()` :650–654 — 向 shape builder 申请当前 figure，交接构建接收方。
- [x] F015:L665 `HRESULT COutline::AddChainToFigure(CChain *pChain)` :665–704 — 右链由尾向头，左链由头向尾；跳过当前遍历起点，记录遍历方向和相对源段翻转。
- [x] F015:L715 `HRESULT COutline::StartFigure(const CChain *pChain)` :715–737 — 以右链尾或左链头起步，经逆缩放和平移回到结果坐标再转 FLOAT。
- [x] F016:L264 `HRESULT COutline::AddOutlineVertex(const CVertex *pVertex)` :264–268 — 分派到构造时选定的顶点入口。
- [x] F016:L270 `HRESULT COutline::CloseFigure()` :270–274 — 分派到同模式的闭合入口。
- [x] F015:L846 `HRESULT COutline::AddVertexSimple(const CVertex *pVertex)` :846–861 — 转回坐标，输出直线及 smooth-join 标志。
- [x] F015:L872 `HRESULT COutline::AddVertexWithCurves(const CVertex *pVertex)` :872–900 — 根据遍历方向从本顶点或下个顶点读片段标签；遇直线先输出已聚合曲线，再写直线。
- [x] F015:L748 `HRESULT COutline::AddCurveFragment(const CBezierFragment *pFragment, const CVertex *pVertex)` :748–790 — 尝试按段方向合并；不可合并先输出旧片再更新当前片及方向，最后记录末顶点。父曲线仍为借用（Q06）。
- [x] F015:L801 `HRESULT COutline::FlushCurve()` :801–835 — 重建聚合片，正常仅输出非退化曲线；若反向则交换两个控制点，最后解除片段引用。
- [x] F015:L955 `HRESULT COutline::AddCurve(const GpPointR &controlPoint1, const GpPointR &controlPoint2, const CVertex *pVertex)` :955–980 — 控制点直接窄化；末端用扫描顶点还原坐标；将 smooth-join 一并交 Bézier builder。
- [x] F015:L910 `HRESULT COutline::CloseFigureSimple()` :910–920 — 正常闭合后清当前 figure 引用，不在本体释放 builder。
- [x] F015:L930 `HRESULT COutline::CloseFigureWithCurves()` :930–945 — 闭合前先输出最后待交曲线，闭合后同样清当前引用。

F015 十体配 F016:262/276–301；F016 两体独立。**Q09-NE04**：候选 `SoftwareBooleanContours.cs`:92–107 产生工作区还原后的点环，`GeometryExports.cs`:85–96 再做结果变换、FLOAT 窄化并以 Winding 输出。正常闭环可对照；原实现的曲线控制点、平滑接点、闭合前曲线状态及借用对象合同不等于候选点环。与 Q06 的原曲线定义及 Q08 的说明文档不重计。B05 新增 12 条，`COutline` 共 28 条静态完成，Q09 在 B05 末累计 47 条。

<a id="q09-closeout"></a>

## B06 · `CRelation`、诊断与组末

- [x] F015:L1172 `CRelation::CRelation(double rTolerance)` :1172–1178 ↔ F016:440 — 选择 Intersect 分类，关闭曲线恢复、无结果 builder；inside/outside 初始均假，结果 Unknown。
- [x] F016:L442 `virtual CRelation::~CRelation()` :442–444 — 空体；没有派生层结果对象要释放。
- [x] F015:L1192 `HRESULT CRelation::ProcessTheJunction()` :1192–1231 ↔ F016:447 — 看非自冗余 head，交集标记冗余即记该操作数有外边，否则有内边；同一操作数同时内外即记录 Overlap 并令扫描结束。不构建轮廓。
- [x] F015:L1245 `MilPathsRelation::Enum CRelation::GetResult()` :1245–1278 ↔ F016:449 — 已有 Overlap 优先，否则优先形状 0 的内边（IsContained），其次形状 1（Contains），都没有则 Disjoint。
- [x] F015:L1289 `void CRelation::Dump()` :1289–1297 ↔ F016:451–453 — `DBG` 才有，记录两形状内外状态并转交枚举打印，不改状态。
- [x] F015:L1308 `void DumpRelation(MilPathsRelation::Enum eResult)` :1308–1337 ↔ F016:43–45 — `DBG` 自由函数，按枚举打印文字，计定义不计类。

**Q09-NE05**：候选 `GeometryExports.cs`:222–241 以交集和两次定向差集的环是否为空决定关系，正常结果优先顺序为无交集、A 无剩余、B 无剩余、其他；不是原链内外标志。接触、完全重合及带洞包含的行为需另证，不用源码结构直接宣布等价。

**Q09-NE06**：F015/F016 的显式方法及条件文本对账为 F015 32 条 + F016 21 条 = 53 条，6 类共 52 条、DBG 自由定义 1 条。DBG 共 3 体（含 B01 `IsBooleanOperation`），配对声明不再计。正常状态/生命周期已静态记录；真实配置、产物及映射验收待证。四格 NotRun，正式门不勾，Stage3GlobalLocked。
