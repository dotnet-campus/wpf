# M06 C-Program F110：单字载入记录折叠

<a id="c-program-load-fold"></a>

[原组](checklist-003.md#c-program-contract) · [区间前置](c-program-interval-review.md#c-program-interval) · [赋值化简](c-program-assignment-review.md#c-program-assignment) · [工作队列](c-program-reduction-worklist-review.md#c-program-reduction-worklist)。本页只核中间记录和依赖更新，不审任何机器码、后端或运行结果。

**F110:777–823** `__checkReturn HRESULT CProgram::OptimizeLoadDWord(COperator* pAssigner)`；F111 的声明不重计。

- **进入条件。** 架构条件仅改变入口断言接受的记录类别，x86 分支多一类；定义仍为一项。非直接引用、提供者非单字载入、源不满足简单变量，或提供者至赋值间无法确认目的未被消费时，本地不改记录并返回初始成功状态。直接取提供者链头，不把断言或调用前置当有效性已验收。
- **状态提交。** 先把提供者记录类别改为赋值记录的类别，再重定向到原目的并请求复查。遍历原赋值消费者时，先请求复查再加依赖边；与普通向上赋值化简的这两步次序不同。完成全部消费边后才将原赋值置为空操作；图更新实现及队列实体仍归原组。
- **失败边界。** 委托失败进入统一状态返回，先发生的类别改写、重定向或局部边/队列更新不在本方法回滚。只记录合同，不据此推断异常状态可达或优化等价。

本地 Reviewed **+1**，累计 **71**（F110 25、F111 46）；从原定位差集扣除此项。正式宏、图绑定、失败恢复、实际行为与 C4 仍待证，四格 NotRun，Stage3GlobalLocked。
