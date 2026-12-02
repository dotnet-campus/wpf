# M04/Q36：填充分解

[任务](checklist-002.md#L66) · [队列](../../plans/m04-geometry/queue-001.md#L46) · [权威汇总](class-progress.md)

范围 F057 `tessellate.cpp`、F058 `Tessellate.h`。按物理定义计，Q26 扫描器与 Q19 sink 不复计；F043 留 Q27。

<a id="q36-vertex-ref"></a>

## B01–B03 · 顶点引用及其池

- [x] F058:L72 `CVertexRef()`、L73 `~CVertexRef()` — 两空体；引用及索引由显式初始化设置，不拥有源顶点。
- [x] F057:L82 `void Initialize(const CVertex *pVertex, WORD wIndex)` — 存借用地址及三角索引，清邻接。
- [x] F057:L61 `void operator=(const CVertexRef &other)` — 按值复制索引与三个指针，不重接邻居的反链。
- [x] F058:L82 `CVertexRef *GetLeft() const`、L87 `CVertexRef *GetRight() const` — 借用左右邻。
- [x] F058:L92 `const WORD &Index() const`、L97 `WORD HasIndex() const` — 借用索引；`0xffff` 为无索引，查询返回 0/1。
- [x] F058:L102 `void SetAsLeftmost()`、L107 `void SetAsRightmost()` — 清自身一端，不改另一对象。
- [x] F058:L112 `const GpPointR &GetPoint() const`、L118 `bool IsLowerThan(const CVertexRef *pOther) const` — 借用源顶点点槽；使用点的 YX 升序，不是精确交点上下文比较。
- [x] F057:L104 `void LinkTo(CVertexRef *pRight)` — 接右邻并回写其左邻，空时仅清本端。
- [x] F057:L226 `CVertexRef *Split(CVertexRefPool &mem)` — 池中创建共享顶点/索引的引用，继承右链并切断外侧，使原引用留左片末端、副本为右片首端；不重复创建输出顶点。
- [x] F058:L131 `bool CoincidesWith(const CVertexRef *pOther) const` — DBG 委托源顶点重合判断。
- [x] F057:L128 `void AssertNoLeftDuplicate()`、L145 `void AssertNoRightDuplicate()` — DBG 沿两方向各查是否回访自身，并非对几何坐标去重。
- [x] F057:L162 `void Dump() const` — DBG 打印编号及点坐标。
- [x] F058:L165 `CVertexRefPool()`、L172 `virtual ~CVertexRefPool()` — DBG 计号从零；空析构，基类管理存储。
- [x] F057:L188 `CVertexRef *AllocateVertexRef(const CVertex *pVertex, WORD wIndex)` — 池分配后显式初始化并在 DBG 分配编号；不拥有源顶点。

**Q36-NE01**：`SoftwareBooleanContours.cs`:92–107 的端点接环不证明 ceiling 分段、索引共享或借用寿命等价。B01–B03 计 **21 条／2 类**（CVertexRef 18、CVertexRefPool 3）；此为接手基点；实际配置待证。正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="q36-interface"></a>

## B04 · 接口、索引与输出

- [x] F058:L192 `CTessellator(IGeometrySink &sink, double rTolerance)`；基类收展平容差，成员借用 sink。
- [x] F058:L203 `virtual ~CTessellator()`；空体，不销毁借用的 sink；成员池按对象寿命析构。
- [x] F058:L210 `void SetCeiling(CChain *pChain, CVertexRef *pCeiling)`；通过链的任务槽登记 ceiling 端点，不移交所有权。
- [x] F058:L220 `CVertexRef *GetCeiling(CChain *pChain)`；无运行时类型检查，将任务槽转回引用。
- [x] F058:L291 `MIL_FORCEINLINE HRESULT CreateTriangle(const CVertexRef &vr1, const CVertexRef &vr2, const CVertexRef &vr3)`；按给定顺序提交三个索引并返回 sink 结果；DBG 可打印，不改三角形顺序。

## B05 · 顶点索引

- [x] F057:L861 `MIL_FORCEINLINE HRESULT CTessellator::AddVertex(const GpPointR &ptR, WORD &wIndex)`；逆缩放与平移后转 `MilPoint2F`，由 sink 填 16 位索引并返回 HRESULT；本体不实施容量或回滚策略。

<a id="q36-events"></a>

## B06 · 交会点（独占）

- [x] F057:L286 `HRESULT CTessellator::ProcessTheJunction()`；过滤取消/冗余链，空有效事件不输出；一次顶点输出供头尾共享，先处理尾，后按有效头尾与侧别选择接管、建带、分带或合带；`IFC` 失败退出，不见回滚。L345 分带后与 L643–652 都有中间头链建带路径，保留原调用不推定等价或无重复副作用。

## B07 · 尾链（独占）

- [x] F057:L394 `HRESULT CTessellator::ProcessAllTails(WORD wIndex, CChain *pLeftmost, const CChain *pRightmost)`；使用实际尾而非游标，共用索引但分别分配引用；分配失败退出，侧别处理用 `THR` 赋 `hr` 而非 `IFC`，循环后返回最后保留的值，不可假定首个失败立即返回。

## B08 · 建带（独占）

- [x] F057:L444 `HRESULT CTessellator::CreateBands(CChain *pFirst, const CChain *pLast, WORD wIndex)`；按左右成对共享单个起始引用，奇数余头接管最右尾任务；检查侧别/尾存在，OOM 停止，无事务撤销。

## B09 · 合带（独占）

- [x] F057:L517 `HRESULT CTessellator::MergeTheBands(CChain *pLeftmostTail, CChain *pRightmostTail)`；合并共享位置，重接链并释放多余池引用；左 ceiling 仅一项则转挂给相邻活链；缺活链返回 `WGXERR_SCANNER_FAILED`，将退役尾链不主动解绑。

## B10 · 分带（独占）

- [x] F057:L592 `HRESULT CTessellator::SplitTheBand(CChain *pLeftmostHead, CChain *pRightmostHead, WORD wIndex)`；沿右链查 YX 局部最低，复制引用共用索引；若最低在最右则手动重挂；再接两外头并建中间带；OOM/连接失败中止，已改链不回滚。

## B11 · 接链与普通顶点

- [x] F057:L677 `HRESULT CTessellator::Connect(CChain *pChain, CVertexRef *pCeiling, WORD wIndex)`；分配头引用，挂到给定 ceiling，按侧派送并转发失败。
- [x] F057:L724 `HRESULT CTessellator::ProcessCurrentVertex(CChain *pChain)`；非尾游标以近似坐标先输出顶点再分配借用引用，按侧处理；分配/输出失败可留下已提交顶点，DBG 验证不是正式回滚。

## B12 · 转向判据

- [x] F057:L36 `inline bool IsLeftTurn(const GpPointR &A, const GpPointR &B, const GpPointR &C)`；相邻向量行列式严格大于零；共线为假，不是 Q26 的精确交点判据。

## B13 · 右侧推进（独占）

- [x] F057:L770 `HRESULT CTessellator::ProcessAsRight(CChain *pChain, CVertexRef *pNext)`；从右端插入后向左裁角，遇左转/缺前驱停止；按 `(next,left,leftLeft)` 提交，成功才重接并归还池引用；失败时先前变更仍在。

## B14 · 左侧推进（独占）

- [x] F057:L818 `HRESULT CTessellator::ProcessAsLeft(CChain *pChain, CVertexRef *pNext)`；从左端插入后向右裁角，判据点序镜像，三角提交为 `(next,right,rightRight)`；两侧均先读取 `pNext` 点后检查，调用者须提供有效引用。

## B15 · DBG 诊断

- [x] F057:L893 `void CTessellator::ValidateBands()`；检查活链配对、双向链接与末端同一性；新头未入活链时不可在交会点末尾直接调用。
- [x] F057:L939 `void CTessellator::DumpBands()`；输出活链及 ceiling，可记录缺右链，不作为生产状态验证。

<a id="q36-closeout"></a>

## 组末静态对账

F057 21 条、F058 18 条，共 **39 个物理定义／3 类**（18＋3＋17 类成员、1 个自由助手）。B04–B15 净增 18 条／1 类。头声明回连实现，不重计；F057:L28 诊断变量、L29/L31 coincidence 宏、F058:L24–32 extern 与 `VALIDATE_BANDS` 条件宏为支持项，不计方法。coincidence 宏本体仅求值，调用点没有把返回值作断言。`SCAN_TESTING` 验证调用与 `DBG` 声明/定义的实际配置待核。

- **Q36-NE01**：布尔端点接环不是三角 sink/ceiling 的对照；下一步追 Q16/Q26 的扫描入口到 Q19 实际 sink 拓扑、索引容量、借用寿命及提交次序，不迁 owner。
- **Q36-NE02**：尾链处理 HRESULT 覆盖、分带的两处中间头处理，以及顶点／三角输出失败的部分提交均仅登记静态证据；需在获授权后结合实际宏、调用配置和针对性样例核实，不确认为缺陷。

本地文本 Reviewed；映射/配置 NeedsEvidence；正式门仍开列未勾。四格 NotRun，Stage3GlobalLocked。
