# M06 C-Program F110：化简查询与工作队列

<a id="c-program-reduction-worklist"></a>

[原组](checklist-003.md#c-program-contract) · [记录收集](c-program-collection-review.md#c-program-collection) · [图支持](checklist-003.md#c-dependency-graph-contract)。只审两个闭合职责：化简调度与前置查询。F111 的对应声明不计第二份，挂钩分配和回收仍归 C-Shuffle。

| F110 | CProgram 签名 | 本地合同 |
|---|---|---|
| 472–519 | `__checkReturn HRESULT Reduce()` | 先扫操作表，跳过带排队标志的记录；随后反复取工作链头、摘除并回收挂钩、清记录标志，再处理该项。错误直接转状态返回，未见统一回滚队列；注释中的比例不是验收数据。 |
| 521–573 | `__checkReturn HRESULT Think(COperator* pOperator)` | 按记录类别委托相应化简；赋值和指针计算各有第二个条件委托，首个成功且记录仍非空操作才进入。x86 条件只增加两类 case，定义不拆键。任一委托失败转本地返回，不把调用等同对受调定义的审核。 |
| 577–593 | `__checkReturn HRESULT Rethink(COperator* pOperator)` | 已标记则不重排；未标记才申请挂钩，成功前插并同步置标志，失败不发布。没有接管操作记录的释放。 |
| 837–859 | `Link* FindUniqueProvider(COperator* pOperator, UINT32 uOperand)` | 顺序按结果编号匹配，第二次命中即返回空；零命中走断言后仍可能返空。唯一时返回已存在链节点的借用，不修改链。 |
| 870–883 | `bool IsUniqueProvider(const COperator* pOperator) const` | 有后继提供者立即否；否则取该结果的来源表头并比较对象身份，不验证全链。 |
| 894–909 | `bool IsSimpleVar(UINT32 uVar) const` | 有多个提供者时否，否则读首消费者的后继判单项；文本两处断言的是提供者，不另行断言消费者指针，保留调用前置而不推断安全性或运行后果。 |

新增本地 Reviewed **6**，累计 **66**（F110 20、F111 46）。阶段主方法、具体变换定义、区间查询和输出责任仍未闭。有效图状态、宏绑定、失败后恢复和 C4 另列待证；不勾正式门，四格 NotRun，Stage3GlobalLocked。
