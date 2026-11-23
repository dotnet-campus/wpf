# M02-S2-Q14 局部静态对账

唯一 owner M02/C/Q14。范围为 [原队列 Q14](../../plans/m02-composition/queue-001.md#L25)、[物理清单 F025/F026](../../inventory/m02-composition/files-001.md#L37)、[定义边界索引](q14-definition-index.md) 及 [方法/待证总页](../../checklists/m02-composition/methods-q14.md)。

| 签名页 | 已登记键与批次 | 静态 Reviewed |
| --- | --- | ---: |
| [生命周期](../../checklists/m02-composition/methods-q14-lifecycle.md) | B01–B14 对应 F025:M001–M014（调度顺序不等于编号顺序）；B15–B24 对应 F026:M001–M014 | 28/28 |
| [绘制](../../checklists/m02-composition/methods-q14-drawing.md) | B25–B72 对应 F025:M015–M062 | 48/48 |
| [遍历与退出](../../checklists/m02-composition/methods-q14-render.md) | B73–B97 对应 F025:M063–M087 | 25/25 |

已登记范围合计 101/101、未勾方法零。F025 为 86 个类外成员加自由函数 `GetPenAndItsBrush`；F026 为 8 个类内体加 6 个分配宏实例。声明、默认参数和已有方法内条件分支不另计；宏按签名计，不复制其他类实例。独立签名行均带 review 链接；共享报告不共享方法键。最后五份报告为 [B93](M02-F025-M083.md)、[B94](M02-F025-M084.md)、[B95](M02-F025-M085.md)、[B96](M02-F025-M086.md)、[B97](M02-F025-M087.md)。局部对账不重新认定枚举穷尽，也不把文本条件分支当实际配置/ABI 证明。

M02 已登记方法 354/354，仍仅展开 12/51 组；模块完整分母 Unknown。Q14 支持和映射验收、实际条件配置及待证关闭均不在本次局部对账内；Q14 正式组门和模块门未勾，四格 NotRun，Stage3GlobalLocked。唯一续接 [Q15 / F027](../../checklists/m02-composition/checklist-001.md#q15-expansion-next)，已存在组，仅登记 PendingExpansion，不启动审查。
