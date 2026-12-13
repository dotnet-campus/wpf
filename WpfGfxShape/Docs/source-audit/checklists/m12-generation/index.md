# M12 generation 第二阶段复选框入口

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m12-generation/index.md) · [原queue](../../plans/m12-generation/queue-001.md) · [映射](../../plans/m12-generation/mapping.md)

C12仅创建清单：122物理文件/122独立单文件组；每个M12-S2-Gnnn唯一对应原Gnnn及M12-Fnnn（inventory原列Fnnn，owner=M12）。八行queue是子域分区，不是八个组；122个独立父框及366个缩进子门全部未勾，PendingExpansion / NotReviewed。方法Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun，Stage3=GlobalLocked。不审方法、不执行生成器或脚本、不改生成源码、不预造方法页或空review。

## 子域审查父项（不是创建交付框）

- [ ] Q01 配置/响应清单：7组/7文件；G065–G067、G090–G091、G100–G101。
- [ ] Q02 输入/说明：12组/12文件；G071、G080–G087、G089、G098、G118。
- [ ] Q03 工具/脚本：21组/21文件；G072–G079、G088、G092–G097、G099、G102–G106。
- [ ] Q04 入口/命令行：5组/5文件；G063–G064、G068–G070。
- [ ] Q05 模型：14组/14文件；G041–G054。
- [ ] Q06 输出运行库：17组/17文件；G032–G040、G055–G062。
- [ ] Q07 生成器：31组/31文件；G001–G031。
- [ ] Q08 ABI/协议输出：15组/15文件；G107–G117、G119–G122。

以上每项回连[原queue](../../plans/m12-generation/queue-001.md)，每组正文标明真实Q归属。G054生成模型只在Q05，G118说明只在Q02；不把Q08误计为16个输出。

## 完整分页导航

| 页 | 独立组 / 同号fileId | 组/文件 | inventory |
|---|---|---|---|
| [001](checklist-001.md) | G001–G021 / F001–F021 | 21/21 | [001](../../inventory/m12-generation/files-001.md) |
| [002](checklist-002.md) | G022–G042 / F022–F042 | 21/21 | [001](../../inventory/m12-generation/files-001.md)、[002](../../inventory/m12-generation/files-002.md) |
| [003](checklist-003.md) | G043–G062 / F043–F062 | 20/20 | [002](../../inventory/m12-generation/files-002.md) |
| [004](checklist-004.md) | G063–G082 / F063–F082 | 20/20 | [002](../../inventory/m12-generation/files-002.md) |
| [005](checklist-005.md) | G083–G102 / F083–F102 | 20/20 | [002](../../inventory/m12-generation/files-002.md)、[003](../../inventory/m12-generation/files-003.md) |
| [006](checklist-006.md) | G103–G122 / F103–F122 | 20/20 | [003](../../inventory/m12-generation/files-003.md) |

21+21+20+20+20+20=122；inventory为40+50+32=122；物理域codegen90+tools16+Generated11+processed5=122。Generated16=F054及F107–F117/F119–F122；Tool49、Build7、Data12、NeedsEvidence38互斥共122。M10转入的16个物理文件F107–F122含说明F118，只在M12计数。

## 三个子门的完整约定

每组三个缩进子框均为未来交付门，本轮全部未完成：
1. 完整方法/支持盘点并拆有限批：核该组全部物理内容，记类型、完整签名、定义行、条件分支及原methodId；自由函数、构析、运算符、嵌套/匿名体、模板、可执行内联和宏均不漏。声明/定义/包含者交叉去重，CandidateOnly单列。
2. 逐签名只读审查及生成/工具/支持/映射处置：先为所有纳入方法建立独立签名框，再每批1–5方法，复杂方法独占，不整类打钩。核正常/边界/失败、错误/ABI、所有权、锁/回调/寿命及候选链。每个物理文件均核可执行内容；无方法须有读取位置、零方法证据、配置/数据/生成合同、producer/consumer、适用分支及处置。生成标记、工具或文档分类不自动置零，不豁免属性访问器/内联适用性。二进制或不可解析内容保持NeedsEvidence。schema→generator→output→consumer的ID/版本/布局、路径/编码/覆盖/释放及processed来源均按证据处置；不得运行生成器、脚本或测试。Unmapped/疑似NotImplemented须记录实际搜索范围、原/候选调用边、反证边界及下一动作，不以无同名判缺实现，不以无映射跳审。
3. 方法、review、问题/待证、组与模块父门及唯一续接同步并实际回读；只有实际交付的有限方法按证据勾选，支持合同未处置不勾组。

## 映射边界与待证

沿用原mapping C1–C7的文件/类型级线索，不升级为方法映射或合同等价。C1命令结构、C2命令/资源ID、C3版本/ProtocolFingerprint适用性、C4渲染/WIC类型、C5协议消费者、C6 processed来源、C7生成器/CSP/模型/运行库对等工具均NeedsEvidence。实际候选只读范围与受限命中边界以原mapping为准，本轮不补搜源码。未知生成/第三方/手写身份不由目录名推断，不判NotImplemented。

## 模块验收门（全部未完成）

- [ ] 全122组实际展开，每个物理文件有方法或支持处置路径，未展开为零。
- [ ] 全部纳入方法逐签名Reviewed且有review；条件分支、共享定义及CandidateOnly完成去重。
- [ ] 全部生成/工具/构建/输入/说明/测试支持项有证据与处置，不可核内容逐项验收决定，不机械填零。
- [ ] 映射缺口/疑似缺实现完成静态排查，问题与待证有唯一owner、影响、证据及下一动作。
- [ ] NeedsEvidence逐项按rules验收，仅登记不算补证；未决验收待证保持未勾。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向对账，父项按子项重算并实际回读。

## 当前续接

**修订收口：** [原列 C1–C7 生成链待证](revised-stage3-handoff.md)已落盘并全文回读，结转为阶段三待授权取证；无其他可识别的修订余批指针。下方是历史创建与审查指针，非修订调度。

本模块仅C12创建；已按实际plans/inventory逐组核对并补写六页转录记录，分页为21/21/20/20/20/20组，每组同号fileId、真实Q归属、queue链接及三个缩进未勾子门齐全。全部新改页实际回读后才勾总C12；唯一清单创建后继C13 / m13-support，待另派。旧plans中的下一阶段一M13为历史，不是当前审查授权。C14全局双向核对尚未执行。
唯一另派审查续接仍为M01-B004 / M01-F012-M004 RegisterResource；本轮不执行。全部模块达第二阶段全局门前Stage3=GlobalLocked，之后仍须第三阶段独立授权。
