# M02 core/uce 第一阶段计划

## 状态与范围

- Stage1PlanReady；FileInventoryComplete：91物理文件，51唯一文件组，6子域。
- MethodInventoryIncomplete / InventoryIncomplete；类型分母Unknown，方法分母Unknown；未建立详细方法页。
- 全部review=NotReviewed，mapping=NeedsEvidence，finding=NoneRecorded（非无缺陷），x86=NotRun、x64=NotRun。
- 第二阶段GateClosed；本计划不批准整文件语义审查、源码修复或运行。
- 唯一原始范围：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/**`；owner=M02，见[归属规则](../../inventory/ownership.md)。
- 原始/候选revision、内容hash仍Unknown；不把本地源码绑定官方二进制revision，见[源基准](../../source-baseline.md)。

## 清单与完整性

- [文件001](../../inventory/m02-composition/files-001.md)：45行；[文件002](../../inventory/m02-composition/files-002.md)：46行。
- 递归300与非递归200限额完整列举一致，无子目录、无截断；91唯一fileId/物理路径。
- NE=86、Generated=3、Build=1、Data=1。NE保留内容/来源核验，不以文件名认定第三方或方法数为零。
- 所有项纳入文件分母；生成输出保留协议与定义追踪，B/D单列配置合同；没有静默排除。
- [队列001](queue-001.md)Q01–Q25覆盖45文件；[队列002](queue-002.md)Q26–Q51覆盖46文件。
- 文件规划覆盖91/91，只是文件规划，不能报告方法覆盖率。

## 六子域与有限排程

| 子域 | 互斥组 | 组数 | 文件数 |
|---|---|---|---|
| A 通道/连接/句柄/API | Q02–Q04、Q06、Q09–Q10、Q21–Q23、Q38、Q42–Q43 | 12 | 23 |
| B 合成/分区/调度 | Q08、Q11、Q26–Q28、Q39、Q41 | 7 | 14 |
| C 绘制/遍历/边界/3D | Q01、Q05、Q12、Q14、Q20、Q25、Q30–Q31、Q33–Q34、Q51 | 11 | 20 |
| D 目标/DPI/API | Q13、Q17、Q24、Q32、Q35–Q36、Q50 | 7 | 12 |
| E 资源桥/缓存/生成 | Q15–Q16、Q19、Q37、Q47–Q49 | 7 | 13 |
| F 全局/配置/构建/数据支持 | Q07、Q18、Q29、Q40、Q44–Q46 | 7 | 9 |
| 合计 | Q01–Q51，各组唯一 | 51 | 91 |

编号是稳定标识，不强制数值顺序。建议先支持/布局与句柄，再连接/批传输，再分区/调度，再生成派发/资源，再绘制/目标/缓存。
每组第二阶段先完整枚举文件内自由函数、构造/析构、模板、宏生成和可执行内联，声明/定义交叉引用去重。
大类不能整类无限审；从详细清单再分1类或1–5方法，复杂方法单独。正式小批记录/方法ID现在不预造。

## 候选、风险与证据

- [mapping.md](mapping.md)：实际候选文件入口、搜索/读取边界及缺证据动作；映射仅文件级，所有组NeedsEvidence。
- [dependencies.md](dependencies.md)：模块依赖、六类风险、下一阶段证据；不审外模块方法，不重复计原分母。
- 原始合成头只读1–50；生成项读文件头/入口；候选仅定位与短段读取，未作方法语义审查。
- 所有候选入口存在证据不等于方法SourceLocated/CandidateMapped，更不等于等价或缺实现。
- ARM64范围NA非Passed；本轮无构建、测试、终端、脚本、发布、运行、子委派、artifacts操作或源码修改。

## 交付门与续接

全部模块阶段一Ready且M13全根对账后，才可分派第二阶段；每个小批先补详细方法分母。
当前GateClosed，所有方法审查NotReviewed。M02阶段一已Ready，不等待全方法枚举才推进其他模块。
唯一下一阶段一任务：M03 m03-resources，`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/**`。
回读范围：两页files、本index、两页queue、mapping、dependencies、module-index、README；以交付前实际回读为准。
