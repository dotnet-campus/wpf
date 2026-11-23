# 审查流程与状态规则

当前执行入口为[第二阶段复选框总表](../checklists/index.md)与[详细规则](../checklists/rules.md)，覆盖与待建状态以其如实记录为准。每组先展开完整签名checkbox，再领取最多1–5未勾方法，复杂方法独占；不允许用整类一项代表全部方法。PendingExpansion不得勾，支持/生成/零方法项必须取证处置。
每小批结束立即实际更新method checkbox、文档证据和父完成条件并回读；父项仅全部子条件完成才勾。Reviewed可与问题NeedsEvidence并存，但模块验收待证另设未勾门；Checked不是Equivalent。第二阶段不要求修复或运行，NotRun不伪通过。
**第三阶段全局锁：全部13模块第二阶段全局完成门满足前，任何模块/组/批次不得提前修复。** 全局门包含全部组展开/纳入方法已审/支持项处置/候选缺口逐项记录/问题待证完整及验收处置/覆盖双向对账/无未分派审查路径，详见总表。旧计划“第三阶段另派”不得解释为可模块提前修复。

## 三阶段门

1. 模块探索：完整物理文件归属、子域、文件级候选入口及可分派文件/类级小批队列，附拆分顺序、风险与前置；只读必要源码、写文档，不要求本阶段完整全方法枚举。
2. 小批排查：所有模块阶段一计划完成且M13全根对账后，先展开目标组完整详细方法签名复选框，再只领取有限未勾方法。每批最多1–5方法；复杂方法单独，大类拆批，不能以1类绕过方法上限。文件组不是整文件无限审查授权。
3. 问题修复：只从独立问题单另行分派，不在探索或排查任务顺手改源码。

模块探索也须有限交付；一个模块过大时分多次清单/映射页，保持同一归属，结束前写唯一续接批次。
本轮禁止生产/测试源码修改、终端、脚本、构建、测试、发布、运行、其他子智能体、artifacts整理。
后续执行权限按明确分派，不从本模板推导运行授权。

## 记录最小内容

每份记录包括范围、已读文件/行或签名、事实与证据、推断及置信度、未决/风险、影响、后续证据和未运行项。
原版原生与候选托管架构不同，按可观察合同、状态转换、所有权与失败路径比较，不机械逐行判等。
仍保持章程的逐文件可追溯要求；架构差异须记录，不据此批准重构或放宽语义。
检查正常/边界/失败、HRESULT/异常、ABI/布局、引用/释放、锁/线程/callback、取消与设备寿命。
无对应原方法的候选新增方法单列 CandidateOnly，不挤入原方法分母，也不自动认定为缺陷。

## 每方法正交状态（禁止合成一个“完成”字段）

| 字段 | 允许值 | 含义 |
|---|---|---|
| source | NotLocated / SourceLocated | 路径、类型、完整签名、实现位置可追溯 |
| mapping | Unmapped / CandidateMapped / NotImplemented / NeedsEvidence | 未映射/已定位候选/证实缺实现/证据不足 |
| review | NotReviewed / Reviewed / NeedsEvidence | 是否完成本批静态核读 |
| finding | NoneRecorded / Issue / NeedsEvidence | 无已记录问题不等于无缺陷；Issue必须链接问题单 |
| execution-x86 | NotRun / Blocked / Failed / PassedLimited | 只属当前冻结树与明确合同 |
| execution-x64 | NotRun / Blocked / Failed / PassedLimited | 与x86独立，不从另一架构继承 |

模板尚未实例化不是 SourceLocated。目录存在也不等于所有方法已定位。
NotImplemented必须有实际候选搜索/调用链证据，不得由 Unmapped 推定。
CandidateMapped只证明找到了实现位置，不证明合同等价；Reviewed只证明静态审查范围已完成。
NeedsEvidence必须写缺什么、影响什么、下一动作；Issue与Reviewed可以同时成立。
Equivalent / Passed不是静态审查状态；不得以历史绿认证本路线新源码。

## 可计算覆盖

文件键=原始根下规范化相对物理路径（保留实际大小写）；每文件唯一 ownerModule。
方法键=文件键+限定类型+完整签名+条件编译分支标识；声明/定义交叉引用不重复计数。
自由函数、构造/析构、运算符、模板及可执行内联均纳入；纯声明/宏的处理须有清单分类和理由。
每方法清单行写唯一 methodId、source、mapping、review、finding、两架构执行及批次路径。
原文件分母=去重后的全部物理文件行；纳入/生成/第三方/构建/数据分类分别计数，不隐去排除项。
方法分母=所有纳入文件中去重的原始可执行方法行，按条件编译变体另记录适用架构。
静态已审分子=review为Reviewed的唯一方法键；映射数、问题数、未实现数分别统计，不能相加冒充覆盖。
文件与方法完整性分别记录：完整文件队列、候选入口及风险/前置齐备可Stage1PlanReady；详细方法未齐仍MethodInventoryIncomplete / InventoryIncomplete，方法分母Unknown，不阻塞其他模块阶段一。只可报告文件规划覆盖，禁止冒充方法覆盖率或“全部已审”。
新增文件、基准变化、重签名或新架构分支必须重开受影响清单，不继承旧结论。

## 后续运行严格合同（本轮不执行）

同架构 original → repeat → candidate 各业务独立进程、唯一gfx；父/observer零gfx。
三角色冻结相同 harness/runtime/input/config/方法顺序；role仅DLL身份与证据目录不同。
禁止同进程双加载、fallback、生产原版委托、候选专属补偿、容差或放宽expected。
原版已安装官方完整runtime的版本/架构须冻结并记录；不把源码树自动绑定为该官方二进制revision。
x86与x64分别验证；ARM64按现行DEC-0005为范围NA，非Passed。
托管测试不得替代Native；未跑为NotRun，环境缺件为Blocked并保留原因，不以无设备preflight认证DSP。
后续沙箱仅定向 `outputRelativePath=Results` 或 `TestResults`，禁止全任务目录回拉。
证据记录当前源码/候选身份、冻结合同、进程退出/回收/排空与实际结果；无证据不升级状态。
