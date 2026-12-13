# M06 C-Program F110：按位中间记录化简

<a id="c-program-andnot"></a>

[原组](checklist-003.md#c-program-contract) · [工作队列](c-program-reduction-worklist-review.md#c-program-reduction-worklist)。F110:1213–1284 `__checkReturn HRESULT CProgram::OptimizeAndNot(COperator* pOperator)`，F111 声明不重计，无定义内预处理条件。只审中间记录，未扩审后端。

- 入口断言限制为两种取反记录。先检查所有消费者均为支持的两类与操作，且两输入不相等；有任一不符合则不改状态而返回。空消费者链没有独立拒绝分支。
- 先将提供者改为赋值并重新入队，再遍历消费者。在被取反结果位于第二操作数时，按直接引用断言和操作数变化把它移到第一项；整数与和向量浮点位与分别改为各自的组合记录。消费者链仅用于遍历，未见新增/删除依赖边或直接将消费者逐个入队。
- 唯一显式失败委托在更改提供者以后、改写消费者以前；未见恢复提供者类别。断言、链完整和操作数前置均不当作运行验收。

Reviewed +1，累计 73（F110 27、F111 46）。F110 余 `Compile`、三个指针/索引化简、`Assemble`，F111 余三个输出辅助；不将余项预勾。实际配置、图合同和 C4 正式待证保持。
