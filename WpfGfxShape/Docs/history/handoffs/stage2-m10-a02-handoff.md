# 阶段二交接快照：M10 A02 待启动

本页是历史交接快照，不是第二个动态调度源，也不构成领取或启动授权。下轮从[当前恢复入口](../../current/current-recovery.md)进入，以[唯一动态索引](../../source-audit/reviews/m01-av/index.md#stage2-evidence-blocker)为准；如有变化，以动态索引及原账为准。

## 目标与边界

产品目标是用 WpfGfxShape 完整替换 wpfgfx，而非仅覆盖若干路径；生产不得回退或委托原版，验收遵循[迁移章程](../../specifications/00-migration-charter.md)与[严格双进程合同](../../current/current-comparison-contract.md)。阶段二只做静态审查和覆盖对账，不修复、不运行。正式验收仍待证；有效配置、ABI、候选差异及生产绑定缺证留原归属，仅记录，不当作通过或缺失实现，也不阻塞独立工作。阶段二未完成，完整方法分母仍未知（`MethodInventoryIncomplete`），正式父门不动；x86 Managed、x64 Managed、x86 Native、x64 Native 四格均 `NotRun`，阶段三全局锁定（`Stage3=GlobalLocked`）。

## 唯一续接与原账

- **[M10／A／A02 基础画刷整组](../../source-audit/reviews/m01-av/index.md#m10-a02-basebrushes-next)** 是唯一下一项，仅登记、未启动：`A02a api_basebrushes.cpp`、`A02b api_basebrushes.h`。[原组](../../source-audit/checklists/m10-abi/checklist-001.md#a02-task)仍 `NotReviewed / PendingExpansion`。本轮未领取、未预审、未读取源码。
- **[M10 A01 有限账](../../source-audit/checklists/m10-abi/index.md#a01-local)**：局部 **12 已定位／12 有限静态 Reviewed**，不代表 A01 或 M10 正式完成；A01-NE01 留原组，不拆派。
- **[M09 有限文档对账](../../source-audit/checklists/m09-targets/module-reconciliation.md)**：**21 组／33 文件**只对齐物理归属和有限交付入口，不是正式覆盖。当前 **221 已定位／220 有限静态 Reviewed**；`CAdjustObject` 八条早已勾选，旧账少记一条，`220／219 → 221／220` 是账面修正，不是新增审查。`M03a:387` 已计定位、仍未审未勾，待证留原组。
- **未审遗留保留**：[M06 effects 原账](../../source-audit/checklists/m06-effects/index.md)、[M07 text 原账](../../source-audit/checklists/m07-text/index.md)、[M08 device 原账](../../source-audit/checklists/m08-device/index.md)。以各原账区分有限交付、未审及待证，不搬用旧数字，不因转到 A02 而关闭。

## 用户偏好

监督者只读文档，不写代码、不探索源码；按授权逐个串行委派，前一位交付后才派下一位，不并行、不再委派。每位执行者负担有界，不必每个入口派一人；普通类按整类合批、共享证据，复杂类按可独立审查的行为拆分。先落盘并全文回读证据，再一次结转到原账并回读；已有证据只回链，不重复重审或计数。
