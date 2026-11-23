# M01 阶段一文件队列与第二阶段前置门

当前有限文档任务从[唯一动态索引](../../reviews/m01-av/index.md)和[阶段二覆盖对账计划](stage2-reconciliation.md)恢复；[第二阶段复选框](../../checklists/m01-av/index.md)及[全局门](../../checklists/index.md)仍管正式验收。本页保留原组归属/依赖；[R04/C01–C07 有限批级汇总](../../reviews/m01-av/stage2-reconciliation-r04.md)已交付并全文回读。后续状态见 [M01 当前续接与卡点](../../reviews/m01-av/index.md#stage2-evidence-blocker)。正式父门不动，四格 NotRun，Stage3GlobalLocked，禁止按模块/批次提前修复。

状态：Stage1PlanReady / FileInventoryComplete / MethodInventoryIncomplete；全模块方法分母Unknown。
文件权威分母：[001](../../inventory/m01-av/files-001.md)44行+[002](../../inventory/m01-av/files-002.md)41行=85。
本队列只规划，不是review记录。物理owner全部M01；每文件唯一组，跨组候选/依赖仅引用。

## 六子域与分页

| 子域 | 精确fileId集合（M01-前缀省略） | 文件数 | 唯一组及计划页 |
|---|---|---|---|
| A 媒体入口/宿主 | F001–002/F006–007/F015–016/F039–044/F072–075/F078–079 | 18 | A01–A10：[queue-a](queue-a.md) |
| B 状态机/代理 | F045–047/F058–059/F067–068/F080–085 | 13 | B01–B08：[queue-b](queue-b.md) |
| C 呈现/时钟 | F010–011/F021–027/F050–051/F056–057 | 13 | C01–C07：[queue-c](queue-c.md) |
| D 线程/事件/通知 | F012–013/F019–020/F037–038/F060–061/F076–077 | 10 | D01–D05：[queue-d](queue-d.md) |
| E surface/采样 | F014/F017–018/F031–032/F034–036/F053–055/F062–063 | 13 | E01–E08：[queue-e](queue-e.md) |
| F 辅助/构建/边界 | F003–005/F008–009/F028–030/F033/F048–049/F052/F064–066/F069–071 | 18 | F01–F13：[queue-f](queue-f.md) |

## 85文件覆盖对账

按物理ID递增复核（每段后的字母为唯一子域）：
F001–002 A；F003–005 F；F006–007 A；F008–009 F；F010–011 C；F012–013 D；F014 E；F015–016 A；F017–018 E；F019–020 D。
F021–027 C；F028–030 F；F031–032 E；F033 F；F034–036 E；F037–038 D；F039–044 A；F045–047 B；F048–049 F。
F050–051 C；F052 F；F053–055 E；F056–057 C；F058–059 B；F060–061 D；F062–063 E；F064–066 F；F067–068 B；F069–071 F。
F072–075 A；F076–077 D；F078–079 A；F080–085 B。
上述连续分段覆盖F001–F085、无缺口无重叠；逐页组键再对账10+8+7+5+8+13=51组，文件18+13+13+10+13+18=85。
文件计划覆盖85/85，仅是规划覆盖，不是方法覆盖率。无新物理范围，无文件遗漏或双归组。

## 第二阶段拆分规则（仅明确分派的小批开放）

十三模块Stage1PlanReady且M13全根对账后才可开启；不是要求十三模块先完成全部方法枚举。
建议M01串行顺序：F01–F08构建/边界定位→A01–A10→D01–D05→B01–B08→E01–E08→C01–C07→F09–F13。
跨域前置证据先定位，不借此提前行为审查其他组；每组内部顺序见分页。
每行通常1对h/cpp，inl单列；极大文件先按类拆，类仍大则拆1–5方法，复杂方法独占。
文件组是可分派入口，不是授权整文件所有方法一批审完；不得生成85个空review页。
每个正式小批审查前，先补该批完整原方法签名/定义/分支清单与候选映射；头/实现/inline交叉引用去重。
扫描该组所有实体类别并登记未展开范围，确保后续队列不漏尾部、嵌套类、自由函数、宏/模板/条件分支。
细分批ID在实际建立清单时分配，不与既有B001–B023冲突；未展开方法明确Pending，不填0。
仅详细清单真的完成才撤销MethodInventoryIncomplete；阶段一Ready不升级Reviewed/Equivalent/Passed。

## 已知清单与未知

CompositionNotifier为8个已知定义，eventproxy为18个已知实体；合计26，仅初步known list，不是全模块方法分母。
[批001](batches-001.md)B001–B008、[批002](batches-002.md)B009–B023保留；D01/D02只引用，不重复建方法键。
既有26方法映射CandidateMapped14 / NeedsEvidence3 / Unmapped9 / NotImplemented0；其余文件级入口统一NeedsEvidence，不冒充方法映射。
WPP/SDK/宏生成、模板/inline、条件编译与候选新增完整清单Unknown；后续追实际owner与配置。
NeedsEvidence影响：未能证明候选合同切片；下一动作：该小批正式审查前补原签名/候选调用链与配置证据。
分类H10/Build3/Data1/NeedsEvidence71，不排除未知或数据项；详见文件页。

## 历史 B006 交接（不再调度）

已同步B001/M001：SourceLocated / CandidateMapped / Reviewed / NoneRecorded；B002/M002：SourceLocated / Unmapped / Reviewed / Issue；B003/M003：SourceLocated / CandidateMapped / Reviewed / Issue。两条Issue方法行关联同一I001（NeedsEvidence 1、Confirmed=0），不重复计问题；析构Unmapped不等于NotImplemented。见[review索引](../../reviews/m01-av/index.md)。另已交付[B004](../../reviews/m01-av/M01-B004.md)及[B005](../../reviews/m01-av/M01-B005.md)，均CandidateMapped / Reviewed / Issue I001 NeedsEvidence，M004/M005已勾。已审5/CompositionNotifier既有8，其他3 NotReviewed；全M01方法分母Unknown / MethodInventoryIncomplete。下一唯一批为M01-B006 / M01-F012-M006 NotifyComposition复杂单方法，待串行另行分派；其他GateClosed计划不自动开放。十三模块Stage1PlansReady及[全根对账](../../inventory/root-reconciliation.md)为已满足的阶段一前置。
旧M01-P02及M01-P02-R1不再作为阶段一阻塞续接；未展开内容转入本页第二阶段队列。
仅明确分派的小批允许静态审查；禁止修复、执行、子委派、源码/expected变更及artifacts整理；x86/x64=NotRun。
