# 修订范围阶段二收口 · 统一阶段三移交（待授权）

**修订范围阶段二探索完成。** 按[修订方案完成门](plans/m01-av/stage2-reconciliation.md#stage2-handoff-and-stop)和本轮授权，有限集合为当前已确认交接中的 M10 I03、I14-NE04／NE05，以及 M11–M13 原索引点名的待证职责。表中 19 条职责/验证项、四类模块移交，未移交差集为 **0**。这不是方法计数、全量覆盖或替换验收。

## 逐项对照

| 原交接／原索引键 | 已结转的阶段三任务 |
|---|---|
| M10 I03 · [生效生成与发布原账](checklists/m10-abi/module-support-effective-input-gate.md) | [I03](checklists/m10-abi/i03-revised-stage3-handoff.md)：有效导入、生成、Copy、实际消费与增量恢复。 |
| M10 I14-NE04 · [I14 正式待证](checklists/m10-abi/i14-p03-interface-consumption.md#i14-p03-disposition) | [NE04](checklists/m10-abi/i14-ne04-ne05-revised-stage3-handoff.md#ne04--有效-abi-和生产绑定)：有效 ABI、槽/IID/布局及生产绑定。 |
| M10 I14-NE05 · [I14 正式待证](checklists/m10-abi/i14-p03-interface-consumption.md#i14-p03-disposition) | [NE05](checklists/m10-abi/i14-ne04-ne05-revised-stage3-handoff.md#ne05--生产运行行为和静态差异)：生产运行及已知静态差异的对照。 |
| M11 C1 · G055–G062 | [M11 C1–C4](checklists/m11-foundation/revised-stage3-handoff.md)：缓冲读写边界与失败状态。 |
| M11 C2 · G015–G016 | 同上：D3D 装载、失败和释放。 |
| M11 C3 · G021–G022 | 同上：显示集快照、拓扑/DPI 和失效。 |
| M11 C4 · G096–G097 | 同上：Tier、开关和可观察能力。 |
| M11 NE0 · F114/F116 `DelayCall`／`ModuleHandle` | [NE0 具名验证](checklists/m11-foundation/revised-stage3-handoff.md#ne0通用占位与原账具名验证)：动态装载、解析失败、调用约定及所有权。 |
| M11 NE0 · F132 `GammaLUTs.inc` | 同上：表来源、有效消费及色值合同。 |
| M12 C1 · F008/F107–F108 | [M12 C1–C7](checklists/m12-generation/revised-stage3-handoff.md)：命令、结构布局和长度/错误边界。 |
| M12 C2 · F009/F028/F109–F110/F115–F116 | 同上：命令/资源 ID、分派和句柄寿命。 |
| M12 C3 · F025/F084–F085 | 同上：版本输入、指纹条件与实际版本检查。 |
| M12 C4 · F022/F031/F114/F117 | 同上：Render/WIC 有效类型与布局。 |
| M12 C5 · F026/F113/F001–F031 | 同上：实际生成输出和资源/渲染数据消费者。 |
| M12 C6 · F119–F122 | 同上：processed 来源/有效消费，复用 I03 收据。 |
| M12 C7 · F063–F064/F091–F106/F032–F062 | 同上：MCG/CSP 工具、模型与运行库的可再生交付。 |
| M13 G021 | [M13 三类具名支持事项](checklists/m13-support/revised-stage3-handoff.md)：`cmdstruct.h`、实际生成和符号/扩展消费。 |
| M13 G023/G030/G031/G039 | 同上：未列 Compile 的实际配置适用性。 |
| M13 G013 | 同上：`minnt.h` 的来源、第三方身份与有效 include。 |

## 反查与排除

- **M10**：[历史 A02 交接](../history/handoffs/stage2-m10-a02-handoff.md)指向的[既有有限交付](checklists/m10-abi/index.md#a02-finite-reconciliation)不复领；[现存原动态账](reviews/m01-av/index.md#m10-module-static-verification-next)中 I03、I14-NE04／NE05 才是本次移交。I14b 已交付的槽 7/8/10 静态回配仅作证据，A16 槽 9/4 不重开。
- **M11**：原[索引具名样本](checklists/m11-foundation/index.md#候选与待证边界)及[映射中 NE0 证据表](plans/m11-foundation/mapping.md#证据需求细化适用于ne0及样本关联)反查到表中六条。NE0 其余域级未映射占位保留原状态，不构成新领取；C12 创建和 M01-B004 是历史指针。
- **M12**：原[索引 C1–C7](checklists/m12-generation/index.md#映射边界与待证)与[映射原账](plans/m12-generation/mapping.md)逐条覆盖；C13 创建和 M01-B004 不纳入。
- **M13**：原[索引点名待证](checklists/m13-support/index.md#子域与分页)只纳入 G021、G023/G030/G031/G039、G013；原 C14 创建/核对指针排除。未勾的模块/子域父门不产生匿名余批，亦不因本表而关闭。

## 状态与使用方式

从本表进入各原归口的实施入口和验证判据。将来获单独授权后，证实差异才修复并按同条件复验；证明一致或不适用，仅按证据处置对应项；证据不足继续 `NeedsEvidence`。最终执行仍遵循[严格对照合同](../current/current-comparison-contract.md)和[验收矩阵](../current/current-validation-matrix.md)。

历史覆盖及正式父门未改，四格 `NotRun`、`Stage3=GlobalLocked` 保持；收口不自动解锁或授权实施，不宣称最终替换通过。[动态结转](reviews/m01-av/index.md#stage2-revised-handoff-current)是唯一状态入口。
