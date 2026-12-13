# M06 C-Mapper：上下文历史记录

<a id="c-mapper-history"></a>

[既有基础记录](c-mapper-state-review.md#c-mapper-state)。F102:137–284 是本地 `RegHistory` 枚举和 `CMapContext` 类；F103:18 只是前置声明。只核历史记录字段，不展开另外的搬移位置选择、发射或执行。下列七个定义同处声明与定义，无本地条件支。

- [x] F102:147–160 `CMapContext::CMapContext(ExtRegState *pRegState, CMapContext *pNextInStack, COperator *pOpShuffleHolder, bool fLoop)`：保存三个指针和布尔值，所有历史槽初始为 `rh_unused`。构造不解引用这些指针，也不接管所指对象。
- [x] F102:262–268 `void CMapContext::ConsiderUsed(CRegID regID)`：对有效槽，只有 `rh_unused` 才转为 `rh_used`。
- [x] F102:270–276 `void CMapContext::ConsiderChanged(CRegID regID)`：同样只改未记槽，置为 `rh_scratched`。两个入口因此保留首次分类，不统计次数。
- [x] F102:162–191 `void CMapContext::TraceOperator(COperator const *pOp)`：先按链顺序记录每项已定义源、目的，再记录三个已定义操作数和结果；源及操作数标使用，目的及结果标改写。要求有效操作记录及链，无链完整性检查；不执行记录。
- [x] F102:193–205 `CMapContext *CMapContext::MergeLoop()`：有父时只填父的未记槽，值取当前对应槽；无父不写。返回父指针，可空。
- [x] F102:207–227 `CMapContext *CMapContext::MergeBranch()`：有父时只传播 `rh_used`，或快照槽 ID 为零的 `rh_scratched`，且只写父的未记槽。仅在相应条件取快照槽，要求其有效。与循环版不同，不传播其余改写标记；无父不写并返回空。
- [x] F102:229–233 `RegHistory CMapContext::GetRegHistory(CRegID regID) const`：对有效槽返回所记录的枚举，不改状态，断言不是发布态校验。

本职责 +7，C-Mapper 累计 17（F102 11、F103 6）。同类 F102:235–259 `GetEvictionLocation` 另有支撑位置选择与状态回写，不属本历史职责，未结转。整组分母、有效配置、ABI、寿命、真实消费者及 C4 未证；正式门未勾。
