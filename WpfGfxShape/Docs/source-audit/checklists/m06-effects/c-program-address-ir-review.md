# M06 C-Program F110：地址表达式中间记录化简

<a id="c-program-address-ir"></a>

[原组](checklist-003.md#c-program-contract) · [唯一提供者和复查](c-program-reduction-worklist-review.md#c-program-reduction-worklist) · [区间查询](c-program-interval-review.md#c-program-interval)。三个定义均无本地预处理条件；F111 声明不重计。只核中间记录、依赖和失败合同，不审发射或机器码。

| F110 | CProgram 签名 | 静态合同 |
|---|---|---|
| 920–1036 | `__checkReturn HRESULT OptimizePtrCompute(COperator* pOperator)` | 无适合的基值提供者或只有索引的形式不改写。常量提供者路径合入位移：有额外索引时保留索引，无时改为常量赋值；移除原依赖，提供者不再被消费才置空，随后请求复查。嵌套计算路径要求原提供者单消费者、无额外索引且目的在区间内未被消费；更新提供者、重定向结果、接消费者的边后置空当前记录。注释中位宽限制不是本方法显式运行检查。 |
| 1051–1136 | `__checkReturn HRESULT OptimizeIndicesUsage(COperator* pOperator)` | 从纯基值引用以及适用的单元、二元或内存目标类别选取相应操作数槽；仅当有唯一地址计算提供者、单消费且基值/可选索引在区间内不变时合并表达式。按槽位写回操作数、引用类别与累计位移；先接替代边，再移除旧边并置空原提供者。 |
| 1149–1211 | `__checkReturn HRESULT OptimizePointersArithmetic(COperator* pOperator)` | 重复查看索引的唯一提供者；仅匹配单消费的固定移位记录且其输入在区间内不变，且合并后的类别仍在本地上限内。更新引用类别和索引来源，接新边、去旧边、置空已吸收提供者，再看下一层。未匹配直接返回，不声称所有形式都能化简或图必终止。 |

**失败与所有权。** 三项均按现有图借用记录，并将图边修改委托原定义组。阶段可能在改写记录、位移或已有部分替代边之后失败，经现有状态返回，不见统一回滚；无命中不是错误。真实索引、图顺序及溢出行为不据此验收。

**本地 +3，累计 77（F110 31、F111 46）。** 剩余静态定义为 F110 `Assemble` 和 F111 `AllocateSpace`、`CopyData`、`GetAddressDelta`，属后端输出边界，未预勾。实际配置、图绑定、失败恢复、输出与 C4 的正式证据仍待，四格 NotRun，Stage3GlobalLocked。
