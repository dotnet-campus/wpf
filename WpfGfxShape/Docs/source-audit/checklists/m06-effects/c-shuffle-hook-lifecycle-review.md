# M06 C-Shuffle：挂钩记录的附加、摘取与回收

<a id="c-shuffle-hook-lifecycle"></a>

[容器合同](c-shuffle-hook-list-review.md#c-shuffle-hook-list)。这里只核普通节点和计数，不推导调度选择策略；F111 仅配对声明，定义归 F113。

- [x] F113:374–389 ↔ F111:375 `Hook *CProgram::AllocHook()`：有回收头时摘出并推进头；否则向程序存储申请记录大小，可返回空。此定义不清洗节点字段，调用者须初始化其使用部分。
- [x] F113:356–372 ↔ F111:370 `__checkReturn HRESULT CProgram::AddHook(COperator *pBlocker, COperator *pDependent)`：无节点时走内存错误返回，不修改依赖链或计数；取得节点后绑定被依赖记录，头插到 blocker 的 dependents，并增加 dependent 的 blocker 计数。这里不查重，也不证明计数可无限增长；要求两端有效。
- [x] F113:345–354 ↔ F111:414 `COperator* CProgram::ChooseNextOperator(struct ShuffleCtx &ctx)`：以前置非空的就绪链为输入，读头部操作指针，摘头，把节点交回回收链，返回原操作指针。不在此定义比较队列候选，也不释放操作对象。
- [x] F113:391–396 ↔ F111:376 `void CProgram::RecycleHook(Hook *pHook)`：覆盖节点后继并推到回收链头；要求有效且未重复入回收链的节点，不重置其操作指针，不归还存储。

F113 新增 4 个本地定义结转，累计 11/15（容器 7 + 本批 4）。仍未审 `Shuffle`、`CheckImplicitDependencies`、`CheckFlagsDependencies`、`ShuffleSpan` 四个定义，既有诊断局部不计完整定义。正式配置、指针生命周期、消费者和 C4 未证。
