# M06 C-Program：普通赋值记录化简

<a id="c-program-assignment"></a>

[原组](checklist-003.md#c-program-contract) · [区间与提供者前置](c-program-interval-review.md#c-program-interval) · [工作队列](c-program-reduction-worklist-review.md#c-program-reduction-worklist)。两项 F110 本地定义无预处理条件；F111 声明不重复计数。只审中间记录及依赖维护，不追后端。

- **F110:618–656** `__checkReturn HRESULT CProgram::RemoveAssignUp(COperator* pAssigner)`：只处理直接引用，要求源满足简单变量查询，且提供者到赋值之间没有目的值的消费记录。通过后把提供者结果改指原目的值、将提供者和受影响消费者入队，补消费者到该提供者的依赖，最后将赋值置为空操作。队列或建边中途失败会返回状态，早先已发生的重定向等未见回滚。
- **F110:679–743** `__checkReturn HRESULT CProgram::RemoveAssignDown(COperator* pAssigner)`：同样拒绝非直接引用。唯一目的提供者且源是简单变量时不遍历逐个区间；否则每个消费者都需通过源值未变查询。处理时先重新排队，将消费者中匹配目的值的操作数改为原源值，移除旧消费边，对原提供者重新排队并接边，全部处理后置赋值为空操作。失败可发生在局部图和操作数已改后，无统一回滚。

依赖修改实体仍归 C-DependencyGraph；本页不重计或外推图不变量。**本地 +2，累计 70（F110 24，F111 46）**。从[区间页余差](c-program-interval-review.md#c-program-interval)扣除 F110:619、680 这两处；其余化简、常量阶段和输出边界不据此勾选。有效图、失败恢复、配置及 C4 仍待证；四格 NotRun，Stage3GlobalLocked。
