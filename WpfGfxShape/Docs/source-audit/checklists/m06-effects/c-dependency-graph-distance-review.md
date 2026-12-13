# M06 C-DependencyGraph：消费者距离记录

<a id="c-dependency-graph-distance"></a>

- [x] F094:1487–1591 ↔ F111:334 `UINT32 CProgram::GetDistanceToConsumer(const COperator *pOperator, UINT32 uVarID)`：遍历该变量的提供者与消费者记录，先在当前 span 内找顺序严格靠后的消费者，取最小正差。有此结果即返回，不再比较跨 span 路径。否则把出邻接 span 以到当前末项之后的距离登记进 [`CSpanListD`](c-dependency-graph-worklists-review.md#c-dependency-graph-worklists)。取工作 span 时，若有消费者，比较累计距离与该 span 最早消费者的偏移之和；若无，只有累计到该 span 末端仍小于已知结果时才递交出邻接项。无命中保留 `UINT32(-1)`。

该查询更新工作距离和成员记录，不写图边；集合析构清标记，不恢复距离或后继字段。有效变量、顺序、区间、可终止链及可表示的距离为前置，不据此证明全局最短路、环处理的实际效果或运行结果。新增 +1，F094 累计 17 个物理定义；其余图构建未闭，不改变模块组级差集。
