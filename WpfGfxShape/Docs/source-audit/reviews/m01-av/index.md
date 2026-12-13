# M01 静态review索引

## 当前：R04/C01–C07 有限批级文档汇总已交付

<a id="r04-limited-summary-next"></a>
[R04 有限批级汇总](stage2-reconciliation-r04.md)已落盘并全文回读：**7/7 有限组、13 个互异物理 fileId、254 个既有定义键**（28＋31＋57＋13＋23＋94＋8）。F024 八条配对声明只回连 F025/C07；F023:M077 留 C06，共享宏模板不重计，实例按物理调用点归属。本轮只勾[计划的 R04 有限批级门](../../plans/m01-av/stage2-reconciliation.md#r04-limited-summary)；有限组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 净增均为 0。

M01 仍为 **51/51 有限组（1026 个既有键），组外 0 片/0 键**，Reviewed1026/known1026 不变。完整分母 Unknown / MethodInventoryIncomplete；不证明 85 个物理文件正式覆盖。C01–C07、R04、M01 及全 13 模块正式父门不动；E012/S002 正式支持闭包与 Balance/Rate 不开放。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

<a id="stage2-evidence-blocker"></a>

## 阶段二唯一续接

<a id="stage2-revised-handoff-current"></a>

**修订收口 · M10 I03 已结转：** [生效生成、Copy 与消费](../../checklists/m10-abi/i03-revised-stage3-handoff.md)已落盘并全文回读，从[挂起原账](../../checklists/m10-abi/module-support-effective-input-gate.md)转为阶段三待授权取证；正式待证、四格 `NotRun`、`Stage3=GlobalLocked` 不变。以下旧调度记录不覆盖此修订续接。

**修订收口 · M10 I14-NE04／NE05 已结转：** [有效 ABI、生产绑定及运行行为整责](../../checklists/m10-abi/i14-ne04-ne05-revised-stage3-handoff.md)已落盘并全文回读，沿 [I14 原归口](../../checklists/m10-abi/i14-p03-interface-consumption.md#i14-p03-disposition)转为阶段三待授权实施／验证；正式状态不变。

**修订收口 · M11–M13 已结转原索引具名待证：** [M11 C1–C4](../../checklists/m11-foundation/index.md#当前续接)、[M12 C1–C7](../../checklists/m12-generation/index.md#当前续接)、[M13 生成／Compile 适用性／来源](../../checklists/m13-support/index.md#stage2-revised-local-handoff)均在交付全文回读后各于原模块索引一次结转并回读。

**修订范围阶段二探索完成。** [统一阶段三移交表](../../stage3-revised-handoff.md)已落盘并全文回读：已确认交接与原索引具名余项共 19 条，未移交差集为 0。M11 NE0 通用占位不立批；`DelayCall`／`ModuleHandle` 和 `GammaLUTs.inc` 两项已补为具体验证并在 M11 原账回链。历史已交付批次不复领，不另设匿名批或全量清单前置。历史覆盖及正式验收门不动，四格 `NotRun`，`Stage3=GlobalLocked`；本结转不授权阶段三实施。

**当前已交付：** [13 模块调度核查与 M07／D-perf `CPerfAcc::CDumper` 整类](../../checklists/m07-text/d-perf-dumper-review.md#dispatch-audit)证据先落盘并全文回读，再一次结转原 F011:M003–M006；计数与 P1–P3 见 [M07 权威账](../../checklists/m07-text/index.md#next-d-perf)。仅本地静态交付，不依赖 M10 缺件，不重领 M01／C07 N04 或 M02／Q15。下方旧「唯一续接未登记」为前轮记录，不作当前调度。

**已交付（有限静态）：** [M07／D-perf 外层 `CPerfAcc`](../../checklists/m07-text/d-perf-acc-review.md#d-perf-acc)，F011:M001、M007 先写后全文回读、一次结转；`Update`/`CDumper` 仅回链。

**已交付（有限静态）：** [M07／D-perf `ReadTicksCounter`](../../checklists/m07-text/d-perf-counter-review.md#d-perf-counter)及该组本地定义覆盖；正式验收未闭。

**已交付（有限静态）：** [M07／D-bitmap `CFileReader` 整类](../../checklists/m07-text/d-bitmap-file-reader.md#cfilereader)；读侧已展开，D1–D3 保持待证。

**已交付（有限静态）：** [M07／D-bitmap `CFileWriter` 整类](../../checklists/m07-text/d-bitmap-file-writer.md#cfilewriter)，写入映射底座已展开。

**已交付（有限静态）：** [M07／D-bitmap `CBitmapWriter` 整类](../../checklists/m07-text/d-bitmap-bitmap-writer.md#cbitmapwriter)，四类本体均已展开。

**已交付（有限静态）：** [M07／D-bitmap F004/F005 组对账](../../checklists/m07-text/d-bitmap-group-reconciliation.md#d-bitmap-reconciliation)，显式定义差集为零；支持与候选静态边界已记，D1–D3 尚未验收。

**已交付（有限静态）：** [M07／S-storage F008 计量支持](../../checklists/m07-text/s-storage-meter-support.md#s-storage-meter)，已核标签及计数的生产/消费边，不增加方法键。

**已交付（有限静态）：** [M07／S-storage F008/F009 组对账](../../checklists/m07-text/s-storage-group-reconciliation.md#s-storage-reconciliation)，本地显式定义及支持差集为零，`SecurityCheck` 留 L3，仅声明未计。

**已交付（有限静态）：** [M07／S-base F003 组对账](../../checklists/m07-text/s-base-group-reconciliation.md#s-base-reconciliation)，本地显式定义/支持无未展开差集，B1–B3 待证。

**已交付（有限静态）：** [M07／T-painter F001/F002 组对账](../../checklists/m07-text/t-painter-group-reconciliation.md#t-painter-reconciliation)，两条仅声明和候选差集已界定，T1/T2 待证。

**已交付（有限静态）：** [M07／D-perf 整组支持与候选对账](../../checklists/m07-text/d-perf-group-reconciliation.md#d-perf-reconciliation)，显式定义和本地支持无未展开差集，P1–P3 待证。

**已交付（有限静态）：** [M07／A-build F007 项目选择与消费对账](../../checklists/m07-text/a-build-reference-reconciliation.md#a-build-reconciliation)，声明性范围无未展开差集，实际求值/链接未证。

**已交付（有限静态）：** [M07／A-pch 创建/消费对账](../../checklists/m07-text/a-pch-consumer-reconciliation.md#a-pch-reconciliation)，已核四个可见消费项，实际解析/绑定未证。

**已交付（有限静态）：** [M07／A-export F006 转发与候选对账](../../checklists/m07-text/a-export-forwarding-reconciliation.md#a-export-reconciliation)，直接支持范围无未展开差集，E1/E2 待证。

**已交付（有限静态）：** [M07 模块级原组覆盖与正式门差集](../../checklists/m07-text/module-local-reconciliation.md#m07-local-reconciliation)，本地源码范围无未展开差集，正式验收保持待证。

**已交付（缺件登记）：** [M07／A-build 同源有效记录缺件](../../checklists/m07-text/a-build-effective-evidence-blocker.md#a-build-effective-blocker)，等原 owner 获同源求值及链接记录后恢复，不重复搜索。

**已交付（有限静态）：** [M06／L-platform F133 平台适配整责](../../checklists/m06-effects/l-platform-review.md#l-platform-review)，定义与支持已展开，NE01/02 和 C5 待证；不依赖 M07 产物。

**已交付（有限静态）：** [M06／P-trans F125/F126 本地合同和总差集](../../checklists/m06-effects/p-trans-review.md#p-trans-review)全文回读后按[M06 原账](../../checklists/m06-effects/index.md#p-trans-local)一次结转：72 个显式定义，71 个本地 Reviewed；仅 F125:M014 未逐分支闭合，C3 待证。

**已交付（有限静态）：** [M06／P-shader 创建、发布、引用与释放整责](../../checklists/m06-effects/p-shader-lifetime-review.md#p-shader-lifetime)已全文回读，并结转[M06 原账](../../checklists/m06-effects/index.md#p-shader-local) 7 键；不关闭 P-shader 正式门。

**已交付（有限静态）：** [M06／P-shader 纹理变量、坐标求值与常量装载整责](../../checklists/m06-effects/p-shader-data-review.md#p-shader-data)全文回读后独立结转 3 键；P-shader 累计 10/17，本地差集 7。

**已交付（有限静态）：** [M06／P-shader DBG 诊断](../../checklists/m06-effects/p-shader-dbg-review.md#p-shader-dbg)全文回读并结转 F124:M001，P-shader 累计 11/17。

**已交付（有限静态）：** [M06／P-shader 采样及条件乘法](../../checklists/m06-effects/p-shader-helpers-review.md#p-shader-helpers)全文回读并结转 F124:M011–M012，累计 13/17。

**已交付（有限静态）：** [M06／P-shader 记录预取与编译会话](../../checklists/m06-effects/p-shader-orchestration-review.md#p-shader-orchestration)全文回读并结转 F124:M014、M016，累计 15/17。

**已交付（有限静态）：** [M06／P-shader 两个记录消费者](../../checklists/m06-effects/p-shader-dispatch-review.md#p-shader-dispatch)已全文回读并结转 F124:M013、M015，累计 17/17。

**已交付（有限静态）：** [M06／P-shader F062/F124 全组支持与对账](../../checklists/m06-effects/p-shader-group-reconciliation.md#p-shader-reconciliation)已全文回读并结转；17/17，本地定义与支持差集为零，正式 C3 等待证保留。

**已交付（有限静态）：** [M06／P-trans F125:M014 第二遍解析记录](../../checklists/m06-effects/p-trans-initialize-pass2.md#initialize-pass2)已全文回读后结转；只缩小差集，Reviewed 仍为 71/72。

**已交付（有限静态）：** [M06／P-trans F125:M014 第三遍插值和操作数准备](../../checklists/m06-effects/p-trans-initialize-operands.md#initialize-operands)已全文回读并结转，不新增 Reviewed。

**已交付（有限静态）：** [M06／P-trans F125:M014 第三遍主分派](../../checklists/m06-effects/p-trans-initialize-dispatch.md#initialize-dispatch)已全文回读并结转；原键 Reviewed +1，P-trans 72/72，本地定义未展开差集为零，正式待证仍在。

**已交付（有限静态）：** [M06／P-rdtrans 派生输出缓冲整责](../../checklists/m06-effects/p-rdtrans-buffer-review.md#p-rdtrans-buffer)全文回读后结转 5/5，正式 C3 与运行门仍待证。

**已交付（有限静态）：** [M06／P-reg F129/F130 整组](../../checklists/m06-effects/p-reg-group-review.md#p-reg-group)全文回读后结转 6/6，定义及本地支持未展开差集为零。

**已交付（有限静态）：** [M06／P-macros F119 整组](../../checklists/m06-effects/p-macros-group-review.md#p-macros-group)全文回读后结转 19/19 宏，0 个函数定义。

**已交付（有限静态）：** [M06／P-shim F131 整组](../../checklists/m06-effects/p-shim-group-review.md#p-shim-group)全文回读并结转，0 个定义，本地声明/支持无未展开项；外部绑定仍待证。

**已交付（有限静态）：** [M06／P-d3dhal F118 整组](../../checklists/m06-effects/p-d3dhal-group-review.md#p-d3dhal-group)全文回读后结转 2/2 定义、13/13 宏，本地未展开差集为零。

**已交付（有限静态）：** [M06／P-d3dtypes F117 函数式宏及字段](../../checklists/m06-effects/p-d3dtypes-macro-review.md#p-d3dtypes-macros)全文回读并结转 20/20 个宏，无新增方法键。

**已交付（有限静态）：** [M06／P-d3dtypes F117 渲染状态、顶点与操作码声明](../../checklists/m06-effects/p-d3dtypes-pipeline-review.md#p-d3dtypes-pipeline)全文回读后结转，不增定义键。

**已交付（有限静态）：** [M06／P-d3dtypes F117 资源、查询与整组对账](../../checklists/m06-effects/p-d3dtypes-group-reconciliation.md#p-d3dtypes-reconciliation)全文回读后结转，1–1732 本地覆盖差集为零，20/20 宏、0 显式函数定义；运行/绑定与 C0 仍待证。

**已交付（有限静态）：** [M06／E-build F003、E-pch F004/F005 原件对账](../../checklists/m06-effects/e-build-pch-physical-review.md#e-build-pch-physical)全文回读后结转，2 原组、3/3 原件，本地差集为零；有效配置缺件不重查。

**已交付（有限静态）：** [M06／C-Dump F095 整组](../../checklists/m06-effects/c-dump-review.md#c-dump-review)全文回读后结转 5/5，本地差集为零，正式待证仍在。

**已交付（有限静态）：** [M06／DBG_DUMP 诊断句柄转接](../../checklists/m06-effects/dump-handle-review.md#dump-handle-review)全文回读后按原组结转 3/3（J-access F026 一项、C-Program F111 两项），两父组不关闭。

**已交付（有限静态）：** [M06／C-Bubbler DBG 诊断](../../checklists/m06-effects/c-bubbler-dbg-review.md#c-bubbler-dbg)全文回读后结转，同一签名的两个互斥物理定义及计数支持；不关闭 C-Bubbler 父组。

**已交付（有限静态）：** [M06／C-DependencyGraph F094 DBG 一致性诊断](../../checklists/m06-effects/c-dependency-graph-dbg-review.md#c-dependency-graph-dbg)全文回读后结转两个签名、四个互斥物理定义，非诊断主体不关闭。

**已交付（有限静态）：** [M06／C-Shuffle F113 条件诊断局部](../../checklists/m06-effects/c-shuffle-dbg-review.md#c-shuffle-dbg)全文回读后结转，0 新增 Reviewed，`ShuffleSpan` 主体仍未审。

**已交付（有限静态）：** [M06／C-Program 阶段诊断条件](../../checklists/m06-effects/c-program-diagnostics-review.md#c-program-diagnostics)全文回读后结转，不增方法，未勾阶段主方法。

**已交付（有限静态）：** [M06／C-Program 普通记录收集与快照](../../checklists/m06-effects/c-program-collection-review.md#c-program-collection)全文回读后结转 24 个定义，本地累计 39。

**已交付（有限静态）：** [M06／C-Program 普通状态与暂存去重](../../checklists/m06-effects/c-program-state-storage-review.md#c-program-state-storage)全文回读后结转 F111 21 个，本地累计 60；输出布局／复制留差集。

**已交付（有限静态）：** [M06／C-Program F110 化简查询与工作队列](../../checklists/m06-effects/c-program-reduction-worklist-review.md#c-program-reduction-worklist)全文回读后结转六定义，本地累计 66。

**已交付（有限静态）：** [M06／C-Program F110 区间查询](../../checklists/m06-effects/c-program-interval-review.md#c-program-interval)全文回读后结转两定义，累计 68，余项按物理定义留账。

**已交付（有限静态）：** [M06／C-Program F110 普通赋值记录化简](../../checklists/m06-effects/c-program-assignment-review.md#c-program-assignment)全文回读后结转两定义，本地累计 70。

**已交付（有限静态）：** [M06／C-Program F110 单字载入记录折叠](../../checklists/m06-effects/c-program-load-fold-review.md#c-program-load-fold)全文回读后结转一项，本地累计 71。

**已交付（有限静态）：** [M06／C-Program F110 普通常量暂存归并](../../checklists/m06-effects/c-program-constant-pool-review.md#c-program-constant-pool)全文回读后结转，本地累计 72。

**已交付（有限静态）：** [M06／C-Program F110 按位中间记录化简](../../checklists/m06-effects/c-program-andnot-review.md#c-program-andnot)全文回读后结转，本地累计 73。

**已交付（有限静态）：** [M06／C-Program F110 阶段调度与状态传播](../../checklists/m06-effects/c-program-stage-review.md#c-program-stage)全文回读后结转一项，本地累计 74；后端仍留账。

**已交付（有限静态）：** [M06／C-Program F110 地址表达式中间记录](../../checklists/m06-effects/c-program-address-ir-review.md#c-program-address-ir)全文回读后结转三定义，本地累计 77。

**已交付（边界对账）：** [M06／C-Program F110/F111 输出余差](../../checklists/m06-effects/c-program-output-boundary.md#c-program-output-boundary)全文回读并结转，77 已审、4 个定位未审，后端未展开。

**已交付（有限静态）：** [M06／C-FlowControl F096 普通流记录状态](../../checklists/m06-effects/c-flow-control-state-review.md#c-flow-control-state)全文回读后结转 M001、M004，本地 2/7。

**已交付（有限静态）：** [M06／C-FlowControl F096 普通流记录暂存](../../checklists/m06-effects/c-flow-control-staging-review.md#c-flow-control-staging)全文回读后结转 M002、M003、M006，本地 5/7。

**已交付（有限静态）：** [M06／C-FlowControl F096 普通流记录合并及组对账](../../checklists/m06-effects/c-flow-control-merge-review.md#c-flow-control-merge)全文回读后结转 M005、M007，7/7，本地差集为零，正式 C4 等待证。

**已交付（有限静态）：** [M06／C-Locator 普通位置状态记录与初始化](../../checklists/m06-effects/c-locator-record-review.md#c-locator-record)全文回读后结转 12 键，本地 19/28。

**已交付（有限静态）：** [M06／C-Locator 位置元数据转换](../../checklists/m06-effects/c-locator-transition-review.md#c-locator-transition)全文回读后结转 6 键，本地 25/28。

**已交付（有限静态）：** [M06／C-Locator 作用域、标记重设和组对账](../../checklists/m06-effects/c-locator-scope-review.md#c-locator-scope)全文回读后结转 3 键，本地 28/28、差集为零，正式 C4 等待证。

**已交付（有限静态）：** [M06／C-Mapper 基础记录与访问](../../checklists/m06-effects/c-mapper-state-review.md#c-mapper-state)全文回读后结转 +5，本地累计 10，F103 6/6。

**已交付（有限静态）：** [M06／C-Mapper 上下文历史记录](../../checklists/m06-effects/c-mapper-history-review.md#c-mapper-history)全文回读后结转 +7，本地累计 17。

**已交付（有限静态）：** [M06／C-Mapper 上下文记录位置与回写](../../checklists/m06-effects/c-mapper-context-location-review.md#c-mapper-context-location)全文回读后结转 +1，`CMapContext` 8/8，组内累计 18。

**已交付（有限静态）：** [M06／C-Mapper MapProgram 阶段入口](../../checklists/m06-effects/c-mapper-entry-review.md#c-mapper-entry)全文回读后结转 +1，组内累计 19，分派目标各自留账。

**已交付（有限静态）：** [M06／C-Mapper MapLoop 循环记录及上下文边界](../../checklists/m06-effects/c-mapper-loop-review.md#c-mapper-loop)全文回读后结转 +1，组内累计 20，被调定义留账。

**已交付（有限静态）：** [M06／C-Mapper MapBranch 分支记录及上下文边界](../../checklists/m06-effects/c-mapper-branch-review.md#c-mapper-branch)全文回读后结转 +1，组内累计 21。

**已交付（有限静态）：** [M06／C-Mapper 子例程三入口记录边界](../../checklists/m06-effects/c-mapper-subroutine-review.md#c-mapper-subroutine)全文回读后结转 +3，组内累计 24，三个入口无定义差集。

**已交付（有限静态）：** [M06／C-Mapper 剩余静态合同与整组对账](../../checklists/m06-effects/c-mapper-group-reconciliation.md#c-mapper-reconciliation)全文回读后一次结转 +15，本地 39/39（F102 33/33、F103 6/6），定义和直接支持差集为零，正式 C4 等待证。

**已交付（有限静态）：** [M06／C-FlushMemory 块管理与对象接口](../../checklists/m06-effects/c-flush-memory-group-review.md#c-flush-memory-reconciliation)全文回读后一次结转 +9，本地 13/13，定义及直接支持差集为零，正式 C4 等待证。

**已交付（有限静态）：** [M06／C-Shuffle CHookList 有界记录容器](../../checklists/m06-effects/c-shuffle-hook-list-review.md#c-shuffle-hook-list)全文回读后一次结转 +7，类内 7/7，F113 其余八个定义未审。

**已交付（有限静态）：** [M06／C-Shuffle 挂钩记录的分配、附加、摘取与回收](../../checklists/m06-effects/c-shuffle-hook-lifecycle-review.md#c-shuffle-hook-lifecycle)全文回读后一次结转 +4，F113 11/15。

**已交付（有限静态）：** [M06／C-Shuffle 依赖记录](../../checklists/m06-effects/c-shuffle-dependencies-review.md#c-shuffle-dependencies)全文回读后一次结转 +2，F113 13/15。

**已交付（有限静态）：** [M06／C-Shuffle 记录汇总及整组对账](../../checklists/m06-effects/c-shuffle-group-review.md#c-shuffle-group)全文回读后一次结转 +2，F113 15/15，定义及直接支持差集为零，既有诊断不重计。

**已交付（有限静态）：** [M06／C-ShuffleRegs 普通记录构造、访问及消费边界](../../checklists/m06-effects/c-shuffle-regs-record-review.md#c-shuffle-regs-record)全文回读后一次结转 +6，F115 6/6，F114 `Assemble` 定义仍未审。C-Coder86/C-Assemble 保留发射边界，C-Dump 已交付不复领。

**已交付（有限静态）：** [M06／P-build 与 P-pch 原件和直接边](../../checklists/m06-effects/p-build-pch-physical-review.md#p-build-pch-physical)全文回读后一次结转，两个原组各 2/2，本地直接支持差集为零，方法净增 0。

**已交付（有限静态）：** [M06／P-caps 能力声明原件及来源边界](../../checklists/m06-effects/p-caps-group-reconciliation.md#p-caps-reconciliation)全文回读后一次结转，1/1，本地支持差集为零，方法净增 0。后续 P-d3dtypes 至 P-shader 本地已交付，不重复结转。

**已交付（有限静态）：** [M06／C-Bubbler 普通记录及整组对账](../../checklists/m06-effects/c-bubbler-group-review.md#c-bubbler-group)已结转；方法键复核校正为 16 个已审普通定义、整组 19 个物理正文／18 个签名键，非新增审查，直接支持差集为零。

**已交付（有限静态）：** [M06／C-DependencyGraph 普通链接记录](../../checklists/m06-effects/c-dependency-graph-link-review.md#c-dependency-graph-link)全文回读后一次结转 +6，累计 10 个物理定义，F094 未闭。

**已交付（有限静态）：** [M06／C-Register 枚举赋值与整组对账](../../checklists/m06-effects/c-register-group-review.md#c-register-group)全文回读后一次结转 +3，F112 20/20，本地差集为零。

**已交付（模块账对账）：** [M06 原组静态差集](../../checklists/m06-effects/module-static-group-difference.md#m06-static-group-difference)全文回读后一次结转，86 组分为 65 已有本地覆盖证据、21 未审或未证齐（J 13、C 8）。正式门不由此升级。

**已交付（有限静态）：** [M06／C-DependencyGraph 集合记录](../../checklists/m06-effects/c-dependency-graph-worklists-review.md#c-dependency-graph-worklists)全文回读后一次结转 +6，F094 累计 16。

**已交付（有限静态）：** [M06／C-DependencyGraph 消费者距离记录](../../checklists/m06-effects/c-dependency-graph-distance-review.md#c-dependency-graph-distance)全文回读后一次结转 +1，F094 累计 17。

**已交付（有限静态）：** [M06／C-DependencyGraph 指令节点与跨 span 连接](../../checklists/m06-effects/c-dependency-graph-instruction-records-review.md#c-dependency-graph-instruction-records)全文回读后一次结转 +7，F094 累计 24。

**已交付（有限静态）：** [M06／C-DependencyGraph span 分区和依赖入口](../../checklists/m06-effects/c-dependency-graph-span-entry-review.md#c-dependency-graph-span-entry)全文回读后一次结转 +2，F094 累计 26。

**已交付（有限静态）：** [M06／C-DependencyGraph 提供者与变量使用记录](../../checklists/m06-effects/c-dependency-graph-variable-flow-review.md#c-dependency-graph-variable-flow)全文回读后一次结转 +6，F094 累计 32。

**已交付（有限静态）：** [M06／C-DependencyGraph 整组](../../checklists/m06-effects/c-dependency-graph-group-reconciliation.md#c-dependency-graph-group)全文回读后一次结转末四定义，本地 36/36；M06 组级差集降至 20。

**已交付（有限静态）：** [M06／J-C_s32x4 本地物理定义对账](../../checklists/m06-effects/j-s32x4-group-reconciliation.md#j-s32x4-physical)全文回读后一次结转，既有 22/22，不增定义，组级差集降至 19。

**已交付（有限静态）：** [M06／J-typedefs F082 整头](../../checklists/m06-effects/j-typedefs-group-reconciliation.md#j-typedefs-physical)全文回读后一次结转，本地 4/4、净增 3 个显式定义；M06 差集 18（J 11、C 7）。

**已交付（有限静态）：** [M06／J-access F026/F058](../../checklists/m06-effects/j-access-group-reconciliation.md#j-access-physical)全文回读后一次结转，15/15、净增 11；M06 差集 17（J 10、C 7）。

**已交付（有限静态）：** [M06／J-Branch F008/F039](../../checklists/m06-effects/j-branch-group-reconciliation.md#j-branch-physical)全文回读后一次结转，14/14、净增 12；M06 差集 16（J 9、C 7）。

**已交付（有限静态）：** [M06／J-MmValue F028/F060](../../checklists/m06-effects/j-mmvalue-group-reconciliation.md#j-mmvalue-physical)全文回读后一次结转，21/21、净增 18；M06 差集 15（J 8、C 7）。

**已交付（有限静态）：** [M06／J-XmmValue F038/F086](../../checklists/m06-effects/j-xmmvalue-group-reconciliation.md#j-xmmvalue-physical)全文回读后一次结转，30/30、净增 27；M06 差集 14（J 7、C 7）。

**已交付（有限静态）：** [M06／J-P_f32x4 F033/F066](../../checklists/m06-effects/j-p-f32x4-group-reconciliation.md#j-p-f32x4-physical)全文回读后一次结转，本地 51/51、净增 4；两声明仍待绑定，M06 差集 13（J 6、C 7）。

**已交付（有限静态）：** [M06／J-P_u16 F034/F069](../../checklists/m06-effects/j-p-u16-group-reconciliation.md#j-p-u16-physical)全文回读后一次结转，本地 11/11、净增 7；M06 差集 12（J 5、C 7）。

**已交付（有限静态）：** [M06／J-P_u16x8 F035/F071](../../checklists/m06-effects/j-p-u16x8-group-reconciliation.md#j-p-u16x8-physical)全文回读后一次结转，本地 23/23、净增 7；三声明绑定待证，M06 差集 11（J 4、C 7）。

**已交付（有限静态）：** [M06／J-P_u32x4 F037/F074](../../checklists/m06-effects/j-p-u32x4-group-reconciliation.md#j-p-u32x4-physical)全文回读后一次结转，本地 28/28、净增 7；M06 差集 10（J 3、C 7）。

**已交付（有限静态）：** [M06／J-P_u32 F036/F072](../../checklists/m06-effects/j-p-u32-group-reconciliation.md#j-p-u32-physical)全文回读后一次结转，本地 31/31、净增 10；M06 差集 9（J 2、C 7）。

**已交付（有限静态）：** [M06／J-P_f32x1 F032/F065](../../checklists/m06-effects/j-p-f32x1-group-reconciliation.md#j-p-f32x1-physical)全文回读后一次结转，本地 22/22、净增 20；M06 差集 8（J 1、C 7）。

**已交付（有限静态）：** [M06／J-PVOID F031/F064](../../checklists/m06-effects/j-pvoid-group-reconciliation.md#j-pvoid-physical)全文回读后一次结转，本地 68/68、净增 35；J 域本地 48/48，M06 差集 7，均在 C 域。

**已交付（有限静态）：** [M06 七组证据](../../checklists/m06-effects/module-static-group-difference.md#m06-static-group-difference)全文回读后一次结转，已知定义 +36、Reviewed +42；仅 F106 C-OperatorFlags 移出原组差集，现 80/86、余 6 组。

**已交付（有限静态）：** [三个标准分派与本地表](../../checklists/m06-effects/c-operator-standard-dispatch-review.md#c-operator-standard-dispatch-review)及[特殊分派](../../checklists/m06-effects/c-operator-irregular-dispatch-review.md#c-operator-irregular-dispatch-review)先后全文回读结转 +4 Reviewed，已知定义净增 0，C-Operator 原组 43/44，M06 差集仍 6 组。

**已交付（有限静态）：** [通用 `COperator::Assemble`](../../checklists/m06-effects/c-operator-generic-dispatch-review.md#c-operator-generic-dispatch-review)全文回读后结转 +1 Reviewed；C-Operator 原组 44/44，移出差集，M06 81/86、余 5。

**已交付（有限静态）：** [C-OperatorOpcodes F107 整表](../../checklists/m06-effects/c-operator-opcodes-contract-review.md#c-operator-opcodes-contract-review)全文回读后结转；0 方法，移出差集，M06 82/86、余 4；标量最小/最大映射待证。

**已交付（有限静态）：** [C-Program 后端编排及发布](../../checklists/m06-effects/c-program-assemble-contract-review.md#c-program-assemble-contract-review)全文回读后结转 +1 Reviewed，81/81，移出差集，M06 83/86、余 3。

**已交付（有限静态）：** [C-ShuffleRegs 记录消费](../../checklists/m06-effects/c-shuffle-regs-consumer-review.md#c-shuffle-regs-consumer-review)全文回读后结转 +1 Reviewed，本地 7/7，移出差集，M06 84/86、余 2。

**已交付（有限静态）：** [C-Coder86 F092 支持及后端](../../checklists/m06-effects/c-coder86-backend-contract-review.md#c-coder86-backend-contract-review)全文回读后一次结转 +106 签名键，整组 133 键／141 物理正文，M06 85/86、余 1。

**已交付（有限静态）：** [C-Assemble 两趟及输出合同](../../checklists/m06-effects/c-assemble-backend-contract-review.md#c-assemble-backend-contract-review)与[M06 仓内组覆盖对账](../../checklists/m06-effects/module-static-closure-review.md#m06-static-closure-review)全文回读后一次结转；本组新增 13 键，20/20；M06 86/86、组级差集 0。模块方法分母、产物、运行及正式门不动。

**已交付（仓内键对账第一批）：** [M06 方法键双向聚合原件](../../checklists/m06-effects/module-method-key-reconciliation.md#m06-method-key-reconciliation)全文回读后结转；[模块权威账](../../checklists/m06-effects/index.md#m06-method-key-local)为 52/86 组双向通过、余 34 组未结转。C-Bubbler 校正为 19 正文／18 键，非新增 Reviewed；组级差集仍 0，模块键分母仍 Unknown / MethodInventoryIncomplete。

**已交付（仓内键对账第二批）：** [M06 C 域余六组及 J 连续四值组](../../checklists/m06-effects/module-method-key-reconciliation-002.md#m06-method-keys-002)全文回读且一次结转。[模块权威账](../../checklists/m06-effects/index.md#m06-method-key-local)累计 62/86 原组双向通过，组级差集仍 0；没有新增 Reviewed，完整方法分母保持 Unknown / MethodInventoryIncomplete。

**已交付（仓内键对账第三批）：** [J 剩余八值组及十六指针组](../../checklists/m06-effects/module-method-key-reconciliation-003.md#m06-method-keys-003)全文回读结转。累计 86/86 原组已对账、85/86 双向零差集；F020 正向余五条定义、反向为空，`AssertSSE41` 条件正文保留原归属。不新增 Reviewed，模块规范签名分母仍 Unknown / MethodInventoryIncomplete。

**已交付（M06 仓内签名收口）：** [F020 五签名与子门处置](../../checklists/m06-effects/module-static-signature-review.md#f020-value-records)全文回读并一次结转；仓内双向差集、静态分母及正式余证见[模块权威账](../../checklists/m06-effects/index.md#m06-method-key-local)。[缺证](../../checklists/m06-effects/module-static-signature-review.md#m06-acceptance-artifacts)留原组，不阻塞独立模块静态任务。

**已交付（有限静态）：** M08／[H57b 阶段与采样索引助手](../../checklists/m08-device/methods-h57-stage-sampler-indices.md#h57-stage-sampler-indices-review)全文回读并[一次结转](../../checklists/m08-device/index.md#h57-stage-sampler-indices-local)，累计 66（40＋26）；H57 未关组。

**已交付（静态关组）：** M08／[S01 历史编译入口整组](../../checklists/m08-device/checklist-004.md#s01-task)全文回读后一次结转，零定义。

**已交付（静态关组）：** M08／[S14 ShaderGen C++ 输出链](../../checklists/m08-device/checklist-005.md#s14-task)全文回读后一次结转，十键。

**已交付（静态关组）：** M08／[S15 fake device](../../checklists/m08-device/checklist-005.md#s15-task)全文回读后一次结转，15 个显式正文、122 个本地宏实例。

**已交付（静态关组）：** M08／[S16 ShaderGen 资源输出](../../checklists/m08-device/checklist-005.md#s16-task)全文回读后一次结转，十键。

**已交付（静态关组）：** M08／[S17 ShaderGen 调度与构建支持](../../checklists/m08-device/checklist-005.md#s17-task)全文回读并一次结转，一键及五份支持。

**已交付（静态关组）：** M08／[效果资源合同 S02/S03/S04/S09](../../checklists/m08-device/index.md#effect-support-static-local)全文回读后一次结转，分别零定义。

**已交付（静态关组）：** M08／[七个效果源](../../checklists/m08-device/static-group-effect-shader-sources.md#effect-sources-static-closure)全文回读后一次结转，12 个既有键不重计；[模块现行余差](../../checklists/m08-device/index.md#m08-static-group-difference)。

**已交付（静态关组）：** M08／[S13 四变体文字着色器](../../checklists/m08-device/index.md#s13-static-local)全文回读并一次结转；Q 17/17，M08 余 109 组。

**已交付（静态关组）：** M08／[H23/H24 硬件资源入口](../../checklists/m08-device/index.md#h23-h24-static-local)全文回读并一次结转，各零定义，M08 余 107 组。

**已交付（静态关组）：** M08／[H25/H78/H79 硬件项目、PCH 与效果资源目标](../../checklists/m08-device/index.md#h25-h78-h79-static-local)全文回读并一次结转，三个原组四文件，M08 余 104 组。

**已交付（静态关组）：** M08／[H80 文字资源 ID](../../checklists/m08-device/index.md#h80-static-local)全文回读并一次结转；H81 载荷未核，留在差集，M08 余 103 组。

**已交付（静态关组）：** M08／[H70/H82 软件回退](../../checklists/m08-device/static-group-h70-h82-software-fallback.md#h70-h82-static-closure)全文回读后一次结转，两组四文件。

**已交付（静态关组）：** M08／[H54/H55、H64–H66、H72 画刷与色源](../../checklists/m08-device/static-group-brush-source-lifetimes.md#brush-source-static-closure)全文回读后一次结转，六组十二文件。

**已交付（静态关组）：** M08／[H49/H50/H71 线性渐变和纹理色源](../../checklists/m08-device/static-group-h49-h50-h71-linear-texture.md#h49-h50-h71-static-closure)全文回读后一次结转，三组六文件。

**已交付（静态关组）：** M08／[H56/H83/H84 栅格几何、分格与说明](../../checklists/m08-device/static-group-h56-h83-h84-geometry.md#h56-h83-h84-static-closure)全文回读后一次结转，三组五文件。

**已交付（静态关组）：** M08／[H15/H16/H46 交换链与 HWND](../../checklists/m08-device/static-group-h15-h16-h46-swapchains.md#h15-h16-h46-static-closure)全文回读后一次结转，三组六文件。

**已交付（静态关组）：** M08／[H17/H18/H20 纹理与表面包装](../../checklists/m08-device/static-group-h17-h18-h20-textures.md#h17-h18-h20-static-closure)全文回读后一次结转，三组六文件。

**已交付（静态关组）：** M08／[H39/H40/H76 目的纹理与显存复用](../../checklists/m08-device/static-group-h39-h40-h76-texture-reuse.md#h39-h40-h76-static-closure)全文回读后一次结转，三组六文件。

**已交付（静态关组）：** M08／[H04/H19/H21 图元顶点与边界](../../checklists/m08-device/static-group-h04-h19-h21-vertex-bounds.md#h04-h19-h21-static-closure)全文回读后一次结转，三组四文件；H19 补 16 个 DUV8 签名键。

**已交付（静态关组）：** M08／[H22/H44/H47 设备诊断、标识与启动](../../checklists/m08-device/static-group-h22-h44-h47-device-support.md#h22-h44-h47-static-closure)全文回读后一次结转，三组五文件。

**已交付（静态关组）：** M08／[H58/H61/H63 着色器设备交接与常量](../../checklists/m08-device/methods-h63-float-constants.md#shader-device-static-closure)全文回读后一次结转，三组六文件；H63 补四个普通定义。

**已交付（静态关组）：** M08／[H43/H53 固定功能材质与主色源](../../checklists/m08-device/methods-h53-primary-color-source.md#material-primary-static-closure)全文回读后一次结转，二组三文件。

**已交付（静态关组）：** M08／[H36/H37/H48 分量、基础与照明色源](../../checklists/m08-device/methods-h48-lighting-source.md#component-base-lighting-static-closure)全文回读后一次结转，三组五文件。

**已交付（静态关组）：** M08／[H38/H51 常量色源与管线合同](../../checklists/m08-device/methods-h38-constant-color-source.md#constant-pipeline-static-closure)全文回读后一次结转，二组四文件。

**已交付（静态关组）：** M08／[H69/H74 共享资源与纹理传输](../../checklists/m08-device/methods-h69-ordinary-remainder.md#shared-transfer-static-closure)全文回读后一次结转，二组四文件。

**已交付（静态关组）：** M08／[H67 状态表模板与显式实例](../../checklists/m08-device/methods-h67-state-table-lifecycle-support.md#h67-static-closure)全文回读后一次结转，一组两文件。

**已交付（静态关组）：** M08／[H73/H77 目标纹理与互操作快照寿命](../../checklists/m08-device/methods-h77-software-snapshot.md#texture-target-interop-static-closure)全文回读后一次结转，二组四文件。

**已交付（静态关组）：** M08／[H05/H06 硬件文字缓存与绘制](../../checklists/m08-device/h05-h06-local-reconciliation.md#h05-h06-static-closure)全文回读后一次结转，二组四文件。

**已交付（静态关组）：** M08／[H26 几何流及顶点/索引缓冲](../../checklists/m08-device/methods-h26-geometry-renderer.md#h26-static-closure)全文回读后一次结转，一组两文件。

**已交付（静态关组）：** M08／[H75 顶点构建、分格与提交](../../checklists/m08-device/h75-static-coverage.md#h75-static-closure)全文回读后一次结转，一组两文件。

**已交付（静态关组）：** M08／[X10/X11/X12 后端工厂选择](../../checklists/m08-device/support-x10-x12-static-coverage.md#x10-x12-static-closure)全文回读后一次结转，三组三文件。

**已交付（静态关组）：** M08／[H60 着色器缓存树](../../checklists/m08-device/methods-h60-cache-key.md#h60-static-closure)全文回读后一次结转，一组两文件，新增三个内联定义。

**已交付（静态关组）：** M08／[X01/X13/X28 颜色主模板与后端特化](../../checklists/m08-device/support-color-specializations.md#color-specializations-static-closure)全文回读后一次结转，三组三文件。

**已交付（静态关组）：** M08／[H32 画刷基类](../../checklists/m08-device/checklist-002.md#h32-static-closure)全文回读后一次结转，一组一文件。

**已交付（静态关组）：** M08／[H31 盒色源映射与实现化](../../checklists/m08-device/checklist-002.md#h31-static-closure)全文回读后一次结转，一组两文件。

**已交付（静态关组）：** M08／[H28 位图画刷与遮罩引用](../../checklists/m08-device/methods-h28-bitmap-brush.md#h28-static-closure)全文回读后一次结转，一组两文件。

**已复核（未关组）：** M08／[H29 位图缓存](../../checklists/m08-device/methods-h29-bitmap-cache.md#h29-static-gap)仍有本地签名与条件体缺口，保留在差集，不增计。

**已交付（静态关组）：** M08／[X16/X19/X21 公共数学主模板](../../checklists/m08-device/methods-public-math-templates.md#public-math-static-closure)全文回读后一次结转，三组三文件。

**已交付（静态关组）：** M08／[X17/X20 四元数和三维向量主模板](../../checklists/m08-device/methods-public-math-templates.md#quaternion-vector3-template-static-closure)全文回读后一次结转，二组两文件。

**已交付（静态关组）：** M08／[X02/X14/X36 公共后端类型与断言](../../checklists/m08-device/support-x14-x36.md#backend-common-static-closure)全文回读后一次结转，三组三文件，X14 新增 20 个源码键。

**已交付（静态关组）：** M08／[X05/X24/X31 四元数后端与值基类](../../checklists/m08-device/methods-quaternion-base.md#quaternion-backend-static-closure)全文回读后一次结转，三组三文件。

**已交付（静态关组）：** M08／[X25/X26/X27 向量值基类](../../checklists/m08-device/static-vector-base-coverage.md#vector-base-static-closure)全文回读后一次结转，三组三文件。

**已交付（静态关组）：** M08／[X07/X33、X09/X35 二维与四维后端](../../checklists/m08-device/static-vector24-backends.md#vector24-backend-static-closure)全文回读后一次结转，四组四文件。

**已交付（静态关组）：** M08／[X08/X34 三维向量后端](../../checklists/m08-device/static-vector3-backends.md#vector3-backend-static-closure)全文回读后一次结转，二组两文件。

**已交付（静态关组）：** M08／[X22/X23 颜色和矩阵值基类](../../checklists/m08-device/static-color-matrix-base.md#color-matrix-base-static-closure)全文回读后一次结转，二组两文件。

**已交付（静态关组）：** M08／[X04/X30 矩阵后端](../../checklists/m08-device/static-matrix-backends.md#matrix-backends-static-closure)全文回读后一次结转，二组两文件。

**已交付（静态关组）：** M08／[X03/X15/X29 通用数学扩展](../../checklists/m08-device/static-math-extensions.md#math-extensions-static-closure)全文回读后一次结转，三组三文件。

**已交付（静态关组）：** M08／[X06/X18/X32 着色器包装与普通缓冲](../../checklists/m08-device/static-shader-wrapper-coverage.md#shader-wrapper-static-closure)全文回读后一次结转，三组三文件，X 36/36 静态闭合。

**已交付（静态关组）：** M08／[H29 位图缓存](../../checklists/m08-device/methods-h29-bitmap-cache.md#h29-static-closure)全文回读后一次结转，一组两文件，补 11 个普通定义及条件支持。

**已交付（静态关组）：** M08／[H27 BitBlt 设备位图色源](../../checklists/m08-device/methods-h27-bitblt-device-bitmap.md#h27-static-closure)全文回读并一次结转，一组两文件。

**已交付（静态关组）：** M08／[H41 设备位图色源基类](../../checklists/m08-device/methods-h41-device-bitmap-sync.md#h41-static-closure)全文回读并一次结转，补 13 个普通定义，一组两文件。

**已交付（静态关组）：** M08／[H52 固定功能构建器](../../checklists/m08-device/h52-static-coverage.md#h52-static-closure)全文回读并一次结转，一组两文件。

**已交付（静态关组）：** M08／[H45 片段描述与本地接口](../../checklists/m08-device/methods-h45-fragments.md#h45-static-closure)全文回读并一次结转，一组两文件。

**已交付（静态关组）：** M08／[H81 文字 RC 源覆盖](../../checklists/m08-device/h81-rc-static-coverage.md#h81-static-closure)全文回读后一次结转，一组一文件，零定义。

**已交付（静态关组）：** M08／[H57 渲染状态管理器](../../checklists/m08-device/h57-static-coverage.md#h57-static-closure)全文回读后一次结转，一组两文件。

**已交付（静态关组）：** M08／[H59 着色器管线构建职责](../../checklists/m08-device/h59-static-coverage.md#h59-static-closure)全文回读后一次结转，一组两文件。

**已复核（未关组）：** M08／[H62 本地真差](../../checklists/m08-device/methods-h62-converter-contract.md#h62-static-gap)全文回读后登记；内部多数正文仍未逐签覆盖，不减项。

**已交付（静态关组）：** M08／[H68 硬件渲染目标](../../checklists/m08-device/h68-static-coverage.md#h68-static-closure)全文回读后一次结转，一组两文件，九个条件体单列支持。

**已交付（静态关组）：** M08／[H42 显示目标与呈现](../../checklists/m08-device/h42-static-coverage.md#h42-static-closure)全文回读后一次结转，一组两文件。

**已交付（静态关组）：** M08／[H01 设备位图](../../checklists/m08-device/methods-h01.md#h01-static-closure)按实际物理键复核，全文回读后一次结转，一组两文件；通用资源管理器不属于 H01。

**已交付（静态关组）：** M08／[H03 设备管理器](../../checklists/m08-device/h03-manager-static-coverage.md#h03-static-closure)全文回读并一次结转，一组两文件。

**已交付（静态关组）：** M08／[H30 位图色源](../../checklists/m08-device/h30-static-coverage.md#h30-static-closure)全文回读并一次结转，一组两文件。

**已交付（局部，未关组）：** M08／[H62 计长、缓冲与寿命](../../checklists/m08-device/methods-h62-converter-contract.md#h62-buffer-lifetime-review)全文回读后一次结转，新增五个静态 Reviewed，文本构造仍未审。

**已交付（局部，未关组）：** M08／[H02 能力、滤波与上限读口](../../checklists/m08-device/h02-capability-read-contract.md#h02-capability-read-review)全文回读后一次结转，b 补 21 个普通键及一个条件体，组级差集不减。

**已交付（局部，未关组）：** M08／[H02 顶点输入与图元缓冲](../../checklists/m08-device/h02-primitive-buffer-handoff.md#h02-primitive-buffer-review)全文回读后一次结转，两条普通重载，不重计结束与借用。

**已交付（局部，未关组）：** M08／[H02 纹理需求与管理池](../../checklists/m08-device/h02-texture-pool-contract.md#h02-texture-pool-review)全文回读后一次结转，两条普通定义。

**已交付（局部，未关组）：** M08／[H02 调试诊断接线](../../checklists/m08-device/h02-diagnostic-condition-contract.md#h02-diagnostic-condition-review)全文回读后一次结转，八个物理条件体单列。

**已交付（静态关组）：** M08／[H02 设备包装整组覆盖](../../checklists/m08-device/h02-static-coverage.md#h02-static-closure)全文回读后一次结转，一组两文件。

**已交付（局部，未关组）：** M08／[H62 通用输入辅助与剩余定义](../../checklists/m08-device/methods-h62-converter-contract.md#h62-text-input-remaining)全文回读后一次结转，四个普通定义与 19 个真实未审定位；旧入口不提升状态。

**已交付（静态关组）：** M08／[H62 末 19 体及独立入口](../../checklists/m08-device/h62-static-coverage.md#h62-static-closure)全文回读后一次结转，一组两文件；[M08 整组静态差集](../../checklists/m08-device/index.md#m08-static-group-difference)归零。

**已交付（有限规范键对账）：** M08／[S／X 批](../../checklists/m08-device/module-method-key-reconciliation-sx.md)独立核清路径并结转至[模块方法键账](../../checklists/m08-device/index.md#m08-method-keys-local)：53 组／64 文件／527 键，批内双向差集为空，不增加 Reviewed。

**已交付（有限规范键对账）：** M08／[H 批一](../../checklists/m08-device/module-method-key-reconciliation-h01.md)全文回读并结转 13 组／26 文件／260 键；H62 签名转录差已修，批内双向无余差。[21 条基线差](../../inventory/reconciliation/m08-h-physical-baseline-delta.md)单列：当前确在、归 M08，历史来源时点待证，不混入键数。

**已交付（有限规范键对账）：** M08／[H 批二](../../checklists/m08-device/module-method-key-reconciliation-h02.md)全文回读并结转 7 组／14 文件／363 键，七对条件替代体完成去重，批内双向无余差。

**已交付（有限规范键对账）：** M08／[H 批三](../../checklists/m08-device/module-method-key-reconciliation-h03.md)全文回读并结转 7 组／12 文件／145 键，批内双向无余差。累计 80 组／116 文件／1,295 键。

**已交付（有限规范键对账）：** M08／[H 批四](../../checklists/m08-device/module-method-key-reconciliation-h04.md)，19 组／31 文件／217 键，双向无余差。

**已交付（原基线规范键对账）：** M08／[H 批五](../../checklists/m08-device/module-method-key-reconciliation-h05.md)已全文回读并结转 27 组／50 文件／337 键。[模块原基线](../../checklists/m08-device/index.md#m08-method-keys-local)累计 126/126 原组、197/197 原文件、1,849 个源级规范键；本轮两批 D/R 双向无余差，不增 Reviewed，不关闭正式门。

**已交付（当前独立增量）：** [21 条物理行／11 个组](../../inventory/m08-device/files-delta-001.md)和[审查路径](../../checklists/m08-device/delta-001.md)全文回读后结转；[HD11 四个能力读口](../../inventory/m08-device/methods-delta-001.md#hd11-methods)完成静态源审。原 197／1,849 不动；历史基线仍未知。

**已交付（当前增量静态整组）：** [HD01 字形运行](../../inventory/m08-device/methods-hd01.md#hd01-methods)独立证据全文回读后一次结转，2 文件／21 键；宏体位单列。

**已交付（当前增量静态整组）：** [HD02 可锁纹理](../../inventory/m08-device/methods-hd02.md#hd02-methods)独立证据全文回读后一次结转，2 文件／17 键（含 PERFMETER 一键）。

**已交付（当前增量静态整组）：** [HD03 设备日志](../../inventory/m08-device/methods-hd03.md#hd03-methods)独立证据全文回读后一次结转，2 文件／7 DBG 键，宏与数据另列。

**已交付（当前增量静态整组）：** [HD04 D3D 注册表接口](../../inventory/m08-device/methods-hd04.md#hd04-methods)独立证据全文回读后一次结转，2 文件／8 键，头声明不重计。

**已交付（当前增量静态整组）：** [HD05 设备渲染状态](../../inventory/m08-device/methods-hd05.md#hd05-methods)独立证据全文回读后一次结转，2 文件／79 体／76 键；三对条件体去重，B16/H57 不搬原键。

**已交付（当前增量静态整组）：** [HD06 资源与管理器](../../inventory/m08-device/methods-hd06.md#hd06-methods)全文回读后一次结转，2 文件／45 键（5 条完整条件体），宏模板与回调支持不重计。

**已交付（当前增量静态整组）：** [HD07 设备统计](../../inventory/m08-device/methods-hd07.md#hd07-methods)全文回读后一次结转，2 文件／7 DBG 键；声明、计量、H02 消费边不重计。

**已交付（当前增量静态整组）：** [HD08 D3D 表面](../../inventory/m08-device/methods-hd08.md#hd08-methods)全文回读后一次结转，2 文件／15 键。

**已交付（当前增量静态整组）：** [HD09 画刷上下文](../../inventory/m08-device/methods-hd09.md#hd09-methods)全文回读后一次结转，2 文件／11 键。

**已交付（当前增量静态整组）：** [HD10 画刷池](../../inventory/m08-device/methods-hd10.md#hd10-methods)全文回读后一次结转，2 文件／24 键。

**已交付（当前增量源级总对账）：** [M08 独立增量对账](../../inventory/m08-device/delta-001-reconciliation.md#delta-closeout)全文回读后一次同步。11 组／21 文件／238 显式体／235 规范键，组内显式差集为空；候选映射余 235 键、反向闭包未知。产物与有效绑定留原 owner，不阻塞其他模块的静态职责。

**唯一下一：** M09／I／[M03a:387 `UINT CDummyRenderTarget::GetRealizationCacheIndex()`](../../checklists/m09-targets/checklist-001.md#m03-dummy-contract-reviewed)，按[原组账](../../checklists/m09-targets/index.md#m03-local)的 44／43 差额领取诊断与无效缓存索引合同。只读此责任的原体、配对声明和条件宏，不依赖 M08 产物，不预勾。四格 NotRun，Stage3=GlobalLocked。

**已交付（有限静态）：** [M09／T01 基础状态、创建与引用](../../checklists/m09-targets/index.md#t01-local)。M08 未审与正式待证不关闭；不改变 M09 或全局正式门。

<a id="m09-t01-region-next"></a>

**已交付（有限静态）：** [M09／T01 失效累积、清空、导出、裁剪与两个 alpha 阈值](../../checklists/m09-targets/checklist-001.md#t01-region-clip-alpha)。

<a id="m09-t01-should-present-next"></a>

**已交付（有限静态）：** [M09／T01 呈现决策与类内尾项](../../checklists/m09-targets/t01-present-tail.md)，`ShouldPresent` 及同类 `DBG` 诊断一次结转；旧键只回链，计数见[权威账](../../checklists/m09-targets/index.md#t01-local)。配置、绑定及验收保持 `NeedsEvidence`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-t02-surface-state-next"></a>

**已交付（有限静态）：** [M09／T02 完整层状态包（含 DBG／非 DBG）](../../checklists/m09-targets/checklist-001.md#t02-layer-state-package)及[同组局部捕获](../../checklists/m09-targets/checklist-001.md#t02-partial-layer-capture)；[基础表面状态与生灭接缝](../../checklists/m09-targets/checklist-001.md#t02-surface-state)只回链。计数见 [T02 权威账](../../checklists/m09-targets/index.md#t02-local)，绑定和验收仍[待证](../../checklists/m09-targets/checklist-001.md#t02-layer-state-evidence)。T01 待证留原 owner；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（支持边界）：** [M09／T02 条件支持](../../checklists/m09-targets/checklist-001.md#t02-support-next)已据既有静态记录结转并回读；11 键不重审、不重计。生产绑定保留原 owner 与明确恢复条件，不占当前续接。

**已交付（有限静态）：** [M09／T04 `CRenderTargetLayer` 整类](../../checklists/m09-targets/index.md#t04-local)已先落证据并全文回读，再结转 **+2 已定位／+2 Reviewed**；[T04-NE01](../../checklists/m09-targets/t04-layer-lifetime.md#t04-ne01)仍待证。依 [M09 原队列](../../plans/m09-targets/queue-001.md#L14-L15)，T03 为 A 域 PCH 支持项，非本轮普通类／层职责，原位保留、未启动。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-t04-stack-next"></a>

**已交付（有限静态）：** [M09／T04 `CRenderTargetLayerStack` 整类证据](../../checklists/m09-targets/t04-layer-stack-lifetime.md#t04-stack-evidence)先写后全文回读，再一次结转 **+5 已定位／+5 Reviewed**；累计见[权威账](../../checklists/m09-targets/index.md#t04-local)。[T03 PCH 文本支持](../../checklists/m09-targets/checklist-001.md#t03-task)同次归原组，不推实际产物；T02 不重审，生产绑定不启动，正式门不动。

<a id="m09-t05-shape-clipper-next"></a>

**已交付（有限静态）：** [M09／T05 `CShapeClipperForFEB` 整类](../../checklists/m09-targets/t05-shape-clipper.md#t05-shape-clipper-evidence) **9 键**，同上下文的 [`CSnappingTask`](../../checklists/m09-targets/t05-shape-clipper.md#t05-snapping-task-evidence) **4 键**保留原归属，证据全文回读后一次结转 **+13 已定位／+13 Reviewed**。见[权威账](../../checklists/m09-targets/index.md#t05-local)及[待证 T05-NE01](../../checklists/m09-targets/t05-shape-clipper.md#t05-ne01)。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m06-aliased-clip-next"></a>

**已交付（有限静态）：** [M09／M06 `CAdjustAliasedClip` 整类](../../checklists/m09-targets/m06-aliased-clip.md#m06-aliased-clip-evidence)证据先写并全文回读，再一次结转；[权威账](../../checklists/m09-targets/index.md#m06-local)记录方法增量，[M06-NE01](../../checklists/m09-targets/m06-aliased-clip.md#m06-ne01)保留生产绑定和兼容验收待证。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m07-bitmap-source-next"></a>

**已交付（有限静态）：** [M09／M07 `CAdjustBitmapSource` 整类](../../checklists/m09-targets/m07-bitmap-source.md#m07-bitmap-source-evidence)证据先写并全文回读，再一次结转；[权威账](../../checklists/m09-targets/index.md#m07-local)记录方法增量，[M07-NE01](../../checklists/m09-targets/m07-bitmap-source.md#m07-ne01)保留生产映射和兼容验收待证。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m08-bounds-next"></a>

**已交付（有限静态）：** [M09／M08 `CAdjustBounds` 整类](../../checklists/m09-targets/m08-bounds.md#m08-bounds-evidence)先写并全文回读，再结转 **+4 已定位／+4 Reviewed**；组内签名与[权威账](../../checklists/m09-targets/index.md#m08-local)均已回读。[M08-NE01](../../checklists/m09-targets/m08-bounds.md#m08-ne01)仍待证，未合批，正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m09-adjust-object-next"></a>

**已交付（有限静态）：** [M09／M09 `CAdjustObject` 整类](../../checklists/m09-targets/m09-adjust-object.md#m09-adjust-object-evidence)先写并全文回读，[原清单八条签名](../../checklists/m09-targets/checklist-001.md#m09-adjust-object-reviewed)均已勾选，历史一次结转误记 **+7／+7**；按[权威账](../../checklists/m09-targets/index.md#m09-local)校正为组内 **8／8**，不新增审查。[M09-NE01](../../checklists/m09-targets/m09-adjust-object.md#m09-ne01)仍待证；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m10-adjust-transforms-next"></a>

**已交付（有限静态）：** [M09／M10 `CAdjustTransform` 整类](../../checklists/m09-targets/m10-adjust-transforms.md#m10-adjust-transforms-evidence) **7 键**，同一矩阵借用入口的[轻量指针适配](../../checklists/m09-targets/m10-adjust-transforms.md#m10-matrix-pointer-adapter-evidence) **2 键**保留原归属。证据全文回读后一次结转 **+9 已定位／+9 Reviewed**，见[权威账](../../checklists/m09-targets/index.md#m10-local)。[M10-NE01](../../checklists/m09-targets/m10-adjust-transforms.md#m10-ne01) 待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m11-meta-bitmap-target-next"></a>

**已交付（有限静态）：** [M09／M11 创建、构造及释放七定义](../../checklists/m09-targets/checklist-001.md#m11-creation-reviewed)写入原组页并回读，[权威账](../../checklists/m09-targets/index.md#m11-local)一次结转 **+7 已定位／+7 Reviewed** 并回读；[M11-NE01](../../checklists/m09-targets/checklist-001.md#m11-ne01)仍待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M09／M11 位图接口、目标转发与借用查询 16 定义](../../checklists/m09-targets/checklist-001.md#m11-remaining-reviewed)已按原组逐键落盘并回读；[权威账](../../checklists/m09-targets/index.md#m11-local)一次结转 **+16 已定位／+16 Reviewed**，原 7 键不重计，组局部 **23／23**，M09 模块有限账面累计 **102／102**。[M11-NE01](../../checklists/m09-targets/checklist-001.md#m11-ne01) 仍待证，正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m12-meta-iterator-next"></a>

**已交付（有限静态）：** [M09／M12 `CMetaIterator` 整类逐键证据](../../checklists/m09-targets/m12-meta-iterator.md#m12-iterator-evidence)已全文回读；[权威账](../../checklists/m09-targets/index.md#m12-local)一次结转 **+7 已定位／+7 Reviewed**，M09 有限账面 **109／109**。[M12-NE01](../../checklists/m09-targets/m12-meta-iterator.md#m12-ne01) 待证，正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m13-lifetime-next"></a>

**已交付（有限静态）：** [M09／M13 `CMetaRenderTarget` 聚合目标创建与释放](../../checklists/m09-targets/m13-meta-target-lifetime.md#m13-lifetime-evidence)已全文回读；构造、创建、析构与直接显示集合借用见[权威账](../../checklists/m09-targets/index.md#m13-local)，一次结转 **+4 已定位／+4 Reviewed**，M09 有限账面 **113／113**。[M13-NE01](../../checklists/m09-targets/m13-meta-target-lifetime.md#m13-ne01) 待证，M11／M12 支持不重计，正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m13-enabled-slots-next"></a>

**已交付（有限静态）：** [M09／M13 `CMetaRenderTarget` 启用槽查询与普通派发](../../checklists/m09-targets/m13-enabled-slots.md#m13-enabled-slots-evidence)先写并全文回读，再按[权威账](../../checklists/m09-targets/index.md#m13-local)一次结转。`FindFirstEnabledRT`、`ReadEnabledDisplays` 与共享槽合同的 `GetType`、`SetClearTypeHint`、`GetNumQueuedPresents`、`HasEnabledDeviceIndex` 逐键存证；[M13-NE02](../../checklists/m09-targets/m13-enabled-slots.md#m13-ne02) 待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m13-layer-dispatch-next"></a>

**已交付（有限静态）：** [M09／M13 层派发三定义](../../checklists/m09-targets/m13-layer-dispatch.md#m13-layer-dispatch-evidence)全文回读后按[权威账](../../checklists/m09-targets/index.md#m13-local)一次结转 **+3 已定位／+3 Reviewed**；组局部 **13／13**，M09 有限账面 **122／122**。[M13-NE03](../../checklists/m09-targets/m13-layer-dispatch.md#m13-ne03) 待证，正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m13-3d-dispatch-next"></a>

**已交付（有限静态）：** [M09／M13 3D 开始／结束派发](../../checklists/m09-targets/m13-3d-dispatch.md#m13-3d-dispatch-evidence)先写并全文回读，再按[权威账](../../checklists/m09-targets/index.md#m13-local)一次结转。[M13-NE04](../../checklists/m09-targets/m13-3d-dispatch.md#m13-ne04) 保留生产绑定及兼容验收待证；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m13-clear-next"></a>

**已交付（有限静态）：** [M09／M13 清空、有效边界与普通 2D 绘制派发](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-drawing-evidence)逐键写入并全文回读，按[权威账](../../checklists/m09-targets/index.md#m13-local)一次结转；[M13-NE05](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-ne05) 待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m13-compose-effect-next"></a>

**已交付（有限静态）：** [M09／M13 共享槽上下文续批](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)先核两物理文件与原 21 键的差集，再将 `ComposeEffect`、`DrawMesh3D`、`DrawVideo` 及共用诊断辅助定义合包，写入现有实证页并全文回读。[权威账](../../checklists/m09-targets/index.md#m13-local)一次结转 **+4 已定位／+4 Reviewed**，M13 局部 **25／25**，M09 有限账面 **134／134**。[M13-NE06](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-ne06) 待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m13-interface-device-tail-next"></a>

**已交付（有限静态）：** [M09／M13 接口识别与设备查询尾包](../../checklists/m09-targets/m13-interface-device-tail.md#m13-interface-device-tail-evidence)四键、双向差集及 [M13-NE07](../../checklists/m09-targets/m13-interface-device-tail.md#m13-ne07) 已回读。[权威账](../../checklists/m09-targets/index.md#m13-local)一次结转 **+4 已定位／+4 Reviewed**；M13 局部 **29／29**、两文件显式差集 **4 → 0**，M09 历史有限账面 **134／134 → 138／138**。待证保留，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m14-pch-first-next"></a>

**已交付（有限文本支持）：** [M09／M14 PCH 入口与聚合头](../../checklists/m09-targets/m14-meta-pch.md#m14-meta-pch-evidence)已落盘并全文回读；按[权威账](../../checklists/m09-targets/index.md#m14-local)一次结转 **1 个支持包／2 个既有物理键**，方法净增 **0／0**。实际绑定仍待证；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m14-pch-binding-next"></a>

**已交付（有限文本支持）：** [M09／M14 PCH 项目声明与直接消费者配置接缝](../../checklists/m09-targets/m14-meta-pch.md#m14-pch-config-evidence)补记原包，六个使用项与同目录字面包含双向无差，原支持及方法不重计。实际配置、产物及绑定留 [M14-NE01](../../checklists/m09-targets/m14-meta-pch.md#m14-ne01) 待证；正式门不动。

<a id="m09-m01-hwnd-contract-next"></a>

**已交付（有限静态）：** [M09／M01（D 域）HWND 关联初态与创建接缝](../../checklists/m09-targets/checklist-001.md#m01-hwnd-creation-static)五键已回读，按 [M09 权威账](../../checklists/m09-targets/index.md#m01-local)一次结转。外组创建回链不计定义，正式门不动。

<a id="m09-m01-position-size-next"></a>

**已交付（有限静态）：** [M09／M01 HWND 位置／尺寸变更职责](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-position-size-evidence)已全文回读，并按[原组四条签名](../../checklists/m09-targets/checklist-001.md#m01-position-size-next)及[权威账](../../checklists/m09-targets/index.md#m01-local)一次结转。[M01-NE01](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-position-size-ne01) 待证，正式门不动。

<a id="m09-m01-invalid-regions-next"></a>

**已交付（有限静态）：** [M09／M01 HWND 失效区导出](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-invalid-regions-evidence)逐键落盘并回读。按[组内签名](../../checklists/m09-targets/checklist-001.md#m01-invalid-regions-reviewed)及[权威账](../../checklists/m09-targets/index.md#m01-local)一次结转；同次失效生命周期与直接轻量定义只保留接缝证据，不重计。[M01-NE02](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-ne02) 待证，正式门不动。

<a id="m09-m01-hwnd-present-next"></a>

**已交付（有限静态）：** [M09／M01 HWND 呈现入口及同次显示状态收尾](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-hwnd-present-evidence)已全文回读；仅 [M01a:1110](../../checklists/m09-targets/checklist-001.md#m01-hwnd-present-reviewed) 按[权威账](../../checklists/m09-targets/index.md#m01-local)一次结转，直接交接与旧键不重计。[M01-NE03](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-ne03) 待证，正式门不动。

<a id="m09-m01-hwnd-present-properties-next"></a>

**已交付（有限静态）：** [窗口呈现属性、状态与边界五键](../../checklists/m09-targets/m01-hwnd-position-size.md#hwnd-present-properties-evidence)及原组签名已回读；按 [M01 两键](../../checklists/m09-targets/index.md#m01-local)及 [M02 三键](../../checklists/m09-targets/index.md#m02-local)的既有结转，M09 有限账面 **149／149 → 154／154**，本次同步不重计。[生产绑定及验收](../../checklists/m09-targets/m01-hwnd-position-size.md#hwnd-present-properties-ne)仍待证，正式门不动。

<a id="m09-m02-frame-pacing-next"></a>

**已交付（有限静态）：** M09／D／M02 [呈现节奏三键](../../checklists/m09-targets/m02-frame-pacing.md#m02-frame-pacing-evidence)：`WaitForVBlank`、`AdvanceFrame`、`GetNumQueuedPresents`。先写逐键证据并全文回读，再同步[原组签名](../../checklists/m09-targets/checklist-001.md#m02-frame-pacing-reviewed)，按[权威账](../../checklists/m09-targets/index.md#m02-local)一次结转并回读。旧属性五键不重计，[节奏待证](../../checklists/m09-targets/m02-frame-pacing.md#m02-frame-pacing-ne)保留，正式门不动。

<a id="m09-m02-scroll-next"></a>

**已交付（有限静态）：** M09／D／M02 [滚动判断与派发](../../checklists/m09-targets/m02-scroll-dispatch.md#m02-scroll-evidence)连同同窗薄入口 `Invalidate` 三键已逐签落盘并全文回读，按[原组签名](../../checklists/m09-targets/checklist-001.md#m02-scroll-reviewed)及[权威账](../../checklists/m09-targets/index.md#m02-local)一次结转。旧属性、呈现节奏及显示槽支持不重计；[本批待证](../../checklists/m09-targets/m02-scroll-dispatch.md#m02-scroll-ne)留原归属，正式门不动。

<a id="m09-m02-intermediate-bitmap-next"></a>

**已交付（有限静态）：** M09／D／M02 [中间位图目标、对象接口与所有权七键](../../checklists/m09-targets/m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-evidence)，含 `CreateRenderTargetBitmap`、工厂及初始化、单槽选择、构析与接口识别。先全文回读证据，再核[组内签名](../../checklists/m09-targets/checklist-001.md#m02-bitmap-ownership-reviewed)，按[权威账](../../checklists/m09-targets/index.md#m02-local)一次结转并回读；旧键、宏支持及外组交接不重计。[生产绑定及验收](../../checklists/m09-targets/m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-ne)保留待证，正式门不动。

<a id="m09-m02-render-present-next"></a>

**已交付（有限静态）：** M09／D／M02 [普通渲染与呈现派发](../../checklists/m09-targets/m02-render-present.md#m02-render-present-evidence)四键 `Clear`、`Begin3D`、`End3D`、`Present` 已逐键落盘及全文回读，按[原组签名](../../checklists/m09-targets/checklist-001.md#m02-render-present-reviewed)和[权威账](../../checklists/m09-targets/index.md#m02-local)仅一次结转。生产绑定与验收保留待证，正式门不动。

<a id="m09-m02-dbg-drawing-next"></a>

**已交付（有限静态）：** M09／D／M02 [五个 `#if DBG` 绘制转发](../../checklists/m09-targets/m02-dbg-drawing.md#m02-dbg-drawing-evidence)已全文回读；`M02a:{982,1009,1040,1074,1095}` 的[原组签名](../../checklists/m09-targets/checklist-001.md#m02-dbg-drawing-reviewed)与[权威账](../../checklists/m09-targets/index.md#m02-local)已同步并回读，一次结转使 M09 **171／171 → 176／176**。显式定义局部差集归零不等于正式覆盖；[生产绑定与验收](../../checklists/m09-targets/m02-dbg-drawing.md#m02-dbg-drawing-ne)仍待证。

<a id="m09-m03-dummy-identity-next"></a>

**已交付（有限静态）：** M09／I／M03 [静态 dummy 的构造、接口身份与引用](../../checklists/m09-targets/m03-dummy.md#m03-dummy-identity-evidence)四键已全文回读，按[原组签名](../../checklists/m09-targets/checklist-001.md#m03-dummy-identity-reviewed)与[权威账](../../checklists/m09-targets/index.md#m03-local)一次结转 **176／176 → 180／180**。M02 待证留原归属；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m03-dummy-contract-next"></a>

**已交付（有限静态）：** M09／I／M03 [普通 dummy 39 键](../../checklists/m09-targets/m03-dummy.md#m03-dummy-contract-evidence)先全文回读，后按[原组逐键框](../../checklists/m09-targets/checklist-001.md#m03-dummy-contract-reviewed)与[权威账](../../checklists/m09-targets/index.md#m03-local)一次结转。M03 **44 已定位／43 Reviewed**，M09 **220／219**；`M03a:387` 仅计定位，[诊断与支持](../../checklists/m09-targets/m03-dummy.md#m03-dummy-remainder)及[生产绑定与验收](../../checklists/m09-targets/m03-dummy.md#m03-dummy-ne)留 M03 待证，不单派。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m04-meta-aggregation-next"></a>

**已交付（有限静态支持）：** [M09／A／M04 聚合、可见性及直接消费者](../../checklists/m09-targets/m04-meta-aggregation.md#m04-meta-aggregation-evidence)既有证据先全文回读、不覆盖，按[原组](../../checklists/m09-targets/checklist-001.md#m04-task)及[权威账](../../checklists/m09-targets/index.md#m04-local)一次结转 1 个支持包／1 个既有物理键；方法净增 **0／0**，M09 仍 **220／219**。[M04-NE01](../../checklists/m09-targets/m04-meta-aggregation.md#m04-ne01)与 M03 待证各留原归属；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-m05-meta-project-next"></a>

**已交付（有限静态支持）：** [M09／A／M05 项目文本简表](../../checklists/m09-targets/m05-meta-project.md#m05-meta-project-evidence)已全文回读，[原组简表](../../checklists/m09-targets/checklist-001.md#m05-task)与[权威账](../../checklists/m09-targets/index.md#m05-local)一次结转并回读：**1 个支持包／1 个既有物理键**，方法净增 **0／0**，M09 仍 **220／219**。[M05-NE01](../../checklists/m09-targets/m05-meta-project.md#m05-ne01) 留原归属；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m09-t06-targets-aggregation-next"></a>

**已交付（有限静态支持）：** [M09／A／T06 聚合头与 T07 项目文本](../../checklists/m09-targets/t06-t07-targets-text-support.md)已全文回读；[两个原组](../../checklists/m09-targets/checklist-001.md#t06-t07-text-support)及[权威账](../../checklists/m09-targets/index.md#t06-t07-local)已一次结转并回读：**1 个支持包／2 个既有物理键**，各留原组；方法净增 **0／0**，历史有限账面仍 **220／219**。两组待证不关闭，不推配置求值、生产绑定或产物。

**21 组轻量交付差集（非正式覆盖）：** [原队列](../../plans/m09-targets/queue-001.md#L12-L32)对照 [M09 权威账](../../checklists/m09-targets/index.md)。有限方法交付：T01、T02、T04、T05、M01–M03、M06–M13（15 组）；有限支持交付：T03、T06、T07、M04、M05、M14（6 组）。两集合不交叠，并集等于原 21 组；**没有尚无有限交付的实施组**。本次只核组级交付存在性，不核全量签名、不重算历史账、不清除组内差集或待证。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。

<a id="m09-module-reconciliation-next"></a>

**已交付（仅文档对账）：** [M09 对账证据](../../checklists/m09-targets/module-reconciliation.md)与[模块权威账](../../checklists/m09-targets/index.md#module-reconciliation)对齐 21 组／33 文件的有限交付。`CAdjustObject` 八条既有勾选历史少入一条，只校正账面 **220／219 → 221／220**（+1 已定位／+1 有限静态 Reviewed），不新增审查；`M03a:387` 已含在定位数内，未勾，原 `NeedsEvidence` 不拆派。完整方法分母仍 `Unknown / MethodInventoryIncomplete`；组、子域、模块和全局正式门均不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a01-abi-first-next"></a>

**已交付（有限静态）：** [M10／A01 接口身份第一包](../../checklists/m10-abi/a01-interface-identity.md#a01-identity-evidence) 已先写并全文回读，再同步[逐签名框及未审留账](../../checklists/m10-abi/checklist-001.md#a01-identity-reviewed)与[模块权威账](../../checklists/m10-abi/index.md#a01-local)。[A01-NE01](../../checklists/m10-abi/a01-interface-identity.md#a01-ne01) 留原归属；M09 待证不动。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A01 `CMILObject` 常规 COM 引用与生灭](../../checklists/m10-abi/a01-com-lifetime.md#a01-com-lifetime-evidence)已全文回读；`AddRef`／`Release` 与同一职责的构造／析构合并，在[独立签名账](../../checklists/m10-abi/checklist-001.md#a01-com-lifetime-reviewed)和[模块权威账](../../checklists/m10-abi/index.md#a01-local)一次结转，既有接口身份项不重计。共享实现只作支持边，[A01-NE01](../../checklists/m10-abi/a01-interface-identity.md#a01-ne01)仍待证；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a01-local-template-next"></a>

**已交付（有限静态）：** [M10／A01 `LocalMILObject<MILObject>` 局部寿命与 COM 接口](../../checklists/m10-abi/a01-com-lifetime.md#a01-local-template-evidence)与同合同声明／宏尾项已在原证据账落盘并回读，按[独立签名框](../../checklists/m10-abi/checklist-001.md#a01-local-template-reviewed)与[权威账](../../checklists/m10-abi/index.md#a01-local)一次结转。既有六键不重计，支持尾项不增方法数；实例与生产闭包不推定已审，[A01-NE01](../../checklists/m10-abi/a01-interface-identity.md#a01-ne01)留原组。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a02-basebrushes-next"></a>

**已交付（有限静态）：** [M10／A／A02-P01 基础表示](../../checklists/m10-abi/a02-basebrushes-inventory.md#a02-p01-evidence)已全文分段回读；仅 `A02b:33,38` 结转[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p01-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)，不重计已定位值。支持项不增定义，[生产绑定与 ABI](../../checklists/m10-abi/a02-basebrushes-inventory.md#a02-p01-ne01)仍待证。A02 保持 `PendingExpansion`，不拆派 A01 待证；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P02 渐变数据表示、读视图与清空](../../checklists/m10-abi/a02-basebrushes-inventory.md#a02-p02-evidence)先落盘并全文回读；仅 `A02b:86,91,96,101` 一次结转[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p02-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)，不重计已定位。 [读视图、清空的生产绑定及 ABI](../../checklists/m10-abi/a02-basebrushes-inventory.md#a02-p02-ne01)留原组待证，不推定缺实现。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P03 等距停靠点数据设置与失败清空](../../checklists/m10-abi/a02-p03-set-colors.md#a02-p03-evidence)先落盘并全文回读；仅 `A02a:33` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p03-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+1 有限静态 Reviewed**，A02 **23／7**，M10 **35／19**。共享边只回链，[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p03-set-colors.md#a02-p03-ne01)留原组待证，不判缺实现。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P04 单停靠点数据追加与失败清空](../../checklists/m10-abi/a02-p04-add-color-with-position.md#a02-p04-evidence)先落盘并全文回读；仅 `A02a:111` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p04-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+1 有限静态 Reviewed**，A02 **23／8**，M10 **35／20**。共享证据只回链，[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p04-add-color-with-position.md#a02-p04-ne01)留原组待证，不判缺实现。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P05 渐变数据复制与失败清空](../../checklists/m10-abi/a02-p05-copy-from.md#a02-p05-evidence)先落盘并全文回读；仅 `A02a:152` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p05-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+1 有限静态 Reviewed**，A02 **23／9**，M10 **35／21**。共享边只回链，[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p05-copy-from.md#a02-p05-ne01)留原组待证，不判缺实现。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P06 渐变数据透明度](../../checklists/m10-abi/a02-p06-apply-opacity.md#a02-p06-evidence)先落盘并全文回读；仅 `A02a:190` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p06-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+1 有限静态 Reviewed**，A02 **23／10**，M10 **35／22**。共享边只回链，[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p06-apply-opacity.md#a02-p06-ne01)留原组待证，不判缺实现。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P07 渐变画刷插值、环绕及唯一性属性族](../../checklists/m10-abi/a02-p07-gradient-properties.md#a02-p07-evidence)先落盘并全文回读；仅 `A02a:257,278,439`、`A02b:165,200` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p07-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+5 有限静态 Reviewed**，A02 **23／15**，M10 **35／27**。共享边只回链，[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p07-gradient-properties.md#a02-p07-ne01)留原组待证，不判缺实现。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P08 渐变几何端点与平铺查询](../../checklists/m10-abi/a02-p08-gradient-endpoints-tiling.md#a02-p08-evidence)先落盘并全文分段回读；仅 `A02a:340,360`、`A02b:147`（仅 `DBG`）按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p08-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+3 有限静态 Reviewed**，A02 **23／18**，M10 **35／30**。P01 只回链，[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p08-gradient-endpoints-tiling.md#a02-p08-ne01)留原组待证，不判缺实现。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P09 画刷颜色数据访问](../../checklists/m10-abi/a02-p09-color-data-view.md#a02-p09-evidence)先落盘并全文分段回读；仅 `A02b:203` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p09-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+1 有限静态 Reviewed**，A02 **23／19**，M10 **35／31**。既有支持只回链，[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p09-color-data-view.md#a02-p09-ne01)留原组待证。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P10 画刷设置颜色入口](../../checklists/m10-abi/a02-p10-brush-set-colors.md#a02-p10-evidence)先落盘并全文回读；仅 `A02a:379` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p10-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+1 有限静态 Reviewed**，A02 **23／20**，M10 **35／32**。P03 只回链，不重审；[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p10-brush-set-colors.md#a02-p10-ne01)留原组待证。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P11 画刷追加颜色入口](../../checklists/m10-abi/a02-p11-brush-add-color-with-position.md#a02-p11-evidence)先落盘并全文回读；仅 `A02a:411` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p11-reviewed)与[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+1 有限静态 Reviewed**，A02 **23／21**，M10 **35／33**。P04 只回链，不重审；[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a02-p11-brush-add-color-with-position.md#a02-p11-ne01)留原组待证。A02 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A02-P12 基础梯度画刷构造与析构](../../checklists/m10-abi/a02-p12-gradient-lifetime.md#a02-p12-evidence)先落盘并全文回读；仅 `A02a:225,245` 按[原组逐签名框](../../checklists/m10-abi/checklist-001.md#a02-p12-reviewed)和[M10 权威账](../../checklists/m10-abi/index.md#a02-local)一次结转 **+0 已定位／+2 有限静态 Reviewed**。基类及成员寿命仅作支持。[仅文档对账](../../checklists/m10-abi/index.md#a02-finite-reconciliation)：P01–P12 **12／12** 有限批、**23／23** 显式定义（13 CPP＋10 头，含 1 个 DBG 条件体），重复和双向差集均为 0；A02 **23／23**，M10 **35／35**。有限批完成不等于正式闭包，A02 仍 `PendingExpansion`；[各项待证](../../checklists/m10-abi/index.md#a02-finite-reconciliation)留原归属。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-solid-next"></a>

**已交付（仅启动盘点，非静态 Reviewed）：** 已按[原队列 A03](../../plans/m10-abi/queue-001.md#L14)将 [CMILBrushSolid 首片证据](../../checklists/m10-abi/a03-solid-inventory.md#a03-solid-inventory)先落盘并分段全文回读，再同步[原签名账](../../checklists/m10-abi/checklist-001.md#a03-task)与[M10 权威账](../../checklists/m10-abi/index.md#a03-local)。余窗未盘点，[A03-NE01](../../checklists/m10-abi/a03-solid-inventory.md#a03-solid-support)留原组。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A03-P01 `CMILBrushSolid` 创建与生灭](../../checklists/m10-abi/a03-p01-create-lifetime.md#a03-p01-evidence)先落盘并全文回读，仅 `A03a:35,40,44`、`A03b:40` 按[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p01-create-lifetime)与[M10 权威账](../../checklists/m10-abi/index.md#a03-local)一次结转；宏和基类只作支持、不重计。[P01 待证](../../checklists/m10-abi/a03-p01-create-lifetime.md#a03-p01-ne01)留 A03-NE01 原归属。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A03-P02 `CMILBrushSolid` 颜色、alpha 与类型](../../checklists/m10-abi/a03-p02-color-alpha-type.md#a03-p02-evidence)先落盘并分段全文回读，仅 `A03a:95,103,111`、`A03b:67,72` 按[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p02-color-alpha-type)与[M10 权威账](../../checklists/m10-abi/index.md#a03-local)一次结转 **+0 已定位／+5 有限静态 Reviewed**；A03 **19／9**（首片未审 **10**），M10 **54／44**。P01 与既有支持只回链；[候选映射、生产绑定及 ABI](../../checklists/m10-abi/a03-p02-color-alpha-type.md#a03-p02-ne01)仍留 A03-NE01。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A03-P03 `CMILBrushSolid` COM 身份与引用](../../checklists/m10-abi/a03-p03-com-identity-ref.md#a03-p03-evidence)先落盘并全文回读，仅 `A03a:131` `HrFindInterface` 与 `A03b:63` 的 `AddRef`、`Release`、`QueryInterface` 三个独立宏体按[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p03-com-identity-ref)与[M10 权威账](../../checklists/m10-abi/index.md#a03-local)一次结转 **+0 已定位／+4 有限静态 Reviewed**；A03 **19／13**（首片未审 **6**），M10 **54／48**。共享支持仅回链；[P03 待证边界](../../checklists/m10-abi/a03-p03-com-identity-ref.md#a03-p03-ne01)留 A03-NE01。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A03-P04 `CMILBrushSolid` 常规分配与释放](../../checklists/m10-abi/a03-p04-ordinary-allocation.md#a03-p04-evidence)先落盘并分段全文回读，仅 `A03b:59` 的四个常规分配／释放签名按[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p04-ordinary-allocation)与[M10 权威账](../../checklists/m10-abi/index.md#a03-local)一次结转 **+0 已定位／+4 有限静态 Reviewed**；A03 **19／17**（首片未审 **2**），M10 **54／52**。共享堆、计量与诊断只作支持；[P04 待证边界](../../checklists/m10-abi/a03-p04-ordinary-allocation.md#a03-p04-ne01)留 A03-NE01。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** [M10／A／A03-P05 `CMILBrushSolid` placement 分配与释放](../../checklists/m10-abi/a03-p05-placement.md#a03-p05-evidence)先落盘并分段全文回读，仅 `A03b:59` 的两个 placement 重载按[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p05-placement)及[M10 权威账](../../checklists/m10-abi/index.md#a03-local)一次结转 **+0 已定位／+2 有限静态 Reviewed**。[Solid 首片仅文档对账](../../checklists/m10-abi/index.md#a03-solid-finite-reconciliation)：**5／5** 有限批、**19／19** 互异键，重复与双向差集均为 0；A03 **19／19**（首片未审 **0**），M10 **54／54**。[P05 待证](../../checklists/m10-abi/a03-p05-placement.md#a03-p05-ne01)留 A03-NE01。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-first-window"></a>

**已交付（第一窗盘点＋P06 有限静态）：** [证据](../../checklists/m10-abi/a03-p06-bitmap-lifetime.md#a03-remainder-first-window)先落盘并全文回读；仅盘点 `A03a:151–250`、`A03b:89–160`，按[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p06-bitmap-lifetime)与[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转 **+16 已定位／+3 有限静态 Reviewed**。Reviewed 仅 `A03a:155,171,176`；线性 12 键、径向 1 键仅定位，切断体与 Solid 不重计。A03 **35／22**，M10 **70／57**；[待证](../../checklists/m10-abi/a03-p06-bitmap-lifetime.md#a03-p06-ne01)留 A03-NE01。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-next"></a>

**已交付（仅盘点）：** [A03 余片第二窗证据](../../checklists/m10-abi/a03-p06-bitmap-lifetime.md#a03-remainder-second-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-second-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读 `A03a:251–350`、`A03b:161–230`，仅回接 `A03a:234–250`、`A03b:149–160`。位图切断体已闭合，径向类旧 `Create` 不重计；`BitmapToXSpaceTransform` 仍跨界。本窗不标审，累计以权威账为准；既有待证和正式门不动。

<a id="m10-a03-remainder-third-next"></a>

**已交付（仅盘点）：** [A03 余片第三窗证据](../../checklists/m10-abi/a03-remainder-third-window.md#a03-remainder-third-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-third-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读 `A03a:351–450`、`A03b:231–300`，仅回接 `A03b:226–230`；**+16 已定位（7 显式＋9 宏体）／+0 有限静态 Reviewed**。窗末 DBG 方法不计，位图类余部待接；A03 **68／22**（已定位未审 **46**），M10 **103／57**。A03-NE01 留原组，A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-fourth-next"></a>

**已交付（仅盘点）：** [A03 余片第四窗证据](../../checklists/m10-abi/a03-remainder-fourth-window.md#a03-remainder-fourth-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-fourth-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读 `A03a:451–550`、`A03b:301–370`，仅回接 `A03a:447–450`；**+6 已定位（3 CPP＋3 头，含 1 个已闭合 `DBG` 条件键）／+0 有限静态 Reviewed**。仅声明和窗末注释线索不计，位图类余部待接。A03 **74／22**（已定位未审 **52**），M10 **109／57**；A03-NE01 留原组，A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-fifth-next"></a>

**已交付（仅盘点）：** [A03 余片第五窗证据](../../checklists/m10-abi/a03-remainder-fifth-window.md#a03-remainder-fifth-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-fifth-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读 `A03a:551–650`、`A03b:371–440`，仅回接 `A03a:549–550`；**+8 已定位（2 CPP＋6 头）／+0 有限静态 Reviewed**。未闭合的 `Initialize` 不计，位图类余部待接。A03 **82／22**（已定位未审 **60**），M10 **117／57**；A03-NE01 留原组，A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-sixth-next"></a>

**已交付（仅盘点）：** [A03 余片第六窗证据](../../checklists/m10-abi/a03-remainder-sixth-window.md#a03-remainder-sixth-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-sixth-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读 `A03a:651–750`、`A03b:441–510`，仅回接 `A03a:617–650`；**+7 已定位（6 CPP＋1 头）／+0 有限静态 Reviewed**。`Initialize` 本窗闭合才计，着色器 `Create` 的截断声明不计。A03 **89／22**（已定位未审 **67**），M10 **124／57**；A03-NE01 留原组，A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-seventh-next"></a>

**已交付（仅盘点）：** [A03 余片第七窗证据](../../checklists/m10-abi/a03-remainder-seventh-window.md#a03-remainder-seventh-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-seventh-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读 `A03a:751–850`、`A03b:511–559`，仅回接 `A03b:510`；**+15 已定位（6 显式＋9 宏体）／+0 有限静态 Reviewed**。径向 factory `Create` 未闭合、着色器 `Create` 仅声明，均不计；头文件已读至末行。A03 **104／22**（已定位未审 **82**），M10 **139／57**；A03-NE01 留原组，A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-eighth-next"></a>

**已交付（仅盘点）：** [A03 余片第八窗证据](../../checklists/m10-abi/a03-remainder-eighth-window.md#a03-remainder-eighth-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-eighth-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读仅 `A03a:851–950`，仅回接 `A03a:843–850`；`A03b` 无新读。**+4 已定位（4 CPP 显式体）／+0 有限静态 Reviewed**；径向 factory `Create` 本窗闭合才计，配对声明不另计。A03 **108／22**（已定位未审 **86**），M10 **143／57**；A03-NE01 留原组，A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-ninth-next"></a>

**已交付（仅盘点）：** [A03 余片第九窗证据](../../checklists/m10-abi/a03-remainder-ninth-window.md#a03-remainder-ninth-window)已落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-ninth-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读仅 `A03a:951–1050`，无回接，`A03b` 无新读。**+5 已定位（5 CPP 显式体）／+0 有限静态 Reviewed**；窗末未闭合的 `HrFindInterface` 不计。A03 **113／22**（已定位未审 **91**），M10 **148／57**；A03-NE01 留原组，A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-remainder-tenth-next"></a>

**已交付（仅盘点与定位对账）：** [A03 余片第十窗证据](../../checklists/m10-abi/a03-remainder-tenth-window.md#a03-remainder-tenth-window)已先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-remainder-tenth-window-located)和[M10 权威账](../../checklists/m10-abi/index.md#a03-remainder-local)一次结转。新读 `A03a:1051–1081`，仅回接 `A03a:1043–1050`；`A03b` 无新读，两文件既定盘点窗已读至末行。**+2 已定位／+0 有限静态 Reviewed**（`HrFindInterface`、`PreparePass`）。[去重对账](../../checklists/m10-abi/a03-remainder-tenth-window.md#a03-located-reconciliation)：A03 **115／22**（未审 **93**，重复与双向差集均为 **0**），M10 **150／57**。A03-NE01 留原组，A03 仍 `PendingExpansion`；完整分母仍 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p07-next"></a>

**已交付（有限静态）：** [A03-P07 位图画刷平铺与环绕](../../checklists/m10-abi/a03-p07-bitmap-tiling-wrap.md#a03-p07-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p07-bitmap-tiling-wrap)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p07-local)一次结转。仅 `A03a:234–254,489–525,527–547`、`A03b:385–388`，**+0 已定位／+4 有限静态 Reviewed**；A03 **115／26**（未审 **89**），M10 **150／61**。共享支持只回链，[P07 待证](../../checklists/m10-abi/a03-p07-bitmap-tiling-wrap.md#a03-p07-ne01)留 A03-NE01。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p08-next"></a>

**已交付（有限静态）：** [A03-P08 位图源引用读写](../../checklists/m10-abi/a03-p08-bitmap-source.md#a03-p08-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p08-bitmap-source)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p08-local)一次结转。仅 `A03a:260–272` `SetBitmap`、`A03a:274–302` `GetBitmap`，配对限 `A03b:302–304,306–308`。**+0 已定位／+2 有限静态 Reviewed**；A03 **115／28**（未审 **87**），M10 **150／63**。[P08 待证](../../checklists/m10-abi/a03-p08-bitmap-source.md#a03-p08-ne01)留 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p09-next"></a>

**已交付（有限静态）：** [A03-P09 位图空间变换](../../checklists/m10-abi/a03-p09-bitmap-transform.md#a03-p09-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p09-bitmap-transform)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p09-local)一次结转。仅 `A03a:313–350,361–384,400–409`，配对限 `A03b:320–324,326–329,331–333`。**+0 已定位／+3 有限静态 Reviewed**；A03 **115／31**（未审 **84**），M10 **150／66**。DBG 辅助体仅回链，[P09 待证](../../checklists/m10-abi/a03-p09-bitmap-transform.md#a03-p09-ne01)留 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p10-next"></a>

**已交付（有限静态）：** [A03-P10 位图源裁剪](../../checklists/m10-abi/a03-p10-bitmap-source-clip.md#a03-p10-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p10-bitmap-source-clip)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p10-local)一次结转。仅 `A03a:421–445,557–602` 与 `A03b:345–350,352–356,358–364`，配对限 `A03b:337–343,366–369`。**+0 已定位／+5 有限静态 Reviewed**（2 CPP＋3 头）；A03 **115／36**（未审 **79**），M10 **150／71**。P09 与 DBG 辅助体仅回链，[P10 待证](../../checklists/m10-abi/a03-p10-bitmap-source-clip.md#a03-p10-ne01)留 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p11-next"></a>

**已交付（有限静态）：** [A03-P11 位图纹理直接访问与唯一性令牌](../../checklists/m10-abi/a03-p11-bitmap-texture-access.md#a03-p11-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p11-bitmap-texture-access)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p11-local)一次结转。仅 `A03a:604–610`、`A03b:372–375,378–382` 三个既有键，`A03b:282–284` 仅配对。**+0 已定位／+3 有限静态 Reviewed**（1 CPP＋2 头）；A03 **115／39**（未审 **76**），M10 **150／74**。共享支持与候选不计，[P11 待证](../../checklists/m10-abi/a03-p11-bitmap-texture-access.md#a03-p11-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p12-next"></a>

**已交付（有限静态）：** [A03-P12 位图边色与透明度](../../checklists/m10-abi/a03-p12-bitmap-border-opacity.md#a03-p12-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p12-bitmap-border-opacity)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p12-local)一次结转。仅 `A03b:391–394,396–399,401–404` 三个既有键，**+0 已定位／+3 有限静态 Reviewed**（3 头）；A03 **115／42**（未审 **73**），M10 **150／77**。成员、支持与候选不计，[P12 待证](../../checklists/m10-abi/a03-p12-bitmap-border-opacity.md#a03-p12-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p13-next"></a>

**已交付（有限静态）：** [A03-P13 位图局部 setter 包装](../../checklists/m10-abi/a03-p13-bitmap-local-setter.md#a03-p13-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p13-bitmap-local-setter)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p13-local)一次结转。仅 `A03b:463–478`、`A03a:617–657,659–663` 三个既有键，**+0 已定位／+3 有限静态 Reviewed**（2 CPP＋1 头）；A03 **115／45**（未审 **70**），M10 **150／80**。`A03b:480,484–491` 只配对，`DBG` 不拆键，支持与候选不计。[P13 待证](../../checklists/m10-abi/a03-p13-bitmap-local-setter.md#a03-p13-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p14-next"></a>

**已交付（有限静态）：** [A03-P14 位图接口查找](../../checklists/m10-abi/a03-p14-bitmap-interface.md#a03-p14-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p14-bitmap-interface)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p14-local)一次结转。仅 `A03a:669–681` `CMILBrushBitmap::HrFindInterface` 一个既有键，**+0 已定位／+1 有限静态 Reviewed**；A03 **115／46**（未审 **69**），M10 **150／81**。`A03b:279` 只配对，三个转发体不计。[P14 待证](../../checklists/m10-abi/a03-p14-bitmap-interface.md#a03-p14-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p15-next"></a>

**已交付（有限静态）：** [A03-P15 线性渐变画刷生命周期](../../checklists/m10-abi/a03-p15-linear-lifetime.md#a03-p15-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p15-linear-lifetime)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p15-local)一次结转。仅 `A03a:694–697,706–708,717–749` 三个既有键，**+0 已定位／+3 有限静态 Reviewed**（3 CPP）；A03 **115／49**（未审 **66**），M10 **150／84**。配对声明和无 factory 转发重载不计。[P15 待证](../../checklists/m10-abi/a03-p15-linear-lifetime.md#a03-p15-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p16-next"></a>

**已交付（有限静态）：** [A03-P16 线性渐变端点写入](../../checklists/m10-abi/a03-p16-linear-line-points.md#a03-p16-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p16-linear-line-points)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p16-local)一次结转。仅 `A03a:761–776`，**+0 已定位／+1 有限静态 Reviewed**；A03 **115／50**（未审 **65**），M10 **150／85**。配对与 A02 setter 不计。[P16 待证](../../checklists/m10-abi/a03-p16-linear-line-points.md#a03-p16-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p17-next"></a>

**已交付（有限静态）：** [A03-P17 线性渐变接口查找](../../checklists/m10-abi/a03-p17-linear-interface.md#a03-p17-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p17-linear-interface)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p17-local)一次结转。仅 `A03a:786–806`，**+0 已定位／+1 有限静态 Reviewed**；A03 **115／51**（未审 **64**），M10 **150／86**。配对、转发体、基类和共享查询不计。[P17 待证](../../checklists/m10-abi/a03-p17-linear-interface.md#a03-p17-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p18-next"></a>

**已交付（有限静态）：** [A03-P18 线性渐变分类查询](../../checklists/m10-abi/a03-p18-linear-type.md#a03-p18-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p18-linear-type)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p18-local)一次结转。仅 `A03b:126–129,139`，**+0 已定位／+2 有限静态 Reviewed**；A03 **115／53**（未审 **62**），M10 **150／88**。基类声明、创建包装和宏体不计。[P18 待证](../../checklists/m10-abi/a03-p18-linear-type.md#a03-p18-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p19-next"></a>

**已交付（有限静态）：** [A03-P19 线性渐变无 factory 创建包装](../../checklists/m10-abi/a03-p19-linear-create-wrapper.md#a03-p19-evidence)先落盘并全文回读，再与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p19-linear-create-wrapper)和[M10 权威账](../../checklists/m10-abi/index.md#a03-p19-local)一次结转。仅 `A03b:102–106`，**+0 已定位／+1 有限静态 Reviewed**；A03 **115／54**（未审 **61**），M10 **150／89**。双参重载只回链，宏不计。[P19 待证](../../checklists/m10-abi/a03-p19-linear-create-wrapper.md#a03-p19-ne01)留原 A03-NE01；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a03-p20-next"></a>

**已交付（有限静态）：** [A03-P20 线性渐变 COM 转发](../../checklists/m10-abi/a03-p20-linear-com-forwarders.md#a03-p20-evidence)全文回读后与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p20-linear-com-forwarders)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p20-local)一次结转。`A03b:122` 三键，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／57**（未审 **58**），M10 **150／92**。支持只回链，待证留 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p21-next"></a>

**已交付（有限静态）：** [A03-P21 径向渐变生命周期](../../checklists/m10-abi/a03-p21-radial-lifetime.md#a03-p21-evidence)全文回读后与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p21-radial-lifetime)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p21-local)一次结转。`A03a:819–823,832–834,843–875`，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／60**（未审 **55**），M10 **150／95**；声明及支持不计，待证留 A03-NE01。`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p22-next"></a>

**已交付（有限静态）：** [A03-P22 径向渐变原点读写](../../checklists/m10-abi/a03-p22-radial-origin.md#a03-p22-evidence)全文回读后与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p22-radial-origin)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p22-local)一次结转。`A03a:887–903,905–920`，**+0 已定位／+2 有限静态 Reviewed**；A03 **115／62**（未审 **53**），M10 **150／97**；声明、访问器见证和共享支持不计，待证留原 A03-NE01。`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p23-next"></a>

**已交付（有限静态）：** [A03-P23 径向渐变接口查找](../../checklists/m10-abi/a03-p23-radial-interface.md#a03-p23-evidence)全文回读后与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p23-radial-interface)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p23-local)一次结转。`A03a:930–950`，**+0 已定位／+1 有限静态 Reviewed**；A03 **115／63**（未审 **52**），M10 **150／98**。声明、转发体和共享支持不计，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p24-next"></a>

**已交付（有限静态）：** [A03-P24 径向渐变分类与中心访问](../../checklists/m10-abi/a03-p24-radial-getters.md#a03-p24-evidence)全文回读后与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p24-radial-getters)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p24-local)一次结转。`A03b:181–184,193,198,202`，**+0 已定位／+4 有限静态 Reviewed**；A03 **115／67**（未审 **48**），M10 **150／102**。读写边只回链，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p25-next"></a>

**已交付（有限静态）：** [A03-P25 径向渐变无 factory 创建包装](../../checklists/m10-abi/a03-p25-radial-create-wrapper.md#a03-p25-evidence)全文回读后与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p25-radial-create-wrapper)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p25-local)一次结转。`A03b:156–160`，**+0 已定位／+1 有限静态 Reviewed**；A03 **115／68**（未审 **47**），M10 **150／103**。有 factory 重载只回链，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p26-next"></a>

**已交付（有限静态）：** [A03-P26 径向渐变 COM 转发](../../checklists/m10-abi/a03-p26-radial-com-forwarders.md#a03-p26-evidence)全文回读后，与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p26-radial-com-forwarders)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p26-local)一次结转。`A03b:177` 三键，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／71**（未审 **44**），M10 **150／106**。共享支持与查找只回链，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p27-next"></a>

**已交付（有限静态）：** [A03-P27 位图创建包装与分类](../../checklists/m10-abi/a03-p27-bitmap-create-classification.md#a03-p27-evidence)全文回读后，与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p27-bitmap-create-classification)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p27-local)一次结转。`A03b:254–258,288–291,295–298`，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／74**（未审 **41**），M10 **150／109**。共享支持只回链，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p28-next"></a>

**已交付（有限静态）：** [A03-P28 位图 COM 转发](../../checklists/m10-abi/a03-p28-bitmap-com-forwarders.md#a03-p28-evidence)全文回读后，与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p28-bitmap-com-forwarders)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p28-local)一次结转。`A03b:279` 三键，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／77**（未审 **38**），M10 **150／112**。支持只回链，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p29-next"></a>

**已交付（有限静态）：** [A03-P29 着色器画刷分类](../../checklists/m10-abi/a03-p29-shader-classification.md#a03-p29-evidence)全文回读后，与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p29-shader-classification)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p29-local)一次结转。`A03b:542–545,547–550` 两键，**+0 已定位／+2 有限静态 Reviewed**；A03 **115／79**（未审 **36**），M10 **150／114**。既有证据只回链，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p30-next"></a>

**已交付（有限静态）：** [A03-P30 着色器画刷生命周期](../../checklists/m10-abi/a03-p30-shader-lifetime.md#a03-p30-evidence)全文回读后，与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p30-shader-lifetime)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p30-local)一次结转。`A03a:958–964,972–974,982–1002`，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／82**（未审 **33**），M10 **150／117**。支持只回链，待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p31-next"></a>

**已交付（有限静态）：** [A03-P31 着色器 pass 与采样变换](../../checklists/m10-abi/a03-p31-shader-transform.md#a03-p31-evidence)全文回读后，与[原签名账](../../checklists/m10-abi/checklist-001.md#a03-p31-shader-transform)、[M10 权威账](../../checklists/m10-abi/index.md#a03-p31-local)一次结转。`A03a:1011–1019,1029–1035`，**+0 已定位／+2 有限静态 Reviewed**；A03 **115／84**（未审 **31**），M10 **150／119**。待证留原 A03-NE01；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="m10-a03-p32-next"></a>

**已交付（有限静态）：** [P32 证据](../../checklists/m10-abi/a03-p32-shader-interface-pass.md#a03-p32-evidence)全文回读后与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p32-shader-interface-pass)、[权威累计](../../checklists/m10-abi/index.md#a03-p32-local)一次同步；`A03a:1043–1061,1069–1077` 两键。待证留 A03-NE01，正式门不动。

<a id="m10-a03-p33-next"></a>

**已交付（有限静态）：** [P33 证据](../../checklists/m10-abi/a03-p33-shader-com-debug.md#a03-p33-evidence)全文回读，与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p33-signatures)和[权威累计](../../checklists/m10-abi/index.md#a03-p33-local)一次同步，五键。

<a id="m10-a03-p34-next"></a>

**已交付（有限静态）：** [P34 证据](../../checklists/m10-abi/a03-p34-linear-alloc.md#a03-p34-evidence)全文回读，与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p34-signatures)和[权威累计](../../checklists/m10-abi/index.md#a03-p34-local)一次同步，四键。

<a id="m10-a03-p35-next"></a>

**已交付（有限静态）：** [P35 证据](../../checklists/m10-abi/a03-p35-linear-placement.md#a03-p35-evidence)全文回读，与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p35-signatures)和[权威累计](../../checklists/m10-abi/index.md#a03-p35-local)一次同步，两键。

<a id="m10-a03-p36-next"></a>

**已交付（有限静态）：** [P36 证据](../../checklists/m10-abi/a03-p36-radial-alloc.md#a03-p36-evidence)全文回读，与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p36-signatures)和[权威累计](../../checklists/m10-abi/index.md#a03-p36-local)一次同步，四键。

<a id="m10-a03-p37-next"></a>

**已交付（有限静态）：** [P37 证据](../../checklists/m10-abi/a03-p37-radial-bitmap-placement.md#a03-p37-evidence)全文回读，与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p37-signatures)和[权威累计](../../checklists/m10-abi/index.md#a03-p37-local)一次同步，四键。

<a id="m10-a03-p38-next"></a>

**已交付（有限静态）：** [P38 证据](../../checklists/m10-abi/a03-p38-bitmap-alloc.md#a03-p38-evidence)全文回读，与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p38-signatures)和[权威累计](../../checklists/m10-abi/index.md#a03-p38-local)一次同步，四键。

<a id="m10-a03-p39-next"></a>

**已交付（有限静态）：** [P39 证据](../../checklists/m10-abi/a03-p39-shader-alloc.md#a03-p39-evidence)全文回读，与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p39-signatures)和[权威累计](../../checklists/m10-abi/index.md#a03-p39-local)一次同步，五键。

<a id="m10-a03-p40-next"></a>

**已交付（有限静态）：** [P40 证据](../../checklists/m10-abi/a03-p40-shader-placement-reconciliation.md#a03-p40-evidence)及[既有键双向对账](../../checklists/m10-abi/a03-p40-shader-placement-reconciliation.md#a03-finite-key-reconciliation)全文回读后与[签名账](../../checklists/m10-abi/checklist-001.md#a03-p40-signatures)、[权威累计](../../checklists/m10-abi/index.md#a03-p40-local)一次同步；仅一键结转，差集对账不增键、不关闭 A03-NE01 或正式门。

<a id="m10-a04-first-location-next"></a>

**已交付（仅盘点）：** [A04 首窗](../../checklists/m10-abi/a04-codec-factory.md#a04-first-location)全文回读后，与[原账](../../checklists/m10-abi/checklist-001.md#a04-task)、[权威账](../../checklists/m10-abi/index.md#a04-local)一次同步；不勾方法或正式门。

<a id="m10-a04-tail-next"></a>

**已交付（仅盘点）：** [A04 尾窗](../../checklists/m10-abi/a04-codec-factory.md#a04-tail-location)全文回读后与[原账](../../checklists/m10-abi/checklist-001.md#a04-task)、[权威账](../../checklists/m10-abi/index.md#a04-local)一次同步；不勾方法或正式门。

<a id="m10-a04-codecdll-review-next"></a>

**已交付（有限静态）：** [CodecDll 装载及创建转发](../../checklists/m10-abi/a04-codec-factory.md#a04-codecdll-reviewed)全文回读后与[原账](../../checklists/m10-abi/checklist-001.md#a04-task)、[权威账](../../checklists/m10-abi/index.md#a04-local)一次同步；[A04-NE01](../../checklists/m10-abi/a04-codec-factory.md#a04-ne01)未关闭。

<a id="m10-a04-cmil-review-next"></a>

**已交付（有限静态）：** [A04 GetImagingFactory](../../checklists/m10-abi/a04-codec-factory.md#a04-cmil-reviewed)及[有限键双向对账](../../checklists/m10-abi/a04-codec-factory.md#a04-finite-reconciliation)全文回读后，与[原账](../../checklists/m10-abi/checklist-001.md#a04-task)、[M10 权威账](../../checklists/m10-abi/index.md#a04-local)一次同步；仅结转该签名，对账不增键，[A04-NE01](../../checklists/m10-abi/a04-codec-factory.md#a04-ne01)和正式门不关闭。

<a id="m10-a05-first-location-next"></a>

**已交付（仅盘点）：** [A05-P01 首窗](../../checklists/m10-abi/a05-p01-first-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p02-next"></a>

**已交付（仅盘点）：** [A05-P02 头／源第二窗](../../checklists/m10-abi/a05-p02-second-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+5 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p03-next"></a>

**已交付（仅盘点）：** [A05-P03 源第三窗](../../checklists/m10-abi/a05-p03-third-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p04-next"></a>

**已交付（仅盘点）：** [A05-P04 源第四窗](../../checklists/m10-abi/a05-p04-fourth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+2 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p05-next"></a>

**已交付（仅盘点）：** [A05-P05 源第五窗](../../checklists/m10-abi/a05-p05-fifth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+2 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p06-next"></a>

**已交付（仅盘点）：** [A05-P06 切断边界](../../checklists/m10-abi/a05-p06-sixth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-p06-boundary)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p07-next"></a>

**已交付（仅盘点）：** [A05-P07 源第七窗](../../checklists/m10-abi/a05-p07-seventh-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p08-next"></a>

**已交付（仅盘点）：** [A05-P08 源第八窗](../../checklists/m10-abi/a05-p08-eighth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p09-next"></a>

**已交付（仅盘点）：** [A05-P09 源第九窗](../../checklists/m10-abi/a05-p09-ninth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p10-next"></a>

**已交付（仅盘点）：** [A05-P10 源尾窗与显式键对照](../../checklists/m10-abi/a05-p10-tail-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a05-p11-next"></a>

**已交付（有限静态）：** [A05-P11 `MILCreateFactory`](../../checklists/m10-abi/a05-p11-create-factory.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p12-next"></a>

**已交付（有限静态）：** [A05-P12 工厂分配、构造、初始化及销毁](../../checklists/m10-abi/a05-p12-factory-lifetime.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+4 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p13-next"></a>

**已交付（有限静态）：** [A05-P13 `HrFindInterface`](../../checklists/m10-abi/a05-p13-interface.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p14-next"></a>

**已交付（有限静态）：** [A05-P14 位图目标](../../checklists/m10-abi/a05-p14-bitmap-target.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p15-next"></a>

**已交付（有限静态）：** [A05-P15 WIC 位图目标](../../checklists/m10-abi/a05-p15-wic-target.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p16-next"></a>

**已交付（有限静态）：** [A05-P16 媒体创建](../../checklists/m10-abi/a05-p16-media.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p17-next"></a>

**已交付（有限静态）：** [A05-P17 显示集读取与初始发布](../../checklists/m10-abi/a05-p17-display-set.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+2 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p18-next"></a>

**已交付（有限静态）：** [A05-P18 显示状态更新](../../checklists/m10-abi/a05-p18-update-display.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p19-next"></a>

**已交付（有限静态）：** [A05-P19 图形能力查询](../../checklists/m10-abi/a05-p19-query-caps.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p20-next"></a>

**已交付（有限静态）：** [A05-P20 呈现方式选择](../../checklists/m10-abi/a05-p20-present-choice.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p21-next"></a>

**已交付（有限静态）：** [A05-P21 桌面目标](../../checklists/m10-abi/a05-p21-desktop-target.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0 定位／+1 有限静态 Reviewed，待证不关闭。

<a id="m10-a05-p22-next"></a>

**已交付（仅对账）：** [A05-P22 显式定位与有限 Reviewed 双向对账](../../checklists/m10-abi/a05-p22-reconciliation.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a05-p22-reconciled)、[权威账](../../checklists/m10-abi/index.md#a05-local)一次同步；+0／+0，不重审、不关闭待证。

<a id="m10-a06-first-location-next"></a>

**已交付（仅盘点）：** [A06-P01 light data 头／源首窗](../../checklists/m10-abi/a06-p01-first-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+5 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p02-next"></a>

**已交付（仅盘点）：** [A06-P02 light data 头／源第二窗](../../checklists/m10-abi/a06-p02-second-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+9 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p03-next"></a>

**已交付（仅盘点）：** [A06-P03 light data 头／源第三窗](../../checklists/m10-abi/a06-p03-third-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+2 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p04-next"></a>

**已交付（仅盘点）：** [A06-P04 light data 源第四窗](../../checklists/m10-abi/a06-p04-fourth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+4 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p05-next"></a>

**已交付（仅盘点）：** [A06-P05 light data 源第五窗](../../checklists/m10-abi/a06-p05-fifth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+2 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p06-next"></a>

**已交付（仅盘点）：** [A06-P06 light data 源第六窗](../../checklists/m10-abi/a06-p06-sixth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+3 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p07-next"></a>

**已交付（仅盘点）：** [A06-P07 light data 源第七窗](../../checklists/m10-abi/a06-p07-seventh-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+3 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p08-next"></a>

**已交付（仅盘点）：** [A06-P08 源第八窗](../../checklists/m10-abi/a06-p08-eighth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+0 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p09-next"></a>

**已交付（仅盘点）：** [A06-P09 源第九窗](../../checklists/m10-abi/a06-p09-ninth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+0 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p10-next"></a>

**已交付（仅盘点）：** [A06-P10 源第十窗](../../checklists/m10-abi/a06-p10-tenth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p11-next"></a>

**已交付（仅盘点）：** [A06-P11 源第十一窗 :801–880](../../checklists/m10-abi/a06-p11-shader-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p12-next"></a>

**已交付（仅盘点）：** [A06-P12 源尾 :881–1056](../../checklists/m10-abi/a06-p12-source-tail.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+5 定位／+0 有限静态 Reviewed。

<a id="m10-a06-p13-next"></a>

**已交付（有限静态）：** [A06-P13 shader pass 及常量上传](../../checklists/m10-abi/a06-p13-shader-pass.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+0 定位／+4 有限静态 Reviewed，[A06-NE01](../../checklists/m10-abi/a06-p13-shader-pass.md#a06-ne01)保留待证。

<a id="m10-a06-p14-next"></a>

**已交付（有限静态）：** [A06-P14 CPU 光照贡献](../../checklists/m10-abi/a06-p14-cpu-light.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+0 定位／+2 有限静态 Reviewed，[A06-NE02](../../checklists/m10-abi/a06-p14-cpu-light.md#a06-ne02)保留待证。

<a id="m10-a06-p15-next"></a>

**已交付（有限静态）：** [A06-P15 材质色与高光参数](../../checklists/m10-abi/a06-p15-material.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；+0 定位／+6 有限静态 Reviewed，[A06-NE03](../../checklists/m10-abi/a06-p15-material.md#a06-ne03)保留待证。

<a id="m10-a06-p16-next"></a>

**已交付（有限静态）：** [A06-P16 灯集合登记与计数](../../checklists/m10-abi/a06-p16-light-registration.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；[A06-NE04](../../checklists/m10-abi/a06-p16-light-registration.md#a06-ne04)保留待证。

<a id="m10-a06-p17-next"></a>

**已交付（有限静态）：** [A06-P17 对象/灯集合寿命与复制](../../checklists/m10-abi/a06-p17-light-lifetime.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；[A06-NE05](../../checklists/m10-abi/a06-p17-light-lifetime.md#a06-ne05)保留待证。

<a id="m10-a06-p18-next"></a>

**已交付（有限静态）：** [A06-P18 光照计算启停与空间状态](../../checklists/m10-abi/a06-p18-light-space.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；[A06-NE06](../../checklists/m10-abi/a06-p18-light-space.md#a06-ne06)保留待证。

<a id="m10-a06-p19-next"></a>

**已交付（有限静态）：** [A06-P19 RGB 自由函数](../../checklists/m10-abi/a06-p19-rgb-helpers.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；[A06-NE07](../../checklists/m10-abi/a06-p19-rgb-helpers.md#a06-ne07)保留待证。

<a id="m10-a06-p20-next"></a>

**已交付（支持静态处置）：** [A06-P20 两文件共享支持](../../checklists/m10-abi/a06-p20-shared-support.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；[A06-NE08](../../checklists/m10-abi/a06-p20-shared-support.md#a06-ne08)保留待证。

<a id="m10-a06-p21-next"></a>

**已交付（有限对账）：** [A06-P21 有限显式键双向对账](../../checklists/m10-abi/a06-p21-reconciliation.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-local)一次同步；未解待证及正式门保持原状。

<a id="m10-a07-p01-next"></a>

**已交付（仅盘点）：** [A07-P01 light 对象源／头首窗](../../checklists/m10-abi/a07-p01-first-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；+2 定位／+0 有限静态 Reviewed。

<a id="m10-a07-p02-next"></a>

**已交付（仅盘点）：** [A07-P02 源／头第二窗](../../checklists/m10-abi/a07-p02-second-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；+6 定位／+0 有限静态 Reviewed。

<a id="m10-a07-p03-next"></a>

**已交付（仅盘点）：** [A07-P03 源／头第三窗](../../checklists/m10-abi/a07-p03-third-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；+4 定位／+0 有限静态 Reviewed。

<a id="m10-a07-p04-next"></a>

**已交付（仅盘点）：** [A07-P04 源第四窗／头尾](../../checklists/m10-abi/a07-p04-fourth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；+1 定位／+0 有限静态 Reviewed。

<a id="m10-a07-p05-next"></a>

**已交付（仅盘点）：** [A07-P05 源第五窗](../../checklists/m10-abi/a07-p05-fifth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；+3 定位／+0 有限静态 Reviewed。

<a id="m10-a07-p06-next"></a>

**已交付（仅盘点）：** [A07-P06 源第六窗](../../checklists/m10-abi/a07-p06-sixth-location.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；+2 定位／+0 有限静态 Reviewed。

<a id="m10-a07-p07-next"></a>

**已交付（仅盘点）：** [A07-P07 源尾](../../checklists/m10-abi/a07-p07-source-tail.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；+3 定位／+0 有限静态 Reviewed。

<a id="m10-a07-p08-next"></a>

**已交付（有限静态）：** [A07-P08 五个显式构造](../../checklists/m10-abi/a07-p08-constructors.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；[A07-NE01](../../checklists/m10-abi/a07-p08-constructors.md#a07-ne01)保留待证。

<a id="m10-a07-p09-next"></a>

**已交付（有限静态）：** [A07-P09 四个属性设置](../../checklists/m10-abi/a07-p09-setters.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；[A07-NE02](../../checklists/m10-abi/a07-p09-setters.md#a07-ne02)保留待证。

<a id="m10-a07-p10-next"></a>

**已交付（有限静态）：** [A07-P10 四个空间变换](../../checklists/m10-abi/a07-p10-transforms.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；[A07-NE03](../../checklists/m10-abi/a07-p10-transforms.md#a07-ne03)保留待证。

<a id="m10-a07-p11-next"></a>

**已交付（有限静态）：** [A07-P11 四个 shader 上传入口](../../checklists/m10-abi/a07-p11-shader-upload.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；[A07-NE04](../../checklists/m10-abi/a07-p11-shader-upload.md#a07-ne04)保留待证。

<a id="m10-a07-p12-next"></a>

**已交付（有限静态）：** [A07-P12 灯因子与类型查询](../../checklists/m10-abi/a07-p12-light-queries.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；[A07-NE05](../../checklists/m10-abi/a07-p12-light-queries.md#a07-ne05)保留待证。

<a id="m10-a07-p13-next"></a>

**已交付（支持静态处置）：** [A07-P13 共享支持](../../checklists/m10-abi/a07-p13-shared-support.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；[A07-NE06](../../checklists/m10-abi/a07-p13-shared-support.md#a07-ne06)保留待证。

<a id="m10-a07-p14-next"></a>

**已交付（有限对账）：** [A07-P14 有限显式键双向对账](../../checklists/m10-abi/a07-p14-reconciliation.md#evidence)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-local)一次同步；原待证及正式门不变。

<a id="m10-a08-p01-next"></a>

**已交付（仅盘点）：** [A08-P01 网格对象源／头首窗](../../checklists/m10-abi/a08-mesh3d.md#p01)全文回读后，与[签名账](../../checklists/m10-abi/checklist-001.md#a08-task)、[权威账](../../checklists/m10-abi/index.md#a08-local)一次同步；无闭合定义。

<a id="m10-a08-p02-next"></a>

**已交付（仅盘点）：** [A08-P02 源／头续窗](../../checklists/m10-abi/a08-mesh3d.md#p02)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a08-local)。

<a id="m10-a08-p03-next"></a>

**已交付（仅盘点）：** [A08-P03 源中段](../../checklists/m10-abi/a08-mesh3d.md#p03)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a08-local)。

<a id="m10-a08-p04-next"></a>

**已交付（仅盘点）：** [A08-P04 源尾](../../checklists/m10-abi/a08-mesh3d.md#p04)全文回读并一次同步三账；源／头到 EOF，[计数](../../checklists/m10-abi/index.md#a08-local)。

<a id="m10-a08-p05-next"></a>

**已交付（有限静态）：** [A08-P05 构析与创建](../../checklists/m10-abi/a08-mesh3d.md#p05)全文回读并一次同步三账；[A08-NE01](../../checklists/m10-abi/a08-mesh3d.md#a08-ne01) 待证。

<a id="m10-a08-p06-next"></a>

**已交付（有限静态）：** [A08-P06 几何借用视图](../../checklists/m10-abi/a08-mesh3d.md#p06)全文回读并一次同步三账；[A08-NE02](../../checklists/m10-abi/a08-mesh3d.md#a08-ne02) 待证。

<a id="m10-a08-p07-next"></a>

**已交付（有限静态）：** [A08-P07 颜色、计数与失效](../../checklists/m10-abi/a08-mesh3d.md#p07)全文回读并一次同步三账；[A08-NE03](../../checklists/m10-abi/a08-mesh3d.md#a08-ne03) 待证。

<a id="m10-a08-p08-next"></a>

**已交付（有限静态）：** [A08-P08 位置、法线与索引写入](../../checklists/m10-abi/a08-mesh3d.md#p08)全文回读并一次同步三账；[A08-NE04](../../checklists/m10-abi/a08-mesh3d.md#a08-ne04) 待证。

<a id="m10-a08-p09-next"></a>

**已交付（有限静态）：** [A08-P09 UV 写入与克隆](../../checklists/m10-abi/a08-mesh3d.md#p09)全文回读并一次同步三账；[A08-NE05](../../checklists/m10-abi/a08-mesh3d.md#a08-ne05) 待证。

<a id="m10-a08-p10-next"></a>

**已交付（有限静态）：** [A08-P10 通知与边界](../../checklists/m10-abi/a08-mesh3d.md#p10)全文回读并一次同步三账；[A08-NE06](../../checklists/m10-abi/a08-mesh3d.md#a08-ne06) 待证。

<a id="m10-a08-p11-next"></a>

**已交付（有限静态）：** [A08-P11 法线批处理与光照](../../checklists/m10-abi/a08-mesh3d.md#p11)全文回读并一次同步三账；[A08-NE07](../../checklists/m10-abi/a08-mesh3d.md#a08-ne07) 待证。

<a id="m10-a08-p12-next"></a>

**已交付（有限静态）：** [A08-P12 面法线](../../checklists/m10-abi/a08-mesh3d.md#p12)全文回读并一次同步三账；[A08-NE08](../../checklists/m10-abi/a08-mesh3d.md#a08-ne08) 待证。

<a id="m10-a08-p13-next"></a>

**已交付（有限静态）：** [A08-P13 网格接口查询](../../checklists/m10-abi/a08-mesh3d.md#p13)全文回读并一次同步三账；[A08-NE09](../../checklists/m10-abi/a08-mesh3d.md#a08-ne09) 待证。

<a id="m10-a08-p14-next"></a>

**已交付（有限支持）：** [A08-P14 共享支持](../../checklists/m10-abi/a08-mesh3d.md#p14)全文回读并一次同步三账；[A08-NE10](../../checklists/m10-abi/a08-mesh3d.md#a08-ne10) 待证。

<a id="m10-a08-p15-next"></a>

**已交付（有限对账）：** [A08-P15 有限双向对账](../../checklists/m10-abi/a08-mesh3d.md#p15)全文回读并一次同步三账；原待证和正式门不变。

<a id="m10-a09-p01-next"></a>

**已交付（仅盘点）：** [A09-P01 源／头首窗](../../checklists/m10-abi/a09-renderstate.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a09-local)。

<a id="m10-a09-p02-next"></a>

**已交付（仅盘点）：** [A09-P02 源／头尾窗](../../checklists/m10-abi/a09-renderstate.md#p02)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a09-local)。

<a id="m10-a09-p03-next"></a>

**已交付（有限静态）：** [A09-P03 内部状态默认值](../../checklists/m10-abi/a09-renderstate.md#p03)全文回读并一次同步三账；[A09-NE01](../../checklists/m10-abi/a09-renderstate.md#a09-ne01) 待证。

<a id="m10-a09-p04-next"></a>

**已交付（有限静态）：** [A09-P04 外层构析与创建](../../checklists/m10-abi/a09-renderstate.md#p04)全文回读并一次同步三账；[A09-NE02](../../checklists/m10-abi/a09-renderstate.md#a09-ne02) 待证。

<a id="m10-a09-p05-next"></a>

**已交付（有限静态）：** [A09-P05 四个状态设置](../../checklists/m10-abi/a09-renderstate.md#p05)全文回读并一次同步三账；[A09-NE03](../../checklists/m10-abi/a09-renderstate.md#a09-ne03) 待证。

<a id="m10-a09-p06-next"></a>

**已交付（有限静态）：** [A09-P06 内部取值与接口查询](../../checklists/m10-abi/a09-renderstate.md#p06)全文回读并一次同步三账；[A09-NE04](../../checklists/m10-abi/a09-renderstate.md#a09-ne04) 待证。

<a id="m10-a09-p07-next"></a>

**已交付（有限支持）：** [A09-P07 共享支持](../../checklists/m10-abi/a09-renderstate.md#p07)全文回读并一次同步三账；[A09-NE05](../../checklists/m10-abi/a09-renderstate.md#a09-ne05) 待证。

<a id="m10-a09-p08-next"></a>

**已交付（有限对账）：** [A09-P08 双向对账](../../checklists/m10-abi/a09-renderstate.md#p08)全文回读并一次同步三账；A09-NE01–05 及正式门不变。

<a id="m10-a10-p01-next"></a>

**已交付（仅盘点）：** [A10-P01 着色器源／头首窗](../../checklists/m10-abi/a10-shader.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a10-local)。

<a id="m10-a10-p02-next"></a>

**已交付（仅盘点）：** [A10-P02 着色器源／头续窗](../../checklists/m10-abi/a10-shader.md#p02)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a10-local)。

<a id="m10-a10-p03-next"></a>

**已交付（仅盘点）：** [A10-P03 着色器源第三窗／头尾窗](../../checklists/m10-abi/a10-shader.md#p03)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a10-local)。

<a id="m10-a10-p04-next"></a>

**已交付（仅盘点）：** [A10-P04 着色器源第四窗](../../checklists/m10-abi/a10-shader.md#p04)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a10-local)。

<a id="m10-a10-p05-next"></a>

**已交付（仅盘点）：** [A10-P05 着色器源第五窗](../../checklists/m10-abi/a10-shader.md#p05)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a10-local)。

<a id="m10-a10-p06-next"></a>

**已交付（仅盘点）：** [A10-P06 着色器源尾窗](../../checklists/m10-abi/a10-shader.md#p06)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a10-local)。

<a id="m10-a10-p07-next"></a>

**已交付（有限静态）：** [A10-P07 基类与刷着色器构析](../../checklists/m10-abi/a10-shader.md#p07)全文回读并一次同步三账；[A10-NE01](../../checklists/m10-abi/a10-shader.md#a10-ne01) 待证。

<a id="m10-a10-p08-next"></a>

**已交付（有限静态）：** [A10-P08 表面源读取与设置](../../checklists/m10-abi/a10-shader.md#p08)全文回读并一次同步三账；[A10-NE02](../../checklists/m10-abi/a10-shader.md#a10-ne02) 待证。

<a id="m10-a10-p09-next"></a>

**已交付（有限静态）：** [A10-P09 刷实现转发](../../checklists/m10-abi/a10-shader.md#p09)，[A10-NE03](../../checklists/m10-abi/a10-shader.md#a10-ne03) 待证。

<a id="m10-a10-p10-next"></a>

**已交付（有限静态）：** [A10-P10 派生构造与镜面幂设置](../../checklists/m10-abi/a10-shader.md#p10)，[A10-NE04](../../checklists/m10-abi/a10-shader.md#a10-ne04) 待证。

<a id="m10-a10-p11-next"></a>

**已交付（有限静态）：** [A10-P11 三个创建入口](../../checklists/m10-abi/a10-shader.md#p11)，[A10-NE05](../../checklists/m10-abi/a10-shader.md#a10-ne05) 待证。

<a id="m10-a10-p12-next"></a>

**已交付（有限静态）：** [A10-P12 三个接口查找](../../checklists/m10-abi/a10-shader.md#p12)，[A10-NE06](../../checklists/m10-abi/a10-shader.md#a10-ne06) 待证。

<a id="m10-a10-p13-next"></a>

**已交付（有限静态）：** [A10-P13 三个类型判别](../../checklists/m10-abi/a10-shader.md#p13)，[A10-NE07](../../checklists/m10-abi/a10-shader.md#a10-ne07) 待证。

<a id="m10-a10-p14-next"></a>

**已交付（有限静态）：** [A10-P14 三个 GetClass](../../checklists/m10-abi/a10-shader.md#p14)，[A10-NE08](../../checklists/m10-abi/a10-shader.md#a10-ne08) 待证。

<a id="m10-a10-p15-next"></a>

**已交付（有限支持与对账）：** [A10-P15 共享支持与有限双向对账](../../checklists/m10-abi/a10-shader.md#p15)全文回读并一次同步三账；[计数及待证](../../checklists/m10-abi/index.md#a10-local)。

<a id="m10-a11-p01-next"></a>

**已交付（仅盘点）：** [A11-P01 工具源／头首窗](../../checklists/m10-abi/a11-utils.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a11-local)。

<a id="m10-a11-p02-next"></a>

**已交付（仅盘点）：** [A11-P02 工具源尾窗](../../checklists/m10-abi/a11-utils.md#p02)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a11-local)。

<a id="m10-a11-p03-next"></a>

**已交付（有限静态）：** [A11-P03 初始化参数校验](../../checklists/m10-abi/a11-utils.md#p03)全文回读并一次同步三账；[A11-NE01](../../checklists/m10-abi/a11-utils.md#a11-ne01) 待证。

<a id="m10-a11-p04-next"></a>

**已交付（有限支持与对账）：** [A11-P04 支持处置与有限双向对账](../../checklists/m10-abi/a11-utils.md#p04)全文回读并一次同步三账；[计数及待证](../../checklists/m10-abi/index.md#a11-local)。

<a id="m10-a12-p01-next"></a>

**已交付（仅盘点）：** [A12-P01 PCH 源／头首窗](../../checklists/m10-abi/a12-pch.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a12-local)。

<a id="m10-a12-p02-next"></a>

**已交付（仅盘点）：** [A12-P02 PCH 头尾窗](../../checklists/m10-abi/a12-pch.md#p02)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a12-local)。

<a id="m10-a12-p03-next"></a>

**已交付（有限支持与对账）：** [A12-P03 PCH 支持与有限双向对账](../../checklists/m10-abi/a12-pch.md#p03)全文回读并一次同步三账；[计数及待证](../../checklists/m10-abi/index.md#a12-local)。

<a id="m10-a13-p01-next"></a>

**已交付（仅盘点）：** [A13-P01 API 项目文本盘点](../../checklists/m10-abi/a13-project.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a13-local)。

<a id="m10-a13-p02-next"></a>

**已交付（有限支持与对账）：** [A13-P02 项目支持与有限双向对账](../../checklists/m10-abi/a13-project.md#p02)全文回读并一次同步三账；[计数及待证](../../checklists/m10-abi/index.md#a13-local)。

<a id="m10-a14-p01-next"></a>

**已交付（仅盘点）：** [A14-P01 API 聚合头盘点](../../checklists/m10-abi/a14-include.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a14-local)。

<a id="m10-a14-p02-next"></a>

**已交付（有限支持与对账）：** [A14-P02 聚合头支持与有限双向对账](../../checklists/m10-abi/a14-include.md#p02)全文回读并一次同步三账；[计数及待证](../../checklists/m10-abi/index.md#a14-local)。

<a id="m10-a15-p01-next"></a>

**已交付（仅盘点）：** [A15-P01 渲染上下文头首窗](../../checklists/m10-abi/a15-rendercontext.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a15-local)。

<a id="m10-a15-p02-next"></a>

**已交付（仅盘点）：** [A15-P02 渲染上下文头第二窗](../../checklists/m10-abi/a15-rendercontext.md#p02)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a15-local)。

<a id="m10-a15-p03-next"></a>

**已交付（仅盘点）：** [A15-P03 渲染上下文头第三窗](../../checklists/m10-abi/a15-rendercontext.md#p03)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a15-local)。

<a id="m10-a15-p04-next"></a>

**已交付（仅盘点）：** [A15-P04 渲染上下文头尾窗](../../checklists/m10-abi/a15-rendercontext.md#p04)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a15-local)。

<a id="m10-a15-p05-next"></a>

**已交付（有限静态）：** [A15-P05 构析与采样坐标空间](../../checklists/m10-abi/a15-rendercontext.md#p05)全文回读并一次同步三账；[A15-NE01](../../checklists/m10-abi/a15-rendercontext.md#a15-ne01) 待证。

<a id="m10-a15-p06-next"></a>

**已交付（有限静态）：** [A15-P06 显示设置与 DPI 访问器](../../checklists/m10-abi/a15-rendercontext.md#p06)全文回读并一次同步三账；[A15-NE02](../../checklists/m10-abi/a15-rendercontext.md#a15-ne02) 待证。

<a id="m10-a15-p07-next"></a>

**已交付（有限支持与对账）：** [A15-P07 头文件支持与有限双向对账](../../checklists/m10-abi/a15-rendercontext.md#p07)全文回读并一次同步三账；[计数及待证](../../checklists/m10-abi/index.md#a15-local)。

<a id="m10-a16-p01-next"></a>

**已交付（仅盘点）：** [A16-P01 API 导出源首窗](../../checklists/m10-abi/a16-exports.md#p01)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p02-next"></a>

**已交付（仅盘点）：** [A16-P02 API 导出源第二窗](../../checklists/m10-abi/a16-exports.md#p02)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p03-next"></a>

**已交付（仅盘点）：** [A16-P03 API 导出源第三窗](../../checklists/m10-abi/a16-exports.md#p03)全文回读并一次同步三账；误解造成的阻塞解除，[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p04-next"></a>

**已交付（仅盘点）：** [A16-P04 API 导出源第四窗](../../checklists/m10-abi/a16-exports.md#p04)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p05-next"></a>

**已交付（仅盘点）：** [A16-P05 API 导出源第五窗](../../checklists/m10-abi/a16-exports.md#p05)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p06-next"></a>

**已交付（仅盘点）：** [A16-P06 API 导出源第六窗](../../checklists/m10-abi/a16-exports.md#p06)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p07-next"></a>

**已交付（仅盘点）：** [A16-P07 API 导出源第七窗](../../checklists/m10-abi/a16-exports.md#p07)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p08-next"></a>

**已交付（仅盘点）：** [A16-P08 API 导出源第八窗](../../checklists/m10-abi/a16-exports.md#p08)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p09-next"></a>

**已交付（仅盘点）：** [A16-P09 API 导出源第九窗](../../checklists/m10-abi/a16-exports.md#p09)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p10-next"></a>

**已交付（仅盘点）：** [A16-P10 API 导出源第十窗](../../checklists/m10-abi/a16-exports.md#p10)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p11-next"></a>

**已交付（仅盘点）：** [A16-P11 API 导出源第十一窗](../../checklists/m10-abi/a16-exports.md#p11)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p12-next"></a>

**已交付（仅盘点）：** [A16-P12 API 导出源第十二窗](../../checklists/m10-abi/a16-exports-tail.md#p12)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p13-next"></a>

**已交付（仅盘点）：** [A16-P13 API 导出源尾窗](../../checklists/m10-abi/a16-exports-tail.md#p13)全文回读并一次同步三账；已至 EOF，[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p14-next"></a>

**已交付（有限静态）：** [A16-P14 引用计数转发](../../checklists/m10-abi/a16-p14-refcount.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p15-next"></a>

**已交付（有限静态）：** [A16-P15 接口查询](../../checklists/m10-abi/a16-p15-query.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p16-next"></a>

**已交付（有限静态）：** [A16-P16 工厂位图目标创建](../../checklists/m10-abi/a16-p16-factory-target.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p17-next"></a>

**已交付（有限静态）：** [A16-P17 工厂媒体播放器创建](../../checklists/m10-abi/a16-p17-factory-media.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p18-next"></a>

**已交付（有限静态）：** [A16-P18 模块资源借用](../../checklists/m10-abi/a16-p18-load-resource.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p19-next"></a>

**已交付（有限静态）：** [A16-P19 位图目标取位图](../../checklists/m10-abi/a16-p19-get-bitmap.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p20-next"></a>

**已交付（有限静态）：** [A16-P20 位图目标清屏](../../checklists/m10-abi/a16-p20-clear.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p21-next"></a>

**已交付（有限静态）：** [A16-P21 媒体打开、停止、关闭](../../checklists/m10-abi/a16-p21-media-lifecycle.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p22-next"></a>

**已交付（有限静态）：** [A16-P22 媒体位置读写](../../checklists/m10-abi/a16-p22-media-position.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p23-next"></a>

**已交付（有限静态）：** [A16-P23 媒体速率、音量与平衡](../../checklists/m10-abi/a16-p23-media-double.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p24-next"></a>

**已交付（有限静态）：** [A16-P24 媒体布尔控制与查询](../../checklists/m10-abi/a16-p24-media-bool.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p25-next"></a>

**已交付（有限静态）：** [A16-P25 媒体进度查询](../../checklists/m10-abi/a16-p25-media-progress.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p26-next"></a>

**已交付（有限静态）：** [A16-P26 音视频存在查询](../../checklists/m10-abi/a16-p26-media-tracks.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p27-next"></a>

**已交付（有限静态）：** [A16-P27 自然尺寸与媒体时长](../../checklists/m10-abi/a16-p27-media-metadata.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p28-next"></a>

**已交付（有限静态）：** [A16-P28 媒体帧更新、关闭与退出通知](../../checklists/m10-abi/a16-p28-media-notify.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p29-next"></a>

**已交付（有限静态）：** [A16-P29 软件双缓冲位图创建](../../checklists/m10-abi/a16-p29-double-create.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p30-next"></a>

**已交付（有限静态）：** [A16-P30 软件双缓冲位图取背缓冲](../../checklists/m10-abi/a16-p30-double-back.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p31-next"></a>

**已交付（有限静态）：** [A16-P31 软件双缓冲位图添加脏矩形](../../checklists/m10-abi/a16-p31-double-dirty.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p32-next"></a>

**已交付（有限静态）：** [A16-P32 软件双缓冲位图保护背缓冲](../../checklists/m10-abi/a16-p32-double-protect.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p33-next"></a>

**已交付（有限静态）：** [A16-P33 流包装器构造与析构](../../checklists/m10-abi/a16-p33-stream-lifetime.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p34-next"></a>

**已交付（有限静态）：** [A16-P34 流包装器接口查找](../../checklists/m10-abi/a16-p34-stream-query.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p35-next"></a>

**已交付（有限静态）：** [A16-P35 流读、定位、状态与写](../../checklists/m10-abi/a16-p35-stream-io.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p36-next"></a>

**已交付（有限静态）：** [A16-P36 流复制、设长、提交与回滚](../../checklists/m10-abi/a16-p36-stream-mutate.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p37-next"></a>

**已交付（有限静态）：** [A16-P37 流锁区、克隆与能力查询](../../checklists/m10-abi/a16-p37-stream-capabilities.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p38-next"></a>

**已交付（有限静态）：** [A16-P38 创建描述符流与公开写出口](../../checklists/m10-abi/a16-p38-stream-exports.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p39-next"></a>

**已交付（有限静态）：** [A16-P39 事件代理创建](../../checklists/m10-abi/a16-p39-event-create.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p40-next"></a>

**已交付（有限静态）：** [A16-P40 系统参数更新调度](../../checklists/m10-abi/a16-p40-system-update.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p41-next"></a>

**已交付（有限静态）：** [A16-P41 WIC 颜色上下文代理](../../checklists/m10-abi/a16-p41-wic-context.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p42-next"></a>

**已交付（有限支持）：** [A16-P42 显式键对账与支持](../../checklists/m10-abi/a16-p42-support.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p43-next"></a>

**已交付（仅盘点）：** [A16-P43 宏内联键盘点](../../checklists/m10-abi/a16-p43-macro-inventory.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p44-next"></a>

**已交付（有限静态）：** [A16-P44 COM 内联转发](../../checklists/m10-abi/a16-p44-com-inline.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p45-next"></a>

**已交付（有限静态）：** [A16-P45 普通与数组分配释放](../../checklists/m10-abi/a16-p45-heap-inline.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p46-next"></a>

**已交付（有限静态）：** [A16-P46 placement 分配与释放](../../checklists/m10-abi/a16-p46-placement.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-a16-p47-next"></a>

**已交付（局部对账）：** [A16-P47 局部复核与待证分流](../../checklists/m10-abi/a16-p47-reconcile.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#a16-local)。

<a id="m10-d01-p01-next"></a>

**已交付（仅盘点）：** [D01-P01 DLL 入口首窗](../../checklists/m10-abi/d01-p01-entry-inventory.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d01-local)。

<a id="m10-d01-p02-next"></a>

**已交付（有限静态）：** [D01-P02 DLL 入口转发](../../checklists/m10-abi/d01-p02-entry-forward.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d01-local)。

<a id="m10-d01-p03-next"></a>

**已交付（有限支持）：** [D01-P03 DLL 入口支持与对账](../../checklists/m10-abi/d01-p03-entry-support.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d01-local)。

<a id="m10-d02-p01-next"></a>

**已交付（有限支持）：** [D02-P01 DLL sources 导入与消费](../../checklists/m10-abi/d02-p01-dll-sources.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d02-local)。

<a id="m10-d03-p01-next"></a>

**已交付（有限支持）：** [D03-P01 DLL 资源与版本](../../checklists/m10-abi/d03-p01-dll-resource.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d03-local)。

<a id="m10-d04-p01-next"></a>

**已交付（有限支持）：** [D04-P01 DLL PCH 支持](../../checklists/m10-abi/d04-p01-dll-pch.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d04-local)。

<a id="m10-d05-p01-next"></a>

**已交付（仅盘点）：** [D05-P01 DLL 导出定义首窗](../../checklists/m10-abi/d05-p01-def-first.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p02-next"></a>

**已交付（有限支持）：** [D05-P02 DLL 导出定义余窗与生成边](../../checklists/m10-abi/d05-p02-def-tail.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p03-next"></a>

**已交付（有限支持）：** [D05-P03 引用、查询与工厂出口对照](../../checklists/m10-abi/d05-p03-com-factory-exports.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p04-next"></a>

**已交付（有限支持）：** [D05-P04 工厂、资源与位图目标出口](../../checklists/m10-abi/d05-p04-factory-resource-target.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p05-next"></a>

**已交付（有限支持）：** [D05-P05 媒体生命周期、控制与位置出口](../../checklists/m10-abi/d05-p05-media-control.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p06-next"></a>

**已交付（有限支持）：** [D05-P06 媒体状态、进度、元数据与通知出口](../../checklists/m10-abi/d05-p06-media-state.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p07-next"></a>

**已交付（有限支持）：** [D05-P07 双缓冲、流、系统参数与版本出口](../../checklists/m10-abi/d05-p07-buffer-stream-version.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p08-next"></a>

**已交付（有限支持）：** [D05-P08 合成、连接与通道出口](../../checklists/m10-abi/d05-p08-composition-connection.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p09-next"></a>

**已交付（有限支持）：** [D05-P09 播放器、工具与消息／命令出口](../../checklists/m10-abi/d05-p09-player-messages-commands.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p10-next"></a>

**已交付（有限支持）：** [D05-P10 几何及剩余出口](../../checklists/m10-abi/d05-p10-geometry-tail.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d05-p11-next"></a>

**已交付（有限支持对账）：** [D05-P11](../../checklists/m10-abi/d05-p11-support-reconciliation.md)全文回读并一次同步三账；[计数与待证](../../checklists/m10-abi/index.md#d05-local)。

<a id="m10-d06-p01-next"></a>

**已交付（有限支持）：** [D06-P01 DLL solution 配置与项目关联](../../checklists/m10-abi/d06-p01-dll-solution.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d06-local)。

<a id="m10-d07-p01-next"></a>

**已交付（有限支持）：** [D07-P01 DLL 项目配置](../../checklists/m10-abi/d07-p01-dll-project.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#d07-local)。

<a id="m10-c01-p01-next"></a>

**已交付（有限静态）：** [C01-P01 control DLL 入口](../../checklists/m10-abi/c01-p01-control-entry.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c01-local)。

<a id="m10-c02-p01-next"></a>

**已交付（有限静态）：** [C02-P01 control DLL 平面出口](../../checklists/m10-abi/c02-p01-control-exports.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c02-local)。

<a id="m10-c03-p01-next"></a>

**已交付（有限静态）：** [C03-P01 托管导入与附着路径](../../checklists/m10-abi/c03-p01-managed-attach.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p02-next"></a>

**已交付（有限静态）：** [C03-P02 附着工厂与错误／取值首窗](../../checklists/m10-abi/c03-p02-managed-factories.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p03-next"></a>

**已交付（有限静态）：** [C03-P03 清理后备缓冲与脏区域支持](../../checklists/m10-abi/c03-p03-backbuffer-dirty-region.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p04-next"></a>

**已交付（有限静态）：** [C03-P04 半透明渲染与 Alpha 效果标志](../../checklists/m10-abi/c03-p04-translucency-alpha.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p05-next"></a>

**已交付（有限静态）：** [C03-P05 两个软件回退标志](../../checklists/m10-abi/c03-p05-software-fallback.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p06-next"></a>

**已交付（有限静态）：** [C03-P06 Fant 缩放与 3D 绘制标志](../../checklists/m10-abi/c03-p06-fant-draw3d.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p07-next"></a>

**已交付（有限静态）：** [C03-P07 帧率、脏矩形与合成时间读数](../../checklists/m10-abi/c03-p07-frame-composition-metrics.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p08-next"></a>

**已交付（有限静态）：** [C03-P08 三角形读数](../../checklists/m10-abi/c03-p08-triangle-metrics.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p09-next"></a>

**已交付（有限静态）：** [C03-P09 填充像素读数](../../checklists/m10-abi/c03-p09-filled-pixel-metrics.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p10-next"></a>

**已交付（有限静态）：** [C03-P10 纹理更新读数](../../checklists/m10-abi/c03-p10-texture-update-metrics.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p11-next"></a>

**已交付（有限静态）：** [C03-P11 显存用量读数](../../checklists/m10-abi/c03-p11-video-memory-metrics.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p12-next"></a>

**已交付（有限静态）：** [C03-P12 软件与硬件渲染目标数](../../checklists/m10-abi/c03-p12-render-target-counts.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p13-next"></a>

**已交付（有限静态）：** [C03-P13 中间渲染目标最大值](../../checklists/m10-abi/c03-p13-intermediate-target-max.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p14-next"></a>

**已交付（有限支持）：** [C03-P14 托管与原生共享布局对照](../../checklists/m10-abi/c03-p14-shared-layout.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p15-next"></a>

**已交付（有限支持）：** [C03-P15 数据指针桥接与映射借用边界](../../checklists/m10-abi/c03-p15-data-pointer-borrow.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p16-next"></a>

**已交付（有限支持）：** [C03-P16 异名标志槽原生读写与分支](../../checklists/m10-abi/c03-p16-recolor-flag.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p17-next"></a>

**已交付（有限支持）：** [C03-P17 节名前缀与原生映射检查](../../checklists/m10-abi/c03-p17-section-name-version.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p18-next"></a>

**已交付（有限支持）：** [C03-P18 四个导入的出口与封送对照](../../checklists/m10-abi/c03-p18-import-export-marshalling.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c03-p19-next"></a>

**已交付（有限支持）：** [C03-P19 原文件去重与项目纳入对账](../../checklists/m10-abi/c03-p19-source-reconciliation.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c03-local)。

<a id="m10-c04-p01-next"></a>

**已交付（有限支持）：** [C04-P01 control DLL 定义文件四出口](../../checklists/m10-abi/c04-p01-control-def.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c04-local)。

<a id="m10-c05-p01-next"></a>

**已交付（有限支持）：** [C05-P01 control DLL 资源与版本输入](../../checklists/m10-abi/c05-p01-control-resource.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c05-local)。

<a id="m10-c06-p01-next"></a>

**已交付（有限支持）：** [C06-P01 control DLL 项目配置与依赖](../../checklists/m10-abi/c06-p01-control-project.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c06-local)。

<a id="m10-c07-p01-next"></a>

**已交付（有限支持）：** [C07-P01 control DLL 预编译头直接包含](../../checklists/m10-abi/c07-p01-control-pch.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c07-local)。

<a id="m10-c08-p01-next"></a>

**已交付（有限支持）：** [C08-P01 control util 公共头](../../checklists/m10-abi/c08-p01-control-common.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c08-local)。

<a id="m10-c09-p01-next"></a>

**已交付（有限静态）：** [C09-P01 性能计数器](../../checklists/m10-abi/c09-p01-performance-counter.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c09-local)。

<a id="m10-c09-p02-next"></a>

**已交付（有限静态）：** [C09-P02 控制对象构造与映射初始化](../../checklists/m10-abi/c09-p02-control-init.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c09-local)。

<a id="m10-c09-p03-next"></a>

**已交付（有限静态）：** [C09-P03 附着初始化与探查](../../checklists/m10-abi/c09-p03-attach-probe.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c09-local)。

<a id="m10-c09-p04-next"></a>

**已交付（有限静态）：** [C09-P04 工厂、释放与数据视图](../../checklists/m10-abi/c09-p04-control-lifetime.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c09-local)。

<a id="m10-c09-p05-next"></a>

**已交付（有限静态）：** [C09-P05 逐帧计数与峰值更新](../../checklists/m10-abi/c09-p05-per-frame-counters.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c09-local)。

<a id="m10-c09-p06-next"></a>

**已交付（有限静态）：** [C09-P06 ARGB 位图着色](../../checklists/m10-abi/c09-p06-argb-tint.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c09-local)。

<a id="m10-c09-p07-next"></a>

**已交付（有限支持）：** [C09-P07 共享布局与原文件对账](../../checklists/m10-abi/c09-p07-native-layout-reconciliation.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c09-local)。

<a id="m10-c10-p01-next"></a>

**已交付（有限支持）：** [C10-P01 control util 预编译头](../../checklists/m10-abi/c10-p01-util-pch.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c10-local)。

<a id="m10-c11-p01-next"></a>

**已交付（有限支持）：** [C11-P01 control util 项目与链接合同](../../checklists/m10-abi/c11-p01-util-project.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#c11-local)。

<a id="m10-i01-p01-next"></a>

**已交付（有限静态）：** [I01-P01 组合锁、复制与资源导入首窗](../../checklists/m10-abi/i01-p01-lock-copy-resource-imports.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p02-next"></a>

**已交付（有限支持）：** [I01-P02 通道及呈现导入](../../checklists/m10-abi/i01-p02-channel-imports.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p03-next"></a>

**已交付（有限支持）：** [I01-P03 命令发送导入](../../checklists/m10-abi/i01-p03-command-imports.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p04-next"></a>

**已交付（有限支持）：** [I01-P04 资源释放、通知与通道消息导入](../../checklists/m10-abi/i01-p04-channel-message-imports.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p05-next"></a>

**已交付（有限支持）：** [I01-P05 通道消息声明与布局](../../checklists/m10-abi/i01-p05-message-layout.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p06-next"></a>

**已交付（有限静态）：** [I01-P06 通道创建、句柄状态与关闭](../../checklists/m10-abi/i01-p06-channel-lifetime.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p07-next"></a>

**已交付（有限静态）：** [I01-P07 通道闭批、提交、同步刷新与呈现](../../checklists/m10-abi/i01-p07-channel-submit.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p08-next"></a>

**已交付（有限静态）：** [I01-P08 通道资源句柄包装](../../checklists/m10-abi/i01-p08-channel-resources.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p09-next"></a>

**已交付（有限静态）：** [I01-P09 普通与分段命令包装](../../checklists/m10-abi/i01-p09-channel-command.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p10-next"></a>

**已交付（有限静态）：** [I01-P10 位图源与媒体 SafeHandle 命令](../../checklists/m10-abi/i01-p10-channel-safehandles.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p11-next"></a>

**已交付（有限静态）：** [I01-P11 通道查询与消息](../../checklists/m10-abi/i01-p11-channel-notifications.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p12-next"></a>

**已交付（有限静态）：** [I01-P12 单通道资源结构](../../checklists/m10-abi/i01-p12-single-channel-resource.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p13-next"></a>

**已交付（有限静态）：** [I01-P13 资源句柄布局与值操作](../../checklists/m10-abi/i01-p13-resource-handle.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p14-next"></a>

**已交付（有限静态）：** [I01-P14 泛型单项优化映射核心](../../checklists/m10-abi/i01-p14-generic-map-core.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p15-next"></a>

**已交付（有限静态）：** [I01-P15 泛型映射读取与索引](../../checklists/m10-abi/i01-p15-generic-map-read.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p16-next"></a>

**已交付（有限静态）：** [I01-P16 非泛型映射核心](../../checklists/m10-abi/i01-p16-map-core.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p17-next"></a>

**已交付（有限静态）：** [I01-P17 非泛型映射读取与索引](../../checklists/m10-abi/i01-p17-map-read.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p18-next"></a>

**已交付（有限静态）：** [I01-P18 多通道资源创建、复制与释放](../../checklists/m10-abi/i01-p18-multichannel-lifetime.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p19-next"></a>

**已交付（有限静态）：** [I01-P19 多通道资源查询](../../checklists/m10-abi/i01-p19-multichannel-query.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p20-next"></a>

**已交付（有限静态）：** [I01-P20 视觉节点首窗属性命令](../../checklists/m10-abi/i01-p20-visual-properties.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p21-next"></a>

**已交付（有限静态）：** [I01-P21 视觉节点透明度及相邻属性命令](../../checklists/m10-abi/i01-p21-visual-render-properties.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p22-next"></a>

**已交付（有限静态）：** [I01-P22 视觉子节点变更命令](../../checklists/m10-abi/i01-p22-visual-children.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p23-next"></a>

**已交付（有限静态）：** [I01-P23 视觉辅助线可变载荷命令](../../checklists/m10-abi/i01-p23-visual-guidelines.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p24-next"></a>

**已交付（有限静态）：** [I01-P24 三维视口节点命令](../../checklists/m10-abi/i01-p24-viewport3d.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p25-next"></a>

**已交付（有限静态）：** [I01-P25 三维视觉节点命令](../../checklists/m10-abi/i01-p25-visual3d.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p26-next"></a>

**已交付（有限静态）：** [I01-P26 合成目标 HWND 初始化与 DPI 变更](../../checklists/m10-abi/i01-p26-hwnd-target.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p27-next"></a>

**已交付（有限静态）：** [I01-P27 打印目标初始化及通用设置](../../checklists/m10-abi/i01-p27-generic-target.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p28-next"></a>

**已交付（有限静态）：** [I01-P28 窗口设置与失效提交](../../checklists/m10-abi/i01-p28-window-settings.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p29-next"></a>

**已交付（有限静态）：** [I01-P29 分区策略与 ETW 通知命令](../../checklists/m10-abi/i01-p29-tail-notifications.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p30-next"></a>

**已交付（有限支持）：** [I01-P30 资源接口声明族](../../checklists/m10-abi/i01-p30-resource-interface.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i01-p31-next"></a>

**已交付（有限对账）：** [I01-P31 原文件差集与项目纳入对账](../../checklists/m10-abi/i01-p31-source-reconciliation.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i01-local)。

<a id="m10-i02-p01-next"></a>

**已交付（有限支持）：** [I02-P01 生成脚本参数与输入契约（只读）](../../checklists/m10-abi/i02-p01-generator-entry.md)复核对应性、全文回读后一次同步三账；[计数](../../checklists/m10-abi/index.md#i02-local)。

<a id="m10-i02-p02-next"></a>

**已交付（有限静态）：** [I02-P02 模板块与外部文件分发](../../checklists/m10-abi/i02-p02-generator-blocks.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i02-local)。

<a id="m10-i02-p03-next"></a>

**已交付（有限静态）：** [I02-P03 C# 行转换](../../checklists/m10-abi/i02-p03-generator-csharp.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i02-local)。

<a id="m10-i02-p04-next"></a>

**已交付（有限静态）：** [I02-P04 C++ 行输出与脚本对账](../../checklists/m10-abi/i02-p04-generator-cpp-reconciliation.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i02-local)。

<a id="m10-i03-p01-next"></a>

**已交付（有限支持）：** [I03-P01 图形 include 生成项目](../../checklists/m10-abi/i03-p01-graphics-include-project.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i03-local)。

<a id="m10-i04-p01-next"></a>

**已交付（有限支持）：** [I04-P01 内部 GUID 声明与消费者](../../checklists/m10-abi/i04-p01-internal-guids.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i04-local)。

<a id="m10-i05-p01-next"></a>

**已交付（有限支持）：** [I05-P01 字符串注解条件与只读结果族](../../checklists/m10-abi/i05-p01-string-readonly-annotations.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i05-local)。

<a id="m10-i05-p02-next"></a>

**已交付（有限支持）：** [I05-P02 指针计数与后续活动注解](../../checklists/m10-abi/i05-p02-pointer-count-annotations.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i05-local)。

<a id="m10-i05-p03-next"></a>

**已交付（有限支持）：** [I05-P03 非分析分支注解差集](../../checklists/m10-abi/i05-p03-string-fallback.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i05-local)。

<a id="m10-i06-p01-next"></a>

**已交付（有限支持）：** [I06-P01 标准头聚合与条件宏](../../checklists/m10-abi/i06-p01-std-pch-types.md)全文回读并一次同步三账；[计数](../../checklists/m10-abi/index.md#i06-local)。

<a id="m10-i06-p02-next"></a>

**已交付：** [I06-P02 原生链表 API、分析宏与聚合支持对账](../../checklists/m10-abi/i06-p02-native-api-reconciliation.md) · [原账](../../checklists/m10-abi/checklist-003.md#i06-task) · [权威计数与父项](../../checklists/m10-abi/index.md#i06-local)。

**静态收口：** [I06 NE01／NE02 与正式待证处置](../../checklists/m10-abi/i06-static-closure.md#i06-disposition)。

<a id="m10-i07-next"></a>

**已交付（完整静态职责）：** [M10 I07 AV schema：定义、生成、消费与静态收口](../../checklists/m10-abi/i07-av-schema-static-closure.md)，全文回读后一次同步[原账](../../checklists/m10-abi/checklist-003.md#i07-task)与[权威账](../../checklists/m10-abi/index.md#i07-local)。NE01／NE02／NE03 静态差集处置闭合；1 个支持包、1 个既有物理键，方法 +0／+0；[NE04／NE05](../../checklists/m10-abi/i07-av-schema-static-closure.md#i07-disposition) 正式仍 `NeedsEvidence`，各正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i08-next"></a>

**已交付（完整静态职责）：** [M10 I08 DLL 名称静态对账](../../checklists/m10-abi/i08-dll-name-static-closure.md)全文回读后一次同步[原账](../../checklists/m10-abi/checklist-003.md#i08-task)与[权威账](../../checklists/m10-abi/index.md#i08-local)。NE01／NE02／NE03 静态闭合，1 个支持包、2 个既有物理键，方法 +0／+0；NE04／NE05 正式 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i09-next"></a>

**已交付（完整静态职责）：** [M10 I09 core schema](../../checklists/m10-abi/i09-core-schema-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-003.md#i09-task)与[权威账](../../checklists/m10-abi/index.md#i09-local)。NE01–NE03 闭合；有效生成、物理布局及真实消费 NE04／NE05 仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i10-next"></a>

**已交付（完整静态职责）：** [M10 I10 core types compat](../../checklists/m10-abi/i10-core-compat-static-closure.md)全文回读后一次同步[原账](../../checklists/m10-abi/checklist-003.md#i10-task)与[权威账](../../checklists/m10-abi/index.md#i10-local)。NE01–NE03 闭合，NE04／NE05 正式 `NeedsEvidence`；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i11-next"></a>

**已交付（完整静态职责）：** [M10 I11 effect 类型](../../checklists/m10-abi/i11-effect-types-static-closure.md)全文回读后一次同步[原账](../../checklists/m10-abi/checklist-003.md#i11-task)与[权威账](../../checklists/m10-abi/index.md#i11-local)。NE01–NE03 闭合，NE04／NE05 正式 `NeedsEvidence`；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i12-next"></a>

**已交付（完整静态职责）：** [M10 I12 HRESULT 静态对账](../../checklists/m10-abi/i12-hresult-static-closure.md)全文回读后一次同步[原账](../../checklists/m10-abi/checklist-003.md#i12-task)与[权威账](../../checklists/m10-abi/index.md#i12-local)。NE01–NE03 闭合；实际传播、异常映射及 D3DImage 差异的正式收据仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i13-next"></a>

**已交付（完整静态职责）：** [I13 DllImport 合同](../../checklists/m10-abi/i13-import-static-closure.md)全文回读并整包结转[原账](../../checklists/m10-abi/checklist-003.md#i13-task)和[权威账](../../checklists/m10-abi/index.md#i13-local)。NE01–NE03 闭合；正式绑定／运行仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i14-p01-next"></a>

**已交付（完整局部职责）：** [I14-P01 HRESULT 分类、转换与抛出](../../checklists/m10-abi/i14-p01-hresult-contract.md)全文回读并整包结转[原账](../../checklists/m10-abi/checklist-003.md#i14-task)与[权威账](../../checklists/m10-abi/index.md#i14-local)。不是 I14 父项完成；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i14-p02-next"></a>

**已交付（完整局部职责）：** [I14-P02 数据／布局](../../checklists/m10-abi/i14-p02-data-layout.md)全文回读后一次同步[原账](../../checklists/m10-abi/checklist-003.md#i14-task)与[权威账](../../checklists/m10-abi/index.md#i14-local)。方法 +0／+0，NE04／NE05 数据分支待证，不关闭 I14 父项。

<a id="m10-i14-p03-next"></a>

**已交付（完整静态职责）：** [I14-P03 接口／消费](../../checklists/m10-abi/i14-p03-interface-consumption.md)全文回读并一次同步[原账](../../checklists/m10-abi/checklist-003.md#i14-task)与[权威账](../../checklists/m10-abi/index.md#i14-local)。I14 静态门 NE01–NE03 闭合；正式 NE04／NE05 仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i15-next"></a>

**已交付（完整静态职责）：** [I15 render types](../../checklists/m10-abi/i15-render-types-static-closure.md)全文回读后整包结转[原账](../../checklists/m10-abi/checklist-003.md#i15-task)与[权威账](../../checklists/m10-abi/index.md#i15-local)。NE01–NE03 闭合；NE04／NE05 正式 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i16-next"></a>

**已交付（完整静态职责）：** [I16 SDK 版本](../../checklists/m10-abi/i16-sdk-version-static-closure.md)全文回读后整包结转[原账](../../checklists/m10-abi/checklist-003.md#i16-task)与[权威账](../../checklists/m10-abi/index.md#i16-local)。NE01–NE03 闭合，两个访问器已审；NE04／NE05 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i17-next"></a>

**已交付（完整静态职责）：** [I17 WIC private](../../checklists/m10-abi/i17-wic-private-static-closure.md)全文回读后整包结转[原账](../../checklists/m10-abi/checklist-003.md#i17-task)与[权威账](../../checklists/m10-abi/index.md#i17-local)。NE01–NE03 闭合，NE04／NE05 正式 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

原队列末尾的[静态未闭合差集](../../checklists/m10-abi/static-open-difference.md)已按三份原账落盘及全文回读。

<a id="m10-a12-closeout-next"></a>

**已交付（完整静态职责）：** [A12 API PCH](../../checklists/m10-abi/a12-pch-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#a12-task)与[权威账](../../checklists/m10-abi/index.md#a12-local)。A12-NE01 正式待证，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-d04-closeout-next"></a>

**已交付（完整静态职责）：** [D04 DLL PCH](../../checklists/m10-abi/d04-pch-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#d04-task)与[权威账](../../checklists/m10-abi/index.md#d04-local)。有效配置及产物正式待证，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c07-closeout-next"></a>

**已交付（完整静态职责）：** [C07 control DLL PCH](../../checklists/m10-abi/c07-control-dll-pch-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c07-task)、[权威账](../../checklists/m10-abi/index.md#c07-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际编译项和 PCH 配置仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c10-closeout-next"></a>

**已交付（完整静态职责）：** [C10 control util PCH](../../checklists/m10-abi/c10-control-util-pch-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c10-task)、[权威账](../../checklists/m10-abi/index.md#c10-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。PCH 同责组已静态收齐；有效配置及产物仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c08-closeout-next"></a>

**已交付（完整静态职责）：** [C08 control util 公共头](../../checklists/m10-abi/c08-control-common-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c08-task)、[权威账](../../checklists/m10-abi/index.md#c08-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际宏和产物仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c09-closeout-next"></a>

**已交付（完整静态职责）：** [C09 control util 对象及共享映射](../../checklists/m10-abi/c09-control-util-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c09-task)、[权威账](../../checklists/m10-abi/index.md#c09-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。生效 ABI 及运行仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c11-closeout-next"></a>

**已交付（完整静态职责）：** [C11 control util 项目](../../checklists/m10-abi/c11-control-util-project-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c11-task)、[权威账](../../checklists/m10-abi/index.md#c11-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效配置与实际链接仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c06-closeout-next"></a>

**已交付（完整静态职责）：** [C06 control DLL 项目](../../checklists/m10-abi/c06-control-dll-project-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c06-task)、[权威账](../../checklists/m10-abi/index.md#c06-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效编译与链接仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c05-closeout-next"></a>

**已交付（完整静态职责）：** [C05 control DLL 资源](../../checklists/m10-abi/c05-control-dll-resource-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c05-task)、[权威账](../../checklists/m10-abi/index.md#c05-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际输入及版本产物仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c04-closeout-next"></a>

**已交付（完整静态职责）：** [C04 control DLL 定义文件](../../checklists/m10-abi/c04-control-def-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c04-task)、[权威账](../../checklists/m10-abi/index.md#c04-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际 PE 与绑定仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c02-closeout-next"></a>

**已交付（完整静态职责）：** [C02 control DLL 原生导出](../../checklists/m10-abi/c02-control-exports-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c02-task)、[权威账](../../checklists/m10-abi/index.md#c02-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际 ABI 与绑定仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c03-closeout-next"></a>

**已交付（完整静态职责）：** [C03 control DLL 托管使用方](../../checklists/m10-abi/c03-control-managed-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c03-task)、[权威账](../../checklists/m10-abi/index.md#c03-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际纳入、ABI 与共享合同仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-c01-closeout-next"></a>

**已交付（完整静态职责）：** [C01 control DLL 入口](../../checklists/m10-abi/c01-control-entry-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#c01-task)、[权威账](../../checklists/m10-abi/index.md#c01-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。control 族已静态收齐；实际 CRT 与候选绑定仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-d07-closeout-next"></a>

**已交付（完整静态职责）：** [D07 主图形 DLL 项目](../../checklists/m10-abi/d07-wpfgfx-project-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#d07-task)、[权威账](../../checklists/m10-abi/index.md#d07-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效配置与实际链接仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-d06-closeout-next"></a>

**已交付（完整静态职责）：** [D06 主图形 DLL solution](../../checklists/m10-abi/d06-wpfgfx-solution-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#d06-task)、[权威账](../../checklists/m10-abi/index.md#d06-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际解析与产物仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-d05-closeout-next"></a>

**已交付（完整静态职责）：** [D05 主图形 DLL 定义文件](../../checklists/m10-abi/d05-wpfgfx-def-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#d05-task)、[权威账](../../checklists/m10-abi/index.md#d05-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际预处理、PE 和 ABI 仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-d03-closeout-next"></a>

**已交付（完整静态职责）：** [D03 主图形 DLL 资源](../../checklists/m10-abi/d03-wpfgfx-resource-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#d03-task)、[权威账](../../checklists/m10-abi/index.md#d03-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际资源仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-d02-closeout-next"></a>

**已交付（完整静态职责）：** [D02 主图形 DLL sources](../../checklists/m10-abi/d02-wpfgfx-sources-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-002.md#d02-task)、[权威账](../../checklists/m10-abi/index.md#d02-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际导入和链接仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-d01-closeout-next"></a>

**已交付（完整静态职责）：** [D01 主图形 DLL 入口](../../checklists/m10-abi/d01-wpfgfx-entry-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#d01-task)、[权威账](../../checklists/m10-abi/index.md#d01-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。主图形 DLL 族已静态收齐；实际入口及生命周期仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i03-closeout-next"></a>

**已交付（完整静态职责）：** [I03 图形 include 生成项目](../../checklists/m10-abi/i03-graphics-include-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-003.md#i03-task)、[权威账](../../checklists/m10-abi/index.md#i03-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效生成、增量及绑定仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i02-closeout-next"></a>

**已交付（完整静态职责）：** [I02 schema 生成脚本](../../checklists/m10-abi/i02-gencode-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-003.md#i02-task)、[权威账](../../checklists/m10-abi/index.md#i02-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际生成闭包与产物仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i04-closeout-next"></a>

**已交付（完整静态职责）：** [I04 内部 GUID](../../checklists/m10-abi/i04-internal-guids-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-003.md#i04-task)、[权威账](../../checklists/m10-abi/index.md#i04-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效链接和接口身份仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i05-closeout-next"></a>

**已交付（完整静态职责）：** [I05 字符串注解](../../checklists/m10-abi/i05-string-annotations-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-003.md#i05-task)、[权威账](../../checklists/m10-abi/index.md#i05-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际宏与分析效果仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-i01-closeout-next"></a>

**已交付（完整静态职责）：** [I01 托管前端](../../checklists/m10-abi/i01-managed-frontend-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-003.md#i01-task)、[权威账](../../checklists/m10-abi/index.md#i01-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。I 域静态收齐；有效纳入、绑定及运行合同仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a13-closeout-next"></a>

**已交付（完整静态职责）：** [A13 API 项目](../../checklists/m10-abi/a13-api-project-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#a13-task)、[权威账](../../checklists/m10-abi/index.md#a13-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效配置、PCH 和链接仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a14-closeout-next"></a>

**已交付（完整静态职责）：** [A14 API 聚合头](../../checklists/m10-abi/a14-api-include-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#a14-task)、[权威账](../../checklists/m10-abi/index.md#a14-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效预处理与声明可见性仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a15-closeout-next"></a>

**已交付（完整静态职责）：** [A15 API 渲染上下文头](../../checklists/m10-abi/a15-rendercontext-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#a15-task)、[权威账](../../checklists/m10-abi/index.md#a15-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际状态、引用和寿命合同仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a16-closeout-next"></a>

**已交付（完整静态职责）：** [A16 API 导出源](../../checklists/m10-abi/a16-api-exports-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#a16-task)、[权威账](../../checklists/m10-abi/index.md#a16-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。实际导出、ABI 和运行合同仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a11-closeout-next"></a>

**已交付（完整静态职责）：** [A11 API 工具](../../checklists/m10-abi/a11-api-utils-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#a11-task)、[权威账](../../checklists/m10-abi/index.md#a11-local)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效绑定与运行合同仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a10-closeout-next"></a>

**已交付（完整静态职责）：** [A10 Shader](../../checklists/m10-abi/a10-shader-static-closure.md)全文回读后一次结转[原账](../../checklists/m10-abi/checklist-001.md#a10-task)、[权威账](../../checklists/m10-abi/index.md#a10-macro-closeout)及[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。补类内分配／COM 定义；实际绑定与 ABI 仍 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m10-a09-closeout-next"></a>

**已交付（完整静态职责）：** [A09 渲染状态](../../checklists/m10-abi/a09-renderstate-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a09-task)、[权威账](../../checklists/m10-abi/index.md#a09-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式验收仍待证。

<a id="m10-a08-closeout-next"></a>

**已交付（完整静态职责）：** [A08 网格](../../checklists/m10-abi/a08-mesh3d-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a08-task)、[权威账](../../checklists/m10-abi/index.md#a08-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式验收仍待证。

<a id="m10-a07-closeout-next"></a>

**已交付（完整静态职责）：** [A07 光源对象](../../checklists/m10-abi/a07-lights-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式验收仍待证。

<a id="m10-a06-closeout-next"></a>

**已交付（完整静态职责）：** [A06 光源数据](../../checklists/m10-abi/a06-lightdata-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式验收仍待证。

<a id="m10-a05-closeout-next"></a>

**已交付（完整静态职责）：** [A05 API 工厂](../../checklists/m10-abi/a05-factory-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。有效绑定、ABI 与运行合同正式待证。

<a id="m10-a04-closeout-next"></a>

**已交付（完整静态职责）：** [A04 编解码器工厂](../../checklists/m10-abi/a04-codec-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a04-task)、[权威账](../../checklists/m10-abi/index.md#a04-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式验收仍待证。

<a id="m10-a03-closeout-next"></a>

**已交付（完整静态职责）：** [A03 画刷对象](../../checklists/m10-abi/a03-brush-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a03-task)、[权威账](../../checklists/m10-abi/index.md#a03-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式验收仍待证。

<a id="m10-a02-closeout-next"></a>

**已交付（完整静态职责）：** [A02 基础画刷](../../checklists/m10-abi/a02-basebrush-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a02-task)、[权威账](../../checklists/m10-abi/index.md#a02-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式待证保留。

<a id="m10-a01-closeout-next"></a>

**已交付（完整静态职责）：** [A01 API 基类](../../checklists/m10-abi/a01-base-static-closure.md)全文回读后结转[原账](../../checklists/m10-abi/checklist-001.md#a01-local-template-reviewed)、[权威账](../../checklists/m10-abi/index.md#a01-closeout)与[差集](../../checklists/m10-abi/static-open-difference.md#closeout-delta)。正式验收保留。

<a id="m10-module-static-verification-next"></a>

**已交付（模块核验的完整 A01 职责段）：** [模块核验记录](../../checklists/m10-abi/module-static-verification.md)原文已全文回读；[A01 反查](../../checklists/m10-abi/module-verification-a01.md)已落盘并全文回读。12 个既有签名双向差集 0／0，3 个 K0 边回 A16，不列 A01 CandidateOnly；A01-NE01 保留。模块物理差集 0 组／0 文件，签名、CandidateOnly、问题／待证的模块级差集未清零；正式父门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（模块核验的完整 A02 职责段）：** [A02 证据组合](../../checklists/m10-abi/module-verification-a02.md)落盘并全文回读后，一次结转[原组](../../checklists/m10-abi/checklist-001.md#a02-task)及[模块核验账](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。签名和已登记待证双向差集均为 0／0；K3 对照不增本地 CandidateOnly，完整候选差集仍待证。不重审、不改正式门。

**已交付（模块核验的完整 A03 职责段）：** [共用对账](../../checklists/m10-abi/module-verification-a03-a11.md#group-reconciliation)落盘并全文回读后，一次同步[原组](../../checklists/m10-abi/checklist-001.md#a03-task)、[权威账](../../checklists/m10-abi/index.md#a03-closeout)与[模块核验范围](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。A03 签名和已登记待证双向差集均为 0／0；A03-NE01 未关闭。A04–A11 只核汇总，不结转各组完整职责，不改正式门。

**已交付（模块核验的完整 A04 职责段）：** [A04 证据](../../checklists/m10-abi/module-verification-a03-a11.md#a04-verification)落盘并全文回读后，结转[原组](../../checklists/m10-abi/checklist-001.md#a04-task)、[权威账](../../checklists/m10-abi/index.md#a04-closeout)与[模块核验范围](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。物理、签名与已登记待证双向差集均为 0／0；K2 已登记回边不增本地 CandidateOnly，候选全集待证；A04-NE01 保持开放。

**已交付（模块核验的完整 A05 职责段）：** [A05 证据](../../checklists/m10-abi/module-verification-a03-a11.md#a05-verification)落盘并全文回读后，结转[原组](../../checklists/m10-abi/checklist-001.md#a05-task)、[权威账](../../checklists/m10-abi/index.md#a05-closeout)与[模块核验范围](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。物理、签名与已登记待证双向差集均为 0／0；K1/K2 已登记回边不增本地 CandidateOnly，候选全集待证；A05-NE01 保持开放。

**已交付（A06 模块核验）：** [证据](../../checklists/m10-abi/module-verification-a03-a11.md#a06-verification)全文回读后结转[原组](../../checklists/m10-abi/checklist-001.md#a06-task)、[权威账](../../checklists/m10-abi/index.md#a06-closeout)和[模块账](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。41 个既有键及 8 项开放待证双向对账无差；K4 候选全集仍待证。

**已交付（A07 模块核验）：** [证据](../../checklists/m10-abi/module-verification-a03-a11.md#a07-verification)全文回读后结转[原组](../../checklists/m10-abi/checklist-001.md#a07-task)、[权威账](../../checklists/m10-abi/index.md#a07-closeout)和[模块账](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。45 个既有键及 6 项开放待证双向对账无差；K4 候选全集仍待证。

**已交付（A08→A11 模块核验）：** [各组证据](../../checklists/m10-abi/module-verification-a03-a11.md#a08-verification)依序落盘并全文回读后，一次结转四组原账、权威账和[模块账](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。减 4 组／8 文件、116 个既有签名，25 项待证仍开放；全量候选和 K9 未闭。

**已交付（A12 API PCH 模块核验）：** [证据](../../checklists/m10-abi/module-verification-a03-a11.md#a12-verification)落盘并全文回读后，结转原组、权威账和模块账。减 1 组／2 文件、0 个签名，A12-NE01 保持开放；K9 两条线索未结转。

**已交付（A13→A16→D01→D07，按队列连续核验）：** [一文档组合证据](../../checklists/m10-abi/module-verification-a13-d07.md)全文回读后一次同步原账 001/002、权威账及[模块账](../../checklists/m10-abi/module-static-verification.md#已结转与剩余核验范围)。组级覆盖减 11 组／12 文件、74 个既有签名；A16 和 D01–D07 的组级回链不清零逐包差集，正式待证、候选全集与 K9 缺口保留。

**已交付（C01→C11→I01→I17 组级覆盖）：** [组合证据与逐组缺口](../../checklists/m10-abi/module-verification-c01-i17.md)及[模块收尾底账](../../checklists/m10-abi/module-candidate-issue-difference.md)均已落盘全文回读后一次同步原账 002/003、权威账与模块账。本批减 28 组／34 文件、199 个既有签名，组级差集清零；K9 两条诊断的文本归属已核，未判候选全集或逐包问题清零。

**已交付（A16 P14–P47 → D01–D07 问题双向回链）：** [证据](../../checklists/m10-abi/module-issue-reconciliation-a16-d07.md)先落盘并全文回读，再一次结转原组、权威账及模块差集。8 组／53 包归并为 42 个开放追踪簇（A16 32、D 域 10），不销项、不重计；方法 +0／+0。

**已交付（C01–C04 → C05–C11 问题双向回链）：** [C 全域证据](../../checklists/m10-abi/module-issue-reconciliation-c01-c11.md)全文回读后一次结转，11 组／35 包／24 个开放追踪簇，不销项、不重计。

**已交付（I01 → I02–I05 问题双向回链）：** [托管前端与生成／声明支持证据](../../checklists/m10-abi/module-issue-reconciliation-i01-i05.md)全文回读后一次结转，5 组／40 包／17 个开放追踪簇，不销项、不重计。

**已交付（I06–I17 与整体已登记问题对账）：** [证据](../../checklists/m10-abi/module-issue-reconciliation-i06-i17.md)全文回读后结转 35 个静态处置键与 24 个正式未证键；51 组已登记文档往返差集 0／0 组，不销项、不重计。

**已启动（M10 候选静态范围鉴别）：** [范围证据](../../checklists/m10-abi/module-candidate-static-scope.md)全文回读后结转；区分生产、诊断、生成／外部，定位一条 Core 命名候选待反配，未判 CandidateOnly。

**已交付（M10 限定命名枚举）：** [Core/Common/Shared → Abi 及 DEF 反配](../../checklists/m10-abi/module-candidate-named-exports.md)已全文回读并一次结转[权威账](../../checklists/m10-abi/index.md#m10-candidate-named-local)、D05/C04 与差集账；不关模块门。

**已交付（Core／milctrl 限定静态处置）：** [参考版本及异名负证](../../checklists/m10-abi/module-candidate-residual-contracts.md)落盘全文回读后结转 D05/C04、差集与权威账；不清名称差集、不关闭正式待证。

**已交付（M10 候选签名余差及六项门复核）：** [签名余差](../../checklists/m10-abi/module-candidate-signature-delta.md)、[门裁决](../../checklists/m10-abi/module-static-gate-residual.md)先落盘并全文回读后结转。限定的主 DEF 声明索引及原组文件路径子项已闭；模块静态总门未闭。

**已交付（M10 A16-P14/P15 COM 对象生产—消费差集）：** [证据](../../checklists/m10-abi/a16-p14-p15-com-object-delta.md)落盘并全文回读后一次结转；仓内对象来源、接口身份及引用/释放边已分流，两个原待证簇保留，不重计签名、候选或问题，不关模块门。

**已交付（M10 A16-P16 位图目标合同余差）：** [证据](../../checklists/m10-abi/a16-p16-bitmap-target-delta.md)已全文回读并一次结转；两入口的数值、分支、失败写槽和所有权已静态处置，原正式簇保留。

**已交付（M10 A16-P17 工厂媒体合同余差）：** [证据](../../checklists/m10-abi/a16-p17-factory-media-delta.md)已全文回读并一次结转；源端分派、失败读槽及直接引用已处置，正式簇保留。

**已交付（M10 A16-P18 模块资源借用余差）：** [证据](../../checklists/m10-abi/a16-p18-load-resource-delta.md)全文回读后一次结转；主 EXE 归属、失败消费者和借用界限已处置，正式簇保留。

**已交付（M10 A16-P19–P20 位图目标直接消费合同）：** [组合证据](../../checklists/m10-abi/a16-p19-p20-target-consumer-delta.md)全文回读后一次结转两个原键：取位图的 WIC 输出与临时引用、清屏空裁剪与 x86 条件；正式簇保留。

**已交付（M10 A16-P21 媒体生命周期直接合同）：** [证据](../../checklists/m10-abi/a16-p21-media-lifecycle-delta.md)全文回读后一次结转；三个原键的直接调用、字符串、停止及关闭边已处置，正式簇保留。

**已交付（M10 A16-P22–P23 媒体位置与数值控制直接合同）：** [组合证据](../../checklists/m10-abi/a16-p22-p23-media-numeric-delta.md)全文回读后一次结转，五个原键各有证据，两个正式簇保留。

**已交付（M10 A16-P24–P25 媒体交互与加载状态直接合同）：** [组合证据](../../checklists/m10-abi/a16-p24-p25-media-loading-delta.md)全文回读后一次结转；五个原键、两个直接静态包余差处置，正式原簇各留，不重计。

**已交付（M10 A16-P26–P27 媒体能力与元数据直接读取合同）：** [组合证据](../../checklists/m10-abi/a16-p26-p27-media-metadata-delta.md)全文回读后一次结转；五个原键、两个直接静态包余差处置，正式原簇各留，不重计。

**已交付（M10 A16-P28 媒体帧更新、关闭与进程退出直接通知合同）：** [证据](../../checklists/m10-abi/a16-p28-media-notification-delta.md)全文回读后一次结转；三个原键的消费、返回和释放余差已处置，原正式簇保留，不重计。

**已交付（M10 A16-P29–P32 软件双缓冲位图直接合同）：** [组合证据](../../checklists/m10-abi/a16-p29-p32-double-buffer-delta.md)全文回读后一次结转，四包四原键的生产、背缓冲、复制提交和写保护直接差异已处置；四正式簇保留，不重计。

**已交付（M10 A16-P33–P38、P44 托管流桥直接合同）：** [组合证据](../../checklists/m10-abi/a16-p33-p38-p44-managed-stream-delta.md)全文回读后一次结转，18 显式键与 3 内联键直接余差已处置，七正式簇保留，不重计。

**已交付（M10 A16-P39 事件代理创建、保活与释放）：** [证据](../../checklists/m10-abi/a16-p39-event-proxy-delta.md)全文回读后一次结转，一原键的生产/接管/消费余差已处置，原正式簇保留。

**已交付（M10 A16-P40 系统参数更新与显示策略）：** [证据](../../checklists/m10-abi/a16-p40-display-policy-delta.md)全文回读后一次结转，一原键的信号、显示集和候选策略直接消费差异已处置，原正式簇保留。

**已交付（M10 A16-P41 WIC 生产及三查询）：** [证据](../../checklists/m10-abi/a16-p41-wic-color-context-delta.md)全文回读后一次结转，三原键直接余差已处置，原正式簇保留。

**已交付（M10 A16 P45–P46 及 P42／P43／P47 终账）：** [证据](../../checklists/m10-abi/a16-p45-p47-remaining-static-delta.md)全文回读后一次结转，六宏键和共享支持的直接余差已处置；1 文件、66 键、34 包归 32 开放簇，限定直接静态差集为 0，不销项。

**已交付（M10 D03 版本资源生成与消费静态补证）：** [证据](../../checklists/m10-abi/d03-native-version-producer-delta.md)全文回读后一次结转；已定位仓内 SDK 的生成调用及 RC 搜索/扩展资源链，外部有效输入及实际资源留原簇。

**已交付（M10 D01 入口桩与生命周期）：** [证据](../../checklists/m10-abi/d01-entry-lifecycle-delta.md)全文回读后一次结转；原入口桩和生命周期直接文本链及候选生成边界已核，正式簇保留。

**已交付（M10 D02／D04–D07 主 DLL 构建及导出支持）：** [证据](../../checklists/m10-abi/d02-d04-d07-main-dll-support-delta.md)全文回读后一次结转；5 组／6 原键／15 包的限定仓内前置差集为 0，8 正式簇保留。D02 历史消费未定位，不判弃用；未物化产物与运行分列。

**已交付（M10 C01、C04–C08、C10–C11 control DLL／util 构建支持）：** [证据](../../checklists/m10-abi/c01-c04-c08-c10-c11-control-build-delta.md)全文回读后同次结转；8 组／9 原键／8 包的限定仓内前置差集为 0，8 正式簇保留。不重计方法、出口或问题。

**已交付（M10 C02／C03／C09 control 四出口接入、出参与对象寿命）：** [证据](../../checklists/m10-abi/c02-c03-c09-control-access-lifetime-delta.md)全文回读后一次结转；7 个原簇的限定静态余边已处置，保留异名前缀负证、生产侧后续失败清理缺口与裸指针保活边界，正式簇不销项，四原名仍 `Unmapped / NeedsEvidence`。

**已交付（M10 C03／C09 共享布局与渲染标志、着色消费）：** [证据](../../checklists/m10-abi/c03-c09-control-layout-render-flags-delta.md)全文回读后一次结转；5 个既有簇限定仓内余差为 0，有效布局、实际同步与渲染保留待证，不复计。

**已交付（M10 C03／C09 统计生产、单位及复位）：** [证据](../../checklists/m10-abi/c03-c09-control-statistics-delta.md)全文回读后一次结转，4 个余簇限定静态边已处置。C 域 24 个正式簇均留原 owner（8＋7＋5＋4），四个控制出口候选映射不变。

**已交付（M10 I01-P31 托管前端纳入与配置）：** [证据](../../checklists/m10-abi/i01-p31-frontend-source-config-delta.md)全文回读后一次结转；已区分 Common、I01、control 同名文件及两条生成配置，I01 有效纳入和选支仍未证，原簇保留。

**已交付（M10 I02／I03 schema 生成与发布支持）：** [证据](../../checklists/m10-abi/i02-i03-schema-generation-support-delta.md)全文回读后一次结转；3 簇仓内前置与声明缺口已处置，历史 targets、有效输入与真实发布留原簇，M12 副本不重计。

**已交付（M10 I04 内部 GUID 定义宏、存储与身份消费）：** [证据](../../checklists/m10-abi/i04-guid-storage-consumption-delta.md)全文回读后一次结转；1 个既有簇、8 条活动宏，仓内前置与直接消费已处置，唯一存储、有效链接和实际 QI 保留待证。

**已交付（M10 I05-P01–P03 SAL 只读结果、指针计数及空宏回退）：** [证据](../../checklists/m10-abi/i05-sal-consumer-contract-delta.md)全文回读后一次结转，1 个既有簇限定静态余边已处置；SDK 展开和实际分析留原簇。I06–I17 复用已有[静态处置](../../checklists/m10-abi/module-issue-reconciliation-i06-i17.md#i06-i17-issues)，不重领历史项。

**已交付（M10 I01-P01–P05 组合锁、复制、19 导入与消息直接合同）：** [证据](../../checklists/m10-abi/i01-p01-p05-direct-import-message-delta.md)全文回读后一次结转；2 簇限定静态余边已处置，保留短缓冲仍出队、实际消息布局和绑定待证，不重计。

**已交付（M10 I01-P06–P11 通道寿命、提交、记录器及通知）：** [证据](../../checklists/m10-abi/i01-p06-p11-channel-direct-delta.md)全文回读后一次结转；3 簇限定静态边已处置。原跨线程 Present 不是 no-op，媒体/位图传输引用分列，失败重试、丢批清理及通知交错留原簇。

**已交付（M10 I01-P12–P19、P30 资源键、映射容器与分发）：** [证据](../../checklists/m10-abi/i01-resource-map-dispatch-delta.md)全文回读后一次结转；3 簇限定静态边已处置，源批交接及真实实现分支有据，复制、并发及记录失败留原簇。

**已交付（M10 I01-P20–P25 视觉树与 3D 命令）：** [证据](../../checklists/m10-abi/i01-visual-tree-3d-direct-delta.md)全文回读后一次结转，2 簇的限定静态余边已处置；实际布局、条件路由及行为仍待证。

**已交付（M10 I01-P26–P29 窗口、通用目标及策略事件）：** [证据](../../checklists/m10-abi/i01-p26-p29-window-policy-direct-delta.md)全文回读后一次结转；I01 最后一簇的仓内直边已处置，12 个正式簇仍开放。

**已交付（M10 静态总门六项余差诊断）：** [现态证据](../../checklists/m10-abi/module-static-gate-current-diagnosis.md)全文回读后一次结转；保留物理路径既有勾选及限定候选子项，方法分母、逐项支持/映射/待证处置和全链闭包不清零。产物与运行分列。

**已交付（M10 A01-NE01 有界对象生产与存储期）：** [证据](../../checklists/m10-abi/a01-ne01-object-production-delta.md)全文回读后一次结转；区分堆交付与成员 NoRef、标准 IUnknown 与私有绘制槽。只闭已核直边，原簇、其余对象边界和有效绑定不销项。

**已交付（M10 A02-P01–P05 渐变数据生产、追加／复制与采样前置）：** [证据](../../checklists/m10-abi/a02-p01-p05-direct-gradient-data-delta.md)全文回读后一次结转；本片原始定义至签名框双向无差，平铺／剪枝、stop 基数及精度投影、别名和失败点已分列。原待证不销项，方法不重计。

**已交付（M10 A02-P06–P08 透明度、渐变属性和端点消费）：** [证据](../../checklists/m10-abi/a02-p06-p08-direct-gradient-render-delta.md)全文回读后一次结转；独立定义反查无差，补协议接入、缓存分支和硬件焦点读边，原待证不销项。

**已交付（M10 A02-P09–P12 借用视图、更新／失败与生灭；A02 独立定义总对账）：** [证据](../../checklists/m10-abi/a02-p09-p12-direct-lifetime-and-definition-reconciliation.md)全文回读后一次结转；两原文件的显式定义至原签名框双向无差，限定直接静态处置完成。原 12 簇保留；实际候选接线、有效配置、持有及 ABI 不由此闭合。

**已交付（M10 A03-NE01 画刷生产、存储期与定义反查）：** [三页证据](../../checklists/m10-abi/a03-ne01-definition-reconciliation.md)全文回读后一次结转；限定直边与 K3 文本对照已处置，原两文件及类内宏 115 键双向差集 0／0、重复 0，原簇不销项。

**已交付（M10 A04-NE01 编解码器工厂缓存、调用与失败输出）：** [证据](../../checklists/m10-abi/a04-ne01-codec-cache-direct-delta.md)全文回读后一次结转；缓存和外部调用的限定负证与实际可见的相邻 WIC 路径分列，原 3 个条件键双向差集 0／0，原簇不销项。

**已交付（M10 A05-NE01 工厂出口直接消费、初始化失败与寿命）：** [证据](../../checklists/m10-abi/a05-ne01-factory-consumer-lifetime-delta.md)全文回读后一次结转；24 键传递对账双向差集及重复均 0，净减 3 束直接静态余边，原簇不销项、方法不重计。

**已交付（M10 A06 NE01–NE08 光照聚合直接余差）：** [证据](../../checklists/m10-abi/a06-ne01-ne08-lightdata-direct-delta.md)全文回读后一次结转；41 键传递对账双向差集及重复均 0，净减 4 束直接静态余边，8 个原簇不销项、方法不重计。

**已交付（M10 A07 NE01–NE06 分类光源直接余差）：** [证据](../../checklists/m10-abi/a07-ne01-ne06-light-resource-direct-delta.md)全文回读后一次结转；45 键传递对账双向差集及重复均 0，净减 4 束直接静态余边，6 个原簇不销项、方法不重计。

**已交付（M10 A08 NE01–NE10 网格发布与消费）：** [证据](../../checklists/m10-abi/a08-ne01-ne10-mesh-production-consumer-delta.md)全文回读后一次结转；38 键传递对账双向差集及重复均 0，净减 3 束直接静态余边，10 个原簇不销项、方法不重计。

**已交付（M10 A09 NE01–NE05 渲染状态）：** [证据](../../checklists/m10-abi/a09-ne01-ne05-renderstate-direct-delta.md)全文回读后一次结转；19 键往返差集及重复均 0，净减 3 束直边，5 簇不销项。

**已交付（M10 A10 NE01–NE09 着色器）：** [证据](../../checklists/m10-abi/a10-ne01-ne09-shader-material-direct-delta.md)全文回读后一次结转；58 键往返差集及重复均 0，净减 2 束直边，9 簇不销项。

**已交付（M10 A11-NE01 联合校验）：** [证据](../../checklists/m10-abi/a11-ne01-validation-direct-delta.md)全文回读后一次结转；1 键往返差集及重复均 0，净减 1 束直边，原簇不销项。

**已交付（M10 A12–A14 API 编译支持链）：** [三组证据](../../checklists/m10-abi/a12-a14-api-pch-project-include-direct-delta.md)全文回读后一次结转；4 物理键、0 本地签名，双向差集及重复均 0，净减 2 束直边，3 簇不销项。

**已交付（M10 A15 NE01／NE02 渲染上下文）：** [证据](../../checklists/m10-abi/a15-ne01-ne02-rendercontext-direct-delta.md)全文回读后一次结转；7 键双向差集及重复均 0，净减 3 束直边，2 簇不销项。

**已交付（M10 模块静态门第一批补差）：** [证据](../../checklists/m10-abi/module-static-gate-key-and-support-delta.md)全文回读后一次结转；API 共享实例、I02 子程序、C08 语句宏与 I14/M01 无名回调四项限定余差已处置。未新增静态门勾选，不重审 A16。

**已交付（M10 I01 原文件反查与模块仓内定义分母）：** [I01 双向证据](../../checklists/m10-abi/i01-original-definition-reverse-delta.md)与[模块分母证据](../../checklists/m10-abi/module-original-definition-denominator.md)已全文回读并结转；计数见[权威实框](../../checklists/m10-abi/index.md#模块验收门)，正式签名门不动。

**已交付并挂起（M10／I03 生效生成与发布）：** [有界核查与恢复输入](../../checklists/m10-abi/module-support-effective-input-gate.md)已全文回读。缺历史导入和同基线生效目标、Copy 与消费证据；保留相应支持验收与父门，不再重复搜索。四格 `NotRun` 不是此项阻碍。

**已交付（M10／I14b 本地软件位图目标槽 7／8／10）：** [三键证据](../../checklists/m10-abi/i14b-software-bitmap-target-slots-delta.md)落盘并全文回读后一次结转至 [I14 原归口](../../checklists/m10-abi/i14-p03-interface-consumption.md#i14-p03-disposition)。净减 3 条限定静态回配余边；A16 槽 9／4 不重审，正式问题及验收门不销项。

**唯一续接未登记：** 不从历史「下一」复领，也不在未核实前新开任务。已核的 M01／C07 N04 本地 Close 片已交付，剩同职责候选媒体类型查询与关闭状态、输出及 HRESULT 绑定；M02／Q15 的分派切片与局部对账已有交付，剩生成产物/实际包含、`DEBUG`、ABI 和生产 handler 绑定，不能把现有切片再登记为新职责。本次未确认一个尚未交付且可独立领取的职责；以后若有明确的新静态键，可依[串行规则](../../checklists/rules.md#紧凑交付约定q08-试点推广)从本入口单独领取，不以 M10 产物为前置。M10 现有缺件留原处：I14-NE04 有效槽/ABI 与绑定，I14-NE05 实际行为，I03 历史导入、有效生成、Copy 与消费；不重复搜索。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-s03-s04-effect-resource-next"></a>
**已交付（有限静态）：** [M08 S03／S04 效果着色器资源模板与 ID 声明](../../checklists/m08-device/index.md#s03-s04-effect-resource-local)已全文回读并一次结转：1 个支持包、2 个原文件键、8 组声明配对，known／原生静态 Reviewed 净增均为 0。两组由待核移入部分区，仍 `PendingExpansion`；正式分母和验收门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h02-complete-remainder-next"></a>
**已登记：** [H02b 头文件余窗](../../checklists/m08-device/h02-remainder-inventory.md#h02b-remainder-package)、[H02a:181–820](../../checklists/m08-device/h02-remainder-inventory.md#h02-remainder-next-window)、[821–2739](../../checklists/m08-device/h02-remainder-inventory.md#h02a-next-821)、[2740–4500](../../checklists/m08-device/h02-remainder-inventory.md#h02a-next-2740)及[4501–6519](../../checklists/m08-device/h02-remainder-inventory.md#h02a-window-4501)。后两窗原差集为 7 个定义。[B45 绘制计量到呈现发布](../../checklists/m08-device/checklist-001.md#h02-b45)两项已同步，随后 [B46 三个条件诊断](../../checklists/m08-device/checklist-001.md#h02-b46) 的证据和三条签名已回读，计数以 [H02 权威账](../../checklists/m08-device/index.md#h02-local)为准。两个 Shader 入口随后由 [B47](../../checklists/m08-device/methods-device-shader-profile-resource.md#h02-b47) 结转；头文件余项、宏及有效配置和完整方法分母仍待证；H02、M08 及全局正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="m08-h25-support-next"></a>
**已交付：** [H25 共享配置支持](../../checklists/m08-device/index.md#h25-support-local) 已在 M08 权威账一次结转并回读；H78/H79 保留原组，实际绑定仍待证。H02 的原待证保留，不重复 H03。原队列 [H04](../../plans/m08-device/queue-001.md#L15) 不挪位，G→L→A [前置](../../plans/m08-device/dependencies.md#每组通用风险前置键)仍未证。

<a id="m08-x10-factory-support-next"></a>
**已交付：** [X10/X11/X12 后端选择与工厂接线](../../checklists/m08-device/index.md#x10-factory-support-local)，一个有限静态支持包；保留三个原组，实际绑定待证，不改变正式门。

<a id="m08-x14-x36-common-support-next"></a>
**已交付：** [M08 X14/X36 DirectXLayer 公共表示](../../checklists/m08-device/index.md#x14-x36-common-support-local)已作为一个共同支持包结转并回读，原组保留。类型与布局线索、条件及直接依赖均已记录；有效绑定、SDK/ABI 和 X14 方法体留原处，不变更正式门。

<a id="m08-vector2-index-array-next"></a>
**已交付：** [M08 X19/X07/X33 二维向量索引与数组转换](../../checklists/m08-device/index.md#vector2-index-array-local)。X33 的 const 整数表达式不能与 X07 按值成员判等，余证留原组；正式门不动。

<a id="m08-vector34-index-array-next"></a>
**已交付：** [M08 三维／四维向量分量访问与定长快照](../../checklists/m08-device/index.md#vector34-index-array-local)。四个特化均有本地 const 整数索引成员，返回 `float` 值；数组是按分量顺序返回的独立值。生产绑定、ABI 和候选映射待证，不重开二维或正式门。

<a id="m08-vector3-bounding-box-next"></a>
**已交付：** [M08 三维网格轴对齐包围盒三个重载](../../checklists/m08-device/index.md#vector3-bounding-box-local)已结转并回读。X08、X34 各三定义，X20 仅配声明；零计数的 SDK 行为仍待证，正式门不动。

<a id="m08-vector3-normalize-next"></a>
**已交付：** [M08 三维向量归一化](../../checklists/m08-device/index.md#vector3-normalize-local)已落盘、回读并结转；X08、X34 各一定义，X20 只配声明。两层均按值返回且无零向量分流；D3DX 零输入行为、生产绑定与候选映射待证，正式门不动。

<a id="m08-vector3-length-sq-next"></a>
**已交付：** [M08 三维向量长度与积](../../checklists/m08-device/index.md#vector3-length-products-local)从 `length_sq()` 续接，合并平方长度、点积与叉积，X08、X34 各三个定义，X20 只配声明。距离仅有本包核到的调用侧组合证据，不造包装定义；正式门不动。

<a id="m08-vector3-value-transfer-next"></a>
**已交付：** [M08 三维向量值的构造、复制与表示交接](../../checklists/m08-device/index.md#vector3-value-transfer-local)已落盘、全文回读并一次结转。X20/X08/X34 分别新增 2／3／12 个定义；X02、X26 仅直接边，D3DX 默认值和有效 SDK 行为仍待证，正式门不动。

<a id="m08-vector3-arithmetic-next"></a>
**已交付：** [M08 三维向量逐分量算术与复合回写](../../checklists/m08-device/index.md#vector3-arithmetic-local)已落盘、回读并一次结转。派生／基类返回类型、两种回写路径、重载遮蔽及零除边界已记录；其他职责不重计，正式门不动。

<a id="m08-vector3-comparison-next"></a>
**已交付：** [M08 X26 三维向量基类值操作与比较](../../checklists/m08-device/index.md#vector3-base-local)的 9 条定义已落盘、全文回读并一次结转；含此前登记的 `==`、`!=`。X26 局部已知／已审定义各由 11 增至 20，正式门不动。

<a id="m08-x25-next"></a>
**已交付：** [M08 X25 二维向量基类整类正常静态](../../checklists/m08-device/index.md#vector2-base-local)，20 个显式定义逐签名一次结转；已记指针构造重复取首值及实际调用绑定、ABI、候选缺证。X25 正式组门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-x27-next"></a>
**已交付：** [M08 X27 四维向量基类整类正常静态](../../checklists/m08-device/index.md#vector4-base-local)，21 个显式定义逐键一次结转，含 X25–X27 共同判据及实际差异。派生转发只作边证；生产绑定、SDK／ABI、浮点和候选映射待证，正式门不动。

<a id="m08-x22-next"></a>
**已交付：** [M08 X22 颜色基类整类普通图形合同](../../checklists/m08-device/index.md#color-base-local)已落盘、全文回读并一次结转。按值乘除的源码差异、生产绑定、SDK／ABI 与候选映射留 X22 待证；X28 仅作直接边，正式门不动。

<a id="m08-x23-next"></a>
**已交付：** [M08 X23 矩阵基类普通图形合同](../../checklists/m08-device/index.md#matrix-base-local)已落盘、全文回读并一次结转。覆盖 4×4 表示、构造／转换、访问、逐项算术与比较；矩阵复合不归 X23。生产绑定、SDK／ABI、浮点和候选映射仍待证，正式门不动。

<a id="m08-matrix-backends-next"></a>
**已交付：** [M08 X04/X30 相邻后端矩阵复合与值操作](../../checklists/m08-device/index.md#matrix-backends-local)已一次结转：X04 22、X30 27，known／静态 Reviewed 各净增 49。原物理组与正式门不动；本次仅同步续接和排程分区，不重复计数。

<a id="m08-matrix-camera-projection-next"></a>
**已交付：** [M08 X04/X30 相机／投影](../../checklists/m08-device/index.md#matrix-camera-projection-local)已落盘、回读并一次结转：两后端各 4 个定义，known／静态 Reviewed 各净增 8，两个局部静态分子为 26／31。原物理组、正式门和运行状态不动。

<a id="m08-matrix-inverse-next"></a>
**已交付：** [M08 X04/X30 求逆／行列式／分解](../../checklists/m08-device/index.md#matrix-inverse-local)已落盘并一次结转；两后端的奇异判据、失败传播与输出状态分别留证，计数以 M08 权威账为准。正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不动。

<a id="m08-quaternion-value-next"></a>
**已交付：** [M08 X05/X17/X31 四元数普通值合同](../../checklists/m08-device/index.md#quaternion-value-local)已在紧凑账一次结转；可写索引与 const 自递归分开留证，两个声明、基类与 SDK 不计定义。正式门不动。

<a id="m08-x24-next"></a>
**已交付：** [M08 X24 XM 四元数基类普通值合同](../../checklists/m08-device/index.md#quaternion-base-local)已逐键落盘、全文回读并一次结转。标量乘除与四元数积区分记账；未重开 X05/X17/X31，正式门不动。

<a id="m08-x28-next"></a>
**已交付：** [M08 X28／X01／X13 颜色特化与公共模板](../../checklists/m08-device/index.md#color-specializations-local)已落盘、全文回读并一次结转。三个物理组及 owner 保留，本地显式方法各为 0；X22 与 SDK 不重计，正式门不动。

<a id="m08-x29-next"></a>
**已交付：** [M08 X29／X03／X15 扩展数学普通图形合同](../../checklists/m08-device/index.md#math-extensions-local)已全文回读并一次结转；两个特化各 6 个本地方法体，主模板 6 条声明不计定义。原物理组和正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-x16-next"></a>
**已交付：** [M08 X16／X19／X21 公共数学模板](../../checklists/m08-device/index.md#public-math-templates-local)已落盘、全文回读并一次结转。仅计三个本地转发构造，X04／X30／X23 与 X20 只回链；正式门不动。

<a id="m08-shader-compiler-ownership-next"></a>
**已交付：** [M08 X18／X06／X32 编译器归属与普通缓冲接口](../../checklists/m08-device/index.md#shader-compiler-ownership-local)一次结转；X02 仅附归属核对。实际编译与设备路径未展开，正式门不动。

<a id="m08-vector2-value-transfer-next"></a>
**已交付：** [M08 X07／X33 二维向量构造与赋值至类末](../../checklists/m08-device/index.md#vector2-value-transfer-local)已逐键落盘、回读并一次结转。索引／数组快照不重计，两份显式类体无剩余本地定义；X33 const 整数表达式、SDK 和生产绑定留原组待证，正式门不动。

<a id="m08-vector4-value-class-end-next"></a>
**已交付：** [M08 X09／X35 四维向量本地普通值合同至类末](../../checklists/m08-device/index.md#vector4-value-class-end-local)已逐键落盘、回读并一次结转。共性简表区分真实后端差异，索引及数组快照不重计，两份显式类体无剩余本地定义；SDK／ABI、实际生产绑定与候选映射留原组，正式门不动。

<a id="m08-x14-comparer-next"></a>
**已交付：** [X14 `comparer` 普通浮点边界](../../checklists/m08-device/methods-x14-comparer.md#x14-comparer-review)已落盘并回读，[权威账](../../checklists/m08-device/index.md#x14-comparer-local)一次结转两个定义。[36 组轻量分区](../../checklists/m08-device/methods-x14-comparer.md#x-partition-remainder)仅核账，不重审；正式门不动。

<a id="m08-shader-compile-next"></a>
**已交付：** [M08 X06／X32 普通着色器编译与诊断](../../checklists/m08-device/index.md#shader-compile-local)已逐键落盘、回读并一次结转。仅核 API 输入输出、诊断寿命及失败清理；X18 和缓冲不重计，正式门不动。

<a id="m08-shader-profile-next"></a>
**已交付：** [M08 X06／X32／H02 设备着色器 profile 与对象交接](../../checklists/m08-device/index.md#device-shader-profile-resource-local)已逐键落盘、回读并一次结转。两后端各两条 profile 定义及两个直接消费入口合为一包；创建助手、编译诊断和缓冲只回链，H69a 归还只作边证，正式门不动。

<a id="m08-pipeline-shader-ownership-next"></a>
**已交付：** [M08 H69a／H63a 管线着色器包装引用交接](../../checklists/m08-device/index.md#pipeline-shader-ownership-local)已逐键落盘、全文回读并一次结转。H69a 一条、H63a 三条，分别保留 R／S 归属；既有 profile／资源边只回链，正式门不动。

<a id="m08-pipeline-shader-consumer-next"></a>
**已交付：** [M08 H60a 管线着色器消费者](../../checklists/m08-device/index.md#pipeline-shader-consumer-local)已落盘、全文回读并一次结转。只计 H60a 一个定义；取得、绑定、归还和失败状态已核，H69a／H63a 引用交接及直接边不重计，正式门不动。

<a id="m08-shader-binding-state-next"></a>
**已交付：** [M08 H57a／H57b VS／PS 设备绑定状态](../../checklists/m08-device/index.md#shader-binding-state-local)已逐签名落盘、全文回读并一次结转。已核普通绑定、空绑定、同值跳过、提交失败后失效及本地引用边界；H67、设备转发及既有消费／持有证据不重计，正式门不动。

<a id="m08-shader-constant-state-next"></a>
**已交付：** [M08 H57 着色器常量寄存器状态](../../checklists/m08-device/index.md#shader-constant-state-local)。核对 VS／PS float4、PS int4／BOOL 缓存覆盖及失败失效，以及 VS 2D 标记交界；仅结转 H57a 新定义，[H02 B16](../../checklists/m08-device/checklist-001.md#h02-b16) 与 H67 只回链，正式门不动。

<a id="m08-transform-state-next"></a>
**已交付：** [M08 H57 普通变换状态与 2D／3D 提交](../../checklists/m08-device/index.md#transform-state-local)已逐键落盘、全文回读并一次结转（H57a 8、H57b 2）。已核变换缓存、固定功能／VS 的 2D／3D 切换及失败顺序；H02、H67、已审绑定／常量和管线边不重计，正式门不动。

<a id="m08-texcoord-index-state-next"></a>
**已交付：** [M08 H57 默认纹理坐标索引恢复](../../checklists/m08-device/index.md#texcoord-index-state-local)已逐键落盘、全文回读并一次结转（H57a 2、H57b 2）。只计逐阶段恢复链的四个定义；H02 B13、H67、外层管线和既有变换键不重计，正式门不动。

<a id="m08-vertex-input-state-next"></a>
**已交付：** [M08 H57 FVF／顶点流／索引流](../../checklists/m08-device/index.md#vertex-input-state-local)已逐键落盘、全文回读并一次结转（H57a 3、H57b 4）。FVF 与流 0 按提交结果更新槽，索引流强写不写回其槽；默认清流、设备包装和绘制只作边证，正式门不动。

<a id="m08-scissor-clip-state-next"></a>
**已交付：** [M08 H57 裁剪矩形及已设标记](../../checklists/m08-device/index.md#scissor-clip-state-local)已逐键落盘、全文回读并一次结转（H57a 3、H57b 5，含同一逻辑缓存的 `GetClip`／`SetClip`）。硬件 scissor 的判重、提交及失败失效与逻辑裁剪标记分开；H02 裁剪入口未重审，正式门不动。

<a id="m08-viewport-state-next"></a>
**已交付：** [M08 H57 普通视口提交与请求缓存读回](../../checklists/m08-device/index.md#viewport-state-local)已逐键落盘、全文回读并一次结转（H57a 1、H57b 1；局部 known／静态 Reviewed 各为 44）。提交失败仍写请求缓存，按值读回不代表设备状态。H02 B08／B10、设备包装、顶点缓冲读端和既有裁剪／变换仅回链，正式门不动。

<a id="m08-h57-texture-sampler-cluster-next"></a>
**已交付：** [M08 H57 纹理绑定、采样器与阶段禁用](../../checklists/m08-device/index.md#texture-sampler-cluster-local)按同一职责簇逐键落盘、全文回读并一次结转（H57a 3、H57b 2；局部 known／静态 Reviewed 各为 49）。阶段禁用不解绑纹理；缓存判重及提交失败后的失效已核。H02 B13、H67、默认状态、默认坐标索引和通用阶段写入链只回链，正式门不动。

<a id="m08-h57-render-state-slot-cluster-next"></a>
**已交付：** [M08 H57 通用 render-state 槽的写入、读回与 DBG 分支](../../checklists/m08-device/index.md#render-state-slot-cluster-local)已逐键落盘并一次结转。已核同值跳过、未知槽读回、设备提交失败后的缓存失效与 DBG 线框跳过；裁剪开关链与 H67 只回链，正式门不动。

<a id="m08-h57-depth-stencil-cluster-next"></a>
**已交付：** [M08 H57 深度模板绑定、尺寸与释放通知](../../checklists/m08-device/index.md#depth-stencil-cluster-local)已逐键落盘、全文回读并一次结转（H57a 2、H57b 2；局部 known／静态 Reviewed 各为 57）。已核同指针判重、提交失败后的未知槽与留存尺寸，以及匹配通知才解绑；H02 B09／B12 和 H67 只回链，正式门不动。

<a id="m08-h57-lifecycle-default-state-next"></a>
**已交付：** [M08 H57 管理器生命周期与默认状态](../../checklists/m08-device/index.md#lifecycle-default-state-local)五条已落盘、全文回读并一次结转；局部 known／静态 Reviewed 各 **57 → 62**（H57a 39、H57b 23），正式门不动。

<a id="m08-h57-dbg-support-next"></a>
**已交付：** [M08 H57 DBG 正常诊断支持表与已知宏实例归属](../../checklists/m08-device/index.md#h57-dbg-support-local)已落盘并回读，仅 `SetSupportedTable()` 单独结转，局部 known／静态 Reviewed 各 **62 → 63**（H57a 40、H57b 23）。宏实例仅记物理归属，H67 不移组；有效配置、目标展开与映射仍待证，正式门不动。

<a id="m08-h57-ex-handoff-next"></a>
**已交付：** [M08 H57 D3D9Ex 专用状态交接](../../checklists/m08-device/index.md#h57-ex-handoff-local)已落盘、全文回读并一次结转。正常参数与设备 `HRESULT` 原样传递，H57 缓存不变；Ex 可用性与生产调用守卫区分记录。局部 known／静态 Reviewed 各 **63 → 64**（H57a 40、H57b 24）。[职责粗核](../../checklists/m08-device/h57-remainder-clusters.md#h57-residual-scope)未发现另一个 H57 主要职责包，未审项保留，组与正式门不动。

<a id="m08-h67-state-table-contract-next"></a>
**已交付：** [M08 H67 通用状态表的判重、读回与失效](../../checklists/m08-device/methods-h67-state-table-contract.md#h67-state-table-contract-review)已落盘回读并按[权威账](../../checklists/m08-device/index.md#h67-state-table-contract-local)一次结转。普通设备缓存的同值跳过、未知不交付旧值、指针读回引用及失败失效已核；H57 只回链。[局部候选差异与验收](../../checklists/m08-device/methods-h67-state-table-contract.md#h67-state-table-contract-pending)仍待证，正式门不动。

<a id="m08-h67-state-table-lifecycle-support-next"></a>
**已交付：** [M08 H67 表槽存储生命周期与 DBG 支持位初始化／标记](../../checklists/m08-device/methods-h67-state-table-lifecycle-support.md#h67-lifecycle-support-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h67-state-table-lifecycle-support-local)。H67 局部 known／静态 Reviewed 各 **5 → 11**（H67b **+6**，含两个 DBG 条目助手）。首包定义、H57 和共享支持不重计；生产绑定、候选逐键映射及正式验收待证，正式门不动，四格 `NotRun`。

<a id="m08-h83-line-waffler-next"></a>
**已交付：** [M08 H83 线段分格与片段交付](../../checklists/m08-device/methods-h83-waffler.md#h83-line-waffler-review)已落盘回读；仅 `LineWaffler<T>::AddLine(const T &, const T &)` 按 [H83 权威账](../../checklists/m08-device/index.md#h83-line-waffler-local)一次结转。同格直送、跨格顺序及下游首错停止留证，候选等价和生产绑定待证，正式门不动。

<a id="m08-h83-triangle-waffler-next"></a>
**已交付：** [M08 H83 三角形分格与分片交付](../../checklists/m08-device/methods-h83-waffler.md#h83-triangle-waffler-package)已逐签名落盘回读，按[权威账](../../checklists/m08-device/index.md#h83-triangle-waffler-local)去重后一次结转。八种分格、绕序、退化、首错与成功码差异留证；生产绑定和候选验收待证，正式门不动。

<a id="m08-h84-waffling-notes-next"></a>
**已交付：** [M08 H84 分格与打包说明](../../checklists/m08-device/support-h84-waffling-notes.md#h84-waffling-notes-review)已全文核读并按[权威账](../../checklists/m08-device/index.md#h84-waffling-notes-local)一次结转。仅文档支持、零定义；不重计 H83，不展开缓冲提交，正式门不动。

<a id="m08-s05-drop-shadow-ps-next"></a>
**已交付：** [M08 S05 DropShadow 像素着色器](../../checklists/m08-device/methods-s05-drop-shadow-ps.md#s05-drop-shadow-ps-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#s05-drop-shadow-ps-local)，局部 known／静态 Reviewed 各 **0 → 1**。仅计普通采样／合成的 PS；同文件 VS、生产绑定、候选映射和验收仍待证，正式门不动。

<a id="m08-s06-horizontal-blur-ps-next"></a>
**已交付：** [M08 S06／S11 单输入 Blur PS](../../checklists/m08-device/methods-s06-s11-single-input-blur-ps.md#single-input-blur-ps-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#s06-s11-single-input-blur-ps-local)。同一普通加权采样合同按原轴和原组分别计键，各组局部 known／静态 Reviewed 各 **0 → 1**；VS、Multi、生产绑定与验收不在本批，正式门不动。

<a id="m08-s07-s12-multi-blur-ps-next"></a>
**已交付：** [M08 S07／S12 双输入 Blur PS](../../checklists/m08-device/methods-s07-s12-multi-blur-ps.md#multi-blur-ps-review)先核 S07，确认 S12 同合同后轻量合包；已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#s07-s12-multi-blur-ps-local)。两轴分别计键，各组局部 known／静态 Reviewed 各 **0 → 1**。先取 `s1` 累积颜色，再加 `s0` 加权样本；B/C 的上一批写入到下一批采样只作静态顺序证据。VS、生产绑定与验收待证，正式门不动。

<a id="m08-s08-pass-through-ps-next"></a>
**已交付：** [M08 S08 PassThrough PS／S10 直接 VS](../../checklists/m08-device/methods-s08-s10-pass-through.md#pass-through-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#s08-s10-pass-through-local)。S08 只采样 `s0`；S10 直接交接 `TEXCOORD0`，VS 2.0／3.0 的静态条目和宿主选择分别留证。原组各计一个定义，实际产物、运行绑定与验收待证，正式门不动。

<a id="m08-s09-shader-source-note-next"></a>
**已交付：** [M08 S09／S02 shader 源目录与生成说明](../../checklists/m08-device/support-s09-s02-shader-source-notes.md#shader-source-notes-review)已全文核读并按[权威账](../../checklists/m08-device/index.md#s09-s02-shader-source-notes-local)一次结转。原物理键分列，均为零定义；H79 只回链，未验证实际产物，正式门不动。

<a id="m08-h75-vertex-buffer-flush-next"></a>
**已交付：** [M08 H75 顶点缓冲提交与重用](../../checklists/m08-device/methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review)已逐定义勾选、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-vertex-buffer-flush-local)：局部 known／静态 Reviewed 各 **0 → 3**（H75a 1、H75b 2）。状态先于几何，首错停止；重置与输出写回均经共同出口，输出不证明成功。H02／H57、绘制分流与管线仅回链，正式门不动。

<a id="m08-h75-ordinary-draw-next"></a>
**已交付：** [M08 H75 普通缓冲的图元分流与有序提交](../../checklists/m08-device/methods-h75-vertex-buffer-flush.md#h75-ordinary-draw-review)已落盘回读并[一次结转](../../checklists/m08-device/index.md#h75-ordinary-draw-local)。四路有序提交、条带首尾裁剪、首错停止与只返回的清理出口已留证；候选生产等价待证，首包不重计，正式门不动。

<a id="m08-h75-buffer-reservation-next"></a>
**已交付：** [M08 H75 普通缓冲的顶点空间预留与容量跨界](../../checklists/m08-device/methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-buffer-reservation-local)。仅索引三角列表在普通阈值跨界时提交重置；容量、借用地址、失败交接及 C5 待证均已记录，正式门不动。

<a id="m08-h75-ordinary-vertex-write-next"></a>
**已交付：** [M08 H75 普通顶点写入与批内索引交接](../../checklists/m08-device/methods-h75-vertex-buffer-flush.md#h75-ordinary-vertex-write-review)六键已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-ordinary-vertex-write-local)。预留、提交及分格实现只回链；预计算索引不纳入，正式门不动。

<a id="m08-h75-format-expansion-next"></a>
**已交付：** [M08 H75 顶点格式转换器选择与扩展分流](../../checklists/m08-device/methods-h75-format-expansion.md#h75-format-expansion-review)六键已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-format-expansion-local)。C5 映射待证，正式门不动。

<a id="m08-h75-vertex-attribute-transfer-next"></a>
**已交付：** [M08 H75 共享顶点属性传输与逐字段扩展](../../checklists/m08-device/methods-h75-vertex-attribute-transfer.md#h75-vertex-attribute-transfer-review)已全文回读并[一次结转](../../checklists/m08-device/index.md#h75-vertex-attribute-transfer-local)。位置先于 UV、逐字段写入和 Diffuse 量化已留证；候选仍待证，正式门不动。

<a id="m08-h75-precomputed-indexed-submit-next"></a>
**已交付：** [M08 H75 预计算索引三角形的传输与提交](../../checklists/m08-device/methods-h75-precomputed-indexed-submit.md#h75-precomputed-indexed-submit-review)三键已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-precomputed-indexed-submit-local)；同合同的借用登记已纳入，既有转换与分流不重计。C5 待证，正式门不动；[有限对账及明显余项](../../checklists/m08-device/index.md#h75-local-reconciliation-boundary)不作完整盘点。

<a id="m08-h75-mapping-finalization-next"></a>
**已交付：** [M08 H75 普通顶点映射设置与终结](../../checklists/m08-device/methods-h75-mapping-finalization.md#h75-mapping-finalization-review)的小表已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-mapping-finalization-local)。三个普通设置入口及其落值方法与终结同包；分格、扫描和已审转换不计，C5 待证，正式门不动。

<a id="m08-h75-build-start-reset-next"></a>
**已交付：** [M08 H75 构建开端与缓冲重置](../../checklists/m08-device/index.md#h75-build-start-reset-local)五键已结转：开端、缓冲逻辑重置、视口快照读取及两层判空。局部 known／静态 Reviewed 各 **32 → 37**（**27 + 10**）；正式门不动。

<a id="m08-h75-waffle-mapping-packing-next"></a>
**已交付：** [M08 H75 分格映射与打包](../../checklists/m08-device/methods-h75-waffle-mapping-packing.md#h75-waffle-mapping-packing-review)九键已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-waffle-mapping-packing-local)。分格设置、接线及打包的顺序与失败合同已留证；H83 只回链，C5 待证，正式门不动。

<a id="m08-h75-outside-scan-closeout-next"></a>
**已交付：** [M08 H75 外部扫描区收尾](../../checklists/m08-device/methods-h75-outside-scan-closeout.md#h75-outside-scan-closeout-review)十键已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-outside-scan-closeout-local)：局部 known／静态 Reviewed 各 **46 → 56**（**36 + 20**）。封口、补缺、失败后部分几何及清理已留证；C5 待证，组和正式门不动。

<a id="m08-h75-complex-scan-next"></a>
**已交付：** [M08 H75 复合扫描线生成](../../checklists/m08-device/methods-h75-complex-scan.md#h75-complex-scan-review)三键已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-complex-scan-local)。覆盖选择、扫描分流、退化几何与首错后的状态已留证；候选生产绑定及验收待证，正式门不动。

<a id="m08-h75-trapezoid-next"></a>
**已交付：** [M08 H75 梯形生成](../../checklists/m08-device/methods-h75-trapezoid.md#h75-trapezoid-review)三键已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-trapezoid-local)；普通条带和分格三角同包，C5 待证，正式门不动。

<a id="m08-h75-local-reconciliation-next"></a>
**已交付：** [M08 H75 局部余项对账](../../checklists/m08-device/h75-local-reconciliation.md#h75-local-reconciliation-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-local-reconciliation-local)：局部 known／静态 Reviewed 各 **62 → 70**（**41 + 29**）。只结转 H75b 四组计数与借用共八键；剩余 **10 + 6** 个显式定义仅归簇登记。声明、模板实例、条件支持及候选／生产待证单列，正式门不动。

<a id="m08-h75-factory-format-lifecycle-next"></a>
**已交付：** [M08 H75 构建器选择、格式及生命周期](../../checklists/m08-device/h75-local-reconciliation.md#h75-factory-format-lifecycle-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h75-factory-format-lifecycle-local)。工厂、显式格式特化、构析及 FVF 交接同包；已勾定义及 H57 只回链，分配支持不计键，正式门不动。

<a id="m08-h75-vertex-fields-next"></a>
**已交付：** [M08 H75 字段表示与平行四边形收尾包](../../checklists/m08-device/h75-local-reconciliation.md#h75-final-four-review)已落盘、回读并[一次结转](../../checklists/m08-device/index.md#h75-final-four-local)。仅计本地已判的四个定义；未证支持、生产绑定及验收留 H75，正式门不动。

<a id="m08-h56-raster-geometry-next"></a>
**已交付（有限静态）：** M08 H56 [扫描覆盖与梯形交接](../../checklists/m08-device/checklist-003.md#h56-raster-geometry-review)已落盘、回读并[一次结转两键](../../checklists/m08-device/index.md#h56-raster-geometry-local)。H75 仅回链、不重计；其余仍在 [H56a/H56b](../../inventory/m08-device/files-002.md#L36-L37) 原位未审，正式门不动。

**已交付（有限静态）：** H56a [`CHwRasterizer::RasterizeEdges`](../../checklists/m08-device/methods-h56-rasterize-edges.md#h56-rasterize-edges-review) 已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h56-rasterize-edges-local)：局部 known／原生静态 Reviewed 各 **2 → 3**。扫描分流、输出传递与首错已记证；两条已审交接仅回链、不重计，正式门不动。

<a id="m08-h56-trapezoid-end-scan-next"></a>
**已交付（有限静态）：** H56a [`ComputeTrapezoidsEndScan` 与五个本地计算辅助](../../checklists/m08-device/methods-h56-trapezoid-end-scan.md#h56-trapezoid-end-scan-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h56-trapezoid-end-scan-local)。活动边约束、保守缩短和返回当前 Y 的出口已记证；既审驱动与输出只回链，正式门不动。

<a id="m08-h56-path-edge-setup-next"></a>
**已交付（有限静态）：** H56a [路径工作集准备与清理](../../checklists/m08-device/methods-h56-path-edge-setup.md#h56-path-edge-setup-review)已落盘、逐键回读并[一次结转](../../checklists/m08-device/index.md#h56-path-edge-setup-local)，局部 known／原生静态 Reviewed 各 **9 → 13**。裁剪与定点枚举交接、栈／堆工作集、Y 边界、借用和清理已记证；声明、共享支持及既审扫描链不重计，正式门不动。

<a id="m08-h56-remainder-next"></a>
**已交付（有限静态）：** H56 余项集合中的[普通图形尾包](../../checklists/m08-device/methods-h56-geometry-tail.md#h56-geometry-tail-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h56-geometry-tail-local)：局部 known／原生静态 Reviewed 各 **13 → 18**（H56a **+3**、H56b **+2**），手写显式定义局部差集归零。声明及既审回链不重计；宏支持与有效配置、C5 生产绑定、候选映射及验收留 H56 待证，正式门不动。

<a id="m08-h59-shader-builder-next"></a>
**已交付（有限静态）：** M08 H59 [普通组装与生命周期](../../checklists/m08-device/methods-h59-shader-builder.md#h59-shader-builder-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h59-shader-builder-local)：局部 known／原生静态 Reviewed 各 **0 → 5**。资源借用与归还、2D／3D 分流、合成状态与失败边已留证；未审职责与排除项留 H59 原位，正式门不动。

<a id="m08-h60-cache-key-next"></a>
**已交付（有限静态）：** M08 H60 [普通缓存键遍历与树寿命](../../checklists/m08-device/methods-h60-cache-key.md#h60-cache-key-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h60-cache-key-local)：局部 known／原生静态 Reviewed 各 **1 → 10**。键构成及比较、命中／失配、推进失败与本地树寿命已留证；既审 `GetHwShader` 消费与交付只回链，不重计。外部失效、设备寿命及 C6 验收仍待证，正式门不动。

<a id="m08-h59-texture-source-next"></a>
**已交付（有限静态）：** M08 H59 [普通纹理色源与混合条目提交](../../checklists/m08-device/methods-h59-texture-source.md#h59-texture-source-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h59-texture-source-local)。主纹理、Alpha 遮罩与漫反射混合共用条目提交和句柄合同；分别记录追加失败与缓存推进失败留下的状态和引用。既审五键与 H60 仅回链；正式门不动。

<a id="m08-h59-constant-color-next"></a>
**已交付（有限静态）：** M08 H59 [常量主色与常量 Alpha 合成](../../checklists/m08-device/methods-h59-texture-source.md#h59-constant-color-review)已落盘、回读并[一次结转](../../checklists/m08-device/index.md#h59-constant-color-local)，局部 known／原生静态 Reviewed 各 **11 → 13**。仅计 `Set_Constant` 与 `Mul_ConstAlpha`；复用旁证、已审提交与参数辅助不重计，正式门不动。

<a id="m08-h59-radial-color-next"></a>
**已交付（有限静态）：** M08 H59 [普通径向色源](../../checklists/m08-device/methods-h59-radial-color.md#h59-radial-color-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h59-radial-color-local)，局部 known／原生静态 Reviewed 各 **13 → 15**。同心／偏心图形状态、引用借还及两段提交失败已留证；直接边不重计，正式门不动。

<a id="m08-h59-lighting-next"></a>
**已交付（有限静态）：** M08 H59 [普通硬件照明组装](../../checklists/m08-device/methods-h59-lighting.md#h59-lighting-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h59-lighting-local)，局部 known／原生静态 Reviewed 各 **15 → 17**。照明分派、透明与镜面选择、色源引用和首错已留证；普通非条件显式定义局部差集归零，声明、条件支持与有效配置留账，正式门不动。

<a id="m08-h48-lighting-source-next"></a>
**已交付（有限静态）：** M08 H48 [普通照明色源交接](../../checklists/m08-device/methods-h48-lighting-source.md#h48-lighting-source-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h48-lighting-source-local)。构造与借用、资源接口、句柄复用和发送首错已留证；H59 复用不重计，正式门不动。

<a id="m08-h49-linear-brush-next"></a>
**已交付（有限静态）：** M08 H49 [普通线性渐变画刷与色源交接](../../checklists/m08-device/methods-h49-linear-brush.md#h49-linear-brush-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h49-linear-brush-local)，局部 known／原生静态 Reviewed 各 **0 → 7**。普通图形接口、上下文与数值边界、引用交付、缓存与失败清理已留证；候选仍不明，正式门不动。

<a id="m08-h50-linear-color-source-next"></a>
**已交付（有限静态）：** M08 H50 [普通线性渐变色源](../../checklists/m08-device/methods-h50-linear-color-source.md#h50-linear-color-source-review)已落盘并[一次结转](../../checklists/m08-device/index.md#h50-linear-color-source-local)。采样映射、颜色失效与实现化、纹理绑定、常量交接、引用和首错均留证；H49 与径向复用不重计，正式门不动。

<a id="m08-h55-radial-color-source-next"></a>
**已交付（有限静态）：** M08 H55 [普通径向渐变色源](../../checklists/m08-device/methods-h55-radial-color-source.md#h55-radial-color-source-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h55-radial-color-source-local)，局部 known／原生静态 Reviewed 各 **0 → 7**。同心／偏心数值、句柄写回、引用与首错已留证；继承及已审直接边不重计，正式门不动。

<a id="m08-serial-after-h55"></a>
**已交付（有限静态）：** M08 H54 [普通径向渐变画刷与色源交接](../../checklists/m08-device/methods-h54-radial-brush.md#h54-radial-brush-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h54-radial-brush-local)，局部 known／原生静态 Reviewed 各 **0 → 4**。创建与上下文、引用移交及归还、提交与首错已留证；H55 等既审边只回链，正式门不动。

<a id="m08-serial-after-h54"></a>
**已交付（有限静态）：** M08 H64 [普通纯色画刷与色源交接](../../checklists/m08-device/methods-h64-solid-brush.md#h64-solid-brush-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h64-solid-brush-local)。色值、条目提交、引用与失败边已留证；既审直接边不重计，正式门不动。

<a id="m08-serial-after-h64"></a>
**已交付（有限静态）：** M08 H65 [普通纯色纹理色源：上传、绑定与释放](../../checklists/m08-device/methods-h65-solid-color-texture-source.md#h65-solid-color-texture-source-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h65-solid-color-texture-source-local)。颜色失效、单 texel 填充、采样绑定、首错与引用归还已留证；共享直接边不重计，正式门不动。

<a id="m08-serial-after-h65"></a>
**已交付（有限静态）：** M08 H66 [普通纯色纹理色源池：复用、失效与归还](../../checklists/m08-device/methods-h66-solid-color-texture-source-pool.md#h66-solid-color-texture-source-pool-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h66-solid-color-texture-source-pool-local)。按槽复用、重置与颜色失效的区别、引用归还及扩池首错已留证；H65 已审定义只回链，正式门不动。

<a id="m08-serial-after-h66"></a>
**已交付（有限静态）：** M08 H71 [普通纹理色源：坐标与采样](../../checklists/m08-device/methods-h71-textured-color-source.md#h71-textured-color-source-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h71-textured-color-source-local)。坐标变换、采样与常量提交、首错及可选遮罩引用交接已留证；既审衔接只回链，正式门不动。

<a id="m08-serial-after-h71"></a>
**已交付（有限静态）：** M08 H72 [普通纹理色源画刷：提交与引用归还](../../checklists/m08-device/methods-h72-textured-source-brush.md#h72-textured-source-brush-review) 已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h72-textured-source-brush-local)。实际覆盖一个类的五个自有显式定义；H71 既审遮罩移交只回链，未重计，正式门不动。

<a id="m08-serial-after-h72"></a>
**已交付（有限静态）：** M08 H73 [普通纹理渲染目标：创建、表面交接与释放](../../checklists/m08-device/methods-h73-texture-target-lifetime.md#h73-texture-target-lifetime-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h73-texture-target-lifetime-local)。单个表面生命周期职责；H02 既审分配与绑定只回链，正式门不动。

<a id="m08-serial-after-h73-lifetime"></a>
**已交付（有限静态）：** M08 H73 [普通纹理渲染目标：绘制、内容失效与位图缓存刷新](../../checklists/m08-device/methods-h73-texture-target-content.md#h73-texture-target-content-review)已落盘、全文回读并[一次结转](../../checklists/m08-device/index.md#h73-texture-target-content-local)。同类普通直接入口收尾，既审七键未重计；正式门不动。

<a id="m08-serial-after-h73-content"></a>
**已交付（有限静态）：** M08 H74／C5 [普通矩形传输与纹理交接](../../checklists/m08-device/methods-h74-texture-transfer.md#h74-texture-transfer-review)已落盘、全文回读并在 [M08 权威账](../../checklists/m08-device/index.md#h74-texture-transfer-local)一次结转、回读。实属已有纹理的位图缓存与按矩形读回，不是独立数值算法；局部 known／原生静态 Reviewed 各 **0 → 2**，正式门不动。

<a id="m08-serial-after-h74-transfer"></a>

**已交付（有限静态）：** M08 H74／C5 [普通 D3D 错误分类与文件末差集](../../checklists/m08-device/methods-h74-texture-transfer.md#h74-d3d-failure-review)已并入原证据页并回读，[累计权威结转](../../checklists/m08-device/index.md#h74-d3d-failure-local)局部 known／原生静态 Reviewed 各 **2 → 3**。H77 `Present` 只回链，未审未计；正式门不动。

<a id="m08-serial-after-h74-closeout"></a>

**已交付（有限静态）：** M08 H76／D／C1 [普通显存纹理管理：生命周期与接口](../../checklists/m08-device/methods-h76-vidmem-texture-manager.md#h76-vidmem-texture-manager-review)已落盘并回读，[M08 权威账](../../checklists/m08-device/index.md#h76-vidmem-texture-manager-local)一次结转。范围为 `CHwVidMemTextureManager` 一个类，原组不变；[H75 既有结转](../../checklists/m08-device/index.md#h75-final-four-local)不重开。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h76"></a>

**已交付（有限静态）：** M08 [H77／D／C4](../../plans/m08-device/queue-001.md#L77) [普通互操作位图：创建、分离与释放](../../checklists/m08-device/methods-h77-interop-bitmap-lifetime.md#h77-interop-bitmap-lifetime-review)已落盘并全文回读，[M08 权威账](../../checklists/m08-device/index.md#h77-interop-bitmap-lifetime-local)一次结转 H77 局部 known／原生静态 Reviewed 各 **0 → 8**；H74 消费边不重计，正式门不动。

<a id="m08-serial-after-h77-lifetime"></a>

**已交付（有限静态）：** H77 [普通 `Present` 的资源交接与 HRESULT 职责](../../checklists/m08-device/methods-h77-present.md#h77-present-review)先落盘并全文回读，[M08 权威账](../../checklists/m08-device/index.md#h77-present-local)一次结转局部 known／原生静态 Reviewed 各 **8 → 9**。只核普通接口状态，不分析漏洞利用；正式门不动。

<a id="m08-serial-after-h77-present"></a>

**已交付（有限静态）：** H77 [同次前缓冲创建／更新与失败寿命](../../checklists/m08-device/methods-h77-front-buffer.md#h77-front-buffer-review)已落盘并全文回读，[M08 权威账](../../checklists/m08-device/index.md#h77-front-buffer-local)一次结转。只包含 `CreateFrontBuffer`、同合同的显示查找 helper 与 `UpdateFrontBuffer`；`Present` 不重计，正式门不动。

<a id="m08-serial-after-h77-front-buffer"></a>

**已交付（有限静态）：** H77 [普通跨设备依赖色源交接](../../checklists/m08-device/methods-h77-dependent-color-source.md#h77-dependent-color-source-review)已落盘并全文回读，[M08 权威账](../../checklists/m08-device/index.md#h77-dependent-color-source-local)一次结转。前缓冲三键、`Present`、状态通知及缓存／消费者边只回链，不重计；正式门不动。

<a id="m08-serial-after-h77-dependent-color-source"></a>

**已交付（有限静态）：** H77 [普通软件快照与状态读取](../../checklists/m08-device/methods-h77-software-snapshot.md#h77-software-snapshot-review)已落盘并全文回读，[M08 权威账](../../checklists/m08-device/index.md#h77-software-snapshot-local)去重后一次结转。导出、快照与两条内联查询同包；既审方法及消费者边只回链，正式门不动。

<a id="m08-serial-after-h77-software-snapshot"></a>

**已交付（有限静态）：** H77 [普通用户脏区入口与更新模式选择](../../checklists/m08-device/methods-h77-software-snapshot.md#h77-snapshot-bounded-remainder)仅勾选 H77a `{113, 205, 576}`，证据回读后在 [M08 权威账](../../checklists/m08-device/index.md#h77-dirty-update-local)一次结转，局部 known／原生静态 Reviewed 各 **19 → 22**；正式门不动。

<a id="m08-serial-after-h77-dirty-update"></a>

**已交付（有限静态）：** M08 [H82／R／C7 普通图元软件回退](../../checklists/m08-device/methods-h82-software-fallback.md#h82-software-fallback-review)按整类核对选路、瓦片状态、软件消费及接口寿命；证据落盘并全文回读后在 [M08 权威账](../../checklists/m08-device/index.md#h82-software-fallback-local)一次结转。H77 仅回链、不重计；正式门不动。H78 PCH 仍沿用[共享配置文本证据](../../checklists/m08-device/index.md#h25-support-local)，有效配置与消费者绑定留原组。

<a id="m08-serial-after-h82-software-fallback"></a>

**已交付（有限静态）：** M08 [H83／P／C5 线段分格配置与 sink 交接](../../checklists/m08-device/methods-h83-line-configuration.md#h83-line-configuration-review)已落盘并全文回读。非纯重复：原九键未重审，本包只审 H83b 线段显式构造、`Set`、`SetSink`；[权威账](../../checklists/m08-device/index.md#h83-line-configuration-local)一次结转局部 known／Reviewed 各 **9 → 12**。H75 只回链；H84 已交付，不重走。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h83-line-configuration"></a>

**已交付（有限静态）：** M08 [H40／D／C1 普通目的纹理池：获取、复用与清理](../../checklists/m08-device/methods-h40-destination-texture-pool.md#h40-destination-texture-pool-review)整类证据已落盘并全文回读，[M08 权威账](../../checklists/m08-device/index.md#h40-destination-texture-pool-local)一次结转。区分空池分配失败与上层填充失败、零引用归池与实际删除；H76／H66 及直接边只回链，不重计。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h40-destination-texture-pool"></a>

**已交付（有限静态）：** M08 [H39／D／C1 普通目的纹理内容：填充、复用判定与失效](../../checklists/m08-device/methods-h39-destination-texture.md#h39-destination-texture-review)已落盘，本轮只核对标题及页尾计键。[M08 权威账](../../checklists/m08-device/index.md#h39-destination-texture-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 15**（H39a 13、H39b 2）；H40 等跨组调用边不重计。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h39-destination-texture"></a>

**已交付（有限静态）：** M08 [H41／B／C4 普通设备位图色源：同步与释放](../../checklists/m08-device/methods-h41-device-bitmap-sync.md#h41-device-bitmap-sync-review)先落盘并回读，[权威账](../../checklists/m08-device/index.md#h41-device-bitmap-sync-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 5**。H01／H39 只回链，组及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h41-device-bitmap-sync"></a>

**已交付（有限静态）：** M08 [H27／B／C4 普通 BitBlt 设备位图色源：复制与资源释放](../../checklists/m08-device/methods-h27-bitblt-device-bitmap.md#h27-bitblt-device-bitmap-review)整类证据已落盘并全文回读；[M08 权威账](../../checklists/m08-device/index.md#h27-bitblt-device-bitmap-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **0 → 6**。H01／H39／H41 只回链，不重计；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h27-bitblt-device-bitmap"></a>

**已交付（有限静态）：** M08 [H28／B／C4 普通位图画刷：色源实现化与引用交接](../../checklists/m08-device/methods-h28-bitmap-brush.md#h28-bitmap-brush-review)六键及交接旁证已全文回读，[权威账](../../checklists/m08-device/index.md#h28-bitmap-brush-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 6**。池、H30 与 H59 只作旁证；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h28-bitmap-brush"></a>

**已交付（有限静态）：** M08 [H29／B／C4 普通位图缓存：键、插入与淘汰](../../checklists/m08-device/methods-h29-bitmap-cache.md#h29-bitmap-cache-review)的证据已回读，[权威账](../../checklists/m08-device/index.md#h29-bitmap-cache-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **0 → 12**。H29 整组未关闭，仍 `PendingExpansion`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h29-bitmap-cache"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第一片：纹理实现尺寸与最小采样区域](../../checklists/m08-device/checklist-002.md#h30-texture-size-bounds-review)已落盘并回读，[主账](../../checklists/m08-device/index.md#h30-texture-size-bounds-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **0 → 4**。H30 整组仍 `PendingExpansion`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-texture-size-bounds"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第二片：纹理实现参数组装与 U/V 布局判定](../../checklists/m08-device/checklist-002.md#h30-realization-parameters-layout-review)三键已落盘并回读；[主账](../../checklists/m08-device/index.md#h30-realization-parameters-layout-local)一次结转，局部 known／原生静态 Reviewed 各 **4 → 7**。H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-realization-parameters-layout"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第三片：普通色源创建与所需表面描述](../../checklists/m08-device/checklist-002.md#h30-color-source-creation-review)的 `Create`、`GetD3DSDRequired` 证据已落盘并回读；[M08 权威账](../../checklists/m08-device/index.md#h30-color-source-creation-local)一次结转。构造、诊断和实际纹理申请仅说明交接；H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-color-source-creation"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第四片：普通位图上下文绑定与采样变换](../../checklists/m08-device/checklist-002.md#h30-bitmap-context-transform-review)三个已登记入口同批逐键存证并回读，[M08 权威账](../../checklists/m08-device/index.md#h30-bitmap-context-transform-local)一次结转。候选滤波提交时序与数值边界仍待证；H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-bitmap-context-transform"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第五片：普通可复用实现源的筛选、列表交接与释放](../../checklists/m08-device/checklist-002.md#h30-reusable-realization-sources-review)四键实证已落盘并回读，[M08 权威账](../../checklists/m08-device/index.md#h30-reusable-realization-sources-local)一次结转。候选快照、脏区判据与旧链断链时序留待证；H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-reusable-realization-sources"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第六片：普通色源构析与显存纹理分配](../../checklists/m08-device/checklist-002.md#h30-color-source-lifetime-texture-allocation-review)三个新键已落盘并全文回读；[M08 权威账](../../checklists/m08-device/index.md#h30-color-source-lifetime-texture-allocation-local)一次结转并回读，H30 局部 known／原生静态 Reviewed 各 **16 → 19**，旧 16 键不重计。`Realize` 只核申请调用边；H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-color-source-lifetime-texture-allocation"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第七片：普通纹理填充与变换源](../../checklists/m08-device/checklist-002.md#h30-texture-fill-transformed-source-review)两个定义已落盘并回读；[M08 权威账](../../checklists/m08-device/index.md#h30-texture-fill-transformed-source-local)一次结转，局部 known／原生静态 Reviewed 各 **19 → 21**。仅计源适配与填充调度的两个入口；H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-texture-fill-transformed-source"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第八片：脏区、预滤与上传准备](../../checklists/m08-device/checklist-002.md#h30-dirty-prefilter-preparation-review)六键均有逐键证据并已勾选、回读；[M08 权威账](../../checklists/m08-device/index.md#h30-dirty-prefilter-preparation-local)一次结转，局部 known／原生静态 Reviewed 各 **21 → 27**。H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-dirty-prefilter-preparation"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第九片：复用复制、剩余区域上传与实现调度](../../checklists/m08-device/checklist-002.md#h30-reuse-upload-realize-review)仅计 H30a `{3450, 3664, 4049}`；组页先写回并回读，[M08 权威账](../../checklists/m08-device/index.md#h30-reuse-upload-realize-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **27 → 30**。H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-reuse-upload-realize"></a>

**已交付（有限静态）：** M08 [H30／B／C4 第十片：系统内存更新表面与边缘职责](../../checklists/m08-device/checklist-002.md#h30-system-memory-surface-borders-review)仅计 H30a `{3944, 4514}`。组页先落盘回读，[M08 权威账](../../checklists/m08-device/index.md#h30-system-memory-surface-borders-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **30 → 32**。H30 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-cache-context-derive"></a>

**已交付（有限静态）：** H30 [缓存上下文与色源派生五键](../../checklists/m08-device/checklist-002.md#h30-cache-context-derive-review)已写回并回读；[M08 权威账](../../checklists/m08-device/index.md#h30-cache-context-derive-local)局部 known／原生静态 Reviewed 各 **32 → 37**，仅计 H30a `{65, 81, 153, 177, 426}`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（有限静态）：** H30 [所需区域与状态查询](../../checklists/m08-device/checklist-002.md#h30-realization-bounds-status-review)四键已从 [37 结转至 41](../../checklists/m08-device/index.md#h30-realization-bounds-status-local)。复用候选链生产 [cpp4250](../../checklists/m08-device/checklist-002.md#h30-reusable-list-producer-review)单独写回并回读，[M08 主账](../../checklists/m08-device/index.md#h30-reusable-list-producer-local)局部 known／原生静态 Reviewed 各 **41 → 42**。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-reusable-list-producer"></a>

**已交付（有限静态）：** H30 [普通尾包六键](../../checklists/m08-device/checklist-002.md#h30-ordinary-tail-review)写入并逐条回读，[M08 主账](../../checklists/m08-device/index.md#h30-ordinary-tail-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **42 → 48**。已定位普通尾键无余项；诊断变体、有效配置、生产绑定及托管等价仍 `NeedsEvidence`，正式分母不变，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h30-ordinary-tail"></a>

**已交付（有限静态）：** M08 [H31／B／C4 普通盒形色源](../../checklists/m08-device/checklist-002.md#h31-ordinary-box-review)整类普通显式定义 11 键（H31a 8、H31b 3），现有组页先落证回读，[M08 主账](../../checklists/m08-device/index.md#h31-ordinary-box-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **0 → 11**。H30／H31 待证留原组，不另派入口；正式分母及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h31-ordinary-box"></a>

**已交付（有限静态）：** [H32／B／C4 普通画刷基类](../../checklists/m08-device/checklist-002.md#h32-ordinary-brush-base-review)整类仅 H32:38，组页先写证并回读，[M08 主账](../../checklists/m08-device/index.md#h32-ordinary-brush-base-local)一次结转，局部 known／原生静态 Reviewed 各 **0 → 1**。设备借用与派生边界不并入 H31；寿命、生产绑定、托管等价与验收留 H32 待证，正式分母及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h32-ordinary-brush-base"></a>

**已交付（有限静态）：** [H36／B／C4 普通预计算顶点分量色源](../../checklists/m08-device/checklist-002.md#h36-ordinary-component-review)整类 11 个普通显式定义（H36a 2、H36b 9），组页先写证并逐条回读，[M08 主账](../../checklists/m08-device/index.md#h36-ordinary-component-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **0 → 11**，普通显式余键 `∅`。H36 待证留原组，正式分母与正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h36-ordinary-component"></a>

**已交付（有限静态）：** [H37／B／C4 普通基础色源](../../checklists/m08-device/checklist-002.md#h37-color-source-contract-review)整类仅 `{100,115}`；证据先落盘并回读，[M08 主账](../../checklists/m08-device/index.md#h37-color-source-contract-local)一次结转，局部 known／原生静态 Reviewed 各 **0 → 2**，普通显式余键 `∅`。不复审已审子类；生产绑定、等价及验收待证，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h37-color-source-contract"></a>

**已交付（有限静态）：** [H38／B／C4 常量色源基类](../../checklists/m08-device/methods-h38-constant-color-source.md#h38-constant-color-source-review)仅审 `CHwConstantColorSource` 的颜色、顶点映射、纹理实现及设备／shader 提交。逐签名证据先落盘并回读，[M08 主账](../../checklists/m08-device/index.md#h38-constant-color-source-local)一次结转；派生类未审，生产绑定、行为等价及验收待证，正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h38-constant-color-source"></a>

**已交付（有限静态）：** H38 [MilColorF 常量色源四键](../../checklists/m08-device/methods-h38-constant-color-source.md#h38-milcolorf-color-source-review)先确认原证据已落盘并逐条回读，[M08 主账](../../checklists/m08-device/index.md#h38-milcolorf-color-source-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **11 → 15**。正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h38-milcolorf-color-source"></a>

**已交付（有限静态）：** H38 [ConstantAlpha 七键](../../checklists/m08-device/methods-h38-constant-color-source.md#h38-constant-alpha-color-source-review)先落盘并逐条回读，[M08 主账](../../checklists/m08-device/index.md#h38-constant-alpha-color-source-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **15 → 22**。本类普通显式余键为空，不表示 H38 或 M08 通过；正式分母、正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-serial-after-h38-constant-alpha-color-source"></a>

**已交付（有限静态）：** H38 [Scalable 七键及四类差集](../../checklists/m08-device/methods-h38-constant-color-source.md#h38-constant-alpha-scalable-color-source-review)已回读，[M08 主账](../../checklists/m08-device/index.md#h38-constant-alpha-scalable-color-source-local)及[父清单](../../checklists/m08-device/checklist-002.md#h38-task)已结转并回读，局部 known／原生静态 Reviewed 各 **22 → 29**，普通显式余键 `∅`。正式分母未知，配置、ABI、生产绑定与候选／验收待证，正式门不勾；四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付（仅文档）：** [M08 轻量余量对账](../../checklists/m08-device/index.md#m08-light-reconciliation)核到物理归属依据；前次 92／26／8 分类未确认，不结转局部证据或正式验收。

<a id="m08-h05-glyph-bank-next"></a>

**已交付（有限静态）：** [H05 `CD3DGlyphBank` 字形库分配生命周期](../../checklists/m08-device/checklist-001.md#h05-glyph-bank-allocation-review)逐签名证据已先落盘回读；计数及原归属待证见 [M08 权威账](../../checklists/m08-device/index.md#h05-glyph-bank-allocation-local)。H05 仍 `PendingExpansion`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h05-glyph-bank-upload-next"></a>

**已交付（有限静态）：** H05 [暂存表面复用与字形数据上传](../../checklists/m08-device/checklist-001.md#h05-glyph-bank-upload-review)的 `EnsureTempSurface` 与 `RectFillAlpha` 逐签名先落盘并回读；一次结转及原归属待证见 [M08 权威账](../../checklists/m08-device/index.md#h05-glyph-bank-upload-local)。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h05-glyph-bank-frame-cleanup-next"></a>

**已交付（有限静态）：** H05 [帧末缓存回收与失效](../../checklists/m08-device/checklist-001.md#h05-glyph-bank-frame-cleanup-review)两键 `CollectGarbage`／`ReleaseLazyTanks` 已先落证并回读，[M08 权威账](../../checklists/m08-device/index.md#h05-glyph-bank-frame-cleanup-local)一次结转，局部 known／原生静态 Reviewed 各 **12 → 14**。既审定义只回链，设备入口和包装仅作直接边；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h05-glyph-bank-painter-memory-next"></a>

**已交付（有限静态）：** H05 [绘制暂存内存借用](../../checklists/m08-device/checklist-001.md#h05-glyph-bank-painter-memory-review)已落证并回读，[M08 权威账](../../checklists/m08-device/index.md#h05-glyph-bank-painter-memory-local)结转 H05b `{255}`，局部 known／原生静态 Reviewed 各 **14 → 15**，`CD3DGlyphBank` 普通显式余键 `∅`。同文件其他类和条件余项留原账；H05 不作正式完成，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h06-painter-lifetime-next"></a>

**已交付（有限静态）：** H06 [构造／析构首片](../../checklists/m08-device/checklist-001.md#h06-painter-lifetime-review)已落证并回读，[M08 权威账](../../checklists/m08-device/index.md#h06-painter-lifetime-local)独立结转 H06a `{24,29}`，局部 known／原生静态 Reviewed 各 **0 → 2**；不计 H05 借用或 `Paint`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h06-painter-entry-next"></a>

**已交付（有限静态）：** H06 [Paint 入口与六个完整定义](../../checklists/m08-device/checklist-001.md#h06-painter-entry-review)已回读；[M08 权威账](../../checklists/m08-device/index.md#h06-painter-entry-local)独立结转 H06a `{238,275,396}`、H06b `{92,93,94}`，局部 known／原生静态 Reviewed 各 **2 → 8**。`Paint` a:44 不计。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h06-painter-brush-next"></a>

**已交付（有限静态）：** H06 [`Paint` a:99–145 混合／画刷／绘制状态及 `InspectBrush`](../../checklists/m08-device/checklist-001.md#h06-painter-brush-review)证据已先落盘并回读；[M08 权威账](../../checklists/m08-device/index.md#h06-painter-brush-local)只结转 H06a `{313}`，局部 known／原生静态 Reviewed 各 **8 → 9**。`Paint` a:44 仍不计。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h06-painter-subglyph-next"></a>

**已交付（有限静态）：** H06 [`Paint` a:151–199 资源循环及 a:201–221 同链收尾](../../checklists/m08-device/h06-painter-loop.md)已落证回读；[签名框](../../checklists/m08-device/checklist-001.md#h06-painter-entry-review)与 [M08 权威账](../../checklists/m08-device/index.md#h06-painter-loop-local)在核全本体后只结转 H06a `{44}`，局部 known／原生静态 Reviewed 各 **9 → 10**。外部边及模板不计；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h06-painter-draw-next"></a>

**已交付（有限静态）：** H06 [矩形派发与单／三遍扇形策略](../../checklists/m08-device/h06-painter-draw.md)已先落证并回读；[签名框](../../checklists/m08-device/checklist-001.md#h06-painter-draw-review)与 [M08 权威账](../../checklists/m08-device/index.md#h06-painter-draw-local)只结转 H06a `{423,453,511}`，局部 known／原生静态 Reviewed 各 **10 → 13**。五项条件绑定及既审 `Paint` 不重计；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h06-painter-vertex-next"></a>

**已交付（有限静态）：** H06 [四种 `CVert*` 的顶点填充与纹理准备](../../checklists/m08-device/h06-painter-vertex.md)已先落证并全文回读；[签名框](../../checklists/m08-device/checklist-001.md#h06-painter-vertex-review)和 [M08 权威账](../../checklists/m08-device/index.md#h06-painter-vertex-local)一次结转七个 H06a 显式定义，局部 known／原生静态 Reviewed 各 **13 → 20**。继承及五项条件绑定不重计，H06 仍 `PendingExpansion`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h06-painter-support-next"></a>

**已交付（仅文档对账）：** [H06 条件绑定及编译／诊断支持](../../checklists/m08-device/h05-h06-local-reconciliation.md#h06-tail-support)回链五个声明—初始化—选择点，按原归属保留有效配置待证；[H05/H06 显式差集及待证](../../checklists/m08-device/h05-h06-local-reconciliation.md#h05-h06-difference)结转至 [M08 权威账](../../checklists/m08-device/index.md#h05-h06-reconciliation-local)。净增 0，局部 H05 15／H06 20／T 两组 35；两组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h15-swapchain-create-next"></a>

**已交付（有限静态）：** [H15 普通链创建／初始化与部分失败回滚](../../checklists/m08-device/methods-h15-swapchain-create.md)先落证并全文回读；[组内签名框](../../checklists/m08-device/checklist-001.md#h15-swapchain-create-review)与 [M08 权威账](../../checklists/m08-device/index.md#h15-swapchain-create-local)一次结转 H15a `{42,132,172,204,223}`，局部 known／原生静态 Reviewed 各 **3 → 8**。普通 DC 三键只回链；H16/H42 不开组。H15 仍 `PendingExpansion`，C7 生产绑定待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h15-swapchain-release-next"></a>

**已交付（有限静态）：** [H15 资源管理器释放与配对释放器](../../checklists/m08-device/methods-h15-swapchain-release.md)先落证并全文回读；[签名框](../../checklists/m08-device/checklist-001.md#h15-swapchain-release-review)与 [M08 权威账](../../checklists/m08-device/index.md#h15-swapchain-release-local)一次结转 H15a `{304}`、H15b `{45,48}`，局部 known／原生静态 Reviewed 各 **8 → 11**。已定位普通显式差集为空，不再拆包；H15 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h16-swdc-lifecycle-next"></a>

**已交付（整类有限静态）：** [H16 软件 DC 链](../../checklists/m08-device/methods-h16-swdc-lifecycle.md)先落证并全文回读；[组内签名框](../../checklists/m08-device/checklist-001.md#h16-swdc-lifecycle-review)与 [M08 权威账](../../checklists/m08-device/index.md#h16-swdc-lifecycle-local)一次结转 H16a `{32,58,82}`，局部 known／原生静态 Reviewed 各 **2 → 5**。既审 DC 两键只回链，H16b 不增账，普通显式差集为空；H16 仍 `PendingExpansion`，C7 生产绑定待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h42-display-target-next"></a>

**已交付（有限静态）：** [H42 窗口目标创建、初始化与失败清理](../../checklists/m08-device/methods-h42-display-target-create.md)先落证并全文回读；[组内签名框](../../checklists/m08-device/checklist-002.md#h42-display-target-create-review)与 [M08 权威账](../../checklists/m08-device/index.md#h42-display-target-create-local)一次结转 H42a `{41,153,184,228}`，局部 known／原生静态 Reviewed 各 **2 → 6**，两处 Present 只回链，H42b 与外组不增账。H42 仍 `PendingExpansion`，C7 生产绑定待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h42-invalidation-next"></a>

**已交付（有限静态）：** [H42 窗口目标失效登记、清空与可用性判定](../../checklists/m08-device/methods-h42-invalidation.md)先落证并全文回读；[签名框](../../checklists/m08-device/checklist-002.md#h42-invalidation-review)与 [M08 权威账](../../checklists/m08-device/index.md#h42-invalidation-local)一次结转 H42a `{513,589}`、H42b `{156}`，局部 known／原生静态 Reviewed 各 **6 → 9**。六键只回链，外组不增账；H42 仍 `PendingExpansion`，C7 生产绑定待证，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h42-draw-next"></a>

**已交付（有限静态）：** [H42 六个普通绘制入口派发](../../checklists/m08-device/methods-h42-draw-dispatch.md)以同一证据包记录同次目标状态及直接调用边，先落证并全文回读；[逐键签名框](../../checklists/m08-device/checklist-002.md#h42-draw-dispatch-review)与 [M08 权威账](../../checklists/m08-device/index.md#h42-draw-dispatch-local)一次结转 H42a `{1079,1112,1149,1188,1222,1250}`，H42b 不增账，局部 known／原生静态 Reviewed 各 **9 → 15**。既审九键只回链；H42 仍 `PendingExpansion`，C7 映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h42-clear-3d-next"></a>

**已交付（有限静态）：** [H42 清屏及 3D 会话交接](../../checklists/m08-device/methods-h42-clear-3d.md)先落证并回读；[签名框](../../checklists/m08-device/checklist-002.md#h42-clear-3d-review)与 [M08 权威账](../../checklists/m08-device/index.md#h42-clear-3d-local)一次结转 H42a `{277,306,334}`，局部 known／原生静态 Reviewed 各 **15 → 18**（H42a 17、H42b 1）。三入口不拆，既审十五键及已有设备边只回链。H42 仍 `PendingExpansion`，C7 映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h42-frame-timing-next"></a>

**已交付（有限静态）：** [H42 窗口目标帧时序与推进](../../checklists/m08-device/methods-h42-frame-timing.md)已落证并全文回读；[签名框](../../checklists/m08-device/checklist-002.md#h42-frame-timing-review)与 [M08 权威账](../../checklists/m08-device/index.md#h42-frame-timing-local)一次结转 H42a `{1284,1314}`，局部 known／原生静态 Reviewed 各 **18 → 20**（H42a 19、H42b 1）。H02 与直接调度边不重计；`HrFindInterface`（H42a:258）与条件步进支持保留原组，不并排登记。H42 仍 `PendingExpansion`，C7 映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h46-resize-next"></a>

**已交付（有限静态）：** [H46 窗口调整尺寸与交换链换代](../../checklists/m08-device/methods-h46-resize.md#h46-resize-review)先落盘并全文回读；[签名框](../../checklists/m08-device/checklist-002.md#h46-resize-review)与 [M08 权威账](../../checklists/m08-device/index.md#h46-resize-local)一次结转 H46a `{211,247}`，H46b 0，局部 known／原生静态 Reviewed 各 **0 → 2**。H42／H15／H02 只回链；H46 仍 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h46-init-next"></a>

**已交付（整类有限静态）：** [H46 派生构造、Init 交接与普通入口](../../checklists/m08-device/methods-h46-hwnd-handoff.md)已落证并全文回读；[签名框](../../checklists/m08-device/checklist-002.md#h46-hwnd-handoff-review)与 [M08 权威账](../../checklists/m08-device/index.md#h46-hwnd-handoff-local)一次结转 H46a `{45,69,142,159,179,192}`，局部 known／原生静态 Reviewed 各 **2 → 8**（H46a 8、H46b 0）。Resize／换代、H42 工厂／析构只回链，普通显式差集为空；H46 仍 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h47-startup-next"></a>

**已交付（有限静态）：** [H47 硬件启动与设备管理器创建交接](../../checklists/m08-device/methods-h47-startup.md)先落盘并全文回读；[签名框](../../checklists/m08-device/checklist-002.md#h47-startup-review)与 [M08 权威账](../../checklists/m08-device/index.md#h47-startup-local)一次结转 H47a `{35}`，局部 known／原生静态 Reviewed 各 **1 → 2**（H47a 2、H47b 0）。H03 `Create`／`Init` 与既审 `HwShutdown` 只回链，不重计；H47 普通显式差集为空。仍 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h51-pipeline-execute-next"></a>

**已交付（有限静态）：** [H51 普通硬件管线执行、几何提交与清理](../../checklists/m08-device/methods-h51-pipeline-execute.md#h51-pipeline-execute-review)先落盘并全文回读；[签名框](../../checklists/m08-device/checklist-002.md#h51-pipeline-execute-review)与 [M08 权威账](../../checklists/m08-device/index.md#h51-pipeline-execute-local)一次结转 H51a `{58,85,151,291,837}`，局部 known／原生静态 Reviewed 各 **0 → 5**（H51a 5、H51b 0）。H75、调用侧及既有 shader 所有权／状态边只回链。H51 仍 `PendingExpansion`，C5 映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h51-pipeline-device-state-next"></a>

**已交付（有限静态）：** [H51 普通色源实现与设备状态提交](../../checklists/m08-device/methods-h51-pipeline-device-state.md#h51-pipeline-device-state-review)先落盘并全文回读；[签名框](../../checklists/m08-device/checklist-002.md#h51-pipeline-device-state-review)与 [M08 权威账](../../checklists/m08-device/index.md#h51-pipeline-device-state-local)一次结转 H51a `{243,414,452,476,695}`，局部 known／原生静态 Reviewed 各 **5 → 10**（H51a 10、H51b 0）。执行与清理、H75 顶点格式及包装绑定只回链；H51 仍 `PendingExpansion`、C5 映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h51-ff-initialize-next"></a>

**已交付（整类有限静态）：** [H51 固定功能整类与构建器交接](../../checklists/m08-device/checklist-002.md#h51-ff-handoff-review)已写入既有组账；[权威账](../../checklists/m08-device/index.md#h51-ff-handoff-local)一次结转 **10 → 15**。固定功能类及基类自有普通显式差集清零；已审状态、执行／清理和跨组边只回链。正式门不动。

<a id="m08-h51-shader-class-next"></a>

**已交付（整类有限静态）：** [H51 着色器管线整类](../../checklists/m08-device/checklist-002.md#h51-shader-class-review)已写入既有紧凑账；[权威账](../../checklists/m08-device/index.md#h51-shader-class-local)一次结转 H51a `{595,611,748,809}`、H51b `{441}`，局部 known／原生静态 Reviewed 各 **15 → 20**。自有普通显式差集清零，执行、状态提交和包装交接只回链；有效配置、生产绑定、映射及验收待证留原组，正式门不动。

<a id="m08-h52-ordinary-builder-next"></a>

**已交付：** [H52 固定功能构建入口、初始化与派发](../../checklists/m08-device/checklist-002.md#h52-builder-entry-review)五键已写入既有紧凑账，[局部 known／原生静态 Reviewed 各 0 → 5](../../checklists/m08-device/index.md#h52-builder-entry-local)；正式门不动。

**已交付：** [H52 共有裁剪与效果的私有处理入口](../../checklists/m08-device/checklist-002.md#h52-builder-effects-review)四键已写入既有紧凑账并回读，[局部 known／原生静态 Reviewed 各 5 → 9](../../checklists/m08-device/index.md#h52-builder-effects-local)已结转并回读；正式门不动。

**已交付：** [H52 顶点格式选择、构建器和映射交接](../../checklists/m08-device/checklist-002.md#h52-vertex-builder-mapping-review)七键已落盘回读，[局部 known／原生静态 Reviewed 各 9 → 16](../../checklists/m08-device/index.md#h52-vertex-builder-mapping-local)已一次结转并回读；既有九键不重计，正式门不动。

**已交付：** [H52 AA 覆盖率与混合位置协调](../../checklists/m08-device/checklist-002.md#h52-aa-blend-review)八键已落盘回读，[局部 known／原生静态 Reviewed 各 16 → 24](../../checklists/m08-device/index.md#h52-aa-blend-local)已一次结转；正式门不动。

**已交付：** [H52 固定功能阶段与资源](../../checklists/m08-device/checklist-002.md#h52-ff-stage-resource-review)十三键已现核、落盘回读，[局部 known／原生静态 Reviewed 各 24 → 37](../../checklists/m08-device/index.md#h52-ff-stage-resource-local)已一次结转并回读。仅记录普通图形状态与所有权；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

**已交付：** [H52 混合与收尾](../../checklists/m08-device/checklist-002.md#h52-builder-remainder)六键已核实、落盘并回读，[局部 known／原生静态 Reviewed 各 37 → 43](../../checklists/m08-device/index.md#h52-blend-finalize-local)已一次结转并回读。43 不是正式分母；H52 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h04-primitive-vertex-buffer-next"></a>

**已交付：** [H04／P／C5 普通图元顶点缓冲](../../checklists/m08-device/methods-h04-primitive-vertex-buffer.md#h04-primitive-vertex-buffer-review)整组普通显式定义已逐签名落盘回读，[权威账](../../checklists/m08-device/index.md#h04-primitive-vertex-buffer-local)一次结转 known／原生静态 Reviewed 各 **0 → 15**（H04a 4、H04b 11）。[H04 组框](../../checklists/m08-device/checklist-001.md#h04-primitive-vertex-buffer)仍未勾，正式分母、生产绑定与验收待证留原组；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h19-vertex-layout-fvf-next"></a>

**已交付：** [H19／P／C5 三种顶点布局与直接 FVF 接缝](../../checklists/m08-device/methods-h19-vertex-layout-fvf.md#h19-vertex-layout-fvf-review)已先落盘并全文回读；[组框](../../checklists/m08-device/checklist-001.md#h19-vertex-layout-fvf)与[权威账](../../checklists/m08-device/index.md#h19-vertex-layout-fvf-local)一次结转并回读，局部 known／原生静态 Reviewed 各 **0 → 32**（DUV2 7、DUV6 13、XYZNDSUV4 12）。DUV8 未展开，下游提交不重开；生产配置、实际布局／FVF、候选绑定与验收待证。H19 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h26-geometry-stream-next"></a>

**已交付：** [H26／P／C5 三维几何流缓冲容量与区段选择](../../checklists/m08-device/methods-h26-geometry-stream-buffer.md#h26-geometry-stream-review)已逐键落盘回读，[权威账](../../checklists/m08-device/index.md#h26-geometry-stream-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 9**（H26a 3、H26b 6）。仅覆盖定位器；整组 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-h26-buffer-resource-next"></a>

**已交付：** H26／P／C5 [顶点／索引缓冲资源生命周期](../../checklists/m08-device/checklist-001.md#h26-buffer-resource-lifecycle)十二键先落组账，[权威账](../../checklists/m08-device/index.md#h26-buffer-resource-local)一次结转并回读；局部 known／原生静态 Reviewed 各 **9 → 21**（本包 H26a +10、H26b +2）。条件计量与宏仅待证，既有 H02/B36 与定位器不重计。正式状态不变。

<a id="m08-h26-lock-unlock-next"></a>

**已交付：** H26／P／C5 [顶点／索引缓冲锁／解锁](../../checklists/m08-device/checklist-001.md#h26-buffer-lock-unlock)六键先落组账并回读，[权威账](../../checklists/m08-device/index.md#h26-buffer-lock-unlock-local)一次结转局部 known／原生静态 Reviewed 各 **21 → 27**（H26a +4、H26b +2）。只记普通图形状态、配对接口和失败归还边界；正式状态不变。

<a id="m08-h26-index-copy-next"></a>

**已交付：** H26／P／C5 [索引输入复制、写入及归还](../../checklists/m08-device/checklist-001.md#h26-index-copy-review)新增 H26a:657 一键，先落组账并回读；[权威账](../../checklists/m08-device/index.md#h26-index-copy-local)一次结转局部 known／原生静态 Reviewed 各 **27 → 28**。同职责未见另一普通显式定义；声明、调用边与已审配对职责不重计。正式状态不变。

<a id="m08-h26-renderer-next"></a>

**已交付：** H26／P／C5 [`CHw3DGeometryRenderer<TDiffuseOrNormal>`](../../checklists/m08-device/methods-h26-geometry-renderer.md#h26-renderer-review)先落非索引输入→锁／写入／归还→提交链，补齐索引与生成器余量。[权威账](../../checklists/m08-device/index.md#h26-renderer-local)一次结转局部 known／原生静态 Reviewed 各 **28 → 42**，既有 28 键不重计。正式门不变。

<a id="m08-h58-mesh-shader-next"></a>

**已交付：** H58／S／C6 [`CHwShader` 三维网格着色与回退](../../checklists/m08-device/methods-h58-mesh-shader.md#h58-mesh-shader-review)整类六个普通显式定义已落盘并回读；[权威账](../../checklists/m08-device/index.md#h58-mesh-shader-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 6**。生产绑定、候选映射及验收待证，正式门不动。

<a id="m08-h43-mesh-pass-next"></a>

**已交付：** H43／S／C6 [三维网格材质逐遍准备与收尾](../../checklists/m08-device/methods-h43-mesh-pass.md#h43-mesh-pass-review)十键已落盘并回读；[权威账](../../checklists/m08-device/index.md#h43-mesh-pass-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 10**。H58／H26 不重计，不打开 builder 内部；正式门不动。

<a id="m08-h43-ff-lifetime-next"></a>

**已交付：** H43／S／C6 [`CHwFFShader` 共用材质资源生命周期](../../checklists/m08-device/methods-h43-mesh-pass.md#h43-ff-lifetime-review)三键已落盘并回读；[权威账](../../checklists/m08-device/index.md#h43-ff-lifetime-local)一次结转局部 known／原生静态 Reviewed 各 **10 → 13**。前十键不重计，派生 `Create` 只作调用边；正式门不动。

<a id="m08-h43-derived-factories-next"></a>

**已交付：** H43／S／C6 [三种派生材质的普通构造与工厂](../../checklists/m08-device/methods-h43-mesh-pass.md#h43-derived-factories-review)同合同合批六键，另记[唯一普通显式余键](../../checklists/m08-device/methods-h43-mesh-pass.md#h43-ordinary-remainder-review) a:123。证据已落盘并回读；[权威账](../../checklists/m08-device/index.md#h43-derived-factories-local)一次结转局部 known／原生静态 Reviewed 各 **13 → 20**；普通显式差集归零，未审支持及待证事项留原组，正式门不动。

<a id="m08-h45-fragments-next"></a>

**已交付（有限静态）：** M08 H45／S／C6 [着色器片段图形语义、普通数据及所有权](../../checklists/m08-device/methods-h45-fragments.md#h45-fragments-review)按职责合批，已落盘并回读；[权威账](../../checklists/m08-device/index.md#h45-fragments-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 8**。组合表与阶段描述不计方法；正式分母、生产绑定、C6 映射及验收待证，发射、字节码／机器码及漏洞利用未审，正式门不动。

<a id="m08-h21-bounds-next"></a>

**已交付（有限静态）：** H21／P／C5 [延迟状态、四角外包及空输入](../../checklists/m08-device/methods-h21-delay-computed-bounds.md#h21-delay-computed-bounds-review)整类三键已落盘并回读；[权威账](../../checklists/m08-device/index.md#h21-delay-computed-bounds-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 3**。普通显式差集归零；正式条件、生产绑定和双架构验收待证。H19 DUV8 留原组，builder 不续审，正式门不动。

<a id="m08-h18-texture-surface-next"></a>

**已交付（有限静态）：** H18／D／C1 [`CD3DTextureSurface` 纹理与表面桥](../../checklists/m08-device/methods-h18-texture-surface.md#h18-texture-surface-review)整类五键已落盘并回读；[权威账](../../checklists/m08-device/index.md#h18-texture-surface-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 5**。普通显式差集为零，正式门不动。

<a id="m08-h17-texture-next"></a>

**已交付（有限静态）：** H17／D／C1 [`CD3DTexture` 整类逐签名简表](../../checklists/m08-device/methods-h17-texture.md#h17-texture-review)，复用 H18 交接但不重计，已一次结转至[模块权威账](../../checklists/m08-device/index.md#h17-texture-local)。普通显式差集归零；[真实余项](../../checklists/m08-device/methods-h17-texture.md#交接与真实余项)留在 H17/C1，正式门不动，不为运行差异另派。

<a id="m08-h20-vidmem-texture-next"></a>

**已交付（有限静态）：** M08 H20／D／C1 [显存纹理包装整类](../../checklists/m08-device/methods-h20-vidmem-texture.md#h20-vidmem-texture-review)已落盘并全文回读；[权威账](../../checklists/m08-device/index.md#h20-vidmem-texture-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 6**。H17／H18／H76 等链路仅作旁证，已定位显式差集为零；C1 正式支持及验收待证，正式门不动。

<a id="m08-h53-primary-color-source-next"></a>

**已交付（有限静态）：** M08 H53／B／C4 [主色源普通接口](../../checklists/m08-device/methods-h53-primary-color-source.md#h53-primary-color-source-review)已落盘并全文回读；[权威账](../../checklists/m08-device/index.md#h53-primary-color-source-local)一次结转 1 条声明级支持，局部 known／原生静态 Reviewed 各 **0 → 0**。既审实现不重计，正式门不动，待证留原组。

<a id="m08-h44-graphics-card-table-next"></a>

**已交付（有限静态）：** M08 H44／A／C9 [显卡标识声明与直接匹配](../../checklists/m08-device/support-h44-graphics-card-table.md#h44-graphics-card-table-review)已落盘并全文回读；[权威账](../../checklists/m08-device/index.md#h44-graphics-card-table-local)一次结转 1 包数据支持，局部 known／原生静态 Reviewed 各 **0 → 0**。跨组定义不重计，正式门不动。

<a id="m08-h22-gpu-marker-next"></a>

**已交付（有限静态）：** M08 H22／A／C9 [普通 GPU marker 包装六键](../../checklists/m08-device/methods-h22-gpu-marker.md#h22-gpu-marker-review)已落盘并全文回读，[权威账](../../checklists/m08-device/index.md#h22-gpu-marker-local)一次结转局部 known／原生静态 Reviewed 各 **0 → 6**，已回读确认。H02 B31/B32 不重计；H23/H24 属 CA，只核边界，不合批；正式门不动。

<a id="m08-h23-hardware-header-next"></a>

**已交付（有限静态）：** M08 H23／H24 · A／CA [聚合头与 RC 接线](../../checklists/m08-device/support-h23-h24-hardware-header-resource.md#h23-h24-hardware-support-review)已落盘并全文回读，[权威账](../../checklists/m08-device/index.md#h23-h24-hardware-support-local)一次结转一包；两组物理归属不变，局部 known／原生静态 Reviewed 各 **0 → 0**。真实文本包含、声明与有体消费分记；不推产物，正式门不动。

<a id="m08-h80-h81-text-shader-resource-next"></a>

**已交付（有限静态）：** M08 H80／H81 · A／CA [文字着色器 ID 与 RC 声明](../../checklists/m08-device/support-h80-h81-text-shader-resource.md#h80-h81-text-shader-resource-review)已落盘并全文回读，[权威账](../../checklists/m08-device/index.md#h80-h81-text-shader-resource-local)一次结转。核对 16 个 ID、同名声明与直接消费者；两组归属不变。未读载荷及发射，实际构建与绑定待证留原组，正式门不动。

<a id="m08-effects-vs-support-next"></a>

**已交付（有限静态）：** [S05／S06／S07／S11／S12 效果源内 VS](../../checklists/m08-device/methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)已按[权威账](../../checklists/m08-device/index.md#effects-vs-support-local)一次结转，五组局部 known／静态 Reviewed 各 **1 → 2**。S06、S11 的 PS 与 VS 回链已同步，PS 不重计；有效入口选择、生产绑定、C6 映射和验收待证，正式门不动。

<a id="m08-s13-text-shader-source-next"></a>

**已交付（有限静态）：** M08 S13／Q／C3 [文字着色器源](../../checklists/m08-device/support-s13-text-shader-source.md#s13-text-shader-source-review)及[原组](../../checklists/m08-device/checklist-005.md#s13-task)已按[权威账](../../checklists/m08-device/index.md#s13-text-shader-source-local)一次结转。四原文件、16 条 technique 声明不计方法；发射、二进制未审，生产绑定、候选映射及验收待证，正式门不动。

**已交付（有限静态）：** H05 [`CD3DGlyphTank` 普通生命周期](../../checklists/m08-device/h05-h06-local-reconciliation.md#h05-glyph-tank-review)已先落证并回读；[同一差集表](../../checklists/m08-device/h05-h06-local-reconciliation.md#h05-h06-difference)一次结转 **22** 键，[权威账](../../checklists/m08-device/index.md#h05-glyph-tank-local)同步。原 bank **15** 键不重计，正式门不动。

<a id="m08-h05-temporary-surface-next"></a>

**已交付（有限静态）：** H05 [`CD3DGlyphBankTemporarySurface` 普通表面生命周期](../../checklists/m08-device/methods-h05-temporary-surface.md#h05-temporary-surface-review)已落盘并全文回读，[同组差集](../../checklists/m08-device/h05-h06-local-reconciliation.md#h05-h06-difference)及[权威账](../../checklists/m08-device/index.md#h05-temporary-surface-local)一次结转七键。H05 已定位普通显式余键为空；两条 `PERFMETER` 条件定义与支持待证留原账，已审 bank／tank、H06 及正式门不动。

<a id="m08-h70-3d-software-fallback-next"></a>

**已交付（有限静态）：** H70／R／C7 [普通 3D 软件回退整类](../../checklists/m08-device/methods-h70-3d-software-fallback.md#h70-3d-software-fallback-review)已落盘并全文回读，按[局部权威账](../../checklists/m08-device/index.md#h70-3d-software-fallback-local)一次结转；普通显式余键为空，支持与验收待证留 H70，正式门不动。

<a id="m08-serial-after-h70-3d-software-fallback"></a>

**已交付（有限静态）：** H68／R／C7 [`CHwSurfaceRenderTarget` 普通 3D 主生命周期](../../checklists/m08-device/checklist-003.md#h68-3d-lifecycle-review)已在现有组账落盘并定点回读，[局部权威账](../../checklists/m08-device/index.md#h68-3d-lifecycle-local)一次结转十键。H68 其余职责及正式验收仍待证，正式门不动。

<a id="m08-serial-after-h68-3d-lifecycle"></a>

**已交付（有限静态）：** H68／R／C7 [`CHwSurfaceRenderTarget` 普通 2D 目标绑定后裁剪、状态准备及 `Clear`／`DrawBitmap` 派发](../../checklists/m08-device/checklist-003.md#h68-2d-state-review)已在共享组账落盘并定点回读，[累计权威账](../../checklists/m08-device/index.md#h68-2d-state-local)一次结转五键，局部 known／原生静态 Reviewed 各 **10 → 15**。旧键和部分定义不计，正式门不动。

<a id="m08-serial-after-h68-2d-state"></a>

**已交付（有限静态）：** H68／R／C7 [`CHwSurfaceRenderTarget` 普通 2D 路径填充与描边派发](../../checklists/m08-device/checklist-003.md#h68-2d-path-review)已有[累计权威账](../../checklists/m08-device/index.md#h68-2d-path-local)，局部 known／原生静态 Reviewed 各 **15 → 23**。

<a id="m08-serial-after-h68-2d-path"></a>

**已交付（有限静态）：** H68／R／C7 [普通 2D 字形与视频位图派发](../../checklists/m08-device/checklist-003.md#h68-2d-glyph-review)已在组账落盘并全文回读，[累计权威账](../../checklists/m08-device/index.md#h68-2d-glyph-local)一次结转四键，局部 known／原生静态 Reviewed 各 **23 → 27**。视频只核同上下文的 `DrawBitmap` 包装，不展开媒体链；正式门不动。

<a id="m08-serial-after-h68-2d-glyph"></a>

**已交付（有限静态）：** H68／R／C7 [普通 2D 效果合成与图形提交](../../checklists/m08-device/checklist-003.md#h68-2d-effect-review)仅核 `ComposeEffect` 与 `HwShaderFillPath` 两个完整定义。组账写后全文回读，[累计权威账](../../checklists/m08-device/index.md#h68-2d-effect-local)一次结转两键，局部 known／原生静态 Reviewed 各 **27 → 29**；正式门不动。

<a id="m08-serial-after-h68-2d-effect"></a>

**已交付（有限静态）：** H68／R／C7 [普通 2D 层保存与合成](../../checklists/m08-device/checklist-003.md#h68-2d-layer-review)覆盖 `BeginLayerInternal`／`EndLayerInternal` 及同层备份引用的构造、析构。四个定义键落盘并回读，[累计权威账](../../checklists/m08-device/index.md#h68-2d-layer-local)一次结转，局部 known／原生静态 Reviewed 各 **29 → 33**；正式门不动。

<a id="m08-serial-after-h68-2d-layer"></a>

**已交付（有限静态）：** H68／R／C7 [普通中间位图创建与目标纹理出口](../../checklists/m08-device/checklist-003.md#h68-bitmap-output-review)覆盖 `CreateRenderTargetBitmap`、`GetHwDestinationTexture`、`PopulateDestinationTexture` 的分支、交接与失败出口。三键落盘回读，[累计权威账](../../checklists/m08-device/index.md#h68-bitmap-output-local)一次结转，局部 known／原生静态 Reviewed 各 **33 → 36**；正式门不动。

<a id="m08-serial-after-h68-bitmap-output"></a>

**已交付（有限静态）：** H68／R／C7 [基类生命周期与查询的普通差集九键](../../checklists/m08-device/checklist-003.md#h68-ordinary-remainder-review)已写后回读，[权威账](../../checklists/m08-device/index.md#h68-ordinary-remainder-local)一次结转，局部 known／原生静态 Reviewed 各 **36 → 45**（H68a **39**、H68b **6**）。已核普通差集为空；条件诊断、仅声明及正式门留原位。

<a id="m08-serial-after-h68-ordinary-remainder"></a>

**已交付（有限静态）：** H61／S／C6 [整类普通设备效果包装](../../checklists/m08-device/methods-h61-shader-effect.md#h61-shader-effect-review)已落盘、回读，按共享表去重并[一次结转](../../checklists/m08-device/index.md#h61-shader-effect-local)。只覆盖创建、绑定、有效性和资源寿命，不把采样或绘制归给本类。H68 与 H61 留账事项各留原组，正式门不动。

<a id="m08-serial-after-h61-shader-effect"></a>

[H62 普通入口合同已局部结转](../../checklists/m08-device/index.md#h62-converter-contract-local)。

<a id="h63-float-constants-next"></a>
**已交付（有限静态）：** H63／S／C6 的[四个普通浮点入口与同合同的两条矩阵入口](../../checklists/m08-device/methods-h63-float-constants.md#h63-float-constants-review)已落盘并全文回读，[权威账](../../checklists/m08-device/index.md#h63-float-constants-local)一次结转。共享接口和写回只作判据，不重开包装引用交接、发射或漏洞利用；正式门不动。

<a id="h69-shared-resources-next"></a>
**已交付（有限静态）：** [H69／R／C7 普通设备共享资源生命周期簇](../../checklists/m08-device/methods-h69-shared-resources.md#h69-shared-resources-review)已落盘并全文回读，[权威账](../../checklists/m08-device/index.md#h69-shared-resources-local)一次结转八键。覆盖构造／初始化与色彩分量源建立、缓存索引和色彩分量取得、逐图元复位及析构归还；既有包装引用交接不重计，正式门不动。H63 余项留原组。

<a id="h69-destination-texture-next"></a>
**已交付（有限静态）：** [H69／R／C7 普通共享资源取用与显式差集](../../checklists/m08-device/methods-h69-ordinary-remainder.md#h69-ordinary-remainder-review)已落盘并回读。从 H69a `GetHwDestinationTexture` 接手，同包覆盖缓存、暂存对象、纯色转发及普通资源派生余项；[累计权威账](../../checklists/m08-device/index.md#h69-ordinary-remainder-local)一次结转十五键，局部 known／原生静态 Reviewed 各 **9 → 24**，普通显式差集为空。H40 只回链，不重计；正式门不动。

**已交付：** M04 队列已到 Q37；[有限分区账](../../checklists/m04-geometry/reconciliation.md#m04-partition-reconciliation)与[资料／配置绑定／行为映射阻碍分簇](../../checklists/m04-geometry/reconciliation.md#m04-acceptance-blockers)已落盘并回读。M04 局部待证留原归属，不作为独立 M05 有限静态批的全局前置；实际跨模块合同仍待证，正式门不动。

**M05 当前：** [模块级有限对账](../../checklists/m05-raster/reconciliation.md#m05-partition-reconciliation)及[阻碍分簇](../../checklists/m05-raster/reconciliation.md#m05-acceptance-blockers)已落盘，验收待证。[Q44 编译及导入配置](../../checklists/m05-raster/support-q44.md#q44-closeout)已落盘，验收待证。[Q43 聚合头](../../checklists/m05-raster/support-q43.md#q43-closeout)已落盘，验收待证。[Q42 PCH 支持](../../checklists/m05-raster/support-q42.md#q42-closeout)已落盘，验收待证。[Q41 写保护位图](../../checklists/m05-raster/methods-q41.md#q41-closeout)已落盘，验收待证。[Q40 系统位图与占位源](../../checklists/m05-raster/methods-q40.md#q40-closeout)已落盘，验收待证。[Q39 固定点颜色常量](../../checklists/m05-raster/support-q39.md#q39-closeout)已落盘，验收待证。[Q38 格式量化](../../checklists/m05-raster/methods-q38.md#q38-closeout)已落盘，验收待证。[Q37 高精度 Gamma](../../checklists/m05-raster/methods-q37.md#q37-closeout)已落盘，验收待证。[Q36 抖动及包含实例](../../checklists/m05-raster/methods-q36.md#q36-closeout)已落盘，验收待证。[Q35 同格式扫描复制](../../checklists/m05-raster/methods-q35.md#q35-closeout)已落盘，验收待证。[Q34 索引色及格式转换](../../checklists/m05-raster/methods-q34.md#q34-closeout)已落盘，验收待证。[Q33 SSE2 与标量回连](../../checklists/m05-raster/methods-q33.md#q33-closeout)已落盘，验收待证。[Q32 标量与 MMX 混合](../../checklists/m05-raster/methods-q32.md#q32-closeout)已落盘，验收待证。[Q31 预乘与去预乘](../../checklists/m05-raster/methods-q31.md#q31-closeout)已落盘，验收待证。[Q30 管线构建与收尾](../../checklists/m05-raster/methods-q30.md#q30-closeout)已落盘，验收待证。[Q29 中间缓冲与管线执行](../../checklists/m05-raster/methods-q29.md#q29-closeout)已落盘，验收待证。[Q28 操作接口、参数及派发](../../checklists/m05-raster/methods-q28.md#q28-closeout)已落盘，验收待证。[Q27 参数、选择及输出 B01](../../checklists/m05-raster/methods-q27.md#q27-closeout)已落盘，验收待证。[Q26 布局与支持 B01](../../checklists/m05-raster/support-q26.md#q26-closeout)已落盘，验收待证。[Q25 反向包装及组末 B04](../../checklists/m05-raster/methods-q25.md#q25-closeout)已落盘，验收待证。[Q24 非对齐及组末 B06](../../checklists/m05-raster/methods-q24.md#q24-closeout)已落盘，验收待证。[Q23 项目支持 B01](../../checklists/m05-raster/support-q23.md#q23-closeout)已落盘，验收待证。[Q22 聚合头支持 B01](../../checklists/m05-raster/support-q22.md#q22-closeout)已落盘，验收待证。[Q21 关联、提交及组末 B02](../../checklists/m05-raster/methods-q21.md#q21-closeout)已落盘，验收待证。[Q20 PCH 支持 B01](../../checklists/m05-raster/support-q20.md#q20-closeout)已落盘，验收待证。[Q19 位图目标及组末 B08](../../checklists/m05-raster/methods-q19.md#q19-closeout)已落盘，验收待证。[Q18 路径及组末 B08](../../checklists/m05-raster/methods-q18.md#q18-closeout)已落盘，验收待证。[Q17 宏与组末 B06](../../checklists/m05-raster/methods-q17.md#q17-closeout)已落盘，验收待证。[Q16 中间目标及局部组末 B01](../../checklists/m05-raster/methods-q16.md#q16-closeout)已落盘，验收待证。[Q15 初始化及局部组末 B01](../../checklists/m05-raster/methods-q15.md#q15-closeout)已落盘，验收待证。[Q14 窗口宏及组末 B04](../../checklists/m05-raster/methods-q14.md#q14-closeout)已落盘，验收待证。[Q13 alpha 生命周期及组末 B01](../../checklists/m05-raster/methods-q13.md#q13-closeout)已落盘，验收待证。[Q12 扫描与局部组末 B03](../../checklists/m05-raster/methods-q12.md#q12-closeout)已落盘，验收待证。[Q11 裁剪与局部组末 B01](../../checklists/m05-raster/methods-q11.md#q11-closeout)已落盘，验收待证。[Q10 宏与组末 B04](../../checklists/m05-raster/methods-q10.md#q10-closeout)已落盘，验收待证。[Q09 外层缓存及组末 B02](../../checklists/m05-raster/methods-q09.md#q09-closeout)已落盘，验收待证。[Q08 文字及组末 B03](../../checklists/m05-raster/methods-q08.md#q08-closeout)已落盘，验收待证。[Q07 拼接与组末 B02](../../checklists/m05-raster/methods-q07.md#q07-closeout)已落盘，验收待证。[Q06 局部组末 B03](../../checklists/m05-raster/methods-q06.md#q06-closeout)已落盘，验收待证。[Q05 支持与组末 B09](../../checklists/m05-raster/methods-q05.md#q05-closeout)已落盘，验收待证。[Q04 宏与局部组末 B05](../../checklists/m05-raster/methods-q04.md#q04-closeout)已落盘，验收仍待证。[Q03 支持与局部组末 B18](../../checklists/m05-raster/methods-q03-002.md#q03-closeout)已落盘，验收仍待证。[Q02 条件支持与局部组末 B13](../../checklists/m05-raster/methods-q02.md#q02-closeout)已落盘，正式验收待证。[Q01 补集 B08](../../checklists/m05-raster/methods-q01.md#q01-complement)验收待证，保留原归属。计数仅见[M05 类进度](../../checklists/m05-raster/class-progress.md)。

**M06 已交付：** [J-C_f32x4 同组余片](../../checklists/m06-effects/methods-j-f32x4.md#j-f32x4-remainder)本地转换与复合运算已有限静态交付；外置引用比较仅登记 F066 物理归属。计数及待证见[M06 现行账](../../checklists/m06-effects/index.md#j-f32x4-local)。

**M06 已交付：** [J-C_s16x8 的两条移位定义](../../checklists/m06-effects/methods-j-s16x8.md#j-s16x8-shift)及[同组对账](../../checklists/m06-effects/methods-j-s16x8.md#j-s16x8-closeout)已有限静态交付，计数与待证见[M06 现行账](../../checklists/m06-effects/index.md#j-s16x8-local)。

**M06 前轮：** [J-C_s32x4 引用比较与归属核对](../../checklists/m06-effects/methods-j-s32x4.md#j-s32x4-reference)已有限静态交付；`BinaryReference` 声明归属已核，定义绑定与比较验收仍待证，见[M06 现行账](../../checklists/m06-effects/index.md#j-s32x4-local)。

**M06 前轮：** [J-C_u128x1 / F015、F046](../../checklists/m06-effects/methods-j-u128x1.md#j-u128x1-closeout)已静态交付本地显式本体；[现行账](../../checklists/m06-effects/index.md#j-u128x1-local)保留验收待证。

**M06 前轮：** J-C_u16x4 / F016、F047 的[引用右项](../../checklists/m06-effects/methods-j-u16x4.md#j-u16x4-reference)净增 6 条有限 Reviewed，[局部对账](../../checklists/m06-effects/methods-j-u16x4.md#j-u16x4-closeout)累计 51/53。另一限定类型、外置打包及待绑定项不领取；验收待证见[M06 现行账](../../checklists/m06-effects/index.md#j-u16x4-local)。

**M06 前轮：** J-C_u16x8 的 [`ShuffleLow` / `ShuffleHigh` 普通分量语义](../../checklists/m06-effects/methods-j-u16x8.md#j-u16x8-shuffle)已有限静态交付，收尾计数与余项见[M06 现行账](../../checklists/m06-effects/index.md#j-u16x8-local)。

**M06 本轮：** J-C_u32（F018/F049）的[类末四键](../../checklists/m06-effects/methods-j-u32.md#j-u32-tail)按 Signed 两重载、StoreNonTemporal、Replicate 顺序落账；[本地定义账](../../checklists/m06-effects/methods-j-u32.md#j-u32-closeout) 59/59，余 0。数值判据未运行，待证见[M06 现行账](../../checklists/m06-effects/index.md#j-u32-local)；正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 前轮有限交付：** J-C_u32x2 的[跨文件打包与类末差集](../../checklists/m06-effects/methods-j-u32x2.md#j-u32x2-pack)净增 14 条，含 F047:119–120 两条物理定义；[类账](../../checklists/m06-effects/methods-j-u32x2.md#j-u32x2-closeout) **58/58**，余 0。数值判据未运行，验收待证见[M06 现行账](../../checklists/m06-effects/index.md#j-u32x2-local)；正式门不动。

**M06 前序有限交付：** J-C_u32x4 的 [B09 普通取反、转换、分量及混合](../../checklists/m06-effects/methods-j-u32x4.md#j-u32x4-remaining)与[类末对账](../../checklists/m06-effects/methods-j-u32x4.md#j-u32x4-closeout)已落盘并回读。净增 **9 条 SourceLocated / Reviewed**（F020 8、F051 1），限定类型 **72/72**，本组物理定义 **70/70**，未审定义与未绑定声明均为 0；F048 两条回连[原物理账](../../checklists/m06-effects/methods-j-u16x8.md#j-u32x4-pack-physical)，不重计。验收与 C2 待证见 [M06 现行账](../../checklists/m06-effects/index.md#j-u32x4-local)；正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 最新有限交付：** J-C_u64 的 [B03 复合赋值入口](../../checklists/m06-effects/methods-j-u64.md#j-u64-compound)、[B04 按值逻辑移位](../../checklists/m06-effects/methods-j-u64.md#j-u64-shift)净增 **8 条 SourceLocated / Reviewed**（F052 6、F021 2）。[M06 现行账](../../checklists/m06-effects/index.md#j-u64-local)已局部结转 **21/21**，未审本地定义为 0，另有 5 条未绑定声明。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮归属定位：** [J-C_u64 的五条声明](../../checklists/m06-effects/methods-j-u64.md#j-u64-binding)命中 0/5，均留 NE01 待新证据；不重复同一证据窗，Reviewed 净增 0。

**M06 本轮有限交付：** J-C_u64x1（F022/F053）的 [B04 引用右项及直接助手](../../checklists/m06-effects/methods-j-u64x1.md#j-u64x1-reference)已逐签名交付，仅核普通值运算、右值来源与独立结果。[类末对账](../../checklists/m06-effects/methods-j-u64x1.md#j-u64x1-local-inventory)已完成；增量、累计和验收待证见 [M06 现行账](../../checklists/m06-effects/index.md#j-u64x1-local)。数值判据未运行，正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 当前有限交付：** J-C_u64x2（F023/F054）的[整类静态证据与本地对账](../../checklists/m06-effects/methods-j-u64x2.md#j-u64x2-closeout)已交付；逐签名共享合同，增量、累计及待证见[M06 现行账](../../checklists/m06-effects/index.md#j-u64x2-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 当前有限交付：** J-C_u8x16（F024/F055）的[整类静态证据与本地对账](../../checklists/m06-effects/methods-j-u8x16.md#j-u8x16-closeout)已交付；字节数值、交错/零扩展及 F055 的跨类型饱和打包均保留逐签名证据。计数与验收待证见 [M06 现行账](../../checklists/m06-effects/index.md#j-u8x16-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 前批有限交付：** J-C_u8x8（F025/F056）的[整类静态证据与本地对账](../../checklists/m06-effects/methods-j-u8x8.md#j-u8x8-closeout)已交付。

**M06 本轮有限交付：** J-PVOID（F031/F064）仅交付 [`C_pVoid` 类型视图职责](../../checklists/m06-effects/methods-j-pvoid.md#j-pvoid-view)。[底层部分单列待证](../../checklists/m06-effects/methods-j-pvoid.md#j-pvoid-ne03)，计数及验收状态见 [M06 现行账](../../checklists/m06-effects/index.md#j-pvoid-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_f32x1（F032/F065）的[普通指针包装职责](../../checklists/m06-effects/methods-j-p-f32x1.md#j-p-f32x1-wrapper)已交付；未审签名、编译归属与 C2 映射待证见 [M06 现行账](../../checklists/m06-effects/index.md#j-p-f32x1-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_f32x4（F033/F066）的[普通图形接口、声明布局和返回／写回合同](../../checklists/m06-effects/methods-j-p-f32x4.md#j-p-f32x4-contract)已逐键交付。跨组定义只归物理所在组；[底层独立待证组](../../checklists/m06-effects/methods-j-p-f32x4.md#j-p-f32x4-ne03)未领取，未审未勾。计数与待证见 [M06 现行账](../../checklists/m06-effects/index.md#j-p-f32x4-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_s32x4（F067）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-s32x4.md#j-p-s32x4-contract)已逐键交付，F067 本地 **11/11**；[模块现行账](../../checklists/m06-effects/index.md#j-p-s32x4-local)保留待证，[底层独立范围](../../checklists/m06-effects/methods-j-p-s32x4.md#j-p-s32x4-ne03)未领取、未勾。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_u128x1（F068）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u128x1.md#j-p-u128x1-contract)已逐键交付，F068 本地 **11/11**；[模块现行账](../../checklists/m06-effects/index.md#j-p-u128x1-local)已落盘并回读。共享证据不重计；实际绑定与 C2 待证，底层访存、机器码、漏洞与利用未审。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_u16（F034/F069）的[普通图形数值、类型接口与状态职责](../../checklists/m06-effects/methods-j-p-u16.md#j-p-u16-contract)已逐键交付：F069 四键有限 Reviewed，[F034 七键](../../checklists/m06-effects/methods-j-p-u16.md#j-p-u16-unreviewed)只登记、未审。共享证据不重计；[模块现行账](../../checklists/m06-effects/index.md#j-p-u16-local)保留绑定、布局及 C2 待证。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_u16x4（F070）的[普通图形类型、声明布局及状态职责](../../checklists/m06-effects/methods-j-p-u16x4.md#j-p-u16x4-contract)已逐键交付：16 个本地定义有限 Reviewed，[3 条待绑定声明](../../checklists/m06-effects/methods-j-p-u16x4.md#j-p-u16x4-unreviewed)只登记、未审。共享键保留原状态，不重计；[模块现行账](../../checklists/m06-effects/index.md#j-p-u16x4-local)保留绑定、布局与 C2 待证。底层未审，正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_u16x8（F035/F071）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u16x8.md#j-p-u16x8-contract)已逐键交付：F071 **16 个有限 Reviewed**，[F035 七定义及 F071 三外置声明](../../checklists/m06-effects/methods-j-p-u16x8.md#j-p-u16x8-unreviewed)留账未审。共享键不重计；[模块现行账](../../checklists/m06-effects/index.md#j-p-u16x8-local)保留绑定、布局与 C2 待证。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** J-P_u32（F036/F072）在 [R_u32 普通图形接口](../../checklists/m06-effects/methods-j-p-u32.md#j-p-u32-contract)基础上，已对账 [P_u32 两条普通构造（F072:72–73）](../../checklists/m06-effects/methods-j-p-u32.md#j-p-u32-ptr-constructors)。F072 共 21 个有限 Reviewed；F036 十个定义、继承索引及实际读写仍未审。计数及待证项见[模块现行账](../../checklists/m06-effects/index.md#j-p-u32-local)；正式门不动。

**M06 本轮有限交付：** J-P_u32x2（F073）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u32x2.md#j-p-u32x2-contract)已写后全文回读；12 个本地定义有限 Reviewed，[3 条待绑定声明](../../checklists/m06-effects/methods-j-p-u32x2.md#j-p-u32x2-unreviewed)留账未审。共享键保留原状态、不重计；[模块现行账](../../checklists/m06-effects/index.md#j-p-u32x2-local)与组清单已回读。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮文档同步：** J-P_u32x4（F037/F074）的[有限组账](../../checklists/m06-effects/methods-j-p-u32x4.md#j-p-u32x4-contract)及余段已回读，并同步[组状态](../../checklists/m06-effects/checklist-003.md#j-p-u32x4-task)与[模块汇总](../../checklists/m06-effects/index.md#j-p-u32x4-local)。既有记录为 F074 21 个定义有限 Reviewed、[F037 7 个定义仅登记、未审](../../checklists/m06-effects/methods-j-p-u32x4.md#j-p-u32x4-unreviewed)；本轮不新增审查，C2 仍待证。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 J-P_u64x1（F075）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u64x1.md#j-p-u64x1-contract)已逐键落盘并回读：12 个本地定义有限 Reviewed，[3 条待绑定声明](../../checklists/m06-effects/methods-j-p-u64x1.md#j-p-u64x1-unreviewed)未审。共享键不重计，绑定、C2 与底层边界见[模块现行账](../../checklists/m06-effects/index.md#j-p-u64x1-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 J-P_u64x2（F076）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u64x2.md#j-p-u64x2-contract)逐键交付：12 个本地显式定义有限 Reviewed，[3 条待绑定声明](../../checklists/m06-effects/methods-j-p-u64x2.md#j-p-u64x2-unreviewed)未审、不计定义。共享键不重计；绑定、C2 与底层边界见[模块现行账](../../checklists/m06-effects/index.md#j-p-u64x2-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 J-P_u8（F077）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u8.md#j-p-u8-contract)逐键交付；计数及待证见[模块现行账](../../checklists/m06-effects/index.md#j-p-u8-local)。共享键不重计，底层未审，正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 J-P_u8x16（F078）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u8x16.md#j-p-u8x16-contract)逐键交付：12 个本地显式定义有限 Reviewed，[3 条待绑定声明](../../checklists/m06-effects/methods-j-p-u8x16.md#j-p-u8x16-unreviewed)未审、不计定义。共享键不重计；[模块现行账](../../checklists/m06-effects/index.md#j-p-u8x16-local)保留绑定、布局与 C2 待证。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 J-P_u8x8（F079）的[普通图形接口、声明布局及正常状态](../../checklists/m06-effects/methods-j-p-u8x8.md#j-p-u8x8-contract)：12 个本地显式定义有限 Reviewed、3 条声明仅登记。共享键不重计；[模块现行账](../../checklists/m06-effects/index.md#j-p-u8x8-local)保留配置、绑定、布局及 C2 待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 P-params（F057）的[正常参数、声明布局及调用合同](../../checklists/m06-effects/methods-p-params.md#p-params-contract)，与 E-list 的 `EffectParams` 分列；计数及待证见[模块现行账](../../checklists/m06-effects/index.md#p-params-local)。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 P-public（F063）的[普通图形聚合、声明布局及正常状态](../../checklists/m06-effects/checklist-003.md#p-public-contract)。1 个支持头、0 个本地方法；[待证及计数](../../checklists/m06-effects/index.md#p-public-local)不改变正式门，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [C-build 与紧邻 C-pch](../../checklists/m06-effects/index.md#c-build-local)合记一个项目／PCH 支持合同：4 个支持文件，0 个本地方法；实际生效情况待证。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 [C-BitArray（F089）普通集合状态／布局](../../checklists/m06-effects/methods-c-bitarray.md#c-bitarray-contract)逐键交付；共享证据不重计，[模块现行账](../../checklists/m06-effects/index.md#c-bitarray-local)保留计数、有效布局与 C4 映射待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 [C-Register（F112）符号枚举、数据表示和正常静态状态](../../checklists/m06-effects/checklist-003.md#c-register-contract)；[模块现行账](../../checklists/m06-effects/index.md#c-register-local)登记 17 个定义有限 Reviewed、3 个留账未审。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 [C-Operator（F104/F105）符号、静态 IR 声明表示与正常元数据／状态](../../checklists/m06-effects/checklist-003.md#c-operator-contract)；[模块现行账](../../checklists/m06-effects/index.md#c-operator-local)登记 34 个定义有限 Reviewed、8 个留账未审，不扩相邻类。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 [C-OperatorFlags（F106）普通符号、声明分组与静态非执行状态](../../checklists/m06-effects/checklist-003.md#c-operator-flags-contract)；[模块现行账](../../checklists/m06-effects/index.md#c-operator-flags-local)登记 1 张静态属性表、0 个本地方法定义。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** 仅 [C-OperatorOpcodes（F107）文档归属、静态表存在／类别与配置支持](../../checklists/m06-effects/checklist-003.md#c-operator-opcodes-contract)。细节留原组账未审，不推断缺实现；[模块现行账](../../checklists/m06-effects/index.md#c-operator-opcodes-local)仍为正式门未勾、四格 NotRun、Stage3GlobalLocked。

**M06 本轮有限交付：** [C-Program（F110/F111）](../../checklists/m06-effects/checklist-003.md#c-program-contract)仅普通上下文声明、静态数据表示、配置和非执行生命周期接口；[未审范围](../../checklists/m06-effects/checklist-003.md#c-program-unreviewed)及[计数／待证](../../checklists/m06-effects/index.md#c-program-local)已留账。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [C-DependencyGraph（F094）](../../checklists/m06-effects/checklist-003.md#c-dependency-graph-contract)仅图记录、字段和普通集合状态的静态表示；[已证计数与待证](../../checklists/m06-effects/index.md#c-dependency-graph-local)已落盘回读，0 个方法体获审，[其余范围](../../checklists/m06-effects/checklist-003.md#c-dependency-graph-unreviewed)未审。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [C-Bubbler（F090/F091）](../../checklists/m06-effects/checklist-003.md#c-bubbler-contract)仅普通类型、状态字段和构造时的状态绑定（1 个定义键）；[未审范围](../../checklists/m06-effects/checklist-003.md#c-bubbler-unreviewed)及[计数／待证](../../checklists/m06-effects/index.md#c-bubbler-local)留在原账。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [C-FlowControl（F096）](../../checklists/m06-effects/checklist-003.md#c-flow-control-contract)仅类型声明、字段与非执行合同；[全部方法体明确未审](../../checklists/m06-effects/checklist-003.md#c-flow-control-unreviewed)，0 个方法体获审。[模块现行账](../../checklists/m06-effects/index.md#c-flow-control-local)保留待证项；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 文档对账：** C-Locator 至 C-Dump 的八组均已有有限记录。[M06 模块账](../../checklists/m06-effects/index.md#c-locator-local)已补齐 C-Locator、C-Mapper、C-FlushMemory 回链；C-Shuffle／C-ShuffleRegs 仅有界支持，C-Coder86／C-Assemble 及 C-Dump 仅归属与配置文档核对。余项按原组留账未审／待证，不重审、不重计，不关闭正式门；四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [P-build 与紧邻 P-pch](../../checklists/m06-effects/index.md#p-build-local)合记一个配置文本批，保留原组归属。仅确认项目声明、源码归属及 PCH 配置文本；不推实际产物，不审实现。两组正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [P-caps（F116）](../../checklists/m06-effects/checklist-004.md#p-caps-task)仅普通图形能力声明、数据模型与配置支持；[模块账](../../checklists/m06-effects/index.md#p-caps-local)保留来源、实际配置、布局及消费待证。0 个方法获审，正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [P-d3dtypes（F117）](../../checklists/m06-effects/checklist-004.md#p-d3dtypes-task)仅普通图形数据、位宽／声明和项目边界；[未审范围](../../checklists/m06-effects/checklist-004.md#p-d3dtypes-unreviewed)与[模块现行账](../../checklists/m06-effects/index.md#p-d3dtypes-local)已登记。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [P-d3dhal（F118）](../../checklists/m06-effects/checklist-004.md#p-d3dhal-task)与紧邻 [P-shim（F131）](../../checklists/m06-effects/checklist-004.md#p-shim-task)合记一个声明／包含／配置支持批，保留原组归属。[模块现行账](../../checklists/m06-effects/index.md#p-d3dhal-local)区分已核接口、未审实现与待证绑定。0 个方法定义获审，正式门未勾，四格 NotRun，Stage3GlobalLocked。

**M06 本轮有限交付：** [P-macros（F119）](../../checklists/m06-effects/checklist-004.md#p-macros-task)仅普通数据、平台条件与声明性合同；[未审范围](../../checklists/m06-effects/checklist-004.md#p-macros-unreviewed)单列，计数与正式状态见[模块账](../../checklists/m06-effects/index.md#p-macros-local)。

**M06 本轮有限交付：** [P-reg（F129/F130）](../../checklists/m06-effects/checklist-004.md#p-reg-task)仅核普通图形数据、声明、静态状态及所有权；[模块账](../../checklists/m06-effects/index.md#p-reg-local)保留计数、未审与待证，正式门未勾。

**M06 本轮有限交付：** [P-rdtrans（F127/F128）](../../checklists/m06-effects/checklist-004.md#p-rdtrans-task)仅核声明性类型、普通图形元数据和项目归属；实际未审范围与正式状态见[模块账](../../checklists/m06-effects/index.md#p-rdtrans-local)。

**M06 本轮有限交付：** [L-build（F132/F134）与紧邻 L-pch（F135/F136）](../../checklists/m06-effects/index.md#l-build-local)合记一个配置／聚合文本批，2 原组／4 文件，0 个方法体获审。仅核本地项目、传统入口、PCH 与包含文本；正式门未勾，四格 NotRun，Stage3GlobalLocked。[P-trans／P-shader](../../plans/m06-effects/queue-002.md#serial-l-build-disposition)本批跳过，原队列及未审状态保留。

**M06 队内串行已到原队列末项：** [L-platform（F133）](../../checklists/m06-effects/index.md#l-platform-local)仍未审；[E-build／E-pch](../../checklists/m06-effects/index.md#e-build-pch-local)仅合记既有项目／PCH 声明和支持文本，已落盘并回读，不证明实际构建。M06 局部未审与正式验收待证留原归属，不表示队列全面审查或验收完成。

**M07 有限交付：** [S-storage／`CGlyphRunStorage`（F008/F009）](../../checklists/m07-text/methods-s-storage.md#cglyphrunstorage)的本地签名静态证据已落盘；[M07 权威账](../../checklists/m07-text/index.md#first-glyph-class)保留计数、未证合同及父门状态。

**M07 本轮有限交付：** [S-base／`CBaseGlyphRun`（F003）](../../checklists/m07-text/methods-s-base.md#cbaseglyphrun)仅普通字形接口、数据寿命与兼容性静态审查；[M07 权威账](../../checklists/m07-text/index.md#next-base-glyph-class)记录计数及待证合同，不改正式门。

**M07 本轮有限交付：** [T-painter／`CBaseGlyphRunPainter`（F001/F002）](../../checklists/m07-text/methods-t-painter.md#cbaseglyphrunpainter)已登记并勾选本地签名静态证据；[M07 权威账](../../checklists/m07-text/index.md#next-base-glyph-painter-class)保留计数、待证及正式门状态。

**M07 本轮有限交付：** [D-bitmap／`CBitmapReader`（F004/F005）](../../checklists/m07-text/methods-d-bitmap.md#cbitmapreader)已登记逐签名静态证据；[M07 权威账](../../checklists/m07-text/index.md#next-d-bitmap)保留计数、其余未审类及 D1–D3 待证。

**M07 本轮有限交付：** [D-perf／诊断计量（F010/F011）](../../checklists/m07-text/methods-d-perf.md#d-perf-local)仅正常统计、编译条件和资源寿命；[M07 权威账](../../checklists/m07-text/index.md#next-d-perf)保留已审与仅登记定义体、P1–P3 待证及正式门状态。四格 NotRun，Stage3GlobalLocked。

**M07 本轮有限交付：** [A-build（F007）与紧邻 A-pch（F012/F013）](../../checklists/m07-text/index.md#a-build-pch-local)合记声明支持批，两组独立归属；仅证项目/PCH 本体和直接支持边，不推实际绑定。正式验收待证，四格 NotRun，Stage3GlobalLocked。

**M07 本轮有限交付：** [A-export（F006）](../../checklists/m07-text/index.md#a-export-local)的聚合声明、普通字形源码消费者及虚声明/布局边界已落盘；不推定实际 ABI，不增方法键。M07 先前局部未审、支持/映射待证及正式门留在原组，有限交付不表示模块验收完成。四格 NotRun，Stage3GlobalLocked。

**M08 本轮有限交付：** [M08-S2-H01 / B01](../../checklists/m08-device/methods-h01.md#h01-source-lifetime) 先补写后回读；[B02 有效区域与更新跟踪](../../checklists/m08-device/methods-h01.md#h01-valid-area)新增 10 项原签名静态证据。累计计数、类余项、待证及正式门见[M08 权威账](../../checklists/m08-device/index.md#h01-local)。M07 局部待证不变。

**M08 B03 有限交付：** [H01 / Lock、系统内存准备与同步及同类虚入口](../../checklists/m08-device/methods-h01.md#h01-lock)新增 5 项原签名静态 Reviewed；[M08 权威账](../../checklists/m08-device/index.md#h01-local)记累计、类余项及 L1–L4 待证。正式门不动，四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B01 有限交付：** [创建首片](../../checklists/m08-device/checklist-001.md#h02-b01)的 `Create`、构造、`Init` 共 3 项静态 Reviewed；[M08 权威账](../../checklists/m08-device/index.md#h02-local)保留 E1/E2 待证及未勾正式门，四格 NotRun，Stage3GlobalLocked。H01 待证留原组。

**M08 H02 / B02 有限交付：** [纹理格式能力](../../checklists/m08-device/checklist-001.md#h02-b02)已登记 `GatherSupportedTextureFormats`、直接缓存读取及选型的逐签名静态证据；计数、待证与未勾正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B03 有限交付：** [多重采样能力与回退](../../checklists/m08-device/checklist-001.md#h02-b03)合批新增 5 项静态 Reviewed；[M08 权威账](../../checklists/m08-device/index.md#h02-local)累计 13 项。配置与映射待证，正式门不动，四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B04 有限交付：** [渲染目标格式检查](../../checklists/m08-device/checklist-001.md#h02-b04)合批新增 5 项静态 Reviewed；[M08 权威账](../../checklists/m08-device/index.md#h02-local)累计 18 项。映射与实际配置待证，正式门不动，四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B05 有限交付：** [基本能力与渲染状态自检](../../checklists/m08-device/checklist-001.md#h02-b05)新增 2 项静态 Reviewed；[M08 权威账](../../checklists/m08-device/index.md#h02-local)累计 20 项。映射与实际配置待证，正式门不动，四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B06 有限交付：** [创建期驱动兼容政策](../../checklists/m08-device/checklist-001.md#h02-b06)只有 `CheckBadDeviceDrivers` 1 项新增静态 Reviewed；[M08 权威账](../../checklists/m08-device/index.md#h02-local)累计 21 项。配置、诊断与映射仍待证；正式门不动，四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B07 有限交付：** [场景生命周期](../../checklists/m08-device/checklist-001.md#h02-b07)已登记 `BeginScene`／`EndScene` 静态证据；必要直接边不重计。计数、待证和正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B08 有限交付：** [渲染目标绑定](../../checklists/m08-device/checklist-001.md#h02-b08)合批登记 `SetRenderTarget`／`SetRenderTargetForEffectPipeline` 的静态状态、引用及错误合同；直接边不重计。计数、待证及未勾正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B09 有限交付：** [深度模板绑定与解绑](../../checklists/m08-device/checklist-001.md#h02-b09)已登记 `SetDepthStencilSurface`／`ReleaseUseOfDepthStencilSurface` 静态状态及寿命合同；相邻裁剪未并入。计数、待证及未勾正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B10 有限交付：** [当前视口／矩形裁剪](../../checklists/m08-device/checklist-001.md#h02-b10)已逐键登记 `SetClipRect`、`GetClipRect` 和 `SetSurfaceToClippingMatrix` 的静态合同；直接边不重计。计数、E1/E2 待证及未勾正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B11 有限交付：** [3D 变换提交](../../checklists/m08-device/checklist-001.md#h02-b11)已登记 `Set3DTransforms` 与同一状态提交的必需直接边；B10 只回链。计数、待证和正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B12 有限交付：** [清屏状态提交与显式表面清零](../../checklists/m08-device/checklist-001.md#h02-b12)已登记 `Clear`、`ColorFill` 及同合同必要直接边；B08–B10 只回链。计数、E1/E2 待证和正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B13 有限交付：** [纹理绑定、采样器与阶段状态提交](../../checklists/m08-device/checklist-001.md#h02-b13)一次结转三个原定义及完整状态提交直接边；计数、E1/E2 与正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B14 有限交付：** [效果管线着色器对象取得、绑定与回收](../../checklists/m08-device/checklist-001.md#h02-b14)逐键登记 7 个 H02a 原定义，覆盖默认 PS、两档 VS、直接创建助手与析构回收；共享绑定边不重计。计数、待证与正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B15 有限交付：** [浮点格式能力与 Blur 选型](../../checklists/m08-device/checklist-001.md#h02-b15)已勾 `Is128BitFPTextureSupported` 的唯一 H02a 定义；探测、已入账的缓存读写及 Blur 普通失败边只回链。H02 累计 44 个（H02a 39、H02b 5）；待证与未勾正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B16 有限交付：** [着色器常量与相邻采样提交](../../checklists/m08-device/checklist-001.md#h02-b16) 已勾四个继承包装、缓存命中与失败后失效、同绘制采样及状态提交直接边。不是 H02a/H02b 新定义，不重复计数；E1/E2 与正式门见[M08 权威账](../../checklists/m08-device/index.md#h02-local)。四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B17 有限交付：** [已绑定流的三角图元提交](../../checklists/m08-device/checklist-001.md#h02-b17) 已勾三个绘制入口与两个共用定义，新增 5 个（H02a 3、H02b 2）。[权威账](../../checklists/m08-device/index.md#h02-local)累计 49 个（H02a 42、H02b 7）；候选列表／条带仅为文本对应，E1/E2 待证，正式门不勾，四格 NotRun，Stage3GlobalLocked。

**M08 H02 / B18 有限交付：** [普通用户内存（UP）三角图元提交](../../checklists/m08-device/checklist-001.md#h02-b18) 已勾两个 H02a 定义（新增 2，H02b 不增）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 51 个（H02a 44、H02b 7）。E1/E2 未核，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B19 有限交付：** [大图元切分与分批提交](../../checklists/m08-device/checklist-001.md#h02-b19)已勾 `DrawLargePrimitiveUP`，新增 1 个 H02a 定义，未重审或重计 B18。[权威账](../../checklists/m08-device/index.md#h02-local)累计 52 个（H02a 45、H02b 7）；候选仅作直接静态对应，E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B20 有限交付：** [整面纹理复制](../../checklists/m08-device/checklist-001.md#h02-b20)已勾 `CopyD3DTexture`，记录第 0 级复制、设备失效映射及表面引用归还；新增 1 个 H02a 定义，[权威账](../../checklists/m08-device/index.md#h02-local)累计 53 个（H02a 46、H02b 7）。E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B21 有限交付：** [表面矩形复制与缩放](../../checklists/m08-device/checklist-001.md#h02-b21)已勾 `StretchRect` 原定义及同合同内联转发，新增 2 个（H02a 1、H02b 1），不重计 B20。[权威账](../../checklists/m08-device/index.md#h02-local)累计 55 个（H02a 47、H02b 8）；E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B22 有限交付：** [系统内存表面与纹理上传](../../checklists/m08-device/checklist-001.md#h02-b22)已勾两个提交入口及两个直接暂存创建定义，覆盖路径选择、失败传播及解锁／引用归还；新增 4 个（H02a 4、H02b 0），[权威账](../../checklists/m08-device/index.md#h02-local)累计 59 个（H02a 51、H02b 8）。E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B23 有限交付：** [通用纹理创建与兼容路径](../../checklists/m08-device/checklist-001.md#h02-b23)已勾 `CD3DDeviceLevel1::CreateTexture` 的原定义，直接兼容边不重计。计数和 E1/E2 待证见[权威账](../../checklists/m08-device/index.md#h02-local)；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B24 有限交付：** [系统内存像素引用创建](../../checklists/m08-device/checklist-001.md#h02-b24)合记引用纹理、相邻的引用表面分支及候选包装；仅新增 1 个 H02a 定义，[权威账](../../checklists/m08-device/index.md#h02-local)累计 61 个（H02a 53、H02b 8）。E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B25 有限交付：** [渲染目标表面创建与资源登记](../../checklists/m08-device/checklist-001.md#h02-b25)同批勾证 `CreateRenderTarget`／`CreateRenderTargetUntracked`，覆盖创建、追踪或移交及清理；新增 2 个（H02a 2、H02b 0），[权威账](../../checklists/m08-device/index.md#h02-local)累计 63 个（H02a 55、H02b 8）。E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B26 有限交付：** [渲染目标读回提交](../../checklists/m08-device/checklist-001.md#h02-b26)已勾 `GetRenderTargetData` 的 H02a 定义，直接读回助手仅作跨组边证。计数与 E1/E2 见[权威账](../../checklists/m08-device/index.md#h02-local)；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B27 有限交付：** [附加交换链创建](../../checklists/m08-device/checklist-001.md#h02-b27)已勾 `CreateAdditionalSwapChain` 原定义，新增 1 个（H02a 1、H02b 0）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 65 个（H02a 57、H02b 8）。E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B28 有限交付：** [取得已有交换链](../../checklists/m08-device/checklist-001.md#h02-b28)已勾 `GetSwapChain` 原定义，新增 1 个（H02a 1、H02b 0）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 66 个（H02a 58、H02b 8）。E1/E2 待证，正式门不勾，四格 NotRun，Stage3=GlobalLocked。

**本次唯一领取已有限交付：** [M08-S2-H02 / B29 逐签名记录](../../checklists/m08-device/checklist-001.md#h02-b29) · [试点一与执行记录](../../checklists/m08-device/index.md#h02-present-pilot) · [主账结转](../../checklists/m08-device/index.md#h02-local)。E1/E2 待证，正式门未勾，四格 NotRun，Stage3=GlobalLocked。

**试点二／包二已有限交付：** [M08 同一主账](../../checklists/m08-device/index.md#m08-shared-context-pilot)一次结转 H15 3＋H16 2；[共用呈现／DC 合同与待证](../../checklists/m08-device/checklist-001.md#h15-h16-dc-contract)已落盘。H42 两个既有定义、H02 B29 均不重计。正式门不动，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B30 已有限交付：** [呈现节拍与栅线](../../checklists/m08-device/checklist-001.md#h02-b30) 三个既有落盘签名经回读确认；[权威账](../../checklists/m08-device/index.md#h02-local)结转至 73（H02a 63、H02b 10）。未重审 B29，E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

**M08 H02 / B31 已有限交付：** [原组 GPU marker 插入与同次失败清理](../../checklists/m08-device/checklist-001.md#h02-b31)的 M001–M007 均已回读，新增静态 Reviewed 7 项（H02a 2、H02b 5）；[权威账](../../checklists/m08-device/index.md#h02-local)已写并回读，累计 80 项（H02a 65、H02b 15）。E1/E2 仍待证；H02 保持 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

**前次唯一领取已有限交付：** [M08 H02 / B32 呈现排队计量：GPU marker 消费与正常回收](../../checklists/m08-device/checklist-001.md#h02-b32)。止于返回、计数出参、消费状态和 active/free 归属；B31 仅复用，H22 仅作边证。新增静态 Reviewed 7 项（H02a 4、H02b 3），[权威账](../../checklists/m08-device/index.md#h02-local)累计 87 项（H02a 69、H02b 18）。E1/E2 待证，方法分母仍 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

**前次唯一领取已有限交付：** [M08 H02 / B33 普通帧推进与同次资源生命周期](../../checklists/m08-device/checklist-001.md#h02-b33)。仅 `AdvanceFrame` 新增静态 Reviewed 1 项（H02a 1、H02b 0），直接边不计，B31／B32 只回链；[权威账](../../checklists/m08-device/index.md#h02-local)累计 88 项（H02a 70、H02b 18）。E1/E2 待证；H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

**前次唯一领取已有限交付：** [M08 H02 / B34 设备不可用状态转换与同次资源寿命](../../checklists/m08-device/checklist-001.md#h02-b34)。可证表已回读，仅 `MarkUnusable`、`CheckDeviceState` 新增静态 Reviewed 2 项（H02a 2、H02b 0）；状态与错误直接边、通知／资源管理边及托管候选不计。[权威账](../../checklists/m08-device/index.md#h02-local)累计 90 项（H02a 72、H02b 18）。E1/E2 待证，H02 保持 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

**前次唯一领取已有限交付：** [M08 H02 / B35 普通图形入口保护、线程归属与配对退出](../../checklists/m08-device/checklist-001.md#h02-b35)。实证表先落盘并回读，四个登记入口与同职责锁有效性助手一次结转，新增静态 Reviewed 5 项（H02a 4、H02b 1）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 95 项（H02a 76、H02b 19），既有 90 项不重审。只核兼容性，直接边、配对声明与候选不计。E1/E2 待证；H02 保持 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

**前次唯一领取已有限交付：** [M08 H02 / B36 顶点／索引缓冲创建、所有权交接与失败清理](../../checklists/m08-device/checklist-001.md#h02-b36)。实证表落盘回读后一次结转，新增静态 Reviewed 2 项（H02a 2、H02b 0）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 97 项（H02a 78、H02b 19）。只核普通图形兼容性，声明、共享边、既有定义、H26 边和托管候选不计。E1/E2 待证；H02 保持 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。仅审计文档，无再委派、终端、脚本、运行／沙盒、构建、测试或发布。

**前次唯一领取已有限交付：** [M08 H02 / B37 状态块创建、同次交接与资源管理器借用](../../checklists/m08-device/checklist-001.md#h02-b37)。粗筛后合入同一管理器的未记薄入口 `GetResourceManager`；实证表落盘回读后一次结转，新增静态 Reviewed 2 项（H02a 1、H02b 1），[权威账](../../checklists/m08-device/index.md#h02-local)累计 99 项（H02a 79、H02b 20）。配对声明、共享边、外组登记与托管候选不计；E1/E2 待证，H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，无再委派、终端、脚本、运行／沙盒、构建、测试或发布。

**前次唯一领取已有限交付：** [M08 H02 / B38 深度缓冲创建与同次表面交接](../../checklists/m08-device/checklist-001.md#h02-b38)。实证表落盘回读后仅新增 `CreateDepthBuffer` 1 项（H02a 1、H02b 0）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 100 项（H02a 80、H02b 20）。相邻创建已归账或非同合同；仅静态正常图形兼容。E1/E2 待证，H02 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，无再委派、终端、脚本、运行／沙盒、构建、测试或发布。

**前次唯一领取已有限交付：** [M08 H02 / B39 纹理矩形与同次扇形提交](../../checklists/m08-device/checklist-001.md#h02-b39)。实证表落盘回读后一次结转静态 Reviewed 4 项（H02a 2、H02b 2）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 104 项（H02a 82、H02b 22）。仅核正常图形、同次状态／借用及返回；既有定义不重审，直接边、声明和候选不重计。E1/E2 待证，H02 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，无再委派、终端、脚本、运行／沙盒、构建、测试或发布。

**前次唯一领取已有限交付：** [M08 H02 / B40 资源使用、借用与释放](../../checklists/m08-device/checklist-001.md#h02-b40)。实证表落盘回读后一次结转静态 Reviewed 11 项（H02a 2、H02b 9）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 115 项（H02a 84、H02b 31）。使用期、共享借用、目标解除和队列交接分别取证，既有 104 项不重计。E1/E2 待证，H02 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，无再委派、终端、脚本、运行／沙盒、构建、测试、发布或漏洞利用。

**本次唯一领取已有限交付：** [M08 H02 / B41 媒体设备与帧交接](../../checklists/m08-device/checklist-001.md#h02-b41)。实证表落盘回读后一次结转静态 Reviewed 2 项（H02a 2、H02b 0）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 117 项（H02a 86、H02b 31）。只核帧出参与配对责任、底层设备指针与引用交接；既有状态／资源证据、声明、跨组直接边及候选不重计。E1/E2 待证，H02 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，无再委派、终端、脚本、运行／沙盒、构建、测试、发布或漏洞利用。

**后续已有限交付：** [M08 H02 / B42 9Ex 字形矩形提交](../../checklists/m08-device/checklist-001.md#h02-b42)，新增静态 Reviewed 2 项（H02a 1、H02b 1），结转至 119 项（H02a 87、H02b 32）；[B43 线性调色板建立与选中](../../checklists/m08-device/checklist-001.md#h02-b43)，新增 1 项（H02a 1、H02b 0）。[权威账](../../checklists/m08-device/index.md#h02-local)基线为 B43 **120 项**（H02a 88、H02b 32），E1/E2 待证；H02 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete，正式门不变，四格 NotRun，Stage3=GlobalLocked。

**本轮唯一领取已有限交付：** [M08 H02 / B44 设备标识、分级与类型快照读口](../../checklists/m08-device/checklist-001.md#h02-b44)。共享初始化证据及四条只读签名落盘并回读后一次结转，净增静态 Reviewed 4 项（H02a 0、H02b 4）；[权威账](../../checklists/m08-device/index.md#h02-local)累计 **124 项**（H02a 88、H02b 36）。E1/E2 仍待证，H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，无再委派、终端、脚本、运行／沙盒、构建、测试、发布或漏洞利用。

**本轮唯一领取已有限交付：** [M08 硬件关停交接主账](../../checklists/m08-device/index.md#m08-shutdown-handoff-next)。[H47a `HwShutdown`](../../checklists/m08-device/checklist-002.md#h47-shutdown-handoff) → [H03a `CD3DDeviceManager::Delete`](../../checklists/m08-device/checklist-001.md#h03-shutdown-handoff)，保留两物理归属、共享一套释放判据；原组先落盘回读，随后统一结转，H02 不重计。E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

**本轮唯一领取已有限交付：** [M08 H03 管理器调用者租期与末次归还](../../checklists/m08-device/checklist-001.md#h03-manager-caller-lifetime)。原组证据先落盘并回读，实勾 `Get`／`Release` 和 `IncCallers`／`DecCallers`，随后一次结转至[模块权威账](../../checklists/m08-device/index.md#h03-manager-caller-lifetime-next)。`Delete` 只回链。E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

**本轮唯一领取已有限交付：** [M08 H03 管理器创建与管理锁生命周期](../../checklists/m08-device/checklist-001.md#h03-manager-initialization)。`Create`／`Init` 和同合同构析四个定义先在原组落盘回读，再一次结转至[模块权威账](../../checklists/m08-device/index.md#h03-manager-initialization-next)。H03 净增 4、累计 9；既审签名与调用边不重计。E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

**既有交付（不重计）：** [M08 H03 管理器 D3D 引用加载](../../checklists/m08-device/index.md#h03-d3d-reference-loading-next)，`InitializeD3DReferences` 已结转，H03 基线 10。

**本轮唯一领取已有限交付：** [M08 H03 显示变化通知与当前／待切换显示集引用交接](../../checklists/m08-device/checklist-001.md#h03-display-change-handoff)。`NotifyDisplayChange`、`HandleDisplayChange` 两条原组勾证先落盘并回读，再在[模块权威账](../../checklists/m08-device/index.md#h03-display-change-handoff-next)一次结转并回读，静态 Reviewed 净增 2，H03 累计 12（H03a 12、H03b 0）。既审签名、声明及直接边不重计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h03-device-pool-adapter-listeners-next"></a>
**本轮唯一领取已有限交付：** [M08 H03 设备池失效／适配器监听](../../checklists/m08-device/checklist-001.md#h03-device-pool-adapter-listeners)。五条原组勾证落盘并回读后，在[模块权威账](../../checklists/m08-device/index.md#h03-device-pool-adapter-listeners-next)一次结转并回读：静态 Reviewed 净增 5，H03 累计 17（H03a 17、H03b 0）。恢复通知、接收侧、配对声明和既审直接边不重计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h03-available-device-match-next"></a>
**本轮唯一领取已有限交付：** [M08 H03 可用设备匹配、复用与引用归还](../../checklists/m08-device/checklist-001.md#h03-available-device-match)。回读既有 `FindDeviceMatch`、`GetAvailableDevice` 勾证后，在[模块权威账](../../checklists/m08-device/index.md#h03-available-device-match-next)一次结转并回读：静态 Reviewed 净增 2，H03 累计 19（H03a 19、H03b 0）。声明、直接边和既审定义不重计；不重审。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h03-device-acquisition-next"></a>
**本轮唯一领取已有限交付：** [M08 H03 设备取得与呈现参数交接](../../checklists/m08-device/checklist-001.md#h03-device-acquisition)。原组可证表落盘回读后在[模块权威账](../../checklists/m08-device/index.md#h03-device-acquisition-next)一次结转；覆盖输入、复用／转创建、失败覆盖和引用交接。既有 19 项不重计，创建本体、声明、直接边和候选不计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，未运行或分析漏洞利用。

<a id="h03-new-device-creation-next"></a>
**既有勾证已同步：** [M08 H03 新建设备、兼容重试、池登记与创建引用交付](../../checklists/m08-device/checklist-001.md#h03-new-device-creation)。先回读既有 `CreateNewDevice` 勾证，在[模块权威账](../../checklists/m08-device/index.md#h03-new-device-creation-next)一次结转并回读：静态 Reviewed 净增 1，H03 从 23 到 24（H03a 24、H03b 0）；未重审。

<a id="h03-software-device-handoff-next"></a>
**既有批已对账：** [M08 H03 普通软件设备取得与单例引用交接](../../checklists/m08-device/checklist-001.md#h03-software-device-handoff)。回读 `GetSWDevice` 原组和[模块权威账](../../checklists/m08-device/index.md#h03-software-device-handoff-next)，确认已一次结转：静态 Reviewed 净增 1，H03 从 24 到 25（H03a 25、H03b 0）；本次对账不重审、不再计。配对声明和既审直接边不重计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。仅改审计文档，无再委派、运行或漏洞利用。

<a id="h03-windowed-hw-device-existence-next"></a>
**既有批已交付：** [M08 H03 窗口化硬件设备可用性判断](../../checklists/m08-device/checklist-001.md#h03-windowed-hw-device-existence)。原组及[模块权威账](../../checklists/m08-device/index.md#h03-windowed-hw-device-existence-next)均已回读：只计 `DoesWindowedHwDeviceExist`，静态 Reviewed 净增 1，H03 从 25 到 26（H03a 26、H03b 0）。空出参匹配与实际调用方判断／归还只作边证，不重计取得或创建。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h03-format-helpers-next"></a>
**本轮唯一交付：** [M08 H03 两个格式自由函数](../../checklists/m08-device/checklist-001.md#h03-format-helpers)。原组勾证已落盘回读，[模块权威账](../../checklists/m08-device/index.md#h03-format-helpers-next)一次结转并回读：静态 Reviewed 净增 2，H03 从 26 到 28（H03a 28、H03b 0）。只计 `ChooseTargetFormat`、`CheckDisplayFormat`；既审定义、声明和直接边不重计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。只改审计文档，未扩大审查；[H02 完整剩余盘点](#h02-complete-remainder-next)仅登记。

历史批次回链： [Q36/B01–B03](../../checklists/m04-geometry/methods-q36.md#q36-vertex-ref)已交付（21 条／2 类）； [Q35 组末](../../checklists/m04-geometry/methods-q35.md#q35-closeout)已静态交付（201 条／17 类）； [Q35/B66–B74](../../checklists/m04-geometry/methods-q35.md#q35-dasher-output)已交付（16 条／1 类）； [Q35/B62–B65](../../checklists/m04-geometry/methods-q35.md#q35-dash-sequence)已交付（12 条／1 类）； [Q35/B56–B61](../../checklists/m04-geometry/methods-q35.md#q35-dash-buffer)已交付（17 条／2 类）； [Q35/B48–B55](../../checklists/m04-geometry/methods-q35.md#q35-simple-joins)已交付（8 条，CSimplePen 本地完成）； [Q35/B41–B47](../../checklists/m04-geometry/methods-q35.md#q35-simple-stroke)已交付（14 条，普通笔部分）； [Q35/B32–B40](../../checklists/m04-geometry/methods-q35.md#q35-pen-state)已交付（16 条／2 类）； [Q35/B26–B31](../../checklists/m04-geometry/methods-q35.md#q35-hit-sink)已交付（18 条／1 类）； [Q35/B22–B25](../../checklists/m04-geometry/methods-q35.md#q35-bounds-sink)已交付（17 条／1 类）； [Q35/B11–B21](../../checklists/m04-geometry/methods-q35.md#q35-rail-output)已交付（新增 27 条／2 类）； [Q35/B10](../../checklists/m04-geometry/methods-q35.md#q35-widener-aux)已交付（新增 3 条，CWidener 文本完成）； [Q35/B06–B09](../../checklists/m04-geometry/methods-q35.md#q35-widener-traversal)已交付（新增 4 条）； [Q35/B01–B05](../../checklists/m04-geometry/methods-q35.md#q35-sink-interface)已交付（11 条，sink 本地完成、widener 部分）； [Q34 组末](../../checklists/m04-geometry/methods-q34.md#q34-closeout)已交付（15 条／1 类）； [Q33 支持组末](../../checklists/m04-geometry/support-q33.md#q33-closeout)已交付（22 源项、零本地定义，实际配置待证）； [Q32 组末](../../checklists/m04-geometry/methods-q32.md#q32-closeout)已交付（11 条／1 类）； [Q31 组末](../../checklists/m04-geometry/methods-q31.md#q31-closeout)已交付（2 条／1 抽象类）； [Q30 支持组末](../../checklists/m04-geometry/support-q30.md#q30-closeout)已交付（六声明、零本地体）； [Q29 组末](../../checklists/m04-geometry/methods-q29.md#q29-closeout)已交付（33 条／1 类）； [Q29/B14–B19](../../checklists/m04-geometry/methods-q29.md#q29-operations)已交付（新增 6 条）； [Q29/B10–B13](../../checklists/m04-geometry/methods-q29.md#q29-hit)已交付（新增 4 条）； [Q29/B08–B09](../../checklists/m04-geometry/methods-q29.md#q29-widen-dispatch)已交付（新增 2 条）； [Q29/B06–B07](../../checklists/m04-geometry/methods-q29.md#q29-tolerance)已交付（新增 6 条）； [Q29/B01–B05](../../checklists/m04-geometry/methods-q29.md#q29-entry)已交付（11 条，类部分）； [Q28 组末](../../checklists/m04-geometry/methods-q28.md#q28-closeout)已静态交付（71 条／2 类）； [Q28/B02](../../checklists/m04-geometry/methods-q28.md#q28-construction)已交付（新增 19 条，CShape 本地文本完成）； [Q28/B01](../../checklists/m04-geometry/methods-q28.md#q28-shape-lifetime)已交付（30 条，类部分）； [Q27 支持范围](../../checklists/m04-geometry/support-q27.md#q27-closeout)已交付（正文/图示待证，不增计数）； [Q26 组末](../../checklists/m04-geometry/methods-q26.md#q26-closeout)已交付（F042/F044 共 258 条／18 类）； [Q26/B17](../../checklists/m04-geometry/methods-q26.md#q26-intersection-records)已回读并交付（17 条／2 类）； [Q26/B16](../../checklists/m04-geometry/methods-q26.md#q26-pools-heaps)已交付（新增 35 条／9 类）； [Q26/B15](../../checklists/m04-geometry/methods-q26.md#q26-vertex-predicates)已交付（新增 9 条，CVertex 文本完成）； [Q26/B14](../../checklists/m04-geometry/methods-q26.md#q26-vertex-model)已交付（新增 30 条，CVertex 部分）； [Q26/B13](../../checklists/m04-geometry/methods-q26.md#q26-chain-access)已交付（新增 43 条，CChain 本地静态完成）； [Q26/B12](../../checklists/m04-geometry/methods-q26.md#q26-chain-classify)已交付（新增 23 条）； [Q26/B11](../../checklists/m04-geometry/methods-q26.md#q26-neighbor-split)已交付（新增 11 条）； [Q26/B10](../../checklists/m04-geometry/methods-q26.md#q26-chain-split)已交付（新增 5 条）； [Q26/B09](../../checklists/m04-geometry/methods-q26.md#q26-chain-cursor)已交付（新增 11 条，CChain 部分）； [Q26/B08](../../checklists/m04-geometry/methods-q26.md#q26-junction-access)已交付（新增 13 条，CJunction 本地文本完成）； [Q26/B07](../../checklists/m04-geometry/methods-q26.md#q26-junction)已交付（新增 6 条，CJunction 部分）； [Q26/B06](../../checklists/m04-geometry/methods-q26.md#q26-active-list)已交付（新增 10 条，CActiveList 文本静态完成）； [Q26/B05](../../checklists/m04-geometry/methods-q26.md#q26-chain-state)已交付（新增 11 条，CChainList 文本静态完成）； [Q26/B04](../../checklists/m04-geometry/methods-q26.md#q26-chain-build)已交付（新增 6 条）； [Q26/B03](../../checklists/m04-geometry/methods-q26.md#q26-events)已交付（新增 8 条）； [Q26/B02](../../checklists/m04-geometry/methods-q26.md#q26-input-finish)已交付（新增 5 条）； [Q26/B01](../../checklists/m04-geometry/methods-q26.md#q26-workspace)已交付（7 条，类部分）； [Q25 支持组末](../../checklists/m04-geometry/support-q25.md#q25-closeout)已交付（零本地定义，实际产物待证）； [Q24 组末](../../checklists/m04-geometry/methods-q24.md#q24-closeout)已静态交付（10 条/1 类）； [Q23 组末](../../checklists/m04-geometry/methods-q23.md#q23-closeout)已静态交付（2 条/1 抽象类）； [Q22 组末](../../checklists/m04-geometry/methods-q22.md#q22-closeout)已静态交付（38 条/4 条件类）； [Q21 组末](../../checklists/m04-geometry/methods-q21.md#q21-closeout)已静态交付（77 条/1 类）； [Q21/B05](../../checklists/m04-geometry/methods-q21.md#q21-common-side)已静态交付（10 条）； [Q21/B04](../../checklists/m04-geometry/methods-q21.md#q21-yx)已静态交付（8 条）； [Q21/B03](../../checklists/m04-geometry/methods-q21.md#q21-coordinates)已静态交付（新增 8 条）； [Q21/B02](../../checklists/m04-geometry/methods-q21.md#q21-determinants)已静态交付（新增 5 条）； [Q21/B01](../../checklists/m04-geometry/methods-q21.md#q21-input)已静态交付（15 条，类部分）； [Q20 组末](../../checklists/m04-geometry/methods-q20.md#q20-closeout)已静态交付（16 条/1 类）； [Q19 接口组末](../../checklists/m04-geometry/support-q19.md#q19-closeout)已交付（12 条声明，零本地体）； [Q18 支持组末](../../checklists/m04-geometry/support-q18.md#q18-closeout)已交付（声明配置，非产物）； [Q17 支持组末](../../checklists/m04-geometry/support-q17.md#q17-closeout)已交付（零本地定义）； [Q16 组末](../../checklists/m04-geometry/methods-q16.md#q16-closeout)已静态交付（28 条/5 类）； [Q15 组末](../../checklists/m04-geometry/methods-q15.md#q15-closeout)已静态交付（34 条/5 类）； [Q14 组末](../../checklists/m04-geometry/methods-q14.md#q14-closeout)已静态交付（12 条/1 类）； [Q13 组末](../../checklists/m04-geometry/methods-q13.md#q13-closeout)已静态交付（101 条/2 类）； [Q13/B05](../../checklists/m04-geometry/methods-q13.md#q13-import)已交付（新增 11 条，`CFigureData` 静态完成）； [Q13/B04](../../checklists/m04-geometry/methods-q13.md#q13-geometry-access) 已交付（新增 14 条，类部分）； [Q13/B03](../../checklists/m04-geometry/methods-q13.md#q13-closure-traversal) 已交付（新增 20 条，类部分）； [Q13/B02](../../checklists/m04-geometry/methods-q13.md#q13-segment-storage) 已交付（新增 15 条，类部分）； [Q13/B01](../../checklists/m04-geometry/methods-q13.md#q13-figure-lifetime)已交付（15 条，类部分）； [Q12 组末](../../checklists/m04-geometry/methods-q12.md#q12-closeout)已静态交付（38 条/4 类）； [Q12/B02](../../checklists/m04-geometry/methods-q12.md#q12-signed-arithmetic)已交付（16 条/3 类）； [Q12/B01](../../checklists/m04-geometry/methods-q12.md#q12-zbase)已交付（11 条/1 类）； [Q11 组末](../../checklists/m04-geometry/methods-q11.md#q11-closeout)已静态交付（83 条/2 类），正式验收待证； [Q11/B02](../../checklists/m04-geometry/methods-q11.md#q11-plain-state)已交付（15 条，类部分）； [Q11/B01 `CPenGeometry`](../../checklists/m04-geometry/methods-q11.md#q11-pen-geometry)已静态交付（23 条/1 类）； [Q10 组末](../../checklists/m04-geometry/methods-q10.md#q10-closeout)已静态交付（138 条/8 类），正式验收待证； [Q09 组末](../../checklists/m04-geometry/methods-q09.md#q09-closeout)已静态交付（53 条/6 类），正式验收待证； [B01](../../checklists/m04-geometry/methods-q09.md#q09-modes)–[B03](../../checklists/m04-geometry/methods-q09.md#q09-junction) 已交付（累计 24 体/4 完成类及 1 部分类）； [Q08 支持范围记录](../../checklists/m04-geometry/support-q08.md#q08-closeout)已交付；正文及零方法未证，Q08-NE01 保留，正式门不动；类状态、方法计数及待证见 [M04 权威汇总](../../checklists/m04-geometry/class-progress.md)。M03 [R21 定向差项与正式阻碍](../../checklists/coverage-003-m03.md#m03-stage2-r21-next)已登记，局部账不重复领取；Q68 GetResource 归属待证，跨组生成成员仍归 Q51。跨模块串行不表示 M03 正式验收。

[十三模块排程粗和](../../inventory/module-class-scale.md#global-class-estimate)已登记；M03 历史方法计数见 [M03 权威汇总](../../checklists/m03-resources/index.md#m03-stage2-summary)。M02 局部待证保留；[正式验收条件](../../checklists/rules.md#模块与全局完成门)不降低、不勾门。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**交付：** [M02 正式阻碍分簇及恢复顺序](../../checklists/coverage-002-m02.md#m02-shared-evidence-order)已登记；Q51 仅修队列行级导航，未重审既有定义或作静态交付处置。

**交付：** [Q15/F027/B63 `DrawingGroup` 依赖替换合同](../m02-composition/q15-dispatch-volume-3.md#q15-b63-replacement-contract)已并入组账并同步[模块对账](../../checklists/coverage-002-m02.md#m02-q15-b63-reconciliation)；[实际验收](../../checklists/m02-composition/methods-q15.md#q15-b63-pending)仍待证，不改正式门。四格 NotRun，Stage3GlobalLocked。

**本次交付：** [Q15/F027/B03 `GuidelineSet` 变长更新合同](../m02-composition/q15-b01-transport.md#q15-b03-update-contract)已并入紧凑组账并回读，[B03 验收待证](../../checklists/m02-composition/methods-q15.md#q15-b03-pending)与[模块对账](../../checklists/coverage-002-m02.md#m02-q15-b03-reconciliation)已同步。静态区分成功、解码/路由拒绝、更新体失败；仍未证明实际产物/入口和端到端消费。支持片、定义与 Reviewed 不增；正式门不变，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：** [Q45/F082/S01 第 1 行归类及证据边界](../../checklists/coverage-002-m02.md#m02-q45-s01-classification-next)已与组账回读，仅关闭第 1 行文档范围差项。实际配置、产物及候选映射仍待证；正式门不变，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：** [Q02 高价值待证处置汇总](../m02-composition/q02-flat-api.md#q02-high-value-disposition)已同步[模块对账](../../checklists/coverage-002-m02.md#m02-q02-branch-disposition-next)。不重审已登记签名；静态交付处置及正式门未勾，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：** [B25/F003:M035 瓦片画刷映射判据](../m02-composition/q02-flat-api.md#q02-b25-mapping-contract)及[组待证](../../checklists/m02-composition/methods-q02.md#q02-b25-mapping-disposition)已同步。仅静态补证，实际绑定、双架构 ABI 与数值边界仍待证。计数及正式门不变，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：** [B27/B28 字形轮廓缓冲所有权合同](../m02-composition/q02-flat-api.md#q02-glyph-buffer-contract)仅静态补证，记录释放前拷贝异常跳过 B28 的反例；实际触发、堆/引用余额、模块绑定与 ABI 待证。无定义或状态计数净增；正式门不变，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：** [B29/S01 托管直接消费者及验收判据](../m02-composition/q02-flat-api.md#q02-s01-b29-consumer)已落盘回读；[Q02 剩余验收已归纳](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)。实际并发、ETW、加载及 ABI 待证；正式门不变，四格 NotRun，Stage3GlobalLocked。

**前次交付：** [B29/S01 单一导出名静态声明链](../m02-composition/q02-flat-api.md#q02-s01-b29-export)已落盘回读。只关闭[名称与声明链文档差项](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)，实际生成、PE 绑定和 ABI 仍待证；正式门不变，四格 NotRun，Stage3GlobalLocked。

**前次交付：** [F003:M039 / B29 别名登记复核](../m02-composition/q02-flat-api.md#q02-b29)已落盘回读。别名归既有 S01 配置支持，不另计；实际编译与 ABI 仍见[模块差项](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)，正式门不变，四格 NotRun，Stage3GlobalLocked。

**前次交付：** [F003:M032/M033 条件分支静态登记](../../checklists/m02-composition/methods-q02.md#q02-player-branches)。仅关闭限定登记缺口；实际 Win32/x64 绑定仍待证，见[模块差项](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)。正式门不变，四格 NotRun，Stage3GlobalLocked。

**前次交付：[Q08 呈现时点行为验收合同（B33 / B37）](../m02-composition/q08-presentation-timing-contract.md)。** 仅文档；验收待证，不授权运行或修复。

**前次交付：[M02-S2-Q04 / M02-F006-M008](../m02-composition/M02-F006-M008.md) 销毁独占静态审查。** 本批仅新增 [M008 方法勾选](../../checklists/m02-composition/methods-q04.md#m008)，Q04 8/8 静态 Reviewed、未审 0；已登记定义、Confirmed、NotImplemented 净增均为 0。`mapping=NeedsEvidence / finding=NeedsEvidence`；[正式组门](../../checklists/m02-composition/checklist-001.md#q04)因[支持最终处置和映射验收待证](../../checklists/m02-composition/methods-q04.md#pending-evidence)保持未勾，A 子域、M02 和全局父门不动。M02 方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M020 `CMilChannel::Create`](../m02-composition/M02-F004-M020.md) 独占静态审查。** 仅新增 [M020 方法勾选](../../checklists/m02-composition/methods-q03.md#m020)；Q03 静态 Reviewed 1/43、未审 42，已登记定义、Confirmed、NotImplemented 净增 0。原失败不写输出，候选有效输出先清零；`mapping=NeedsEvidence / finding=NeedsEvidence`，[正式支持及映射验收](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)不关闭。[Q03 正式组门](../../checklists/m02-composition/checklist-001.md#q03)、A 子域、M02 与全局父门仍未勾；M02 完整方法分母 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M001 `CMilChannel::CMilChannel`](../m02-composition/M02-F004-M001.md) 独占静态审查。** 只新增 [M001 签名勾选](../../checklists/m02-composition/methods-q03.md#m001)，核清零分配、连接持有、槽 ID、队列头和创建者首引用，仅对照必要 C1/C2 构造边。Q03 静态 Reviewed 2/43、未审 41；已登记定义、Confirmed、NotImplemented 净增 0；`mapping=NeedsEvidence / finding=NeedsEvidence`，[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门不关闭。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M002 `CMilChannel::Initialize`](../m02-composition/M02-F004-M002.md) 独占静态审查。** 只新增 [M002 签名勾选](../../checklists/m02-composition/methods-q03.md#m002)；核队列临界区、消息事件与工厂/候选失败清理边。Q03 静态 Reviewed 3/43、未审 40；已登记定义、Confirmed、NotImplemented 净增 0。`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门不关闭。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M003 `CMilChannel::~CMilChannel`](../m02-composition/M02-F004-M003.md) 独占静态审查。** 只新增 [M003 签名勾选](../../checklists/m02-composition/methods-q03.md#m003)；核连接引用、两类事件、队列锁、记录器与闭合批的释放责任。Q03 静态 Reviewed 4/43、未审 39；已登记定义、Confirmed、NotImplemented 净增 0。`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门不关闭。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M021 `CMilChannel::Destroy`](../m02-composition/M02-F004-M021.md) 独占静态审查。** 仅新增 [M021 签名勾选](../../checklists/m02-composition/methods-q03.md#m021)，核 flush/提交、端点关闭、最后引用和候选直接/worker 失败责任。Q03 静态 Reviewed 5/43、未审 38；定义、Confirmed、NotImplemented 净增 0。`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门不关闭。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F005-M001–M002 分配宏两签名](../m02-composition/M02-F005-M001-M002.md)。** 仅新增[两项签名勾选](../../checklists/m02-composition/methods-q03-f005.md#allocation-next)。Q03 静态 Reviewed 7/43、未审 36，F005 2/18；定义、Confirmed、NotImplemented 净增 0。`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门不关闭。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F005-M005 placement operator new](../m02-composition/M02-F005-M005.md)。** 仅新增 [M005 签名勾选](../../checklists/m02-composition/methods-q03-f005.md#placement-next)，核调用方存储的清零与原址返回、普通分配反证及条件性失败配对边。Q03 静态 Reviewed 8/43、未审 35，F005 3/18；定义、Confirmed、NotImplemented 净增 0。`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门不关闭。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F005-M003–M004 标量与数组释放](../m02-composition/M02-F005-M003-M004.md)。** 仅新增[两个签名勾选](../../checklists/m02-composition/methods-q03-f005.md#delete-next)：同一进程堆释放，标量最终引用边由源码支持，数组实际调用未证。Q03 静态 Reviewed 10/43、未审 33，F005 5/18、未审 13；定义、Confirmed、NotImplemented 净增 0。`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门不关闭。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F005-M006 placement operator delete](../m02-composition/M02-F005-M006.md)。** 报告已全文回读，仅新增 [M006 签名勾选](../../checklists/m02-composition/methods-q03-f005.md#placement-delete-next)。本体只将第一个指针交给进程堆释放；实际 placement 调用、存储堆来源、构造失败重载选择和候选回收仍 `mapping=NeedsEvidence / finding=NeedsEvidence`。Q03 静态 Reviewed 11/43、未审 32，F005 6/18、未审 12；定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均保持未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F005-M007 AddRef](../m02-composition/M02-F005-M007.md)。** 短账已全文回读，仅新增 [M007 签名勾选](../../checklists/m02-composition/methods-q03-f005.md#addref-next)。原版对有效通道引用计数原子加一并返回新值；两处已核调用均不读返回。候选已证身份表和 worker 的托管持有，未证等价的计数合同，`mapping=NeedsEvidence / finding=NeedsEvidence`。Q03 静态 Reviewed 12/43、未审 31，F005 7/18、未审 11；定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均保持未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F005-M008 Release](../m02-composition/M02-F005-M008.md)。** 仅新增 [M008 签名勾选](../../checklists/m02-composition/methods-q03-f005.md#release-next)。原版原子递减，归零同步销毁，仍返回递减后计数；显式销毁导出返回的 HRESULT 与计数不同。候选直接/worker 清理是功能近邻，`mapping=NeedsEvidence / finding=NeedsEvidence`。Q03 静态 Reviewed 13/43、未审 30，F005 8/18、未审 10；定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均保持未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F005:M009–M010、M015–M016](../m02-composition/M02-F005-M009-M010-M015-M016.md)。** 四签名独立证据已落盘并全文回读，[仅新增四框](../../checklists/m02-composition/methods-q03-f005.md#channel-accessors-next)；M011–M014 未领取、未审，未扩审 Q04/Q06。Q03 静态 Reviewed **17/43**、未审 **26**；F005 **12/18**、未审 **6**。定义、Confirmed、NotImplemented 净增 0；`mapping=NeedsEvidence / finding=NeedsEvidence`。[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均保持未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F005:M017–M018](../m02-composition/M02-F005-M017-M018.md)。** 报告已落盘并全文回读，仅新增 [M017、M018 两框](../../checklists/m02-composition/methods-q03-f005.md#channel-handle-conversion-next)；M011–M014 未审，未扩审其他组。Q03 静态 Reviewed **19/43**、未审 **24**；F005 **14/18**、未审 **4**。定义、Confirmed、NotImplemented 净增 0；`mapping=NeedsEvidence / finding=NeedsEvidence`。[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均保持未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M004 `CreateOrAddRefOnChannel`](../m02-composition/M02-F004-M004.md)。** 独占静态审查，单勾 [M004 完整签名](../../checklists/m02-composition/methods-q03.md#m004)。原版、候选均只在录包成功并建立生产侧记录后写出新句柄，已有引用不重写；资源号复用/延迟回收、边界与失败状态仍待证。Q03 静态 Reviewed **20/43**、未审 **23**；F004 **6/25**、未审 **19**，F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M005 `DuplicateHandle`](../m02-composition/M02-F004-M005.md)。** 独立报告已全文回读，仅勾 [M005 完整签名](../../checklists/m02-composition/methods-q03.md#m005)。已核两端身份、线程、生产/消费引用和失败回滚边；`HostVisual` 跨 Dispatcher 路径与候选两端创建线程筛选的实际绑定和影响待证。Q03 静态 Reviewed **21/43**、未审 **22**；F004 **7/25**、未审 **18**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M006 `ReleaseOnChannel`](../m02-composition/M02-F004-M006.md)。** 独立报告已全文回读，仅勾 [M006 完整签名](../../checklists/m02-composition/methods-q03.md#m006)。已核引用递减、最后引用录包失败保留槽、开放命令时的失败输出差异及候选消费边；删除输出不代表实际销毁。Q03 静态 Reviewed **22/43**、未审 **21**；F004 **8/25**、未审 **17**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`mapping=NeedsEvidence / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M007 `GetRefCount`](../m02-composition/M02-F004-M007.md)。** 仅勾 [M007 完整签名](../../checklists/m02-composition/methods-q03.md#m007)。已核生产侧计数、空输出、创建线程校验及最后释放后槽回收前的查询差异。Q03 静态 Reviewed **23/43**、未审 **20**；F004 **9/25**、未审 **16**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M008 `SendCommand`](../m02-composition/M02-F004-M008.md)。** 仅勾 [M008 完整签名](../../checklists/m02-composition/methods-q03.md#m008)。已核普通/独立批录制、开放命令约束和失败后未恢复原批的路径。Q03 静态 Reviewed **24/43**、未审 **19**；F004 **10/25**、未审 **15**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M009 `BeginCommand`](../m02-composition/M02-F004-M009.md)。** 仅勾 [M009 完整签名](../../checklists/m02-composition/methods-q03.md#m009)。已核长度校验与容量预留、原版首段写入失败后仍置开放标志的条件路径、候选复制后才发布开放命令。Q03 静态 Reviewed **25/43**、未审 **18**；F004 **11/25**、未审 **14**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M010 `AppendCommandData`](../m02-composition/M02-F004-M010.md)。** 仅勾 [M010 完整签名](../../checklists/m02-composition/methods-q03.md#m010)。已核零长、实际剩余容量、失败后记录状态与候选线程及超长校验顺序。Q03 静态 Reviewed **26/43**、未审 **17**；F004 **12/25**、未审 **13**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M011 `EndCommand`](../m02-composition/M02-F004-M011.md)。** 短账已全文回读；仅勾 [M011 完整签名](../../checklists/m02-composition/methods-q03.md#m011)。原版不传播 `EndItem` HRESULT，候选复制或扩容 OOM 时返回 `E_OUTOFMEMORY` 并保留开放命令；实际可达性与后续消费待证。Q03 静态 Reviewed **27/43**、未审 **16**；F004 **13/25**、未审 **12**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M014 `EnsureSize`](../m02-composition/M02-F004-M014.md)。** 报告已全文回读；仅勾 [M014 完整签名](../../checklists/m02-composition/methods-q03.md#m014)。原版实际分配 writer 块并传播失败；候选 `Reserve` 只记账，随后 Begin 才分配数组，失败状态与重试待证。Q03 静态 Reviewed **28/43**、未审 **15**；F004 **14/25**、未审 **11**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M015 `EnsureRecorder`](../m02-composition/M02-F004-M015.md)。** 报告已全文回读；仅勾 [M015 完整签名](../../checklists/m02-composition/methods-q03.md#m015)。原版惰性分配批对象与实际 writer 块，成功才发布；候选预置空列表与容量记账，分配失败时点、重试及消费差异待证。Q03 静态 Reviewed **29/43**、未审 **14**；F004 **15/25**、未审 **10**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F004:M016–M018 `BeginItem` / `AddItemData` / `EndItem`](../m02-composition/M02-F004-M016-M018.md)。** 短账已全文回读；仅勾 [三个完整签名](../../checklists/m02-composition/methods-q03.md#m016-m018)。三个包装传播 writer HRESULT，但 `EndCommand` 不消费 `EndItem` 的返回值；边界失败后的状态、实际绑定及消费者影响待证。Q03 静态 Reviewed **32/43**、未审 **11**；F004 **18/25**、未审 **7**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M012 `CloseBatch`](../m02-composition/M02-F004-M012.md)。** 报告已全文回读；仅勾 [M012 完整签名](../../checklists/m02-composition/methods-q03.md#m012)。原版入队失败保留当前批但已清通道空闲索引；重试覆盖旧索引的可达性和消费者影响待证。Q03 静态 Reviewed **33/43**、未审 **10**；F004 **19/25**、未审 **6**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M013 `Commit`](../m02-composition/M02-F004-M013.md)。** 报告已全文回读；仅勾 [M013 完整签名](../../checklists/m02-composition/methods-q03.md#m013)。原版先回收句柄再移交批，服务端查找失败时批已释放但调用端未清槽；可达性和后续清理责任待证。候选直返分区状态或排队即返，实际消费和错误传播待证。Q03 静态 Reviewed **34/43**、未审 **9**；F004 **20/25**、未审 **5**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / M02-F004-M022 `SyncFlush`](../m02-composition/M02-F004-M022.md)。** 独立报告已落盘并全文回读；仅勾 [M022 完整签名](../../checklists/m02-composition/methods-q03.md#m022)。原版借用通道表事件无限等待，提交失败优先，唤醒后仍检查分区失败；候选直接提交或移交闭批后等待工作项。实际绑定、失败唤醒时点、通道/事件寿命及失败后批归属仍待证。Q03 静态 Reviewed **35/43**、未审 **8**；F004 **21/25**、未审 **4**；F005 **14/18**、未审 **4** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F005:M011–M012 `GetFreeIndex` / `SetFreeIndex`](../m02-composition/M02-F005-M011-M012.md)。** 短账已全文回读；仅勾 [两条完整签名](../../checklists/m02-composition/methods-q03-f005.md#free-index-next)。原版闭批转移链头、提交前回收主表槽；候选录入删除包后移除客户端字典项，新分配编号单调递增。槽复用的可观察性、失败重试与实际删除消费时点待证。Q03 静态 Reviewed **37/43**、未审 **6**；F004 **21/25**、未审 **4** 不变；F005 **16/18**、未审 **2**。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F004:M019 `SetNotificationWindow`](../m02-composition/M02-F004-M019.md)。** 报告已全文回读；仅勾 [M019 完整签名](../../checklists/m02-composition/methods-q03.md#m019)。原版与候选均在队列锁内更新 HWND/消息号，不补发积压；候选另筛创建线程，且先入队再投递，实际绑定与消费者可见性待证。Q03 静态 Reviewed **38/43**、未审 **5**；F004 **22/25**、未审 **3**；F005 **16/18**、未审 **2** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F004:M023 `PostMessageToChannel`](../m02-composition/M02-F004-M023.md)。** 独立报告已落盘并全文回读；仅勾 [M023 完整签名](../../checklists/m02-composition/methods-q03.md#m023)。原版按值复制、先异步通知再尾插；候选保存数组引用、先入队再通知。实际绑定、失败传播、销毁交错及消费者可见性待证。Q03 静态 Reviewed **39/43**、未审 **4**；F004 **23/25**、未审 **2**；F005 **16/18**、未审 **2** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F004:M024 `PeekNextMessage`](../m02-composition/M02-F004-M024.md)。** 独立报告已落盘并全文回读；仅勾 [M024 完整签名](../../checklists/m02-composition/methods-q03.md#m024)。原版在队列锁内摘除最老消息，按原生结构大小截断；候选按 64 字节截断，零长空指针与创建线程筛选不同，实际绑定和消费可见性待证。Q03 静态 Reviewed **40/43**、未审 **3**；F004 **24/25**、未审 **1**；F005 **16/18**、未审 **2** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q03 / F004:M025 `WaitForNextMessage`](../m02-composition/M02-F004-M025.md)。** 独立报告已落盘并全文回读；仅勾 [M025 完整签名](../../checklists/m02-composition/methods-q03.md#m025)。原版闭批提交后再等待，队列非空即返回；候选保护等待中的事件寿命且在非 `WAIT_FAILED` 的 Win32 等待结果后复查销毁和分区失败。实际绑定、输出顺序及失败唤醒仍待证。Q03 静态 Reviewed **41/43**、未审 **2**；F004 **25/25**、未审 **0**；F005 **16/18**、未审 **2** 不变。定义、Confirmed、NotImplemented 净增 0；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[验收待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)及 Q03、A、M02、全局正式父门均未勾；M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**当前交付：[M02-S2-Q03 / F005:M013–M014 `Zombie` / `Disconnect`](../m02-composition/M02-F005-M013-M014.md)。** 报告已落盘并全文回读；仅勾[两条签名](../../checklists/m02-composition/methods-q03-f005.md#zombie-disconnect-next)。原版 zombie 按通道覆盖 HRESULT，回传通知不进普通队列；候选失败按分区持有、flush 和消息等待的返回码与唤醒走不同路径。原通道 Disconnect 只写位域，未定位调用或读取；连接导出不是该方法的映射。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；定义、Confirmed、NotImplemented 净增 0。Q03 **43/43** 静态 Reviewed、未审 **0**（F004 **25/25**、F005 **18/18**），[组方法账完结](../../checklists/m02-composition/checklist-001.md#q03)不等于组验收；[支持及映射待证](../../checklists/m02-composition/methods-q03-f005.md#pending-evidence)未闭，Q03、A、M02、全局正式父门不勾。M02 完整方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / M02-F010-M003](../m02-composition/M02-F010-M003.md)。** 独立报告已落盘并全文回读；仅勾 [M003 完整签名](../../checklists/m02-composition/methods-q06.md#m003)。原版先完成对象与可选首块初始化，成功才写出并交付所有权，失败不改输出槽。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 静态 Reviewed **1/16**、未审 **15**（F010 **1/5**、F011 **0/11**），定义、Confirmed、NotImplemented 净增 0。[支持/映射验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)，[Q06 正式组门](../../checklists/m02-composition/checklist-001.md#q06)、A、M02 和全局门未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。不扩至 Q42，不重开 Q03/Q04。

**前次交付：[M02-S2-Q06 / M02-F010-M001](../m02-composition/M02-F010-M001.md)。** 报告已落盘并全文回读；本批仅勾[构造完整签名](../../checklists/m02-composition/methods-q06.md#m001)。原版对象存储由分配边清零，基类初始化空 writer，派生构造只设 `PartitionCommandBatch`；候选绑定、实际配置及消费者可见性待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 静态 Reviewed **2/16**、未审 **14**（F010 **2/5**、F011 **0/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局门保持未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。不扩至 Q42，不重开 Q03/Q04。

**前次交付：[M02-S2-Q06 / M02-F010-M004](../m02-composition/M02-F010-M004.md)。** 短报告已落盘并全文回读；仅新增勾选 [M004 完整签名](../../checklists/m02-composition/methods-q06.md#m004)。原版以 0 和原输出地址转发，不预分配数据块，返回原 HRESULT，成功才写出；控制批调用边已核，候选绑定、实际配置、失败可见性和补偿责任仍待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **3/16**、未审 **13**（F010 **3/5**、F011 **0/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局门保持未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F011:M001–M002](../m02-composition/M02-F011-M001-M002.md)。** 短账已落盘并全文回读；仅新增[两条签名勾选](../../checklists/m02-composition/methods-q06.md#allocation-next)。两者均走进程堆、成功清零原请求字节；已定位标量工厂空指针失败边，未定位数组调用，不判不可达。实际配置、候选绑定和失败/所有权仍待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **5/16**、未审 **11**（F010 **3/5**、F011 **2/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局门保持未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F011:M005](../m02-composition/M02-F011-M005.md)。** 报告已落盘并全文回读；仅勾 [placement new 完整签名](../../checklists/m02-composition/methods-q06.md#placement-next)，不审 placement delete。调用者供存储，按 `cb` 原地清零并返回原指针，不分配；未定位实际 placement 调用，目标配置、失败责任及候选绑定仍待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **6/16**、未审 **10**（F010 **3/5**、F011 **3/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局正式门保持未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F011:M007–M009](../m02-composition/M02-F011-M007-M009.md)。** 报告已落盘并全文回读；仅新增[三条签名勾选](../../checklists/m02-composition/methods-q06.md#channel-access-next)，不审 F010:M005。原版分别保存路由句柄和可空服务器指针，getter 不增持引用；候选先以 ABI 身份查通道，后以 Work 持有对象引用。实际传输与候选绑定、失败通知及寿命待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **9/16**、未审 **7**（F010 **3/5**、F011 **6/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局正式门保持未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F011:M010–M011](../m02-composition/M02-F011-M010-M011.md)。** 报告已落盘并全文回读；仅新增[两条签名勾选](../../checklists/m02-composition/methods-q06.md#free-index-next)。关批先写批链头并清通道链头，再加入闭批列表；提交先回收槽，再提交批。目标配置、候选绑定及失败重试的可见影响待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **11/16**、未审 **5**（F010 **3/5**、F011 **8/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局正式门保持未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F010:M005](../m02-composition/M02-F010-M005.md)。** 报告已落盘并全文回读；仅新增勾选 [SetChannelPtr 完整签名](../../checklists/m02-composition/methods-q06.md#m005)。原版先释放旧引用再增持新引用，同址须独立保活；提交、消费和拒收边已核，实际配置、开通道失败批最终回收和候选绑定仍待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **12/16**、未审 **4**（F010 **4/5**、F011 **8/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局正式门保持未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F010:M002](../m02-composition/M02-F010-M002.md)。** 短账已落盘并全文回读；仅勾[析构完整签名](../../checklists/m02-composition/methods-q06.md#m002)并回读。不审释放运算符。派生析构为空，基类清命令缓冲；删批前须由调用边清除已持通道引用。控制批失败后的最终回收、实际配置与候选绑定待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **13/16**、未审 **3**（F010 **5/5**、F011 **8/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局正式门均未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F011:M003–M004](../m02-composition/M02-F011-M003-M004.md)。** 报告已落盘并全文回读；仅新增[两条静态签名勾选](../../checklists/m02-composition/methods-q06.md#deallocation-next)并回读。标量和数组释放均走进程堆，但各自配对；标量失败清理和消费边已核，未定位实际数组配对，不判不可达。目标配置、数组 ABI、失败后所有权及候选绑定仍待证。不含 placement delete。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **15/16**、未审 **1**（F010 **5/5**、F011 **10/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局正式门未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / F011:M006](../m02-composition/M02-F011-M006.md)。** 报告已落盘并全文回读；仅新增[一条静态签名勾选](../../checklists/m02-composition/methods-q06.md#placement-delete-next)并回读。该 placement delete 忽略第二参数，将分配返回地址交给进程堆；仅核与 placement new 配对的构造异常清理，与工厂初始化 HRESULT 失败后的普通 delete 区分。未定位实际配对调用；目标配置、存储来源、失败责任与候选绑定待证。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；Q06 **16/16**、未审 **0**（F010 **5/5**、F011 **11/11**），定义、Confirmed、NotImplemented 净增 0。[验收待证](../../checklists/m02-composition/methods-q06.md#pending-evidence)及 Q06、A、M02、全局正式门未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / `IMilBatchDevice::SubmitBatch` 声明支持](../m02-composition/M02-Q06-SubmitBatch-support.md)。** 独立支持报告已落盘并全文回读；仅核纯虚声明、虚调用及既登记覆写的 HRESULT／所有权交接。连接上下文接批后即使失败也负清理责任；跨线程拒收删除批且不改变提交 `S_OK`，通知错误码另传。实际 ABI/绑定、下游最终回收、通知可见性及候选绑定仍待证。[正式支持及验收](../../checklists/m02-composition/methods-q06.md#pending-evidence)、Q06、A、M02、全局正式门未勾。Q06 保持 **16/16 Reviewed、0 未审**（F010 **5/5**、F011 **11/11**）；定义、Reviewed、Confirmed、NotImplemented 净增 0；M02 全量方法分母 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q06 / 构建与包含支持](../m02-composition/M02-Q06-build-include-support.md)。** 短账已落盘并全文回读；仅核 `cmdbatch.cpp:24` → `precomp.hpp:87` → `uce.h:30` → `cmdbatch.h` 及 `uce.vcxproj:61`。F011 按定义归属单计 11 个，不随包含者重计；实际配置的编译项纳入、包含路径／预编译头、宏值及布局仍待证。Q06 保持 **16/16 Reviewed、0 未审**；定义、Reviewed、Confirmed、NotImplemented 净增 0。M02 全量方法分母 Unknown / MethodInventoryIncomplete；Q06、A、M02、全局正式门未勾。

**前次交付：[M02-S2-Q06 / 计量与堆支持](../m02-composition/M02-Q06-meter-heap-support.md)。** 短账已落盘并全文回读；仅核 `cmdbatch.cpp:26`、`cmdbatch.h:12,41`、`MemUtils.h:240–244` 与 `AvalonDebugP.h:192,214–218,229–235`。`MtDefine`／`MtExtern` 按同一 tag 配对；`PERFMETER` 定义时生成符号与注册初始化，未定义时声明/定义为空且 `Mt` 结果为零；F011:41 同时消费计量与 `ProcessHeap`。实际宏定义状态、堆绑定/初始化、运行行为及候选绑定仍待证。Q06 保持 **16/16 Reviewed、0 未审**；定义、Reviewed、Confirmed、NotImplemented 净增 0。M02 全量方法分母 Unknown / MethodInventoryIncomplete，Q06、A、M02、全局正式门未勾。

**前次交付：[M02-S2-Q06 / 常量、类型与布局支持](../m02-composition/M02-Q06-constants-types-layout-support.md)。** 短账已落盘并全文回读。`INITIAL_BATCH_SIZE` 为 `0x1000`，两处已登记引用均在批指针为空时传给 `Create`；已核类型、继承、枚举值、字段声明及本组读写。实际 x86/x64 ABI、字段布局、外部字段消费及候选绑定仍待证。Q06 保持 **16/16 静态 Reviewed、0 未审**（F010 **5/5**、F011 **11/11**）；定义、Reviewed、Confirmed、NotImplemented 净增 0。M02 全量方法分母 Unknown / MethodInventoryIncomplete；Q06、A、M02、全局正式门未勾。

**前次交付：[M02-S2-Q06 / 支持与待证文档对账](../m02-composition/M02-Q06-support-evidence-reconciliation.md)。** F010/F011 的物理清单、原队列、组/方法账与四份支持报告一致；可继续静态核查与需目标配置、ABI 或实际行为的缺口逐项分列。Q06 保持 **16/16 静态 Reviewed、0 未审**（5+11），定义、Reviewed、Confirmed、NotImplemented 净增 0；支持/映射仍待证，Q06、A、M02、全局正式门未勾。M02 全量方法分母 Unknown / MethodInventoryIncomplete。

**前次交付：[M02-S2-Q05 / M02-F009-M001 虚析构](../m02-composition/M02-F009-M001.md)。** 仅该签名静态 Reviewed：空析构体之后，按值成员释放其拥有的进程堆缓冲；C6 定位到调用局部托管状态栈，未证明与原生释放时点等价。报告、[独立签名](../../checklists/m02-composition/methods-q05.md#f009-m001)、组与模块状态已逐一回读。Q05 **1/15 Reviewed、14 未审**（F008 0/5、F009 1/10）；Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。M02 已展开 4/51 组（82 已登记定义，68 静态 Reviewed），47 组 PendingExpansion；完整方法分母仍 Unknown / MethodInventoryIncomplete。[Q05 正式组门](../../checklists/m02-composition/checklist-001.md#q05)、C 子域、M02 及全局正式门未勾；[支持/映射验收](../../checklists/m02-composition/methods-q05.md#pending-evidence)待证。Q25 未打开。

**前次交付：[M02-S2-Q05 / M02-F008-M001 `VOID CBaseClipStack::Clear()`](../m02-composition/M02-F008-M001.md)。** 仅此[独立签名](../../checklists/m02-composition/methods-q05.md#f008-m001)新增静态 Reviewed：原生帧末先将栈深度设为零，保留缓冲及统计字段，再另调 `Optimize`；C6 每次调用新建局部状态栈并从传入裁剪初始化，未证明帧末重置、失败路径及存储复用等价。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。Q05 **2/15 Reviewed、13 未审**（F008 1/5、F009 1/10）；Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。M02 已展开 4/51 组（82 已登记定义，69 静态 Reviewed），47 组 PendingExpansion；完整方法分母仍 Unknown / MethodInventoryIncomplete。[Q05 正式组门](../../checklists/m02-composition/checklist-001.md#q05)、C 子域、M02 及全局正式门未勾；[支持/映射验收](../../checklists/m02-composition/methods-q05.md#pending-evidence)待证。Q25 未打开。

**前次交付：[M02-S2-Q05 / M02-F009-M003 `VOID CBaseClipStack::Optimize()`](../m02-composition/M02-F009-M003.md)。** 仅此[独立签名](../../checklists/m02-composition/methods-q05.md#f009-m003)新增静态 Reviewed。已核 `EndFrame` 先清空再修剪；达到观测周期且过容量阈值才尝试换缓冲，失败保留旧存储，检查后统一重置统计。C6 仅定位调用局部栈，未证跨调用修剪或失败等价。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。Q05 **3/15 Reviewed、12 未审**（F008 1/5、F009 2/10）；Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。M02 已展开 4/51 组（82 已登记定义，70 静态 Reviewed），47 组 PendingExpansion；完整方法分母仍 Unknown / MethodInventoryIncomplete。[Q05 正式组门](../../checklists/m02-composition/checklist-001.md#q05)、C 子域、M02、全局正式门未勾；[支持/映射验收](../../checklists/m02-composition/methods-q05.md#pending-evidence)待证。Q25 未打开。

**前次交付：M02-S2-Q05 / [F009:M002 `IsEmpty()`](../m02-composition/M02-F009-M002.md) + [F009:M004 `GetSize()`](../m02-composition/M02-F009-M004.md)。** 两个[独立签名](../../checklists/m02-composition/methods-q05.md#queries-next)静态 Reviewed：判空用于预计算裁剪分流，深度读取用于 `DBG` 帧首采样（帧末比较在 `#if NEVER` 内）；C6 混合状态栈不等于原裁剪专用深度。[支持/映射及查询验收](../../checklists/m02-composition/methods-q05.md#pending-evidence)仍待证。Q05 **5/15 Reviewed、10 未审**（F008 1/5、F009 4/10）；M02 已展开 4/51 组（82 已登记定义、72 静态 Reviewed），47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 2，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。[Q05 正式组门](../../checklists/m02-composition/checklist-001.md#q05)、C 子域、M02 和全局正式门未勾；Q25 未打开。

**前次交付：[M02-S2-Q05 / M02-F008-M002 `HRESULT CBaseClipStack::Push(__in_ecount(1) const MilRectF &rcClip)`](../m02-composition/M02-F008-M002.md)。** 仅此[独立签名](../../checklists/m02-composition/methods-q05.md#f008-m002)新增静态 Reviewed：空交集仍入栈；增长失败 HRESULT 在提交前返回，原逻辑栈不变。C6 矩形/遮罩的空值消费与分配失败传播[待证](../../checklists/m02-composition/methods-q05.md#pending-evidence)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。Q05 **6/15 Reviewed、9 未审**（F008 2/5、F009 4/10）；M02 已展开 4/51 组（82 已登记定义、73 静态 Reviewed），47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。[Q05 正式组门](../../checklists/m02-composition/checklist-001.md#q05)、C 子域、M02 和全局正式门未勾；Q25 未打开。

**前次交付：[M02-S2-Q05 / M02-F008-M003 `HRESULT CBaseClipStack::PushExact(__in_ecount(1) const MilRectF &rcClip)`](../m02-composition/M02-F008-M003.md)。** 仅此[独立签名](../../checklists/m02-composition/methods-q05.md#f008-m003)新增静态 Reviewed：不取交集，成功追加原矩形值，显式增长失败 HRESULT 保留原栈及缓冲状态。C6 同职责原值提交与实际失败传播[待证](../../checklists/m02-composition/methods-q05.md#pending-evidence)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。Q05 **7/15 Reviewed、8 未审**（F008 3/5、F009 4/10）；M02 已展开 4/51 组（82 已登记定义、74 静态 Reviewed），47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。[Q05 正式组门](../../checklists/m02-composition/checklist-001.md#q05)、C 子域、M02 和全局正式门未勾；Q25 未打开。

**前次交付：[M02-S2-Q05 / M02-F008-M004 `VOID CBaseClipStack::Pop()`](../m02-composition/M02-F008-M004.md)。** 仅此[独立签名](../../checklists/m02-composition/methods-q05.md#f008-m004)新增静态 Reviewed：非空逻辑深度减一；空栈不下溢，无 HRESULT。C6 从混合状态栈恢复裁剪/变换，取空返回 `UceMalformedPacketHResult`；配对调用、边界和目标诊断[待证](../../checklists/m02-composition/methods-q05.md#pending-evidence)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。Q05 **8/15 Reviewed、7 未审**（F008 4/5、F009 4/10）；M02 已展开 4/51 组（82 已登记定义、75 静态 Reviewed），47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。[Q05 正式组门](../../checklists/m02-composition/checklist-001.md#q05)、C 子域、M02 和全局正式门未勾；Q25 未打开。

**前次交付：[M02-S2-Q05 / F009:M005、M006、M008、M009 四条 Push/PushExact 转发](../../checklists/m02-composition/methods-q05.md#push-forwarders-next)。** 四份逐签名报告已落盘并全文回读，仅四个签名新增静态 Reviewed。通用包装同类型借用，模板包装绑定基类子对象不换坐标；均直接返回基类 HRESULT。目标 ABI、增长失败后的调用状态和 C6 绑定[待证](../../checklists/m02-composition/methods-q05.md#pending-evidence)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。Q05 **12/15 Reviewed、3 未审**（F008 4/5、F009 8/10）；M02 已展开 4/51 组（82 已登记定义、79 静态 Reviewed），47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 4，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。Q05、C 子域、M02 和全局正式门未勾；本批不审 `Top`，Q25 未打开。

**前次交付：[M02-S2-Q05 / F008:M005 `void CBaseClipStack::Top(__out_ecount(1) CMilRectF *prcClip)` 独占](../m02-composition/M02-F008-M005.md)。** 仅[该独立签名](../../checklists/m02-composition/methods-q05.md#f008-m005)新增静态 Reviewed。空栈写无限哨兵；非空委托成员读顶，不传播 HRESULT。C6 从继承值初始化当前裁剪，混合状态栈是否为空不决定该值；消费映射、实际配置、失败输出及 ABI [待证](../../checklists/m02-composition/methods-q05.md#pending-evidence)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。Q05 **13/15 Reviewed、2 未审**（F008 5/5、F009 8/10）；M02 已展开 4/51 组（82 已登记定义、80 静态 Reviewed），47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。Q05、C 子域、M02 和全局正式门未勾；本批不含 F009:M007/M010，Q25 未打开。

**前次交付：M02-S2-Q05 / [F009:M007](../m02-composition/M02-F009-M007.md) 与 [F009:M010](../m02-composition/M02-F009-M010.md) 两条 `Top` 转发。** 两份独立报告已全文回读，[两条签名](../../checklists/m02-composition/methods-q05.md#top-forwarders-next)分别勾选：通用包装传同类型指针，模板包装传基类子对象指针、不转换坐标；均由基类写入空栈无限哨兵。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`，实际配置、ABI、失败输出及 C6 消费绑定仍待证。Q05 **15/15 Reviewed、0 未审**（F008 5/5、F009 10/10）；M02 已展开 4/51 组（82 已登记定义、82 静态 Reviewed），47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 2，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。Q05 正式组门、C 子域、M02 及全局正式门未勾；未重开 F008 或 Q25。

**前次交付：[M02-S2-Q05 / 组级静态交付与待证文档对账](../m02-composition/M02-Q05-static-evidence-reconciliation.md)。** 核齐 inventory、queue、15 个独立签名及 15 份真实报告、支持/映射待证与父状态。Q05 **15/15 静态 Reviewed、0 未审**（F008 5/5、F009 10/10）；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增 0。M02 已展开 4/51 组（82 已登记定义、82 静态 Reviewed），47 组 PendingExpansion；完整方法分母 Unknown / MethodInventoryIncomplete。仅勾[文档对账子项](../../checklists/m02-composition/checklist-001.md#q05)；[支持和映射待证](../../checklists/m02-composition/methods-q05.md#pending-evidence)、Q05 正式组门、C 子域、M02 和全局正式门仍未勾。Q25 未打开，Q06 局部待证不作前置。

<a id="q05-build-include-support-next"></a>

**前次交付：[M02-S2-Q05 / F008–F009 构建与 PCH 包含链静态补证](../m02-composition/M02-Q05-build-include-support.md)。** 短账已落盘并全文回读；`uce.vcxproj` 文本列 F008、默认 PCH `Use`、`precomp.cpp` 单项 `Create`，源链 `clipstack.cpp:14 → precomp.hpp:87 → uce.h:61 → clipstack.h`。已记直接导入和条件；Win32 与 x64 的实际项目项、PCH 及预处理仍分别待证。只勾[本批静态交付](../../checklists/m02-composition/checklist-001.md#q05)，[支持及映射待证](../../checklists/m02-composition/methods-q05.md#pending-evidence)、Q05 正式组门、C 子域、M02 与全局正式门不勾。Q05 15/15 静态 Reviewed、0 未审；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增 0。M02 仍 4/51 组已展开（82 已登记定义、82 静态 Reviewed），47 组 PendingExpansion；完整方法分母 Unknown / MethodInventoryIncomplete。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

<a id="q05-member-meter-heap-support-next"></a>

**前次交付：[M02-S2-Q05 / F009 成员、计量与堆静态补证](../m02-composition/M02-Q05-F009-member-meter-heap-support.md)。** 独立短账已落盘并全文回读；核明 `8/2/8` 容量参数、增长与空栈修剪的替换/失败边、成员析构释放、直接堆包装及 `MtExtern` / `MtDefine` 文本配对。实际目标计量/堆绑定、初始化/关闭顺序、故障触发及 x86/x64 布局仍待证。只勾[静态交付子项](../../checklists/m02-composition/checklist-001.md#q05)；[支持与映射](../../checklists/m02-composition/methods-q05.md#pending-evidence)及 Q05、C 子域、M02 和全局正式门未勾。Q05 15/15 静态 Reviewed、0 未审；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增 0。M02 仍 4/51 组已展开（82 已登记且 Reviewed），47 组 PendingExpansion；完整分母 Unknown / MethodInventoryIncomplete。四格 NotRun，Stage3GlobalLocked。

<a id="q05-rectangle-contract-support-next"></a>

**前次交付：[M02-S2-Q05 / F008 原生矩形合同静态补证](../m02-composition/M02-Q05-F008-rectangle-contract-support.md)。** 独立短账已落盘并全文回读；仅核 `CMilRectF::Intersect` 与 `sc_rcInfinite` 的直接声明/定义及 F008 消费：交集就地更新，空结果规范化后仍尝试入栈，空栈 `Top` 写有限极值哨兵。只勾[静态交付子项](../../checklists/m02-composition/checklist-001.md#q05)；实际数值/目标配置及[支持与映射](../../checklists/m02-composition/methods-q05.md#pending-evidence)仍待证。Q05 15/15 静态 Reviewed、0 未审；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增 0。M02 仍 4/51 组已展开（82 已登记且 Reviewed）、47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Q05、C 子域、M02 和全局正式门未勾；四格 NotRun，Stage3GlobalLocked。

<a id="q05-verify-diagnostic-support-next"></a>

**前次交付：[M02-S2-Q05 / F008 `Verify` 宏诊断静态补证](../m02-composition/M02-Q05-F008-verify-diagnostic-support.md)。** 短账已落盘并全文回读；仅核 F008:99,123 与直接分支：`ANALYSIS` 为静态分析假设，非分析且 `DBG`/`RETAILDEBUGLIB` 均为零时求值但不报断言，否则经 `FREASSERT` 在假值时调用 `AssertW`（依头内定义条件）。Win32/x64 实际分支与诊断分别待证；不验收托管候选。只勾[静态交付子项](../../checklists/m02-composition/checklist-001.md#q05)，[正式支持和映射](../../checklists/m02-composition/methods-q05.md#pending-evidence)未勾。Q05 15/15 静态 Reviewed、0 未审；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。M02 仍 4/51 组已展开，82 已登记且 Reviewed，47 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Q05、C 子域、M02 和全局正式门未勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

<a id="q05-f008-hresult-macro-support-next"></a>

**前次交付：[M02-S2-Q05 / F008 `THR` / `IFC` / `RRETURN` 静态补证](../m02-composition/M02-Q05-F008-hresult-macro-support.md)。** 短账已落盘并全文回读；仅核 `clipstack.cpp:60,63,82` 与直接宏分支，区分单次求值、失败检查后跳转、返回检查与原样返回暂存值。只勾[静态交付子项](../../checklists/m02-composition/checklist-001.md#q05)；Win32/x64 实际配置、诊断及故障传播分别待证，[正式支持与映射](../../checklists/m02-composition/methods-q05.md#pending-evidence)未勾。Q05 15/15 静态 Reviewed、0 未审；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。M02 仍 4/51 组已展开，82 已登记且 Reviewed，47 组 PendingExpansion；完整方法分母 Unknown / MethodInventoryIncomplete。Q05、C 子域、M02 与全局正式门未勾；四格 NotRun，Stage3GlobalLocked。

<a id="q05-push-exact-mapping-next"></a>

**当前交付：[M02-S2-Q05 / F008:M003 `PushExact` 有限映射取证](../m02-composition/M02-Q05-F008-push-exact-mapping.md)。** 短账已落盘并全文回读。原生中间目标边原值入栈、不与旧顶相交；C6 普通矩形取交集，效果输入以独立局部表面边界初始化，限定搜索内未绑定同职责原值提交。[支持与映射验收](../../checklists/m02-composition/methods-q05.md#pending-evidence)仍为待证；仅勾[静态交付子项](../../checklists/m02-composition/checklist-001.md#q05)，Q25 未开。Q05 15/15 静态 Reviewed、0 未审；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。M02 仍 4/51 组已展开、82 已登记且 Reviewed、47 组 PendingExpansion，完整方法分母 Unknown / MethodInventoryIncomplete。Q05、C 子域、M02 与全局正式门未勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q07 / F012 `compatsettings.h` 静态分类与有限展开](../../checklists/m02-composition/methods-q07.md)。** 登记 3 个类内定义，0 静态 Reviewed、3 未审；配置、支持与候选入口已登记，正式验收仍待证。该批交付时，M02 5/51 组已展开、85 已登记、82 静态 Reviewed、46 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Q07、F 子域、M02 与全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q07 / M02-F012-M001 `CCompatSettings::CCompatSettings()`](../m02-composition/M02-F012-M001.md)。** 原生值成员与候选静态槽的构造重置差异已静态取证；实际重建时序与映射仍待证，本批未重审。

**当前交付：[M02-S2-Q07 / M02-F012-M002、M003 策略读写](../m02-composition/M02-F012-M002-M003.md)。** 报告已落盘并全文回读，仅 F012:33–36、38–41 及直接命令写入、显示状态消费边。双方均可写入或清除布尔策略；原生仅在 `WGXERR_DISPLAYSTATEINVALID` 下用它控制绘制门及显示集通知参数，候选用静态槽短路显示探测，并另用于 present 通知载荷，未证明等价。[两签名](../../checklists/m02-composition/methods-q07.md#policy-accessors-batch)已勾。Q07 3/3 静态 Reviewed、0 未审；M02 5/51 组已展开、85 已登记且静态 Reviewed、46 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete；Reviewed 净增 2，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。[支持与映射](../../checklists/m02-composition/methods-q07.md#pending-evidence)仍待证，Q07、F、M02 与全局正式门未勾。四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / F013–F014 静态分类与有限展开](../../checklists/m02-composition/methods-q08.md)。** 登记 64 个去重定义（F013 45、F014 19，含 8 个宏生成成员），划为 48 批；64 个独立签名均未勾，未审查任何方法。[支持与映射](../../checklists/m02-composition/methods-q08.md#pending-evidence)待证。M02 已展开 6/51 组、149 已登记、85 静态 Reviewed、64 已登记未审、45 组 PendingExpansion；完整分母 Unknown / MethodInventoryIncomplete。定义净增 64，Reviewed、CandidateOnly、Confirmed、NotImplemented 净增 0。Q08、B、M02 和全局正式门未勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B01 / M02-F013-M001 构造](../m02-composition/M02-F013-M001.md)。** 仅 cpp:44–54、h:75 和直接构造边；双方初态为 `NoDevice`，封送、QPC、软件回退缓存和引用寿命映射待证。[独立签名](../../checklists/m02-composition/methods-q08-f013.md#construction-next)已勾。F013 1/45、Q08 1/64 静态 Reviewed；M02 已展开 6/51 组、149 已登记、86 静态 Reviewed、63 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持与映射验收及 Q08、B、M02、全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B02 / M02-F013-M003 初始化](../m02-composition/M02-F013-M003.md)。** 仅 cpp:106–144、h:249 和直接初始化边；原生依次创建工厂、目标管理器、视觉缓存和字形缓存，通过四步后保存局部引用，失败走共同清理；候选分区构造/发布边不证明一一映射。部分初始化释放、错误传播及有效配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。[独立签名](../../checklists/m02-composition/methods-q08-f013.md#initialization-next)已勾。F013 2/45、Q08 2/64 静态 Reviewed；M02 已展开 6/51 组、149 已登记、87 静态 Reviewed、62 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持与映射验收及 Q08、B、M02、全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B03 / M02-F013-M002 析构](../m02-composition/M02-F013-M002.md)。** 短账已落盘并全文回读，仅 cpp:64–93、h:77 和直接析构/释放边。已核末引用删除边及附加通道、通知表和外部组件的显式释放顺序；候选通道销毁不证明分区级释放等价。[独立签名](../../checklists/m02-composition/methods-q08-f013.md#destruction-next)已勾；[支持与映射](../../checklists/m02-composition/methods-q08.md#pending-evidence)仍待证。F013 3/45（42 未审）、Q08 3/64（61 未审）静态 Reviewed；M02 已展开 6/51 组、149 已登记、88 静态 Reviewed、61 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。Q08、B、M02 与全局正式门不勾，x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B04 / M02-F013-M041 关闭](../m02-composition/M02-F013-M041.md)。** 报告已落盘并全文回读。仅 cpp:2305–2340、h:472 及直接关闭、释放边：先调虚关闭钩子，再释放通知通道、渲染目标和非空附加通道的从端句柄条目；B05 仅定位调用边、未领取未审。候选分区级关闭与主/从端所有权[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅勾本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#shutdown-next)。F013 4/45（41 未审）、Q08 4/64（60 未审）静态 Reviewed；M02 已展开 6/51 组、149 已登记、89 静态 Reviewed、60 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B05 / M02-F013-M042 通知表释放](../m02-composition/M02-F013-M042.md)。** 报告已落盘并全文回读。仅 cpp:2353–2366、h:475 及通知表的直接释放边：逐槽调用 `Release()`，随后 `Reset(TRUE)` 置零计数并请求收缩。槽非空与遍历期间稳定的保证、候选映射及实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。只勾本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#notification-release-next)。F013 5/45（40 未审）、Q08 5/64（59 未审）静态 Reviewed；M02 已展开 6/51 组、149 已登记、90 静态 Reviewed、59 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B06 / M02-F013-M034 通道接入](../m02-composition/M02-F013-M034.md)。** 报告已落盘并全文回读。仅 cpp:1913–1948、h:252–255 及直接通道接入边：拒绝越界或已占用的句柄索引，按需扩表填空，成功时先写槽再 `AddRef()`；开放通道调用成功后才清除批中的指针。输入非空、表访问串行化、扩表失败状态、所有权语义及候选映射与实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。只勾本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#channel-attach-next)。F013 6/45（39 未审）、Q08 6/64（58 未审）静态 Reviewed；M02 已展开 6/51 组、149 已登记、91 静态 Reviewed、58 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B07 / M02-F013-M035 通道拆离](../m02-composition/M02-F013-M035.md)。** 报告已落盘并全文回读。仅 cpp:1962–2017、h:258–260 及直接拆离边：查询失败不执行后续拆离；通知表删除成功才额外释放，随后两次释放再清附加槽；删尾失败经共同出口，不回滚既有改动。关闭通道调用成功后才清批指针并删除批。串行化、末引用重入、查询合同、失败可达性及候选映射和实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。只勾本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#channel-detach-next)；B08 方法体未核读。F013 7/45（38 未审）、Q08 7/64（57 未审）静态 Reviewed；M02 已展开 6/51 组、149 已登记、92 静态 Reviewed、57 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B08 / M02-F013-M036 通道查询](../m02-composition/M02-F013-M036.md)。** 短账已落盘并全文回读。仅 cpp:2030–2055、h:263–266 及直接查询边：句柄达到固定上限、达到当前表计数或指向空槽时走 `E_INVALIDARG`，不写输出；成功先 `AddRef()` 再写输出。槽稳定性、输出前置条件、候选映射及实际 Win32/x64 [仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。只勾本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#channel-query-next)；B09 未领取、未审。F013 8/45（37 未审）、Q08 8/64（56 未审）静态 Reviewed；M02 已展开 6/51 组、149 已登记、93 静态 Reviewed、56 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B09 / M02-F013-M004 分区命令入口](../m02-composition/M02-F013-M004.md)。** 报告已落盘并全文回读。仅 cpp:156–157、真实方法体 161–217、h:275–278 及直接分派边。普通批按标志处理或清指针后删除；开/关通道分派不受标志限制，失败跳过本地清理；未匹配类型不分派也不清理。本批不独立审被调方法；上游保证、失败所有权、实际配置及候选映射[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。只勾本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#partition-command-next)。F013 9/45（36 未审）、Q08 9/64（55 未审）静态 Reviewed；M02 已展开 6/51 组、149 已登记、94 静态 Reviewed、55 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B10 / M02-F013-M005 命令批入口](../m02-composition/M02-F013-M005.md)。** 报告已落盘并全文回读。仅 cpp:230–233、真实方法体 234–510、h:281–283 及直接调用和分派边；流结束归一为 `S_OK`，读取或处理失败停止分派；常规出口忽略 `D3DERR_NOTAVAILABLE`，其余失败保留 HRESULT，清通道关联后删除批。不展开被调实现；块/引用最终释放、部分副作用、候选映射及目标配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#command-batch-next)新增勾选。F013 10/45（35 未审）、Q08 10/64（54 未审）；M02 已展开 6/51 组、149 已登记、95 静态 Reviewed、54 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B11 / M02-F013-M020 策略命令](../m02-composition/M02-F013-M020.md)。** 报告已落盘并全文回读。仅 cpp:1219–1231、h:389–393 和直接分派、策略字段读写边。零写 `false`、非零写 `true`，覆盖全局分区管理器的兼容策略字段；处理器正常返回 `S_OK`，不发起渲染；显示状态无效时合成路径才读取该字段以决定是否继续尝试。包与管理器前置条件、跨线程可见性、候选映射和实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#policy-command-next)新增勾选。F013 11/45（34 未审）、Q08 11/64（53 未审）；M02 已展开 6/51 组、149 已登记、96 静态 Reviewed、53 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B12 / M02-F013-M021 通知登记](../m02-composition/M02-F013-M021.md)。** 短账已落盘并全文回读。仅 cpp:1241–1245、真实方法体 1246–1285、h:395–399 及直接分派、通知表、引用和通知边。仅新登记成功才加引用并向当前通知表发送设备状态；注销仅在移除成功后释放。追加失败经共同出口仍返回 `S_OK`，通知结果不影响返回值。包和通道前置条件、串行化与寿命、失败可达性和容器状态、消息交付、候选映射及实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#notification-registration-next)新增勾选。F013 12/45（33 未审）、Q08 12/64（52 未审）；M02 已展开 6/51 组、149 已登记、97 静态 Reviewed、52 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B13 / M02-F013-M022 销毁通道资源](../m02-composition/M02-F013-M022.md)。** 报告已落盘并全文回读。仅 cpp:1306–1310、真实方法体 1311–1320、h:401–405 与直接分派和清理调用边。方法不读取三个参数，不检查是否最后通道，无条件调用 `CleanupOnShutdown()`，调用正常返回后固定返回 `S_OK`。上游时序、重复调用与实际清理结果、候选映射及配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#destroy-channel-resources-next)新增勾选。F013 13/45（32 未审）、Q08 13/64（51 未审）；M02 已展开 6/51 组、149 已登记、98 静态 Reviewed、51 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B14 / M02-F013-M023 同步刷新命令](../m02-composition/M02-F013-M023.md)。** 报告已落盘并全文回读。仅 cpp:1342–1346、真实方法体 1347–1360、h:407–411 与直接分派、入队、加引用和同队列消费边。追加成功才加引用，失败走共同出口并返回追加结果；方法不直接发信号或等待。通知时序与引用配对、候选映射及配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#sync-flush-next)新增勾选。F013 14/45（31 未审）、Q08 14/64（50 未审）；M02 已展开 6/51 组、149 已登记、99 静态 Reviewed、50 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B15 / M02-F013-M024 删除资源](../m02-composition/M02-F013-M024.md)。** 报告已落盘并全文回读。仅 cpp:1377 入口、真实方法体 1382–1437、h:413–417 及直接调用边。句柄查找和精确类型校验通过后，两类渲染目标先调用移除，再与其余资源一样调用非关闭释放；本体不回滚。所有权、失败后状态、候选映射和实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#delete-resource-next)新增勾选。F013 15/45（30 未审）、Q08 15/64（49 未审）；M02 已展开 6/51 组、149 已登记、100 静态 Reviewed、49 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B16 / M02-F013-M025 创建资源](../m02-composition/M02-F013-M025.md)。** 报告已落盘并全文回读；仅 cpp:1453–1457、真实方法体 1458–1509、h:419–423 及直接调用边。`TYPE_GLYPHRUN` 跳过查表和创建并返回 `S_OK`；其余类型调用 `CreateEmptyResource`，失败跳过调用后断言，均经共同出口有条件释放局部指针。本体没有回滚；槽前置条件、失败后状态、所有权、候选映射和实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#create-resource-next)新增勾选。F013 16/45（29 未审）、Q08 16/64（48 未审）；M02 已展开 6/51 组、149 已登记、101 静态 Reviewed、48 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B17 / M02-F013-M026 复制句柄](../m02-composition/M02-F013-M026.md)。** 报告已落盘并全文回读；仅 cpp:1521–1525、真实方法体 1526–1552、h:425–429 及直接边。目标通道查询失败跳过复制；复制成功共享资源指针并加引用；两条失败路径均进入共同出口，按需释放局部目标通道引用。槽前置条件、失败后状态、所有权、候选映射和实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#duplicate-handle-next)新增勾选。F013 17/45（28 未审）、Q08 17/64（47 未审）；M02 已展开 6/51 组、149 已登记、102 静态 Reviewed、47 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B18 / M02-F013-M027 查询能力](../m02-composition/M02-F013-M027.md)。** 报告已落盘并全文回读；仅 cpp:1566–1571、真实方法体 1572–1634、h:432–436 及直接边。能力查询失败时退回无硬件加速能力；WinSAT 两项独立归零，最终由回传调用决定 HRESULT。候选回复边、消息寿命、WinSAT 视图和实际配置与布局[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#request-tier-next)新增勾选。F013 18/45（27 未审）、Q08 18/64（46 未审）；M02 已展开 6/51 组、149 已登记、103 静态 Reviewed、46 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B19 / M02-F013-M028 垂直同步命令](../m02-composition/M02-F013-M028.md)。** 报告已落盘并全文回读；仅 cpp:1649–1653、真实方法体 1654–1668、h:438–442 及直接边。启用传播定时器、登记或状态投递失败；禁用正常返回 S_OK。失败合同、消息交付与布局、定时器配对和实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#vblank-sync-mode-next)新增勾选。F013 19/45（26 未审）、Q08 19/64（45 未审）；M02 已展开 6/51 组、149 已登记、104 静态 Reviewed、45 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B20 / M02-F013-M029 呈现通知命令](../m02-composition/M02-F013-M029.md)。** 报告已落盘并全文回读；仅 cpp:1684–1688、真实方法体 1689–1695、h:444–448 及直接边。处理器追加通道指针及帧时间并返回追加 HRESULT，不直接投递；同表消费边投递后清空一次性订阅。包布局、分配失败对应、通道寿命及呈现交付时序[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#notify-present-next)新增勾选。F013 20/45（25 未审）、Q08 20/64（44 未审）；M02 已展开 6/51 组、149 已登记、105 静态 Reviewed、44 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B21 / M02-F013-M030 字形命令](../m02-composition/M02-F013-M030.md)。** 报告已落盘并全文回读；仅 cpp:1712–1718、真实方法体 1719–1781、h:450–456 及直接边。空类型分支新建再初始化，初始化失败跳过本方法的显式 `Release`；非空类型分支按 `TYPE_GLYPHRUN` 查找并更新，查找为空返回 malformed。失败后表项及引用配对、包布局、候选映射[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#glyph-run-create-next)新增勾选。F013 21/45（24 未审）、Q08 21/64（43 未审）；M02 已展开 6/51 组、149 已登记、106 静态 Reviewed、43 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B22 / M02-F013-M031 HWND 目标命令](../m02-composition/M02-F013-M031.md)。** 仅 cpp:1799–1803、真实方法体 1804–1838、h:458–462 及直接边。查表借用已有对象，初始化成功后登记；原管理器先加引用并通知、后追加，候选先预留容量再加引用。失败后的状态和引用、包布局、候选映射[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#hwnd-target-create-next)新增勾选。F013 22/45（23 未审）、Q08 22/64（42 未审）；M02 已展开 6/51 组、149 已登记、107 静态 Reviewed、42 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B23 / M02-F013-M032 通用目标命令](../m02-composition/M02-F013-M032.md)。** 报告已落盘并全文回读；仅 cpp:1852–1853 入口、真实方法体 1858–1881、h:464–468 及直接边。查表借用存量通用目标；写宽高并替换接口后才登记，登记失败无局部回滚。双架构布局、登记失败后的状态与引用、候选映射[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#generic-target-create-next)新增勾选。F013 23/45（22 未审）、Q08 23/64（41 未审）；M02 已展开 6/51 组、149 已登记、108 静态 Reviewed、41 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B24 / M02-F013-M044 资源释放](../m02-composition/M02-F013-M044.md)。** 报告已落盘并全文回读；仅 cpp:2433–2434 入口、真实方法体 2440–2473、h:215–220 及直接边。原生先禁用字形再删槽，删槽失败不回滚，清理标志不参与分支；候选已读边先移槽再释放引用。槽与对象一致性、末引用与重入、字形缓存寿命、错误合同和实际配置[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#release-resource-next)新增勾选。F013 24/45（21 未审）、Q08 24/64（40 未审）；M02 已展开 6/51 组、149 已登记、109 静态 Reviewed、40 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B25 / M02-F013-M009 合成入口](../m02-composition/M02-F013-M009.md)。** 报告已落盘并全文回读；仅 cpp:774–826、h:145–147 及必要直接边。原生按 zombie 状态分流，失败不写呈现输出，成功归一为 `S_OK`；候选已有负 `Failure` 时直接返回，未用该输出调度独立 Present。实际绑定、帧计数线程保证、错误传播、通知和资源寿命[仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#compose-next)新增勾选。F013 25/45（20 未审）、Q08 25/64（39 未审）；M02 展开 6/51 组、149 已登记、110 静态 Reviewed、39 已登记未审、45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B26 / M02-F013-M008 合成处理](../m02-composition/M02-F013-M008.md)。** 报告已落盘并全文回读；仅 cpp:599–601 签名、602–762 方法体、h:287–289 及必要直接边。原生在批处理前更新显示状态，延迟传播渲染结果，并按输出决定 `NoPresent`；候选先开始视频，以不同的显示门控、清理和呈现通知路径处理。[双架构绑定、显示/设备状态、资源保活及错误和呈现合同仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#process-composition-next)新增勾选。F013 26/45（19 未审）、Q08 26/64（38 未审）；M02 111/149（38 已登记未审），展开 6/51 组，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B27 / M02-F013-M006 `BeginProcessVideo`](../m02-composition/M02-F013-M006.md)。** 报告已落盘并全文回读；仅 cpp:524–527 签名、528–565 方法体、h:268–270 及必要直接边。原生传递实际显示变更值，已核视频直接边收敛为 `S_OK`；候选入口固定传 `false`，视频开始负值可进入 `Failure` 路径并尝试配对结束。[实际绑定、显示状态、重入保活、错误与清理仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。仅本批[独立签名](../../checklists/m02-composition/methods-q08-f013.md#begin-process-video-next)新增勾选。F013 27/45（18 未审）、Q08 27/64（37 未审）；M02 112/149（37 已登记未审），展开 6/51 组，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08、B、M02 与全局正式门不勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B28 / M02-F013-M007 `EndProcessVideo`](../m02-composition/M02-F013-M007.md)。** 报告已落盘并全文回读；仅 cpp:579–586、h:272 及必要直接边。原生正常到达时丢弃结束 HRESULT；候选 `finally` 与清理顺序不同，[部分失败、重入改表、资源保活及通知](../../checklists/m02-composition/methods-q08.md#pending-evidence)待证。[签名](../../checklists/m02-composition/methods-q08-f013.md#end-process-video-next)已勾。F013 28/45（17 未审）、Q08 28/64（36 未审）、M02 113/149（36 已登记未审）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08/B/M02/全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B29 / M02-F013-M014–M015 视频登记与移除](../m02-composition/M02-F013-M014-M015.md)。** 报告已落盘并全文回读；仅 cpp:1081–1096、1109–1123、h:170,172 及必要直接边。原生先持有 provider，再登记，无即时回滚；候选普通负值路径尝试回滚，系统路径另有登记标志。[部分成功、重入、保活和绑定](../../checklists/m02-composition/methods-q08.md#pending-evidence)仍待证。[两签名](../../checklists/m02-composition/methods-q08-f013.md#video-registration-next)已勾。F013 30/45（15 未审）、Q08 30/64（34 未审）、M02 115/149（34 已登记未审）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 2；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08/B/M02/全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B30 / M02-F013-M016–M017 管理器借用访问](../m02-composition/M02-F013-M016-M017.md)。** 报告已落盘并全文回读；仅 cpp:1135–1140、1152–1157、h:234,236 及必要直边。原生 getter 断言后仅借出指针，硬件渲染接口由下游另行转移引用；候选邻边是资源级缓存租用与分区注册表，而非已确认映射。[借用寿命、设备丢失、线程约束和双架构绑定](../../checklists/m02-composition/methods-q08.md#pending-evidence)仍待证。[两签名](../../checklists/m02-composition/methods-q08-f013.md#manager-access-next)已勾。F013 32/45（13 未审）、Q08 32/64（32 未审）、M02 117/149（32 已登记未审）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 2；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08/B/M02/全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B31 / M02-F013-M010 `Render`（独占）](../m02-composition/M02-F013-M010.md)。** 报告已落盘并全文回读；原生先 Tick 再聚合呈现需求，候选对目标快照保活并按窗口呈现回告。[错误、重入与呈现合同](../../checklists/m02-composition/methods-q08.md#pending-evidence)待证。[签名](../../checklists/m02-composition/methods-q08-f013.md#render-next)已勾。F013 33/45（12 未审）、Q08 33/64（31 未审）、M02 118/149（31 已登记未审）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08/B/M02/全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B32 / M02-F013-M033 `WaitForVBlank`](../m02-composition/M02-F013-M033.md)。** 报告已落盘并全文回读；原生遮挡或无 HWND 时返回无硬件，否则委托首 HWND；候选分区 DwmFlush 与设备等待是不同已读边。[绑定、阻塞、错误和保活](../../checklists/m02-composition/methods-q08.md#pending-evidence)待证。[签名](../../checklists/m02-composition/methods-q08-f013.md#wait-vblank-next)已勾。F013 34/45（11 未审）、Q08 34/64（30 未审）、M02 119/149（30 已登记未审）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08/B/M02/全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B33 / M02-F013-M013 `Present`（独占）](../m02-composition/q08-presentation-timing-contract.md#b33-present-static-evidence)。** 报告已落盘并全文回读；可观察判据见[试点合同](../m02-composition/q08-presentation-timing-contract.md)。[签名](../../checklists/m02-composition/methods-q08-f013.md#present-next)已勾。F013 35/45（10 未审）、Q08 35/64（29 未审）、M02 120/149（29 已登记未审）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08/B/M02/全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B34 / M02-F013-M011 `RenderingStatusFromHr`](../m02-composition/M02-F013-M011.md)。** 报告已落盘并全文回读；原生按精确 HRESULT 分类，未知非负码也归 Lost；候选设备分类默认 Failure，且另有 ModeChanged。[码值绑定、分区消费与通知仍待证](../../checklists/m02-composition/methods-q08.md#pending-evidence)。[签名](../../checklists/m02-composition/methods-q08-f013.md#rendering-status-next)已勾。F013 36/45（9 未审）、Q08 36/64（28 未审）、M02 121/149（28 已登记未审）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1；定义、CandidateOnly、Confirmed、NotImplemented 净增 0。支持、映射及 Q08/B/M02/全局正式门不勾；四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B35 / M02-F013-M039 `ProcessRenderingStatus`（独占）](../m02-composition/M02-F013-M039.md)。** 报告已回读；[签名](../../checklists/m02-composition/methods-q08-f013.md#process-rendering-status-next)已勾。原生先执行状态副作用再提交，仅变化时通知；候选已核分区边只有成功窗口呈现的恢复转换。[绑定、保活与重入](../../checklists/m02-composition/methods-q08.md#pending-evidence)待证。F013 37/45（余 8）、Q08 37/64（余 27）、M02 122/149（余 27 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，其余计数不动；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B36 / M02-F013-M012、M040 通知装配与分发](../m02-composition/M02-F013-M012-M040.md)。** 报告已回读，[两签名](../../checklists/m02-composition/methods-q08-f013.md#render-notification-next)已勾。原生区分载荷与首个投递失败；候选队列投递无 HRESULT。[布局、阈值、保活与重入](../../checklists/m02-composition/methods-q08.md#pending-evidence)待证。F013 39/45（余 6）、Q08 39/64（余 25）、M02 124/149（余 25 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 2，其余计数不动；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B37 / M02-F013-M043 `NotifyPresentListeners`（独占）](../m02-composition/q08-presentation-timing-contract.md#b37-notify-present-listeners-static-evidence)。** 报告已回读，[签名](../../checklists/m02-composition/methods-q08-f013.md#notify-present-listeners-next)已勾。可观察判据见[试点合同](../m02-composition/q08-presentation-timing-contract.md)。F013 40/45（余 5）、Q08 40/64（余 24）、M02 125/149（余 24 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，其余计数不动；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B38 / M02-F013-M045 `NotifyTierChange`](../m02-composition/M02-F013-M045.md)。** 报告已回读，[签名](../../checklists/m02-composition/methods-q08-f013.md#notify-tier-change-next)已勾。原生主动发送 common 能力；候选已核边是请求回复，映射仍待证。F013 41/45（余 4）、Q08 41/64（余 23）、M02 126/149（余 23 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，其余计数不动；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B39 / M02-F013-M018、M019 ETW 登记与移除](../m02-composition/M02-F013-M018-M019.md)。** 报告已回读，[两签名](../../checklists/m02-composition/methods-q08-f013.md#etw-registration-next)已勾。原生列表不持有事件，资源先撤销再释放 composition；候选仅定位普通协议资源工厂，映射仍待证。F013 43/45（余 2）、Q08 43/64（余 21）、M02 128/149（余 21 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 2，其余计数不动；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B40 / M02-F013-M037 `FlushChannels`（独占）](../m02-composition/M02-F013-M037.md)。** 报告已回读，[签名](../../checklists/m02-composition/methods-q08-f013.md#flush-channels-next)已勾。原生先输出 ETW 再逐频道完成、可强制通知附着频道；候选等单个 barrier 工作。完成合同、绑定与保活仍待证。F013 44/45（余 1）、Q08 44/64（余 20）、M02 129/149（余 20 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，其余计数不动；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B41 / M02-F013-M038 `NotifyPartitionIsZombie`（独占）](../m02-composition/M02-F013-M038.md)。** 报告已回读，[签名](../../checklists/m02-composition/methods-q08-f013.md#notify-zombie-next)已勾。原生关闭后强制刷新并广播，部分失败保留重试；候选已核按工作完成、唤醒频道。F013 45/45 仅静态完成；Q08 45/64（余 19）、M02 130/149（余 19 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 1，正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B42 / M02-F014-M001–M004 常规分配/释放](../m02-composition/M02-F014-M001-M004.md)。** 报告已回读，[四签名](../../checklists/m02-composition/methods-q08-f014.md#regular-allocation-next)已勾。原生同堆清零分配/释放，候选仅核托管分区构造/清理近邻。F013 45/45 仅静态完成；F014 4/19、Q08 49/64（余 15）、M02 134/149（余 15 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 4，正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B43 / M02-F014-M005–M006 定位分配/释放](../m02-composition/M02-F014-M005-M006.md)。** 报告已回读，[两签名](../../checklists/m02-composition/methods-q08-f014.md#placement-allocation-next)已勾。定位 new 清零外供缓冲区，配对 delete 仍使用 ProcessHeap；实际调用和构造失败配对待证。F013 45/45 仅静态完成；F014 6/19、Q08 51/64（余 13）、M02 136/149（余 13 已登记）；展开 6/51，45 组 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete。Reviewed 净增 2，正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B44 / F014:M007–M008 引用计数转发](../m02-composition/M02-F014-M007-M008.md)。** 两签名已勾，报告已回读；原生原子计数零值销毁，托管候选的资源级计数不证明分区映射。F013 45/45 仅静态完成；F014 8/19、Q08 53/64、M02 138/149（余 11 已登记），完整分母仍 Unknown / MethodInventoryIncomplete。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B45 / F014:M009–M011 封送与时间状态](../m02-composition/M02-F014-M009-M011.md)。** 三签名已勾、报告已回读。实例时间与静态帧递增不等同；候选频道封送和请求回告仅为邻边。F013 45/45 仅静态完成；F014 11/19、Q08 56/64、M02 141/149（余 8 已登记），完整分母 Unknown / MethodInventoryIncomplete。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B46 / F014:M012 `GetMILFactory`（独占）](../m02-composition/M02-F014-M012.md)。** 单签名已勾、报告已回读。原生增持工厂，候选只核静态显示集工厂邻边；关闭与 ABI 待证。F013 45/45 仅静态完成；F014 12/19、Q08 57/64、M02 142/149（余 7 已登记），完整分母 Unknown / MethodInventoryIncomplete。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q08 / B47 / F014:M013、M014、M016 组件及设备状态访问](../m02-composition/M02-F014-M013-M014-M016.md)。** 三签名已勾、报告已回读。原生借出调度器和 glyph 缓存，按值读设备状态；候选邻边不证明组件或虚槽映射。F013 45/45 仅静态完成；F014 15/19、Q08 60/64、M02 145/149（余 4 已登记），完整分母 Unknown / MethodInventoryIncomplete。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**当前交付：[M02-S2-Q08 / B48 / F014:M015、M017–M019](../m02-composition/M02-F014-B48.md)。** 四签名已勾、报告已回读；通知消费顺序、策略采样、资源借用与恢复仍有验收待证。F013 45/45、F014 19/19、Q08 64/64 均仅静态方法完成；M02 149/149 是已登记定义，展开 6/51 组，45 组 PendingExpansion，完整分母仍 Unknown / MethodInventoryIncomplete。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**后续交付：[M02-S2-Q08 局部静态对账与支持边界](../m02-composition/q08-static-reconciliation.md)。** 同步 F013/F014 inventory 静态计数、队列与清单回链，未关闭任何支持/映射待证；计数不变。Q08 局部待证不作为独立展开前置。

**前次交付：[M02-S2-Q09 / F015、F016 连接生命周期范围展开](../../checklists/m02-composition/methods-q09.md)。** F015 12 类外定义，F016 12（9 宏、1 类内、2 自由函数），拆 16 批；仅登记，0/24 静态 Reviewed。M02 149/173 已登记、展开 7/51，44 组 PendingExpansion，完整分母仍未知。不扩 Q10/Q27；正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B01 / F015:M001 连接构造](../m02-composition/M02-F015-M001.md)。** 单签名已勾；空本体不替代清零或隐式成员构造，候选只证托管初始化邻边。Q09 1/24、M02 150/173 已登记（余 23），7/51 组展开，44 组 PendingExpansion；完整分母仍未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B02 / F015:M003 连接工厂（独占）](../m02-composition/M02-F015-M003.md)。** 单签名已勾、报告已回读。原生失败不写输出并归还首引用；候选预清输出、发布前失败归还已获取的 scheduler。Q09 2/24、M02 151/173 已登记（余 22），7/51 组展开，44 组 PendingExpansion，完整分母仍未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B03 / F015:M004 初始化（独占）](../m02-composition/M02-F015-M004.md)。** 单签名已勾、报告已回读；原生顺序初始化两个锁与每连接 context，候选异步获取共享 scheduler；部分失败与保活待证。Q09 3/24、M02 152/173 已登记（余 21），7/51 组展开，44 组 PendingExpansion，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B04 / F016:M010–M012 封送及句柄访问](../m02-composition/M02-F016-M010-M012.md)。** 三签名已勾、报告已回读；原生字段与裸指针重解释不同于候选 scheduler 判定和身份查表。Q09 6/24、M02 155/173 已登记（余 18），7/51 组展开，44 组 PendingExpansion，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B05 / F016:M001–M004 常规分配/释放](../m02-composition/M02-F016-M001-M004.md)。** 四签名已勾，连接实例清零分配与同堆释放已核；实际重载、堆与候选映射仍待证。Q09 10/24，M02 159/173 已登记（余 14）；7/51 组展开，完整分母未知。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B06 / F016:M005–M006 定位分配/释放](../m02-composition/M02-F016-M005-M006.md)。** 两签名已勾；外供缓冲区清零、配对释放仍用 ProcessHeap，实际异常边待证。Q09 12/24，M02 161/173 已登记（余 12）；7/51 组展开，完整分母未知。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B07 / F016:M007–M008 COM 引用转发](../m02-composition/M02-F016-M007-M008.md)。** 两签名已勾；原生连接 COM 引用非候选共享调度引用，末引用与实际槽仍待证。Q09 14/24，M02 163/173 已登记（余 10）；7/51 组展开，完整分母未知。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B08 / F016:M009 接口查询（独占）](../m02-composition/M02-F016-M009.md)。** 单签名已勾；原生 QI 成功增持、失败清槽，候选身份查表不是 QI。F016 12/12 仅静态方法完成；Q09 15/24，M02 164/173 已登记（余 9）；7/51 组展开，完整分母未知。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B09 / F015:M007 `CreateChannel`（独占）](../m02-composition/M02-F015-M007.md)。** 单签名已勾；连接锁、分槽及候选异步发布边已审，事件失败回滚与竞态待证。Q09 16/24，M02 165/173 已登记（余 8），7/51 组展开，完整分母未知。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B10 / F015:M006 `CreateChannelHelper`（独占）](../m02-composition/M02-F015-M006.md)。** 单签名已勾；服务器先建、客户端成功后双引用，失败关闭仅尝试，候选登记边待证。Q09 17/24，M02 166/173 已登记（余 7），7/51 组展开，完整分母未知。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B11 / F015:M009 `SynchronizeChannel`（独占）](../m02-composition/M02-F015-M009.md)。** 单签名已勾；原生解锁后提交并无限等待事件，候选按 barrier 工作完成；关闭竞争与事件寿命待证。Q09 18/24，M02 167/173 已登记（余 6），7/51 组展开，完整分母未知。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B12 / F015:M010、M012 提交与分区呈现](../m02-composition/M02-F015-M010-M012.md)。** 两签名已勾；批移交、根频道与显示失效重试已核，映射与寿命待证。Q09 20/24，M02 169/173 已登记（余 4），7/51 组展开。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B13 / F015:M011 反向通知（独占）](../m02-composition/M02-F015-M011.md)。** 单签名已勾；原生分流 zombie、刷新回复、复制入队，候选映射待证。Q09 21/24，M02 170/173 已登记（余 3），7/51 组展开。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B14 / F015:M008 通道销毁（独占）](../m02-composition/M02-F015-M008.md)。** 单签名已勾；原生先释放客户端引用与槽，再关闭服务端，失败不回滚。Q09 22/24，M02 171/173 已登记（余 2），7/51 组展开。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**前次交付：[M02-S2-Q09 / B15 / F015:M005 关闭传输（独占）](../m02-composition/M02-F015-M005.md)。** 单签名已勾；原生忽略关频道结果后释放 context，候选断开身份及最后频道边仍待证。Q09 23/24，M02 172/173 已登记（余 1），7/51 组展开。正式门未勾，四格 NotRun、Stage3GlobalLocked。

**当前交付：[M02-S2-Q09 / B16 / F015:M002 连接析构（独占）](../m02-composition/M02-F015-M002.md)。** 单签名已勾；原生释放 context，候选退表不等于末次可达。Q09 24/24 仅静态方法完成；M02 173/173 为已登记、7/51 组展开，44 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[M02-S2-Q09 局部静态对账与支持边界](../m02-composition/q09-static-reconciliation.md)。** 签名、物理键和队列回链已核；不关闭验收，计数不变。

**前次交付：[M02-S2-Q10 / F017、F018 清单展开](../../checklists/m02-composition/methods-q10.md)。** 15 类外＋9 宏实例，16 有限批，仅登记；Q10 0/24、M02 173/197 已登记，8/51 组展开，43 组待展开；完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B01 / F017:M001 上下文构造](../m02-composition/M02-F017-M001.md)。** 单签名已勾；已核表条目、首引用及 NoRef 回告，保活与映射待证。Q10 1/24、M02 174/197 已登记，余 23；8/51 组展开，43 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B02 / F018:M001–M004 常规分配与释放](../m02-composition/M02-F018-M001-M004.md)。** 四签名已勾，独立上下文宏实例已核。Q10 5/24、M02 178/197 已登记，余 19；8/51 组展开，完整分母未知。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[Q10 / B03 / F018:M005–M006 定位分配与释放](../m02-composition/M02-F018-M005-M006.md)。** 两签名已勾；外供存储清零、ProcessHeap 释放，异常与实际选槽待证。Q10 7/24、M02 180/197 已登记，余 17；8/51 组展开，完整分母未知。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[Q10 / B04 / F018:M007–M008 COM 引用](../m02-composition/M02-F018-M007-M008.md)。** 两签名已勾；上下文首引用及末释放不保活 NoRef 回告，候选映射待证。Q10 9/24、M02 182/197 已登记，余 15；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B05 / F018:M009 接口查询（独占）](../m02-composition/M02-F018-M009.md)。** 单签名已勾；成功增持与失败清槽已核，候选及实际槽仍待证。F018 9/9 仅静态方法完成；Q10 10/24、M02 183/197 已登记，余 14；8/51 组展开、43 组待展开、完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B06 / F017:M004、M014 查表借用](../m02-composition/M02-F017-M004-M014.md)。** 两签名已勾；空槽处理有别，借用寿命待证。Q10 12/24、M02 185/197 已登记，余 12；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B07 / F017:M013 分区归属（独占）](../m02-composition/M02-F017-M013.md)。** 单签名已勾；源频道分区增持或工厂交付，保活与候选映射待证。Q10 13/24、M02 186/197 已登记，余 11；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B08 / F017:M005 表槽关联（独占）](../m02-composition/M02-F017-M005.md)。** 单签名已勾；增持及部分失败回滚已核，绑定与退表竞态待证。Q10 14/24、M02 187/197 已登记，余 10；8/51 组展开、43 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B09 / F017:M007 开通频道（独占）](../m02-composition/M02-F017-M007.md)。** 单签名已勾，表关联后失败仅尝试关闭补偿；端点可见性和保活待证。Q10 15/24、M02 188/197 已登记，余 9；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B10 / F017:M009、M015 批提交与回告转发](../m02-composition/M02-F017-M009-M015.md)。** 两签名已勾，批交接和 NoRef 直转已核。Q10 17/24、M02 190/197 已登记，余 7；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B11 / F017:M011 根分区合成（独占）](../m02-composition/M02-F017-M011.md)。** 单签名已勾；根遍历、精度 guard 与显示失效重试已核。Q10 18/24、M02 191/197 已登记，余 6；8/51 组展开、43 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B12 / F017:M003 清理记录器（独占）](../m02-composition/M02-F017-M003.md)。** 单签名已勾；批懒建失败保留已创建事件，实际寿命及候选映射仍待证。Q10 19/24、M02 192/197 已登记，余 5；8/51 组展开、43 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B13 / F017:M010 强制关闭（独占）](../m02-composition/M02-F017-M010.md)。** 已勾；同步事件等待、失败批成员状态与寿命待证。Q10 20/24、M02 193/197 已登记；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B14 / F017:M008 普通关闭（独占）](../m02-composition/M02-F017-M008.md)。** 已勾；提交结果不保存，退表结果可覆盖先前失败。Q10 21/24、M02 194/197 已登记；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q10 / B15 / F017:M012 全频道关闭（独占）](../m02-composition/M02-F017-M012.md)。** 已勾；强制失败继续，普通关闭失败退出，残存状态待证。Q10 22/24、M02 195/197 已登记；8/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**当前交付：[Q10 / B16 / F017:M006、M002 表释放与析构](../m02-composition/M02-F017-M006-M002.md)。** 两签名已勾；已区分退表和析构合同，记录器及回告寿命仍待证。Q10 24/24、M02 197/197 已登记，仅静态方法完成；8/51 组展开、43 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q10 局部静态对账](../m02-composition/q10-static-reconciliation.md)。** 已同步支持边界与回链，不关闭验收、不改计数。

**前次交付：[M02-S2-Q11 / F019、F020 清单展开](../../checklists/m02-composition/methods-q11.md)。** 15 类外＋8 宏实例、18 有限批；只登记，不计审查。Q11 0/23、M02 197/220 已登记，9/51 组展开、42 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B01 / F019:M001 跨线程构造](../m02-composition/M02-F019-M001.md)。** 单签名已勾，SLIST 初值与基类首引用已核；布局和线程寿命待证。Q11 1/23、M02 198/220 已登记，余 22；9/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B02 / F019:M003 工厂（独占）](../m02-composition/M02-F019-M003.md)。** 单签名已勾；失败不写输出，成功增持后归还局部首引用。Q11 2/23，M02 199/220 已登记（余 21）；9/51 组展开，完整分母未知。正式门未勾，四格 NotRun，Stage3GlobalLocked。

**前次交付：[Q11 / B03 / F020:M001–M004 常规分配与释放](../m02-composition/M02-F020-M001-M004.md)。** 四签名已勾；派生类宏实例独立核实，清零/同堆释放已核、实际 ABI 待证。Q11 6/23，M02 203/220 已登记（余 17）；9/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B04 / F020:M005–M006 定位分配与释放](../m02-composition/M02-F020-M005-M006.md)。** 两签名已勾；外供缓冲区清零，配对释放仍走 ProcessHeap，来源与异常选槽待证。Q11 8/23，M02 205/220 已登记（余 15）；9/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B05 / F020:M007–M008 引用计数转发](../m02-composition/M02-F020-M007-M008.md)。** 两签名已勾；末引用触发派生析构，实际槽及排空保活待证。F020 8/8 仅静态方法完成；Q11 10/23，M02 207/220 已登记（余 13）；9/51 组展开、42 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B06 / F019:M004 提交与拒绝（独占）](../m02-composition/M02-F019-M004.md)。** 已勾；拒绝时仍清理批，回告及 HRESULT 视频道而定。Q11 11/23，M02 208/220 已登记（余 12），9/51 组展开；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B07 / F019:M005 原子入队](../m02-composition/M02-F019-M005.md)。** 已勾；原生内嵌链发布不负责唤醒。Q11 12/23，M02 209/220 已登记（余 11），9/51 组展开；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B08 / F019:M006 请求额外合成](../m02-composition/M02-F019-M006.md)。** 已勾；置状态与唤醒不等于立即消费。Q11 13/23，M02 210/220 已登记（余 10），9/51 组展开；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B09 / F019:M011 队列交接（独占）](../m02-composition/M02-F019-M011.md)。** 已勾；原生原子摘链后反转，候选托管工作粒度不同。Q11 14/23，M02 211/220 已登记（余 9）；9/51 组展开、42 待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B10 / F019:M013 批处理（独占）](../m02-composition/M02-F019-M013.md)。** 已勾；先推进活动链再委托，负值保留尾并跳过 ETW End。Q11 15/23，M02 212/220 已登记（余 8）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B11 / F019:M007 合成开始（独占）](../m02-composition/M02-F019-M007.md)。** 已勾；运行时计时门及摘链后执行普通批已核。Q11 16/23，M02 213/220 已登记（余 7）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B12 / F019:M008 合成结束（独占）](../m02-composition/M02-F019-M008.md)。** 已勾；有限超时发请求，采集后固定 S_OK，不证明整帧成功。Q11 17/23，M02 214/220 已登记（余 6）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B13 / F019:M010 僵死分区处理（独占）](../m02-composition/M02-F019-M010.md)。** 已勾；普通批不执行，附着/拆离仍尝试，失败尾待证。Q11 18/23，M02 215/220 已登记（余 5）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B14 / F019:M012 待处理批排空（独占）](../m02-composition/M02-F019-M012.md)。** 已勾；两次排空不检查 HRESULT，失败尾待证。Q11 19/23，M02 216/220 已登记（余 4）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B15 / F019:M009 停机钩子](../m02-composition/M02-F019-M009.md)。** 已勾；只委托排空，不证明生产者停止。Q11 20/23，M02 217/220 已登记（余 3）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B16 / F019:M002 析构（独占）](../m02-composition/M02-F019-M002.md)。** 已勾；派生先尝试排空再进入基类析构，部分构造和停机竞态待证。Q11 21/23，M02 218/220 已登记（余 2）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q11 / B17 / F019:M014 诊断初始化](../m02-composition/M02-F019-M014.md)。** 已勾；计数与基准初始化，QPC 受运行时门控。Q11 22/23，M02 219/220 已登记（余 1）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**当前交付：[Q11 / B18 / F019:M015 性能采集（独占）](../m02-composition/M02-F019-M015.md)。** 已勾；时窗、计数和脏矩形统计边已核，实际时基/绑定待证。Q11 23/23、M02 220/220 已登记，仅静态方法完成；9/51 组展开，42 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q11 局部静态对账](../m02-composition/q11-static-reconciliation.md)。** 已核物理键、签名与队列回链，不改计数或关闭验收。

**前次交付：[M02-S2-Q12 / F021、F022 清单展开](../../checklists/m02-composition/methods-q12.md)。** 16＋10 去重定义、14 有限批；只登记不计审查。Q12 0/26、M02 220/246 已登记；10/51 组展开，41 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B01 / F021:M005 区域构造](../m02-composition/M02-F021-M005.md)。** 单签名已勾；只设置链头和回退标志，内嵌实例依赖另行 Initialize。Q12 1/26、M02 221/246 已登记，余 25；10/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B02 / F021:M008 区域初始化（独占）](../m02-composition/M02-F021-M008.md)。** 已勾；重置输入状态、阈值和边界，不显式清结果计数。Q12 2/26、M02 222/246 已登记，余 24；10/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B03 / F022:M004–M007 常规分配与释放](../m02-composition/M02-F022-M004-M007.md)。** 四签名已勾；private 宏实例清零及同堆释放，内嵌实例不能沿用堆初值。Q12 6/26、M02 226/246 已登记，余 20；10/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B04 / F022:M008–M009 定位分配与释放](../m02-composition/M02-F022-M008-M009.md)。** 两签名已勾，外供清零与堆配对已核；实际选槽待证。Q12 8/26、M02 228/246 已登记，余 18；10/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B05 嵌套禁用与查询](../m02-composition/M02-Q12-B05.md)。** 四签名已勾；计数配对、失败回绕及 DBG 生效待证。Q12 12/26、M02 232/246 已登记，余 14；10/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B06 空性与结果计数](../m02-composition/M02-Q12-B06.md)。** 两签名已勾；源槽空性非输出，缓存计数依赖解析或退化。Q12 14/26、M02 234/246 已登记，余 12；10/51 组展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B07 面积、合并结果与开销槽](../m02-composition/M02-Q12-B07.md)。** 四签名已勾，浮点输入与索引有效性待证。Q12 18/26、M02 238/246 已登记，余 8；F022 10/10 仅方法静态完成。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B08 / F021:M009 合并计算（独占）](../m02-composition/M02-F021-M009.md)。** 已勾；包围及交叠计算、非正/NaN 开销归零。Q12 19/26、M02 239/246 已登记，余 7；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B09 / F021:M013 开销刷新](../m02-composition/M02-F021-M013.md)。** 已勾；仅刷新与指定原始槽有关的不同索引配对。Q12 20/26、M02 240/246 已登记，余 6；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B10 / F021:M012 增加区域（独占）](../m02-composition/M02-F021-M012.md)。** 已勾；全表面回退、裁切取整、槽选择和刷新已核。Q12 21/26、M02 241/246 已登记，余 5；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B11 / F021:M014 解析区域（独占）](../m02-composition/M02-F021-M014.md)。** 已勾；借出回退边界或未扩边缓存，计数/保活待证。Q12 22/26、M02 242/246 已登记，余 4；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B12 / F021:M003–M004 矩形扩边重载](../m02-composition/M02-F021-M003-M004.md)。** 两签名已勾；原位扩边与外向取整，实际浮点配置待证。Q12 24/26、M02 244/246 已登记，余 2；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q12 / B13 / F021:M002 帧统计](../m02-composition/M02-F021-M002.md)。** 已勾；媒体门与速率采样窗口不同，实际配置及寿命待证。Q12 25/26、M02 245/246 已登记，余 1；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**当前交付：[Q12 / B14 / F021:M006 析构](../m02-composition/M02-F021-M006.md)。** 已勾；析构体为空，隐式销毁和借用寿命不由此保证。Q12 26/26、M02 246/246 已登记，仅静态方法完成；10/51 展开、41 组待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q12 局部静态对账](../m02-composition/q12-static-reconciliation.md)。** 已核物理键、签名与队列回链，不改计数、不关闭验收。

**前次交付：[Q13 DPI 清单展开](../../checklists/m02-composition/methods-q13.md)。** F023 5＋F024 2，拆 4 批；展开不计方法审查。Q13 0/7、M02 246/253 已登记，11/51 组展开。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q13 / B01 DPI 初态构造](../m02-composition/M02-F024-M001-M002.md)。** 两签名已勾；Q13 2/7、M02 248/253 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q13 / B02 DPI 比例状态](../m02-composition/M02-F023-M002-M004.md)。** 两签名已勾；Q13 4/7、M02 250/253 已登记，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**前次交付：[Q13 / B03 感知上下文建立](../m02-composition/M02-F023-M001.md)。** 单签名已勾；Q13 5/7、M02 251/253 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**当前交付：[Q13 / B04 感知查询](../m02-composition/M02-F023-M003-M005.md)。** 两签名已勾；Q13 7/7、M02 253/253 已登记，仅方法静态完成；11/51 展开，40 待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q13 局部静态对账](../m02-composition/q13-static-reconciliation.md)。** B04 回读后对账，计数不变，不关闭验收。

**当前交付：[Q14 / F025、F026 绘制上下文清单展开](../../checklists/m02-composition/methods-q14.md)。** F025 87（含自由函数 GetPenAndItsBrush）、F026 14（8 类内、6 宏），101 定义拆 97 批；计数只属本轮文本清点，不保证实际预处理/链接，未审方法体合同。Q14 0/101，M02 253/354 已登记；12/51 组展开，39 待展开，完整分母未知。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B01 构造（独占）](../m02-composition/M02-F025-M001.md)。** 单签名已勾；Q14 1/101、M02 254/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B02 初始化（独占）](../m02-composition/M02-F025-M002.md)。** 单签名已勾；Q14 2/101、M02 255/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B03 反初始化（独占）](../m02-composition/M02-F025-M003.md)。** 单签名已勾；Q14 3/101、M02 256/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B04 工厂（独占）](../m02-composition/M02-F025-M009.md)。** 单签名已勾；失败不写，成功移交首引用。Q14 4/101、M02 257/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B05 析构（独占）](../m02-composition/M02-F025-M010.md)。** 单签名已勾；反初始化后释放 composition、子上下文及工厂。Q14 5/101、M02 258/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B06 释放图层（独占）](../m02-composition/M02-F025-M011.md)。** 单签名已勾；退层忽略目标切换 HRESULT，归还旧目标及几何蒙版。Q14 6/101、M02 259/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B07 开始帧（独占）](../m02-composition/M02-F025-M004.md)。** 已勾；目标替换失败可留已写状态，时钟及诊断仍待证。Q14 7/101、M02 260/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B08 结束帧（独占）](../m02-composition/M02-F025-M005.md)。** 已勾；先退层，再按非嵌套条件清目标层。Q14 8/101、M02 261/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B09 当前视觉节点](../m02-composition/M02-F025-M006.md)。** 已勾；借用迭代器节点，无增持，类型诊断及寿命待证。Q14 9/101、M02 262/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B10 Begin3D（独占）](../m02-composition/M02-F025-M007.md)。** 已勾；目标调用成功前已有状态修改，失败恢复仍待证。Q14 10/101、M02 263/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B11 End3D](../m02-composition/M02-F025-M008.md)。** 已勾；先清上下文标志再委托。Q14 11/101、M02 264/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B12 应用渲染状态（独占）](../m02-composition/M02-F025-M012.md)。** 已勾；脏标志驱动状态实现，诊断另有空间分支。Q14 12/101、M02 265/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B13 裁剪边界](../m02-composition/M02-F025-M013.md)。** 已勾；值写出、空栈写无限矩形。Q14 13/101、M02 266/354 已登记。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B14 临时世界变换](../m02-composition/M02-F025-M014.md)。** 已勾；写缓存再置脏，恢复由调用边承担。Q14 14/101、M02 267/354 已登记，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B15 常规分配与释放](../m02-composition/M02-F026-M001-M004.md)。** 四签名已勾；按本类清零堆实例核对，真实选槽仍待证。Q14 18/101、M02 271/354 已登记，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B16 定位分配与释放](../m02-composition/M02-F026-M005-M006.md)。** 两签名已勾；清零外供缓冲与兼容堆释放已核，实际选槽待证。Q14 20/101、M02 273/354 已登记，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B17 类型判定](../m02-composition/M02-F026-M007.md)。** 已勾；原生精确比较 44，候选枚举不足以证明动态分派。Q14 21/101、M02 274/354 已登记，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B18 边界渲染判定](../m02-composition/M02-F026-M008.md)。** 已勾，原生返回原掩码而非归一化 BOOL。Q14 22/101、M02 275/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B19 裁剪置脏](../m02-composition/M02-F026-M009.md)。** 已勾；只置脏，不计算裁剪。Q14 23/101、M02 276/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B20 变换置脏](../m02-composition/M02-F026-M010.md)。** 已勾；仅置变换脏位。Q14 24/101、M02 277/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B21 内容边界器](../m02-composition/M02-F026-M011.md)。** 已勾；仅借用，不增持。Q14 25/101、M02 278/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B22 DPI 提供者](../m02-composition/M02-F026-M012.md)。** 已勾；setter 仅覆写借用指针。Q14 26/101、M02 279/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B23 已渲染区域](../m02-composition/M02-F026-M013.md)。** 已勾；先写数量再借数组。Q14 27/101、M02 280/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B24 默认抗锯齿](../m02-composition/M02-F026-M014.md)。** 已勾，固定 EightByEight；F026 14/14 仅方法静态完成。Q14 28/101、M02 281/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B25 DrawLine（独占）](../m02-composition/M02-F025-M015.md)。** 已勾；先解析端点再委托无填刷绘制。Q14 29/101、M02 282/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B26 DrawRectangle（独占）](../m02-composition/M02-F025-M016.md)。** 已勾；空/无效跳过，负值可越过 ETW End。Q14 30/101、M02 283/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B27 DrawRoundedRectangle（独占）](../m02-composition/M02-F025-M017.md)。** 已勾；有效矩形且浮点半径相等走特化路径。Q14 31/101、M02 284/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B28 DrawEllipse（独占）](../m02-composition/M02-F025-M018.md)。** 已勾；中心与两轴取值成功后才添加形状，失败不绘制。Q14 32/101、M02 285/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B29 DrawGeometry（独占）](../m02-composition/M02-F025-M019.md)。** 已勾；空形状跳过，Cleanup 过滤精确 BADNUMBER。Q14 33/101、M02 286/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B30 GetStrokeBounds（独占）](../m02-composition/M02-F025-M020.md)。** 已勾；按放大因子缩放容差，非实线取局部笔副本。Q14 34/101、M02 287/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B31 GetPenAndItsBrush（独占）](../m02-composition/M02-F025-M021.md)。** 已勾；成功借出笔和画刷，失败不写调用者输出。Q14 35/101、M02 288/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B32 DrawShape（独占）](../m02-composition/M02-F025-M022.md)。** 已勾；普通路径先填后描，分流求界，精确过滤 BADNUMBER。Q14 36/101、M02 289/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B33 FillOrStrokeShape（独占）](../m02-composition/M02-F025-M023.md)。** 已勾；不良序跳过，目标结果向上传递，Cleanup 释放实现与引用。Q14 37/101、M02 290/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B34 FillAndStrokeShapeForBounds（独占）](../m02-composition/M02-F025-M024.md)。** 已勾；单次 DrawPath 带两实现，分别清理，绑定仍待证。Q14 38/101、M02 291/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B35 DrawImage（独占）](../m02-composition/M02-F025-M025.md)。** 已勾；bitmap/DrawingImage 分流，Cleanup 归还 bitmap。Q14 39/101、M02 292/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B36 位图矩形重载（独占）](../m02-composition/M02-F025-M026.md)。** 已勾；仿射、退化门及可选 AlphaScale 已核。Q14 40/101、M02 293/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B37 裁剪世界边界（独占）](../m02-composition/M02-F025-M027.md)。** 已勾；先变换、按条件扩边、再求交。Q14 41/101、M02 294/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B38 位图填充（独占）](../m02-composition/M02-F025-M028.md)。** 已勾；懒建缓存刷，局部绑定离开作用域时清纹理。Q14 42/101、M02 295/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B39 绘图矩形重载（独占）](../m02-composition/M02-F025-M029.md)。** 已勾；取内容范围映射，成功推栈才配对退栈。Q14 43/101、M02 296/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B40 视频（独占）](../m02-composition/M02-F025-M030.md)。** 已勾；空源提前成功，取得的 renderer 在 Cleanup 释放。Q14 44/101、M02 297/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B41 位图资源重载（独占）](../m02-composition/M02-F025-M031.md)。** 已勾；D3DImage 转发原 wrapMode，单位变换填充，Cleanup 归还源。Q14 45/101、M02 298/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B42 字形（独占）](../m02-composition/M02-F025-M032.md)。** 已勾；几何分支恢复 AA，字形实现分支按求界门扩边，仅容忍精确缺字形位图错误。Q14 46/101、M02 299/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B43 单参绘图（独占）](../m02-composition/M02-F025-M033.md)。** 已勾；空资源成功跳过，非空虚调用并保留失败。Q14 47/101、M02 300/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B44 压裁剪（独占）](../m02-composition/M02-F025-M034.md)。** 已勾；空几何也入栈，求界取紧界，绘制路径成功时转交形状。Q14 48/101、M02 301/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B45 压图像效果（独占）](../m02-composition/M02-F025-M035.md)。** 已勾；传递局部边界，兼容及软件模式有不同层调用。Q14 49/101、M02 302/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B46 压透明度遮罩（独占）](../m02-composition/M02-F025-M036.md)。** 已勾；原版绘制遍读取求界缓存，成功后递增帧栈深。Q14 50/101、M02 303/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B47 压矩形裁剪（独占）](../m02-composition/M02-F025-M037.md)。** 已勾；先压交集，状态登记失败则撤回，双栈成功后置脏。Q14 51/101、M02 304/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B48 压精确裁剪（独占）](../m02-composition/M02-F025-M038.md)。** 已勾；不求交，按标志登记状态，图层失败路径配对撤回。Q14 52/101、M02 305/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B49 登记裁剪状态（独占）](../m02-composition/M02-F025-M039.md)。** 已勾；状态登记失败撤回裁剪，保留 HRESULT。Q14 53/101、M02 306/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B50 退裁剪（独占）](../m02-composition/M02-F025-M040.md)。** 已勾；按标志退通用栈，始终退裁剪并置脏。Q14 54/101、M02 307/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B51 压不透明度（独占）](../m02-composition/M02-F025-M041.md)。** 已勾；动画可覆盖基础值，原版夹取非有限值，候选软件分支拒绝。Q14 55/101、M02 308/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B52 压资源变换（独占）](../m02-composition/M02-F025-M042.md)。** 已勾；空资源压单位矩阵配对，非空查询成功后转矩阵重载。Q14 56/101、M02 309/354 已登记；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B53 压矩阵（独占）](../m02-composition/M02-F025-M043.md)。** 已勾；空栈或禁乘时原样入栈，其他情况左乘栈顶。Q14 57/101、M02 310/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B54 后乘偏移（独占）](../m02-composition/M02-F025-M044.md)。** 已勾；后乘平移，离屏图层用负偏移对齐原点。Q14 58/101、M02 311/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B55 登记变换状态（独占）](../m02-composition/M02-F025-M045.md)。** 已勾；登记失败撤回矩阵，成功才置脏。Q14 59/101、M02 312/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B56 退变换（独占）](../m02-composition/M02-F025-M046.md)。** 已勾；先退状态项再退矩阵并置脏，不求逆。Q14 60/101、M02 313/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B57 参考线资源（独占）](../m02-composition/M02-F025-M047.md)。** 已勾；空项保留现有参考线，排程在成功压入之后。Q14 61/101、M02 314/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B58 压参考线帧（独占）](../m02-composition/M02-F025-M048.md)。** 已勾；求界不建帧不写 cycles，建帧失败撤回通用状态项。Q14 62/101、M02 315/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B59 退参考线帧（独占）](../m02-composition/M02-F025-M049.md)。** 已勾；求界只退状态项，绘制另退帧。Q14 63/101、M02 316/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B60 压组合效果（独占）](../m02-composition/M02-F025-M050.md)。** 已勾；求界、无修改层和实际图层分流，形状成功才转交。Q14 64/101、M02 317/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B61 退效果（独占）](../m02-composition/M02-F025-M051.md)。** 已勾；图像效果独立，普通遮罩先于 alpha 缩放。Q14 65/101、M02 318/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B62 创建并填充层（独占）](../m02-composition/M02-F025-M052.md)。** 已勾；强制中间层，绘制成功才退层取输出。Q14 66/101、M02 319/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B63 压不修改层（独占）](../m02-composition/M02-F025-M053.md)。** 已勾；只登记状态项用于配对，不创建中间目标。Q14 67/101、M02 320/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B64 压层（独占）](../m02-composition/M02-F025-M054.md)。** 已勾；目标层/位图层分流，按标志清理失败。Q14 68/101、M02 321/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B65 退层（独占）](../m02-composition/M02-F025-M055.md)。** 已勾；区分目标层与位图层，成功才写层输出。Q14 69/101、M02 322/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B66 效果变换（独占）](../m02-composition/M02-F025-M056.md)。** 已勾；先取效果局部裁剪，再分解；失败不写输出。Q14 70/101、M02 323/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B67 效果纹理限值（独占）](../m02-composition/M02-F025-M057.md)。** 已勾；分目标取限值，逐轴夹取并给比例。Q14 71/101、M02 324/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B68 绘制效果层（独占）](../m02-composition/M02-F025-M058.md)。** 已勾；合成后重新应用栈状态并释放保存的目标。Q14 72/101、M02 325/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B69 绘制普通层（独占）](../m02-composition/M02-F025-M059.md)。** 已勾；最近邻和单位世界变换，尾部恢复。Q14 73/101、M02 326/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B70 前置偏移（独占）](../m02-composition/M02-F025-M060.md)。** 已勾；偏移经当前线性分量投影，登记失败撤回。Q14 74/101、M02 327/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B71 压渲染选项（独占）](../m02-composition/M02-F025-M061.md)。** 已勾；快照压栈失败撤回，ClearType 目标失败不在本地回滚。Q14 75/101、M02 328/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B72 退渲染选项（独占）](../m02-composition/M02-F025-M062.md)。** 已勾；先退两栈，目标提示失败会跳过本地选项恢复。Q14 76/101、M02 329/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B73 通用退栈（独占）](../m02-composition/M02-F025-M063.md)。** 已勾；传播效果退层失败，不接收渲染选项退栈结果。Q14 77/101、M02 330/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B74 绘制视觉树（独占）](../m02-composition/M02-F025-M064.md)。** 已勾；先压脏区，仅遍历成功退裁剪，始终还原 VisualBrush 标志。Q14 78/101、M02 331/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B75 绘制缓存树（独占）](../m02-composition/M02-F025-M065.md)。** 已勾；清除后直接绘制根内容，再遍历子节点。Q14 79/101、M02 332/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B76 缓存效果输入（独占）](../m02-composition/M02-F025-M066.md)。** 已勾；缓存直用有兼容性门，两条早返不经引用清理。Q14 80/101、M02 333/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B77 绘制效果（独占）](../m02-composition/M02-F025-M067.md)。** 已勾；次级输入尺寸受限，缓存目标引用交合成。Q14 81/101、M02 334/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B78 子图前序（独占）](../m02-composition/M02-F025-M068.md)。** 已勾；按裁剪、透明度和缓存/效果分流，失败不在本地退栈。Q14 82/101、M02 335/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B79 子图后序（独占）](../m02-composition/M02-F025-M069.md)。** 已勾；按前序路径逆退，失败仅在本地恢复追踪资源。Q14 83/101、M02 336/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B80 压软件过渡层（独占）](../m02-composition/M02-F025-M070.md)。** 已勾；标记 dummy，委托强制中间层。Q14 84/101、M02 337/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B81 退软件过渡层（独占）](../m02-composition/M02-F025-M071.md)。** 已勾；只退栈顶 dummy，有位图才合成。Q14 85/101、M02 338/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B82 效果支持（独占）](../m02-composition/M02-F025-M072.md)。** 已勾；VS/PS 决定硬件门，SSE2 及非 PS3 决定软件门。Q14 86/101、M02 339/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B83 效果合成模式（独占）](../m02-composition/M02-F025-M073.md)。** 已勾；按能力与模式选择兼容、dummy 软件或跳过。Q14 87/101、M02 340/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B84 纯色矩形（独占）](../m02-composition/M02-F025-M074.md)。** 已勾；应用状态后建形，仅填充。Q14 88/101、M02 341/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B85 取画刷实现（独占）](../m02-composition/M02-F025-M075.md)。** 已勾；求界和绘制分流，成功才写输出。Q14 89/101、M02 342/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B86 取位图源（独占）](../m02-composition/M02-F025-M076.md)。** 已勾；先清源，取界失败时源可能已交付。Q14 90/101、M02 343/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B87 切换目标（独占）](../m02-composition/M02-F025-M077.md)。** 已勾；先置脏并换引用，再查询类型。Q14 91/101、M02 344/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B88 世界变换（独占）](../m02-composition/M02-F025-M078.md)。** 已勾；按值读栈顶，空栈写单位矩阵。Q14 92/101、M02 345/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B89 借出状态（独占）](../m02-composition/M02-F025-M079.md)。** 已勾；写内部地址，不复制或增加引用。Q14 93/101、M02 346/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B90 3D 画刷上下文（独占）](../m02-composition/M02-F025-M080.md)。** 已勾；填写范围和采样矩阵后借出复用上下文。Q14 94/101、M02 347/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B91 预计算（独占）](../m02-composition/M02-F025-M081.md)。** 已勾；懒建上下文，失败删除并清缓存。Q14 95/101、M02 348/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B92 3D 渲染（独占）](../m02-composition/M02-F025-M082.md)。** 已勾；相机/预遍历决定是否绘制，统一尾部调用 End3D。Q14 96/101、M02 349/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B93 诊断标志](../m02-composition/M02-F025-M083.md)。** 已勾；空控制对象保留原值。Q14 97/101、M02 350/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B94 渲染入口](../m02-composition/M02-F025-M084.md)。** 已勾；空根不写呈现输出，失败 Uninitialize。Q14 98/101、M02 351/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B95 未扩边脏区](../m02-composition/M02-F025-M085.md)。** 已勾；借用根脏区数组。Q14 99/101、M02 352/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B96 脏区计数](../m02-composition/M02-F025-M086.md)。** 已勾；无上下文为零。Q14 100/101、M02 353/354；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q14 / B97 脏区叠加](../m02-composition/M02-F025-M087.md)。** 已勾；成功才递增颜色索引。Q14 101/101、M02 354/354（已登记范围）；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**局部静态对账：[Q14](../m02-composition/q14-static-reconciliation.md)。** 已登记方法 Q14 101/101、M02 354/354；支持及映射验收待证，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B01](../m02-composition/q15-b01-transport.md)。** 支持组已展开，独立方法 0，首段传输已勾；M02 13/51 组展开，已登记方法 354/354。正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B02](../m02-composition/q15-b02-fixed-resource.md)。** 固定 `BitmapCache` 与默认出口已勾；独立方法净增 0，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B03](../m02-composition/q15-b03-variable-resource.md)。** 已勾；`GuidelineSet` 最小头长、类型查找和负载交接已核。独立方法净增 0；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B04](../m02-composition/q15-b04-notification-tier.md)。** 已勾；核定长检查与专用分派，独立方法净增 0；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B05](../m02-composition/q15-b05-vblank-present.md)。** 已勾；VBlank 与呈现的分派不代表设备生效或通知完成。独立方法净增 0；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B06](../m02-composition/q15-b06-channel-handles.md)。** 已勾；创建、删除与复制委托，独立方法净增 0；正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B07](../m02-composition/q15-b07-image.md)。** 图像四条分派已勾；独立方法净增 0，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B08](../m02-composition/q15-b08-value-resources.md)。** 五条定长值资源分派已勾；独立方法净增 0，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B09](../m02-composition/q15-b09-matrix-3d-values.md)。** 矩阵、点、向量与四元数分派已勾；独立方法净增 0，正式门未勾、四格 NotRun、Stage3GlobalLocked。

**后续交付：[Q15 / F027 / B10](../m02-composition/q15-b10-media.md)。** `MediaPlayer` 分派与候选引用交付边界已勾；独立方法净增 0，正式门未勾、四格 NotRun、Stage3GlobalLocked。

Q15 后续支持切片见 [Q15 支持清单](../../checklists/m02-composition/methods-q15.md)；调度以[阶段二唯一续接](#stage2-evidence-blocker)为准。

### M01 局部待证（保留，不作为 M02 前置）

**最近 M01 交付：R04/C06 M083-N83 [定向补证](reconciliation-r04-c06-m083-n83.md)已落盘并全文回读。** 原版返回原值 `E_NOTIMPL` 且不写输出；本次未定位同职责候选 getter 或实际调用点，候选及上层 HRESULT 传播、调用方输出成功门、实际配置可达性仍待证。N83 保持 CandidateOnly / NeedsEvidence、Confirmed0；有限组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 净增 0，N83 窄门及正式父门不勾。四格 NotRun，Stage3GlobalLocked。

历史：R04/C06 M082-N82 [定向补证](reconciliation-r04-c06-m082-n82.md)已落盘并全文回读，不重开。原版直接返回 `E_NOTIMPL`，并有 presenter 接入 EVR 与接口暴露的静态路径；未定位 setter 实际调用方、对该 HRESULT 的处理、候选同职责入口或实际配置绑定。N82 保持 CandidateOnly / NeedsEvidence、Confirmed0；有限组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 净增 0，窄门与正式父门不勾。四格 NotRun，Stage3GlobalLocked。

历史：R04/C06 M081-N81 [定向补证](reconciliation-r04-c06-m081-n81.md)已落盘并全文回读，不重开。 原版从两个 presenter 字段读回：源可空且为空只跳过源写入，目标必需且无空检查；候选只见 `VideoDrawing` 取单矩形生成绘制指令，未定位同职责双输出读回。N81 保持 CandidateOnly / NeedsEvidence、Confirmed0；有限组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 净增 0，窄门与正式父门不勾。四格 NotRun，Stage3GlobalLocked。

M01 的 E012/S002 与 Balance/Rate 仍不开放；N80–N83 或其他既有缺边无新增调用者、槽位或配置绑定证据不重搜。切换唯一续接不改变 M01 的 Reviewed1026/known1026、完整分母 Unknown、窄门与正式父门。

历史：[C06 M080-N80 定向补证](reconciliation-r04-c06-m080-n80.md)不重开；原版分别持有、分别清零，候选仅定位目标矩形属性写入，同职责入口及双矩形重置仍待证。

历史：[C07 M005-N05 定向补证](reconciliation-r04-c07-m005-n05.md)不重开。原版已核同字段的 `NewMixerDevice` 交接，候选只证同步转发本实例指针，未定位生产调用者或接收实现；正式验收仍待证。

[C07 N03](reconciliation-r04-c07-m003-n03.md) 的目标调用顺序及通知后持帧/完成合同仍待证。

[N04](reconciliation-r04-c07-m004-n04.md) 仍缺同职责候选媒体类型查询及关闭状态、输出与 HRESULT 的绑定，本地 Close 不替代；[N06](reconciliation-r04-c07-m006-n06.md)、[N07](reconciliation-r04-c07-m007-n07.md)、[N08](reconciliation-r04-c07-m008-n08.md)不重开。这些是局部待证，不阻塞独立小批；[R05 有限汇总](stage2-reconciliation-r05.md)不重领。

## 历史：R03/B01–B08 有限批级文档汇总已交付

<a id="r03-limited-summary-next"></a>
[R03 有限批级汇总](stage2-reconciliation-r03.md)已落盘并全文回读：**8/8 有限组、13 个互异物理 fileId、189 个既有定义键**（12＋7＋28＋16＋0＋9＋113＋4）。B05 九键只计 F085/B06，F047 模板和 F082 inline 各归物理 owner；声明、支持和转引不重计。本轮仅同步[计划的 R03 有限批级门](../../plans/m01-av/stage2-reconciliation.md#r03-limited-summary)，组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 新增均为 0。

M01 仍为 **51/51 有限组（1026 个既有键），组外 0 片/0 键**，Reviewed1026/known1026 不变。完整分母 Unknown / MethodInventoryIncomplete；不证明 85 个物理文件正式覆盖。B01–B08、R03、M01 及全 13 模块正式父门不动；E012/S002 正式支持闭包、I017 与 Balance/Rate 不开放。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

R03 交付时登记的后继已由独立分派完成，见上方 [R04 有限批级汇总](#r04-limited-summary-next)，不再调度。

<a id="b07-summary-next"></a>

## 历史：R03/B07 有限整组汇总（不再调度）

[B07 组账](reconciliation-r03-b07.md)将十二片的 113 个既有键（F080 九片 98 键、F081 S001 15 键，另两分类片不增键）由组外归入 B07；该轮有限组 +1、覆盖键净增 0。B07 Reviewed113/known113 不变。

## 历史：R08/F09–F13 有限既有文档对账完成

<a id="r08-next"></a>
[R08 有限汇总](stage2-reconciliation-r08.md)已落盘并全文回读：**5/5 有限组、7 个物理 fileId、26 个既有定义键，新增组外片 0。** F13 图内容保持 Opaque / NeedsEvidence，不填方法 0。此锚点仅保留历史引用，不再调度。

- [F09 短账](reconciliation-r08-f09.md)已落盘并全文回读：两物理文件、六个宏实例键，七配对声明不重计。

- [F10 短账](reconciliation-r08-f10.md)已落盘并全文回读：F066 七模板定义，七独立报告及真实框正反对应。

- [F11 短账](reconciliation-r08-f11.md)已落盘并全文回读：F069 五自由函数、四类内成员；F070 九声明不重计。

- [F12 短账](reconciliation-r08-f12.md)已落盘并全文回读：F071 三 inline、一模板，四配对声明不重计。

- [F13 短账](reconciliation-r08-f13.md)已落盘并全文回读：F052 身份和 S01 支持分类一致；独立 Opaque 门未勾。

## 历史：R07/F01–F08 有限既有文档对账完成

- F01 [短账](reconciliation-r07-f01.md)已落盘并全文回读：F004 六支持分类，0 既有定义键。

- F02 [短账](reconciliation-r07-f02.md)已落盘并全文回读：F005 六支持分类，0 既有定义键。

- F03 [短账](reconciliation-r07-f03.md)已落盘并全文回读：F028 四支持分类，0 既有定义键，生成 Unknown。

- F04 [短账](reconciliation-r07-f04.md)已落盘并全文回读：F008 两个 DBG 定义、F009 两配对声明去重；两专属报告及真实框正反对应。

- F05 [短账](reconciliation-r07-f05.md)已落盘并全文回读：F029–F030 四分类框、五数据支持 ID 去重，0 既有定义键。

- F06 [短账](reconciliation-r07-f06.md)已落盘并全文回读：F033 十纯虚、四自由声明与真实分类框对应，0 既有定义键。

- F07 [短账](reconciliation-r07-f07.md)已落盘并全文回读：F003 十三条直接包含、七支持 ID 与六真实分类框对应，0 既有定义键。

- F08 [短账](reconciliation-r07-f08.md)已落盘并全文回读：F048–F049 分别对账，S01–S09/D01、六真实分类框对应，宏模板及跨组实例去重，0 既有定义键。

<a id="r07-next"></a>
[R07 有限汇总](stage2-reconciliation-r07.md)已落盘并全文回读：**8/8 组、11 个物理 fileId、2 个既有定义键**；本轮 F07/F08 两组、三文件、0 键。此锚点仅保留历史引用，不再调度。

## 历史：R06/E01–E08 有限既有文档对账完成

[E01 短账](reconciliation-r06-e01.md)已落盘并全文回读：F014 六分配实例、八显式、114 NOTIMPL 实例逐键核五页库存、26 份报告的 128 个专属段及六页 128 个真实框；20 条仅声明单列。

[E02 短账](reconciliation-r06-e02.md)已落盘并全文回读：F017 12 显式、F018 9 宏实例对应 15 份报告/21 专属单元和 21 个真实框；12 配对声明不重计。

[E03 短账](reconciliation-r06-e03.md)已落盘并全文回读：F034 13 体、F035 3 COM 宏对应 7 份报告/16 专属段与 16 个真实框；F036 唯一键留 E04。累计 **32/51 组（825 键）＋B07 十二组外片（113 键）＝938 键**。M01 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。

[E04 短账](reconciliation-r06-e04.md)已全文回读，F036 唯一 inline 对应一库存行、一独立报告段和一真实框。累计 **33/51 组（826 键）＋B07 十二组外片（113 键）＝939 键**。

[E05 短账](reconciliation-r06-e05.md)已全文回读，9 显式＋6 宏对应 15 个专属报告单元和真实框。累计 **34/51 组（841 键）＋B07 十二组外片（113 键）＝954 键**。

[E06 短账](reconciliation-r06-e06.md)已全文回读，7 显式＋6 宏对应 13 个专属报告单元和真实框。累计 **35/51 组（854 键）＋B07 十二组外片（113 键）＝967 键**。

[E07 短账](reconciliation-r06-e07.md)已全文回读，F053 25 键与 25 个专属报告单元、真实框对应，F054 声明不重计。累计 **36/51 组（879 键）＋B07 十二组外片（113 键）＝992 键**。

[E08 短账](reconciliation-r06-e08.md)已全文回读，F055 六 inline 对应六专属段和六真实框。累计 **37/51 组（885 键）＋B07 十二组外片（113 键）＝998 键**。

<a id="r06-next"></a>
[R06 有限汇总](stage2-reconciliation-r06.md)已落盘并全文回读：8/8 组、13 个物理 fileId、225 个既有键；本轮 E04–E08 覆盖 60 键。M01 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete；余 14 组（含 B07），85 物理文件尚未全核。只完成有限子门，正式父门不动。E012/支持闭包与 Balance/Rate 不开放；四格 NotRun，Stage3GlobalLocked。

R06 交付时准备的 F01 入口已由上方 R07 动态账接续。

## 历史：R05/D01–D05 有限既有文档对账完成

- D01 [短账](reconciliation-r05-d01.md)已写入并全文回读；F012 八键逐项对八报告/八真实框，F013 声明去重。I001、WPP/包含/实际配置及候选双向闭包仍待证。

- D02 [短账](reconciliation-r05-d02.md)已写入并全文回读；F019 十二实体、F020 六宏实例对应十八专属报告和真实框。I002、实际 WPP/SDK/ABI 配置及双向候选闭包待证。

- D03 [短账](reconciliation-r05-d03.md)已写入并全文回读；24显式定义、12宏实例按36报告及真实框对账，五仅声明不计定义。S001–S005及I003仍待证。

- D04 [短账](reconciliation-r05-d04.md)已写入并全文回读；F037 十二显式、F038 九宏、21专属单元/真实框，四仅声明单列。S001–S005及I004仍待证。

- D05 [短账](reconciliation-r05-d05.md)已写入并全文回读：F076 52 显式、F077 3 inline＋9 宏实例逐键对三页库存、23 份报告的 64 个专属单元和 64 个真实框；52 条配对声明不重计。I005、S001–S005 和双向闭包仍是正式验收待证，不阻塞后续有限组。

[R05 有限汇总](stage2-reconciliation-r05.md)已落盘并全文回读：**5/5 组、147 键**。累计 **29/51 组（660 键）＋B07 十二组外片（113 键）＝773 键**；余 22 组（含 B07），85 物理文件尚未全核。M01 Reviewed1026/known1026 不变；完整分母 Unknown / MethodInventoryIncomplete。

仅新勾 D05 和 R05 有限子门；D05/R05、R03/R04、M01 及全 13 模块正式父门不变。E012/支持闭包与 Balance/Rate 不开放。x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。

<a id="r06-e01-next"></a>
### 历史：R05 交付时准备的 R06/E01 入口（不再调度）

仅对账 F014 `d3ddevicewrapper.h` 的既有文档。入口：[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)、[E 队列 E01](../../plans/m01-av/queue-e.md#L9)、[物理库存](../../inventory/m01-av/files-001.md#L25)、[类型/20 条仅声明/库存及框分页](../../inventory/m01-av/types-e01.md)、库存 [001](../../inventory/m01-av/methods-e01-001.md)/[002](../../inventory/m01-av/methods-e01-002.md)/[003](../../inventory/m01-av/methods-e01-003.md)/[004](../../inventory/m01-av/methods-e01-004.md)/[005](../../inventory/m01-av/methods-e01-005.md)，真实框 [001](../../checklists/m01-av/methods-e01-001.md)/[002](../../checklists/m01-av/methods-e01-002.md)/[003](../../checklists/m01-av/methods-e01-003.md)/[004](../../checklists/m01-av/methods-e01-004.md)/[005](../../checklists/m01-av/methods-e01-005.md)/[006](../../checklists/m01-av/methods-e01-006.md)，[E01 组父门](../../checklists/m01-av/checklist-002.md#L54)、[首份报告](M01-E01-M001-M005.md)至[末份报告](M01-E01-H793-H811.md)（中间报告由库存/框和本索引历史 E01 批次串接）。历史交付基线为 128 个已知 Reviewed 键（8 显式、114 NOTIMPL 宏、6 分配宏），不是本轮 R06 核验。按 owner/实例去重，M08 设备和 M11 宏仅引用；20 条仅声明不增方法键。后续只做 E01 有限账，不取 E02–E08、不重启历史首审。正式待证门单列，不把未轮到的后续任务当卡点。本轮未做 R06，下方均为历史。

## 历史 R04/C07 F025 EvrPresenter.inl 有限既有文档对账

[C07短账](reconciliation-r04-c07.md)已落盘并全文回读：F025 M001–M008 逐键核一页库存、八份专属报告和八个真实 Reviewed[x]，六向差集仅限既有文档为空；F024 八条配对声明仅回连 F025，F023 `ProcessSamplesData` 不迁入。N01–N08 仍 CandidateOnly / NeedsEvidence。

有限文档组+1、覆盖键+8、组外片+0，known/Reviewed/Confirmed/NotImplemented 均+0。累计 **24/51组（513键）＋B07十二组外片（113键）＝626键**；余27组含B07，85物理文件尚未全核。R04有限文档7/7；C07 Reviewed8/known8、M01 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。仅新勾[计划 C07 有限子门](../../plans/m01-av/stage2-reconciliation.md#L113)；C07整组、R04、B07/B08整组与R03、E012/支持闭包、M01及全13模块阶段二正式父门保持未勾。

**C07 正式验收待证（不阻塞有限文档队列）：M006-N06** 缺错误分类命中到候选软件设备选择的直接调用点、实际配置及返回 HRESULT 责任；只保留 C07/R04 验收缺口，不作为下一有限组的前置门。

**历史续接：R05/D01**（已交付，不再调度）。依[阶段二计划](../../plans/m01-av/stage2-reconciliation.md#L115)及[D 队列](../../plans/m01-av/queue-d.md#L8)，只核 F012 `CompositionNotifier.cpp` 与 F013 `CompositionNotifier.h` 的既有文档： [F012/F013 物理库存](../../inventory/m01-av/files-001.md)、[F012 M001–M008 方法库存](../../inventory/m01-av/methods-001.md)、[D01 真实签名框](../../checklists/m01-av/methods-d01.md)、[B001–B008 报告索引](#d01-existing-reports)及关联 [I001](../../issues/m01-av/M01-AV-I001.md)。F013 的配对声明只回连 F012；仅声明、宏/WPP、包含和实际配置、候选双向缺口单列待证，不新增定义键、不重审、不勾正式父门。不领取历史 B006，也不先做 D02–D05。正式静态审查或新增取证不在本导航授权内。

E012/支持闭包与 Balance/Rate 不开放。x86 Managed/x64 Managed/x86 Native/x64 Native 均 NotRun；Stage3GlobalLocked。未读改源码或候选正文、未构建测试或执行、未用终端脚本、未再次委派、未处理 artifacts。下方均为历史，不调度。

## 历史 R04/C06 EvrPresenter 有限文档定义、宏实例及头声明分类对账

[C06组账及S01–S07](reconciliation-r04-c06.md)已落盘并全文回读。F023 M001–M083、F024 M001–M011逐键核七页库存、86份报告94个专属证据单元及94个真实Reviewed[x]，六向差集仅限已核文档为空。83个配对声明、2项普通仅声明、4项禁复制及8项F025交叉声明不重复计数。M080–M083候选精确文件/行、实际生成/配置、支持消费者和候选双向闭包仍待证。

有限文档组+1、覆盖键+94、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。累计23/51组（505键）＋B07十二组外片（113键）＝618键；余28组含B07，85物理文件尚未全核。R04有限文档6/7组；C06 Reviewed94/known94、M01 Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。仅勾C06有限文档子门；C06整组、R04、B07/B08整组与R03、E012/支持闭包、M01及全13模块阶段二父验收保持未勾。

本段为 C06 交付时的历史快照；C07 已接续，当前计数和证据卡点见页首。

## 历史 R04/C05 SampleScheduler 有限文档定义、配对声明与仅声明支持对账

[C05短账](reconciliation-r04-c05.md)已落盘并全文回读。F056 M001–M023 逐键核三页库存、23份专属报告及三页23个真实Reviewed[x]，六向差集仅限已核文档为空；F057 23个配对声明回连F056，M024/M025仅声明另列，不重计。实际配置/生成、SampleQueue支持、候选双向闭包及23项N01仍待证。

有限文档组+1、覆盖键+23、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。累计22/51组（411键）＋B07十二组外片（113键）＝524键；余29组含B07，85物理文件尚未全核。R04有限文档5/7组；C05 Reviewed23/known23、M01 Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。仅新勾C05有限文档子门；C05整组、R04、B07/B08整组与R03、E012/支持闭包、M01及全13模块阶段二父验收保持未勾。

本段为C05交付时的历史快照；C06已接续，当前唯一入口和计数见页首。

## 历史 R04/C04 PresenterWrapper 有限文档定义与配对声明对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [C04短账](reconciliation-r04-c04.md)已落盘并全文回读。F050 M001–M013 逐键核两页库存、13份独立报告及两页13个真实Reviewed[x]，六向差集仅限既有文档为空。F051 13配对声明只回连F050，外部支持不增键；实际生成/配置、设备支持、双向候选闭包及N01仍待证。

有限文档组+1、覆盖键+13、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。累计21/51组（388键）＋B07十二组外片（113键）＝501键；余30组含B07，85物理文件尚未全核。C04 Reviewed13/known13、M01 Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。仅勾C04有限文档子门；C04整组、R04、B07/B08整组与R03、E012/支持闭包、M01及全13模块阶段二父验收仍未勾。

本段为C04历史快照，不再调度；当前任务与计数见页首。

## 历史 R04/C03 CFakePP 有限文档定义、配对声明与宏实例对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [C03组账与四片](reconciliation-r04-c03.md)已落盘并全文回读。F026 43显式体，F027 5手写inline、3 COM宏、6分配宏；四片15＋15＋13＋14逐键核四页库存、57份独立报告及57个真实Reviewed[x]。六向差集仅限既有文档为空；43条F027配对声明、前向声明及共享宏支持不增键。实际配置/生成、支持及候选双向闭包仍待证。

有限文档组+1、覆盖键+57、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。累计20/51组（375键）＋B07十二组外片（113键）＝488键；余31组含B07，85物理文件尚未全核。C03 Reviewed57/known57、M01 Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。仅勾C03有限文档子门；C03整组、R04、B07/B08整组与R03、E012/支持闭包、M01及全13模块阶段二父验收仍未勾。

本段为C03历史快照，不再调度；当前任务与计数见页首。

## 历史 R04/C02 EvrFilterWrapper 有限文档定义、配对声明与宏实例对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [C02短账](reconciliation-r04-c02.md)已落盘并全文回读。F021 拥有25个显式定义，F022:28 拥有6个宏 inline 实例；四页库存、七份报告31专属段、四页31个真实Reviewed[x]逐键反查，六向差集仅限既有文档为空。F022 25个配对声明回连F021，共享宏只作支持，不重计。报告各N项、实际配置/生成、支持与候选双向闭包仍待证。

有限文档组+1、覆盖键+31、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。累计19/51组（318键）＋B07十二片（113键）＝431键；余32组含B07，85物理文件尚未全核。C02 Reviewed31/known31、M01 Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。仅新勾C02有限文档子门；C02整组与R04、B07/B08整组与R03、E012/支持闭包、M01及全13模块阶段二父验收保持未勾。

本段为C02历史快照，不再调度；当前任务与计数见页首。

## 历史 R04/C01 ClockWrapper 有限文档定义与声明对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [C01短账](reconciliation-r04-c01.md)已落盘并全文回读。F010 是 M001–M028 唯一定义 owner；三页库存、12份报告28专属段与28真实Reviewed[x]逐键反查，六向差集仅限既有文档为空。F011 28配对声明、RenderClock纯虚与D001–D004不重计；I001、实际配置/生成/支持及候选双向闭包仍待证。

有限文档组+1、覆盖键+28、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。累计18/51组（287键）＋B07十二片（113键）＝400键；余33组含B07，85物理文件尚未全核。C01 Reviewed28/known28、M01 Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。仅新勾C01有限文档子门；C01整组与R04、B07/B08整组及R03、E012/支持闭包、M01与全13模块阶段二父验收保持未勾。

唯一下一候选待监督者单独分派：**R04/C02（F021 EvrFilterWrapper.cpp、F022 EvrFilterWrapper.h）有限既有文档定义、配对声明与宏实例对账**，精确范围和输入见[阶段二计划的R04/C02项](../../plans/m01-av/stage2-reconciliation.md)。本轮未执行C02，不开放C03–C07、E012/支持闭包验收或Balance/Rate。x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；Stage3GlobalLocked。未读改源码、未构建/测试/执行、未用终端或脚本、未再次委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B08 F082 四个 inline 有限文档定义对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [B08短账](reconciliation-r03-b08.md)已落盘并全文回读。M001–M004逐键核库存、一份报告四专属段及四行真实source/candidate Reviewed双勾，六向差集仅限文档为空；唯一owner F082/B08，F081四条声明及包含均不重计，WMPPlayState重载仍仅声明。I017与双向候选闭包仍NeedsEvidence。

有限文档组+1、覆盖键+4、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。累计17/51组（259键）＋B07十二片（113键）＝372键；余34组含B07，85物理文件尚未全核。B08 Reviewed4/known4、B07 Reviewed113/known113、M01 Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。仅新勾B08有限文档子门，四方法验收、E012/支持闭包验收、B07/B08整组、R03、M01及全13模块阶段二父门均未勾。

唯一下一候选待监督者单独分派：**R04/C01（F010 ClockWrapper.cpp、F011 ClockWrapper.h）有限既有文档定义与声明对账**，见[C01队列](../../plans/m01-av/queue-c.md#L8)；本轮不领取，不开放C02–C07、E012/支持闭包验收或Balance/Rate。x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；Stage3GlobalLocked。未读改源码、未构建/测试/执行、未用终端或脚本、未再次委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 S002 有限文档分类对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [S002短账](reconciliation-r03-b07-s002.md)已落盘并全文回读。DBG/DBG_CODE/DBG_ANALYSIS、WPP/tmh、TRACEF/IFC/RRETURN与生成/配置/实例按支持分类；S002支持验收仍未勾，I017及候选双向闭包仍NeedsEvidence。

独立片+1，组+0、覆盖键+0、known+0/Reviewed+0、Confirmed+0/NotImplemented+0。16/51组（255键），另有B07十二片113键（F080九片98＋F081 S001 15＋头声明配对片0＋S002 0），累计368键；余35组含B07，85物理文件尚未全核。B07 Reviewed113/known113、M01 Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾S002有限文档分类子门；方法验收、E012/支持闭包验收、B07整组、R03、M01及全13模块阶段二父门均未勾。

唯一下一候选待监督者单独分派：**R03/B08 F082四个inline的既有文档定义对账**，见[B08队列](../../plans/m01-av/queue-b.md#L17)及[F082库存](../../inventory/m01-av/methods-b08-001.md)；本轮不领取，不开放E012/支持闭包验收或Balance/Rate。x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；Stage3GlobalLocked。未读改源码、未构建/测试/执行、未用终端或脚本、未再次委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 E006–E008/E012 有限头声明与配对去重：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [独立短账](reconciliation-r03-b07-e006-e008-e012.md)已落盘并全文回读：F081 h:1–817既有文档中，98条配对声明回连F080，15个本地宏实例只沿S001计一次，4项仅声明及4项F082转引不计入B07定义。I017与候选双向闭包仍NeedsEvidence。

独立片+1、组+0、覆盖键+0、known+0/Reviewed+0、Confirmed+0/NotImplemented+0。16/51组（255键），另有B07十一片113键（F080九片98＋F081 S001 15＋本片0），累计368键；余35组含B07，85物理文件尚未全核。B07 Reviewed113/known113、M01 Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾本片有限子门；方法验收、E012/支持闭包验收、B07整组、R03、M01及全13模块阶段二父门均未勾。

唯一下一候选待监督者单独分派：**R03/B07 S002，DBG/WPP与生成/配置待证项的既有文档分类对账**，见[展开队列](../../plans/m01-av/b07-expansion-queue.md#L26)；本次未领取，不开放E012/支持闭包验收、B08或Balance/Rate。x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；Stage3GlobalLocked。未读改源码、未构建/测试/执行、未用终端或脚本、未委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 S001 有限文档宏实例对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [独立短账](reconciliation-r03-b07-s001.md)已落盘并全文回读：F081 `WmpStateEngine.h` h:49、52、746，M01-F081-M001–M015。010库存、三份报告15专属段、15行source/candidate双勾及I017逐键回连；六向差集仅限本片文档为空。模板与底层支持不重计；精确mapping Unknown，I017及双向闭包仍NeedsEvidence。

独立片+1、组+0、known+0/Reviewed+0、Confirmed+0/NotImplemented+0。16/51组（255键），另有B07十片113键（F080九片98＋F081 S001 15），累计368键；余35组含B07，85物理文件尚未全核。010页15/15、B07 113/113、M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾S001有限子门，未勾方法验收、B07整组、R03、M01及全13模块阶段二父门。

唯一下一候选待监督者单独分派：**R03/B07 E006–E008/E012，F081头声明与配对去重的既有文档对账**，从[展开队列](../../plans/m01-av/b07-expansion-queue.md#L18)及[头声明对账页](../../inventory/m01-av/b07-header-closure.md)开始；本次未领取，不开放E012/支持闭包验收、B08或Balance/Rate。Stage3GlobalLocked；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun。未读改源码、未构建/测试/执行、未用终端或脚本、未委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 E005-05/E009–E011 有限文档定义对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [独立短账](reconciliation-r03-b07-e005-05.md)已落盘并全文回读：F080 `wmpstateengine.cpp` cpp4129–4648（EOF 4650）、M01-F080-M082–M098。逐键核十七个唯一定义、九份报告十七专属段及十七个真实Reviewed[x]并反查；六向差集仅限本片文档为空。F081配对声明不计定义，I017仍NeedsEvidence，实际配置/生成/支持及候选双向闭包未证。

本次独立片+1、组+0、known+0/Reviewed+0，Confirmed与NotImplemented均新增0。16/51组（255键），另有B07 F080九片98键（12+20+3+2+10+11+13+10+17），累计353键；余35组含B07，85物理文件尚未全核。M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾E005-05/E009–E011有限子门，未作B07有限整组汇总；方法验收、B07整组、R03、M01及全13模块阶段二父门仍未勾。

唯一下一待监督者单独分派：**R03/B07 S001，F081 `WmpStateEngine.h` h:49、52、746，M01-F081-M001–M015**，仅限010页15个本地宏实例的既有文档对账，本次未领取；E012/支持闭包验收、B08及Balance/Rate不自动开放。Stage3GlobalLocked及严格合同保持；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；未读改源码、未构建/测试/运行、未用终端或脚本、未委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 E005-04 有限文档定义对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [E005-04独立短账](reconciliation-r03-b07-e005-04.md)已落盘并全文回读：F080 `wmpstateengine.cpp` cpp3431–4117、M01-F080-M072–M081。逐键核对十个唯一定义、十份报告十专属段及十个真实Reviewed[x]并反查；六向差集仅限本片文档为空。F081配对声明不计定义，I017仍NeedsEvidence，实际配置/生成/支持和候选双向闭包未证。

本次独立片+1、组+0、known+0/Reviewed+0，Confirmed与NotImplemented均新增0。16/51组（255键），另有B07 E001–E005-04八片81键（12+20+3+2+10+11+13+10），累计336键；余35组含B07，85物理文件尚未全核。M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾E005-04有限子门，未作B07有限整组汇总；方法验收、B07整组、R03、M01及全13模块阶段二父门仍未勾。

唯一下一待监督者单独分派：**R03/B07 E005-05/E009–E011，F080 cpp4129–4648（EOF 4650）、M01-F080-M082–M098**，仅限009页17键既有文档定义对账，本次未领取。F081定义/宏、B08及Balance/Rate不开放。Stage3GlobalLocked及严格合同保持；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；未读改源码、未构建/测试/运行、未用终端或脚本、未委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 E005-03 有限文档定义对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [E005-03独立短账](reconciliation-r03-b07-e005-03.md)已落盘并全文回读：F080 `wmpstateengine.cpp` cpp2830–3418、M01-F080-M059–M071。逐键核对十三个唯一定义、三份报告十三专属段及十三个真实Reviewed[x]并反查；六向差集仅限本片文档为空。F081配对声明不计定义，I017仍NeedsEvidence，实际配置/生成/支持和候选双向闭包未证。

本次独立片+1、组+0、known+0/Reviewed+0，Confirmed与NotImplemented均新增0。16/51组（255键），另有B07 E001–E005-03七片71键（12+20+3+2+10+11+13），累计326键；余35组含B07，85物理文件尚未全核。M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾E005-03有限子门，未作B07有限整组汇总；方法验收、B07整组、R03、M01及全13模块阶段二父门仍未勾。

唯一下一待监督者单独分派：**R03/B07 E005-04，F080 cpp3431–4117、M01-F080-M072–M081**，仅限既有文档定义对账，本次未领取。后续片、F081定义/宏、B08及Balance/Rate不开放。Stage3GlobalLocked及严格合同保持；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；未读改源码、未构建/测试/运行、未用终端或脚本、未委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 E005-02 有限文档定义对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [E005-02独立短账](reconciliation-r03-b07-e005-02.md)已落盘并全文回读：F080 `wmpstateengine.cpp` cpp2138–2819、M01-F080-M048–M058。逐键核对十一唯一定义、三份报告十一专属段及十一个真实Reviewed[x]并反查；六向差集仅限本片文档为空。F081配对声明不计定义，I017仍NeedsEvidence，实际配置/生成/支持和候选双向闭包未证。

本次独立片+1、组+0、known+0/Reviewed+0，Confirmed与NotImplemented均新增0。16/51组（255键），另有B07 E001–E005-02六片58键（12+20+3+2+10+11），累计313键；余35组含B07，85物理文件尚未全核。M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾E005-02有限子门，未作B07有限整组汇总；方法验收、B07整组、R03、M01及全13模块阶段二父门仍未勾。

唯一下一待监督者单独分派：**R03/B07 E005-03，F080 cpp2830–3418、M01-F080-M059–M071**，仅限既有文档定义对账，本次未领取。后续片、F081定义/宏、B08及Balance/Rate不开放。Stage3GlobalLocked及严格合同保持；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；未读改源码、未构建/测试/运行、未用终端或脚本、未委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 E005-01 有限文档定义对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [E005-01独立短账](reconciliation-r03-b07-e005-01.md)已落盘并全文回读：F080 `wmpstateengine.cpp` cpp1295–2125、M01-F080-M038–M047。逐键核对十个唯一定义、八份报告十个专属段及十个真实Reviewed[x]并反查；六向差集仅限本片文档为空。F081配对声明不计定义，I017仍NeedsEvidence，实际配置/生成/支持和候选双向闭包未证。

本次独立片+1、组+0、known+0/Reviewed+0，Confirmed与NotImplemented均新增0。16/51组（255键），另有B07 E001–E005-01五片47键（12+20+3+2+10），累计302键；余35组含B07，85物理文件尚未全核。M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾E005-01有限子门，未作B07有限整组汇总；方法验收、B07整组、R03、M01及全13模块阶段二父门仍未勾。

唯一下一待监督者单独分派：**R03/B07 E005-02，F080 cpp2138–2819、M01-F080-M048–M058**，仅限既有文档定义对账，本次未领取。F081定义/宏、B08及Balance/Rate不开放。Stage3GlobalLocked及严格合同保持；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；未读改源码、未构建/测试/运行、未用终端或脚本、未委派、未处理artifacts。下方旧“下一”均为历史，不调度。

## 历史 R03/B07 E004 有限文档定义对账：M01 Reviewed1026/known1026不变

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [E001](reconciliation-r03-b07-e001.md) · [E002](reconciliation-r03-b07-e002.md) · [E003](reconciliation-r03-b07-e003.md) · [E004独立短账](reconciliation-r03-b07-e004.md)。E004已落盘并全文回读：F080 `wmpstateengine.cpp` cpp1255–1290 的M01-F080-M036–M037，两个唯一库存键、两份报告各一专属段、两个真实Reviewed[x]逐键核对并反查；六向差集仅限本片既有文档为空。物理归属F080/B07，F081配对声明不计定义。I017及配置/生成与候选双向闭包仍待证，Confirmed新增0、NotImplemented新增0。

本次独立片+1、组+0、known+0/Reviewed+0。已交付16/51组（255键），另有B07 E001–E004四片37键（12+20+3+2），有限账合计292键；余35组含B07，不宣称覆盖85物理文件。M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。只新勾E004有限子门；方法验收、B07整组、R03、M01及全13模块阶段二父门仍未勾。Stage3GlobalLocked及严格合同保持；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；未读改源码、未构建/测试/运行、未用终端或脚本、未委派、未处理artifacts。

唯一下一待单独领取：**R03/B07 E005-01，F080 cpp1295–2125，M01-F080-M038–M047**，仅做有限既有文档定义对账，本次未执行。后续片、F081定义/宏、B08及Balance/Rate不自动开放。下方旧“下一”均为历史，不调度。

## 历史 R03/B06 有限文档定义对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [B06 F085定义短账](reconciliation-r03-b06.md)。F085 WmpStateEngineProxy.inl M001–M009逐键核两页库存、四报告九专属段及九真实Reviewed[x]并反查，六向差集仅限已读文档为空。九键唯一owner F085/B06，计入有限账一次；B05仅转引，计入0。宏/生成、实际配置、实例与候选双向闭包待证；I016仍NeedsEvidence、验收待证、Confirmed0、NotImplemented0。

短账52行已全文回读。有限账15→16组、246→255键，51组余36→35；不宣称覆盖85物理文件。新增known0/Reviewed0，F085既有9/9、M01局部1026/1026不变；完整分母Unknown / MethodInventoryIncomplete。只勾B06有限子门；B05/B06完整验收、R03、M01及全13模块阶段二父门仍未勾。Stage3GlobalLocked保持；x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun。只做文档，不读改源码、不构建/测试/运行、不委派、不处理artifacts；严格合同不变。

B06交付时的历史续接为 **R03/B07首片 · F080 `wmpstateengine.cpp` E001（M01-F080-M001–M012）有限既有文档定义对账**，现已交付，见上方当前段。F080其余键、F081定义/宏、B08及Balance/Rate不在续接范围，下方旧“下一”均为历史，不调度。

## 历史 R03/B05 有限文档声明/支持对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [B05声明与支持短账](reconciliation-r03-b05.md)。F083为precomp/MtDefine支持，生成范围Unknown、不判零；F084七成员及两自由函数模板声明逐一回连F085/B06 M001–M009。九键逐项核两页库存、四报告九专属段及九真实Reviewed[x]并反查，六向差集仅在已读文档中为空。九键唯一owner仍F085/B06，B05只转引、不重计。I016全文已核，仍NeedsEvidence、验收待证、Confirmed0、NotImplemented0；差异和支持缺证见短账，不补证不修复。

短账59行已全文回读。有限账14→15组，计入246→246键，51组余37→36；85物理文件不宣称全覆盖。新增known0/Reviewed0，M01局部1026/1026不变，完整分母Unknown / MethodInventoryIncomplete；F085既有9/9不变。只勾B05有限子门，B05完整验收、B06、R03、M01及全13模块阶段二父门保持未勾。

唯一下一R03/B06有限既有文档定义对账：F085 WmpStateEngineProxy.inl，沿用九键、四报告、真实框和状态，在独立B06短账按物理owner对账，精确输入及交付见阶段二计划。B05转引不代替B06交付，本次未执行B06；下方旧“下一”均为历史，不调度。Balance/Rate不在本批，Stage3GlobalLocked保持。x86 Managed/x64 Managed/x86 Native/x64 Native均NotRun；不读改源码、不运行、不委派、不处理artifacts，严格合同不变。

## 历史 R03/B04 有限文档覆盖对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [十六显式定义有限账](reconciliation-r03-b04.md)。F067 UpdateState.cpp M001–M016完整签名/default/owner逐键核两页库存Reviewed、十报告十六专属段及十六真实Reviewed[x]并反查；D/R/C六向差集为空仅限已读文档。F068十六声明去重，DECLARE_COM_BASE与DECLARE_METERHEAP_CLEAR生成范围NeedsEvidence、不判零不自动增键，Optional模板owner仍F047。I015全文已核，仍NeedsEvidence、验收待证、Confirmed0、NotImplemented0。

十四组有限账246键（230+16），51组余37组；85物理文件不宣称全覆盖。本次新增known0/Reviewed0，B04仍16/16，M01局部1026/1026不变，完整分母Unknown / MethodInventoryIncomplete。Q01–Q03历史摘要/I015尾文/支持行域差异及E01–E05初始化/输入量化/刷新票号/所有权/配置候选闭包缺证见短账；只登记，不补证不修复。仅B04有限子门已勾，B04完整验收、R03、M01与全13模块父门均不勾。

唯一下一R03/B05既有文档声明/支持对账：F083 WmpStateEngineProxy.cpp、F084 WmpStateEngineProxy.h，跨引用F085/B06 M001–M009九模板键，唯一owner仍F085/B06，B05不重计且不提前完成B06。精确输入：inventory/m01-av/methods-b05.md、methods-b05-002.md、types-b05.md；checklists/m01-av/methods-b05.md；plans/m01-av/queue-b.md；四报告M01-B05-M001.md、M01-B05-M002.md、M01-B06-M003-M005.md、M01-B06-M006-M009.md及经报告链接完整读取I016关联文档。库存/类型/框入口与报告文件名已核，报告正文/九专属段/I016未核。交付reviews/m01-av/reconciliation-r03-b05.md，逐键/声明核签名、模板条件、owner、报告专属段和真实框，列六向差集、宏生成/实例/跨B05/B06去重及缺证；全文回读并最小同步本索引/计划/current，只勾B05有限子门，不增known/Reviewed。

“Balance 优先”是错误，阶段二优先，修复属于阶段三；Stage3GlobalLocked保持。B04短账91行已全文分段回读，修改入口写后回读。x86 managed/x64 managed/x86 native/x64 native均NotRun。不读源码、不重审、不修复、不委派、不运行终端/shell/脚本或构建测试发布，不整理/清理/盘点artifacts、不改输出配置。以下旧“下一”均为历史，不调度。

## 历史 R03/B03 有限文档覆盖对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [二十八定义有限账](reconciliation-r03-b03.md)。F058 SharedState.cpp M001–M028逐键核完整签名/default条件/物理owner、两页库存Reviewed、十一报告28专属段及28真实Reviewed[x]并反查；D/R/C六向差集为空仅限已读文档。F059二十八声明/支持去重，Optional模板owner仍F047。I013已全文核读，仍NeedsEvidence、验收待证、Confirmed0、NotImplemented0；M001自身未决不倒造I013链接。

十三组有限账230键（202+28），51组余38组未核，85物理文件不宣称全覆盖；新增known0/Reviewed0，B03仍28/28，M01局部1026/1026不变，完整分母Unknown / MethodInventoryIncomplete。Q01–Q03历史摘要/I013尾文/候选行域差异及E01–E05初始化、缓存/超时/输入域、发布寿命、配置与候选双向闭包不足详见短账，不补证不修复。仅B03有限子门已勾，B03完整验收、R03、M01及全13模块第二阶段父门不勾。

唯一下一R03/B04有限既有文档对账：F067 UpdateState.cpp M001–M016十六既有显式定义，F068 UpdateState.h配对声明/支持；DECLARE_COM_BASE与DECLARE_METERHEAP_CLEAR生成范围NeedsEvidence，不假定零，Optional owner仍F047。精确输入：inventory/m01-av/methods-b04.md、methods-b04-002.md、types-b04.md；checklists/m01-av/methods-b04.md；十报告M01-B04-M001.md、M01-B04-M002.md、M01-B04-M003.md、M01-B04-M004-M005.md、M01-B04-M006-M009.md、M01-B04-M010.md、M01-B04-M011.md、M01-B04-M012.md、M01-B04-M013.md、M01-B04-M014-M016.md及经报告链接读取的I015关联入口。仅已核队列/类型/库存键与链接、报告文件名，报告正文/真实框/I015未核。交付reconciliation-r03-b04.md，逐键核16专属段/真实框、六向差集与声明/宏/外部模板去重、不足，全文回读并最小同步本索引/计划/current；不增known/Reviewed。

“Balance 优先”是错误，阶段二优先，修复属于阶段三；Stage3GlobalLocked保持。短账96行已全文回读，本索引/计划/current修改后回读；四格x86 managed/x64 managed/x86 native/x64 native均NotRun。不读源码、不重审、不修复、不委派、不执行终端/shell/脚本或构建/测试/发布/运行，不整理/清理/盘点artifacts、不改输出配置。以下旧“下一”仅历史，不调度。

## 历史 R03/B02 有限文档覆盖对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [七模板键有限账](reconciliation-r03-b02.md)。F047 playerstate.inl M001–M007逐键核完整签名、条件、物理owner、两页库存Reviewed、三报告七专属段与七真实Reviewed[x]并反查；D/R/C六向差集均为空，仅限已读文档。默认构造K/else两配置体承载于同一M001，七键/八物理体不重复计数；F046声明/包含支持与B01十二定义去重。I014已经报告链接全文核读，仍NeedsEvidence、验收待证、Confirmed0、NotImplemented0。

十二组有限账202键（195+7），51组余39组未核，85物理文件不宣称全覆盖；本次新增known0/Reviewed0，B02仍7/7，M01局部1026/1026不变，完整分母Unknown / MethodInventoryIncomplete。Q01历史摘要、Q02 I014旧owner尾文、Q03原复合父支持框未勾及E01–E04初始化/调用/状态层/配置/候选双向闭包不足逐项登记于短账，不补证、不修复。仅B02有限子门已勾，B02完整验收、R03、M01及全13模块第二阶段父门不勾。

唯一下一R03/B03有限既有文档对账：F058 SharedState.cpp M001–M028共28定义，F059 SharedState.h配对声明/支持，外部Optional模板owner仍F047。输入inventory/m01-av/methods-b03.md、methods-b03-002.md、types-b03.md，checklists/m01-av/methods-b03.md，十一报告M01-B03-M001.md、M01-B03-M002-M006.md、M01-B03-M007-M011.md、M01-B03-M012-M016.md、M01-B03-M017.md至M01-B03-M021.md、M01-B03-M022-M026.md、M01-B03-M027-M028.md及经报告定位的I013关联入口。仅库存/类型/队列入口及报告链接已核，正文/真实框/关联问题本批未核。交付reconciliation-r03-b03.md，逐键核28专属段/真实框、双向差集及去重，全文回读并最小同步本索引/计划/current；不增known/Reviewed。

“Balance 优先”是错误，优先完成阶段二，修复属于阶段三；Stage3GlobalLocked不解除，不子委派。本轮只读文档并落盘回读，无源码读取/修改、构建/测试/发布/运行、终端/shell/脚本或沙箱；不整理/清理/盘点artifacts，不改输出配置。x86 managed、x64 managed、x86 native、x64 native均NotRun。以下旧“下一”均为历史，不调度。

## 历史 R03/B01 有限文档覆盖对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [本轮十二定义短账](reconciliation-r03-b01.md)。F045 playerstate.cpp M001–M012（含三个自由函数），已逐键核完整签名、default条件、物理owner、两页库存Reviewed、8报告12专属证据段及12真实Reviewed[x]并反查。D/R/C六个方向差集均为空，仅限已读文档集合；F046十二配对声明及两个private复制/赋值仅声明不增定义，F047七模板键/八物理体归B02，不混入12。B01仍12/12，本轮新增known0/Reviewed0；M01局部1026/1026，绝非全项目分母，完整分母Unknown / MethodInventoryIncomplete。

十一组有限账195键（此前十组183+本组12），51组余40组未核，85物理文件不宣称全覆盖。Q01物理登记NE/P/待建、Q02历史330/342等时点摘要、Q03支持完整体/上下文行域差异、Q04日志宏文本及配置未证，均精确登记于短账；E01–E04所有权、状态层、诊断/比较输入域及支持/实际配置/候选双向闭包仍Pending / Unknown / NeedsEvidence。只登记，不读源码补证、不修复、不确认缺陷或缺实现。仅B01有限子门已勾，B01完整验收、R03及M01/全13模块第二阶段父门不勾。

唯一下一由监督者串行分派R03/B02有限既有文档对账：F047 playerstate.inl M001–M007七模板键/八物理体，默认构造两配置体；F046声明/包含支持跨B01去重。输入inventory的methods-b02.md、methods-b02-002.md、types-b02.md，checklists/m01-av/methods-b02.md，三报告M01-B02-M001.md、M01-B02-M002-M004.md、M01-B02-M005-M007.md及由报告定位的I014关联入口；逐键核报告专属段/真实框并双向差集。仅库存/类型入口及报告文件名已核，报告正文/真实框/I014未核；交付reconciliation-r03-b02.md并全文回读、同步本节与计划，不增known/Reviewed。下方所有历史“下一”不调度。

用户明确纠正：“Balance 优先”是错误，优先完成阶段二，修复是阶段三的事情；Balance/Rate核实或修复授权路线不得抢占。Stage3GlobalLocked保持，全部13模块阶段二全完且另获授权前不修复。唯一执行者不子委派，监督者只读文档；本轮源码读取/修改、构建/测试/发布/运行、终端/shell/脚本、沙箱均0，不整理/清理/盘点artifacts、不改输出配置。x86 managed、x64 managed、x86 native、x64 native全部NotRun。新增短账已全文回读；本节、计划及current最小导航修改落盘回读。后续获授权沙箱仅显式回Results或TestResults。

## 历史 R02/A10 有限文档覆盖对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [既有A09有限账](reconciliation-r02-a09.md) · [本轮A10有限账](reconciliation-r02-a10.md)。CWmpPlayer：F078 WmpPlayer.cpp M001–M029、F079 WmpPlayer.h M001–M009，逐键核三页库存Reviewed、24报告38独立段及38真实Reviewed[x]并反查owner/完整签名。报告M030–M038回连F079九键，声明与定义、共享宏模板与本类实例分别去重；CLEAR不是A09 ALLOC。仅已读文档键差集为空，不代表原体/候选证据充分或全域闭包。A10保持38/38，本轮新增known0/Reviewed0；M01局部1026/1026，完整分母Unknown / MethodInventoryIncomplete。

R01五组及R02五组合计十组有限账183方法/配置键（59+14+26+24+22+38），51组余41组未核；R02有限124键不等于完整批验收，85物理文件不宣称全覆盖。既有九组145键沿交付登记核算，不重做A07/A08/A09。A10 Q01物理NE/P/待建陈旧、Q02历史摘要及I013尾文状态冲突、Q03刷新支持完整体218–297与218–289冲突、Q04 Open库存144–188与报告完整声明/体134–188口径待补，精确登记于A10短账留第三阶段，不修复。I013仍NeedsEvidence、验收待证、Confirmed0、NotImplemented0；支持/生成/实际配置与候选双向闭包Pending / Unknown。仅A10有限子门已勾，S01–S05、A10及R01/R02完整父门、M01/全13模块第二阶段父门均不勾。

唯一下一待监督者串行分派R03/B01有限既有文档对账：F045 core/av/playerstate.cpp M001–M012，共12定义（含自由函数）；F046 playerstate.h配对声明/支持。入口inventory/m01-av/methods-b01.md、methods-b01-002.md、types-b01.md及checklists同名两方法页；8份报告M01-B01-M001.md至M007.md与M01-B01-M008-M012.md，交付reconciliation-r03-b01.md并同步本节/计划。仅下一入口及报告文件名已核，报告正文/真实框尚未核；F047七inline归B02，F046两个private复制/赋值仅声明，不并入12定义。以下历史“下一”不作当前调度，不重新展开源码。

第二阶段尽快推进，问题登记留第三阶段；Balance/Rate不抢占，不子委派、不扩审。Stage3GlobalLocked至全部13模块第二阶段全完且另获授权。x86 managed、x64 managed、x86 native、x64 native均NotRun；本轮只读相关文档并落账，无源码读取/修改、构建/测试/发布、终端脚本、运行、沙箱、artifacts整理、输出配置改动或current导航重复。全部本次变更及计划完整父门区已回读。

## 历史 R02/A09 有限文档覆盖对账：M01 Reviewed1026/known1026不变

[唯一对账计划](../../plans/m01-av/stage2-reconciliation.md) · [既有A08有限账](reconciliation-r02-a08.md) · [本轮A09有限账](reconciliation-r02-a09.md)。A09 DummySurfaceRenderer：F015十三显式定义、F016九宏实例，逐真实methodId核两页库存Reviewed、16报告22独立段及22真实[x]并反查owner/签名。P2–P11按完整签名/位置回连，报告批号不当methodId；声明与定义、外部模板与本类实例去重，ALLOC不是CLEAR。有限文档集合键差集为空不代表证据齐全，Create仅摘要证据缺口单列。A09保持22/22，本轮新增known0/Reviewed0；M01局部1026/1026，完整分母Unknown / MethodInventoryIncomplete，绝非源码重审或完整替换验收完成。

R01五组及R02/A06–A09合计九组有限账，145方法/配置键（59+14+26+24+22）；51组尚余42组未核，85文件未宣称全覆盖。既有八组123键按计划/索引交付登记核算，不重新调查A07/A08。A09 Q01物理登记NE/P/待建、Q02历史摘要及I012尾文与宏已完成状态冲突、Q03 Create摘要缺原失败输出/引用及候选精确锚点、Q04 P2–P11未显写完整methodId均精确登记于新账，仅登记留第三阶段。I010/I011/I012仍NeedsEvidence、Confirmed0，实际配置/支持/宏生成、原→候选及候选→原闭包Pending / Unknown。A09仅有限子门已勾，S01–S05及完整支持验收、R01/R02完整父门、M01及全13模块阶段二父门均不勾。

唯一下一待监督者串行分派R02/A10有限既有文档对账：CWmpPlayer，F078 WmpPlayer.cpp M001–M029、F079 WmpPlayer.h M001–M009，共38既有键。入口inventory/checklists的methods-a10.md、methods-a10-002.md、methods-a10-003.md及inventory/types-a10.md；24份既有报告和I013关联入口，精确报告文件/路径见A09账末段。宏报告M030–M038需回连F079 M001–M009，不能把批号当methodId。仅入口/文件名及局部范围已核，全部报告内容/真实框未核；交付reconciliation-r02-a10.md并同步本节/计划，不将静态38/38冒充R02完整验收。以下所有历史“下一”不作调度。

用户最新要求：第二阶段尽快推进，遇到问题如实登记留第三阶段修复；不继续Balance/Rate核实或修复授权路线，不子委派、不自行并行。Stage3GlobalLocked至全部13模块阶段二全完且另获授权，不修复、不推等价或缺实现。本轮x86 managed、x64 managed、x86 native、x64 native全部NotRun（纯文档无需运行）；无源码读取/修改、构建/测试/发布、终端脚本或artifacts操作。两个current入口仅导航到本节与计划，不复制动态计数。

## 历史 F08 文档收尾：M01 Reviewed1026/known1026不变

本轮只读取既有文档，实际核对[F08独立支持报告](M01-F08-support.md)、[唯一库存](../../inventory/m01-av/support-f08.md)、[真实分类框](../../checklists/m01-av/support-f08.md)，不新读源码、不新增行为审查。两文件分别全文证据：F048 cpp本地独立体0；F049 hpp62 include、4对象宏、1条无体声明、0独立具名body。NOTIMPL_METHOD宏模板含执行文本，既有实例沿使用owner去重，本轮known/定义Reviewed新增均0。

F01–F08有限分类完成≠支持验收或问题验收关闭。DeleteMediaType声明owner/消费者、INITGUID及.c包含/宏生成/实际SDK/PCH/编译链接配置、原→候选与候选→原缺口分别Pending / NeedsEvidence；F13图内容/嵌入可执行性独立Opaque。所有组/M01/全13模块第二阶段父门保持未勾；完整分母Unknown / MethodInventoryIncomplete，CandidateOnly / NeedsEvidence，Confirmed0，x86/x64/托管NotRun。

既有F08收尾已同步[总框003](../../checklists/m01-av/checklist-003.md)、[remaining](../../plans/m01-av/stage2-remaining.md)、[expansion](../../plans/m01-av/stage2-remaining-expansion.md)、[evidence](../../plans/m01-av/stage2-remaining-evidence.md)及模块入口。当前按[覆盖对账复选框计划](../../plans/m01-av/stage2-reconciliation.md)实际交付并全文回读R01五组有限账：[A01](reconciliation-r01-a01.md)、[A02](reconciliation-r01-a02.md)、[A03](reconciliation-r01-a03.md)、[A04](reconciliation-r01-a04.md)、[A05](reconciliation-r01-a05.md)。本次主交付A03六定义、A04两inline、A05四显式定义/五配置键，共13键，逐项核唯一库存→完整报告专属段→真实Reviewed框并反查；A03/A04声明去重，A05 R/D互斥非同时实现。新增known0/Reviewed0，M01仍1026/1026。各项candidate未证、source支持不足、physical inventory NE/P/待建陈旧差异独立Pending，不以报告存在或有限空差集冒充证据齐全。

唯一下一R02：A06–A10，仅既有文档有限对账，不读取源码/候选正文、不新增方法审查。R01五项有限子门满足，有限汇总门已勾；R01完整父门（整批完整报告及支持/配置/候选验收）仍未满足，所有组完整验收、M01/全13模块阶段二父门仍未勾，不声称51组/85文件已核。I006/I007/I008/I009及其他NeedsEvidence保持原状；有限对账完成≠阶段二完成。动态累计与唯一调度只在本节维护，以下历史下一项不作当前调度。

无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段全完且另获授权，不修复、不推等价、不等价或缺实现。

## 历史 F06 末登记：M01 Reviewed1026/known1026不变

已实际读取F06 [types](../../inventory/m01-av/types-f06.md)、[14项精确签名库存](../../inventory/m01-av/methods-f06.md)及[独立支持报告](M01-F06-support.md)，补建并立即回读[真实声明分类子框](../../checklists/m01-av/methods-f06.md)。10纯虚+4自由声明、0本地函数体；声明处置不是Reviewed定义，既有实现owner不重计。F05沿既有支持报告分类记录转引，不新增方法。本次known0/定义Reviewed0；有限分类完成不是支持/配置/候选映射或父验收。下一真实范围F07 / M01-F003 av.h，F08 precomp.cpp/precomp.hpp独立待展开；不猜范围。完整分母Unknown / MethodInventoryIncomplete，候选CandidateOnly / NeedsEvidence，Confirmed0，所有父验收未勾。NotRun；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价、不等价或缺实现。

## 历史 F04 末入口同步：M01 Reviewed1026/known1026，F04 Reviewed2/known2

本轮全文核回读[F04支持报告](M01-F04-support.md)、[M001](M01-F04-M001.md)、[M002](M01-F04-M002.md)、[真实框](../../checklists/m01-av/methods-f04.md)及[唯一库存](../../inventory/m01-av/methods-f04.md)：两个DBG定义均已Reviewed，显式NotReviewed0。既有F04相对F12唯一增量为known2/Reviewed2，本次只补入口，新增known0/Reviewed0，不重复计数。F01–F03支持分类已登记，不等于配置/生成/映射验收通过；F04宏生成实体仍Unknown。

真实剩余及调度见[余项总览](../../plans/m01-av/stage2-remaining.md)与[展开队列](../../plans/m01-av/stage2-remaining-expansion.md)，下一F05 / F029 globals.cpp、F030 globals.h，仅支持/声明/定义分类，有真实方法先列NotReviewed，不自动行为审查。候选CandidateOnly / NeedsEvidence，Confirmed0；所有父验收Unknown未勾，完整分母Unknown / MethodInventoryIncomplete。NotRun；Stage3GlobalLocked至全部13模块第二阶段完成且另获授权，不修复、不推等价或不等价。以下均历史，不作当前计数或调度。

## 历史 F12 末登记：M01 Reviewed1024/known1024，F12 Reviewed4/known4

本次逐份全文回读既有[M001](M01-F12-M001.md)、[M002](M01-F12-M002.md)、[M003](M01-F12-M003.md)、[M004](M01-F12-M004.md)，核实[四真实框](../../checklists/m01-av/methods-f12.md)、[唯一库存](../../inventory/m01-av/methods-f12-001.md)及[目录](../../inventory/m01-av/methods-f12.md)一致为Reviewed4/known4、NotReviewed0。补齐[types四报告链接](../../inventory/m01-av/types-f12.md)，实际写后全文回读。本次仅补登记前序四定义：全局known和Reviewed由1020各唯一增加4至1024；不再次审查，不重复计数。F11维持9/9。

mapping=CandidateOnly / NeedsEvidence；F12-N01–N04均NeedsEvidence，Confirmed0。支持/SDK/实际配置/模板实例/声明闭包及父验收Unknown未勾；完整分母Unknown / MethodInventoryIncomplete，known1024不是完整覆盖率。不推等价、不等价或缺实现。

F13 / M01-F052 refdiagram.vsd已登记[Opaque支持处置](M01-F13-support.md)及[独立支持框](../../checklists/m01-av/support-f13.md)：仅物理身份/支持分类完成，图内容、嵌入可执行性、来源与配置消费者仍Opaque / NeedsEvidence，父验收未勾；不预设方法0，不新增定义Reviewed。真实剩余见[stage2-remaining](../../plans/m01-av/stage2-remaining.md)及[8组/11文件展开队列](../../plans/m01-av/stage2-remaining-expansion.md)，唯一下一为F01 / M01-F004 av.targets有限支持合同分类。Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理。本段写后实际回读；以下为历史，不作当前计数。

## 历史 F11 末四报告落盘登记：M01 Reviewed1020/known1020，F11 Reviewed9/known9

本次仅核对M006–M009真实完整签名、source完整本体及必要调用/candidate有限局部，实际写入四份独立shortreport并各自立即全文回读：[M006](M01-F11-M006.md)、[M007](M01-F11-M007.md)、[M008](M01-F11-M008.md)、[M009](M01-F11-M009.md)。source为util.cpp137–202、util.h55–67及必要调用core/hw/d3ddevice.cpp6520–6526；candidate限Direct3D9Factory.cs237–275引用helper、MediaFoundationSample.cs614–690样本转换及MediaFoundationReaderCallback.cs95–150回调局部，精确证据及待证边界见各报告，不继续候选调查。

四报告全文回读后，实际勾选[真实框M006–M009](../../checklists/m01-av/methods-f11.md)，同步[唯一库存](../../inventory/m01-av/methods-f11-001.md)、[完整目录](../../inventory/m01-av/methods-f11.md)及[types九报告链接](../../inventory/m01-av/types-f11.md)，上述四份登记文档各自写后立即全文回读。本索引为第五份同步文档，写后立即读取全部新增当前段；无关历史不重审。前五不重计，Reviewed唯一增量4：1016→1020；known1020不变；F11 Reviewed9/known9，NotReviewed0。known仅已展开局部，不代表完整分母或覆盖率。

mapping=CandidateOnly / NeedsEvidence；F11-N01–N09均NeedsEvidence，Confirmed0。不推等价、不等价或缺实现，不修复。Reviewed仅有限静态审查，不是支持或父验收；完整分母Unknown / MethodInventoryIncomplete。

- [ ] 支持/宏/SDK/实际配置/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及问题验收：NeedsEvidence。
- [ ] F11/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

下一F12仅名保留、未展开，不指定新方法、不新增known。x86/x64/托管NotRun；仅串行静态文档，无子委派、终端脚本、运行、源码修改或artifacts整理。以下全部历史，不作当前计数。

## 历史 F11 前五报告核回读登记：M01 Reviewed1016/known1020，F11 Reviewed5/known9

本次逐份全文回读[M001](M01-F11-M001.md)、[M002](M01-F11-M002.md)、[M003](M01-F11-M003.md)、[M004](M01-F11-M004.md)、[M005](M01-F11-M005.md)，与[真实框](../../checklists/m01-av/methods-f11.md)和[唯一库存](../../inventory/m01-av/methods-f11-001.md)核对一致。首五实际为三自由函数、构造和析构，不重排。补登记Reviewed唯一增量5：1011→1016；known1020不变；F11 Reviewed5/known9，NotReviewed4。[完整目录](../../inventory/m01-av/methods-f11.md)及[types/报告链接](../../inventory/m01-av/types-f11.md)同步。

M006–M009尚未Reviewed；下一M01-F069-M006。mapping及F11-N01–N05均NeedsEvidence，Confirmed0；支持及父验收Unknown未勾，完整分母Unknown / MethodInventoryIncomplete。Stage3GlobalLocked，全部13模块第二阶段结束且另获授权前不解锁、不修复。x86/x64/托管NotRun；不推等价、不等价或缺实现。仅串行静态文档，无子委派、终端脚本、运行、源码修改或artifacts整理。以下为历史，不作当前计数。

## 历史 F11 util.cpp/h 完整目录登记：M01 Reviewed1011/known1020，F11 Reviewed0/known9

先仅回读前序本次修改段1–18，确认基线M01 Reviewed1011/known1011、F10 Reviewed7/known7；未全文重读无关历史。真实[queue-f](../../plans/m01-av/queue-f.md)第18行确认F11=M01-F069 util.cpp、M01-F070 util.h，物理owner=M01，不重分M11。本轮完整读取util.cpp1–202、util.h1–95；util.inl1–81仅为h94包含和四声明交叉定位，不领取F12行为审查。

实际交付[types-f11](../../inventory/m01-av/types-f11.md)、[完整方法目录及九声明/宏/配置](../../inventory/m01-av/methods-f11.md)、[九完整签名短页001](../../inventory/m01-av/methods-f11-001.md)、[九完整签名未勾框及独立支持框](../../checklists/m01-av/methods-f11.md)。每份实际写入后立即读取全部修改内容；九定义为一个完整逻辑区，无空文档。五自由函数加MediaDeviceConsumer四类内定义，含STDMETHOD_宏式签名；h九项仅声明不另计，F12四inline/模板定义仅引用不计，COUNTOF/IFCN宏、包含配置及M11/其他owner共享支持分列不重计。

本轮known唯一增量9：1011→1020；Reviewed新增0，保持1011。F11 known9 / Reviewed0 / NotReviewed9；F10保持Reviewed7/known7。目录读取不等于行为Reviewed，不创建review或issue。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率或父验收依据。

candidate仅queue粗入口Core/Av/SystemMediaModule.cs、SystemMediaSource.cs，未读取candidate、未广查；逐方法签名/行Unknown，mapping=NeedsEvidence，Confirmed0。不推等价、不等价或缺实现，不修复。

- [ ] 支持/宏/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及问题验收：NeedsEvidence。
- [ ] F11/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

唯一下一精确方法：M01-F069-M001 `HRESULT GetLastErrorAsFailHR(void)`，util.cpp37–51，util.h32–35；未领取、未审、未勾。x86/x64/托管NotRun；仅串行静态文档，无子委派、终端脚本、运行、源码修改或artifacts整理。本索引仅新增当前段，写后回读全部新增段；以下全部历史，不作当前计数，不以历史EOF阻碍本次交付。

## 历史 F10末四既有报告行引用校正与登记闭环：M01 Reviewed1011/known1011，F10 Reviewed7/known7

仅依据前序代码核读来源，将[M004](M01-F10-M004.md)、[M005](M01-F10-M005.md)、[M006](M01-F10-M006.md)、[M007](M01-F10-M007.md)的候选行引用统一为CompositionNotifier.cs NotifyComposition64–85 / InvalidateLastCompositionSampleTime87–99；M004沿用已校正行号并明确来源，另三报告校正旧行号。四份各自写后立即全文回读（28、28、26、28行），本轮未新读源码、未委派、未运行，不新增实质结论。

报告回读后才实际勾选[真实框M004–M007](../../checklists/m01-av/methods-f10.md)，同步[唯一七签名库存](../../inventory/m01-av/methods-f10-001.md)、[完整目录](../../inventory/m01-av/methods-f10.md)与[types末四报告链接](../../inventory/m01-av/types-f10.md)，各文件写后立即全文回读。source完整本体/candidate必要局部为既有有限静态Reviewed，不包含BCL内部实现或完整notifier生命周期验收。本索引最后同步并写后分段全文回读至末尾。

本次Reviewed唯一增量4：1007→1011；known1011不变。F10 Reviewed7 / known7，NotReviewed0；首三不重审重计，F09声明/六分配宏与M11共享支持增量0，模板不按实例、包含点或架构复制。known仅已展开局部，完整分母Unknown / MethodInventoryIncomplete，不计算覆盖率。

mapping=CandidateOnly / NeedsEvidence；F10 N01–N07保持NeedsEvidence，Confirmed0。Reviewed不是支持、映射或合同验收；不推等价、不等价或缺实现，不修复。

- [ ] 支持/宏/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及N01–N07问题验收：NeedsEvidence。
- [ ] F10/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

下一F11保持未展开，未领取、不新读源码、不新增review或计数。x86/x64/托管NotRun；仅串行静态文档，无委派、终端脚本、运行、源码修改或artifacts整理。以下全部历史，不作当前计数。

## 历史 F10首三模板既有报告登记：M01 Reviewed1007/known1011，F10 Reviewed3/known7

本次完整读取既有[M001报告](M01-F10-M001.md)1–28、[M002报告](M01-F10-M002.md)1–30、[M003报告](M01-F10-M003.md)1–32（含尾九行），并与[真实七框](../../checklists/m01-av/methods-f10.md)及[唯一七签名库存](../../inventory/m01-av/methods-f10-001.md)逐项核对前三完整签名。仅登记已有报告，不新审源码、不改报告、不扩展candidate或支持证据。前三source完整本体/candidate必要局部有限静态Reviewed；真实框M001–M003实际勾选，库存前三行及报告链接已同步，均写后立即全文回读。[types](../../inventory/m01-av/types-f10.md)仅更新既有报告链接的回读说明，不复制动态数，已写后立即全文回读；本索引为第四份状态同步文档。

Reviewed唯一增量3：1004→1007；[七模板目录](../../inventory/m01-av/methods-f10.md)的known7本次并入索引，known1004→1011，不重复计目录。F10 Reviewed3 / known7，NotReviewed4；M004–M007未审未勾。F09声明/六分配宏增量0，M11共享分配、链表及错误宏支持增量0，模板不按实例、包含点或架构复制。known仅已展开局部，完整分母Unknown / MethodInventoryIncomplete，不计算覆盖率。

mapping=CandidateOnly / NeedsEvidence；F10 N01–N03均NeedsEvidence，Confirmed0。Reviewed不是支持或合同验收，不推等价、不等价或缺实现，不修复。

- [ ] 支持/宏/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及N01–N03问题验收：NeedsEvidence。
- [ ] F10/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

下一仅清单签名：M01-F066-M004 `template <typename Type> bool UniqueList<Type>::Remove(Type instance)`；NotReviewed，未领取、不展开review。

x86/x64/托管NotRun；仅串行静态文档，无委派、终端脚本、运行、源码修改或artifacts整理。以下全部历史，不作当前计数。

## 历史 F09末三宏收尾：M01 Reviewed1004/known1004，F09 Reviewed6/known6

[末三宏三独立段shortreport](M01-F09-M004-M006.md)已实际写入并按1–20、21–44全文回读，之后才勾[真实框M004–M006](../../checklists/m01-av/methods-f09.md)，同步[六签名唯一库存](../../inventory/m01-av/methods-f09-001.md)及[唯一目录](../../inventory/m01-av/methods-f09.md)，每文件写后立即全文回读；[types](../../inventory/m01-av/types-f09.md)仅链接报告与当前登记，不复制动态数，并已全文回读。M004实际WPFFree；M005原样return pv，不清零；M006实际WPFFree，非no-op。普通new/new[]调用WPFAlloc而非WPFAllocClear，宏内无清零不替代底层合同取证。必要candidate签名/source宏/存储所有权证据分别落在三个独立段。

唯一Reviewed增量3：1001→1004，known1004不变；F09 Reviewed3→6 / known6，NotReviewed0。前三宏不重审不重计；F066/F10七模板体仅必要所有权支持，M11宏定义只引用，均增量0。N04–N06 NeedsEvidence，既有N01–N03保持NeedsEvidence，Confirmed0。Reviewed不是验收通过；known仅已展开局部，不是完整分母或覆盖率，完整分母Unknown / MethodInventoryIncomplete。不推等价、不等价或缺实现，不修复。

- [ ] 支持/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate映射及N01–N06问题验收：NeedsEvidence。
- [ ] F09/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁。

x86/x64/托管NotRun；仅串行静态文档，无委派、终端脚本、运行、源码修改或artifacts整理。下一仅名F10 / M01-F066 UniqueList.inl，只读定位，不领取、不展开review、不计数。以下全部历史，不作当前计数。

## 历史 F09首三宏登记：M01 Reviewed1001/known1004，F09 Reviewed3/known6

[三独立段报告](M01-F09-M001-M003.md)已实际写入并按1–18、19–32、33–44全文回读，之后才勾[真实框M001–M003](../../checklists/m01-av/methods-f09.md)，同步[唯一库存](../../inventory/m01-av/methods-f09-001.md)及[完整目录](../../inventory/m01-av/methods-f09.md)，各文件写后全文回读；[types](../../inventory/m01-av/types-f09.md)仅补报告及当前登记链接并全文回读。前三宏source完整体和candidate必要局部有限静态Reviewed；N01–N03均NeedsEvidence，Confirmed0。Reviewed唯一增量3，998→1001，known1004不变；F09 NotReviewed3，下一唯一M01-F065-M004，未审未勾。F066/F10七模板体及M11共享宏仅支持不重计。known仅已展开局部，不是完整分母或覆盖率；完整分母Unknown / MethodInventoryIncomplete。不推等价、不等价、缺实现，不修复。

- [ ] 支持/配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate映射及N01–N03问题验收：NeedsEvidence。
- [ ] F09/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁。

x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理。以下全部历史，不作当前计数。

## 历史 F09目录登记：M01 Reviewed998/known1004，F09 Reviewed0/known6

[完整目录](../../inventory/m01-av/methods-f09.md)、[六宏完整签名库存](../../inventory/m01-av/methods-f09-001.md)及[六个未勾真实框](../../checklists/m01-av/methods-f09.md)已实际写入并分别全文回读；[types](../../inventory/m01-av/types-f09.md)已全文回读。known唯一新增6，Reviewed新增0；F066/F10七体及M11宏定义只引用不重计。完整分母Unknown / MethodInventoryIncomplete；支持/配置/候选映射和全部父验收未勾，Confirmed0，NotRun。Stage3GlobalLocked至全13模块第二阶段结束且另获授权；不修复、不推等价或缺实现。以下为历史。

## 当前 C07最后登记：M01 Reviewed998/known998，C07 Reviewed8/known8

回读[types最后报告链接](../../inventory/m01-av/types-c07.md)、[M005](M01-C07-M005.md)、[M006](M01-C07-M006.md)、[M007](M01-C07-M007.md)、[M008](M01-C07-M008.md)、[唯一库存](../../inventory/m01-av/methods-c07.md)及[真实框](../../checklists/m01-av/methods-c07.md)，确认四份既有报告与八行登记一致；仅同步索引，不重审、不新增Reviewed。M01 Reviewed998/known998；C07 Reviewed8/known8，NotReviewed0。旧994→998的唯一增量4已经登记，本次增量0；支持不另计。known仅M01已展开局部，不是完整模块分母。

source/candidate仅有限静态Reviewed；CandidateOnly / NeedsEvidence，Confirmed0。完整分母Unknown / MethodInventoryIncomplete；不推等价、不等价或缺实现。
- [ ] 支持/配置/声明闭包验收：Unknown。
- [ ] candidate映射及问题验收：NeedsEvidence。
- [ ] C07/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

仅串行静态文档；x86/x64/托管NotRun，无委派、终端脚本、运行、源码修改或artifacts整理。下文为历史，不作当前计数。

## 历史 C07：M01 Reviewed994/known998，C07 Reviewed4/known8

[M001独立报告](M01-C07-M001.md)、[M002独立报告](M01-C07-M002.md)、[M003独立shortreport](M01-C07-M003.md)、[M004独立shortreport](M01-C07-M004.md)均已全文核读；两个新报告分别实际写入并立即全文回读，含各自完整签名、source完整体/必要局部、candidate局部、独立N03/N04差异影响及下一取证。[真实框](../../checklists/m01-av/methods-c07.md)M002–M004实际勾选，[唯一库存](../../inventory/m01-av/methods-c07.md)同键登记，均写后立即全文回读；[types](../../inventory/m01-av/types-c07.md)只补报告链接并立即全文回读。M002先登记使991→992，M003、M004再增2至994；本批唯一增量3，旧991及支持不重计。C07 known8不变，Reviewed4 / NotReviewed4；M01 Reviewed994/known998。方法Reviewed不是父验收完成。

source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping/finding=CandidateOnly / NeedsEvidence，Confirmed0。完整分母Unknown / MethodInventoryIncomplete，不推等价、不推不等价、不推缺实现、不修复；source fallback不授权candidate委托官方或协议补偿，责任未知。
- [ ] 支持/配置/声明闭包验收：Unknown。
- [ ] candidate映射及问题验收：NeedsEvidence。
- [ ] C07/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

本次M002–M004文档登记闭环；M005–M008仍NotReviewed，不展开、不启动新范围。M003调度器引用/候选控制责任及M004关闭状态/结果契约仍NeedsEvidence，不推映射成立。x86/x64/托管NotRun，无委派、终端脚本、运行、源码修改或artifacts整理。本页写后立即回读全部改段，下文为历史。

## 历史 C06：M01 Reviewed990/known990，C06 Reviewed94/known94

[F024宏批3 M009–M011三独立short段报告](M01-C06-F024-batch3.md)已实际写入并立即分窗全文回读，包含三个完整限定签名、source宏实例/必要支持、candidate有限证据及逐项差异、影响和下一取证；随后[真实签名框007](../../checklists/m01-av/methods-c06-007.md)三个Reviewed框实际勾选并链接各段，[库存007](../../inventory/m01-av/methods-c06-007.md)三行同键登记Reviewed，两页均写后立即全文回读。本页库存/框known11 / Reviewed11 / NotReviewed0；[types](../../inventory/m01-av/types-c06.md)仅补本批报告链接并立即回读全部改段。

本批唯一增量3：M01 Reviewed987→990/known990，C06 Reviewed91→94/known94；两者当前known范围NotReviewed0。known不增加，支持不另计，历史不重计；方法勾选/库存登记不是额外增量。完整M01分母仍Unknown / MethodInventoryIncomplete，已知方法齐不等于完整方法分母已证或C06验收完成。

source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping/finding=CandidateOnly / NeedsEvidence，Confirmed0。数组delete[]及双参数delete真实堆释放，placement new真实清零调用者存储；实际调用、存储来源、数组元数据、构造失败配对、包含链/配置及候选适配仍验收待证。未知不判等价、不判不等价、不推缺实现、不确认缺陷、不修复。
- [ ] 支持/宏/COM/实际配置/仅声明闭包验收：Unknown。
- [ ] 候选映射及问题验收：CandidateOnly / NeedsEvidence，验收待证。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，保持未勾。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本索引写后立即回读全部新增段；下一仅保留C07名称，不展开、不启动、不读取其源码。x86/x64/托管NotRun；仅串行静态文档，无委派、终端脚本、运行、构建测试发布、源码修改或artifacts整理。下文全部为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed987/known990，C06 Reviewed91/known94

[宏批2 M005–M008四独立段报告](M01-C06-F024-batch2.md)已完整落盘并分窗全文回读，随后真实框007四框勾选、库存007四行同键登记、types链接同步。本批增量4：M01 983→987/known990，C06 87→91/known94，余3；known不增、支持不另计。完整M01分母Unknown / MethodInventoryIncomplete。source/candidate仅有限静态Reviewed；mapping/finding=CandidateOnly / NeedsEvidence，Confirmed0；不推等价、不推缺实现、不修复。
- [ ] 支持/宏/COM/实际配置/仅声明闭包验收：Unknown。
- [ ] 候选与问题验收：CandidateOnly / NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。
x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。下文为历史。

## 历史 C06：M01 Reviewed983/known990，C06 Reviewed87/known94

F024宏批1已完成：[M001–M004逐项shortreport](M01-C06-F024-batch1.md)完整写后分窗全文读回，再实际勾选[真实框007](../../checklists/m01-av/methods-c06-007.md)四框并同键登记[库存007](../../inventory/m01-av/methods-c06-007.md)，均写后全文读回；[types](../../inventory/m01-av/types-c06.md)链接同步并读回。本批增量4：M01 979→983/known990，C06 83→87/known94，余7。known不增加，历史不重计、支持读取不另计。完整M01分母Unknown / MethodInventoryIncomplete。

source/candidate=Reviewed（有限静态）；mapping/finding=CandidateOnly / NeedsEvidence；Confirmed0。NOTIMPL宏实例及RIP/RRETURN必要支持、候选局部以实际已读源码为准，不推等价、不推缺实现、不确认缺陷、不修复。
- [ ] 宏/COM/实际配置/支持及仅声明闭包验收：Unknown。
- [ ] 候选映射及问题验收：CandidateOnly / NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。
x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码修改或artifacts整理。下文全部为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed979/known990，C06 Reviewed83/known94

本次仅落实四份独立short报告：[M080/N80 SetVideoPosition](M01-C06-M080.md)、[M081/N81 GetVideoPosition](M01-C06-M081.md)、[M082/N82 SetRenderingPrefs](M01-C06-M082.md)、[M083/N83 GetRenderingPrefs](M01-C06-M083.md)。四报告均含完整签名、source/candidate有限/差异NeedsEvidence段，已逐份实际落盘并立即全文读回。source仅精确确认evrpresenter.cpp3674–3741四个完整定义；构造及candidate直接绘制rect/格式协商data必要局部承接前序智能体已核证据，非用户确认，不重新全candidate调查、不增范围。

[真实签名框006](../../checklists/m01-av/methods-c06-006.md)M080–M083四个Reviewed框已实际勾选并各附独立报告；[库存006](../../inventory/m01-av/methods-c06-006.md)四行同键登记Reviewed及报告，两页均known18 / Reviewed18 / NotReviewed0，写后立即读回全部改段。[types](../../inventory/m01-av/types-c06.md)仅补报告链接及有限状态，不复制全局可变计数，写后立即读回。本索引写后立即读回新增段；queue及其他范围不改。

唯一汇总：M01 Reviewed975→979/known990，C06 Reviewed79→83/known94；两者NotReviewed15→11。仅新增四份有限静态交付，框及库存登记不是额外增量；known不增加、历史不重审重计、支持读取不另计Reviewed。完整M01方法分母Unknown / MethodInventoryIncomplete。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N80–N83 finding=NeedsEvidence；Confirmed0。未知不等价、不推缺实现、不确认缺陷、不修复；Reviewed不表示Equivalent、NotImplemented或验收通过。

- [ ] N80–N83候选映射及问题验收：CandidateOnly / NeedsEvidence。
- [ ] 支持/宏/inline/实际配置闭包及支持验收：Unknown。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次止于M083，不启动下一方法或新范围。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。下文全部为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed975/known990，C06 Reviewed79/known94

本次仅C06 M075–M079五份既有报告状态登记收尾：[M075/N75 RemoveCompositingResource](M01-C06-M075.md)、[M076/N76 DumpResourceList](M01-C06-M076.md)、[M077/N77 ProcessSamplesData构造](M01-C06-M077.md)、[M078/N78 SetVideoWindow](M01-C06-M078.md)、[M079/N79 GetVideoWindow](M01-C06-M079.md)。五报告已逐份全文读取，真实methodId M01-F023-M075–M079、完整签名及有限静态交付与库存006及真实签名框006同键核对。不改报告、不新读源码、不审下一方法、不新增结论。

[真实签名框006](../../checklists/m01-av/methods-c06-006.md)的M075–M079五个Reviewed框已实际勾选，各附独立报告；[库存006](../../inventory/m01-av/methods-c06-006.md)五行已登记Reviewed及独立报告，两文件均写后立即分窗全文回读核实。框/库存006均known18 / Reviewed14 / NotReviewed4；M066–M074既有Reviewed保留，M080–M083未勾。[types](../../inventory/m01-av/types-c06.md)已补五报告链接及有限状态，写后立即回读全部改段。本次实际仅修改签名框006、库存006、types和唯一索引四份文档，有限纯状态同步；本索引写后立即回读全部改段。报告及queue不改；其他当前入口仅链接本索引，不复制全局可变计数。

唯一汇总：M01 Reviewed970→975/known990，C06 Reviewed74→79/known94；两者NotReviewed20→15。仅补计M075–M079五份既有报告，签名框及库存登记不是额外增量；known不增加、历史不重审不重计、支持读取不另计Reviewed。完整M01方法分母Unknown / MethodInventoryIncomplete。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N75–N79 finding=NeedsEvidence；Confirmed0。Reviewed只代表有限静态排查交付，不升级Equivalent、NotImplemented或验收通过；未知保持NeedsEvidence，不推出不等价或缺实现，不修复、不扩审。

- [ ] 支持/宏/inline/实际配置闭包及支持验收：Unknown。
- [ ] N75–N79候选映射及问题验收：CandidateOnly / NeedsEvidence，保留报告未决，不新增结论。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] GlobalStage3Locked（台账Stage3GlobalLocked）：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次止于M079。下一真实未勾M01-F023-M080 `HRESULT EvrPresenter::SetVideoPosition(__inout_opt const MFVideoNormalizedRect *pnrcSource, __inout_opt const LPRECT prcDest)`，签名只摘自真实签名框006，NotReviewed、仅清单，不启动审查。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。下文均为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed954/known990，C06 Reviewed58/known94

本次仅C06 M054–M058五份既有有限静态报告登记闭环：[M054/N54 AVSurfaceRenderer析构](M01-C06-M054.md)、[M055/N55 Init](M01-C06-M055.md)、[M056/N56 QueryInterface](M01-C06-M056.md)、[M057/N57 AddRef](M01-C06-M057.md)、[M058/N58 Release](M01-C06-M058.md)。五报告已逐份全文读取，真实methodId M01-F023-M054–M058及完整签名与真实清单、库存同键核对；不改报告、不读新源码、不新增实质结论。

[真实签名框005](../../checklists/m01-av/methods-c06-005.md)五个Reviewed框已实际勾选并各附独立报告；[库存005](../../inventory/m01-av/methods-c06-005.md)五行已登记Reviewed并各附报告，两个文件均写后立即分窗全文回读。两页均known13 / Reviewed6 / NotReviewed7，M053保留既有Reviewed，M059–M065未勾。[types](../../inventory/m01-av/types-c06.md)已补五报告链接及有限状态，写后立即回读全部改段。本次仅签名框005、库存005、types、唯一索引四文档纯状态同步，本索引写后立即回读新增段；报告及queue不改。

唯一汇总：M01 Reviewed949→954/known990，C06 Reviewed53→58/known94；两者NotReviewed41→36。仅补计五份既有报告，known不增加、历史不重审不重计、支持读取不另计Reviewed；完整方法分母Unknown / MethodInventoryIncomplete。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N54–N58 finding=NeedsEvidence；Confirmed0。Reviewed非等价、非验收通过，未知不等价、非缺实现，不修复、不扩审。

- [ ] 支持/宏/inline/实际配置闭包及支持验收：Unknown。
- [ ] N54–N58候选映射及问题验收：CandidateOnly / NeedsEvidence，保留既有未决，不新增结论。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次止于M058。下一真实未勾M01-F023-M059 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pIsNewFrameReady)`，签名仅读真实签名框005，NotReviewed、仅清单，不启动审查。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。下文均为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed949/known990，C06 Reviewed53/known94

本次仅C06 M051–M053三份既有有限静态报告末登记闭环：[M051/N51 FlushSamples](M01-C06-M051.md)、[M052/N52 SetMediaType](M01-C06-M052.md)、[M053/N53 AVSurfaceRenderer构造](M01-C06-M053.md)。承接三报告已全文读取及库存004/005写后回读记录，不改报告、不读新源码、不新增实质结论。

本次实际回读[真实签名框005](../../checklists/m01-av/methods-c06-005.md)全文，M053真实方法框已勾并附N53，M054–M065未勾；核对[真实签名框004](../../checklists/m01-av/methods-c06-004.md)的M051/M052真实方法框均已勾并附N51/N52。[库存004](../../inventory/m01-av/methods-c06-004.md)与框004均known19 / Reviewed19 / NotReviewed0；[库存005](../../inventory/m01-av/methods-c06-005.md)与框005均known13 / Reviewed1 / NotReviewed12，页内计数及报告链接真实一致，无需重写。[types](../../inventory/m01-av/types-c06.md)已补三报告链接与有限状态，写后立即回读全部改段。本次只修改types和唯一索引两文档，本索引写后立即回读；报告、库存、签名框及queue不改。

唯一汇总：M01 Reviewed946→949/known990，C06 Reviewed50→53/known94；两者NotReviewed44→41。仅补计三份既有报告，历史不重审、不重计，known不增加，支持读取不另计Reviewed；完整方法分母Unknown / MethodInventoryIncomplete。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N51–N53 finding=NeedsEvidence；Confirmed0。Reviewed非等价、非验收通过，未知不等价、非缺实现，不修复、不扩审。

- [ ] 支持/宏/inline/实际配置闭包及支持验收：Unknown。
- [ ] N51–N53候选映射及问题验收：CandidateOnly / NeedsEvidence，保留既有报告未决，不新增结论。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本批止于M053；下一真实未勾M01-F023-M054 `EvrPresenter::AVSurfaceRenderer::~AVSurfaceRenderer(void)`仅目录，不启动审查。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。下文均为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed946/known990，C06 Reviewed50/known94

本次仅C06 M046–M050五份既有有限静态报告登记闭环：[M046/N46 CancelStep](M01-C06-M046.md)、[M047/N47 ValidateMixerHasCorrectType](M01-C06-M047.md)、[M048/N48 MediaFinished](M01-C06-M048.md)、[M049/N49 NotifyEvent](M01-C06-M049.md)、[M050/N50 NotifyStateEngineOfState](M01-C06-M050.md)。五报告均已逐份全文读取，完整签名及真实methodId M01-F023-M046–M050与[库存004](../../inventory/m01-av/methods-c06-004.md)五行同键；库存Reviewed及报告链接一致，无需重写。未重读源码、未新审方法、未改报告、未新增行为结论。

[真实签名框004](../../checklists/m01-av/methods-c06-004.md)五个真实方法框已实际勾选Reviewed，各附N46–N50独立报告链接，写后立即分窗全文回读确认；M034–M050已勾，M051–M052仍未勾。本页Reviewed17/known19、NotReviewed2。[types](../../inventory/m01-av/types-c06.md)已补齐五报告链接及本批有限状态，旧当前说明标为历史，写后立即回读全部改段。本索引为第三个且最后一个同步文档，写后立即回读当前新增段；只同步真实签名框、types及唯一索引三文档，库存与五报告不改，queue不动。

唯一汇总：M01 Reviewed941→946/known990，C06 Reviewed45→50/known94；两者NotReviewed49→44。仅补计五份既有报告，历史不重审、不重计，known不增加，支持读取不另计Reviewed；完整方法分母Unknown / MethodInventoryIncomplete。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N46–N50 finding=NeedsEvidence；Confirmed0。Reviewed不代表等价或验收通过，未知不等价、非缺实现，不修复、不扩审。

- [ ] 支持/宏/inline/实际配置闭包及支持验收：Unknown。
- [ ] N46–N50候选映射及问题验收：NeedsEvidence，保留各既有报告未决，不新增结论。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本批止于M050。下一真实未勾M01-F023-M051 `HRESULT EvrPresenter::FlushSamples(void)`仅目录，不启动审查、不读新源码。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。下文均为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed941/known990，C06 Reviewed45/known94

勾选兑现核验：已全文核对M041–M045五报告的完整签名、真实methodId及库存004；签名框004五个真实方法框现已实际勾选Reviewed并各链接N41–N45，写后已分窗全文回读。此前已登记的状态现已兑现，不新增Reviewed或known计数。M046保持未勾、不启动；支持及父验收Unknown未勾，NeedsEvidence非等价、非缺实现；Stage3GlobalLocked保持至全部13模块第二阶段全部结束且另获授权。本次不读新源码、不委派、不运行终端脚本、不新增结论、不修复。

唯一串行完成五方法有限静态排查：[M041/N41 ProcessSampleDataOutsideOfLock](M01-C06-M041.md)、[M042/N42 BeginStreaming](M01-C06-M042.md)、[M043/N43 EndStreaming](M01-C06-M043.md)、[M044/N44 EndOfStream](M01-C06-M044.md)、[M045/N45 Step](M01-C06-M045.md)。五个实际完整签名、原体及头声明已核读，candidate直接输出/采样调度/格式入口/错误/引用必要局部已实读；精确范围、合同和未决分别在独立短段报告。五报告逐份真实写入并立即全文回读后，登记[库存004](../../inventory/m01-av/methods-c06-004.md)及[签名框004](../../checklists/m01-av/methods-c06-004.md)Reviewed勾选及对应链接；[types](../../inventory/m01-av/types-c06.md)只补报告链接。

本次M01 Reviewed936→941/known990，C06 Reviewed40→45/known94；二者NotReviewed54→49。004页Reviewed12/known19、NotReviewed7；known不增加，支持读取不另计Reviewed，完整方法分母Unknown / MethodInventoryIncomplete。M034–M045已审，M046–M052未勾。下一M046 CancelStep仅目录、不启动，queue不改。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N41–N45 finding=NeedsEvidence；Confirmed0。未知不等价，不据局部推断缺实现，不修复，不扩全EVR。

- [ ] 支持/宏/inline/实际配置闭包及支持验收：Unknown。
- [ ] N41–N45候选映射及问题验收：NeedsEvidence，待各报告所列合同取证。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本批仅五报告及四登记文件，每文件写后立即回读；x86/x64/托管NotRun。无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。下文均为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed936/known990，C06 Reviewed40/known94

本次仅[M040/N40 ProcessSamples](M01-C06-M040.md)既有已审报告登记收尾。报告已全文读取，完整签名`HRESULT EvrPresenter::ProcessSamples(__inout ProcessSamplesData *pProcessSamplesData, __in LONGLONG currentTime)`与[真实签名框004](../../checklists/m01-av/methods-c06-004.md)及[库存004](../../inventory/m01-av/methods-c06-004.md)同键。库存M040已实际登记Reviewed并附N40链接，写后已全文回读；M040真实方法框已勾并附报告，将作为最后同步文件写入并回读确认。M034–M040 Reviewed，M041–M052未勾；页内Reviewed7/known19、NotReviewed12。[types报告链接](../../inventory/m01-av/types-c06.md)已实际补齐M040并立即回读改段。报告不修改，历史不重审、不重计，queue不改。

本次仅补计既有M040：M01 Reviewed935→936/known990，C06 Reviewed39→40/known94；两者NotReviewed55→54。支持读取不另计Reviewed，known不增加，完整分母Unknown / MethodInventoryIncomplete。source=SourceLocated，source-review/candidate-review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence，N40 finding=NeedsEvidence，Confirmed0；不是Equivalent、Passed或验收通过，非缺实现、不新增行为结论、不修复。

下一真实未勾M01-F023-M041 `void EvrPresenter::ProcessSampleDataOutsideOfLock(__in const ProcessSamplesData &processSamplesData)`，cpp签名2106–2110、定义2106–2151、体2111–2151、h616–619；仅从真实签名框取清单，不启动审查、不读新源码。既有报告对其输出消费支持读取不等于M041 Reviewed。

- [ ] C06目录及支持/宏/inline/实际配置闭包、支持验收：Unknown。
- [ ] N34–N40候选映射及问题验收：NeedsEvidence，验收待证；未决与下一动作保留在既有报告，不新增结论。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

x86/x64/托管NotRun；仅库存、types、唯一索引及真实签名框004四文档有限状态同步，每文件写后立即回读，签名框最后写入也回读确认。唯一串行，无子委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。以下为历史，不作当前调度。

## 历史 C06：M01 Reviewed930/known990，C06 Reviewed34/known94

本次仅完成既有[M030/N30 TimeCallback](M01-C06-M030.md)、[M031/N31 EvrPresenter构造](M01-C06-M031.md)、[M032/N32 ~EvrPresenter](M01-C06-M032.md)、[M033/N33 GetInterface](M01-C06-M033.md)、[M034/N34 ProcessInvalidateMediaType](M01-C06-M034.md)五份报告登记闭环。五报告均已实际全文读取，按报告真实完整签名逐项核对；未读取新源码、未新审方法、未新增行为结论、未改报告。

[库存003](../../inventory/m01-av/methods-c06-003.md)既有M030–M033四行Reviewed及N30–N33链接已全文核读并保留，补充本次核对说明；[库存004](../../inventory/m01-av/methods-c06-004.md)已实际补齐M034 Reviewed及N34链接。[真实签名框003](../../checklists/m01-av/methods-c06-003.md)四框及[真实签名框004](../../checklists/m01-av/methods-c06-004.md)一框已实际勾选Reviewed，各附对应独立报告；003页Reviewed11/known11、NotReviewed0，004页Reviewed1/known19、NotReviewed18。[types-c06](../../inventory/m01-av/types-c06.md)已补齐上述五报告链接并明确旧批说明为历史，不复制动态计数。以上五个登记文件均逐文件写后立即分窗全文回读；本索引作为第六个同步文件，写后立即回读全部新增当前段。queue未改，其他入口不复制动态全局计数。

唯一汇总：M01 Reviewed925→930 / known990不变，C06 Reviewed29→34 / known94不变；M01/C06 NotReviewed均65→60。仅登记M030–M034五方法，历史不重审、不重计，支持读取不另计Reviewed；完整分母仍Unknown / MethodInventoryIncomplete。source=SourceLocated，review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence，N30–N34 finding=NeedsEvidence，Confirmed0。静态交付不代表等价、缺实现、问题已闭环或验收通过，不修复。

本批止于M034。下一真实未勾仅从签名框004取清单：M01-F023-M035 `HRESULT EvrPresenter::Flush(void)`；cpp签名1622–1626、完整定义1622–1652、体1627–1652、EvrPresenter.h575–578；NotReviewed，不启动审查，不读取新源码。

- [ ] C06完整目录及支持/宏/inline/实际配置闭包：Unknown。
- [ ] N30–N34候选映射及问题验收：NeedsEvidence，验收待证；具体未决、影响及下一取证动作保留在各报告，不新增结论。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部完成且另获授权前不解锁、不修复。

x86/x64/托管NotRun；仅串行文档登记，无委派、终端脚本、运行、构建测试发布、源码/expected修改、修复或artifacts整理。以下均为历史，不作当前状态或调度。

## 历史 C06：M01 Reviewed925/known990，C06 Reviewed29/known94

唯一串行完成[M025/N25 DisplayHeight](M01-C06-M025.md)、[M026/N26 AvalonShutdown](M01-C06-M026.md)、[M027/N27 SignalMixer](M01-C06-M027.md)、[M028/N28 CancelTimer](M01-C06-M028.md)、[M029/N29 NewMixerDevice](M01-C06-M029.md)五份独立有限静态报告；每份实际写入后立即全文回读，随后才登记Reviewed并勾选。[库存003](../../inventory/m01-av/methods-c06-003.md)与[真实签名框003](../../checklists/m01-av/methods-c06-003.md)已实际更新并分窗全文回读，本页Reviewed7/known11、NotReviewed4；历史M023–M024不重计。[types-c06](../../inventory/m01-av/types-c06.md)仅新增本批五报告链接并立即回读改段，不复制动态计数；其旧批说明为历史，不作调度。queue不改。

原件实读evrpresenter.cpp1211–1331、1344–1399及EvrPresenter.h249–275，五个完整定义/声明与签名逐项核对；candidate仅MediaFoundationSample.cs200–267、IndependentVideoPlaybackOwner.cs1–84/170–200/305–355、SystemVideoSample.cs1–85，覆盖尺寸、错误、时钟暂停、锁及资源寿命必要局部，不求全EVR证明。source=SourceLocated，review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence，N25–N29 finding=NeedsEvidence，Confirmed0；未知不推等价、不推缺实现、不修复。

M01 Reviewed920→925/known990不变；C06 Reviewed24→29/known94不变；M01/C06 NotReviewed均70→65。本批仅五方法，历史不重审、不增known；完整分母仍Unknown / MethodInventoryIncomplete。下一真实未勾入口M01-F023-M030 `HRESULT EvrPresenter::TimeCallback(__in IMFAsyncResult *pIAsyncResult)`，cpp签名1413–1417、完整定义1413–1459、体1418–1459、h277–280；仅清单，不启动审查。

- [ ] C06完整目录、支持/宏/inline/实际配置闭包：Unknown。
- [ ] N25–N29候选映射及问题验收：NeedsEvidence，验收待证。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。所有新文件及修改文件写后立即回读；本索引当前段写后立即全文回读。以下均为历史，不作当前调度。

## 历史 C06：M01 Reviewed920/known990，C06 Reviewed24/known94

[Create独立报告](M01-C06-M001.md)历史不重审、不重计。[M002/N02](M01-C06-M002.md)、[M003/N03](M01-C06-M003.md)、[M004/N04](M01-C06-M004.md)均为既有独立有限静态报告；此前已核M004报告及[库存001](../../inventory/m01-av/methods-c06-001.md)及[真实签名框](../../checklists/m01-av/methods-c06-001.md)，M001–M004均已登记Reviewed并勾框。11真实宏体已计入known990，不重计。普通声明2项DefinitionUnknown、禁复制声明4项排除、F025/C07 inline8项仅交叉登记；支持/实际配置Unknown，完整分母MethodInventoryIncomplete。类型边界见[types-c06](../../inventory/m01-av/types-c06.md)。

M001–M019历史已登记，不重审不重计。本批仅完成[M020/N20](M01-C06-M020.md)、[M021/N21](M01-C06-M021.md)、[M022/N22](M01-C06-M022.md)、[M023/N23](M01-C06-M023.md)、[M024/N24](M01-C06-M024.md)五份既有独立有限静态报告登记收尾；均已全文回读并与库存/清单完整签名核对。[真实签名框002](../../checklists/m01-av/methods-c06-002.md)后三框、[真实签名框003](../../checklists/m01-av/methods-c06-003.md)前两框保持实际已勾并附报告链接，此前已勾项不变；[库存002](../../inventory/m01-av/methods-c06-002.md)、[库存003](../../inventory/m01-av/methods-c06-003.md)均已全文核读，对应五项Reviewed及报告链接、计数一致，无需重写。[types-c06](../../inventory/m01-av/types-c06.md)已实际补齐五份报告链接并立即回读全部改段，本索引写后同样立即回读全部改段。唯一索引M01 Reviewed915→920，C06 Reviewed19→24；known990及94不变，当前M01/C06 NotReviewed均70；002页Reviewed11/known11、NotReviewed0，003页Reviewed2/known11、NotReviewed9。当前M001–M024 Reviewed，仅有限静态报告登记；Confirmed0，CandidateOnly / NeedsEvidence，支持/配置Unknown，非等价、非缺实现、非验收通过，不新增结论或修复。

本批止于M024，不启动M025，不读取新源码、不扩全EVR。下一真实未勾签名仅从[真实签名框003](../../checklists/m01-av/methods-c06-003.md)取清单：M01-F023-M025 `DWORD EvrPresenter::DisplayHeight(void)`；签名1211–1215；定义1211–1232；体1216–1232；EvrPresenter.h249–252；NotReviewed。本索引是当前review计数的唯一汇总入口，types仅补报告链接，queue不改。完整分母Unknown / MethodInventoryIncomplete；支持及父验收仍Unknown、保持未勾。x86/x64/托管NotRun；无新审查、新报告、委派、终端脚本、运行、构建测试发布、源码修改或修复。

- [ ] C06完整目录/支持配置闭包：Unknown。
- [ ] 候选映射及问题验收：NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

以下为历史，不作当前调度。

## 历史 C06 第六片仅清单展开：M01 Reviewed896/known979，C06 Reviewed0/known83

唯一串行C06。本片实际新建[库存006](../../inventory/m01-av/methods-c06-006.md)与[全未勾签名框006](../../checklists/m01-av/methods-c06-006.md)，均已分窗全文回读；随后同步并回读[队列](../../plans/m01-av/c06-expansion-queue.md)、[types](../../inventory/m01-av/types-c06.md)及本索引当前段。F023 cpp3217–3743连续分窗实读至EOF，首窗截断从3350补齐；h150–240、403–505、546–568核读。M066 ChangeMediaType至M083 GetRenderingPrefs共18完整定义，逐项记录完整签名、签名/完整定义/体边界及18头声明同键去重。

M066–M076 owner=EvrPresenter::AVSurfaceRenderer（cpp3217–3633）；M077 owner=EvrPresenter::ProcessSamplesData，inline构造3638–3646、初始化列表3642–3645、空体3646，属F023/C06，不是F025；M078–M083 owner=外层EvrPresenter（3648–3741）。3635–3637为类型转接、3648回外层、3742–3743空行EOF为本片自然边界，不遗漏尾部。STDMETHOD/HRESULT仅同键配对，实际ABI配置Unknown，无行为结论。本片新增known18 / Reviewed0；M01 known961→979 / Reviewed896不变 / NotReviewed83；C06 known65→83 / Reviewed0 / NotReviewed83；前五片历史不重计，C05仍23/23。目录不是审查完成。

下一唯一任务：C06声明/宏/头闭包，仅枚举。先从F024 h438–443 `HRESULT EvrPresenter::AVSurfaceRenderer::ChooseSample(__in LONGLONG currentTime, __in bool isPaused, __out LONGLONG *pThisSampleTime)`对照001–006的83键核已有定义键或仅声明支持；未核前不增known、不判缺实现。继而核h1–716剩余普通声明及支持闭包，写短页回读后同步。4禁拷贝仅声明、8 F025 inline声明、DECLARE_METERHEAP_CLEAR、5 NOTIMPL_METHOD点、生成/包含链/实际配置沿types独列；F025仅归C07，不混计。完整C06及M01分母Unknown / MethodInventoryIncomplete。候选仅VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs粗入口，CandidateOnly / NeedsEvidence，不深查。

- [ ] C06全部方法目录、余声明及支持/宏/头配置闭包：Unknown。
- [ ] 候选映射及问题验收：NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] 第三阶段：Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

x86/x64/托管NotRun；无行为审查、新review报告、委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。以下均为历史节点，不作当前调度。

## 历史 C06 第五片仅清单展开：M01 Reviewed896/known961，C06 Reviewed0/known65

唯一串行C06；F024 EvrPresenter.h结构此前已分段完整读取，F023 evrpresenter.cpp共3743行，当前连续实读至3235及实现分区边界局部，不声称全文已读。前四片累计52定义为历史不重计，见[库存004](../../inventory/m01-av/methods-c06-004.md)。第五片实际新建[库存005](../../inventory/m01-av/methods-c06-005.md)、[全未勾完整签名框005](../../checklists/m01-av/methods-c06-005.md)，各写后全文回读；随后同步并回读[展开队列](../../plans/m01-av/c06-expansion-queue.md)、[types-c06](../../inventory/m01-av/types-c06.md)及本索引当前段。

第五片M01-F023-M053–M065，从嵌套构造cpp2610顺序至GetContentRectF cpp3201，共13完整定义；3203–3205 Normal methods为自然边界。完整签名、签名范围、完整定义/花括号体及头声明去重逐项登记；构造初始化列表2614–2630单列。cpp2610–3235连续分窗实读、截断补齐，h337–505核读；BeginComposition头pbFrameReady与实现pIsNewFrameReady同键。全部NotReviewed、框全未勾，无行为审查或独立review报告。本片新增known13 / Reviewed0；M01 known948→961 / Reviewed896不变 / NotReviewed65；C06累计known65 / Reviewed0 / NotReviewed65；C05仍23/23，不重复计数。cpp3206–3235仅续接定位，不计后续known。

宏生成支持、4个禁拷贝仅声明、8个F025归属inline声明、实际配置Unknown分别列于types；F025仅归C07不重复计入C06。FlushSamples头h282–285已与M051 cpp2521–2545配对，不另增头声明known。完整C06及M01分母Unknown / MethodInventoryIncomplete，目录创建不代表审查完成。候选仅VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs三个粗入口CandidateOnly / NeedsEvidence，不深查、不做逐方法行为映射。

- [ ] C06全部方法目录及支持/配置闭包：Unknown。
- [ ] 候选映射及问题验收：NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] 第三阶段：GlobalStage3Locked（台账Stage3GlobalLocked），全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

下一唯一任务为清单006：M01-F023-M066 `HRESULT EvrPresenter::AVSurfaceRenderer::ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)`；F023 cpp签名3217–3222、花括号体始3223，F024 h403–406；完整定义终点尚未核定。下一页从3217重读，顺序10–20完整定义至自然边界，不计预读known。未展开嵌套3217–3633、F023 ProcessSamplesData构造3638–3646、外层尾部3648–3741及声明/宏/配置闭包；3236–3599未连续实读。x86/x64/托管NotRun。本轮无行为审查、新报告、委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。以下均为历史节点，不作当前调度。

## 历史 C05 末索引登记收尾：M01 Reviewed896/known896，C05 Reviewed23/known23

既有[M022 CalculateNextCompositionNotificationTime/N01](M01-C05-M022.md)、[M023 AvalonShutdown/N01](M01-C05-M023.md)各全文1–12回读，并核对[真实签名框003](../../checklists/m01-av/methods-c05-003.md)两项已勾完整签名及[库存003](../../inventory/m01-av/methods-c05-003.md)Reviewed记录；[types](../../inventory/m01-av/types-c05.md)末次修改已分段全文回读。本次仅完成types回读及唯一review索引同步收尾，不新审源码、不新增报告、不重审、不重复计数；本次新增Reviewed0、known0。

最终M01 Reviewed896/known896；C05 Reviewed23/known23、NotReviewed0；003页Reviewed7/known7。894→896及C05 21→23仅为既有M022/M023报告登记结果同步，两方法各计一次；private声明支持2另列未勾，不计可执行known。M023实际候选为CloseAsync及直接关闭链，非已证Dispose映射。

- [ ] 声明支持2/实际配置/包含链/支持闭包：Unknown。
- [ ] 候选逐方法映射及N01问题验收：NeedsEvidence，Confirmed0。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是完整覆盖率；不推Equivalent、Passed、不等价或缺实现；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权，之前不修复。仅两文档状态收尾，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。下一真实queue-c组仅读确认为C06：F023 evrpresenter.cpp；F024 EvrPresenter.h；不展开、不审查、不新增范围。以下均为历史节点，不作当前调度。

## 历史 C05 M017–M021既有五报告登记：M01 Reviewed894/known896，C05 Reviewed21/known23

既有[M017/N01](M01-C05-M017.md)、[M018/N01](M01-C05-M018.md)、[M019/N01](M01-C05-M019.md)、[M020/N01](M01-C05-M020.md)、[M021/N01](M01-C05-M021.md)各全文1–12核读，与[真实签名框003](../../checklists/m01-av/methods-c05-003.md)已勾五项逐一核对；补齐[库存003](../../inventory/m01-av/methods-c05-003.md)及[types链接](../../inventory/m01-av/types-c05.md)，写后逐份回读。不重审、不重复计数；889→894/known896、C05 16→21/known23、NotReviewed2；003页Reviewed5/known7。M022/M023仍仅清单未审未勾。

- [ ] 支持/实际配置/包含链：Unknown；private声明支持2另列不计known。
- [ ] 候选映射及五N01验收：NeedsEvidence，Confirmed0。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。不推等价、不等价或缺实现，不修复。以下历史节点不是当前调度。

## 历史 C05 M012–M016本批闭环：M01 Reviewed889/known896，C05 Reviewed16/known23

四份既有报告M012–M015逐份全文核读后首次登记至888/known896、C05 15/23，真实框、库存、types及本索引均写后回读；再仅精确确认M016原cpp762–782/h118–121及候选PlaybackOwner187–219、221–292、329–362必要局部，实际新建[M016 EndScrub/N01独立短报告](M01-C05-M016.md)，全文回读1–12后才勾[真实签名框002](../../checklists/m01-av/methods-c05-002.md)并同步[库存002](../../inventory/m01-av/methods-c05-002.md)及[types报告链接](../../inventory/m01-av/types-c05.md)。各改文件写后回读。

最终884→888→889/known896；C05 11→15→16/known23、NotReviewed7；002页Reviewed8/known8、NotReviewed0。新增有限静态Reviewed5、known0，四旧登记加一新报告，各methodId仅计一次；支持/声明不另计。五N01均CandidateOnly / NeedsEvidence、Confirmed0；不推Equivalent、Passed、不等价、缺实现或NotImplemented，不修复。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及五N01问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档，无委派、终端脚本、运行、源码修改或artifacts整理。下一仅清单M01-F056-M017 `void SampleScheduler::BeginFakePause(void)`（清单cpp794–824/h123–126），未审未勾不计，不开展新范围。以下均历史节点，不作当前调度。

## 历史 C05 M012–M015既有四报告登记：M01 Reviewed888/known896，C05 Reviewed15/known23

[M012/N01](M01-C05-M012.md)全文1–13、[M013/N01](M01-C05-M013.md)、[M014/N01](M01-C05-M014.md)、[M015/N01](M01-C05-M015.md)各全文1–12已逐份核读，与[真实签名框002](../../checklists/m01-av/methods-c05-002.md)和[库存002](../../inventory/m01-av/methods-c05-002.md)一致，四项首次勾有限静态Reviewed；[types报告链接](../../inventory/m01-av/types-c05.md)同步。累计884→888/known896，C05 11→15/known23、NotReviewed8；002页Reviewed7/known8、NotReviewed1。known新增0，支持不另计。M016尚无独立报告，未勾未计。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选映射及N01问题验收：NeedsEvidence；Confirmed0，不推不等价、缺实现、NotImplemented、Equivalent或Passed，不修复。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档，无委派、终端脚本、运行或源码修改。以下为历史节点，不作当前调度。

## 历史 C05 M007–M011既有五报告登记收尾：M01 Reviewed884/known896，C05 Reviewed11/known23

本次仅读既有文档：五份独立报告[M007 ClockStarted/N01](M01-C05-M007.md)、[M008 GetMixSample/N01](M01-C05-M008.md)、[M009 ReturnMixSample/N01](M01-C05-M009.md)、[M010 Flush/N01](M01-C05-M010.md)、[M011 CalculateNextCallbackTime/N01](M01-C05-M011.md)各1–11全文核读，与[真实签名框001](../../checklists/m01-av/methods-c05-001.md)/[002](../../checklists/m01-av/methods-c05-002.md)已勾五项的完整签名一致。仅补齐[库存001](../../inventory/m01-av/methods-c05-001.md)/[002](../../inventory/m01-av/methods-c05-002.md)五行Reviewed及报告链接、当前索引和[types报告链接](../../inventory/m01-av/types-c05.md)；每文件写后立即回读。未读新源码，未新增审查、重复计数或修复。

既有五方法登记879→884/known896，C05 6→11/known23、NotReviewed12；001页Reviewed8/known8、NotReviewed0，002页Reviewed3/known8、NotReviewed5。M01-F056-M007–M011各仅计一次；本次登记收尾新增Reviewed0、known0，支持读取不另计，声明支持2仍未勾。五N01保留冻结解除、取样失败/缓存、提交/scrub完成、flush时间重置和通知调度责任待证，CandidateOnly / NeedsEvidence、Confirmed0；Unknown或NeedsEvidence不等于不等价、缺实现或NotImplemented，也不证明Equivalent或Passed，不修复。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及五N01问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅四文件有限文档状态同步，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

下一仅仅读清单：M01-F056-M012 `void SampleScheduler::NotifyCompositionIfNecessary(__in LONGLONG currentTime)`（清单位置cpp546–577 / h92–95）。仍NotReviewed、真实框未勾；此前仅M011直接支持读取，不独立计数，不开展新审查。以下均历史节点，不作当前调度。

## 历史 C05 M002–M006五方法报告及登记：M01 Reviewed879/known896，C05 Reviewed6/known23

仅确认五方法真实完整签名、原cpp45–53/64–81/83–153/156–181/192–225完整体、对应h33–40/51–69及candidate必要局部；未扩为renderer闭包。五份独立短报告：[M002析构/N01](M01-C05-M002.md)、[M003 Init/N01](M01-C05-M003.md)、[M004 GetCompositionSample/N01](M01-C05-M004.md)、[M005 ReturnCompositionSample/N01](M01-C05-M005.md)，[M006 ClockPaused/N01](M01-C05-M006.md)，各1–11均真实写入后立即逐份全文回读，再勾[真实签名框001](../../checklists/m01-av/methods-c05-001.md)五项、同步[库存001](../../inventory/m01-av/methods-c05-001.md)，两登记页写后全文回读；[types](../../inventory/m01-av/types-c05.md)仅登记报告链接并写后全文回读。本索引新增改段亦写后回读。

唯一累计874→879/known896；C05 1→6/known23、NotReviewed17；001页Reviewed6/known8、NotReviewed2。仅新增有限静态Reviewed5、known0，方法按M01-F056-M002–M006各计一次；支持/声明不另计，声明支持2未勾。修正M002候选名称为PlaybackOwner.CloseAsync及退出清理，不臆造Dispose。五N01分别保留释放/关闭、初始化失败、选帧与每资源时间、冻结归还/唤醒、暂停计数/通知的局部责任待证；CandidateOnly / NeedsEvidence、Confirmed0。未据Unknown或表示差异判不等价、缺实现、NotImplemented、Equivalent或Passed，不创建无证问题单，不修复。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及五N01问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档，无委派、终端脚本、运行、构建测试或源码修改。M007及其后仍NotReviewed，本批不开展。以下均历史节点，不作当前调度。

## 历史 C05 M001构造文档闭环：M01 Reviewed874/known896，C05 Reviewed1/known23

先完成下方873/896纠错节点并写后回读，再仅实读M01-F056-M001原cpp12–43/h28–31、必要SampleQueue构造/引用宏支持及候选PlaybackOwner字段9–49/完整构造81–88、FrameOwner初始化5–11；[独立短报告及N01](M01-C05-M001.md)实际写入且1–12、13–21分段全文回读后，才勾[唯一真实框M001](../../checklists/m01-av/methods-c05-001.md)，同步[库存001](../../inventory/m01-av/methods-c05-001.md)及[types](../../inventory/m01-av/types-c05.md)，各文件写后即时全文回读。本索引新增段写后回读。

唯一累计873→874/known896；C05 0→1/known23、NotReviewed22；声明支持2仍未勾，不计known或Reviewed。新增有限静态Reviewed1、known0，支持不另计。N01证据在报告内：原冻结计数1、五个-1时间哨兵、默认帧间隔、sample queue及两次AddRef，与候选命令队列/事件/线程/托管帧和时钟初始化的责任映射仍NeedsEvidence、Confirmed0。不推Equivalent、Passed、不等价、缺实现或NotImplemented，不修复。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及N01问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档，无子委派、终端脚本、运行、构建测试或源码修改。下一M01-F056-M002析构仅保留未审，本次不开展。以下均历史节点。

## 历史 C05清单计数纠错：M01 Reviewed873/known896，C05 Reviewed0/known23

已核读[types](../../inventory/m01-av/types-c05.md)及三页真实inventory：显式定义8+8+7=23；M024/M025为private仅声明，另列支持2，不计可执行known或Reviewed，两个声明支持框未勾。types、库存003、真实框003均纠错写后全文回读；撤销known898口径。M01基线873+23=896，Reviewed仍873；本节点不新增方法审查。下一仅M01-F056-M001构造（cpp12–43/h28–31），未登记Reviewed。

支持/配置/映射及C05/M01/全部13模块第二阶段父验收Unknown或NeedsEvidence且未勾；完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。Confirmed0；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。无委派、终端脚本、运行或源码修改。以下均历史。

## 历史 C04 M009–M013文档闭环：M01 Reviewed873/known873，C04 Reviewed13/known13

先完整回读三份既有报告M009（1–9）、M010（1–8）、M011（1–8），按methodId及真实完整签名补三项登记至871/known873、C04 11/13，见下方历史节点；再仅实读M012/M013完整原体、声明及必要presenter/资源/clock/错误候选局部，新增两份独立短报告：[M012 DisplayHeight及N01](M01-C04-M012.md)、[M013 SetPresenter及N01](M01-C04-M013.md)。两报告均实际写入后全文回读（M012 1–8，M013 1–10；校正支持行号后亦全文回读），之后才勾[真实框002](../../checklists/m01-av/methods-c04-002.md)，同步[库存002](../../inventory/m01-av/methods-c04-002.md)及[types报告链接](../../inventory/m01-av/types-c04.md)，各登记文件写后全文回读；本索引修改段写后回读。

唯一累计868→871→873/known873；C04 8→11→13/known13、NotReviewed0；本页库存002 Reviewed6/known6。本批仅旧登记3、新有限静态方法2，合计新增登记Reviewed5、known0，每方法只计一次，必要支持不增计。M012空presenter为0、非空返回媒体类型高；候选aperture高度与真实查询入口尚未证。M013锁内替换与状态快照，锁外重放后关闭旧presenter；NULL/同对象及引用/并发/clock责任仍待证。两N01 NeedsEvidence、Confirmed0；不推Equivalent、Passed、不等价、缺实现或NotImplemented。

C04仅本地有限静态方法登记闭环，不代表支持闭包或第二阶段父验收完成。下一C05保留未展开：本批未读取C05源码、不领取、不新增方法/报告/库存；后续真实签名须另获范围授权后据真实清单确定，本页不臆造。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及问题验收：NeedsEvidence。
- [ ] C04/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，873/known873不是完整模块覆盖率。x86/x64/托管NotRun，revision/hash Unknown；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅本批文档，无委派、终端脚本、运行、源码修改、修复或artifacts整理。以下为历史节点，不作当前调度。

## 历史 C04 M009–M011既有报告登记闭环：M01 Reviewed871/known873，C04 Reviewed11/known13

已逐份全文回读[M009 EndStopToPauseFreeze](M01-C04-M009.md)1–9、[M010 GetSurfaceRenderer](M01-C04-M010.md)1–8、[M011 DisplayWidth](M01-C04-M011.md)1–8，按methodId和完整签名核对[真实框002](../../checklists/m01-av/methods-c04-002.md)及[库存002](../../inventory/m01-av/methods-c04-002.md)，补三项Reviewed；两登记文件均写后全文回读。[types报告链接](../../inventory/m01-av/types-c04.md)同步登记并写后回读。

唯一累计868→871/known873，C04 8→11/known13、NotReviewed2；仅旧登记3，known0，不重计方法或必要支持。CandidateOnly / NeedsEvidence、Confirmed0；不推Equivalent、Passed、不等价、缺实现或NotImplemented。下一仅M012 DisplayHeight、M013 SetPresenter；C05保留未展开。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及问题验收：NeedsEvidence。
- [ ] C04/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档，无委派、终端脚本、运行、源码修改或修复。以下为历史节点，不作当前调度。

## 历史 C04 M004–M008本批文档闭环：M01 Reviewed868/known873，C04 Reviewed8/known13

先全文回读并核对M004–M006既有报告真实签名，完成三项补登记至866/known873、C04 6/13，见下方历史节点；再仅实读M007/M008完整原体、声明及candidate假暂停/时钟/状态/错误必要局部，新增两份独立短报告：[M007 EndFakePause及N01](M01-C04-M007.md)、[M008 BeginStopToPauseFreeze及N01](M01-C04-M008.md)。两报告各1–9均实际写入后全文回读，之后才勾[真实框001](../../checklists/m01-av/methods-c04-001.md)、[002](../../checklists/m01-av/methods-c04-002.md)，同步[库存001](../../inventory/m01-av/methods-c04-001.md)、[002](../../inventory/m01-av/methods-c04-002.md)及[types报告链接](../../inventory/m01-av/types-c04.md)，各文件修改后全文回读。本索引当前段亦写后回读。

唯一累计：863→866→868/known873；C04 3→6→8/known13、NotReviewed5。本批旧登记3、新有限静态方法2，合计新增登记Reviewed5、known0，每方法只计一次，支持不增计。M007退出fake pause仅在总冻结计数不大于0时解保留；M008首次以lastCompositionSampleTime及allowForwardSamples=false冻结，重复仅通知；均未直接改媒体clock。候选播放/seek/单帧保留不是已证逐方法映射，两N01为NeedsEvidence、Confirmed0，不推Equivalent、Passed、不等价、缺实现或NotImplemented。

下一真实签名仅取[清单002](../../checklists/m01-av/methods-c04-002.md)：M01-F050-M009 `void PresenterWrapper::EndStopToPauseFreeze(bool doFlush)`（库存cpp158–180 / h52–55）。未审、未勾、不领取或继续展开；支持读取夹带的片段不算审查。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及问题验收：NeedsEvidence。
- [ ] C04/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。x86/x64/托管NotRun，revision/hash Unknown；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅本批文档，无委派、终端脚本、运行、源码修改、修复或新范围。以下为历史节点，不作当前调度。

## 历史 C04 M004–M006既有报告登记闭环：M01 Reviewed866/known873，C04 Reviewed6/known13

已全文回读[M004 BeginScrub](M01-C04-M004.md)、[M005 EndScrub](M01-C04-M005.md)、[M006 BeginFakePause](M01-C04-M006.md)各1–9，核对methodId及完整签名与清单/库存一致。真实框001、库存001已补三行Reviewed并分别写后全文回读。仅补既有报告登记：863→866/known873，C04 3→6/13；不重审、不重计。三项CandidateOnly / NeedsEvidence、Confirmed0；支持不增计。

下一真实签名仅清单：M01-F050-M007 `void PresenterWrapper::EndFakePause(void)`（cpp110–132 / h42–45）；本批仅续M007及M008，不开新范围。支持/配置/包含链及父验收Unknown未勾；x86/x64/托管NotRun，Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。完整M01分母Unknown，known不是覆盖率。

## 历史 C04 M002/M003既有报告登记闭环：M01 Reviewed863/known873，C04 Reviewed3/known13

已逐份全文回读既有报告：[M002析构](M01-C04-M002.md)1–10、[M003 Init](M01-C04-M003.md)1–9，核对methodId=M01-F050-M002/M003及完整签名`PresenterWrapper::~PresenterWrapper(void)`、`HRESULT PresenterWrapper::Init(void)`与清单、库存一致。仅据既有报告将[真实框001](../../checklists/m01-av/methods-c04-001.md)两框勾为Reviewed（有限静态），同步[库存001](../../inventory/m01-av/methods-c04-001.md)两行及本页汇总，各文件写后立即全文回读；[types-c04](../../inventory/m01-av/types-c04.md)仅保留报告与当前登记入口链接，不复制可变计数。

本次仅补登记，不重审、不新增实质结论：M01 Reviewed861→863/known873，C04 Reviewed1→3/known13、NotReviewed10；新增Reviewed2、known0，M001不重计。M002/M003均CandidateOnly / NeedsEvidence，N01内嵌各报告、Confirmed0；支持读取不另计Reviewed。

下一真实方法仅清单：M01-F050-M004 `void PresenterWrapper::BeginScrub(void)`（清单cpp39–61 / h27–30）；未读取该方法源码、未审、未勾，不领取或展开。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选映射及问题验收：NeedsEvidence。
- [ ] C04/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。x86/x64/托管NotRun，revision/hash Unknown；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。不推Equivalent、不等价、缺实现或NotImplemented；无委派、终端脚本、运行、源码修改或修复。以下为历史节点，不作当前调度。

## 历史 C03 M055–M057最后三宏交付：M01 Reviewed860/known860，C03 Reviewed57/known57

先完成下列M052–M054既有报告登记：854→857/known860、C03 51→54/57；随后真实读取h37 CLEAR调用点、MemUtils.h229–235完整实例宏及必要释放支持、candidate有限局部，新增三份独立短报告：[M055 operator delete[]](M01-C03-M055.md)、[M056 CLEAR placement operator new](M01-C03-M056.md)、[M057 placement operator delete](M01-C03-M057.md)。各实际写入后立即全文回读1–9，再勾[真实方法框004](../../checklists/m01-av/methods-c03-004.md)，同步[库存004](../../inventory/m01-av/methods-c03-004.md)和[types-c03](../../inventory/m01-av/types-c03.md)，逐文件修改后立即回读；框及库存均全文读完，types读全部改段及gate。本索引写后立即回读当前登记段。

唯一累计857→860/known860，C03 54→57/known57；本页库存004为Reviewed14/known14、NotReviewed0。每方法只计一次，支持读取不增计。delete[]经WPFFree释放；CLEAR placement new为memset(pv,0,cb)清零并返回pv；placement delete释放第一参数pv而忽略第二参数，非no-op。调用、ABI/构造失败、真实配置和候选逐方法映射仍NeedsEvidence，各N01 NeedsEvidence、Confirmed0；不推Equivalent、Passed、不等价、缺实现或NotImplemented。

- [ ] 实际宏配置、包含链、仅声明及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 双向候选映射及逐项N01验收gate：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown；本地57体有限静态登记不等于父验收通过。

下一真实queue组仅从[queue-c](../../plans/m01-av/queue-c.md)读取组名：**C04 — PresenterWrapper.cpp / PresenterWrapper.h**；未展开源码、方法或candidate，未领取、未勾框，保持队列Stage2Queued / GateClosed。

完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；本次仅审查文档，无委派、终端脚本、运行、构建测试、源码修改、修复或artifacts整理。以下均为历史节点，不作当前调度。

## 历史 C03 M052–M054既有报告登记收尾：M01 Reviewed857/known860，C03 Reviewed54/known57

已逐份全文回读既有独立报告：[M052 operator new](M01-C03-M052.md)、[M053 operator new[]](M01-C03-M053.md)、[M054 operator delete](M01-C03-M054.md)，均1–9完整。核对[库存004](../../inventory/m01-av/methods-c03-004.md)及[真实方法框004](../../checklists/m01-av/methods-c03-004.md)已有三行Reviewed、完整签名、methodId与报告链接一致；补齐[types-c03](../../inventory/m01-av/types-c03.md)并写后回读。唯一累计854→857/known860，C03 51→54/57；仅补登记一次，不重审、不重复计数。三项Reviewed（有限静态），CandidateOnly / NeedsEvidence、Confirmed0。

- [ ] M055–M057后三宏：NotReviewed，下一组仅名称operator delete[] / placement operator new / placement operator delete。
- [ ] 实际配置、包含链、仅声明及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 候选映射及C03/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；known非覆盖率。x86/x64/托管NotRun，revision/hash Unknown；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；不修复、不推Equivalent、Passed、不等价或NotImplemented。以下均为历史节点。

## 历史 C03 M049–M051 COM宏交付：M01 Reviewed854/known860，C03 Reviewed51/known57

串行第一组已交付：[M049 AddRef](M01-C03-M049.md)、[M050 Release](M01-C03-M050.md)、[M051 QueryInterface](M01-C03-M051.md)。三份独立短报告均实际写入并逐份全文回读1–10，再同步[库存004](../../inventory/m01-av/methods-c03-004.md)、[真实方法框004](../../checklists/m01-av/methods-c03-004.md)、[types-c03](../../inventory/m01-av/types-c03.md)，各文件修改后独立回读。完整签名、h49调用点、milcom.h真实定义、milcom.cpp必要基类实现、派生HrFindInterface及candidate有限局部均已实读；支持不计入Reviewed。

唯一累计851→854/known860；C03 48→51/57。本页后续节点为历史。三项Reviewed（有限静态），CandidateOnly / NeedsEvidence，各N01 NeedsEvidence、Confirmed0；不因宏/GC差异判缺实现，不推Equivalent、Passed、NotImplemented或不等价。

- [ ] 余M052–M057六体：NotReviewed；下一组仅名称operator new / operator new[] / operator delete，未领取。
- [ ] 实际配置、包含链、仅声明及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 双向候选映射、C03/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete；known非覆盖率；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权；无委派、终端脚本、运行、构建测试、源码修改、修复或artifacts整理。

## 历史 C03 M044–M048既有报告登记闭环：M01 Reviewed851/known860，C03 Reviewed48/known57

本次仅逐份全文回读五份既有独立报告：[M044 CanUseBackBuffer](M01-C03-M044.md)、[M045 SetFrameDuration](M01-C03-M045.md)、[M046 SetFrames](M01-C03-M046.md)、[M047 SetVideoWidth](M01-C03-M047.md)、[M048 SetVideoHeight](M01-C03-M048.md)，各1–21完整读完；核对[库存004](../../inventory/m01-av/methods-c03-004.md)五行完整限定签名、唯一methodId、Reviewed状态及报告链接一致。五报告不重写，不新审源码、candidate或宏，不新增行为结论或修复。source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence；各N01 NeedsEvidence、Confirmed0，不推Equivalent、Passed、不等价、缺实现、NotImplemented或确定缺陷。

四文档登记一致：[真实方法框004](../../checklists/m01-av/methods-c03-004.md)已补齐M044–M048五勾与报告链接，写后立即全文回读1–27，本页Reviewed5/known14、NotReviewed9；[types-c03](../../inventory/m01-av/types-c03.md)已补五报告链接和M049–M057未审边界，写后立即回读新增登记段及支持/父验收段；本索引写后立即回读当前节点。[库存004](../../inventory/m01-av/methods-c03-004.md)现末写已全文回读1–31，已有五行Reviewed、报告链接及累计均一致，保留不作不必要重写。报告、库存、方法框、types和索引不分别累加。

唯一累计846→851，known860不变；C03 43→48/57，余9项NotReviewed。此增量仅将五份既有报告各登记一次，不代表本次新增行为审查；支持读取不新增Reviewed。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。以下节点均为历史，不作当前调度。

- [ ] C03其余9方法行为审查（M049–M057）：NotReviewed，本次未领取。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一项仅保留[库存004](../../inventory/m01-av/methods-c03-004.md)已有签名：M049 / M01-F027-M006，`ULONG STDMETHODCALLTYPE CFakePP::AddRef(void)`；NotReviewed，未领取、未勾框，不新增宏审查。

无委派、终端脚本、运行、构建测试、源码读取或修改、expected修改或修复；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；支持与父验收保持Unknown未勾。

## 历史 C03 M039–M043既有报告登记收尾：M01 Reviewed846/known860，C03 Reviewed43/known57

本次仅逐份全文回读五份既有独立报告：[M039 EndComposition](M01-C03-M039.md)、[M040 GetContentRectF](M01-C03-M040.md)、[M041 GetContentRect](M01-C03-M041.md)、[M042 RegisterResource](M01-C03-M042.md)、[M043 UnregisterResource](M01-C03-M043.md)，各1–21完整读完；核对[库存003](../../inventory/m01-av/methods-c03-003.md)已有五行Reviewed、完整限定签名、唯一methodId和报告链接一致。五报告此前已独立写入并立即回读，本次不重写报告、不新审源码或candidate、不新增行为结论或修复。source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence；各N01 NeedsEvidence、Confirmed0，不推Equivalent、Passed、缺实现、NotImplemented或确定缺陷。

[真实方法框003](../../checklists/m01-av/methods-c03-003.md)已补齐M039–M043五勾和报告链接，写后立即全文回读1–24：Reviewed13/known13，NotReviewed0。[types-c03](../../inventory/m01-av/types-c03.md)已补五报告链接及M044–M057未审范围，写后立即回读全部改段；本索引写后立即回读当前节点。库存003保留已有五行Reviewed及链接，作为四文档同步最后一份写入并立即全文回读；只登记收尾，不重复计数。

唯一累计841→846，known860不变；C03 38→43/57，余14项NotReviewed。此增量仅将五份既有报告各登记一次，不代表本次新增行为审查；报告、库存行、方法框及支持读取不分别累加。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。以下节点均为历史，不作当前调度。

- [ ] C03其余14方法行为审查（M044–M057）：NotReviewed，本次未领取。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一头文件inline入口仅取自[库存004](../../inventory/m01-av/methods-c03-004.md)：M044 / M01-F027-M001，`BOOL STDMETHODCALLTYPE CFakePP::CanUseBackBuffer()`；登记位置h82，类内inline，DBG!=0、SourceLocated / NotReviewed。本次仅读清单，未读该源码原体、未领取、未勾框。

无委派、终端脚本、运行、构建测试、源码/expected修改或修复；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；支持与父验收保持Unknown未勾。

## 历史 C03 M034–M038五方法实际交付：M01 Reviewed841/known860，C03 Reviewed38/known57

本批仅M034–M038，不新范围。核对真实库存完整限定签名、唯一methodId、fakepp.cpp875–913/919–939/942–998/1015–1094/1101–1112五完整原体及fakepp.h174/54–60/196–200/62–65/67–68声明。候选只读COM身份、设备Init/初始化入口、clock/Notify和硬/软件渲染配对必要局部；支持读取不新增Reviewed。

已实际创建五份独立短报告：[M034 HrFindInterface](M01-C03-M034.md)、[M035 BeginComposition](M01-C03-M035.md)、[M036 CreateDevice](M01-C03-M036.md)、[M037 BeginRender](M01-C03-M037.md)、[M038 EndRender](M01-C03-M038.md)。各写后立即全文回读1–21，再登记；各自含source/candidate/N01、owner、影响和有限下一取证，N项自包含、无悬空问题引用。source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence；各N01 NeedsEvidence、Confirmed0。不推Equivalent、Passed、缺实现、NotImplemented或确定缺陷，不修复。

[库存003](../../inventory/m01-av/methods-c03-003.md)已实际写入五行Reviewed和报告链接，写后立即全文回读1–21；[真实方法框003](../../checklists/m01-av/methods-c03-003.md)已实际新增M034–M038五勾和报告链接，写后立即全文回读1–24：Reviewed8/known13，NotReviewed5（M039–M043）。[types-c03](../../inventory/m01-av/types-c03.md)已补五报告链接及M039–M057未审范围，写后立即回读25–31全部改段；不复制动态累计。

唯一累计836→841，known860不变；C03 33→38/57，余19项NotReviewed。每方法仅计一次，报告/库存/方法框/支持读取不分别累加；完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。以下均为历史节点，不作当前调度。

- [ ] C03其余19方法行为审查（M039–M057）：NotReviewed，本批未领取。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

本批止于M038，不继续候选探索或自动领取M039。无子委派、终端脚本、运行、构建测试、源码/expected修改或修复；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；支持与父验收保持Unknown未勾。

## 当前 C03 M029–M033既有报告登记收尾：M01 Reviewed836/known860，C03 Reviewed33/known57

本次仅全文回读五份既有独立报告：[M029 HasVideo](M01-C03-M029.md)、[M030 HasAudio](M01-C03-M030.md)、[M031 NeedUIFrameUpdate](M01-C03-M031.md)、[M032 Shutdown](M01-C03-M032.md)、[M033 ProcessExitHandler](M01-C03-M033.md)，并核对库存002/003的完整限定签名、唯一methodId和既有Reviewed行及报告链接。未读取源码或candidate，未新增报告、实质审查结论或支持方法计数。五项source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence；各N01 NeedsEvidence、Confirmed0，不推Equivalent、Passed、缺实现、NotImplemented或确定缺陷，不修复。

已实际补齐[真实方法框002](../../checklists/m01-av/methods-c03-002.md)M029/M030两勾和报告链接，写后立即全文回读1–32：Reviewed15/known15，NotReviewed0；已实际补齐[真实方法框003](../../checklists/m01-av/methods-c03-003.md)M031–M033三勾和报告链接，写后立即全文回读1–24：Reviewed3/known13，NotReviewed10（M034–M043）。[库存002](../../inventory/m01-av/methods-c03-002.md)及[库存003](../../inventory/m01-av/methods-c03-003.md)已全文核读，五行既有Reviewed及报告链接与真实框一致，未重复写入或计数。[types-c03](../../inventory/m01-av/types-c03.md)已实际补齐五报告链接、Reviewed登记说明及M034–M057未审范围，写后立即回读25–31全部改段。

唯一累计由历史831→836，known860不变；C03 28→33/57，余24项NotReviewed。此增量仅将五份既有报告各登记一次，不代表本次新增行为审查；库存行、报告、真实框不分别累加。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。以下节点均为历史，不作当前调度。

- [ ] C03其余24方法行为审查（M034–M057）：NotReviewed。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一入口仅取自[库存003](../../inventory/m01-av/methods-c03-003.md)清单：M034 / M01-F026-M034，`HRESULT STDMETHODCALLTYPE CFakePP::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`；登记位置cpp875–913 / h174（ppv同参），DBG!=0、SourceLocated / NotReviewed。本次未读该源码原体、未领取、未勾框。

无委派、终端脚本、运行、构建测试、源码/expected修改或修复；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；支持及父验收保持Unknown未勾，不提前修复。

## 当前 C03 M024–M028五方法报告与登记：M01 Reviewed831/known860，C03 Reviewed28/known57

本次只落地M024–M028，不新范围。核对真实完整签名、cpp639–653/663–678/687–702/711–726/735–753五完整原体及h132–134/153–155/104/106/166–168声明；candidate只读IndependentMediaIdentity.cs进度、时长、位置、seek及必要槽/状态局部和VideoSlave.cs197–208同名renderer局部，支持读取不新增Reviewed。

已实际创建五份独立短段报告：[M024 GetBufferingProgress](M01-C03-M024.md)、[M025 GetMediaLength](M01-C03-M025.md)、[M026 GetPosition](M01-C03-M026.md)、[M027 SetPosition](M01-C03-M027.md)、[M028 GetSurfaceRenderer](M01-C03-M028.md)。每份写后立即全文回读1–21，再登记；各含独立source/candidate/N01及owner、影响和下一取证。source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence；五个N01均NeedsEvidence、Confirmed0。不推Equivalent、Passed、缺实现、NotImplemented或确定缺陷，不修复。

[库存002](../../inventory/m01-av/methods-c03-002.md)五行Reviewed和报告链接已同步并写后立即全文回读1–23；[真实方法框002](../../checklists/m01-av/methods-c03-002.md)仅新增五勾并写后立即全文回读1–30，本页Reviewed13/known15、NotReviewed2（M029–M030）；[types-c03](../../inventory/m01-av/types-c03.md)已补五报告链接，写后立即回读23–31全部改段，不复制动态累计。唯一累计826→831，known860不变；C03 23→28/57，余29项NotReviewed。此处以下为历史节点，不作当前调度。

- [ ] C03其余29方法行为审查：NotReviewed。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

本批止于M028；M029及以后未领取、未勾，不扩查。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。无委派、终端脚本、运行、构建测试、源码/expected修改；x86/x64/托管NotRun，revision/hash Unknown。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段全部结束且另获授权，不提前修复。


## 当前 C03 M019–M023本批文档闭环：M01 Reviewed826/known860，C03 Reviewed23/known57

先全文核读M019/M020既有报告，补齐真实方法框、库存、types链接及下方823节点，逐文件写后立即回读；两项仅补登记一次。随后仅定向确认M021 IsBuffering cpp591–604 / h117–119、M022 CanPause cpp607–620 / h122–124、M023 GetDownloadProgress cpp623–636 / h127–129完整原体，必要CHECKPTRARG支持及直接candidate入口/状态局部，不扩查全系统，不额外计支持方法。

已实际新建三份独立短报告：[M021 IsBuffering](M01-C03-M021.md)、[M022 CanPause](M01-C03-M022.md)、[M023 GetDownloadProgress](M01-C03-M023.md)，每份写后立即全文回读1–21；各有独立source/candidate/N01段、owner/影响/下一取证，N01=NeedsEvidence、Confirmed0。SourceLocated、Reviewed（有限静态）、CandidateOnly / NeedsEvidence分开登记；常量输出、空指针HR、状态准入及能力位合同仍待证，不推Equivalent、Passed、缺实现、NotImplemented或确定缺陷，不修复。

报告全文回读后实际勾选[真实方法框002](../../checklists/m01-av/methods-c03-002.md)M021–M023并全文回读1–28，页末Reviewed8/known15、NotReviewed7（M024–M030）；[库存002](../../inventory/m01-av/methods-c03-002.md)同步三行同一methodId的Reviewed及报告链接，写后全文回读1–23；[types-c03](../../inventory/m01-av/types-c03.md)补三报告链接并写后回读23–31全部改段，不复制动态累计。唯一累计821→823→826，known860不变；C03 18→20→23/57，余34项NotReviewed。仅三项新增有限方法审查，M019/M020不重复计数，共享Progress槽不使M024自动Reviewed。

- [ ] C03其余34方法行为审查：NotReviewed。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

本批止于M023；下一M024 / M01-F026-M024 `HRESULT STDMETHODCALLTYPE CFakePP::GetBufferingProgress(__out_ecount(1) double *pProgress)`仅沿用库存位置cpp639–653 / h132–134，NotReviewed、框未勾，不自动领取。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。唯一串行，无子委派、终端脚本、运行、构建测试、源码/expected修改或artifacts整理；x86/x64/托管NotRun，revision/hash Unknown。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段全部结束且另获授权。以下“当前”均为历史节点，不作当前调度。

## 当前 C03 M019–M020既有报告登记：M01 Reviewed823/known860，C03 Reviewed20/known57

已全文回读[M019 SetBalance](M01-C03-M019.md)1–25及[M020 SetIsScrubbingEnabled](M01-C03-M020.md)1–23，核对完整签名、methodId及库存范围；仅登记已有成果一次，821→823，known860不变，C03 18→20/57，余37项NotReviewed。真实[方法框002](../../checklists/m01-av/methods-c03-002.md)两勾、[库存002](../../inventory/m01-av/methods-c03-002.md)两行Reviewed及[types-c03](../../inventory/m01-av/types-c03.md)两报告链接均实际写入并立即回读。框002页末Reviewed5/known15、NotReviewed10。两报告各N01 NeedsEvidence、Confirmed0；source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence。不推Equivalent、Passed、缺实现或NotImplemented，不修复。

- [ ] 实际DBG配置、必要支持及仅声明闭包验收：Unknown / NeedsEvidence。
- [ ] 候选映射及C03/M01/全部13模块第二阶段父验收：Unknown。

本批后续仅M021–M023，独立报告实际写入且全文回读后才勾框登记，不自动领取M024以后。完整M01分母Unknown / MethodInventoryIncomplete；known不是覆盖率。唯一串行，无委派、终端脚本、运行、构建测试、源码/expected修改；x86/x64/托管NotRun，revision/hash Unknown。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段全部结束且另获授权。以下“当前”均为历史节点。

## 当前 C03 M016–M018既有报告登记：M01 Reviewed821/known860，C03 Reviewed18/known57

已全文回读既有[M016 GetNaturalHeight](M01-C03-M016.md)1–23、[M017 GetNaturalWidth](M01-C03-M017.md)1–23、[M018 SetVolume](M01-C03-M018.md)1–25，并核对真实[方法框002](../../checklists/m01-av/methods-c03-002.md)与[库存002](../../inventory/m01-av/methods-c03-002.md)所列完整签名及methodId。三报告及三勾原已存在，仅补登记一次，不新审、不新增实质结论。三报告各N01=NeedsEvidence、Confirmed0；source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence。不推Equivalent、Passed、缺实现、NotImplemented或确定缺陷，不修复。

四文档实际同步：库存002三行Reviewed及报告链接；[types-c03](../../inventory/m01-av/types-c03.md)补三报告及002入口，不复制动态累计；框002保留M016–M018三勾、M019未勾并将本页计数置于最后；本唯一索引更新累计。各文档写后立即回读全部改段，框002全文回读1–28，页末Reviewed3/known15、NotReviewed12。累计818→821，known860不变；C03 15→18/57，余39项NotReviewed。仅登记已有成果，不重复计数。

- [ ] C03其余39方法行为审查：NotReviewed。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一M019 / M01-F026-M019 `HRESULT STDMETHODCALLTYPE CFakePP::SetBalance(double dblBalance)`，清单位置cpp562–574 / h112；NotReviewed、框未勾，仅定位，不自动领取。本次仅完成M016–M018已有报告登记，无子委派、终端脚本、运行、构建测试、源码读取或修改。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率；x86/x64/托管NotRun，revision/hash Unknown。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段全部结束且另获授权。以下“当前”均为历史节点，不作当前调度。

## 当前 C03 M014–M015既有交付登记：M01 Reviewed818/known860，C03 Reviewed15/known57

已全文回读既有[M014 Pause](M01-C03-M014.md)1–23、[M015 SetRate](M01-C03-M015.md)1–25，以及真实方法框001和inventory001，确认两方法已有报告、勾框及Reviewed行，仅补累计和types链接，不重计审查。816→818，known860不变；C03 13→15/57，余42项NotReviewed。两报告N01=NeedsEvidence，Confirmed0；source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence。不推等价、缺实现或NotImplemented，不修复。

- [ ] 必要支持、实际DBG配置及候选映射验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

本任务后续仅M016–M018，独立报告全文回读后再勾框登记。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。唯一串行，无委派、终端脚本、运行、构建测试、源码/expected修改；x86/x64/托管NotRun，revision/hash Unknown。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段全部结束且另获授权。以下“当前”均为历史节点。

## 当前 C03 M011收尾及M012–M013文档闭环：M01 Reviewed816/known860，C03 Reviewed13/known57

先全文回读既有[M011 Start](M01-C03-M011.md)1–23及真实方法框，补库存旧账，实际写入并回读下方814节点；M011仅补登记一次。随后仅定向确认Stop cpp383–399 / h102、Close cpp408–417 / h100，以及Shutdown宏、一致性、日志Open和必要candidate控制/seek/关闭局部，不重复广查所有provider，支持读取不另计Reviewed。

已分别实际新建独立短报告[M012 Stop](M01-C03-M012.md)、[M013 Close](M01-C03-M013.md)，每份写后立即全文回读1–25。两报告各含完整原体行为、有限candidate边界、独立N01 NeedsEvidence、owner/影响/下一取证；Confirmed0。Stop同步清帧/忽略通知HR与candidate异步seek完成未证对应；Close日志配对/先fclose后Stop与candidate异步资源关闭合同待证。不推Equivalent、Passed、NotImplemented、缺实现或确定缺陷，不创建无证问题单，不修复。

报告全文回读后已实际勾选[真实方法框001](../../checklists/m01-av/methods-c03-001.md)M012/M013，同步[inventory001](../../inventory/m01-av/methods-c03-001.md)同一methodId及报告链接，两文件各写后立即全文回读1–26、1–23；[types-c03](../../inventory/m01-av/types-c03.md)仅补既有M009–M011与新增M012–M013报告链接，写后全文回读1–31，不复制动态累计。唯一累计：813→814→816，known860不变；C03 10→11→13/57，余44项NotReviewed。source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence。

- [ ] C03其余44方法行为审查：NotReviewed。
- [ ] 实际DBG配置、包含链、仅声明及必要支持闭包验收：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射与N项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一真实签名仅取本次已回读清单：M014 / M01-F026-M014 `HRESULT STDMETHODCALLTYPE CFakePP::Pause()`，cpp426–442 / h181；NotReviewed、框未勾，仅定位不自动领取。本任务仅两方法及旧账，未审M014。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。唯一串行，无委派、终端脚本、运行、源码/expected修改或artifacts整理；x86/x64/托管NotRun，revision/hash Unknown。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段全部结束且另获授权。以下“当前”全部为历史节点，不作当前调度。

## 当前 C03 M011旧账登记：M01 Reviewed814/known860，C03 Reviewed11/known57

已全文回读[M011 Start](M01-C03-M011.md)1–23及真实[方法框001](../../checklists/m01-av/methods-c03-001.md)1–26，确认M011已勾而库存/累计未登记；补齐[inventory001](../../inventory/m01-av/methods-c03-001.md)同一methodId、Reviewed及报告链接并全文回读1–23。仅登记既有成果一次：813→814，known860不变；C03 10→11/57，余46项NotReviewed。N01=NeedsEvidence，Confirmed0；source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence，不推等价、Passed、NotImplemented或缺实现，不修复。

- [ ] 支持、实际DBG配置及候选映射验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一仅本任务M012 Stop（cpp383–399 / h102）及M013 Close（cpp408–417 / h100），分别报告后再登记。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。唯一串行，无委派、终端脚本、运行、源码修改或artifacts整理；x86/x64/托管NotRun。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段全部结束且另获授权。以下“当前”全部为历史节点。

## 当前 C03 M009–M010恢复登记：M01 Reviewed813/known860，C03 Reviewed10/known57

已全文回读[M009](M01-C03-M009.md)、[M010](M01-C03-M010.md)各1–21，核实fakepp.cpp271–285、298–316及fakepp.h96–102、185真实签名。两份既有报告仅补登记，不重造审查成果；已勾[方法框](../../checklists/m01-av/methods-c03-001.md)并同步[inventory](../../inventory/m01-av/methods-c03-001.md)，两文件写后全文回读。811→813，known860不变；C03 8→10/57，余47项NotReviewed。各独立N01=NeedsEvidence，Confirmed0，不造无证问题单。

- [ ] 支持、DBG实际配置及候选映射闭包：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一仅本任务M011 / M01-F026-M011 `HRESULT STDMETHODCALLTYPE CFakePP::Start()`，cpp325–374 / h180；随后限定M012–M013，不扩范围。source=SourceLocated，review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence；不推等价或NotImplemented，不修复。x86/x64/托管NotRun；完整M01分母Unknown / MethodInventoryIncomplete。GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段完成且另获授权。以下“当前”均为历史节点。

## 当前 C03 M004–M008本批文档闭环：M01 Reviewed811/known860，C03 Reviewed8/known57

先全文核签名读取既有M004–M007四份独立报告各1–21，实际勾选方法框并登记inventory；每文件写后立即全文回读，再写入并回读下方810/known860、C03 7/57节点。随后仅确认M008原体fakepp.cpp212–264、h180–232、必要通知支持cpp271–285，以及候选IndependentVideoPlaybackOwner.cs327–387、389–430（补读截断），未扩查全系统。支持读取不另计Reviewed，M009仍未审未勾。

新建独立短报告[M008 ThreadProc](M01-C03-M008.md)，写后立即全文回读1–21；含完整source行为、candidate局部比较及独立N01 NeedsEvidence。四份已登记报告：[M004](M01-C03-M004.md)、[M005](M01-C03-M005.md)、[M006](M01-C03-M006.md)、[M007](M01-C03-M007.md)。本批五份各自N01均NeedsEvidence，Confirmed0；不创建无证问题单，不推Equivalent/Passed/NotImplemented、缺实现或确定缺陷，不修复。

M008报告回读后已实际勾选[真实方法框001](../../checklists/m01-av/methods-c03-001.md)，同步[inventory001](../../inventory/m01-av/methods-c03-001.md)同一methodId及独立报告链接；[types-c03](../../inventory/m01-av/types-c03.md)仅补M004–M008报告链接，不复制累计。每文件写后立即全文回读（分别1–26、1–23、1–31），本索引最后写入并立即回读新增节。累计仅本批既有四项登记+4、新报告一项+1：806 → 810 → 811，known860不变；C03 3/57 → 7/57 → 8/57，余49项NotReviewed。

source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。下方旧“当前”全部为历史，不作当前调度。

- [ ] C03全部57方法行为审查：余49项NotReviewed。
- [ ] 实际DBG配置、包含链、必要支持及仅声明支持闭包：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及待证项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

下一仅定位M009 / M01-F026-M009 `void CFakePP::NotifyVideoResource()`，cpp271–285 / h185；本批仅作支持读取，未行为审查、不自动领取、不扩范围。唯一串行，无委派、终端脚本、运行、源码修改或artifacts整理；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。

## 当前 C03 M004–M007既有报告登记：M01 Reviewed810/known860，C03 Reviewed7/known57

已全文核签名读取独立报告[M004](M01-C03-M004.md)、[M005](M01-C03-M005.md)、[M006](M01-C03-M006.md)、[M007](M01-C03-M007.md)各1–21；已实际勾选[方法框001](../../checklists/m01-av/methods-c03-001.md)四行并登记[inventory001](../../inventory/m01-av/methods-c03-001.md)同一methodId及报告链接，两文件写后立即全文回读。仅登记四份既有成果：806/known860 → 810/known860，C03 3/57 → 7/57；known不变，余50项NotReviewed。各报告独立N01均NeedsEvidence，Confirmed0，不创建无证问题单。

source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence。不推Equivalent/Passed/NotImplemented、缺实现或确定缺陷，不修复。下一仅本批M008 `void CFakePP::ThreadProc()`，cpp212–264 / h186，尚未写独立报告、框未勾；仅确认必要source/candidate局部，不扩范围。以下旧“当前”均为历史，不作当前调度。

- [ ] 实际DBG配置、包含链、必要支持及仅声明支持闭包：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及C03/M01/全部13模块第二阶段父验收：Unknown。

完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。唯一串行，无委派、终端脚本、运行、源码修改或artifacts整理；x86/x64/托管NotRun，revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。

## 当前 C03 首三方法交付登记：M01 Reviewed806/known860，C03 Reviewed3/known57

先全文读既有[M001构造报告](M01-C03-M001.md)1–25，实际勾框并登记inventory，写后回读，再登记804/known860、C03 1/57节点并回读。随后仅精确确认M002析构cpp59–77、M003 Initialize cpp86–94及必要生命周期/候选局部，不重新展开全renderer；支持读取不另计Reviewed。

已新写独立短报告[M002析构](M01-C03-M002.md)、[M003 Initialize](M01-C03-M003.md)，均写后全文回读1–25；各含source完整原体、candidate有限比较、差异及独立N01 NeedsEvidence。Confirmed0，不创建无证问题单，不引用约定而未建文件，不推Equivalent/Passed/NotImplemented、缺实现或确定缺陷，不修复。

已实际同步并每文件写后全文回读：[真实方法框001](../../checklists/m01-av/methods-c03-001.md)1–26（仅M001–M003已勾）、[inventory001](../../inventory/m01-av/methods-c03-001.md)1–23（同一methodId关联各独立报告）、[types-c03](../../inventory/m01-av/types-c03.md)1–31（仅链接，不复制累计）。本索引最后写入并立即回读新增节。仅既有M001登记+1、新报告M002/M003各+1：803/known860 → 804/known860 → 806/known860；C03 0/57 → 1/57 → 3/57，known不变；余54项NotReviewed。

source=SourceLocated；review=Reviewed（仅首三方法有限静态）；mapping=CandidateOnly / NeedsEvidence。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。以下旧“当前”和队列均为历史，不作当前调度。

- [ ] C03全部57方法行为审查：尚余54项NotReviewed。
- [ ] 实际DBG配置、包含链、必要支持及仅声明支持闭包：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及待证项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01/全部13模块第二阶段父验收：Unknown。

精确下一首仅定位：C03 M004 / M01-F026-M004 `HRESULT CFakePP::VerifyConsistency()`，fakepp.cpp103–120 / fakepp.h184，真实框001未勾；未审、不自动领取、不扩范围。

唯一串行；无委派、终端脚本、运行、源码修改或artifacts整理。x86/x64/托管NotRun；revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权，禁止模块或批次提前修复。

## 当前 C03 M001已写报告登记：M01 Reviewed804/known860，C03 Reviewed1/known57

已全文读[M001报告](M01-C03-M001.md)1–25，并实际勾选[方法框001](../../checklists/m01-av/methods-c03-001.md)M001、登记[inventory001](../../inventory/m01-av/methods-c03-001.md)同一methodId；两文件写后均全文回读。仅登记既有成果，Reviewed+1、known+0。source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence，Confirmed0，不推Equivalent/Passed/NotImplemented或缺实现。下一仅M002、M003必要生命周期局部；不扩范围。

支持/配置/映射及C03/M01/全部13模块第二阶段父验收Unknown未勾。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。x86/x64/托管NotRun，revision/hash Unknown；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。下文均为历史节点，不作当前调度。

## 当前 C03 完整方法目录补齐：M01 Reviewed803/known860，C03 Reviewed0/known57

本次仅C03完整目录与未勾方法框，不做行为审查。先全文回读既有[inventory003](../../inventory/m01-av/methods-c03-003.md)1–21，并回读001、002；沿用前位已完整读取的fakepp.h/cpp，定向核准h82、189–192五个手写inline，h49的DECLARE_COM_BASE三个COM体（milcom.h53–57），h37的DECLARE_METERHEAP_CLEAR六个allocation体（MemUtils.h229–235）。实际合计43+5+3+6=57，不把宏共享支持重复计数。

已实际写入并每页立即全文回读：[inventory004](../../inventory/m01-av/methods-c03-004.md)1–29、[types-c03完整目录](../../inventory/m01-av/types-c03.md)1–31；完整签名未勾框[001](../../checklists/m01-av/methods-c03-001.md)1–26、[002](../../checklists/m01-av/methods-c03-002.md)1–26、[003](../../checklists/m01-av/methods-c03-003.md)1–24、[004](../../checklists/m01-av/methods-c03-004.md)1–27。四页分别15、15、13、14项，唯一methodId为F026-M001–M043和F027-M001–M014，共57个方法框全部未勾；支持和父验收框亦全部未勾。无C03审查报告，未将枚举读取计Reviewed。本唯一index最后更新，写后立即回读当前节。

仅known+57、Reviewed+0：原M01 Reviewed803/known803 → Reviewed803/known860；C03 Reviewed0/known57。source=SourceLocated；review=NotReviewed；候选仅粗入口VideoComposition.cs / IndependentVideoPlaybackOwner.cs，CandidateOnly / NeedsEvidence，未扩查、未逐方法映射。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率；不推Equivalent/Passed/NotImplemented。以下所有旧“当前”和调度均为历史，本节为唯一当前状态。

- [ ] C03全部57方法行为审查：NotReviewed；方法框未勾。
- [ ] 宏配置、实际包含链、必要支持及仅声明支持闭包：Unknown / NeedsEvidence。
- [ ] 候选逐方法映射及既有待证项闭包验收：Unknown / NeedsEvidence。
- [ ] C03/M01及全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权，期间不修复。

精确下一首：C03 M001 / M01-F026-M001 `CFakePP::CFakePP(MediaInstance *pMediaInstance)`，`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/fakepp.cpp`:29–50，声明同目录fakepp.h:177；真实框001首项。仅定位，不自动领取行为审查。

唯一串行；无委派、终端脚本、任何运行、源码修改或artifacts整理。x86/x64/托管NotRun；revision/hash Unknown。

## 历史 C02 M027–M031既有报告登记闭环：Reviewed803/known803，C02 Reviewed31/known31

[最后五宏独立段报告及N027–N031](M01-C02-M027-M031.md)已完整实读1–68（分段1–22、23–42、43–68补齐工具截断），与真实[框004](../../checklists/m01-av/methods-c02-004.md)及[inventory004](../../inventory/m01-av/methods-c02-004.md)完整签名逐项核对：M027–M031分别为M01-F022-M002/H002至M006/H006，不创设F021-M027。已实际勾选五个Reviewed框并逐项补独立报告链接，框004写后立即全文回读1–14；inventory004五行已登记Reviewed及候选局部、报告链接，Reviewed6/known6，写后立即全文回读1–14；[types](../../inventory/m01-av/types-c02.md)已补报告链接及登记说明，写后立即全文回读1–17。本唯一index最后写入并立即回读当前节。

仅本批既有五项Reviewed+5、known+0：M01 Reviewed803/known803，C02 Reviewed31/known31；C02已枚举31体均完成有限静态Reviewed登记。source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0、NotImplemented0。必要支持不另计；完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。Reviewed不等于Equivalent/Passed，不确认缺陷或缺实现，不修复。以下旧“当前”及调度全部为历史。

- [ ] N027–N031及全部既有待证项、支持/配置/映射闭包验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。

本次仅四份文档状态同步；无新源码读取、委派、终端脚本、任何运行、源码修改或artifacts整理；x86/x64/托管NotRun，revision/hash Unknown。下一C03仅保留计划名，不展开、不读取原体、不建立方法分母、不领取或计Reviewed。

## 历史 C02 M022–M026既有报告登记闭环：Reviewed798/known803，C02 Reviewed26/known31

[五独立段报告](M01-C02-M022-M026.md)已完整实读1–74（首段工具截断后从33续读），与真实003四签名及004首宏F022-M001/H001逐项核对。已勾真实框003四项、004一项并各写后全文回读；inventory003 Reviewed9/known9、004 Reviewed1/known6，逐行补报告/候选链接并写后全文回读；[types](../../inventory/m01-av/types-c02.md)补报告链接并写后全文回读。本index最后登记后立即回读。

仅既有五项Reviewed+5、known+0：M01 Reviewed798/known803、C02 Reviewed26/known31；余M027–M031对应F022-M002/H002至M006/H006尚NotReviewed。source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0、NotImplemented0。必要支持不另计；完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。以下旧“当前”及调度全部为历史。

- [ ] N022–N026及既有待证项、支持/配置/映射验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

唯一串行；无委派、终端脚本、任何运行、源码修改或artifacts整理；x86/x64/托管NotRun，revision/hash Unknown。先闭环后开始最后五宏，不由旧报告支持直接填框。

## 历史 C02 M017–M021 五方法交付：Reviewed793/known803，C02 Reviewed21/known31

先将既交付M012–M016补记为788/803、C02 16/31并立即回读，不重审旧源码；随后按真实inventory003完成本批有限五方法。[主报告：M017–M021及独立N017–N021](M01-C02-M017-M021.md)已实际写入，按1–25、26–48、49–70全文回读。default；GetStopPosition cpp337–349/h103–105、SetRate cpp351–363/h107–109、GetRate cpp365–377/h111–113、GetDuration cpp379–391/h115–117、GetAvailable cpp393–406/h119–122，五个完整原体和声明均已读取。候选A/B全文及直接C接口/COM槽表、Rate/BeginPlay、Length/QueryLength、Progress和必要错误/引用局部有限追踪；不扩全EVR。

报告全文回读后才勾[真实框003](../../checklists/m01-av/methods-c02-003.md)五项，写后立即全文回读1–18；[inventory003](../../inventory/m01-av/methods-c02-003.md)完整签名、Reviewed、独立段/问题链接及本页Reviewed5/known9已写后立即全文回读1–17；[types](../../inventory/m01-av/types-c02.md)只增报告链接，写后立即全文回读1–17。本唯一index最后写入并立即回读当前节。

仅M017–M021贡献Reviewed+5、known+0：M01 Reviewed793/known803，C02 Reviewed21/known31，余10项NotReviewed。支持局部不另计Reviewed。source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0。原侧五体明确直接inner转发，跨层合同未证；不推Equivalent/NotImplemented、缺实现或确认偏差，不修复。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。以下旧“当前”和调度均为历史；M022及后续不自动领取。

报告内独立待证：N017停止位置定义/输出，N018倍率接受域/阶段/应用时点，N019目标与生效倍率回读，N020时长单位/未知及阶段错误，N021可用窗口/双输出合同。每项均含证据、缺口、影响及有限后续，无悬空问题单。

- [ ] N017–N021及既有待证项、支持/配置/映射验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

唯一串行；无子委派、终端脚本、任何运行、源码修改或artifacts整理。x86/x64/托管NotRun；revision/hash Unknown。

## 历史 C02 M012–M016 登记收尾：Reviewed788/known803，C02 Reviewed16/known31

已交付[五方法独立报告及N012–N016](M01-C02-M012-M016.md)本次仅全文读取报告1–68，不重审旧源码。沿用其已交付真实框及inventory；types已有报告链接。相对783/803、C02 11/31，仅既交付五方法贡献Reviewed+5、known+0，现M01 Reviewed788/known803、C02 Reviewed16/known31，余15项NotReviewed。M017–M021尚未计入。本唯一index先写后立即回读，再进行后续有限五方法。

source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0。必要支持不另计Reviewed；完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。以下旧“当前”均为历史。

- [ ] N012–N016及既有待证项、支持/配置/映射验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

唯一串行；不子委派、不用终端脚本、不运行、不修改源码、不整理artifacts。x86/x64/托管NotRun，revision/hash Unknown。

## 历史 C02 M007–M011 登记收尾：Reviewed783/known803，C02 Reviewed11/known31

既交付[五独立段报告及N007–N011](M01-C02-M007-M011.md)、真实框及inventory行沿用，不重复源码审查。本次仅补唯一index及[types报告链接](../../inventory/m01-av/types-c02.md)，每文件写后立即回读。相对778/803、C02 6/31节点，既交付五方法贡献Reviewed+5、known+0；M01 Reviewed783/known803，C02 Reviewed11/known31，余20项NotReviewed。M012–M016为本次后续有限范围，尚未在本节点计入。

source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0。必要支持不另计Reviewed。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；不推Equivalent/NotImplemented、缺实现或修复。以下所有旧“当前”和调度均为历史。

- [ ] N007–N011及既有待证项、支持/配置/映射验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

唯一串行；无子委派、终端脚本、运行、源码修改或artifacts整理。x86/x64/托管NotRun，revision/hash Unknown。

## 历史 C02 M002–M006 五方法交付：Reviewed778/known803，C02 Reviewed6/known31

主交付[五方法独立短段报告](M01-C02-M002-M006.md)已实际写入，1–22、23–44、45–64分段全文回读。仅default、CEvrFilterWrapper：M002 SwitchToInnerIMediaSeeking（cpp68–76/h37–40）、M003 AddRef（cpp83–90/h45）、M004 Release（cpp92–111/h46）、M005 QueryInterface（cpp113–143/h47）、M006 GetCapabilities（cpp149–175/h52–54）。五个完整原体及声明已核对，报告分别记录状态切换、原子引用、归零析构、聚合QI委派、能力位阶段/输出/HRESULT和必要锁边界。候选除原清单SystemMediaSource/VideoComposition外，直接定位IndependentMediaIdentity的Query/AddRef/Release及24槽表；仅取实际必要局部，不要求证明全EVR。

报告全文回读后已实际勾[真实框001](../../checklists/m01-av/methods-c02-001.md)五项并立即全文回读1–17；已同步[inventory001](../../inventory/m01-av/methods-c02-001.md)五行完整签名、Reviewed和独立段/待证项链接，本页Reviewed6/known8，写后立即全文回读1–16。[types](../../inventory/m01-av/types-c02.md)仅保留清单及索引链接，不复制动态累计，写后立即全文回读1–17。本唯一index最后登记，写后立即回读本节；以下全部旧“当前”、计数和调度均为历史。

相对773/803、C02 1/31节点，仅M002–M006贡献Reviewed+5、known+0：M01 Reviewed778/known803，C02 Reviewed6/known31，余25项NotReviewed。必要支持局部不另计Reviewed，不勾其方法框。source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0。不推Equivalent/NotImplemented、不推缺实现、不确认偏差、不修复。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。

真实待证项均在报告内独立记录：N002切换阶段/寿命映射、N003引用身份/并发调用域、N004聚合寿命/异步关闭完成、N005接口集合/控制IUnknown/参数合同、N006能力位/阶段/失败输出。各段含证据、缺口、影响和有限后续动作，无悬空外部问题单；M001既有N01–N03继续待证。

- [ ] N002–N006及既有N01–N03、支持/配置/映射验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

唯一串行；无子委派、终端脚本、构建测试发布或任何运行、源码修改、artifacts整理。x86/x64/托管NotRun，revision/hash Unknown。本轮止于五方法登记闭环，M007及后续不自动领取。

## 历史 C02 Create 单方法交付：Reviewed773/known803，C02 Reviewed1/known31

已实际创建[独立报告M01-C02-M001](M01-C02-M001.md)，写后分段全文回读1–59；仅M01-F021-M001 `static HRESULT CEvrFilterWrapper::Create(__in UINT id, __deref_out CEvrFilterWrapper **ppCEvrFilterWrapper)`，cpp35–65/h30–35，default。报告记录原侧创建、初始化后发布、失败清理、引用释放与必要EVR类工厂局部；候选SystemMediaSource.Create仅有限证据，映射及差异NeedsEvidence，不要求本方法闭合全EVR。

报告全文回读后已实际勾[真实框001](../../checklists/m01-av/methods-c02-001.md)的M001，逐文件写后立即全文回读；已同步[inventory001](../../inventory/m01-av/methods-c02-001.md)方法行、报告/问题关联和页摘要Reviewed1/known8，以及[types](../../inventory/m01-av/types-c02.md)当前计数，均写后立即全文回读。本索引最后登记，写后立即回读当前节。共一份新报告、四份登记文档；无悬空外部问题单链接，问题关联为报告内独立N01创建身份/EVR映射、N02输出/错误/所有权、N03宏/配置/加载闭包，均含证据、缺口、影响及后续有限取证动作。

相对772/803节点仅Reviewed+1、known+0：M01 Reviewed773/known803，C02 Reviewed1/known31，余30项NotReviewed。构造/析构/Init/IUnknown/loader仅必要支持，不另计Reviewed、不勾其方法框。source=SourceLocated；review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0；不推Equivalent/NotImplemented、不确认偏差、不修复。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。

- [ ] N01–N03及支持/配置/映射证据验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

x86/x64/托管NotRun，revision/hash Unknown。无子委派、终端脚本、运行、源码修改或artifacts整理。M002仅为未领取未审续接标识，本任务不开放或执行新范围。以下所有旧“当前”、计数和调度均为历史。

## 历史 C02 清单合并：Reviewed772/known803，C02 Reviewed0/known31

已全文核读C02 [types](../../inventory/m01-av/types-c02.md)、inventory [001](../../inventory/m01-av/methods-c02-001.md)/[002](../../inventory/m01-av/methods-c02-002.md)/[003](../../inventory/m01-av/methods-c02-003.md)/[004](../../inventory/m01-av/methods-c02-004.md)及对应真实框四页。8+8+9+6=31，其中F021显式体25、F022宏体6；声明/定义去重，不重计共享宏定义。31项均未勾，清单展开不是行为Reviewed。

相对772/772节点，仅合并已落盘清单known+31：M01 Reviewed772/known803；C02 Reviewed0/known31。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。唯一当前领取M01-F021-M001 Create（cpp35–65/h30–35），仅一复杂方法；其余30项未审、未勾，不自动开放。以下旧“当前”、计数及下一项均为历史。

支持/配置/映射及C02/M01/全13模块父验收Unknown未勾；CandidateOnly / NeedsEvidence，不推Equivalent/NotImplemented或缺实现，不修复。x86/x64/托管NotRun，revision/hash Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。唯一串行，无子委派、终端脚本、运行、源码修改或artifacts整理。本登记写后立即回读，再进行单方法审查。

## 当前 C01 M024–M028 登记闭环：Reviewed772/known772，C01 Reviewed28/known28

本次仅同步三个文档，不新读源码：[M024–M028五独立段报告](M01-C01-M024-M028.md)1–66已分段全文读取；[真实框003](../../checklists/m01-av/methods-c01-003.md)1–18已全文读取，五项既有[x]的完整签名及定义/声明位置与报告、inventory逐项核对一致。报告及框未修改。

已实际落盘并逐文件写后立即回读：[inventory003](../../inventory/m01-av/methods-c01-003.md)五行Reviewed、报告段/I001证据链接及页摘要Reviewed10/known10，全文1–22回读；[I001](../../issues/m01-av/M01-C01-I001.md)当前新增节1–51分段完整回读，包含M024-N01引用配对/最终释放、M025-N01参数/执行错误、M026-N01取消身份/入场边界、M027-N01输出/队列消费合同、M028-N01参数借用/错误分层/在途关闭五证据、缺口、影响、置信边界和未勾验收门。本唯一index在前两文件写读完成后最后同步，写后立即回读当前节；以下全部旧计数、“当前”及下一项均为历史，不再作为现行调度。

相对767/23节点，仅登记既有五方法贡献Reviewed+5、known+0：M01 Reviewed772/known772，C01 Reviewed28/known28，C01已知未审0；本次新增源码审查0，不重复计数、不将支持局部另计Reviewed。完整M01分母Unknown / MethodInventoryIncomplete，known不是完整模块分母或覆盖率，28/28不代表组支持、等价或父验收通过。

五项source=SourceLocated、review=Reviewed（有限静态）、mapping/finding=NeedsEvidence，Confirmed0；不推Equivalent/NotImplemented、不推缺实现、不确认偏差、不修复。支持/配置/映射、I001及C01/M01/全部13模块第二阶段父验收Unknown/NeedsEvidence，保持未勾；revision/hash Unknown，x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。无委派、终端脚本、源码修改、构建测试发布或任何运行，未整理artifacts。

下一C02 — EvrFilterWrapper.cpp / EvrFilterWrapper.h仅保留组名，未领取、未展开、未读取其源码；本轮止于C01最后五方法既有报告登记闭环。

## 历史 C01 M017/M018 末索引同步：Reviewed762/known772，C01 Reviewed18/known28

本次仅同步两份既有独立报告：[M017 CancelAndReleaseTimer](M01-C01-M017.md)27行及[M018 DoCallbackThroughStateThread](M01-C01-M018.md)29行已全文回读；[真实框002](../../checklists/m01-av/methods-c01-002.md)两项既有[x]与[inventory002](../../inventory/m01-av/methods-c01-002.md)两行Reviewed、完整签名及定义/声明位置核对一致，页摘要Reviewed8/known8。未修改报告、真实框或inventory，未新审源码，必要支持局部不另计Reviewed。

[I001当前两项证据](../../issues/m01-av/M01-C01-I001.md#当前-m017m018-既有报告证据同步仅末登记)已实际写入并立即回读1–33：M017-N01取消协议与回调寿命、M018-N01状态线程提交与异步错误，包含报告证据、缺口、影响、置信边界及未勾验收门。本索引在该写读完成后同步，写后立即回读。仅编辑I001与本唯一review index两个文档；下列各批计数、下一项及“当前”字样均为历史，不作现行调度。

相对760/16节点仅登记既有M017/M018贡献Reviewed+2、known+0：M01 Reviewed762/known772，C01 Reviewed18/known28，已知未审10（M019–M028）。本次新增审查0，不重复计数；known保持772，C01 known保持28。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率，18/28不代表组支持、映射或父验收通过。

两项source=SourceLocated、review=Reviewed（有限静态）、mapping/finding=NeedsEvidence，Confirmed0；不推Equivalent/NotImplemented、不确认偏差、不推缺实现、不修复。支持/配置/映射、I001及C01/M01/全部13模块第二阶段父验收Unknown/NeedsEvidence，全部保持未勾；revision/hash Unknown，x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权，不提前修复，不以有限Reviewed替代等价认证。

唯一下项仅据[inventory003 M019](../../inventory/m01-av/methods-c01-003.md)仅读返回：M01-F010-M019 `TimerWrapper::PresenterInvoker::PresenterInvoker(void)`，ClockWrapper.cpp:818–825、ClockWrapper.h:123–125，default、无显式#if分体。仍NotReviewed、批次未领取；不读其源码、不开展审查、不勾Reviewed、不新增known。唯一串行，无委派、终端脚本、源码修改、构建测试发布或任何运行，未整理artifacts。

## 历史 C01 M012–M016 末索引收尾：Reviewed760/known772，C01 Reviewed16/known28

I001当前新增五证据已完整回读1–39，覆盖M012借用timer、M013启动恢复、M014关闭、M015调度取消及M016回调标记。其五独立段report、真实Reviewed框和inventory已交付，本次不重审、不重复计数。相对755节点仅沿用既有五方法Reviewed+5、known+0；M01 Reviewed760/known772，C01 Reviewed16/known28，已知未审12（M017–M028）。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。

五项NeedsEvidence、Confirmed0；不推Equivalent/NotImplemented、不确认偏差、不修复。支持/配置/映射、I001及C01/M01/全部13模块第二阶段父验收Unknown未勾；revision/hash Unknown，x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。下一仅串行有限审查M017/M018，不将先前支持读取算作已审；本索引写后立即回读。

## 历史 C01 M007–M011 既有报告登记闭环：Reviewed755/known772，C01 Reviewed11/known28

本轮仅收尾[M007–M011五方法独立段报告](M01-C01-M007-M011.md)的既有登记；报告已全文回读，按真实完整签名[inventory001](../../inventory/m01-av/methods-c01-001.md)/[inventory002](../../inventory/m01-av/methods-c01-002.md)核对。真实框[001](../../checklists/m01-av/methods-c01-001.md)M007–M010、[002](../../checklists/m01-av/methods-c01-002.md)M011既已勾选，本轮已核读，不重复勾选或计数；没有读取新源码，不把必要被调局部另计Reviewed。

已实际完成并逐文件写后立即回读：inventory001消除默认NotReviewed歧义，M007–M010逐行Reviewed，页摘要Reviewed10/known10；inventory002补M011 Reviewed、独立段及问题链接，页摘要Reviewed1/known8，M012–M018仍NotReviewed；[I001](../../issues/m01-av/M01-C01-I001.md)补M007-N01至M011-N01五项报告证据、缺口、影响、置信边界及未勾验收框，已分段全文回读。本索引为上述写读完成后的末登记，写后立即回读本当前节。其他页组/模块可变计数统一链接本节，不要求反复复制；[checklist index](../../checklists/m01-av/index.md)既有唯一入口已指向本索引，无需重复改写历史。

当前沿用已审登记M01 Reviewed755/known772、C01 Reviewed11/known28；相对前批750/6，本报告批次仅M007–M011贡献Reviewed5，known+0。本轮收尾不再次累加，新增审查0、known变化0；已知未审17（M012–M028）。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率，11/28不是支持或父验收通过。

五项mapping/finding=NeedsEvidence，Confirmed0：M007混合默认值/连续性，M008构造初态/创建前置，M009析构清理/回调寿命，M010初始化阶段/失败责任，M011计时器替换/取消/引用。NeedsEvidence不等于Equivalent或NotImplemented，不推缺实现、不确认偏差、不修复。支持/配置/映射、I001及C01/M01/全部13模块第二阶段父验收Unknown/NeedsEvidence未勾；revision/hash Unknown，x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

下一真实项仅从清单仅读：M01-F010-M012 `IMFTimer * TimerWrapper::GetUnderlyingTimerNoAddRef(void)`，ClockWrapper.cpp:348–355、ClockWrapper.h:80–83，default；来源[inventory002 M012](../../inventory/m01-av/methods-c01-002.md)及[真实框002](../../checklists/m01-av/methods-c01-002.md)。仍NotReviewed、框未勾、未领取，不读取其源码、不开展审查。唯一串行，无委派、终端脚本、源码修改、构建测试发布运行或artifacts整理。以下全部历史，不作当前计数或调度。

## 历史 C01 M002–M006 登记闭环：Reviewed750/known772，C01 Reviewed6/known28

本轮仅登记五份既有独立报告：[M002 GetUnderlyingClockNoAddRef](M01-C01-M002.md)、[M003 ClockPaused](M01-C01-M003.md)、[M004 ClockStopped](M01-C01-M004.md)、[M005 GetTime](M01-C01-M005.md)、[M006 GetRenderTime](M01-C01-M006.md)。五份均已全文回读（含M006尾部），按[真实清单完整签名](../../inventory/m01-av/methods-c01-001.md)逐项核对，不读新源码、不把必要局部或调用方另计Reviewed。

[真实签名框001](../../checklists/m01-av/methods-c01-001.md)M002–M006五框已实际勾选并立即全文回读；[inventory001](../../inventory/m01-av/methods-c01-001.md)五行已实际登记Reviewed（有限静态）、独立报告及问题链接，并立即全文回读；[I001](../../issues/m01-av/M01-C01-I001.md)已实际同步M002-N01至M006-N01五项证据、缺口与未勾验收框，并立即分段全文回读。本节是以上写读完成后的末索引登记，不是待执行承诺。

相对745仅Reviewed+5、known+0：M01 Reviewed750/known772；C01 Reviewed6/known28。M002借用指针/观察责任、M003暂停状态/冻结时间、M004停止通知/重置责任、M005取时状态/错误/连续性/单位、M006render默认值/候选调度入口均mapping=NeedsEvidence、finding=NeedsEvidence，Confirmed0。NeedsEvidence不等于Equivalent或NotImplemented，不推缺实现、不确认偏差、不修复。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率，6/28不是组支持或父验收。

支持/配置/映射、I001及C01/M01/全部13模块第二阶段父验收Unknown/NeedsEvidence未勾；revision/hash Unknown，x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不得提前修复。五份报告中的写后回读及登记前置现已兑现，不开放验收门。

下一真实项仅从清单仅读：M01-F010-M007 `HRESULT TimerWrapper::GetMixTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey)`，cpp:248–256、h:100–104；仍NotReviewed、框未勾，不读取其源码、不领取审查。唯一串行，无委派、终端脚本、源码修改、构建测试发布运行或artifacts整理。以下均历史，不作当前计数或调度。

## 历史 C01 首方法闭环：Reviewed745/known772，C01 Reviewed1/known28

唯一M01-F010-M001 `void TimerWrapper::SetUnderlyingClock(__in IMFClock *pIMFClock)` 已完成原完整体F010:18–41及candidate clock绑定/引用/锁/初始化错误必要局部有限静态审查。[独立shortreport](M01-C01-M001.md)已实际完整写入并按1–18、19–30全文回读；[I001](../../issues/m01-av/M01-C01-I001.md)已真实创建并全文回读；随后[真实签名框001](../../checklists/m01-av/methods-c01-001.md)仅M001勾选并全文回读，[inventory001](../../inventory/m01-av/methods-c01-001.md)仅M001更新Reviewed及报告/问题链接并全文回读。本节是上述证据写读后的唯一末索引登记。

相对下方清单登记仅Reviewed+1、known+0：M01 Reviewed745/known772；C01 Reviewed1/known28。M001-N01 clock绑定责任、替换引用/同步和初始化失败合同为CandidateOnly/NeedsEvidence，Confirmed0；不判Equivalent/NotImplemented/确认偏差，不推缺实现、不修复。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率，1/28不是组支持验收。

支持/配置/映射、问题及C01/M01/全部13模块第二阶段父验收Unknown/NeedsEvidence未勾；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段完成且另获授权。下一真实清单项仅M01-F010-M002 `IMFClock * TimerWrapper::GetUnderlyingClockNoAddRef(void)`，cpp:43–50、h:70–73，仍NotReviewed；本轮不领取，不展开全时钟系统。唯一串行，无委派、终端脚本、源码修改、构建测试发布运行或artifacts整理。下方均历史，不作当前计数/调度。

## 当前 C01 清单登记：Reviewed744/known772，C01 Reviewed0/known28

已实际核读[类型/去重](../../inventory/m01-av/types-c01.md)、三页完整签名inventory [001](../../inventory/m01-av/methods-c01-001.md)/[002](../../inventory/m01-av/methods-c01-002.md)/[003](../../inventory/m01-av/methods-c01-003.md)及对应真实框[001](../../checklists/m01-av/methods-c01-001.md)/[002](../../checklists/m01-av/methods-c01-002.md)/[003](../../checklists/m01-av/methods-c01-003.md)。定义ID M01-F010-M001–M028按10+8+10唯一登记，声明不重复计数；28项均NotReviewed且框未勾。相对E08末节点仅known+28、Reviewed+0：M01 Reviewed744/known772；C01 Reviewed0/known28。完整M01分母Unknown / MethodInventoryIncomplete，known不代表覆盖率。

下一仅M01-F010-M001 `void TimerWrapper::SetUnderlyingClock(__in IMFClock *pIMFClock)`，F010:18–41；先独立shortreport写后全文读，再登记Reviewed。支持/配置/映射及问题验收NeedsEvidence，C01/M01/全部13模块第二阶段父验收Unknown未勾；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段完成且另获授权。不判等价/缺实现，不修复；唯一串行，无委派、终端脚本、源码修改或运行。下方为历史计数与调度。

## 当前 E08 末批闭环：Reviewed744/known744，E08 Reviewed6/known6

[末批三个独立方法段](M01-E08-M004-M006.md)已实际写入并分段全文回读；M004完整非负时间谓词、M005完整索引谓词及BYTE原子写注释边界、M006完整预期时间域谓词，均直接核原体与candidate时间/pending/锁内Frame快照和必要视图转换/CAS局部，不要求全sample系统闭包。[真实完整签名框](../../checklists/m01-av/methods-e08.md)M004–M006及六原体有限Reviewed汇总框已勾并全文回读；[inventory](../../inventory/m01-av/methods-e08.md)三行Reviewed、独立段链接及边界已写后全文读；[I001末批三项证据](../../issues/m01-av/M01-E08-I001.md#末批-m004m006)已写后全文读。本节为上述写读闭环的唯一末索引登记。

相对741仅Reviewed+3、known+0：M01 Reviewed744/known744；E08 Reviewed6/known6。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率，6/6不是E08支持或父验收。M004-N01零/负值与相对过滤、M005-N01三槽/invalid/noPause及原子可见性、M006-N01内部负哨兵与诊断配置对应均CandidateOnly/NeedsEvidence，Confirmed0；不判Equivalent/NotImplemented/确认偏差，不推缺实现、不修复。

映射/支持/配置、I001及E08/M01/全部13模块第二阶段父验收仍Unknown/NeedsEvidence且未勾；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。按[真实总queue串行顺序](../../plans/m01-av/queue.md)及[queue-c首行](../../plans/m01-av/queue-c.md)，下一组名仅仅读为C01（F010 ClockWrapper.cpp / F011 ClockWrapper.h）；未展开该组清单、源码或审查，未新增known。唯一串行，无委派、终端脚本、源码修改、构建测试发布运行或artifacts整理。以下均历史，不作当前计数或调度。

## 历史 E08 第一批闭环：Reviewed741/known744

[第一批三个独立方法段](M01-E08-M001-M003.md)已写后全文回读；[真实框](../../checklists/m01-av/methods-e08.md)M001–M003已勾并写后读，[inventory](../../inventory/m01-av/methods-e08.md)三行Reviewed已写后读；[实际创建I001](../../issues/m01-av/M01-E08-I001.md)三项NeedsEvidence已写后全文读。相对738仅Reviewed+3、known+0：M01 Reviewed741/known744，E08 Reviewed3/known6；完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。

CandidateOnly/NeedsEvidence、Confirmed0；支持/配置/映射、I001及E08/M01/全部13模块第二阶段父验收Unknown未勾。x86/x64/托管NotRun；不判等价/缺实现/确认偏差，不修复。Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。下一仅本组M004–M006，按3段报告写后全文读→真实框/inventory写读→I001及本唯一index写读；不要求全sample系统闭包。唯一串行，无委派、终端脚本、源码修改、运行或artifacts整理。以下均历史，不作当前调度。

## 当前 E08 六inline清单已写回读：Reviewed738/known744

按[真实queue-e E08](../../plans/m01-av/queue-e.md)直接全文核F055 SampleQueue.inl:1–116，确认六个可执行inline，两个TranslateViewState按参数区分重载；F054:190–206、242–258仅声明，284包含不新增owner，F053 E07不重复计数。[types-e08](../../inventory/m01-av/types-e08.md)、[methods-e08短页](../../inventory/m01-av/methods-e08.md)、[完整签名checklist](../../checklists/m01-av/methods-e08.md)已逐页真实写入后立即全文回读；六个唯一ID M01-F055-M001–M006、完整签名、定义/声明范围、配置边界及candidate入口NeedsEvidence均已登记，六项NotReviewed且真实框全部未勾。

相对下段E07末索引闭环，仅known+6、Reviewed+0：M01 Reviewed738/known744；E07 Reviewed25/known25；E08 Reviewed0/known6。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。E07末四份旧报告不重复新审；本轮容量止于六方法可执行清单，不开展首方法独立review。下一从M01-F055-M001 `static inline SampleQueue::StateViewLogicalSample SampleQueue::TranslateViewState(__in LONG viewState)`（F055:25–43）开始；先独立核原体/candidate必要局部及报告写后全文读，再勾真实框、写读inventory并登记本唯一index，不能将本轮源码全文读取冒作Reviewed。

全部CandidateOnly/NeedsEvidence、Confirmed0；支持/配置/映射、问题及E08/E07/M01/全部13模块第二阶段父验收Unknown/NeedsEvidence未勾。x86/x64/托管NotRun；不判Equivalent/NotImplemented/确认偏差，不修复。Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。唯一串行，无子委派、终端脚本、源码修改、运行或artifacts整理。以下为登记历史，不作当前调度。

## 历史 E07 M022–M025既有报告末索引登记：738节点

[M022](M01-E07-M022.md)、[M023](M01-E07-M023.md)、[M024](M01-E07-M024.md)、[M025](M01-E07-M025.md)四份既有报告已全文回读；[真实完整签名框003](../../checklists/m01-av/methods-e07-003.md)四项Reviewed勾选、[inventory003](../../inventory/m01-av/methods-e07-003.md)四行Reviewed及[I001四项证据](../../issues/m01-av/M01-E07-I001.md#m022m025有限静态证据)已真实核对。仅补末索引，不重审、不重复计数；相对734登记既有Reviewed4、known0。M01 Reviewed738/known738；E07 Reviewed25/known25。完整M01分母Unknown / MethodInventoryIncomplete；known不是覆盖率，25/25不是E07支持验收。

四项CandidateOnly/NeedsEvidence、Confirmed0；映射/支持/配置、I001及E07/M01/全部13模块第二阶段父验收Unknown/NeedsEvidence未勾。x86/x64/托管NotRun；不判Equivalent、NotImplemented或确认偏差，不修复。Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。下一仅按真实queue-e展开E08 F055完整inline清单；清单写回读之前不独立新审。唯一串行，无子委派、终端脚本、源码修改、运行或artifacts整理。以下均历史，不作当前计数或调度。

## 历史 E07 M019–M021既有报告登记闭环：734节点

[三段报告](M01-E07-M019-M021.md)1–28已全文回读；[真实签名框003](../../checklists/m01-av/methods-e07-003.md)三项完整签名及既有Reviewed勾选已核对；[inventory003](../../inventory/m01-av/methods-e07-003.md)M019、M020、M021三行已实际登记Reviewed并即时回读；[I001三项证据](../../issues/m01-av/M01-E07-I001.md#m019m021既有报告登记闭环)已补链接并即时回读。仅闭环既有三段报告，不重审、不重复计数；相对731登记既有Reviewed3、known0。M01 Reviewed734/known738，E07 Reviewed21/known25余4；完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。库存页尾只链接本唯一进度真源，不复制动态计数。

M019-N01、M020-N01、M021-N01均CandidateOnly/NeedsEvidence、Confirmed0。支持/配置/映射、问题和E07/M01/全部13模块父验收Unknown/NeedsEvidence未勾；x86/x64/托管NotRun。不判Equivalent、NotImplemented或已确认偏差，不修复、不证明全队列。Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。无委派、终端脚本、源码读取修改、构建测试发布运行或artifacts整理。

下一仅从实际签名框及inventory列出M01-F053-M022 `void SampleQueue::DumpState(__in PCSTR method, __in const SampleQueue::StateView &startStateView, __in const SampleQueue::StateView &endStateView, __in LONGLONG currentTime)`（cpp1611–1622），仅读签名、NotReviewed、未勾；不开展M022或后续方法。以下均历史，不作当前计数或调度。

## 历史 E07 M018既有报告末尾登记：731节点

[M018报告](M01-E07-M018.md)1–24已全文回读；[真实签名框003](../../checklists/m01-av/methods-e07-003.md)M018已勾、[inventory003](../../inventory/m01-av/methods-e07-003.md)M018已有Reviewed行。本次仅补既有报告登记及[I001/M018-N01证据](../../issues/m01-av/M01-E07-I001.md)，库存页尾动态数改为本唯一索引链接，不重审、不重复计数。相对730仅登记既有Reviewed1、known0；M01 Reviewed731/known738，E07 Reviewed18/known25余7。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。
M018-N01 CandidateOnly/NeedsEvidence、Confirmed0；支持/配置/映射、问题及E07/M01/全部13模块父验收Unknown/NeedsEvidence未勾；x86/x64/托管NotRun。不等价、不推缺实现、不修复；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。无子委派、终端脚本、运行或源码读取修改；本次只做三个登记文档收尾。
下一仅从实际清单列出M01-F053-M019 `void SampleQueue::ReleaseSample(__deref_inout IMFSample **ppISample)`（static；cpp1427–1441），NotReviewed、未勾；M018中的Cleanup必要局部不计M019独立审查，不开展下一方法。以下均历史，不作当前计数或调度。

## 历史 E07 M016–M017既有登记闭环：730节点

[M016报告](M01-E07-M016.md)、[M017报告](M01-E07-M017.md)各1–20全文回读，真实Reviewed框已核；inventory002补齐M017，types及inventory002页尾改为本唯一索引链接，checklist002页首过期未审描述已纠正，[I001两项证据](../../issues/m01-av/M01-E07-I001.md)已写后即时回读。相对728仅补登记既有Reviewed2、known0，不重审、不重复计数；M01 Reviewed730/known738，E07 Reviewed17/known25余8。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。
CandidateOnly/NeedsEvidence、Confirmed0；支持/配置/映射、问题及全部父验收Unknown未勾；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。随后本任务仅M018 AllocateSample，未审未勾；不开展下一方法。以下均历史，不作当前调度。

## 历史 E07 M015登记收尾：728节点

[M015报告](M01-E07-M015.md)全文回读，真实框及inventory002既有登记已核；types和[I001/M015-N01](../../issues/m01-av/M01-E07-I001.md)已补写并即时回读。仅补登记，不重审旧源码、不重复计数。M01 Reviewed728/known738，E07 Reviewed15/known25余10。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。
CandidateOnly/NeedsEvidence、Confirmed0；支持/配置/映射、问题及全部父验收Unknown未勾；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。下一按清单M016 GetStateView、M017 ApplyStateView、M018；尚未审未勾。以下均历史，不作当前调度。

## 历史 E07 M014登记收尾：727节点

[M014报告](M01-E07-M014.md)1–24全文回读，真实Reviewed框、inventory002行及页尾已核回读；types与[I001/M014-N01](../../issues/m01-av/M01-E07-I001.md)已补写并各自即时回读。仅收尾既有审查，不重新审查；相对726登记Reviewed1、known0，M01 Reviewed727/known738，E07 Reviewed14/known25余11。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。
CandidateOnly/NeedsEvidence、Confirmed0；支持/配置/映射、问题及全部父验收Unknown未勾。NotRun，不等价、不推缺实现、不修复；Stage3GlobalLocked至全13模块二阶段结束且另获授权。下一仅清单M015 `HRESULT SampleQueue::ReturnCompositionSample(__out bool *pSignalMixer)`，尚未审未勾。以下均历史。

## 历史 E07 M009–M013恢复登记：726节点

[五段报告](M01-E07-M009-M013.md)1–35全文回读，两个checklist及两页inventory五行已核对，[types](../../inventory/m01-av/types-e07.md)1–38补足回读，[I001五证据](../../issues/m01-av/M01-E07-I001.md)已实际补写并即时回读。只完成既有审查登记，不重复新审；相对721既有五方法增量Reviewed5、known0，M01 Reviewed726/known738，E07 Reviewed13/known25余12。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。
五项CandidateOnly/NeedsEvidence、Confirmed0，不证明全队列、不推Equivalent/NotImplemented、不修复；支持/配置/映射、I001及所有父验收Unknown未勾。x86/x64/托管NotRun；GlobalStage3Locked（Stage3GlobalLocked）至全部13模块第二阶段结束且另获授权。下一仅M01-F053-M014 `void SampleQueue::UnpauseCompositionSample(void)`，未审未勾。以下均历史，不作当前调度。

## 历史 E07 M004–M008登记：721节点
[M004–M008五独立段报告](M01-E07-M004-M008.md)1–37已全文写后回读；之后勾[五个真实Reviewed框](../../checklists/m01-av/methods-e07.md)，同步inventory五行、types及[I001五项证据](../../issues/m01-av/M01-E07-I001.md)，各文件写后即时回读。本轮新增Reviewed5、known0，不重计M001–M003；M01 Reviewed721/known738，E07 Reviewed8/known25余17，完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。
原media/device锁内替换与锁外释放、mixer取归样/错误、时间输出及候选帧快照/临时资源/单pending等待只作有限局部对照；M004-N01至M008-N01归I001 NeedsEvidence、Confirmed0。不证明全队列、不推Equivalent/NotImplemented、不修复；支持/配置/映射、问题及全部父验收Unknown未勾。x86/x64/托管NotRun，无子委派、终端脚本、运行或源码修改。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。下一仅清单M009，未领取、未审、未勾。以下均历史。

## 历史 E07 M003末登记：716节点
[I001](../../issues/m01-av/M01-E07-I001.md)已完整读1–30（含末16行15–30）；[M003](M01-E07-M003.md)1–23全文回读，真实框/inventory/types既有登记716。仅补索引，Reviewed新增0、known新增0，不重审M001–M003。M01 Reviewed716/known738；E07 Reviewed3/known25余22；完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。M001–M003-N01 NeedsEvidence、Confirmed0；支持/配置/映射及全部父验收Unknown未勾。x86/x64/托管NotRun；不等价、不推缺实现、不修复。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。下一M004–M008有限静态审查，尚未计数。以下均历史。


## 当前 E07 M002最后回读索引同步：715节点
[I001](../../issues/m01-av/M01-E07-I001.md)1–22已完整回读新证：M002报告1–24全文写后回读、真实框及inventory/types已登记715。本次仅同步索引，新增Reviewed0、known0，不重复审M001/M002。M01 Reviewed715/known738，E07 Reviewed2/known25余23；完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。M001/M002-N01 NeedsEvidence、Confirmed0；支持/配置/候选映射及组/模块/全13模块父验收Unknown未勾；x86/x64/托管NotRun。不等价、不推缺实现、不修复；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。下一仅M01-F053-M003 `HRESULT SampleQueue::Init(void)`（cpp105–122），尚未审。以下节点仅历史。

## 历史 E07构造既有交付索引同步：714节点

[M001报告](M01-E07-M001.md)1–25、[签名框](../../checklists/m01-av/methods-e07.md)1–25、[inventory](../../inventory/m01-av/methods-e07-001.md)1–19、[types](../../inventory/m01-av/types-e07.md)1–38及[I001](../../issues/m01-av/M01-E07-I001.md)1–15已全文回读；原先报告、框、问题单及inventory已登记，本次只补两个index，不重复审构造、不新增Reviewed或known。M01 Reviewed714/known738，E07 Reviewed1/known25余24；完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。M001-N01/I001 NeedsEvidence、Confirmed0。支持/配置/候选映射与组/模块/全局父验收Unknown未勾，x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权；不等价、不推缺实现、不修复。唯一下一个精确方法为M01-F053-M002 `SampleQueue::~SampleQueue(void)`（cpp79–94）；以下节点仅历史。

## 当前 E06最后三宏文档同步收尾：713节点

[前三宏H001–H003](M01-E06-H001-H003.md)及[后三宏H004–H006](M01-E06-H004-H006.md)各1–20已全文回读；[13个完整签名框](../../checklists/m01-av/methods-e06.md)、[宏inventory](../../inventory/m01-av/methods-e06-002.md)及[types](../../inventory/m01-av/types-e06.md)已核对，六宏均Reviewed。当前M01 Reviewed713/known713，E06 Reviewed13/known13，余0；713节点沿用既有登记，本次仅同步review index、checklist index及[I001](../../issues/m01-av/M01-E06-I001.md)，新增Reviewed0、known0，不重复计数、不新审、不新增结论。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。

七个cpp及六宏N01均归I001 NeedsEvidence、Confirmed0；H004数组回收、H005实际memset、H006实际WPFFree合同待证，详见既有报告，不据此推Equivalent或NotImplemented。Reviewed仅有限静态审查，不表示支持/配置/CandidateOnly映射/问题及E06/M01/全13模块父验收通过；各门仍Unknown或NeedsEvidence且未勾。x86/x64/托管NotRun；无源码读取、委派、终端脚本、构建测试、运行、修复或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段全审完成且另获授权。下一真实queue-e组仅名字：E07 — samplequeue.cpp / SampleQueue.h；仅读队列，不展开、不领取。以下旧节点仅历史，不作当前调度。

## 历史 E06四份既有报告登记收尾：707节点

[M004](M01-E06-M004.md)、[M005](M01-E06-M005.md)、[M006](M01-E06-M006.md)、[M007](M01-E06-M007.md)已逐份全文回读；对应签名框及cpp inventory已登记，不重复新审。M01 Reviewed707/known713，E06 Reviewed7/known13，余6；known不增，完整分母Unknown。M004–M007-N01并入I001 NeedsEvidence、Confirmed0。下一仅F063六宏，按3+3串行；支持/配置/CandidateOnly映射及父门Unknown或NeedsEvidence未勾，NotRun，不推Equivalent/NotImplemented、不修复。Stage3GlobalLocked至全部13模块第二阶段全审完成且另获授权。

## 历史 E06首三既有报告登记收尾：703节点（以下各节点仅历史，不作当前调度）

[M001构造](M01-E06-M001.md)1–14、[M002析构](M01-E06-M002.md)1–14、[M003 GetBitmapSource](M01-E06-M003.md)1–15三份独立report及[I001](../../issues/m01-av/M01-E06-I001.md)1–18已全文回读；按报告真实签名补齐[三个Reviewed框](../../checklists/m01-av/methods-e06.md)及[cpp inventory前三行](../../inventory/m01-av/methods-e06-001.md)，同步[类型页](../../inventory/m01-av/types-e06.md)与I001。仅五份状态文档收尾，不新审源码、不新增report，不将原先单独勾选M001误算为已闭环登记。当前M01 Reviewed703/known713，E06 Reviewed3/known13、余10；相对既有700节点补登记Reviewed3，E06清单已建立的known713不再重复增加，完整M01分母Unknown，known不是覆盖率。

M001-N01、M002-N01、M003-N01均归I001 NeedsEvidence、Confirmed0；六参数构造绑定、析构/锁归还排序、内存别名与独立快照及输出/失败合同仍待证。Reviewed仅为有限静态审查完成，不表示支持、候选映射或问题验收通过；支持/配置及E06/M01/全13模块父门仍Unknown或NeedsEvidence且全部未勾。x86/x64/托管NotRun，不推Equivalent或NotImplemented，不修复、不整理artifacts。Stage3GlobalLocked至全部13模块第二阶段全审完成且另获授权；无委派、终端脚本、运行或源码修改。

唯一下一仅签名：M01-F062-M004 `HRESULT CSWMFMediaBuffer::DoneWithBitmap(void)`（__override）；未领取、未审、未勾。旧节点中的M002/M003或“下一E06未展开”均仅历史，不作当前调度。

## 历史 E05最后三宏交付：700节点
[H004–H006报告](M01-E05-H004-H006.md)1–15、16–23三个独立short段已全文回读后勾F032-M004–M006并同步inventory/I001；前三宏报告已全文回读收尾、不重复新审。M01 Reviewed700/known700，E05 Reviewed15/known15；新增Reviewed3、known0。数组释放、实际CLEAR placement new的memset及placement delete的WPF::Free均按本类实参核对，非placement no-op。H004/H005/H006-N01归I001 NeedsEvidence、Confirmed0；不推Equivalent/NotImplemented、不修复。完整M01分母Unknown，known不是覆盖率；支持/配置/映射/问题及组/模块/全局父门仍Unknown或NeedsEvidence且未勾，NotRun。无委派、终端脚本、运行、源码修改；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。下一真实queue组仅名字：E06 — swmediabuffer.cpp / swmediabuffer.h；仅读queue-e、不读源码、不展开不领取。

## 当前 E05宏前三体交付：697节点（覆盖以下历史）
[H001–H003短页](M01-E05-H001-H003.md)1–22三个独立段已全文回读后勾真实F032-M001–M003并登记inventory。M01 Reviewed697/known700，E05 12/15；三项分配/释放映射归I001 NeedsEvidence、Confirmed0。原ProcessHeap清零分配/数组cookie/释放与候选托管new、byte[]、Close/GC边界已分别记录，不推等价或缺实现。下一仅宏M004–M006，支持及父验收Unknown未勾、NotRun、Stage3GlobalLocked。

## 当前 E05 M009独立交付：694节点（覆盖以下历史）
[M009 CopyBitmap](M01-E05-M009.md)1–19已全文回读后勾真实签名框并登记cpp inventory；本批新增1、known不增，M01 Reviewed694/known700、E05 9/15。直接像素候选Publish/Acquire的copy、stride/format/锁失败与原锁内存别名合同已有限核对；M009-N01归[I001](../../issues/m01-av/M01-E05-I001.md) NeedsEvidence、Confirmed0。宏六体下一按真实顺序3+3串行；支持/配置/完整分母及父验收Unknown未勾，NotRun，不等价、不推缺实现、不修复；Stage3GlobalLocked至全13模块二阶段全部完成且另获授权。

## 最新 E05 M004–M008本批闭环：693节点（覆盖以下历史）
[M004 DoneWithBitmap](M01-E05-M004.md)1–14、[M005 Init](M01-E05-M005.md)1–17（含尾13–17）先完整回读，补既有登记至690并回读签名框、inventory、本索引及I001；不重复新审。随后仅必要source/candidate窗口核对，[M006 CreateMixerTexture](M01-E05-M006.md)、[M007 CacheTextureOnBitmap](M01-E05-M007.md)、[M008 GetSurfaceDescription](M01-E05-M008.md)三份独立shortreport已实际写入，各1–15全文回读后才勾真实签名框并登记inventory。最终M01 Reviewed693/known700，E05 8/15余7；known未新增，新增报告3、既有补登记2。
M004–M008各N01已关联[I001](../../issues/m01-av/M01-E05-I001.md)并写后全文回读，mapping/finding=NeedsEvidence、Confirmed0；设备/媒体owner、描述调整与超限输出、缓存/线程/失败生命周期及跨层M08/helper/queue/SDK合同仅列待证门，不扩查整个texture系统。非Equivalent、非NotImplemented，不修复。签名框/inventory各写后全文回读；本索引最终条目写后立即回读。
唯一下一M01-F031-M009 `HRESULT CHWMFMediaBuffer::CopyBitmap(__in bool fetchData)`（cpp419–519）仅清单，未领取、不审不勾；h宏六体仍未审。支持/配置、完整M01分母及组/模块/全局父验收Unknown未勾；x86/x64/托管NotRun。唯一串行，无委派、终端脚本、运行或源码修改。Stage3GlobalLocked至全部13模块二阶段结束且另获授权；本批到此结束。

## 历史 E05 M004/M005既有登记：690节点
[M004 DoneWithBitmap](M01-E05-M004.md)1–14与[M005 Init](M01-E05-M005.md)1–17已完整回读（含M005尾13–17），后勾真实签名框并同步inventory，均写后回读。仅补两份既有报告登记，不重复新审；M01 Reviewed690/known700，E05 5/15余10。M004-N01/M005-N01归[I001](../../issues/m01-av/M01-E05-I001.md) NeedsEvidence、Confirmed0；结束通知/租约释放、HAL初始化/别名及设备错误层级尚未证等价。后续本批仅M006–M008；M009及宏六体不领取。支持/配置/完整分母及父验收Unknown未勾；NotRun，无委派、终端脚本、运行或源码修改。Stage3GlobalLocked至全部13模块二阶段结束且另获授权。

## 最新 E05 M003单方法交付：688节点（覆盖以下历史）
[M003 GetBitmapSource独立shortreport](M01-E05-M003.md)已实际写入，1–16、17–21全文回读后才勾完整签名框并登记inventory，各文件写后回读。仅一新报告，M002为既有报告补登记；M01 Reviewed688/known700，E05 3/15余12。source=SourceLocated、review=Reviewed；M003-N01及M002-N01关联[I001](../../issues/m01-av/M01-E05-I001.md) NeedsEvidence、Confirmed0。输出引用/失败输出、设备缓存/跨设备复制、锁别名与快照寿命及错误映射未证，不推Equivalent/NotImplemented、不修复。真实下一M004 `HRESULT CHWMFMediaBuffer::DoneWithBitmap(void)`（__override，cpp157–165）仅清单，未领取、不审不勾。完整分母及支持/配置/父验收Unknown且父门未勾；NotRun，无委派、终端脚本、运行或源码修改。Stage3GlobalLocked至全部13模块二阶段结束且另获授权。

## 历史 E05析构登记：687节点
[M002既有报告](M01-E05-M002.md)已全文回读，独立签名框/inventory已登记写读，不重复新审。M01 Reviewed687/known700，E05 2/15；M002-N01归I001 NeedsEvidence、Confirmed0。下一仅M003 GetBitmapSource。支持/验收及父门Unknown未勾，NotRun；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。

## 历史 E05构造登记：686节点
[M001构造报告](M01-E05-M001.md)与签名框已全文回读并补inventory；仅既有登记，不重复新审。M01 Reviewed686/known700，E05 1/15；I001仍NeedsEvidence、Confirmed0。实际M002析构、M003 GetBitmapSource，Init为M005。支持/映射/验收与父门Unknown未勾，NotRun；Stage3GlobalLocked至全13模块二阶段结束且另获授权，不修复。

## 最新 E03/04末登记：685节点（覆盖以下历史）
[COM与inline四独立段](M01-E03-COM-E04-inline.md)与四个签名框已全文回读，[I001](../../issues/m01-av/M01-E03-I001.md)已同步写读。仅登记既有交付，新增known0、Reviewed0；M01 Reviewed685/known685，E03 16/16，E04 1/1，17唯一physical owner不变。四个N01均NeedsEvidence、Confirmed0；支持/映射/配置/验收及父门Unknown不勾，完整M01分母Unknown，NotRun，Stage3GlobalLocked至全13模块二阶段结束且另获授权，不修复。下一真实queue E05 hwmediabuffer.cpp / hwmediabuffer.h，先完整清单落盘回读，不等价。

## 当前 E03 M010–M013四方法交付（681节点，覆盖以下历史）
[最后四个cpp定义独立报告](M01-E03-M010-M013.md)已写入并按1–18、19–37全文回读后，登记真实F034-M010–M013四个Reviewed框及inventory。新增4，M01 Reviewed681/known685、E03 13/16余3、E04关联0/1；17唯一physical owner不变。已先将前五报告证据同步I001至677节点并回读。四个原完整体分别为缓存失效、服务转发、设备引用输出、内部IID分派；局部candidate完整入口为SystemVideoSample.Acquire/Close/Source及MediaFoundationSample.Create/Read/Write/GetLengths/Unlock/Close，未证映射均归[I001](../../issues/m01-av/M01-E03-I001.md) NeedsEvidence，Confirmed0。不扩全MF、不推等价或缺实现。后3个F035 COM宏留E04 inline支持续接，不委派、不审不勾不重计；F036仍为E04唯一owner。支持/配置/映射及模块/全局父门Unknown未勾；NotRun，无终端脚本、运行或源码修改；Stage3GlobalLocked至全部13模块二阶段结束且另获授权，不修复。

## 当前 E03 M005–M009五方法交付（677节点，覆盖以下历史）
[五方法独立段完整报告](M01-E03-M005-M009.md)已实际写入并按1–17、18–33、34–51全文回读后，勾真实清单F034-M005–M009五个完整签名框，inventory已同步且每次写后立即读。新增5；M004仅先回读补既有672登记，不重复计审。M01 Reviewed677/known685，E03 9/16余7，E04关联0/1，17唯一physical owner不变，支持不另计。原surface-backed转发与候选Read/Write/GetLengths/私有Unlock完整入口及必要surface/query支持已核读；E03-M005-N01–M009-N01关联[I001](../../issues/m01-av/M01-E03-I001.md)，锁配对、surface布局/容量、组合查询/复制/解锁错误及输出合同NeedsEvidence，非Equivalent/Confirmed/NotImplemented，不修复。下一M010未领取、不扩全MF。完整分母及支持/映射/配置/父验收Unknown且未勾；x86/x64/托管NotRun；无委派、终端脚本、运行或源码修改；Stage3GlobalLocked至全13模块二阶段结束且另获授权。

## 当前 E03 M004既有登记（672节点，覆盖以下历史）
[M004工厂报告](M01-E03-M004.md)已全文回读，签名框已勾，inventory已补齐并写后回读；仅登记既有交付，不重复新审。M01 Reviewed672/known685，E03 4/16余12、E04关联0/1，17唯一physical owner不变。M004-N01关联[I001](../../issues/m01-av/M01-E03-I001.md)，设备、容量/对齐、输出及失败合同NeedsEvidence。下一M005。完整分母及支持/映射/配置/父验收Unknown且未勾；NotRun；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。

## 当前 E03 M003既有报告登记（671节点）
[M003 Init报告](M01-E03-M003.md)已全文回读，完整签名框及inventory已登记并逐文件写后回读；本次补既有报告登记，不重复新审。M01 Reviewed671/known685；E03 3/16余13，E04关联0/1，17唯一physical owner不变。E03-M003-N01见[I001](../../issues/m01-av/M01-E03-I001.md)：surface包装、SDK输出/引用及候选设备/service/错误合同NeedsEvidence。下一仅M004 Create。非Equivalent/Confirmed/NotImplemented；完整分母及支持/映射/配置Unknown，全部父门未勾；NotRun，Stage3GlobalLocked至全部13模块二阶段完成且另获授权。

## E03 M002串行交付（670节点）
[M002析构独立报告](M01-E03-M002.md)已写后全文回读再勾框、登记inventory，各文件写后回读。M01 Reviewed670/known685；E03 2/16余14，E04关联0/1。E03-M002-N01引用释放/EVR与service顺序、在途锁/线程及候选关闭错误映射NeedsEvidence，见[I001](../../issues/m01-av/M01-E03-I001.md)。非Equivalent/Confirmed/NotImplemented；支持Unknown及父门未勾、NotRun、Stage3GlobalLocked。仅续审M003 Init，Create为M004不领取。

## 当前 E03 M001既有登记（669节点，覆盖以下历史）
[M001报告](M01-E03-M001.md)与[I001](../../issues/m01-av/M01-E03-I001.md)已全文回读，M001完整签名框已真实勾选、inventory已登记且逐文件写后回读。本次是既有交付登记，不重复新审。M01 Reviewed669/known685；新增known17保留physical owner去重：E03 16定义、E04唯一inline 1；E03实际1/16余15，E04关联0/1不混计。下一仅M002析构及M003 Init（Create实际M004，不领取）。完整分母Unknown；mapping/finding NeedsEvidence，非Equivalent/Confirmed/NotImplemented；支持/映射/配置及模块/全局父门未勾。x86/x64/托管NotRun，Stage3GlobalLocked至全13模块二阶段完成且另获授权。

## 当前 E02 最后三COM宏（668节点，覆盖以下历史）
先回读index/I001第二批665节点及H004–H006全文，确认665/known668、E02 18/21，再唯一新审F018-M007–M009。[AddRef/Release/QI三独立short段](M01-E02-H007-H009.md)已实际写入并全文分段回读1–11、12–17后才勾3个独立签名框；inventory同步且每文件写后立即回读。真实DECLARE_COM_BASE、基类引用初值/原子计数/归零delete/公开QI成功AddRef失败清输出及有限候选vtable入口均核读；身份owner、异步释放、IID及NULL输出E_INVALIDARG/E_POINTER差异等记E02-H007-N01–H009-N01，关联[I001](../../issues/m01-av/M01-E02-I001.md)，mapping/finding=NeedsEvidence、CandidateOnly，非Equivalent/Confirmed/NotImplemented，不修复。本批仅新增3宏、支持不另计；M01 Reviewed668/known668，E02 Reviewed21/known21，显式12/12、宏9/9。known列表全审不等于完整分母/支持/映射/验收完成；完整分母Unknown，所有支持及E02/M01/全局父门未勾。下一真实queue组仅读名称：E03 mediabuffer.cpp / mediabuffer.h，不展开、不领取。x86/x64/托管NotRun；无子委派、终端脚本、运行或源码修改。Stage3GlobalLocked至全部13模块二阶段完成且另获授权。

## 当前 E02 宏第二批（665节点，覆盖以下历史）
[H004–H006三独立段](M01-E02-H004-H006.md)写后全文回读再勾框、登记inventory。placement new真实memset(pv,0,cb)，placement delete真实WPFFree(ProcessHeap,pv)，不是no-op；可达性/heap来源/异常配对与候选owner均NeedsEvidence，见[I001](../../issues/m01-av/M01-E02-I001.md)。M01 Reviewed665/known668，E02 18/known21，显式12/12、宏6/9，本轮累计新审6；余3，下一F018-M007。完整分母/支持/配置Unknown，CandidateOnly及父门未勾；NotRun，Stage3GlobalLocked至全13模块二阶段结束且另获授权。

## 当前 E02 宏第一批（662节点，覆盖以下历史）
[H001–H003三独立段](M01-E02-H001-H003.md)写后全文回读，F018-M001–M003签名框及inventory已登记。M01 Reviewed662/known668，E02 15/known21，显式12/12、宏3/9，余6；本轮新审3。真实CLEAR分配及堆释放已核，数组调用/候选owner/失败合同NeedsEvidence；[I001](../../issues/m01-av/M01-E02-I001.md)。完整分母及支持/配置Unknown，CandidateOnly及父门未勾，NotRun，Stage3GlobalLocked至全13模块二阶段结束且另获授权。下一F018-M004。

## 当前 E02 M012单方法交付（659节点）
先完成下方M011旧登记658节点，再唯一新审[M012 HrFindInterface独立shortreport](M01-E02-M012.md)，写后全文分段回读1–13、14–21，再勾独立签名框并写后回读17–41；inventory已更新并写后回读1–6。M01 Reviewed659/known668，E02 Reviewed12/known21余9，显式12/12、宏0/9，本轮新审1、known不增、支持不另计。原cpp298–330完整钩子及外层InternalQueryInterface完整63–102证明成功AddRef/失败清输出在外层，不能误判钩子缺陷；有限候选identity Query完整898–912与BuildVtable完整1219–1246对照显示IID/身份及NULL输出错误合同未证，E02-M012-N01 NeedsEvidence，关联[I001](../../issues/m01-av/M01-E02-I001.md)。非Equivalent/Confirmed/NotImplemented，不修复。完整分母Unknown，支持/映射/父门Unknown且未勾；x86/x64/托管NotRun，无子委派、终端脚本、运行或源码修改。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。后9宏另派，不扩。以下为历史。

## 历史 E02 M011旧登记补齐（658节点）
[M011 GetVideoService](M01-E02-M011.md)既有独立报告已全文回读1–22，签名框及inventory已写后逐文件回读。本次仅补齐旧登记，非新审：M01 Reviewed658/known668，E02 Reviewed11/known21余10，显式11/12、宏0/9。M011-N01服务IID、输出引用/句柄代际和候选映射NeedsEvidence，见[I001](../../issues/m01-av/M01-E02-I001.md)。M012本次待审，宏不继续。完整分母Unknown，支持/映射/父门Unknown且未勾，x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。以下均为历史。

## 历史 E02 M010旧登记补齐（657节点）
[M010 UnlockDevice](M01-E02-M010.md)既有报告已全文回读，签名框已勾，inventory已写后逐文件回读；本节补齐旧登记，非新增方法。M01 Reviewed657/known668，E02 Reviewed10/known21余11，显式10/12、宏0/9。M010-N01：fSaveState保存恢复、底层设备锁owner及失败是否解锁仍NeedsEvidence，见[I001](../../issues/m01-av/M01-E02-I001.md)。M011/M012本次待交付。完整分母Unknown，支持/映射/父门Unknown且未勾；非Equivalent/Confirmed/NotImplemented。x86/x64/托管NotRun，Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。下文为历史。

## 当前 E02 M006–M010 串行交付（覆盖以下历史）
已核回读：[M006 OpenDeviceHandle](M01-E02-M006.md)、[M007 CloseDeviceHandle](M01-E02-M007.md)及inventory；M007旧登记收尾，不重复新审。当前M01 Reviewed654/known668；E02 Reviewed7/known21余14；显式7/12、宏0/9。本轮[M008 TestDevice](M01-E02-M008.md)已写后全文回读并勾框、同步inventory；当前进度更新为M01 Reviewed655/known668、E02 Reviewed8/known21余13、显式8/12，宏0/9，新审1（前述654/7为M007收尾节点）。随后[M009 LockDevice](M01-E02-M009.md)独立报告已写后全文分段回读1–15、16–23，再勾框并同步inventory；最新M01 Reviewed656/known668、E02 Reviewed9/known21余12、显式9/12、宏0/9，本轮新审2。M009-N01底层锁序/输出引用NeedsEvidence，条件性等待环不判Confirmed。M010待交付，M011以后不继续。mapping/finding=NeedsEvidence，见[I001](../../issues/m01-av/M01-E02-I001.md)；非Equivalent/Confirmed/NotImplemented。完整分母Unknown，支持/映射/E02/M01/全部13模块父门未勾。x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块二阶段结束且另获授权。

## 当前 E02 M005 单方法静态交付（覆盖以下历史）
先完成以下M004旧登记651节点，再新建[M005 ResetDevice独立shortreport](M01-E02-M005.md)，已写后全文回读1–20、21–31，再勾完整签名框、同步inventory并写后全文回读。**M01 Reviewed652/known668；E02 Reviewed5/known21余16；显式5/12、宏0/9。本轮仅1新方法，M004为旧登记，不重复新审。** 原136–176完整方法及必要设备/token/锁/HRESULT/引用证据、有限完整候选方法均落报告；底层失败不回滚本地状态及候选合同记E02-M005-N01 NeedsEvidence，关联[I001](../../issues/m01-av/M01-E02-I001.md)。非Equivalent、Confirmed、Unmapped或NotImplemented，不因候选异构/无同名判缺实现。完整分母Unknown，支持/映射及E02/M01/13模块父验收框仍未勾。x86/x64/托管NotRun；无委派、终端脚本、运行或源码修改。Stage3GlobalLocked，全部13模块第二阶段结束前不解锁，之后仍需独立授权；M006及后续未领取，不继续。

## 本轮先行 M004旧登记补齐节点（651历史，不覆盖652）
既有[M003 Initialize](M01-E02-M003.md)、[M004 Create](M01-E02-M004.md)均有独立报告；本轮已完整回读M004并核实/同步签名框及inventory，旧登记补齐至 **M01 Reviewed651/known668，E02 Reviewed4/known21余17**。M004非本轮新审，下一仅M005 ResetDevice尚未交付。[I001](../../issues/m01-av/M01-E02-I001.md)保持NeedsEvidence，非Equivalent、Confirmed或NotImplemented；完整分母Unknown，支持/映射/全部父验收框未勾。x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

## 历史 E02 构造及析构（不覆盖当前进度）
[M01-F017-M001 构造报告](M01-E02-M001.md)已创建并全文回读，消除[M01-E02-I001](../../issues/m01-av/M01-E02-I001.md)的悬空report链接；首批同步至648/668后，串行完成[M002析构报告及E02-M002-N01待证](M01-E02-M002.md)并全文回读，再勾对应inventory及独立签名框。M01 Reviewed649/known668；E02 Reviewed2/known21，剩19未审。本任务新增Reviewed2、known不增（E02此前已展开21）；E01仍128/128。M003真实为Initialize、工厂为M004，均未领取未审，不用错号冒充交付。mapping/finding=NeedsEvidence，非Equivalent/Unmapped/NotImplemented；析构原初始化失败清理存在重复load-ref释放局部风险，仅待证，Confirmed新增0。完整分母Unknown，支持及E02/M01/13模块父门未勾。x86/x64/托管NotRun，Stage3GlobalLocked。

## 历史 E01 第二十六批（不覆盖当前进度）
[H793/H805/H811三独立段报告](M01-E01-H793-H811.md)已写后全文回读1–32行，再勾checklist006三Reviewed框并全文回读1–17行；inventory005已写后全文回读1–46行。
**M01 Reviewed647/known647；E01 Reviewed128/known128；本批+3，known+0。** inventory005 22/22余0，checklist005 25/25、checklist006 3/3。source/candidate Reviewed/Reviewed限三完整源宏及DXVA/decoder有边界搜索、MF Reader协商和设备入口必要局部；mapping Unknown / candidate NeedsEvidence。Confirmed/候选NotImplemented新增0，不因原E_NOTIMPL stub或无同名命中判候选缺实现，不判等价、不修复。
- [ ] 三方法映射验收、20仅声明/外部定义owner、SDK/ABI/配置及candidate闭包、页组、E01/M01及全部13模块二阶段父门。
128已知方法全部Reviewed不等于E01验收；完整分母Unknown / MethodInventoryIncomplete，SupportClosureUnknown。全部13模块第二阶段全部排查完成前第三阶段GlobalLocked，之后仍须独立授权；x86/x64/托管NotRun。无子委派、终端脚本、运行构建测试发布、源码/expected修改或artifacts整理。
下一真实queue组仅名称：**E02 dxvamanagerwrapper**（queue-e.md）；仅读名称，未展开、不自动授权，E01待证门仍Open。以下历史不覆盖本节。

## 历史 E01 第二十五批（不覆盖当前进度）
[H748/H758/H766/H787/H790五独立段报告](M01-E01-H748-H790.md)已写后全文回读1–46行，再勾checklist005本批五Reviewed框并全文回读1–48行；inventory005已写后全文回读1–42行。
**M01 Reviewed644/known647；E01 Reviewed125/known128；本批+5，known+0。** inventory005 19/22余3，checklist005 25/25余0，checklist006 0/3。source/candidate Reviewed/Reviewed仅五完整源宏与有限表面创建候选、帧延迟搜索及等待邻接旁证；mapping Unknown / candidate NeedsEvidence。Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。
- [ ] 方法验收、候选/支持闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段完成且另获授权。x86/x64/托管NotRun；无子委派、终端脚本、构建测试发布运行、源码/expected修改或artifacts整理。
下一三真实ID及签名仅取inventory005/checklist006，未扩审原体或候选，仍NotReviewed/NotReviewed；owner均CD3DDeviceWrapper，ID前缀M01-F014-：
- H793 · `STDMETHOD(GetDXVACompressedBufferInfo)(THIS_ GUID* pGuid, DXVAUncompDataInfo* pUncompData, DWORD* pNumBuffers, DXVACompBufferInfo* pBufferInfo)`。
- H805 · `STDMETHOD(GetDXVAInternalInfo)(THIS_ GUID* pGuid, DXVAUncompDataInfo* pUncompData, DWORD* pMemoryUsed)`。
- H811 · `STDMETHOD(GetUncompressedDXVAFormats)(THIS_ GUID* pGuid, DWORD* pNumFormats, D3DFORMAT* pFormats)`。
以下历史不覆盖本节。

## 历史 E01 第二十四批（不覆盖当前进度）
[H729/H736/H739/H742/H745五独立段报告](M01-E01-H729-H745.md)已全文写后回读1–46行，随后仅勾checklist005对应五Reviewed框并全文回读1–45行；inventory005已写后全文回读1–39行。
**M01 Reviewed639/known647；E01 Reviewed120/known128；本批+5，known+0。** inventory005 14/22余8，checklist005 20/25余5；source/candidate Reviewed/Reviewed限完整源宏与必要候选局部，优先级get/set仅等待邻接旁证。精确mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0；不判等价或缺实现，不修复。
- [ ] 方法验收、候选/支持闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无子委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实五ID仅据inventory005：H748/H758/H766/H787/H790；仅inventory签名已读，未扩审源体或候选，仍NotReviewed/NotReviewed。以下历史不覆盖本节。

## 历史 E01 第二十三批（不覆盖当前进度）
[H690/H694/H699/H706/H717五独立段报告](M01-E01-H690-H717.md)已全文写后回读1–39行，再勾checklist005对应五Reviewed框并同步inventory005。
**M01 Reviewed634/known647；E01 Reviewed115/known128；本批+5，known+0。** inventory005 9/22余13，checklist005 15/25余10；source/candidate Reviewed/Reviewed限完整源宏及必要query、卷积、资源合成和呈现局部。mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。
- [ ] 方法验收、候选/支持闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实项H729六参数PresentEx，后续H736/H739/H742/H745；以下历史不覆盖本节。

## 当前 E01 第二十二批（覆盖以下历史）
[H660/H666/H672/H678/H684五独立段报告](M01-E01-H660-H684.md)已全文写后回读1–47行，随后仅勾checklist005对应五个Reviewed框并全文回读；inventory004 1–42行、inventory005 1–33行均已写后全文回读。
**M01 Reviewed629/known647；E01 Reviewed110/known128；本批+5，known+0。** inventory004 28/28余0，inventory005 4/22余18，checklist005 10/25余15。source/candidate Reviewed/Reviewed限五完整源宏及必要pixel constant I/B设置缓存、查询与rect/tri patch绘制旁证；mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0。不判等价或缺实现，不修复，不扩展全GPU。
- [ ] 方法验收、候选/支持闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无子委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实ID仅据inventory005为 **M01-F014-H690** · `STDMETHOD(CD3DDeviceWrapper::DeletePatch)(UINT Handle)`，仍NotReviewed/NotReviewed；本轮未读其源体，不扩审H694 CreateQuery。以下旧批次“当前/下一”仅历史，不覆盖本节。

## 当前 E01 第二十一批（覆盖以下历史）
[H634/H638/H642/H648/H654五独立段报告](M01-E01-H634-H654.md)已全文写后回读1–41行，再勾checklist005首五Reviewed框并同步inventory004。
**M01 Reviewed624/known647；E01 Reviewed105/known128；本批+5，known+0。** inventory004 27/28余1，checklist005 5/25余20。source/candidate Reviewed/Reviewed仅完整源宏及必要shader绑定、常量数组与查询旁证；mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。
- [ ] 方法验收、候选/支持闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实五项H660/H666/H672/H678/H684；CreateQuery H694不在本次十项内。

## 当前 E01 第二十批（覆盖以下历史）
[H611/H616/H621/H625/H629五独立短段报告](M01-E01-H611-H629.md)已全文写后回读1–41行，五完整签名与inventory004/checklist004核对；报告回读后五Reviewed框已勾。checklist004 1–39行及inventory004 1–36行均已逐段全文写后回读。
**M01 Reviewed619/known647；E01 Reviewed100/known128；本批+5，known+0。** inventory004 22/28余6，checklist004 25/25余0。source/candidate Reviewed/Reviewed仅完整源宏及必要buffer绑定/查询/索引/参数/错误局部：stream frequency仅槽100绑定旁证，GetIndices仅setter旁证，SetIndices有槽104直接绑定，CreatePixelShader有槽106创建及必要释放/错误局部。mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0；不判等价或缺实现，不修复。
- [ ] 方法验收、候选/支持闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实ID仅据inventory004为 **M01-F014-H634** · `STDMETHOD(CD3DDeviceWrapper::SetPixelShader)(IDirect3DPixelShader9* pShader)`，仍NotReviewed/NotReviewed，本轮未开展其源体/候选审查。以下各批“当前/下一”均为历史，不覆盖本节。

## 当前 E01 第十九批（覆盖以下历史）
[H579/H585/H591/H597/H604五独立短段报告](M01-E01-H579-H604.md)已全文写后回读1–42行；五完整签名与inventory004/checklist004核对。报告回读后仅勾五Reviewed框；checklist004 1–39行、inventory004 1–36行均已写后全文回读。
**M01 Reviewed614/known647；E01 Reviewed95/known128；本批+5，known+0。** inventory004 17/28余11，checklist004 20/25余5。source/candidate Reviewed/Reviewed仅完整源宏及必要常量/stream候选局部：I/B常量仅float4旁证，SetStreamSource有槽100直接设置路径，GetStreamSource仅设置缓存旁证；精确mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。
- [ ] 方法验收、候选/支持闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无子委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实ID为 **M01-F014-H611** · `STDMETHOD(CD3DDeviceWrapper::SetStreamSourceFreq)(UINT StreamNumber, UINT Divider)`；随后inventory004为H616 GetStreamSourceFreq、H621 SetIndices、H625 GetIndices、H629 CreatePixelShader。五项仍NotReviewed/NotReviewed，本轮未开展其源体/候选审查。

## 当前 E01 第十八批（登记同步，覆盖以下历史）
[H553/H557/H561/H567/H573五独立段报告](M01-E01-H553-H573.md)已有登记；inventory004与checklist004登记对应五方法source/candidate Reviewed/Reviewed，限完整源宏及必要候选绑定/float4设置/查询旁证。
**M01 Reviewed609/known647；E01 Reviewed90/known128。** inventory004 12/28余16，checklist004 15/25余10。mapping Unknown / candidate NeedsEvidence；Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。
- [ ] 方法验收、支持/候选闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权；x86/x64/托管NotRun。
下一真实五项（inventory004）：H579 GetVertexShaderConstantI、H585 SetVertexShaderConstantB、H591 GetVertexShaderConstantB、H597 SetStreamSource、H604 GetStreamSource，当前尚未审查。

## 当前 E01 第十七批（覆盖以下历史）
[H532/H536/H540/H544/H548五独立段报告](M01-E01-H532-H548.md)已写后全文回读1–43行，完整签名与inventory004及checklist004逐项核对；报告回读后五Reviewed框已勾，checklist004和inventory004均已写后全文回读。
**M01 Reviewed604/known647；E01 Reviewed85/known128；本批+5，known+0。** inventory004 7/28余21，checklist004 10/25余15。source/candidate Reviewed/Reviewed仅完整源macro及必要候选布局/FVF/shader局部；声明绑定/查询与GetFVF仅旁证，CreateVertexShader有槽91直接创建路径。mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。
- [ ] 方法验收、支持/候选闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实五签名已从inventory004读取，仅列清单；均NotReviewed/NotReviewed，本批不开展其source/candidate审查：
- M01-F014-H553 · `STDMETHOD(CD3DDeviceWrapper::SetVertexShader)(IDirect3DVertexShader9* pShader)`。
- M01-F014-H557 · `STDMETHOD(CD3DDeviceWrapper::GetVertexShader)(IDirect3DVertexShader9** ppShader)`。
- M01-F014-H561 · `STDMETHOD(CD3DDeviceWrapper::SetVertexShaderConstantF)(UINT StartRegister, CONST float* pConstantData, UINT Vector4fCount)`。
- M01-F014-H567 · `STDMETHOD(CD3DDeviceWrapper::GetVertexShaderConstantF)(UINT StartRegister, float* pConstantData, UINT Vector4fCount)`。
- M01-F014-H573 · `STDMETHOD(CD3DDeviceWrapper::SetVertexShaderConstantI)(UINT StartRegister, CONST int* pConstantData, UINT Vector4iCount)`。

## 当前 E01 第十六批（覆盖以下历史）
[H491/H500/H507/H518/H527五独立段报告](M01-E01-H491-H527.md)已写后全文回读1–42行，完整签名与inventory003/004及checklist004核对；五Reviewed框已勾并回读，inventory003/004当前登记已写后回读。
**M01 Reviewed599/known647；E01 Reviewed80/known128；本批+5，known+0。** inventory003 28/28余0，inventory004 2/28余26，checklist004 5/25余20。仅完整源macro与必要候选绘制/顶点/FVF数据窗口；mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。
- [ ] 方法验收、支持/候选闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。
下一五项真实取inventory004：H532 SetVertexDeclaration、H536 GetVertexDeclaration、H540 SetFVF、H544 GetFVF、H548 CreateVertexShader。登记回读后才开展下一批。


## 当前 E01 第十五批（覆盖以下历史）
[H471/H475/H478/H482/H485五独立段报告](M01-E01-H471-H485.md)已写后全文回读（1–46行）；五完整签名与inventory003/checklist003逐项核对。checklist003五Reviewed框已勾并全文回读，inventory003已同步并全文回读，本索引最后同步。报告区分用户交接的前序阅读、前序已落盘诊断证据和本轮复核窗口，不声称本轮全链闭包。
**M01 Reviewed594/known647；E01 Reviewed75/known128；本批+5、known+0。** inventory003 25/28余3，checklist003 25/25余0，checklist004仍0。source/candidate Reviewed/Reviewed仅完整源体与必要候选局部；H475/H482为显式Assert/固定返回体，其余三项为NOTIMPL_METHOD。mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0。不判等价或缺实现，不修复。
- [ ] 方法验收、支持/候选闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete；父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无子委派、终端脚本、构建测试、运行、源码修改或artifacts整理。
下一真实五签名仅据inventory003剩余三项及inventory004前两项读取返回，均NotReviewed/NotReviewed；不开展source/candidate审查：
- M01-F014-H491 · `STDMETHOD(CD3DDeviceWrapper::DrawIndexedPrimitive)(D3DPRIMITIVETYPE, INT BaseVertexIndex, UINT MinVertexIndex, UINT NumVertices, UINT startIndex, UINT primCount)`。
- M01-F014-H500 · `STDMETHOD(CD3DDeviceWrapper::DrawPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT PrimitiveCount, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)`。
- M01-F014-H507 · `STDMETHOD(CD3DDeviceWrapper::DrawIndexedPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT MinVertexIndex, UINT NumVertices, UINT PrimitiveCount, CONST void* pIndexData, D3DFORMAT IndexDataFormat, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)`。
- M01-F014-H518 · `STDMETHOD(CD3DDeviceWrapper::ProcessVertices)(UINT SrcStartIndex, UINT DestIndex, UINT VertexCount, IDirect3DVertexBuffer9* pDestBuffer, IDirect3DVertexDeclaration9* pVertexDecl, DWORD Flags)`。
- M01-F014-H527 · `STDMETHOD(CD3DDeviceWrapper::CreateVertexDeclaration)(CONST D3DVERTEXELEMENT9* pVertexElements, IDirect3DVertexDeclaration9** ppDecl)`。

## 当前 E01 第十四批（覆盖以下历史）
[H450/H455/H459/H463/H467五独立段报告](M01-E01-H450-H467.md)已写后全文回读；五完整签名与inventory003/checklist003逐项核对，五Reviewed框已勾，checklist003及inventory003修改段已写后回读，本索引最后同步。
**M01 Reviewed589/known647；E01 Reviewed70/known128；本批+5、known+0。** inventory003 20/28余8，checklist003 20/25余5。source/candidate Reviewed/Reviewed仅报告完整宏与palette/scissor必要候选局部；mapping Unknown / NeedsEvidence，Confirmed/NotImplemented新增0。不判等价或缺实现，不修复。
- [ ] 方法验收、支持/候选闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete；父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；无子委派、终端脚本、构建测试、运行、源码修改或artifacts整理。
下一真实五ID仅据inventory003：H471 SetSoftwareVertexProcessing、H475 GetSoftwareVertexProcessing、H478 SetNPatchMode、H482 GetNPatchMode、H485 DrawPrimitive；均NotReviewed/NotReviewed，本批同步回读后才开展。

## 当前 E01 第十三批登记收尾（覆盖以下历史）
[H423/H429/H435/H441/H445报告](M01-E01-H423-H445.md)已全文实读（1–49行），五完整签名与inventory003及checklist003逐项核对一致。checklist003五Reviewed框已勾；本次仅同步三文档真实登记状态，checklist003及inventory003全部修改段均已写后回读，本索引最后同步。不新读源码，不继续新方法。
**M01 Reviewed584/known647；E01 Reviewed65/known128；本批+5、known+0。** inventory003 Reviewed15/28余13，checklist003 Reviewed15/25余10。source/candidate Reviewed/Reviewed仅第十三批报告有限静态窗口；candidate NeedsEvidence，mapping Unknown；Confirmed/NotImplemented新增0。NeedsEvidence不等于等价或缺实现，Reviewed不代表验收或支持闭包，不修复。
- [ ] 方法验收、支持/候选闭包、页组、E01、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked：全部13模块二阶段结束前禁止修复，之后仍须另获授权。x86/x64/托管NotRun；唯一串行、仅文档，无委派、终端脚本、构建测试、运行、源码修改或artifacts整理。
下一真实五ID仅取[inventory003](../../inventory/m01-av/methods-e01-003.md)，均NotReviewed/NotReviewed；仅登记，不开展：
- M01-F014-H450 · `STDMETHOD(CD3DDeviceWrapper::GetPaletteEntries)(UINT PaletteNumber, PALETTEENTRY* pEntries)` · H450–453 N。
- M01-F014-H455 · `STDMETHOD(CD3DDeviceWrapper::SetCurrentTexturePalette)(UINT PaletteNumber)` · H455–457 N。
- M01-F014-H459 · `STDMETHOD(CD3DDeviceWrapper::GetCurrentTexturePalette)(UINT *PaletteNumber)` · H459–461 N。
- M01-F014-H463 · `STDMETHOD(CD3DDeviceWrapper::SetScissorRect)(CONST RECT* pRect)` · H463–465 N。
- M01-F014-H467 · `STDMETHOD(CD3DDeviceWrapper::GetScissorRect)(RECT* pRect)` · H467–469 N。

## 历史 E01 第十二批登记收尾
[H399/H403/H407/H412/H417报告](M01-E01-H399-H417.md)已全文实读，含尾39–51；五完整签名与真实清单逐项核对。checklist003五Reviewed框及inventory003已写后全文回读，本索引最后同步。
**M01 Reviewed579/known647；E01 Reviewed60/known128；本批+5、known+0。** inventory003 10/28余18，checklist003 10/25余15。source/candidate Reviewed/Reviewed仅原报告窗口；mapping Unknown / NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现。
- [ ] 方法验收、支持/候选闭包、页组、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；唯一串行、仅文档，无委派、终端脚本、构建测试、运行或源码修改。
下一真实M01-F014-H423 SetTextureStageState；登记回读后仅继续H423/H429/H435/H441/H445五项。

## 当前 E01 第十一批（覆盖以下历史）
[H377/H382/H387/H392/H395五独立段报告](M01-E01-H377-H395.md)已写后全文回读，checklist003五Reviewed框及inventory003均已同步并全文回读；本索引最后同步。
**M01 Reviewed574/known647；E01 Reviewed55/known128；本批+5、known+0。** inventory003 5/28余23，checklist003 5/25余20。source/candidate Reviewed/Reviewed仅完整源宏和直接render-state/state-block候选必要局部；mapping Unknown / NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现。
- [ ] 方法验收、支持/候选闭包、页组、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；唯一串行、仅文档，无子委派、终端脚本、构建测试、运行、源码修改或artifacts整理。
下一真实M01-F014-H399，`STDMETHOD(CD3DDeviceWrapper::SetClipStatus)(CONST D3DCLIPSTATUS9* pClipStatus)`仍NotReviewed；本批同步回读后才继续后五。

## 当前 E01 第十批登记收尾（覆盖以下历史）
[H352/H357/H362/H367/H372五独立段报告](M01-E01-H352-H372.md)已完整回读，五个真实完整签名与inventory002/checklist002逐项核对。本次仅收尾四文档状态，不新审源码。报告补记、checklist002五Reviewed框及inventory002均已写后立即回读；本索引最后同步。
**M01 Reviewed569/known647；E01 Reviewed50/known128；本批+5、known+0。** inventory002 Reviewed28/28余0，checklist002 Reviewed25/25余0。source/candidate Reviewed/Reviewed仅原报告窗口，mapping Unknown / NeedsEvidence；Confirmed/NotImplemented新增0。NeedsEvidence不等于等价或缺实现，不修复，有限静态Reviewed不代表验收或支持闭包。
- [ ] 方法验收、支持/候选闭包、页组、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；唯一串行，仅文档，无委派、终端脚本、构建测试、运行、源码修改或artifacts整理。
下一真实ID仅从[inventory003](../../inventory/m01-av/methods-e01-003.md)首项取得：M01-F014-H377，`STDMETHOD(CD3DDeviceWrapper::SetRenderState)(D3DRENDERSTATETYPE State, DWORD Value)`，H377–380 N，仍NotReviewed/NotReviewed；仅登记，不拓下一组。

## 历史 E01 第九批
[H331/H335/H339/H343/H347五独立段报告](M01-E01-H331-H347.md)已写后全文回读，checklist002五Reviewed框已勾；inventory002同步。本批+5、known+0：M01 Reviewed564/known647，E01 Reviewed45/known128；inventory002 23/28余5，checklist002 20/25余5。source/candidate Reviewed/Reviewed仅报告完整宏及候选必要局部，mapping Unknown / NeedsEvidence；Confirmed/NotImplemented新增0。不判等价或缺实现、不修复。
- [ ] 方法验收、支持/候选闭包、页组、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。x86/x64/托管NotRun；仅串行文档，无委派、终端脚本、运行、源码修改或artifacts整理。下一真实后五H352/H357/H362/H367/H372未审；本批各同步文件回读后才继续。

## 当前 E01 第八批（覆盖以下全部历史）
先实际回读第七批report、五Reviewed框及inventory002，将本索引补齐554/known647、E01 35并写后回读；再按真实清单完成[H297/H300/H315/H320/H325五独立段报告](M01-E01-H297-H325.md)。新报告已写后全文回读，随后checklist002五Reviewed框已勾并全文回读，inventory002已同步并全文回读；本索引最后写回。
**M01 Reviewed559/known647；E01 Reviewed40/known128；本批+5、known+0。** inventory002 Reviewed18/28余10，checklist002 Reviewed15/25余10。source/candidate Reviewed/Reviewed仅报告完整源宏、候选体及必要局部，精确mapping Unknown / NeedsEvidence；Confirmed/NotImplemented新增0，无新增必要独立问题单。不以无命中或未映射推缺实现，不判等价，不修复。
- [ ] 方法验收、支持/候选闭包、页组、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段完成且另获授权前禁止修复。x86/x64/托管NotRun；唯一串行，仅文档，无委派、终端脚本、构建测试、运行、源码修改或artifacts整理。
下一真实清单五项，均未审，owner CD3DDeviceWrapper：H331 `STDMETHOD(SetViewport)(CONST D3DVIEWPORT9* pViewport)`；H335 `STDMETHOD(GetViewport)(D3DVIEWPORT9* pViewport)`；H339 `STDMETHOD(SetMaterial)(CONST D3DMATERIAL9* pMaterial)`；H343 `STDMETHOD(GetMaterial)(D3DMATERIAL9* pMaterial)`；H347 `STDMETHOD(SetLight)(DWORD Index, CONST D3DLIGHT9*)`。仅登记，不继续调查。

## 当前 E01 第七批收尾（覆盖以下历史）
[H243/H248/H286/H290/H294报告](M01-E01-H243-H294.md)、checklist002五Reviewed框及inventory002已实际回读核对；补齐此前未同步的本索引。M01 Reviewed554/known647，E01 Reviewed35/known128；inventory002 13/28、checklist002 10/25，本批+5、known+0。source/candidate Reviewed/Reviewed仅报告窗口，mapping Unknown / NeedsEvidence，Confirmed/NotImplemented新增0。
- [ ] 方法验收、支持/候选闭包、页组及全13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段完成且另获授权前禁止修复。x86/x64/托管NotRun；唯一串行，仅文档，无委派、终端脚本、运行或源码修改。下一真实H297 EndScene，未审。

## 当前 E01 第六批（覆盖以下历史）
[H200/H209/H220/H231/H238五独立段报告](M01-E01-H200-H238.md)已全文写后回读，再勾checklist002五Reviewed框并同步inventory002。M01 Reviewed549/known647；E01 Reviewed30/known128；本批+5、known+0，inventory002 8/28、checklist002 5/25。source/candidate Reviewed/Reviewed仅实际窗口，mapping Unknown / NeedsEvidence，Confirmed/NotImplemented新增0。
- [ ] 方法验收、支持/候选闭包、页组及全13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；Stage3GlobalLocked至全二阶段完成且另获授权，不修复。NotRun；唯一串行，无委派、终端脚本、运行、源码修改或artifacts整理。下一真实M01-F014-H243：`STDMETHOD(CD3DDeviceWrapper::GetRenderTargetData)(IDirect3DSurface9* pRenderTarget, IDirect3DSurface9* pDestSurface)`，未审。

## 当前 E01 第四、五批：十方法闭环（覆盖以下历史）
[首五H120/H124/H131/H138/H143](M01-E01-H120-H143.md)全文写后回读、五框及inventory/index同步回读后，才继续[次五H147/H153/H169/H181/H191](M01-E01-H147-H191.md)；次五报告亦已全文写后回读，checklist001五框与inventory001/002现同步。
**M01 Reviewed544/known647；E01 Reviewed25/known128；本次+10、known+0。** inventory001为22/22、002为3/28，checklist001为25/25有限静态Reviewed，不是页/组验收。每方法独立完整签名、完整源体/宏、返回/输出/接口责任、有限候选桥和NeedsEvidence均见两报告；source/candidate Reviewed/Reviewed仅实际窗口，精确mapping Unknown，Confirmed/NotImplemented新增0，无新增必要独立问题单。
- [ ] 方法验收、支持/候选闭包、E01页/组、M01与全13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。Stage3GlobalLocked至全13模块二阶段结束且另获授权，不修复不判等价。x86/x64/托管NotRun；唯一串行、无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。下一真实M01-F014-H200：`STDMETHOD(CD3DDeviceWrapper::CreateIndexBuffer)(UINT Length, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DIndexBuffer9** ppIndexBuffer, HANDLE* pSharedHandle)`，NotReviewed。

## 当前 E01 第四批
[H120–H143五方法报告](M01-E01-H120-H143.md)已落盘并全文回读，checklist001五Reviewed框、inventory001已同步。M01 Reviewed539/known647；E01 Reviewed20/known128；本批+5、known+0。inventory001为20/22，checklist001为20/25。source/candidate Reviewed/Reviewed仅报告窗口；mapping Unknown，NeedsEvidence，Confirmed/NotImplemented新增0。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。
- [ ] 方法验收、支持/候选闭包、E01页/组、M01与全13模块二阶段父门。
Stage3GlobalLocked至全部13模块二阶段结束且另获授权；不修复不判等价。x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。下一真实H147/H153/H169/H181/H191。以下所有旧当前段为历史。

## 当前 E01 第三批五方法真实文档交付
[H097/H103/H107/H112/H117五独立shortreport](M01-E01-H097-H117.md)已实际落盘并全文写后回读；随后[checklist001](../../checklists/m01-av/methods-e01-001.md)五Reviewed框勾选、[inventory001](../../inventory/m01-av/methods-e01-001.md)同步，均逐文件写后全文回读。本索引最后同步并回读。第二批五框及余段先确认，并已先将索引529/647、E01 10/128写后读。
**M01 Reviewed534/known647；E01 Reviewed15/known128。** 本批+5、known+0；inventory001已审15/22，checklist001已审15/25。三显式诊断体与两HRESULT宏桩分别记录完整签名、参数、输出不写及返回合同；交换链候选实际创建/获取证据、游标/计数映射的不足逐项留报告，不由无同名断缺实现，不机械判全部缺实现或不等价。source/candidate Reviewed/Reviewed仅限实际静态窗口；精确mapping Unknown，finding NeedsEvidence，无新增必要独立问题单，Confirmed/NotImplemented新增0。
- [ ] 五方法验收、支持/候选闭包、E01页/组、M01及全部13模块二阶段父门。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。Stage3GlobalLocked：全部二阶段结束且另获授权前不修复、不宣称等价。x86/x64/托管NotRun；仅文档、唯一串行，无委派、终端脚本、运行、构建测试或源码修改。下一真实五项H120/H124/H131/H138/H143仅登记未审；下方所有旧当前段为历史，不覆盖本段。

## 当前 E01 第二批五项登记收尾
[第二批五独立段报告](M01-E01-M006-H091.md)已全文回读；[checklist001](../../checklists/m01-av/methods-e01-001.md)余段已核对，M006、H065、H068、H071、H091五个Reviewed框均已勾，验收gate未勾；[inventory001](../../inventory/m01-av/methods-e01-001.md)登记同批五项。
**M01 Reviewed529/known647；E01 Reviewed10/known128。** 第二批+5、known不变；source/candidate Reviewed/Reviewed仅限报告静态窗口，精确mapping Unknown、finding NeedsEvidence。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；无新增Confirmed/NotImplemented或必要独立问题单。
- [ ] 方法验收、支持闭包、E01页/组、M01及全部13模块二阶段父门。
Stage3GlobalLocked：全部二阶段完成且另获授权前不修复、不宣称等价。x86/x64/托管NotRun；唯一串行，无委派、终端脚本、运行、构建测试或源码修改。下一真实五项H097、H103、H107、H112、H117；下方计数为历史，不覆盖本段。

## 当前 E01 首批五项静态闭环
[五独立段报告](M01-E01-M001-M005.md)已全文回读，随后[001 inventory](../../inventory/m01-av/methods-e01-001.md)与[001 checklist](../../checklists/m01-av/methods-e01-001.md)同步M001–M005 source/candidate Reviewed/Reviewed并勾方法框；仅静态有限窗口，精确mapping Unknown，finding NeedsEvidence，不是验收。
**M01 Reviewed524/known647；E01 Reviewed5/known128。** 本批+5，known不变；完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。补证逐项留真实报告，无需新增独立问题单，不创建或引用I018；Confirmed/NotImplemented新增0。
- [ ] 五方法验收、E01页gate、M01与全部13模块二阶段父门。Stage3GlobalLocked，全部二阶段完成并另获授权前不修复。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一串行五项：M006、H065、H068、H071、H091。下方计数均为历史，不覆盖本段。

## 当前同步：E01全128方法框齐全（仅文档转录，0审）
沿用[types-e01及五页真实inventory](../../inventory/m01-av/types-e01.md)既有核验：128有体定义（8显式＋114 NOTIMPL＋6分配宏实例），20仅声明不增known。本轮未重新调查header、未读取实现行为；只转录剩余103项完整签名/稳定ID/source链接，不扩候选调查，不新增行为结论或空review。
**M01 Reviewed519 / known647；E01 Reviewed0 / known128；本轮Reviewed+0。** 这是已知定义累计，不是全模块分母或全仓覆盖率。F014实体归M01，跨M08设备职责只引用；支持宏不重复计M11，声明若后续定位外部定义按真实physical owner处理。
六页方法框128/128全部未勾：[001](../../checklists/m01-av/methods-e01-001.md)25、[002](../../checklists/m01-av/methods-e01-002.md)25、[003](../../checklists/m01-av/methods-e01-003.md)25、[004](../../checklists/m01-av/methods-e01-004.md)25、[005](../../checklists/m01-av/methods-e01-005.md)25、[006](../../checklists/m01-av/methods-e01-006.md)3；无剩余PendingChecklist。002–006逐页写后全文回读再创建下一页，001亦已回读；宏有体没有因header、NOTIMPL或尾分号漏计。source-review/candidate-review均NotReviewed/NotReviewed，候选NeedsEvidence，mapping Unknown。支持/包含/SDK/ABI/实际配置、隐式成员及外部声明定义闭包Partial / NeedsEvidence；全M01分母Unknown / MethodInventoryIncomplete。下方旧“当前”段均为历史，不覆盖本段。
- [ ] E01逐方法静态review、各页验收gate、支持/候选闭包与验收、M01及全部13模块二阶段父门；均未满足，方法框创建完成不等于审查或验收。Stage3GlobalLocked至全部13模块二阶段全局门完成，修复仍须另获授权；x86/x64/托管NotRun。
下一首审方法仅读真实签名：**M01-F014-M001 `__allocator inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new(size_t cb)`**（H38宏实例 / MemUtils.h A230，见001）。本轮止于签名登记，未开展该方法审查。无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 当前同步：B08四inline已有限静态Reviewed
[四独立段报告](M01-B08-M001-M004.md)已实际创建并全文回读，随后[B08 inventory](../../inventory/m01-av/methods-b08-001.md)、[checklist](../../checklists/m01-av/methods-b08-001.md)和[I017必要补证](../../issues/m01-av/M01-AV-I017.md)均已逐文件写后回读。本索引最后同步并立即回读；交付仅此五文档。
四精确签名、完整定义23–45/47–71/73–81/83–95、头声明及必要枚举/常量均见报告；candidate仅Identity6–39、VideoOwner81–106/143–171/327–387、AudioOwner30–61。source/candidate=Reviewed/Reviewed仅限实际静态窗口；集合映射、RIP可达/配置、浮点换算合同、入队/关闭所有权逐项NeedsEvidence，不要求等价证明才记录，不扩完整engine。
**M01 Reviewed519/known519；B07 Reviewed113/known113；B08 Reviewed4/known4。** 本批Reviewed+4，known不增，已知未审0不代表全模块分母已知。SourceLocated，精确mapping Unknown，mapping/finding=NeedsEvidence；Confirmed/NotImplemented新增0。[B07四声明分类](M01-B07-declaration-support.md)仍不新增定义，支持Unknown，F082定义不重复计B07。
- [ ] 四方法验收、B08/B07及M01和全部13模块二阶段父门；完整方法分母及父支持Unknown，MethodInventoryIncomplete / SupportClosureUnknown。Stage3GlobalLocked至全部13模块二阶段结束且另获授权前不修复；x86/x64/托管NotRun。无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
本段为B08交付历史；原下一queue E01已在顶部开展目录核验，当前计数及唯一文档续接以上方E01段为准，不授权行为审查。

## 当前最终串行交付：B07 F081-M011–M015（覆盖下方历史计数）
[最后五宏shortreport五独立段](M01-B07-F081-M011-M015.md)已实际落盘并全文回读；[inventory 010](../../inventory/m01-av/methods-b07-010.md)、[checklist 010](../../checklists/m01-av/methods-b07-010.md)及[I017逐项补证](../../issues/m01-av/M01-AV-I017.md)均已更新并逐文件写后读。本索引最后同步写入并随即回读。
M011数组new、M012标量delete、M013数组delete、M014 placement new、M015 placement delete：完整嵌套owner签名、H746/M231–235真实宏实例、必要AllocClear/Free双分支与节点使用、有限VideoOwner候选窗口均见报告；不以未见数组/placement调用或GC差异推缺实现。
**M01 Reviewed515/known515；B07 Reviewed113/known113；010页15/15；既有清单未审0。** 本批Reviewed+5，known不变，支持不重复计数；不代表完整分母已知或B07验收完成。SourceLocated，静态source/candidate=Reviewed/Reviewed仅限报告窗口；精确mapping Unknown，mapping/finding=NeedsEvidence；Confirmed/NotImplemented新增0。
- [ ] 五项方法验收及全部父门；头仅声明4项、SDK/ABI/配置/支持/候选完整闭包及M01完整分母Unknown，MethodInventoryIncomplete / SupportClosureUnknown。Stage3GlobalLocked，全部13模块二阶段结束且另获授权前禁止修复；不推Equivalent/Passed。x86/x64/托管NotRun；唯一串行，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一仅队列名：B07支持闭包补证 / B08。

## 当前串行宏第二批 F081-M006–M010（覆盖下方历史）
[五独立段报告](M01-B07-F081-M006-M010.md)已全文回读；[inventory 010](../../inventory/m01-av/methods-b07-010.md)、[checklist 010](../../checklists/m01-av/methods-b07-010.md)及[I017](../../issues/m01-av/M01-AV-I017.md)本次同步核读。上一批索引漏登，现补记既有Reviewed，不新增或重复计数。
M01 Reviewed510/known515；B07 Reviewed108/known113；010页10/15。剩余F081-M011–M015五项NotReviewed/NotReviewed。M006 placement delete、M007 AddRef、M008 Release、M009 QueryInterface、M010嵌套节点标量new的完整签名、source宏实例及有限candidate见报告。
- [ ] 方法验收及全部父门；精确mapping Unknown，mapping/finding=NeedsEvidence；Confirmed/NotImplemented新增0。头仅声明4项、配置/支持/候选闭包及M01完整分母Unknown，MethodInventoryIncomplete / SupportClosureUnknown。Stage3GlobalLocked至全13模块二阶段完成且另获授权；x86/x64/托管NotRun。不修复。

## 当前串行宏第一批 F081-M001–M005（覆盖下方历史）
[五独立方法报告](M01-B07-F081-M001-M005.md)全文写后读，再更新并回读[checklist 010](../../checklists/m01-av/methods-b07-010.md)五项双Reviewed子框与[inventory 010](../../inventory/m01-av/methods-b07-010.md)。[I017](../../issues/m01-av/M01-AV-I017.md)同步五项待证；本索引随即回读。
M001/M002为H49、MemUtils.h230/231完整标量/数组分配实例；M003/M004为232/233完整标量/数组释放；M005为234完整placement清零。完整签名、必要AllocClear/Free分支及有限VideoOwner字段/构造/关闭候选证据逐方法在报告，非以GC差异判缺实现。
**M01 Reviewed505/known515；B07 Reviewed103/known113；010页5/15；剩余F081-M006–M015共10。** known不变，Confirmed/NotImplemented新增0。静态Reviewed/Reviewed，SourceLocated；精确mapping Unknown，mapping/finding=NeedsEvidence。
- [ ] 方法验收及全部父门；头仅声明4项、配置/支持/候选闭包及M01完整方法分母Unknown，MethodInventoryIncomplete / SupportClosureUnknown。全13模块二阶段完成且另获授权前Stage3GlobalLocked。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 当前最终串行交付：B07 M096–M098（覆盖下方历史计数/续接）
[三个独立shortreport段](M01-B07-M096-M098.md)已实际落盘并全文回读，随后[checklist 009](../../checklists/m01-av/methods-b07-009.md)三个真实Reviewed[x]、[inventory 009](../../inventory/m01-av/methods-b07-009.md)、[I017逐方法待证依据](../../issues/m01-av/M01-AV-I017.md)均已写后逐文件回读。本索引最后写入并随即回读；前3批既有交付未重复计数。
| 方法 | 完整真实签名 | cpp完整定义（签名；体）/h | 直接候选及未决 |
|---|---|---|---|
| M096 | `bool CWmpStateEngine::SubArcMethodStack::IsEmpty(void) const` | 4562–4569（4562–4566；4567–4569）/791–794 | VideoOwner Enqueue90–106/Run327–387；空判断、回返后准入、异步在途/关闭及失败对应NeedsEvidence |
| M097 | `HRESULT CWmpStateEngine::SetSafeForScripting(__in IWMPPlayer *pIWMPMedia)` | 4580–4619（4580–4584；4585–4619）/564–567 | VideoOwner OpenAsync108–128、MediaFoundationSample.cs Create284–366；安全选项/来源信任、条件设置与失败释放对应NeedsEvidence |
| M098 | `HRESULT CWmpStateEngine::RaisePrerolledIfNecessary(void)` | 4621–4648（4621–4625；4626–4648）/569–572 | VideoOwner PrerollAsync130–140/Pump221–273，Identity ObserveOpenAsync255–373/元数据233–253/Notify77–88；刷新、提交与通知顺序、重复重发和错误重试NeedsEvidence |
原完整体、头声明、必要嵌套栈/回返调度、条件安全设置及preroll重置/提交局部均已实际核读。候选路径为WpfGfxShape/Code/WpfGfxShape/Core/Av/；VideoOwner=IndependentVideoPlaybackOwner.cs，Identity=IndependentMediaIdentity.cs。支持仅局部证据、不重复计审、不扩系统。
**M01 Reviewed500/known515；B07 Reviewed98/known113；009页17/17静态Reviewed；已知未审15（010页宏）。** 本批仅Reviewed+3，known不增；15宏仍NotReviewed/NotReviewed；Confirmed/NotImplemented新增0。SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限报告范围；精确mapping Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。
- [ ] 三方法验收/错误gate、支持/CandidateOnly及全部父门；完整分母和支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。静态Reviewed不等于Equivalent/Passed或验收完成，不推缺实现、不修复。
下一宏签名仅清单：[inventory 010](../../inventory/m01-av/methods-b07-010.md) / [checklist 010](../../checklists/m01-av/methods-b07-010.md)，首项M01-F081-M001 `__allocator inline __bcount(cb) void * __cdecl CWmpStateEngine::operator new(size_t cb)`；不审宏、不勾宏。全13模块二阶段结束且另获授权前Stage3GlobalLocked。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 当前串行交付：第一小批M093–M095（覆盖下方历史）
[三个独立报告段](M01-B07-M093-M095.md)已全文写后读，随后checklist三个真实Reviewed[x]与inventory已写后读。Push4474–4492/h776–779、PopAndCall4503–4525/h781–784、Clear4536–4551/h786–789完整原体与VideoOwner Enqueue90–106/Run327–387/Close305–325直接候选、节点分配/递归续接/失败恢复必要局部已核读。LIFO次序、部分提交、先删后回调与失败消耗、丢弃与取消/清理生命周期对应NeedsEvidence；精确mapping及支持/CandidateOnly闭包Unknown，owner M01/B07/I017。
M01 Reviewed494→497/known515，B07 Reviewed92→95/known113；009页14/17，已知未审18。M096–M098及15宏未审。known不增、支持不重计，Confirmed/NotImplemented新增0。
- [ ] 方法验收/错误gate、支持及全部父门未勾；MethodInventoryIncomplete / SupportClosureUnknown；全13模块二阶段结束且另获授权前Stage3GlobalLocked。非Equivalent/Passed/Confirmed/NotImplemented；x86/x64/托管NotRun。唯一串行，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。下一仅本任务第二小批M096–M098。

## 当前串行交付 M088–M092五方法（覆盖下方全部历史）
[五独立报告段全文](M01-B07-M088-M092.md)已实际写入并全文回读后，才写[checklist 009](../../checklists/m01-av/methods-b07-009.md)五个真实Reviewed[x]；五方法验收主框保持[ ]。原完整定义/声明及直接候选排队、引用、栈推进/失败必要局部均已核读。
| 方法 | 真实完整签名 | cpp完整定义（签名；完整体）/h |
|---|---|---|
| M088 | `HRESULT CWmpStateEngine::SignalSelf(void)` | 4375–4405（4375–4379；4380–4405）/559–562 |
| M089 | `static HRESULT CWmpStateEngine::SubArcMethodStack::SubArcMethodItem::Create(SubArcMethod method, SubArcMethodItem **ppItem)` | 4416–4434（4416–4422；4423–4434）/750–755 |
| M090 | `CWmpStateEngine::SubArcMethodStack::SubArcMethodStack(UINT uiID)` | 4436–4443（4436–4439；初始化列表4439–4440；体4441–4443）/763–765 |
| M091 | `CWmpStateEngine::SubArcMethodStack::~SubArcMethodStack(void)` | 4445–4453（4445–4448；4449–4453）/767–769 |
| M092 | `void CWmpStateEngine::SubArcMethodStack::SetStateEngine(CWmpStateEngine *pCWmpStateEngine)` | 4455–4463（4455–4459；4460–4463）/771–774 |
候选为WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentVideoPlaybackOwner.cs字段9–15、构造81–88、Enqueue90–106、Close/WaitForExit305–325、Run327–387，以及IndependentMediaIdentity.cs AddRef915–918/Release921–933引用局部。M088 shutdown/去重/排队引用与Task准入完成；M089节点分配/部分提交与闭包封装；M090空栈/owner绑定及线程启动；M091丢弃续接与排空取消/清理错误；M092非计数owner/实例委托、先出栈删除再执行的失败消耗，各对应NeedsEvidence。原必要支持inl83–95、StateThread.cpp398–440、cpp1332–1338及Push/PopAndCall/Clear只作支持，不新增计数或系统调查。
[inventory 009](../../inventory/m01-av/methods-b07-009.md)、checklist 009及[I017](../../issues/m01-av/M01-AV-I017.md)当前登记均已实际写后读；本索引为末次登记，写后立即回读。
M01 Reviewed489→494/known515，B07 Reviewed87→92/known113，已知未审均21；009页11/17、未审6，008页10/10不变。仅M088–M092各新增Reviewed一次，known不增、支持不重计，Confirmed/NotImplemented新增0。M093–M098仍NotReviewed/NotReviewed，即使必要支持体已读亦不计审。
SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告静态范围；精确mapping及支持/CandidateOnly闭包Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。未知不等价、不推缺实现，非Equivalent/Passed/Confirmed/NotImplemented。
- [ ] 五方法验收/错误gate、支持及全部父门未勾；MethodInventoryIncomplete / SupportClosureUnknown；全13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。x86/x64/托管NotRun。
下一仅目录M093 `HRESULT CWmpStateEngine::SubArcMethodStack::Push(SubArcMethod method)`，cpp4474–4492/h776–779；本次仅支持核读，不新增Reviewed。唯一串行；无子委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 历史串行交付 M083–M087本批闭环
M083–M085三份既有报告已全文回读，先补实际Reviewed子框、index487/515及I017并逐文件回读；M086/M087仅核原完整体/声明与直接候选及必要局部支持，两份新shortreport均实际写入并全文回读后才勾checklist Reviewed[x]。五方法验收主框仍[ ]。
| 独立报告 | 完整真实签名 | cpp完整定义（签名；完整体）；h声明 |
|---|---|---|
| [M083](M01-B07-M083.md) | `HRESULT CWmpStateEngine::ContinueSeekToAndScrubArc(void)` | 4159–4210（4159–4163；4164–4210）；374–377 |
| [M084](M01-B07-M084.md) | `static Optional<ActionState::Enum> CWmpStateEngine::MapWmpStateEngine(__in WMPPlayState playerState)` | 4222–4256（4222–4227；4228–4256）；596–600 |
| [M085](M01-B07-M085.md) | `HRESULT CWmpStateEngine::MediaFinished()` | 4267–4290（4267–4269；4270–4290）；288–289 |
| [M086](M01-B07-M086.md) | `HRESULT CWmpStateEngine::RaiseEvent(__in AVEvent event, __in HRESULT failureHr)` | 4303–4325（4303–4308；4309–4325）；548–552 |
| [M087](M01-B07-M087.md) | `void CWmpStateEngine::PlayerReachedActionStatePlay(void)` | 4341–4364（4341–4345；4346–4364）；554–557 |
M086直接候选Identity Notify77–88及OnEnded/OnFailed：关闭准入/送达、HRESULT与void/Failure/回调异常对应NeedsEvidence。M087直接候选Identity PublishMetadata233–241/TryCommitOpen243–253/ObserveControlAsync638–662、VideoOwner CaptureMetadata294–303：actual提交后重复Play七步刷新/首失败停止及部分提交与候选打开快照/代次/异常对应NeedsEvidence。其余三方法沿用报告；支持不新增计数，不扩全系统调查。
[inventory 009](../../inventory/m01-av/methods-b07-009.md)、[checklist 009](../../checklists/m01-av/methods-b07-009.md)、[I017](../../issues/m01-av/M01-AV-I017.md)最终登记均已逐文件实际写后读；本索引最终段写后立即回读。M01 Reviewed489/known515，B07 Reviewed87/known113，已知未审均26；009页6/17、008页10/10。本批五方法各新增Reviewed一次，484→487→489、82→85→87；known不增、支持不重计，Confirmed/NotImplemented新增0。
SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告有限静态范围；精确mapping和支持/CandidateOnly闭包Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。非Equivalent/Passed/Confirmed/NotImplemented，不推等价或缺实现。
- [ ] 验收/错误gate、支持及全部父门未勾；MethodInventoryIncomplete / SupportClosureUnknown；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。x86/x64/托管NotRun。
下一仅精确签名清单：M01-F080-M088 `HRESULT CWmpStateEngine::SignalSelf(void)`，cpp签名4375–4379、完整体4380–4405，h559–562；未读其体、不新增Reviewed。唯一串行；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 历史串行交付 M083–M085补登记
三份既有独立报告[M083](M01-B07-M083.md)、[M084](M01-B07-M084.md)、[M085](M01-B07-M085.md)已全文回读；checklist 009三个真实Reviewed子框[x]已实际写后读，验收主框仍[ ]。M01 Reviewed487/known515，B07 Reviewed85/known113，未审均28；009页4/17。仅补三方法Reviewed各一次，known不增、支持不重计，Confirmed/NotImplemented新增0。
source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限各报告静态范围；mapping/finding=NeedsEvidence，精确mapping及支持/CandidateOnly闭包Unknown，owner M01/B07/I017。不推等价或缺实现；验收/支持/父门未勾，MethodInventoryIncomplete / SupportClosureUnknown；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked。x86/x64/托管NotRun。下一仅本批M086、M087。

## 历史串行交付 M082及M081旧账闭环
M081既有报告全文回读、inventory 008补读、checklist真实Reviewed[x]核实后，已先补I017及本索引至483/515、B07 81/113并逐文件写后读，旧账不重复计数。
本次唯一新审M01-F080-M082 `HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)`：cpp4129–4148（签名4129–4133、完整体4134–4148），h364–367；[独立shortreport](M01-B07-M082.md)已实际写入并分段全文回读，之后才补[checklist 009](../../checklists/m01-av/methods-b07-009.md)真实Reviewed[x]并回读；[inventory 009](../../inventory/m01-av/methods-b07-009.md)、[I017](../../issues/m01-av/M01-AV-I017.md)均逐文件写后读。
直接候选Identity BeginSeek761–817/ObserveSeekAsync663–695、VideoOwner SeekAsync197–219/Pump221–293局部；原必要支持BeginSeekToArc/Push不计新方法。原先压续接再启动seek与候选scrub标志/异步帧完成、部分提交及HRESULT/Task/HResult/超时/EOF对应NeedsEvidence，owner M01/B07/I017；精确mapping和支持/CandidateOnly闭包Unknown，未知不等价、不认定缺实现。
当前M01 Reviewed484/known515，B07 Reviewed82/known113，已知未审均31；009页Reviewed1/17、未审16，008页10/10不变。仅M082新增Reviewed一次，known不增、支持不重计，Confirmed/NotImplemented新增0。SourceLocated，source-review/candidate-review Reviewed/Reviewed仅限有限静态交付，mapping/finding NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented。
- [ ] 验收/错误gate、支持及全部父门未勾；MethodInventoryIncomplete / SupportClosureUnknown。全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
下一真实M083仅清单：`HRESULT CWmpStateEngine::ContinueSeekToAndScrubArc(void)`，cpp签名4159–4163、完整体4164–4210，h374–377；未审其体，不新增Reviewed。

## 历史串行交付 M081
[M081独立报告](M01-B07-M081.md) `HRESULT CWmpStateEngine::FinishSeekToArc(void)`已全文回读；inventory 008已补回读、checklist 008真实Reviewed[x]已核实；I017补写并回读完成。
M01 Reviewed483/known515，B07 Reviewed81/known113，未审均32；008页10/10。仅M081新增Reviewed一次，known不增，mapping/finding NeedsEvidence，Confirmed/NotImplemented新增0；验收/支持/父门未勾，全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，NotRun。下一M082 `HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)`。

## 历史串行交付 M080
[M080独立报告](M01-B07-M080.md) `HRESULT CWmpStateEngine::BeginSeekToArc(void)`已实际写入并全文回读，checklist Reviewed[x]，inventory/I017逐文件写后读。
M01 Reviewed482/known515，B07 Reviewed80/known113，未审均33；008页9/10。known不增，mapping/finding NeedsEvidence，Confirmed/NotImplemented新增0；验收/支持/父门未勾，Stage3GlobalLocked，NotRun。下一M081。

## 历史串行交付 M078–M079
M078 `HRESULT CWmpStateEngine::BeginUrlArc(void)`：[报告](M01-B07-M078.md)已写入并全文回读，checklist Reviewed子框[x]，inventory/I017已同步；验收未勾。
M079 `HRESULT CWmpStateEngine::ContinueUrlArc(void)`：[报告](M01-B07-M079.md)已全文回读及Reviewed子框登记，inventory/I017同步；恒S_OK局部事实不提升跨层结论。
M01 Reviewed481/known515，B07 Reviewed79/known113，未审34；known不增。下一M080 `HRESULT CWmpStateEngine::BeginSeekToArc(void)`。mapping/finding NeedsEvidence，Confirmed/NotImplemented新增0；支持及父门Unknown未勾，Stage3GlobalLocked，x86/x64/托管NotRun。

## 当前唯一有效登记：M073–M077本批全部交付收尾

四份既有报告M073–M076已先全文读取；M077仅定向核读直接候选及必要局部支持，新独立shortreport已实际落盘并全文回读。本批交付为1份新报告及4份既有报告登记，不扩领M078或其他范围。[checklist 008](../../checklists/m01-av/methods-b07-008.md)五个真实Reviewed子框已实际写为[x]并全文回读，五个验收主框仍[ ]；[inventory 008](../../inventory/m01-av/methods-b07-008.md)及[I017](../../issues/m01-av/M01-AV-I017.md)新增证据、状态、计数和锁均已逐文件写后回读。本索引最后写入并立即回读新增完整段。

| methodId / 独立报告 | 完整真实签名 | cpp完整定义（签名；体起）；h声明 |
|---|---|---|
| [M01-F080-M073](M01-B07-M073.md) | `HRESULT CWmpStateEngine::InternalCanSeek(void)` | 3497–3536（3497–3501；3502）；523–526 |
| [M01-F080-M074](M01-B07-M074.md) | `HRESULT CWmpStateEngine::UpdateHasAudioForWmp11(void)` | 3538–3606（3538–3542；3543）；528–531 |
| [M01-F080-M075](M01-B07-M075.md) | `HRESULT CWmpStateEngine::DoVolumeArc(void)` | 3618–3657（3618–3622；3623）；320–323 |
| [M01-F080-M076](M01-B07-M076.md) | `HRESULT CWmpStateEngine::DoBalanceArc(void)` | 3670–3709（3670–3674；3675）；325–328 |
| [M01-F080-M077](M01-B07-M077.md) | `HRESULT CWmpStateEngine::DoRateArc(void)` | 3721–3761（3721–3725；3726）；330–333 |

五项source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅表示报告列明的有限静态交付；精确一对一映射Unknown，mapping/finding=NeedsEvidence。I017关联扩至M077：动态seek能力、条件音频刷新/未知元数据、volume/balance单位及pending/current/actual与target/异步失败、独立rate/action联动及值域/状态/音频限制、特殊成功码及COM/异常/Task错误对应均待证。SetHasAudio、util.inl及候选owner局部仅必要支持，不增known/Reviewed；reader/共享接收者、转换/设备、首播/重播/clock与CandidateOnly双向闭包Unknown。

**当前M01 Reviewed479/known515、B07 Reviewed77/known113，已知未审均36；008页Reviewed6/known10、未审4，007页13/13不变。** 本批从474/72各仅增加Reviewed5一次；known不增、旧项与支持不重计，Confirmed/NotImplemented新增0。M072既有Reviewed保留，M078–M081仍SourceLocated、NotReviewed/NotReviewed、精确候选Unknown；本批不领取下一项。

- [ ] 五项验收/错误gate仍NeedsEvidence；Reviewed不等于验收通过，非Equivalent/Passed/Confirmed/NotImplemented，跨层未知不判缺实现。
- [ ] 完整分母及宏/配置/继承/ABI/生成/隐式成员、CandidateOnly双向支持闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门全部未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

x86/x64/托管NotRun；唯一串行，无子委派、终端脚本、运行、构建测试、源码修改或artifacts整理。五报告均已全文读，本批仅新建M077并同步四份登记文档；不新范围，不修复。以下全部旧状态/计数/下一项仅历史，不覆盖本节。

## 历史登记：M068–M072已有报告登记闭环

[M068–M072五方法报告](M01-B07-M068-M072.md)本次已分段全文读取，与[inventory 007](../../inventory/m01-av/methods-b07-007.md)/[008](../../inventory/m01-av/methods-b07-008.md)五个真实签名、完整定义/签名/体起及h声明逐项核对一致；仅登记既有报告，不新审源码。[checklist 007](../../checklists/m01-av/methods-b07-007.md)M068–M071四个既有Reviewed子框已逐项回读为[x]，[008](../../checklists/m01-av/methods-b07-008.md)M072已实际补勾并立即回读为[x]；五个方法验收主框均保持[ ]。两页inventory当前Reviewed行与摘要、[I017](../../issues/m01-av/M01-AV-I017.md)必要待证依据、报告登记说明均已写后立即回读。

| methodId | 已核对完整真实签名 | cpp完整定义（签名；体起）；h声明 |
|---|---|---|
| M01-F080-M068 | `HRESULT CWmpStateEngine::PlayToRealPauseArc_Pause(void)` | 3259–3289（3259–3263；3264）；423–426 |
| M01-F080-M069 | `HRESULT CWmpStateEngine::PlayToRealPauseArc_Done(void)` | 3291–3319（3291–3295；3296）；428–431 |
| M01-F080-M070 | `HRESULT CWmpStateEngine::PlayToFakePauseArc_Done(void)` | 3332–3370（3332–3336；3337）；433–436 |
| M01-F080-M071 | `HRESULT CWmpStateEngine::Arc_ActionStateComplete(void)` | 3383–3418（3383–3387；3388）；484–487 |
| M01-F080-M072 | `HRESULT CWmpStateEngine::UpdateCanPause(void)` | 3431–3484（3431–3435；3436）；498–501 |

source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅表示既有有限静态交付，mapping/finding=NeedsEvidence。I017关联扩至M072：pause/EVR clock/Buffer/Ended等待、暂停位置缓存及时间线、静音mask/scrub与actual/current分离、状态先写再续接、preroll/能力刷新/共享提交与未知能力语义，以及各自COM/特殊成功码/栈/部分提交/OOM和候选准入/Task/State/帧/事件错误对应仍待证。Arc_WaitForActionState、DoVolumeArc、SetCanPause、util.inl、PresenterWrapper仅必要支持，不新增known/Reviewed、不扩领M075；COM、宏、栈、scheduler、SharedState接收者及reader下层Unknown。

**当前M01 Reviewed474/known515、B07 Reviewed72/known113，已知未审均41；007页Reviewed13/known13、未审0，008页Reviewed1/known10、未审9。** 本批跨页只登记Reviewed+5一次，known不增，旧项及支持不重计，Confirmed/NotImplemented新增0。

- [ ] 五方法验收/错误gate仍NeedsEvidence；Reviewed不等于验收通过，非Equivalent/Passed/Confirmed/NotImplemented，局部未见同形实现不等于缺实现。
- [ ] 完整分母、宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门全部未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

唯一下一M073仅读inventory 008既有目录签名：`HRESULT CWmpStateEngine::InternalCanSeek(void)`；cpp签名3497–3501、body3502–3536；h523–526。NotReviewed/NotReviewed、精确候选Unknown，未领取、未新审。x86/x64/托管NotRun；无子委派、终端脚本、运行、构建测试、源码修改或artifacts整理。仅本批七文档有限登记；索引最后写入并立即回读完整新增段。下方全部旧状态/计数/下一项仅历史，不覆盖本节。

## 前序登记：M063–M067已有报告登记收尾（历史）

[M063–M067五独立段报告](M01-B07-M063-M067.md)本次已分段全文读取，与[inventory 007](../../inventory/m01-av/methods-b07-007.md)真实签名清单逐项核对；inventory当前既有登记保留，不重复写入增量。仅文档登记，不读取源码、不新增行为审查。[checklist 007](../../checklists/m01-av/methods-b07-007.md)五个Reviewed子框已实际补勾并分段全文回读，五个方法验收主框保持[ ]；[I017](../../issues/m01-av/M01-AV-I017.md)已写入本批依据、计数及锁并立即回读完整新增段。

| methodId | 已核对完整真实签名 | cpp完整定义（签名；体起）；h声明 |
|---|---|---|
| M01-F080-M063 | `HRESULT CWmpStateEngine::BeginScrubArc(void)` | 3000–3073（3000–3004；3005）；469–472 |
| M01-F080-M064 | `HRESULT CWmpStateEngine::ScrubArc_Pause(void)` | 3075–3135（3075–3079；3080）；474–477 |
| M01-F080-M065 | `HRESULT CWmpStateEngine::ScrubArc_Seek(void)` | 3137–3176（3137–3141；3142）；479–482 |
| M01-F080-M066 | `HRESULT CWmpStateEngine::BeginPlayToStopArc(void)` | 3188–3219（3188–3192；3193）；402–405 |
| M01-F080-M067 | `HRESULT CWmpStateEngine::BeginPlayToPauseArc(void)` | 3233–3247（3233–3237；3238）；407–410 |

source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限既有报告有限静态交付，mapping/finding=NeedsEvidence。I017关联扩至M067：缓存阈值/保存恢复位置/静音临时play、Ended优先/样本及Buffer等待/CanPause、非递归seek/位置事件完成、WMP stop与归零flush、真实/假暂停及actual/current/音量mask/冻结，各自错误传播、部分提交与候选准入/Task/State/帧完成对应仍待证。ScrubSampleComposited、等待/完成arc、暂停callee、DoVolumeArc、BeginSeekToArc及util.inl仅必要支持，不新增known/Reviewed；M068/M070/M071不因支持读取而领取，下层闭包Unknown。

本批基线M01 Reviewed464/known515、B07 Reviewed62/known113，既有报告仅Reviewed+5至**M01 Reviewed469/known515、B07 Reviewed67/known113，已知未审均46；007页Reviewed9/known13、未审4，006页11/11不变**。本次仅同步inventory既有增量，不重复加5；known不增，旧项及支持不重计，Confirmed/NotImplemented新增0。

- [ ] 五方法验收/错误gate仍NeedsEvidence；Reviewed不等于验收通过，非Equivalent/Passed/Confirmed/NotImplemented。
- [ ] 完整分母、宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门全部未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

x86/x64/托管NotRun；唯一串行，仅补齐checklist 007/I017/本索引三文档，既有report及inventory 007保留；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。本索引为最后同步文件，写后立即分段回读完整新增段。唯一下一M068只从inventory 007既有清单读取：`HRESULT CWmpStateEngine::PlayToRealPauseArc_Pause(void)`，cpp:3259–3289（签名3259–3263；体起3264），h:423–426；NotReviewed/NotReviewed、精确映射Unknown，不自动领取。下方全部旧状态/计数仅历史，不覆盖本节。

## 前序登记：M058–M062已报告状态收尾（历史）

[M058–M062五独立段报告](M01-B07-M058-M062.md)本次已分段完整回读，真实签名、完整定义范围及声明与[inventory 006](../../inventory/m01-av/methods-b07-006.md)/[007](../../inventory/m01-av/methods-b07-007.md)当前记录逐项核对一致。本次不读取源码、不新增行为审查。[checklist 006](../../checklists/m01-av/methods-b07-006.md)已写入并回读M058既有勾选核验记录，[checklist 007](../../checklists/m01-av/methods-b07-007.md)已实际补勾M059–M062四个Reviewed子框并全文回读，[I017](../../issues/m01-av/M01-AV-I017.md)已写入并立即回读本批证据及计数。五个Reviewed子框均实际为[x]，方法验收主框均为[ ]。

| methodId | 已核对完整真实签名 | cpp完整定义；h声明 |
|---|---|---|
| M01-F080-M058 | `HRESULT CWmpStateEngine::StopToPlayArc_Done(void)` | 2789–2819；417–420 |
| M01-F080-M059 | `HRESULT CWmpStateEngine::BeginPauseToStopArc(void)` | 2830–2866；392–395 |
| M01-F080-M060 | `HRESULT CWmpStateEngine::BeginPauseToPlayArc(void)` | 2879–2899；397–400 |
| M01-F080-M061 | `HRESULT CWmpStateEngine::RealPauseToPlayArc_Play(void)` | 2911–2948；439–442 |
| M01-F080-M062 | `HRESULT CWmpStateEngine::FakePauseToPlayArc_Done(void)` | 2961–2998；444–447 |

source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限既有报告有限静态交付，mapping/finding=NeedsEvidence。I017关联扩至M062；原逻辑Play/Ended/preroll、暂停到Stop及归零、CanPause分流与缓存失效、真实暂停释放scrub/freeze及clock等待、假暂停音量mask恢复及各自失败部分提交，与候选准入/Task/State/帧完成对应仍待证。Arc_WaitForActionState、Arc_ActionStateComplete、DoVolumeArc、RaisePrerolledIfNecessary及util.inl错误转换只作报告必要支持，不新增known/Reviewed；M071不因支持读取而领取，下层闭包Unknown。

以M01 Reviewed459/known515、B07 Reviewed57/known113为基线，本批仅Reviewed+5至**M01 Reviewed464/known515、B07 Reviewed62/known113，已知未审均51；006页Reviewed11/known11、未审0，007页Reviewed4/known13、未审9**。本次同步inventory既有增量，不重复加5；known不增，旧项及支持不重计，Confirmed/NotImplemented新增0。

- [ ] 五方法验收/错误gate仍NeedsEvidence；Reviewed不等于验收通过，非Equivalent/Passed/Confirmed/NotImplemented。
- [ ] 完整分母、宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门全部未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

x86/x64/托管NotRun；唯一串行，仅四文档状态收尾，无源码读取、委派、终端脚本、运行、构建测试、源码修改或artifacts整理。本索引为最后同步文件，写后立即回读本节。唯一下一M063仅既有签名`HRESULT CWmpStateEngine::BeginScrubArc(void)`，未审、不自动领取。下方全部旧状态/计数仅历史，不覆盖本节。

## 前序登记：M053–M057五方法有限静态交付（历史）

[M053–M057真实报告](M01-B07-M053-M057.md)已实际写入并分三段全文回读；唯一串行，本次完整核读五个原体及声明、直接Pause/Stop/播放候选和arc错误/动作完成必要局部，不扩整个系统。[inventory 006](../../inventory/m01-av/methods-b07-006.md)、[checklist 006](../../checklists/m01-av/methods-b07-006.md)、[I017](../../issues/m01-av/M01-AV-I017.md)均已实际写入并逐文件回读改段；五个新增Reviewed子框已勾，方法验收主框未勾。

| methodId | 完整真实签名 | cpp完整定义；h声明 |
|---|---|---|
| M01-F080-M053 | `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Pause(void)` | 2492–2556；459–462 |
| M01-F080-M054 | `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Seek(void)` | 2566–2601；464–467 |
| M01-F080-M055 | `HRESULT CWmpStateEngine::ContinueStopToPauseArc(void)` | 2613–2634；449–452 |
| M01-F080-M056 | `HRESULT CWmpStateEngine::StopToPauseArc_Done(void)` | 2645–2722；412–415 |
| M01-F080-M057 | `HRESULT CWmpStateEngine::BeginStopToPlayArc(void)` | 2734–2777；387–390 |

source=SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告有限静态交付，mapping/finding=NeedsEvidence。原util.inl错误转换及RaisePrerolledIfNecessary通知为必要支持，不新增known/Reviewed。I017关联扩至M057，原Ended/不可pause、seek分流、scrub续接、fake pause/静音/freeze/preroll、Stop后play及错误/完成对应仍待证。

以M01 Reviewed454/known515、B07 Reviewed52/known113为基线，仅Reviewed+5至**M01 Reviewed459/known515、B07 Reviewed57/known113，已知未审均56；006页Reviewed10/known11、未审1**。known不增，旧项不重计，Confirmed/NotImplemented新增0；非Equivalent/Passed/Confirmed/NotImplemented。

- [ ] 五项验收/错误/支持gate仍NeedsEvidence；Reviewed不代表验收通过，不推等价或缺实现。
- [ ] 宏/继承/ABI/配置/WPP/生成/隐式成员、CandidateOnly双向闭包及完整分母/支持闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门全部未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改、修复或artifacts整理。仅五方法报告及四处文档登记，逐文件写后读；唯一下一M058 `HRESULT CWmpStateEngine::StopToPlayArc_Done(void)`仅既有目录cpp:2789–2819、h:417–420，仍未审、不自动领取。下方全部旧状态/计数仅历史，不覆盖本节。

## 前序登记：M048–M052已写报告状态收尾（历史）

[M048–M052五方法独立段报告](M01-B07-M048-M052.md)已全文回读；已直接读取[inventory 006五条有效状态及完整签名表](../../inventory/m01-av/methods-b07-006.md)，与报告逐项核对以下真实签名、完整定义范围及声明一致。本次不读取源码。

| methodId | 已核对完整签名 | cpp完整定义；h声明 |
|---|---|---|
| M01-F080-M048 | `HRESULT CWmpStateEngine::BeginActionStateArc(void)` | 2138–2229；339–342 |
| M01-F080-M049 | `HRESULT CWmpStateEngine::Arc_WaitForActionState(void)` | 2240–2329；489–492 |
| M01-F080-M050 | `HRESULT CWmpStateEngine::PostSeek(void)` | 2340–2381；359–362 |
| M01-F080-M051 | `HRESULT CWmpStateEngine::BeginStopToPauseArc(void)` | 2395–2427；382–385 |
| M01-F080-M052 | `HRESULT CWmpStateEngine::BeginNoScrubStopToPauseArc(void)` | 2438–2482；454–457 |

[006五个Reviewed子框](../../checklists/m01-av/methods-b07-006.md)已实际勾选，五个方法验收主框保持未勾；关联[I017](../../issues/m01-av/M01-AV-I017.md)扩至M052。source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限既有报告原体/候选有限静态交付，mapping/finding=NeedsEvidence；支持局部不额外计数。

基线M01 Reviewed449/known515、B07 Reviewed47/known113，本批仅Reviewed+5至**M01 Reviewed454/known515、B07 Reviewed52/known113，已知未审均61；006页Reviewed5/known11、未审6**。本次仅补文档同步，不重复增加inventory已登记的五项；known不增，Confirmed/NotImplemented新增0，非Equivalent/Passed/Confirmed/NotImplemented。

- [ ] 五项验收/错误/支持gate仍NeedsEvidence；Reviewed不等于验收通过，不判等价、不修复。
- [ ] 宏/继承/ABI/配置/WPP/生成/隐式成员、CandidateOnly双向闭包及完整分母/支持闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门全部未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked。

x86/x64/托管NotRun；仅inventory 006、checklist 006、I017及本索引四文档状态收尾，逐文件写后立即回读全部改段。无新源码读取、委派、终端脚本、运行、构建测试、源码修改、修复或artifacts整理。下一M01-F080-M053仅既有签名：`HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Pause(void)`；仍未审、不调查行为、不勾Reviewed、不自动领取。下方全部旧状态/计数仅历史，不覆盖本节。

## 前序登记：M047已写报告状态收尾（历史）

[M047独立报告](M01-B07-M047.md)已全文回读，真实签名为`HRESULT CWmpStateEngine::BeginNewTransition(void)`；[005 Reviewed框](../../checklists/m01-av/methods-b07-005.md)已实际勾选，并同步[inventory真实行](../../inventory/m01-av/methods-b07-005.md)。source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限报告静态核读；mapping/finding=NeedsEvidence，关联[I017](../../issues/m01-av/M01-AV-I017.md)。原体cpp:2049–2125、声明h:311–314及候选有限范围以报告为准，本次不读取新源码。

M045/M046旧账448/515、B07 46/113不重复计数；仅M047 Reviewed+1至**M01 Reviewed449/known515、B07 Reviewed47/known113，已知未审66；005页10/10**。known不增，支持不重计；Confirmed/NotImplemented新增0，非Equivalent/Passed。验收、支持及B07/M01/全局父门全部未勾，完整分母/支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown；Stage3GlobalLocked至全部13模块二阶段完成且另获授权。x86/x64/托管NotRun；仅四文档状态收尾，无委派、终端脚本、运行、源码修改或修复。

下一M01-F080-M048签名仅从既有清单读取：`HRESULT CWmpStateEngine::BeginActionStateArc(void)`；不审行为、不勾Reviewed、不新增known。下方全部旧状态/计数仅历史，不覆盖本节。

## 前序登记：M045/M046旧账收尾（历史）

已逐文件全文回读[M045](M01-B07-M045.md)、[M046](M01-B07-M046.md)，核实[005已勾框](../../checklists/m01-av/methods-b07-005.md)和[inventory最后登记](../../inventory/m01-av/methods-b07-005.md)。本次只补同步，不再新增计数：M01 Reviewed448/known515、B07 Reviewed46/known113，已知未审67，005页9/10。M045/M046 Reviewed/Reviewed、mapping/finding=NeedsEvidence；候选和原体证据范围见两独立报告。M047仍未审。

[I017](../../issues/m01-av/M01-AV-I017.md)保持跨层待证；非Equivalent/Passed/Confirmed/NotImplemented。全部验收、支持及B07/M01/全局父门未勾；完整分母/支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。Stage3GlobalLocked至全部13模块二阶段完成且另获授权。NotRun；无委派、终端脚本、运行、源码修改。下方均历史，不覆盖本节。

## 当前串行M043–M046核验（覆盖下方历史）

监督者转交非用户确认。[M043](M01-B07-M043.md)/[M044](M01-B07-M044.md)既有完整报告均与原体/头声明及候选局部重新核实，补记后全文回读，保留Reviewed不重复新增methodId。监督444/42基线恢复两项，有效累计M01 446/515、B07 44/113、005页7/10，未审69；M045/M046未审。NeedsEvidence；验收/父门未勾，Stage3GlobalLocked。


## B07 当前监督交付：仅新增M042 DiscardOcx

[M01-B07-M042完整报告](M01-B07-M042.md)已本次实际重写并分段全文回读。原cpp:1659–1677、h:273–276及直接RemoveOcx cpp:1689–1804已读；候选BeginClose C:819–863、CompleteCloseAsync C:892–896、CloseAsync/WaitForExitAsync/Run V:305–387已读。直接支持上下文不授予其他原方法Reviewed。

以监督确认M01 443/known515、B07 41/known113为基线，本次唯一增量M042 +1：**M01 Reviewed444/known515、已知未审71；B07 Reviewed42/known113、已知未审71；005页本次监督范围5/10**。known不增。已同步[inventory 005](../../inventory/m01-av/methods-b07-005.md)、[M042 Reviewed框](../../checklists/m01-av/methods-b07-005.md)及[I017](../../issues/m01-av/M01-AV-I017.md)。先前M043/M044残留报告/登记未纳入本次核验或增量，不删除其历史证据，也不用其计数覆盖监督基线。

M042 source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限静态交付；mapping/finding=NeedsEvidence。关闭准入、错误观察、事件在途及异步资源完成对应待证；非Equivalent/Passed/Confirmed/NotImplemented，Confirmed新增0、NotImplemented新增0。验收gate及支持/B07/M01/全局父门未勾，完整分母/支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块二阶段全局完成且另获授权。本次无子委派、终端脚本、运行、源码修改或修复。下一仅待另派M043，不自动授权审查。以下全部为历史/残留，不覆盖本节。

## B07 历史进度：M001–M041局部Reviewed，下一M042仅签名清单

主交付已真实落盘并全文回读：[M037–M040四独立段短报告](M01-B07-M037-M040.md)及[复杂InitializeOcx M041独页](M01-B07-M041.md)。五项原真实签名、完整原体、头声明及必要candidate精确签名/源行已核对；候选前序证据明确来源于监督者转交前序审查核读记录，非用户确认、非本轮委派。本轮只定向复核线程/identity登记、reader准备及最终引用/关闭局部，不冒称COM/MF、音频、renderer或全状态机闭包。

本批仅Reviewed+5：**M01 438→443/known515、已知未审72；B07 36→41/known113、未审72**。known不增，支持不重计。inventory/checklist [004](../../inventory/m01-av/methods-b07-004.md)及[005](../../inventory/m01-av/methods-b07-005.md)已同步真实报告/候选证据，报告全文读后才勾M037–M041五个局部Reviewed框；页进度2/2、4/10。[I017](../../issues/m01-av/M01-AV-I017.md)关联M001–M041并列五项证据及未勾验收门。四个方法共页但各有独立source/candidate/合同/gate；M041独页保留pending、错误归一、两种client site、安全/settings、事件回退/Advise及转存发布/cleanup事实。

mapping/finding=NeedsEvidence；非Equivalent/Passed/Confirmed/NotImplemented，Confirmed新增0、NotImplemented新增0。验收gate、支持及B07/M01/全局父门全部未勾；完整分母和宏/继承/ABI/配置/生成/隐式成员、CandidateOnly双向闭包Unknown/NeedsEvidence，MethodInventoryIncomplete / SupportClosureUnknown。x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段完成且另获授权。

唯一下一M01-F080-M042 `HRESULT CWmpStateEngine::DiscardOcx(void)`，cpp签名1659–1663（既有定义登记1659–1677）、h:273–276，仅签名仅读清单；NotReviewed/NotReviewed、candidate精确映射Unknown，不读行为、不勾、不增known。本批共8份文档（两报告、两inventory、两checklist、I017及本索引），逐文件写后分段全文回读；无子委派、终端脚本、运行、构建测试、源码修改或修复。以下均历史快照，不覆盖本节。

## B07 历史进度：M001–M036局部Reviewed，下一M037未审

已实际创建并全文回读[M032–M036五独立段报告](M01-B07-M032-M036.md)：NewPresenter、GetSurfaceRenderer、NeedUIFrameUpdate、Shutdown、HrFindInterface各自记录原完整签名/原体及头声明、candidate精确签名/范围、参数/所有权/错误/状态局部事实和NeedsEvidence。候选前序核读来源明确为监督者转交前序审查子智能体核读记录（非用户证据确认）；本轮只做必要定向源行复核，不伪称renderer、SourceReader、COM基类、通知或异步清理全链核读。

本批仅Reviewed+5：**M01 Reviewed438/known515、已知未审77；B07 Reviewed36/known113、未审77**，基线433、B07 31；known不增，支持方法不重复计数。inventory/checklist [002](../../inventory/m01-av/methods-b07-002.md)、[003](../../inventory/m01-av/methods-b07-003.md)、[004](../../inventory/m01-av/methods-b07-004.md)已同步候选精确签名/范围及报告链接；对应checklist 002–004在报告全文回读后实际勾选M032–M036五个局部Reviewed框。页进度分别20/20、3/3、1/2；五个验收gate均未勾。[I017](../../issues/m01-av/M01-AV-I017.md)已同步关联M001–M036及五项证据/待证门。各文件写后立即回读；本索引写后立即回读当前节。

mapping/finding=NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented；Confirmed新增0、NotImplemented新增0，不修复。所有验收gate、支持及B07/M01/全局父门保持未勾；完整分母、宏/配置/继承/生成/ABI/隐式成员及CandidateOnly双向支持闭包Unknown/NeedsEvidence，MethodInventoryIncomplete / SupportClosureUnknown；x86/x64/托管NotRun。唯一下一取自真实checklist 004：M01-F080-M037 `__override void CWmpStateEngine::Run(void)`，cpp:1278–1290、h:228–232，NotReviewed/NotReviewed、不勾，不在本批扩审。全部13模块第二阶段完成且另获修复授权前Stage3GlobalLocked。无子委派、终端脚本、运行、构建测试或源码修改。主交付为本报告与inventory/checklist 002–004、I017、本索引共9份文档；下方均为历史快照，不覆盖本节当前计数及续接。

## B07 历史进度：M001–M031局部Reviewed，下一M032未审

已实际创建并全文回读[M027–M031五独立短段报告](M01-B07-M027-M031.md)，每段分别记录source、candidate、局部合同及差异NeedsEvidence。五个真实原定义签名、完整原体与头声明已确认；候选状态/事件/线程/时钟/scrub/发布既有核读明确来源于前序交接，本轮仅必要源行复核，不冒称读完ObserveOpenAsync、Pump、Run或底层时钟/发布全链，不扩大源码调查。

本批仅Reviewed+5：**M01 Reviewed433/known515、已知未审82；B07 Reviewed31/known113、未审82**，由428、B07 26推进，known不增、不重复计数。001页保持Reviewed12/known12；[inventory 002](../../inventory/m01-av/methods-b07-002.md)已补五项候选精确签名/范围及报告链接，当前Reviewed19/known20、未审1；[checklist 002](../../checklists/m01-av/methods-b07-002.md)在报告全文回读后已实际勾选五个局部Reviewed框，每项验收gate均未勾。[I017](../../issues/m01-av/M01-AV-I017.md)已同步关联M001–M031及状态、打开、seek、时钟、scrub发布待证项。报告、inventory、checklist、I017均写后立即全文分段回读；本索引写后立即回读当前节。本批主交付仅这五份文档。

mapping/finding=NeedsEvidence，非Equivalent/Passed/NotImplemented；Confirmed新增0、NotImplemented新增0，局部未证不作缺实现结论，不修复。所有验收gate、支持及B07/M01/全局父门均未勾。完整分母和宏/配置/继承/生成/ABI/隐式成员及CandidateOnly双向支持闭包Unknown/NeedsEvidence，MethodInventoryIncomplete / SupportClosureUnknown；x86/x64/托管NotRun。唯一下一取自真实checklist 002：M01-F080-M032 `HRESULT CWmpStateEngine::NewPresenter(__deref_out EvrPresenterObj **ppNewPresenter)`，cpp:1128–1150、h:86–89；未审、不勾，本轮不扩审。Stage3GlobalLocked至全部13模块第二阶段完成且另获修复授权。无委派、终端脚本、运行、构建测试、源码/expected修改或修复。以下全部为历史快照，不覆盖本节当前计数和续接。

## B07 历史进度：M001–M026 Reviewed，下一M027未审

已实际创建并全文回读[M022–M026五独立段报告](M01-B07-M022-M026.md)，按真实inventory/checklist完整签名核对；只落地本五项及必要定向复核，不扩查候选。完整原体及候选完整/局部读取边界、seek/scrub/preroll/video/transition error证据和未证门均逐段列明，不把ObserveOpenAsync局部登记成完整方法Reviewed。在423、B07 21基线上仅登记这五项：当前**M01 Reviewed428/known515、已知未审87；B07 Reviewed26/known113、未审87**。known不增、不重复计数；Confirmed新增0、NotImplemented新增0。

[inventory 001](../../inventory/m01-av/methods-b07-001.md)与[checklist 001](../../checklists/m01-av/methods-b07-001.md)保持Reviewed12/known12；[inventory 002](../../inventory/m01-av/methods-b07-002.md)已补五行候选精确签名/范围及报告链接，当前Reviewed14/known20、未审6。[checklist 002](../../checklists/m01-av/methods-b07-002.md)在报告全文回读后已实际勾选五个Reviewed框，五个验收gate均未勾；inventory/checklist均写后立即逐段全文回读。[I017](../../issues/m01-av/M01-AV-I017.md)已同步关联M001–M026、五项待证证据及最终计数，写后立即全文回读。本批唯一交付为报告、inventory、checklist、I017及本索引五份文档；本索引写后立即回读当前节。

mapping/finding=NeedsEvidence，非Equivalent/Passed/NotImplemented；未知及架构差异不判缺实现，不修复。全部验收gate、支持及B07/M01/全局父框未勾。完整分母及宏/配置/继承/生成/ABI/隐式成员、CandidateOnly双向支持闭包Unknown/NeedsEvidence，MethodInventoryIncomplete / SupportClosureUnknown；x86/x64/托管NotRun。唯一下一取自真实checklist 002：M01-F080-M027 `void CWmpStateEngine::PlayerReachedActionState(__in WMPPlayState state)`，cpp:916–990、h:99–102；未审、不勾，本轮不扩审。Stage3GlobalLocked至全部13模块第二阶段完成且另获修复授权；无委派、终端、脚本、运行、构建测试、源码/expected修改或修复。以下均历史快照，不覆盖本节当前计数及入口。

## B07 历史进度：Create首方法Reviewed登记收尾，下一M002未审

既有[报告 M01-B07-M001](M01-B07-M001.md)及[I017](../../issues/m01-av/M01-AV-I017.md)已全文确认；仅M01-F080-M001按报告登记source/candidate=Reviewed/Reviewed。[inventory 001](../../inventory/m01-av/methods-b07-001.md)已写入Reviewed行，[checklist 001](../../checklists/m01-av/methods-b07-001.md)已勾Reviewed，另一验收gate保持空框；两文件均写后立即全文回读。M01 known515 / Reviewed403 / 已知未审112；B07 known113 / Reviewed1 / NotReviewed112。本次Reviewed增量1，不重复计数；Confirmed新增0、NotImplemented新增0；x86/x64/托管NotRun。

mapping/finding=NeedsEvidence，非Equivalent、非Passed；I017初始化成功边界、借用/异步所有权及策略验收均待证。001–010的known113不变；完整B07/M01/全局分母、宏底层、配置/继承/模板/ABI/WPP/生成/隐式成员及CandidateOnly双向支持闭包仍Unknown/NeedsEvidence，MethodInventoryIncomplete / SupportClosureUnknown。B07/M01及全局父框均不勾。F082四inline归B08；四项仅声明待证不计known、不判无实现。queue/types及以下旧记录仅保留前序目录展开快照，不覆盖本节当前计数或入口。

唯一下一M01-F080-M002 `void CWmpStateEngine::SetHasAudio(__in bool hasAudio)`，cpp:82–97、h:76–79；签名取自真实inventory/checklist行，本次未读方法体、未审、不勾。仅文档登记，无新源码读取、扩审、委派、终端脚本、运行、构建测试、源码/expected修改或artifacts整理。Stage3GlobalLocked：全部13模块第二阶段完成且另获修复授权前禁止修复。以下均为历史快照。

## B07 历史进度：第四续片交付10定义（008页）

从E005-04/M072 `HRESULT CWmpStateEngine::UpdateCanPause(void)` cpp:3431续接，实际创建并逐文件写后立即全文回读[inventory 008](../../inventory/m01-av/methods-b07-008.md)（27行）及[checklist 008](../../checklists/m01-av/methods-b07-008.md)（23行）。按cpp实际顺序登记10个连续完整定义M072–M081，止于FinishSeekToArc body末4117；完整签名、精确body边界与头声明逐项去重，F082完整1–98四inline归B08不重复。此处为seek结束、seek-and-scrub前自然边界，不穷尽整个状态机。随后同步并全文分段回读[queue](../../plans/m01-av/b07-expansion-queue.md)及[types](../../inventory/m01-av/types-b07.md)，再同步本索引当前段。M01 known473+10=483 / Reviewed402不变；B07 known81 / Reviewed0 / NotReviewed81；本页NotReviewed10。完整B07/M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。

唯一下一E005-05/M01-F080-M082：`HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)`；cpp签名4129–4133、body4134–4148，h:364–367；仅续接定位，尚未登记，不计known。4118–4128为间隔/引导注释。下一页按实际顺序最多20完整定义，优先自然子区。所有新增方法与父框保持未勾，本轮无行为审查。候选仅沿用queue-b三个粗文件入口，未广查，精确方法映射及CandidateOnly闭包NeedsEvidence；未展开宏/配置/继承/ABI/WPP/生成/实例、嵌套及仅声明闭包Unknown，不凭无显式#if宣称配置闭包。Confirmed新增0、NotImplemented新增0；x86/x64/托管NotRun。全部13模块第二阶段全局完成且另获授权前Stage3GlobalLocked。无修复、子委派、终端/脚本/运行、构建测试发布、生产/测试源码修改或artifacts整理。以下均为历史快照。

## B07 历史进度：private第三片交付13定义（007页）

从E005-03/M059 BeginPauseToStopArc cpp:2830续接，先实际写入并逐文件全文回读[inventory 007](../../inventory/m01-av/methods-b07-007.md)（30行）及[checklist 007](../../checklists/m01-av/methods-b07-007.md)（29行）。按cpp顺序登记13连续完整定义M059–M071，止于Arc_ActionStateComplete cpp:3418；逐项核实完整签名/定义边界/h声明，F082完整1–98四inline归B08去重。随后同步并全文分段回读queue/types，再同步本索引。M01 known460+13=473 / Reviewed402不变；B07 known71 / Reviewed0 / NotReviewed71。完整B07/M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。

唯一下一E005-04/M01-F080-M072：`HRESULT CWmpStateEngine::UpdateCanPause(void)`，cpp签名3431–3435、体起3436，h:498–501；完整结束行待下一页核实，不计known。3419–3430为间隔/引导注释；下一页按实际顺序10–20完整定义、最多20，完整子区优先。所有新增方法/父框未勾；候选仅queue-b三文件粗入口，精确映射及CandidateOnly闭包NeedsEvidence，未审候选，不把缺证判NotImplemented。配置未知单列：本段未见显式#if变体，宏/继承/ABI/WPP/配置/生成/实例及其他支持闭包仍Unknown。Confirmed新增0、NotImplemented新增0；x86/x64/托管NotRun。全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked。无行为审查、修复、委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。以下均为历史快照。

## B07 历史进度：private第二片交付11定义（006页）

从E005-02/M048 BeginActionStateArc cpp:2138续接，已实际写入并逐文件全文回读[inventory 006](../../inventory/m01-av/methods-b07-006.md)（28行）及[checklist 006](../../checklists/m01-av/methods-b07-006.md)（26行）。登记11连续完整定义M048–M058，止于StopToPlayArc_Done cpp:2819；逐项完整定义边界/h声明核对，F082四inline归B08去重。随后同步queue/types及本索引。M01 known449+11=460 / Reviewed402不变；B07 known58 / Reviewed0 / NotReviewed58。完整B07/M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。

唯一下一E005-03/M01-F080-M059：`HRESULT CWmpStateEngine::BeginPauseToStopArc(void)`，cpp签名2830–2834、体起2835，h:392–395；完整结束行待下一页核实，不计known。下一页按实际顺序10–20完整定义、最多20，完整子区优先。所有新增方法/父框未勾；候选仅粗入口、精确映射及CandidateOnly闭包NeedsEvidence，未审候选。Confirmed新增0、NotImplemented新增0；支持闭包Unknown，x86/x64/托管NotRun。全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked。无行为审查、修复、委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。以下均为历史快照。

## B07 历史进度：第四片private首区交付10定义（005页）

从真实队列E005-01/M038、cpp:1293 private标记及构造签名1295–1300续接；先实际写入并逐文件全文回读[inventory 005](../../inventory/m01-av/methods-b07-005.md)（28行）、[checklist 005](../../checklists/m01-av/methods-b07-005.md)（27行）。按实际完整定义顺序登记M038–M047：构造、析构、Init、InitializeOcx、DiscardOcx、RemoveOcx、CheckPlayerVersion、HandleStateChange、DoPreemptiveTransitions、BeginNewTransition；止于cpp:2125，不跨action-state arc凑数。保留完整签名、SAL、virtual声明差异、完整定义行及头声明交叉引用；头声明与定义及F082/B08 inline去重。known439+10=449，Reviewed402不增；B07累计known47 / Reviewed0 / NotReviewed47。完整B07、M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。

随后[expansion queue](../../plans/m01-av/b07-expansion-queue.md)及[types](../../inventory/m01-av/types-b07.md)已局部同步并全文分段回读。唯一下一E005-02/M01-F080-M048：`HRESULT CWmpStateEngine::BeginActionStateArc(void)`；cpp签名2138–2142、体起2143；h:339–342。完整结束行待下一页核实，不计known；下一页按实际顺序10–20完整定义，单页最多20。当前仅目录枚举，无行为审查，所有新增方法框及父框未勾。候选仅queue-b三文件粗入口、精确映射NeedsEvidence，未审候选；Confirmed新增0、NotImplemented新增0。构造DBG初始化列表不拆方法；复制/赋值仅声明，宏、配置/生成/ABI/实例、嵌套节点/栈、尾部回返及CandidateOnly闭包仍PendingExpansion / Unknown，不宣称全配置闭包。x86/x64/托管NotRun；全部13模块第二阶段全局完成且另获授权前Stage3GlobalLocked，不修复。无委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。以下均为历史快照。

## F085/B06当前进度：九定义登记收尾

[末四方法四独立段报告](M01-B06-M006-M009.md)已全文回读，inventory首页已回读确认为Reviewed402 / known402、九定义9/9、该清单NotReviewed0；沿用既有M001–M005登记，只将末四项398→402，不新增known。F085/B06为九定义唯一owner，B05仅转引，同methodId/报告/状态不重复计数。I016同步末四项的等待、QI hook、同步与异步工厂证据，mapping/finding仍NeedsEvidence，非等价或不等价判定，Confirmed0、NotImplemented0。

完整模块分母及支持/基类/宏/配置/ABI/实例全集/CandidateOnly双向闭包/父完成Unknown，父框不勾。x86/x64/托管NotRun。唯一串行，无委派、终端脚本运行、源码修改或artifacts整理；全部13模块二阶段完成且另获授权前Stage3GlobalLocked。下一真实queue-b组B07，须先全量展开，不把九定义完成等同B05/B06父完成。以下为历史快照。

## F085/B06历史进度：M003–M005三方法交付完成

[三独立段完整报告](M01-B06-M003-M005.md)已实际写入并全文回读；随后真实三方法框、inventory及[I016](../../issues/m01-av/M01-AV-I016.md)逐文件写后即时回读。**Reviewed398 / known402，显式清单5/9**，M006–M009四项NotReviewed；known402不是完整模块分母。唯一owner F085/B06，B05仅引用，未重复新增known或Reviewed。

M003成员调用/结果存储/完成通知，M004 shutdown结果/两槽释放/通知，M005规范IUnknown比较及取消筛选，各有原完整体、声明和必要候选入口证据。SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence；不扩审整个engine，不判等价或不等价，Confirmed0、NotImplemented0，不修复。支持/宏/配置/ABI/实例/CandidateOnly及父完成Unknown均不勾，x86/x64/托管NotRun。唯一串行，无子委派、终端脚本运行、构建测试或源码修改；全部13模块二阶段完成且另获授权前Stage3GlobalLocked。下一仅M006 CallMethod，本次未新增该方法审查。以下均为历史快照。

## B05声明闭包 / B06定义：M002交付完成

[M002析构报告](M01-B05-M002.md)已写入全文回读，随后真实框与inventory同步回读；Reviewed395 / known402，2/9，余7项NotReviewed。释放两目标槽、句柄与候选异步最终释放精确映射NeedsEvidence，见I016；不修复、不判等价。F085/B06唯一owner与去重规则不变，父支持Unknown不勾，NotRun，Stage3GlobalLocked。下一M003 Run，inl86–110。以下历史快照。

## B05声明闭包 / B06定义：M001登记完成

[M001报告](M01-B05-M001.md)全文及[I016](../../issues/m01-av/M01-AV-I016.md)已回读，真实框与inventory已登记并回读：Reviewed394 / known402，9项中1项Reviewed、8项NotReviewed；完整模块分母Unknown。物理F083/F084仍归B05，F085仍归B06，不修改文件owner；B05仅引用F085九定义，后续B06复用同methodId/报告/状态，不重复新增known或Reviewed。下一M01-F085-M002析构inl60–74。RelatedCandidate，mapping/finding=NeedsEvidence，Confirmed0、NotImplemented0；支持及父项Unknown不勾，NotRun，Stage3GlobalLocked直至全部13模块二阶段完成且另获授权。以下均为历史快照。

## B04 当前唯一进度：M014–M016末三方法交付完成

[M014–M016三方法独立段完整报告](M01-B04-M014-M016.md)已实际写入并全文回读，随后真实三签名框、inventory两页和[I015补证](../../issues/m01-av/M01-AV-I015.md)均已逐文件写后立即回读。**Reviewed393 / known393，B04 16/16已知显式方法**，本组显式方法NotReviewed为0；仅新增三个方法，支持不重计，known393不是完整M01分母，也不代表B04父组完成。

M014 Init完整原体及工厂失败释放/条件句柄清理，M015构造完整初值与引用调用，M016析构完整释放顺序，分别对照候选IndependentMediaIdentity初始化/注册失败、RegistryGate与_gate、引用归零摘离和异步最终释放的必要直接证据。三项SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence；Optional/锁/COM工具、部分初始化回收、事件与Task完成边界及跨层所有权仍待证，不由局部差异判不等价，不修复。非Equivalent/Passed，Confirmed0、NotImplemented0。

父支持/宏/配置/ABI/实例/CandidateOnly双向闭包/验收Unknown全部不勾；x86/x64/托管NotRun。唯一串行，无委派、终端脚本运行、构建测试、源码/expected修改或artifacts整理。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked。下一queue组仅读名字返回，不展开。以下均为历史快照。

## B04 历史进度：M013报告落地及登记完成

[M013独立报告](M01-B04-M013.md)已创建并全文回读；真实M013方法框已勾、inventory两页写后回读：**Reviewed390 / known393，B04 13/16**，M014–M016共3项NotReviewed。仅新增M013一方法，支持不重计。源Run快照/顺序调用/票号事件/错误尾部与候选直接命令、暂停控制代次、关闭及异步完成仅RelatedCandidate，mapping/finding=NeedsEvidence，关联[I015](../../issues/m01-av/M01-AV-I015.md)。非Equivalent/Passed，Confirmed0、NotImplemented0，不要求等价证明，不扩审整个engine。父支持/宏/ABI/配置/实例/CandidateOnly/双向闭包/验收Unknown，父框不勾；x86/x64/托管NotRun，Stage3GlobalLocked。无委派、终端脚本运行或源码修改；全部13模块第二阶段完成且另获授权前禁止修复。下一M014仅仅读真实签名`HRESULT UpdateState::Init(void)`，不读原体。以下历史快照。

## B04 历史进度：M012既有报告登记收尾

[M012独立报告](M01-B04-M012.md)已全文读完并核对真实签名框，inventory两页已登记：**Reviewed389 / known393，B04 12/16**；M013–M016共4项NotReviewed。SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence，见[I015](../../issues/m01-av/M01-AV-I015.md)。源派生QI hook与候选公开identity职责不同仅为局部事实，不判缺陷或不等价。Confirmed0、NotImplemented0，父Unknown不勾，NotRun，Stage3GlobalLocked。下一仅M013独立审查；以下历史快照。

## B04 历史进度：M011既有报告登记收尾

[M011独立报告](M01-B04-M011.md)全文与真实已勾框已回读，inventory两页补齐：**Reviewed388 / known393，B04 11/16**；M012–M016共5项NotReviewed。SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence，证据关联[I015](../../issues/m01-av/M01-AV-I015.md)。票号/事件限时等待、超时缓存与候选即时查询的发布及错误合同待证，不判不等价或缺实现。Confirmed0、NotImplemented0，支持不重计；父Unknown不勾，x86/x64/托管NotRun，Stage3GlobalLocked。下一仅M012，M013只保留清单签名。以下为历史快照。

## B04 历史进度：M006–M010既有报告登记

[M006–M009四独立段报告](M01-B04-M006-M009.md)及[M010独立报告](M01-B04-M010.md)已全文实读，并与[真实签名框](../../checklists/m01-av/methods-b04.md)、[inventory首页](../../inventory/m01-av/methods-b04.md)及[第二页](../../inventory/m01-av/methods-b04-002.md)核对一致；仅新增五框与五行Reviewed登记，逐文件写后立即回读全部改段。累计 **Reviewed387 / known393，B04 10/16**，M011–M016共6项NotReviewed；known393不是完整M01分母。既有M001–M005登记保持，支持不重计。待证证据同步至[I015](../../issues/m01-av/M01-AV-I015.md)。

五项SourceLocated / Reviewed / RelatedCandidate / mapping及finding NeedsEvidence；非Equivalent/Passed，Confirmed0、NotImplemented0。目标量化/单位、校验与提交责任、瞬态刷新批次、Close前后意图边界、代次与失败可见值精确映射仍待证；本次仅文档状态同步，不读取或修改源码、不新审方法，不扩审Run或候选全状态机，不判缺陷或不等价。下一M011保持NotReviewed，完整签名为`HRESULT UpdateState::UpdateTransientsSync(__in DWORD timeOutInMilliseconds, __out bool *pDidTimeOut)`，不展开。父支持/宏/ABI/实例/配置/CandidateOnly/双向闭包/验收Unknown，父不勾；x86/x64/托管NotRun，唯一串行，无委派/终端/脚本/运行/构建/测试/源码或expected修改及artifacts整理。全部13模块阶段二结束且另获授权前Stage3GlobalLocked。以下为历史快照。

## B03 历史进度：M027–M028末两方法交付完成

[M027–M028报告](M01-B03-M027-M028.md)两独立段已实际创建并全文回读，包含真实完整签名、原行为、candidate及局部差异NeedsEvidence；真实为一getter一setter。报告回读后，[真实两框](../../checklists/m01-av/methods-b03.md)、[inventory两行](../../inventory/m01-av/methods-b03-002.md)、[inventory首页](../../inventory/m01-av/methods-b03.md)及[I013关联](../../issues/m01-av/M01-AV-I013.md)均已逐文件写后回读。累计 **Reviewed377 / known377，B03 28/28**，本组余0项NotReviewed；known377不是完整M01分母。本次共六个文档（inventory分两页），仅落盘已核结论及必要精确原体/声明复核，不新增源码调查，支持不重计。

两项SourceLocated / Reviewed / RelatedCandidate / mapping及finding NeedsEvidence。源Optional缓冲覆盖选择/写入与候选Progress/LocalStatus状态0/1查询的调用责任、超时消费、发布撤销及失败可见值仍待证；非Equivalent/Passed，Confirmed0、NotImplemented0，不修复。父支持/实例/配置/CandidateOnly/候选双向闭包/验收Unknown，父框不勾；NotRun，无子委派、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。下一仅计划名：B04，不展开。以下均为历史快照。

## B03 历史进度：M022–M026既有report登记闭环

[M022–M026报告](M01-B03-M022-M026.md)五独立段已全文实读，与[真实五框](../../checklists/m01-av/methods-b03.md)、[inventory五行](../../inventory/m01-av/methods-b03-002.md)核对一致；五框、五行、inventory首页及[I013](../../issues/m01-av/M01-AV-I013.md)已逐文件写后回读。累计 **Reviewed375 / known377，B03 26/28**，M027–M028仍NotReviewed，known377不是完整M01分母。本段只登记既有证据，支持不重计。

五项SourceLocated / Reviewed / RelatedCandidate / mapping及finding NeedsEvidence。源位置/下载超时Optional缓存与候选seek意图、动态位置和状态0/1的精确责任、超时消费、单位及失败可见值仍待证；非Equivalent/Passed，Confirmed0、NotImplemented0，不修复。下一真实M027 `double SharedState::GetTimedOutBufferingProgress(void)`（cpp318–334 / h145–148）。父支持/实例/配置/CandidateOnly/候选双向闭包/验收Unknown，父框不勾；NotRun，全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。

## B03 历史进度：M017–M021既有review状态同步完成

[M017](M01-B03-M017.md)、[M018](M01-B03-M018.md)、[M019](M01-B03-M019.md)、[M020](M01-B03-M020.md)、[M021](M01-B03-M021.md)五份既有独立报告本次均已完整回读，与[真实五框](../../checklists/m01-av/methods-b03.md)及五方法签名核对一致；[inventory首页](../../inventory/m01-av/methods-b03.md)、[第二页五行/摘要](../../inventory/m01-av/methods-b03-002.md)及[I013证据链接/摘要](../../issues/m01-av/M01-AV-I013.md)均已实际同步并逐文件写后回读。本次仅同步既有review状态，不重复源码调查或增加支持计数。

当前 **Reviewed370 / known377，B03 21/28，余7项NotReviewed**；known377不是完整M01分母。五项均SourceLocated / Reviewed / RelatedCandidate / mapping及finding NeedsEvidence。源独立double缓存及超时位失效与候选状态生成0/1、源有符号64位位置缓存与候选音频优先/seek覆盖/Ended时长及owner位置读取均仅沿用既有报告的局部事实；生产者、调用责任、超时消费、单位/边界、身份生存期、发布/完成及关闭失败可见值仍NeedsEvidence。非Equivalent/Passed，Confirmed0、NotImplemented0，不修复，不增加结论。

下一唯一M022 `void SharedState::SetPosition(__in LONGLONG position)`（cpp247–258 / h120–123），仅清单签名，保持NotReviewed，不审方法体。父支持/实例/配置/CandidateOnly/候选闭包/验收Unknown，父框不勾；NotRun。无源码读取、委派、终端、脚本、运行、构建、测试或源码修改；全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。以下均为历史快照，不代表当前进度。

## B03 历史进度：M012–M016前批登记补齐

[M012–M016报告](M01-B03-M012-M016.md)五独立段已全文回读；既有真实五框已核对，两页inventory、I013已补齐并逐文件写后回读。本次登记不重复源调查，不增加支持计数。

当前 **Reviewed365 / known377，B03 16/28，余12项NotReviewed**；known377不是完整M01分母。视频/音频任意bool缓存赋值、长度有符号缓存读写与候选身份/代际发布、状态/HRESULT查询、可空元数据及checked音频转换仅RelatedCandidate；生产者、单位、发布/完成同步和失败/关闭可见值NeedsEvidence。SourceLocated / Reviewed / mapping及finding NeedsEvidence，非Equivalent/Passed，Confirmed0、NotImplemented0，不修复。

下一真实签名：**M01-F058-M017 `double SharedState::GetDownloadProgress(void)`**，SharedState.cpp:188–197 / SharedState.h:95–98，保持NotReviewed。父支持/实例/配置/CandidateOnly/验收Unknown，父框不勾；执行NotRun。无委派、并行、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。以下为历史快照。

## B03 历史进度：M007–M011五方法交付完成

[M007–M011批页](M01-B03-M007-M011.md)五独立段包含完整签名、完整原体、source/candidate、直接状态/锁/初值/错误必要证据及差异未知；已落盘全文回读，随后[真实五框](../../checklists/m01-av/methods-b03.md)、[inventory](../../inventory/m01-av/methods-b03.md)与[I013补证](../../issues/m01-av/M01-AV-I013.md)逐文件写后立即回读。唯一串行，支持不重计。

当前 **Reviewed360 / known377，B03 11/28，余17项NotReviewed**；known377不是完整M01分母。原五方法是同实例锁内bool缓存读/写；候选Buffering输出清0后返回本地状态HRESULT，CanPause按视频状态/特征位判断，Video按状态选择缓存或尺寸计算。仅局部结构事实；五项SourceLocated / RelatedCandidate / mapping NeedsEvidence / Reviewed / finding NeedsEvidence，外层调用责任、缓冲写入、特征元数据发布及关闭/失败可见值仍待证。非Equivalent/Passed，Confirmed0、NotImplemented0，不修复。

下一真实签名：**M01-F058-M012 `void SharedState::SetHasVideo(__in bool hasVideo)`**，SharedState.cpp:133–142 / SharedState.h:70–73，保持NotReviewed。完整M01分母及父支持/实例/配置/CandidateOnly/验收Unknown，父框不勾；执行NotRun。无子委派、并行、终端、脚本、运行、构建、测试、源码/expected修改或artifacts整理。全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。以下历史快照不代表当前进度。

## B03 历史进度：M002–M006既有报告登记收尾完成

[M002–M006报告](M01-B03-M002-M006.md)全文已读完，五独立段与真实[checklist五签名](../../checklists/m01-av/methods-b03.md)、[inventory五签名](../../inventory/m01-av/methods-b03.md)核对一致。报告登记尾段、五方法勾框、inventory Reviewed行及[I013证据关联](../../issues/m01-av/M01-AV-I013.md)均逐文件写后立即回读；本次只登记既有报告，不读取源码、不开展新方法或新增实质审查，支持不重计。

当前 **Reviewed355 / known377，B03 6/28，余22项NotReviewed**；known377不是完整M01分母。M002初始化失败交付、M003/M005缓存读取与候选状态/双尺寸门、M004/M006任意UINT赋值与候选checked显示尺寸写入的局部差异均按既有报告保留：SourceLocated / RelatedCandidate / mapping NeedsEvidence / Reviewed / finding NeedsEvidence。精确责任、失败/关闭可见值和发布/完成同步仍待证；非Equivalent/Passed，Confirmed0、NotImplemented0，不修复。

下一唯一仅取真实清单：**M01-F058-M007 `bool SharedState::GetIsBuffering(void)`**，清单列SharedState.cpp:78–87 / SharedState.h:45–48；保持NotReviewed，不读取方法体。完整M01分母及父支持/实例/配置/CandidateOnly/验收Unknown，父框不勾；x86/x64/托管NotRun。无子委派、并行、终端、脚本、运行、构建、测试、源码/expected修改或artifacts整理。全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。以下历史快照不代表当前进度。

## B03 历史进度：完整清单与首方法交付

先补齐B02唯一index至Reviewed349 / known349、B02 7/7并回读，再依据真实queue-b F058/F059全文展开[types及文件清单](../../inventory/m01-av/types-b03.md)、[方法1/2](../../inventory/m01-av/methods-b03.md)、[方法2/2](../../inventory/m01-av/methods-b03-002.md)、[精确签名框](../../checklists/m01-av/methods-b03.md)，逐文件落盘全文回读后才审首方法。28唯一显式定义、28不重计声明，零本地inline体/方法生成宏/配置分支；传递include与实际配置仍Unknown。

[M001构造独立review](M01-B03-M001.md)已实际写入全文回读，随后仅勾M01-F058-M001并同步inventory、写后回读。当前 **Reviewed350 / known377，B03 1/28，余27 NotReviewed**；known377=此前349+本组28，不是完整M01分母。原标量初值及Optional两配置无效化与候选identity构造/工厂仅RelatedCandidate / NeedsEvidence；跨层共享状态/锁初始化/发布合同未闭合，不确认违约，不建悬空issue。非Equivalent/Passed，Confirmed0、NotImplemented0。

下一唯一：**M01-F058-M002 `HRESULT SharedState::Init(void)`**，SharedState.cpp:25–32 / SharedState.h:20–23，NotReviewed。支持/配置/实例/CandidateOnly/父验收Unknown，父框不勾；执行NotRun。无子委派、终端、脚本、运行、构建、测试、源码/expected修改或artifacts整理。全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked，不修复。以下历史快照。

## B02 历史进度：末批交付完成

M005–M007既有报告、真实签名框、inventory及I014已交付；本次补齐唯一index摘要。当前 **Reviewed349 / known349，B02 7/7**。RelatedCandidate / NeedsEvidence，非Equivalent/Passed，Confirmed0、NotImplemented0；完整M01分母、支持/实例/配置/CandidateOnly/父验收Unknown，父框不勾。下一串行队列B03：F058 SharedState.cpp、F059 SharedState.h；先完整去重清单落盘回读，再首最多3方法逐段review。执行NotRun；全部13模块第二阶段完成且另获授权前Stage3GlobalLocked，不修复。

## B02 历史进度：batch1 三方法闭环完成

[M002–M004](M01-B02-M002-M004.md)三个独立完整签名/source/candidate/差异段已实际写入全文回读，随后真实签名框、两页inventory、I014均同步写后回读。当前 **Reviewed346 / known349，B02 4/7**，余M005–M007 NotReviewed。按值构造/先payload后valid赋值/无效通配短路与候选Nullable缓存、validity保护仅RelatedCandidate / NeedsEvidence；Optional复制不冒充T赋值重载。Confirmed0、NotImplemented0。配置/实例/CandidateOnly/父验收Unknown，不勾父框；known349不是完整M01分母。下一串行批仅M005–M007。执行NotRun；全部13模块第二阶段结束且另获授权前Stage3GlobalLocked，不修复。以下历史快照。

## B02 历史进度：首方法摘要已回读同步

已回读methods-b02及M001独立报告、I014、真实签名框；当前 **Reviewed343 / known349，B02 1/7**，M002–M007六项NotReviewed。七唯一方法、八物理体仅为本地模板清单，不是完整M01分母。下一串行批M002–M004，再M005–M007。RelatedCandidate / NeedsEvidence，Confirmed0、NotImplemented0；配置、实例、CandidateOnly双向闭包及父验收Unknown，父框不勾。执行NotRun；全部13模块第二阶段结束且另获授权前Stage3GlobalLocked，不修复。以下为历史快照。

## B01 当前唯一进度：M008–M012最后五定义交付完成

先同步并立即回读M007前批摘要至Reviewed337 / known342、B01 7/12；随后仅排查真实methods-b01第二页最后五定义。[M008–M012批页](M01-B01-M008-M012.md)含五个独立完整签名/source/candidate/语义差异及未知段，已实际写入并全文回读后才勾真实方法框，inventory两页均同步并回读。当前 **Reviewed342 / known342，B01 12/12**；known342不是完整M01分母，非Equivalent/Passed、Confirmed0、NotImplemented0。

Copy先更新标量再替换URL、失败不回滚；Dump仅日志且原格式含待核宏语法；==包含URL及Optional seek，!=严格取反；字符串比较保留NULL/空串及NUL边界。候选identity提交/异步清理、路径Ordinal早退及帧诊断仅RelatedCandidate / NeedsEvidence，状态层、错误传播、输入域与诊断覆盖未闭合，不确认缺实现或违约，不修复。

下一真实queue仅只读组名：**B02 — F047 playerstate.inl**（queue-b.md:11）；未展开、未作为下一批审查、不勾不计。本批读取其Optional比较只作M010必要上下文，不计B02方法。完整M01分母与父支持/配置/双向映射/验收Unknown，父项不勾；x86/x64/托管NotRun。无子委派、终端、脚本、运行、构建、测试、源码/expected修改或artifacts整理。全部13模块第二阶段全审且另获授权前Stage3GlobalLocked（GlobalStage3Locked），禁止修复。以下为历史快照。

## B01 历史进度：M005既有报告核证登记完成

[M005](M01-B01-M005.md)全文回读，核证完整原构造、Clear与Optional初始化分支及候选构造/Create/BeginOpen上下文后，真实框和inventory已写入回读。当前 **Reviewed335 / known342，B01 5/12**，余7项NotReviewed。源音量100与候选0.5不据不同层字段直接确认违约；RelatedCandidate / NeedsEvidence，非Equivalent/Passed、Confirmed0、NotImplemented0。

下一唯一M01-F045-M006 `PlayerState::~PlayerState(void)`；本批仅新增M006/M007。完整M01分母与父支持/配置/映射/验收Unknown，父项不勾；执行NotRun。全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），禁止修复。以下为历史快照。

## B01 历史进度：M003/M004既交付登记完成

[M003](M01-B01-M003.md)、[M004](M01-B01-M004.md)已全文回读，真实框与inventory已核对并回读。当前 **Reviewed334 / known342，B01 4/12**，余8项NotReviewed。仅恢复已有交付登记，RelatedCandidate / NeedsEvidence，非Equivalent/Passed、Confirmed0、NotImplemented0。

下一唯一M01-F045-M005 `PlayerState::PlayerState(void)`：既有report已全文读取，待核证及登记；本批新增方法仅M006/M007。完整M01分母及父支持/配置/映射/验收Unknown，父项不勾；执行NotRun。全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），禁止修复。以下为历史快照。

## B01 历史进度：M001恢复登记、M002独立交付完成

先核回读[M001报告](M01-B01-M001.md)及既勾方法框，恢复inventory/index至Reviewed331 / known342、B01 1/12，再仅新增[M002析构报告](M01-B01-M002.md)，实际写入并全文回读后勾[真实方法框](../../checklists/m01-av/methods-b01.md)、同步[inventory](../../inventory/m01-av/methods-b01.md)，逐文件写后立即回读。当前累计 **Reviewed332 / known342，B01 2/12**；余10项NotReviewed，两物理文件12定义已展开，旧A10“B01未展开”仅为历史快照。

M002无条件delete[]字符串并置NULL，不依赖valid，不含锁；已核CopyHeapString数组分配及OpenHelper调用上下文，未据此关闭全部所有权/销毁同步合同。候选托管_path及identity退役仅RelatedCandidate / NeedsEvidence；Reviewed非Equivalent/Passed，Confirmed0、NotImplemented0；精确未决与后续取证保留在独立报告，无悬空问题链接、不修复。

下一唯一：M01-F045-M003 `bool OptionalString::DoesMatch(PCWSTR value) const`，playerstate.cpp:77–85 / playerstate.h:85–88；保持NotReviewed，本批不开展。完整M01分母、父支持/配置/映射与验收Unknown，父项不勾；x86/x64/托管NotRun。无委派、终端、脚本、运行、构建、测试、发布、生产/测试源码或expected修改、artifacts整理。全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），禁止修复。以下为历史快照。

## A10 最新唯一进度：最后六宏两批3+3交付完成

[M033–M035](M01-A10-M033-M035.md)与[M036–M038](M01-A10-M036-M038.md)六个独立短review段均已实际落盘并全文回读；逐批之后才勾F079-M004–M009真实签名框、同步inventory并回读，batch2已同步index/I013并回读后才进入batch3。累计 **Reviewed330 / known330，A10已知38/38**；支持不重计，绝非全M01方法完整或A10父验收完成。

原普通/数组new转WPFAllocClear，普通/数组delete转WPFFree；placement new执行memset(pv,0,cb)，placement delete忽略第二参数并按ProcessHeap释放第一个pv，不是no-op。候选仅单托管identity加原生vtable指针分配、注册失败释放及异步退役关联；数组/placement调用可达性、外部存储来源、构造失败、OOM、ABI、heap/meter及所有权未闭合。RelatedCandidate / NeedsEvidence，Confirmed0、NotImplemented0，不判等价、不修复。

完整M01分母、父配置/支持候选闭包及父验收Unknown，父项保持未勾；x86/x64/托管NotRun。无子委派、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段完成且另获授权前GlobalStage3Locked（Stage3GlobalLocked）。下一真实queue仅已读组名：**B01 — F045 playerstate.cpp；F046 playerstate.h**（queue-b.md:10），未展开、未审查、不勾不计。以下为历史快照。

## A10 历史进度：batch 2/3完成

[M033–M035三独立段](M01-A10-M033-M035.md)已实际写入全文回读，F079-M004–M006真实框与inventory同步回读。累计 **Reviewed327 / known330，A10 35/38**，余F079-M007–M009三宏NotReviewed。原CLEAR分配/普通释放与候选单身份分配/延后回收仅RelatedCandidate / NeedsEvidence；数组使用、OOM、heap/meter、ABI及所有权未闭合。Confirmed0、NotImplemented0，不修复，支持不重计。下一唯一A10 batch3 F079-M007–M009。

完整M01分母、父配置/支持候选闭包及父验收Unknown，父项不勾；x86/x64/托管NotRun。无子委派、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段完成且另获授权前GlobalStage3Locked（Stage3GlobalLocked）。以下为历史。

## A10 历史进度：batch 1/3完成

[M030–M032三独立段](M01-A10-M030-M032.md)已写入全文回读，F079-M001–M003真实框与inventory同步回读。累计 **Reviewed324 / known330，A10 32/38**，余6宏NotReviewed。原COM转基类与候选slot0–2、引用/释放/查询完整入口已有限核对；RelatedCandidate / NeedsEvidence，非等价、非Confirmed、非NotImplemented。支持不重计；下一队列仅A10 batch2 F079-M004–M006。

完整M01分母、支持/配置闭包与父验收Unknown，父项不勾；执行NotRun；无委派、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段完成且另获授权前GlobalStage3Locked（Stage3GlobalLocked）。以下为历史快照，不替代本段。

## A10 当前唯一进度：M028登记与M029独立报告收尾完成

主交付已落盘：[M028既有报告](M01-A10-M028.md)全文核读后补齐登记；[M029新独立短报告](M01-A10-M029.md)已写入并全文回读，之后真实两框、inventory已同步并逐文件回读。累计 **Reviewed321 / known330，A10 29/38**，余9项宏NotReviewed；支持不重计，不新增范围外方法。

M029原体两个独立if，else仅绑定第二分支；媒体IID临时写入后失败，基类InternalQueryInterface失败清输出、不AddRef。候选Query媒体IID成功、provider IID不接受及错误门差异仅为source事实，不确认候选违约，不要求复制原缺陷或未定义行为。RelatedCandidate / NeedsEvidence（[I013](../../issues/m01-av/M01-AV-I013.md)），非等价、非Confirmed、非NotImplemented，不修复。

下一仅仅读真实清单签名：M01-F079-M001 `ULONG STDMETHODCALLTYPE CWmpPlayer::AddRef(void)`；保持NotReviewed、不勾、不计数，不读宏体、不开展下一项审查。完整M01分母、支持/配置及父验收Unknown，父项不勾；x86/x64/托管NotRun。无子委派、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked）。以下均为历史快照，不替代当前累计。

## A10 历史：M028既有报告登记完成

[M028报告](M01-A10-M028.md)已全文回读，真实框与inventory已同步并逐文件回读；累计 **Reviewed320 / known330，A10 28/38**，余10项NotReviewed。仅补既有报告登记，支持不重计。RelatedCandidate / NeedsEvidence（[I013](../../issues/m01-av/M01-AV-I013.md)），不确认违约、不判等价或缺实现。下一仅本批M029 HrFindInterface。

支持/配置/完整M01分母与父验收Unknown，不勾；执行NotRun；无委派、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked），禁止修复。以下均为历史快照。

## A10 历史：M027已核证据落盘完成

[M027 Shutdown报告](M01-A10-M027.md)已实际写入并全文回读，随后真实M027框已勾并回读，inventory已登记Reviewed及精确原体WmpPlayer.cpp:860–895并回读。累计 **Reviewed319 / known330，A10 27/38**，余11项NotReviewed。仅落盘前位已核单方法证据，不重新计审支持项。原同步proxy等待状态线程Shutdown方法返回；候选BeginClose(true)设关闭状态并聚合异步退役任务后正常返回0。完成、错误与线程合同仍RelatedCandidate / NeedsEvidence（[I013](../../issues/m01-av/M01-AV-I013.md)），不确认违约，非等价、非Confirmed、非NotImplemented。

本次恰为报告、真实签名框、inventory、本索引、I013五文件交付，每写即读。完整M01分母及支持/配置/父验收Unknown，父项不勾；执行NotRun；无委派、终端、脚本、运行、构建、测试或源码修改。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked），禁止修复。

下一仅仅读真实清单签名：M01-F078-M028 `HRESULT STDMETHODCALLTYPE CWmpPlayer::ProcessExitHandler()`；NotReviewed，不勾、不计数，不读原体、不开展审查。以下均为历史快照，不替代当前累计。

## A10 历史：M026既有报告登记完成

[M026独立shortreport](M01-A10-M026.md)已全文回读，真实M026框已勾并回读，inventory对应行已补Reviewed及报告链接并回读。累计 **Reviewed318 / known330，A10 26/38**，余12项NotReviewed。本次仅补M026既有报告登记，不重复计审；RelatedCandidate / NeedsEvidence（[I013](../../issues/m01-av/M01-AV-I013.md)），非等价、非Confirmed、非NotImplemented。

下一仅M027 `HRESULT STDMETHODCALLTYPE CWmpPlayer::Shutdown()`。支持/配置/完整M01分母与父验收Unknown、不勾；执行NotRun；全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked），禁止修复。以下均为历史快照。

## A10 历史：M021–M025旧状态登记完成

[M021–M025五独立段shortreview](M01-A10-M021-M025.md)已全文回读，真实五框已勾并核读；inventory五行已补Reviewed及报告链接并立即回读。累计 **Reviewed317 / known330，A10 25/38**，余13项NotReviewed。仅五项旧状态登记，不重新审查、不重复计数；RelatedCandidate / NeedsEvidence（[I013](../../issues/m01-av/M01-AV-I013.md)），非等价、非Confirmed、非NotImplemented，不修复。

下一范围仅M01-F078-M026 `HRESULT STDMETHODCALLTYPE CWmpPlayer::NeedUIFrameUpdate()`；当前NotReviewed。支持/配置/完整M01分母及父验收Unknown、不勾；x86/x64/托管NotRun；全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked）。下列全部为历史快照，不替代本段累计。

## A10 当前唯一进度：M017–M020旧批收尾完成

先完成M017–M019三项既有状态登记并逐文件回读至Reviewed311 / known330、A10 19/38，再仅交付[M020 IsBuffering短报告](M01-A10-M020.md)。M020报告已全文回读，真实方法框已勾、inventory已登记Reviewed并写后回读。累计 **Reviewed312 / known330，A10 20/38**，余18项NotReviewed。本轮仅1项新短方法审查加3项旧状态登记，支持不另计。原锁内读取buffering缓存并返回S_OK，候选slot12先清false再返回LocalStatus，输出、状态/错误门及ABI对应仍RelatedCandidate / NeedsEvidence，见[I013](../../issues/m01-av/M01-AV-I013.md)，非等价、非Confirmed/NotImplemented、不修复。

支持/配置/完整M01分母及父验收Unknown、不勾；x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked）。无子委派、终端、脚本、运行、构建、测试或源码修改。本批止于M020，各修改文件均写后回读。

下一签名仅从真实清单读取：M01-F078-M021 `HRESULT STDMETHODCALLTYPE CWmpPlayer::CanPause(__out bool *pCanPause)`；仍NotReviewed、不勾、不计数，不开展下一方法审查。下列均为历史快照，不替代本段当前累计。

## A10 历史：M017–M019旧批登记补齐完成

[M017](M01-A10-M017.md)、[M018](M01-A10-M018.md)、[M019](M01-A10-M019.md)三份既有shortreport已全文回读、真实框已核读；inventory三行已实际补Reviewed并立即回读。仅补三项状态登记，不新增其源码审查，不重复计算既有项。累计 **Reviewed311 / known330，A10 19/38**，余19项NotReviewed。RelatedCandidate / NeedsEvidence，证据关联[I013](../../issues/m01-av/M01-AV-I013.md)。支持/配置/完整M01分母及父验收Unknown、不勾；x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked），不修复。仅余本批M020，下一签名只取清单。

## A10 历史：M016登记补齐完成

[M016 GetPosition独立报告](M01-A10-M016.md)已全文回读，inventory既有Reviewed登记已核读；本次只补索引/I013，不重复计审。累计 **Reviewed308 / known330，A10 16/38**，其余22项NotReviewed。RelatedCandidate / NeedsEvidence；支持、配置、完整M01分母与父验收Unknown，不勾；x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked），不修复。下一范围仅M017–M020。

## A10 历史：M011–M015登记收尾完成

[M011–M015五独立段报告](M01-A10-M011-M015.md)已完整回读，既有五个真实勾框已核读，inventory已补Reviewed并立即回读。当前累计 **Reviewed307 / known330，A10 15/38**，其余23项NotReviewed；既有项与支持候选不重计。证据关联[I013](../../issues/m01-av/M01-AV-I013.md)，RelatedCandidate / NeedsEvidence，非等价、非修复。父支持/配置/映射/验收及完整M01分母Unknown，不勾；x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked）。下一真实项须从续页清单读取。本段为唯一当前累计；下列为历史快照。

## A10 历史：M006–M010既有报告状态收尾完成

本次仅对[M006 Stop](M01-A10-M006.md)、[M007 Close](M01-A10-M007.md)、[M008 SetRate](M01-A10-M008.md)、[M009 GetNaturalHeight](M01-A10-M009.md)、[M010 GetNaturalWidth](M01-A10-M010.md)五份既有报告全文回读并补齐登记，不开展新源码审查。真实M006–M010框已勾、inventory对应行Reviewed；M010定位按既有报告校正为WmpPlayer.cpp:329–346。M001–M005不重计，支持/候选不另计。累计 **Reviewed302 / known330，A10 10/38**；其余28项NotReviewed。

五份报告分别记录Stop目标提交与候选BeginSeek(0,true)、Close清缓存/URL与候选摘owner异步收尾、SetRate零速率暂停与候选状态/数值门、自然宽高缓存getter与候选Height/Width/Dimension的状态/双尺寸门差异；证据关联及未闭包合同同步见[I013](../../issues/m01-av/M01-AV-I013.md)。仅有限静态Reviewed、RelatedCandidate，mapping/finding NeedsEvidence，非等价/通过；Confirmed0、NotImplemented0。

[真实签名框](../../checklists/m01-av/methods-a10.md)、[inventory](../../inventory/m01-av/methods-a10.md)及I013均已逐文件写后立即回读，本索引亦写后立即回读。完整M01分母Unknown；支持/配置/双向映射及验收Unknown，所有支持/父门保持未勾；x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked）。无子委派、终端、脚本、运行、构建、测试或源码读取/修改。

下一真实签名仅从清单读取：M01-F078-M011 `HRESULT STDMETHODCALLTYPE CWmpPlayer::SetVolume(__in double dblVolume)`；本次未审，保持NotReviewed、不计数、不勾。本次止于M010登记收尾。以下全部为历史进度，不替代当前累计。

## A10 历史：M005单方法交付完成

本轮仅新增[M005 Open独立review](M01-A10-M005.md)，报告已实际写入并全文回读，真实M005框已勾、inventory已置Reviewed并逐文件回读。累计 **Reviewed297 / known330，A10 5/38**；其余33项NotReviewed，M001–M004不重复计审。原WmpPlayer.cpp:134–188完整体及AreStringsEqual/CopyHeapString/OpenHelper必要支持已实读；候选IndependentMediaIdentity.cs:147–219、950–956的Resolve、BeginOpen完整体与Open入口已核读。报告覆盖同步接纳、同串、URL/null/空串、六项缓存重置、锁和非原子错误路径；跨层生命周期、缓存可见时点、异步清源/错误及队列责任列NeedsEvidence，见[I013](../../issues/m01-av/M01-AV-I013.md)，不要求本方法证明整个异步播放系统，不宣告等价或修复。

[真实签名框](../../checklists/m01-av/methods-a10.md)与[inventory](../../inventory/m01-av/methods-a10.md)均已写后读回。完整M01分母Unknown；支持/配置/映射及验收Unknown，父门不勾，x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked）。无委派、终端、脚本、运行、构建、测试或源码修改。

下一精确签名：M01-F078-M006 `HRESULT STDMETHODCALLTYPE CWmpPlayer::Stop()`；M006/M007未形成候选审查交付，仍NotReviewed、不计数、不勾。本批止于M005。以下全部为历史进度，不替代当前累计。

## A10 历史：M004单方法交付完成

本轮仅新增[M004 Init(bool)独立review](M01-A10-M004.md)，已实际写入并全文回读，再勾真实M004签名框并登记inventory/I013。累计 **Reviewed296 / known330，A10 4/38**；其余34项NotReviewed，M001–M003不重复计审。原完整初始化及共享锁、engine/update创建和线程启动必要支持边已核读；候选身份/adapter/事件注册责任已实读。原COM转交、apartment状态线程、关闭事件及SignalSelf不能与候选锁/登记形状直接推等价；失败排空、线程及策略双向映射仍NeedsEvidence，见[I013](../../issues/m01-av/M01-AV-I013.md)。

[真实签名框](../../checklists/m01-av/methods-a10.md)与[inventory](../../inventory/m01-av/methods-a10.md)已回读。完整M01分母Unknown；支持/配置/映射及验收Unknown，父门不勾，x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked），不修复。无委派、终端、脚本、运行、构建、测试或源码修改。

下一精确签名：M01-F078-M005 `HRESULT STDMETHODCALLTYPE CWmpPlayer::Open(__in LPCWSTR pwszURL)`。M005/M006原体随相邻读取可见、M007仅部分可见，尚未形成候选审查交付，均NotReviewed，不计数、不勾。本批止于M004。以下全部为历史进度，不替代当前累计。

## A10 历史：M003单方法交付完成

本轮仅新增[M003 Create独立review](M01-A10-M003.md)，已实际写入并全文回读，再勾真实M003签名框并登记inventory；[M001](M01-A10-M001.md)/[M002](M01-A10-M002.md)为既有交付，不重复计审。累计 **Reviewed295 / known330，A10 3/38**；其余35签名NotReviewed。known不替代完整M01分母Unknown。

原Create分配后同步调用Init，成功转交指针，失败清理局部且不预清输出；候选ABI清零输出并翻译异常，SystemMediaSource创建/登记身份、持有事件代理，未交付时Release。参数策略、层级对应、HRESULT/输出约定、初始引用和部分初始化清理仍未闭合；RelatedCandidate，mapping/finding NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented；[I013](../../issues/m01-av/M01-AV-I013.md)验收待证。见[方法inventory](../../inventory/m01-av/methods-a10.md)及[真实签名框](../../checklists/m01-av/methods-a10.md)。支持/配置/双向映射与验收Unknown，全部支持及父项保持未勾，x86/x64/托管NotRun；Stage3GlobalLocked（既有名GlobalStage3Locked），全部13模块第二阶段完成且另获修复授权前禁止修复。无委派、终端、脚本、运行、构建、测试或源码修改。

下一真实方法仅从清单读取：M01-F078-M004 `HRESULT CWmpPlayer::Init(__in bool canOpenAnyMedia)`；保持NotReviewed，本轮未读其方法体、不扩审。以下均为历史。

## A09 历史：F016九宏3+3+3完成

[批1 M001–M003](M01-A09-F016-M001-M003.md)、[批2 M004–M006](M01-A09-F016-M004-M006.md)、[批3 M007–M009](M01-A09-F016-M007-M009.md)各三独立段已落盘并全文回读，再勾九个真实方法框及登记inventory；各批index/I012同步并回读。唯一累计 **Reviewed292 / known292，A09 22/22已知（显式13/13、宏9/9）**。最后三项明确delete[]实际释放、placement new只返回原地址不清零、placement delete实际释放第一参数；非CLEAR、非标准空placement delete。候选身份槽/异步退休不是已证dummy/数组/placement映射，mapping/finding NeedsEvidence，Confirmed0、NotImplemented0。

完整M01分母Unknown / MethodInventoryIncomplete；支持/配置/双向候选闭包未证，父门全不勾，x86/x64/托管NotRun。GlobalStage3Locked直到全部13模块第二阶段完成且另获修复授权。无委派、终端、脚本、运行、源码修改。下一真实queue组仅名称：A10 — F078 WmpPlayer.cpp；F079 WmpPlayer.h（已只读queue名称，不展开）。以下累计均为历史。

## A09 批2历史：F016第2批

[普通分配/标量释放三个独立段](M01-A09-F016-M004-M006.md)全文回读后逐项登记；Reviewed289 / known292，A09 19/22，宏6/9。ALLOC非CLEAR；heap分配不承诺清零，delete真实转堆释放。候选身份槽非已证renderer/数组替代；mapping/finding NeedsEvidence，支持/配置/闭包Unknown，父门不勾，NotRun，GlobalStage3Locked。

## A09 批1历史：F016第1批

[三个COM实例独立段](M01-A09-F016-M001-M003.md)写后全文回读，再勾真实M001–M003并登记inventory。当前Reviewed286 / known292，A09 16/22，宏3/9。原同步原子引用/QI与候选媒体身份锁及异步退休仅RelatedCandidate，mapping/finding NeedsEvidence；支持/配置/闭包Unknown，父门不勾，NotRun。完整M01分母Unknown；GlobalStage3Locked直到全部13模块二阶段完成且另获修复授权。

## A09 历史：M013既有结论落盘及M012旧账回读

[M013 ForceFrameUpdate](M01-A09-M013.md)独立短review已实际写入并全文回读，再勾真实M01-F015-M013签名框并登记inventory；[I012](../../issues/m01-av/M01-AV-I012.md)已补初始化/ready消费/事件提交责任证据。仅新增1，当前 **Reviewed283 / known292，A09 13/22**（显式13/13、宏0/9）。本次只定向复核cpp:287–305完整方法及h:82–86声明，沿用原初始化、ready消费及候选已有核读，不新增源码调查。

原先置ready再初始化，初始化失败保留旧源/尺寸且不回滚ready；失败固定RaiseEvent(AVMediaFailed,E_OUTOFMEMORY)，void方法未检查事件调用结果。候选pending/ready通知、帧缓存及按次位图物化不能自动证明事件提交/接收与错误消费责任等价。mapping/finding NeedsEvidence、RelatedCandidate，非Equivalent/Passed/Confirmed/NotImplemented。

[M012](M01-A09-M012.md)报告及真实已勾框、inventory、I012旧账均已实际回读；282 / known292、A09 12/22为历史，不重复计审。余9宏NotReviewed，本次不展开。支持/配置/双向映射/验收Unknown，父项不勾，x86/x64/托管NotRun；全部13模块第二阶段完成且另获修复授权前GlobalStage3Locked。无委派、终端、脚本、运行、构建、测试、源码修改或artifacts整理。以下累计均为历史，不作为当前进度入口。

## A09 历史进度：M007–M009旧账补齐

实际完整回读M007/M008报告、已勾方法框和已写inventory行；M009报告、已勾框回读后补齐缺失inventory行。累计**Reviewed279 / known292，A09 9/22**，仅补账不重复计审。M007浮点尺寸、M008明确设备no-op、M009局部接口选择与外层QI的清零/AddRef边界均见独立报告，RelatedCandidate，mapping/finding NeedsEvidence(I012)。下一仅M010构造与M011析构；支持/配置/验收Unknown，父项不勾，NotRun，GlobalStage3Locked；不修复、不扩审。

## A09 历史进度：M002–M006五方法已交付

本轮依真实inventory串行仅审五项：[M002 BeginComposition](M01-A09-M002.md)、[M003 BeginRender](M01-A09-M003.md)、[M004 EndRender](M01-A09-M004.md)、[M005 EndComposition](M01-A09-M005.md)、[M006 GetContentRect](M01-A09-M006.md)。每项完整原体及候选相关实现实际核读，独立报告写后立即完整回读再勾真实方法框/登记inventory，两页已完整回读。**Reviewed276 / known292，A09 6/22**；本轮仅新增5，不重复计已有[M001](M01-A09-M001.md)。下方A08及更早累计均为历史。完整M01分母Unknown / MethodInventoryIncomplete。

原BeginComposition空输出E_INVALIDARG，正常只消费一次更新位，不触碰最后sample时间；BeginRender交付dummy源并AddRef；两End固定S_OK且不释放输出；GetContentRect写固定原点及最近成功dummy尺寸（初始320×200）。源CopyPixels真实逐行清零黑像素。候选system pending/renderer委托、Failed/Closed/Opening/closing/audio成功无sample、绘制跳过及租约结束/释放均有精确源码行对照；无sample不等于黑帧，外部scope调用不等于独立dummy实现。禁止fallback不免除责任对照，也不据原dummy要求新增fallback。mapping/finding NeedsEvidence、RelatedCandidate；[I012](../../issues/m01-av/M01-AV-I012.md)已实际写入并完整回读，Confirmed0、NotImplemented0，非Equivalent/Passed。相关初始化/像素/租约只作证据不附带计审。

支持/配置/双向映射/验收及父项Unknown未勾；x86/x64/托管NotRun。无委派、终端、脚本、运行、构建、测试、源码修改或artifacts整理。GlobalStage3Locked直到全部13模块第二阶段完成且另获修复授权。

下一唯一M01-F015-M007：`HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent)`，DummyPlayer.cpp:155–177 / h:71–73；仅记录inventory后继，NotReviewed、不勾、不扩审。

## A08 当前进度：M019–M024两批3+3完成

[第一批M019–M021](M01-A08-M019-M021.md)、[第二批M022–M024](M01-A08-M022-M024.md)共六独立段逐完整签名记录source/candidate/错误与所有权未知；两批各自全文写读后才勾真实F073-M010–M015并登记inventory，批后index/I011分别写后回读。**Reviewed270 / known270，A08已知24/24**（显式9/9＋宏15/15）；本轮仅新增6，不重复计数，不代表完整M01分母或验收通过。

普通/数组new真实清零分配；普通/数组delete真实释放；placement new真实memset外部区，placement delete真实释放第一个pv，不是假no-op。候选单指针身份分配、注册失败清理及异步退休Free不证明本类堆配对/数组/placement责任；配置、调用适用性、错误消费、候选双向闭包/CandidateOnly及支持验收Unknown，父项不勾。I011 NeedsEvidence，Confirmed0、NotImplemented0，非Equivalent/Passed。x86/x64/托管NotRun；无委派/终端/脚本/运行/源码修改/artifacts整理。GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。

下一真实queue组仅名称：**A09 — F015 DummyPlayer.cpp；F016 DummyPlayer.h**；不展开。

## A08 历史第一批M019–M021

[三独立证据段](M01-A08-M019-M021.md)写后全文回读，已勾F073-M010–M012并登记inventory；普通new/数组new为真实清零分配，普通delete为真实堆释放。候选单指针身份分配/异步退休不能证明WMP11对象、数组或堆配对责任。**Reviewed267 / known270，A08 21/24**，仅新增3。I011已同步；mapping/finding NeedsEvidence，Confirmed0、NotImplemented0；支持/配置/候选闭包/验收Unknown，父门不勾，NotRun。下一仅M022–M024；GlobalStage3Locked直到全部13模块阶段二完成且另获修复授权。

## A08 前批M014–M018补同步历史

已回读I011前批尾段43–57、M014–M018报告尾段29–42及真实宏框/inventory。前批五项已交付，不重复计数：**Reviewed264 / known270，A08 18/24**（显式9/9＋宏9/15），余六分配宏NotReviewed。完整原宏不是no-op；mapping/finding NeedsEvidence，Confirmed0、NotImplemented0。支持/配置/候选闭包/验收Unknown，父项不勾；x86/x64/托管NotRun；GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。

下一唯一A08 M019 / F073-M010 operator new(size_t cb)。以下为历史累计，不能作为当前入口。

## A08 历史进度：M009–M013五方法串行排查

[五个独立证据段](M01-A08-M009-M013.md)按真实签名顺序只审GetMoniker（F072-M009）、AddRef/Release/QueryInterface/GetApplicationName（F073-M001–M004）。完整原体/宏、必要COM宿主安装/局部释放、候选媒体身份引用/查询与错误上下文已核读；报告五段写后全文回读，再勾真实框、登记两页inventory并全文回读。仅新增5、不重复计数：**Reviewed259 / known270，A08 13/24**（显式9/9＋宏4/15），余11 NotReviewed。

GetMoniker仅RRETURN(E_NOTIMPL)且保持输出；AddRef经基类原子递增；Release归零置负哨兵同步delete；QueryInterface空输出E_INVALIDARG、成功接口AddRef/失败清零；GetApplicationName宏先RIP再RRETURN(E_NOTIMPL)，诊断配置Unknown。候选RegistryGate锁与媒体Query/AddRef/Release、仅两IID和异步退休，只作有边界对照，不能证明三宿主接口责任替代。五项mapping/finding均NeedsEvidence，[I011必要补证](../../issues/m01-av/M01-AV-I011.md)已写入；非Equivalent/Passed/Confirmed/NotImplemented，Confirmed0、NotImplemented0。x86/x64/托管NotRun，完整M01分母Unknown；支持/配置/双向映射及验收Unknown，S01–S05及父组不勾。GlobalStage3Locked直到全部13模块阶段二完成且另获修复授权。仅文档，无委派/终端/脚本/运行/源码修改/artifacts整理。

下一唯一 **A08 M014 / M01-F073-M005 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetCustomUIMode(BSTR *pFile)`**，Wmp11ClientSite.h:58 / core/av/precomp.hpp:65，未审不勾；只登记入口，不展开其他方法。

## A08 M004–M008历史收尾（以下累计为历史）

先完整回读M004/M005报告、签名框及inventory（含M005行），将索引249补至251 / known270、A08 5/24；随后仅新审三方法：[M006 GetServiceType](M01-A08-M006.md)、[M007 GetScriptableObject](M01-A08-M007.md)、[M008 GetContainer](M01-A08-M008.md)。三份独立short review均实际读完整原体和候选必要证据，逐项写后立即全文回读，再勾真实方法框、登记inventory并回读两页。最终 **Reviewed254 / known270，A08 8/24**；本次新审3项，补计既有2项，无重复计数，余16 NotReviewed。

M006分配NoDialogs BSTR，失败写NULL/E_OUTOFMEMORY且无输出地址检查；M007/M008本体仅RRETURN(E_NOTIMPL)，不写输出、不交付接口引用。候选Core/Av定向搜索及IndependentMediaIdentity完整24槽表仅提供有边界媒体ABI对照，不证明WMP/OLE宿主责任替代。M004–M008补证已同步[I011](../../issues/m01-av/M01-AV-I011.md)，mapping/finding仍NeedsEvidence；Confirmed0、NotImplemented0，非Equivalent/Passed。x86/x64/托管NotRun；支持/配置/双向映射及验收Unknown，父门不勾，完整M01分母Unknown / MethodInventoryIncomplete。GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。仅文档，无委派/终端/脚本/运行/源码修改。

止于M008；M009 GetMoniker及宏实例15项未审不勾，不调查、不调度。

### A08 M004–M005补登记历史

[M004 QueryService](M01-A08-M004.md)、[M005 HrFindInterface](M01-A08-M005.md)既有报告、真实签名框和inventory已完整回读（含M005方法行）。将已落地但索引未计的两项补登记：**Reviewed251 / known270，A08 5/24**，不重复计作新审。mapping/finding NeedsEvidence，I011补证待本批收尾同步；Confirmed0、NotImplemented0，运行NotRun，父门Unknown未勾，GlobalStage3Locked。下一仅M006–M008三项新静态核读，不扩M009。

### A08 M003登记历史

[M003 Create独立报告](M01-A08-M003.md)明确依据前序执行子智能体代码核读，本轮仅文档落地，无新源码调查，不冒称本轮全核。报告写后立即完整回读，已实际勾M01-F072-M003真实签名框并登记inventory Reviewed，两页均写后立即完整回读；同步[I011](../../issues/m01-av/M01-AV-I011.md)证据引用。当前 **Reviewed249 / known270，A08 3/24**；仅新增M003一项，不重复计上下文方法。

原Create无Init，成功转移构造初始引用、不AddRef；IFCOOM返回E_OUTOFMEMORY，失败不写输出且不检查ppSetup。原wmpstateengine局部初始化、状态线程断言、Create/SetClientSite及局部释放，与候选输出清零、失败释放和异常映射仅作有边界对照；候选Query仅MediaId/IUnknown，三宿主接口承接仍NeedsEvidence。非Equivalent/Passed，Confirmed0、NotImplemented0；运行NotRun，支持/配置/双向映射/验收及父门Unknown未勾，完整M01分母Unknown / MethodInventoryIncomplete。GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。仅文档，无子委派/终端/脚本/运行/源码修改。

下一唯一 M01-F072-M004 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::QueryService(REFGUID guidService, REFIID riid, void **ppv)`，cpp:80–84 / h:52，待另派；本轮不调查、不调度。

### A08 M002登记历史

[M002析构独立报告](M01-A08-M002.md)写后完整回读，再实际勾签名框及登记inventory Reviewed；原最终Release→delete this与候选注册表移除/异步释放仅作有边界对照，不证明生命周期等价。当时累计Reviewed248 / known270，A08 2/24；mapping/finding NeedsEvidence I011，Confirmed0、NotImplemented0，运行NotRun，支持/父门未勾，GlobalStage3Locked。

### A08 M001登记历史

[类型页](../../inventory/m01-av/types-a08.md)、两页inventory及两页签名框已完整回读；[M001报告](M01-A08-M001.md)含尾19–27完整回读后，实际勾构造框并登记方法行。当前 **Reviewed247 / known270，A08 1/24**；本次补登记既有报告1项，不重复算新审。新增已知24来自A08显式9＋宏实例15，不是完整M01分母。

mapping/finding NeedsEvidence [I011](../../issues/m01-av/M01-AV-I011.md)，问题11、Confirmed0、NotImplemented0；source=SourceLocated，x86/x64/托管NotRun。支持、配置/生成闭包、双向映射/CandidateOnly及验收未知，父组/模块未勾。GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。下一唯一 M01-F072-M002 `virtual Wmp11ClientSite::~Wmp11ClientSite()`，cpp:35–38 / h:84，default。仅文档，无委派/终端/脚本/运行/源码修改。

## A07 历史进度：F075最后5项闭环

[五独立证据段](M01-A07-F075-009-013.md)仅新增M01-F075-M009–013：数组new、普通delete、数组delete、placement new、placement delete。完整签名、宏形参/实例参数、source/candidate及必要待证合同已实际写后分段完整回读，再勾五真实签名框并登记inventory，两页均写后全文回读。当前 **Reviewed246 / known246，A07 26/26**；本次新增5，无重复计数，不等于完整M01分母已知或父组验收完成。

数组new经WPFAllocClear/AllocClear申请新块并在非空时清零请求字节；placement new是memset已有pv的cb字节并返回原址。普通/数组/placement delete均实际经WPFFree→WPF::Free→ProcessHeapImpl::Free，非空时HeapFree并经调试钩子处理；placement delete不是no-op。候选IndependentMediaIdentity的单槽分配、注册失败释放及异步退休后NativeMemory.Free仅提供必要对照，不证明相同数组/placement或堆所有权合同。

mapping/finding Unknown / NeedsEvidence([I010](../../issues/m01-av/M01-AV-I010.md))，非Equivalent/Passed/Confirmed/NotImplemented，不修复；问题10、Confirmed0、NotImplemented0。父支持、实例配置/包含闭包、候选双向映射/CandidateOnly及验收Unknown未勾；完整M01分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun，revision/hash Unknown。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。仅文档，无委派/终端/脚本/运行/源码修改。

下一仅从queue-a读取真实组名：**A08 — F072 Wmp11ClientSite.cpp；F073 Wmp11ClientSite.h**，不展开、不调度。

## A07 第2批历史（以下历史累计不覆盖上方当前进度）

[宏体第2批五独立段](M01-A07-F075-004-008.md)按真实顺序仅新增M01-F075-M004–008：OnShowWindow、RequestNewObjectLayout、SaveObject、ShowObject、普通operator new。每项完整签名/source/candidate/NeedsEvidence已写后分段完整回读，再勾五真实框并登记inventory Reviewed，两页各自写后完整回读。当前 **Reviewed241 / known246，A07 21/26**；新增5，余5未审。mapping/finding NeedsEvidence([I010](../../issues/m01-av/M01-AV-I010.md))，问题10、Confirmed0、NotImplemented0。

已记录NOTIMPL_METHOD完整定义及参数/输出；原E_NOTIMPL stub不直接判候选缺实现。完整DECLARE_METERHEAP_CLEAR六体及实例、WPFAllocClear转发和底层非空清零支持已核读：普通new申请新块并清零；placement new清零已有pv并返回原地址，placement delete实际WPFFree，不臆断为空操作。M009–013仅支持上下文，不计审。实际宏实例配置/包含、堆初始化/释放匹配、候选双向映射/CandidateOnly、支持及验收仍Unknown，父门未勾；完整M01分母Unknown。x86/x64/托管NotRun，revision/hash Unknown。Stage3 GlobalLocked直到全部13模块第二阶段完成并另获修复授权；仅文档，无委派/终端/脚本/运行/源码修改。

下一真实未审签名：M01-F075-M009 `inline __allocator __bcount(cb) void * __cdecl CWmpClientSite::operator new[](size_t cb)`，h:36 / shared/util/UtilLib/MemUtils.h:231，default；保持NotReviewed，不自动扩审。

### F075第1批历史

[宏体第1批](M01-A07-F075-001-003.md)三方法先前闭环为Reviewed236 / known246、A07 16/26；本批从该已落地基线增加5，不重复计数。

### A07 M013历史（不覆盖上方当前进度）

M012收尾232/known246、A07 12/26已先落地回读。随后仅新审M01-F074-M013 GetMoniker：原cpp:467–476 / h:65及候选必要切片已核读，[独立报告段](M01-A07-M012-013.md)写后完整回读，才勾真实M013框、置inventory行Reviewed并完整回读两页。当前 **Reviewed233 / known246，A07 13/26**，剩余13宏体NotReviewed。本批新增审查仅1方法，M009–012为旧账补齐，不重复计审。

GetMoniker无条件E_NOTIMPL、不写输出；候选媒体身份Query/槽表不证明OLE moniker替代责任。mapping/finding NeedsEvidence [I010](../../issues/m01-av/M01-AV-I010.md)，非Equivalent/Passed/Confirmed/NotImplemented；问题10、Confirmed0、NotImplemented0。不修复；父支持/配置/包含/双向映射/CandidateOnly/验收未满未勾，完整M01分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun，revision/hash Unknown；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。

下一真实签名仅取[既有清单](../../inventory/m01-av/methods-a07-002.md)：M01-F075-M001 `ULONG STDMETHODCALLTYPE CWmpClientSite::AddRef(void)`，h:47 / common/shared/milcom.h:54，default；仍NotReviewed，不展开、不调度。无子委派、终端、脚本、运行或源码修改。

### A07 M012收尾历史（不覆盖上方当前进度）

M009–011既有报告已完整回读，真实框及inventory三行Reviewed已核对，旧228补登记231，不计新审；[M012报告](M01-A07-M012-013.md)完整回读后，实际补勾GetContainer框并完整回读框页及inventory。当前 **Reviewed232 / known246，A07 12/26**，余14项NotReviewed。SourceLocated / mapping NeedsEvidence / finding NeedsEvidence I010，非Equivalent/Passed/Confirmed/NotImplemented；问题10、Confirmed0、NotImplemented0。父支持、配置、包含、CandidateOnly、双向映射和验收未满未勾，完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun，revision/hash Unknown。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。

下一唯一来自清单：M01-F074-M013 `HRESULT STDMETHODCALLTYPE CWmpClientSite::GetMoniker(DWORD dwAssign, DWORD dwWhichMoniker, IMoniker **ppmk)`，cpp:467–476 / h:65，default；尚未交付，不因M012报告页名含013而计审。无子委派、终端、脚本、运行、源码修改。

## A07 M007–008历史进度（不覆盖上方当前进度）

本次先完整回读[M004–005报告](M01-A07-M004-005.md)及[M006报告](M01-A07-M006.md)，核对六真实框及inventory并实际写后回读本索引补登记226；旧三项不重复计新审。随后仅新增[M007–008两个独立证据段](M01-A07-M007-008.md)，报告写后完整回读，再勾两真实方法框并同步inventory及[I010](../../issues/m01-av/M01-AV-I010.md)。当前 **Reviewed228 / known246，A07 8/26**；新增2项，其余18项NotReviewed。覆盖下方223/M004待审等历史累计及调度。

两项SourceLocated / mapping NeedsEvidence / Reviewed / finding NeedsEvidence；非Equivalent/Passed/Confirmed/NotImplemented，不修复。问题累计10、Confirmed0、NotImplemented0；父支持、配置、包含、候选双向映射/CandidateOnly及验收仍Unknown未勾，完整M01分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun，revision/hash Unknown；Stage3 GlobalLocked直到全部13模块第二阶段结束且另获修复授权。

下一唯一精确签名：**M01-F074-M009**，`HRESULT CWmpClientSite::FilterHasMedia(IBaseFilter *pFilter, bool *pfAudio, bool *pfVideo)`，cpp:274–322 / h:87，default；仅必要支持读取，仍NotReviewed未勾，不自动扩审。仅文档写入，无子委派、终端、脚本、运行、构建、测试或源码修改。

### A07 首三方法历史（不覆盖上方当前进度）

本次唯一交付为已写文档核读及状态补登记，未新增方法审查。[types-a07](../../inventory/m01-av/types-a07.md)、两页完整方法inventory及两页精确签名框、[M001–003三独立段报告](M01-A07-M001-003.md)、[I010](../../issues/m01-av/M01-AV-I010.md)均已全文核读；报告截断尾段已续读至EOF。A07完整签名清单为26项（cpp定义13＋头文件宏体13），声明定义去重，不重复增加known。

确认首三静态报告完整后，已实际勾选[签名框M001–003](../../checklists/m01-av/methods-a07.md)，将[inventory三行](../../inventory/m01-av/methods-a07.md)置Reviewed；两文件各自写后立即完整回读。报告交付段的预写计数已改为实际补登记事实，并分段完整回读。当前 **Reviewed223 / known246，A07 3/26**；仅补登记既有三项220→223，known为220＋26，其余23项NotReviewed且未勾。完整M01分母Unknown / MethodInventoryIncomplete，不计算完整覆盖率。

三项SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence，非Equivalent/Passed。I010保持NeedsEvidence、非Confirmed、非NotImplemented，不修复；问题累计10、Confirmed0、NotImplemented0。父组、配置、包含、支持、候选双向映射/CandidateOnly与验收均未闭包，不勾父门。x86/x64/托管NotRun；revision/hash Unknown；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。

下一唯一续接 **M01-F074-M004**，`HRESULT STDMETHODCALLTYPE CWmpClientSite::QueryService(REFGUID guidService, REFIID riid, void **ppv)`，cpp:95–99 / h:52，default；保持NotReviewed、未勾，待另派，本次不审、不读取源码。无子委派、终端、脚本、运行、构建、测试、源码/expected读取修改或artifacts整理；以下所有旧下一项及旧累计仅为历史，不覆盖本段。

## A06 历史进度（不覆盖上方A07）

末四方法交付补登记：[M011独立报告](M01-A06-M011.md)、[M012–014三个独立段](M01-A06-M012-014.md)均已完整回读；[真实签名框](../../checklists/m01-av/methods-a06.md)14项全勾，[inventory](../../inventory/m01-av/methods-a06.md)14行Reviewed。当前 **Reviewed220 / known220，A06 14/14**；相对216仅补登记已交付末四项，不新增审查、不重复计数。各项SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence，关联[I009](../../issues/m01-av/M01-AV-I009.md)，非Equivalent/Passed。完整模块分母Unknown / MethodInventoryIncomplete；问题9、Confirmed0、NotImplemented0，支持/配置/声明/实例/CandidateOnly及验收父门仍Unknown未勾。x86/x64/托管NotRun，revision/hash Unknown；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。

下一仅从[queue-a](../../plans/m01-av/queue-a.md)读取真实组名：**A07 — F074 WmpClientSite.cpp；F075 WmpClientSite.h**；不展开、不调度新方法。本次仅文档同步，无源码探索/修改、委派、终端、脚本、运行、构建、测试或修复。

## A06 前两批历史（不覆盖上方当前进度或下一组名）

基线206/known206；已完整直接读取F044 milav.inl:1–206及F043 milav.h:1–160，A06全部14定义先建立[类型/支持](../../inventory/m01-av/types-a06.md)、[方法inventory](../../inventory/m01-av/methods-a06.md)与[精确签名未勾框](../../checklists/m01-av/methods-a06.md)，不重复A05跨组声明计数。随后仅领取首5简单方法，[M001–005五独立段报告](M01-A06-M001-005.md)完整写后回读，再勾五框并置Reviewed；M006–014九项NotReviewed且未勾。

当前累计 **Reviewed211 / known220**（206+5已审、206+14新展开），A06 **5/14**；完整模块分母仍Unknown / MethodInventoryIncomplete，不计算完整覆盖率。五项均SourceLocated / mapping NeedsEvidence / Reviewed / finding NeedsEvidence I009，非Equivalent/Passed/NotImplemented。I009追加原空DLL策略、Base→Construct初始化与候选局部身份/注册证据、影响及下一取证；问题仍9、Confirmed0、NotImplemented0。A05保持5/5，不重复计审；支持、配置、候选双向映射/CandidateOnly与验收仍待证，全部父门未勾。

下一唯一精确方法：**M01-F044-M006**，`template<class Base,class DllRefCount> template<typename P1,typename P2,typename P3> RealComObject<Base,DllRefCount>::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3)`，milav.inl:69–79 / milav.h:85–90，default。仅续接点，不自动扩审。x86/x64/托管NotRun；revision/hash Unknown。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。唯一串行，无子委派、终端、脚本、运行、构建、测试、源码修改或artifacts整理。

## A05 历史进度（不覆盖上方A06）

本次续接先核对：M002/M003独立报告、methods-a05真实已勾框及inventory Reviewed行均已实际读取，既有交付基线为Reviewed204 / known206（202→204仅补登记，不新增）。随后R/D各自短证据段实际写入并逐份完整回读，再同步真实框、inventory与I009续接段。工作区已存在R/D交付与206状态，不回退为204，不重复增加计数；当前仍Reviewed206 / known206，A05 5/5，旧methodId不改。下段“本轮新增2”及报告原有新增措辞仅描述首次204→206交付，不表示本次复核再加2。

累计 Reviewed206 / known206：既有201加A05五配置键。先实际核读M002/M003报告、已勾方法框及inventory，补记202→204，不重复计新审；本轮仅新增[M004-R](M01-A05-M004-R.md)、[M004-D](M01-A05-M004-D.md)两键，204→206。两份独立报告均先完整写后读，再勾真实框、同步inventory并逐文件回读；[I009](../../issues/m01-av/M01-AV-I009.md)追加两独立证据及既有M002/M003核对，亦已写后完整回读。A05 Reviewed5/5：4个显式定义按互斥配置展开5键，不是5个同时生效实现；R=!(DBG&&PRERELEASE)，D=DBG&&PRERELEASE。全部SourceLocated / mapping=NeedsEvidence / Reviewed / finding=NeedsEvidence，非Equivalent/Passed/NotImplemented。问题9、Confirmed0、NotImplemented0。

原ChoosePlayer完整105–270、声明与调用者，注册表键/默认real及fake四个100参数、错误类型/长度、创建失败无回退和清理均已实际核读；候选导出→工厂→内存身份注册→延迟音视频选择及失败切片已定位，但canOpen策略、配置适用、宏引用/所有权及异步错误全链仍待证。完整分母Unknown / MethodInventoryIncomplete，known206不是模块完整分母；A05父组、配置、支持S01–S06和验收综合门不勾，组父项已同步实际进度并回读。

下一真实队列名仅 **A06 — F044 milav.inl**，已从[queue-a](../../plans/m01-av/queue-a.md)读取；本轮不读取其源码、不展开、不调度新方法。x86/x64/托管NotRun，revision/hash Unknown；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。无委派、终端、脚本、运行、构建、测试、源码修改或修复。以下全部旧累计与旧调度仅历史，不覆盖本段。

## 以下为历史记录，不覆盖上方当前进度

本索引为累计进度及下一实体唯一真源：M01累计Reviewed201 / known201；A04已审2/known2、已知方法余0。先实际回读M001既有报告、已勾方法框、inventory与I008，补记199→200，不计本轮新审；再仅新增[M002 GetMediaEventProxy](M01-A04-M002.md)1项200→201。独立报告先落盘完整回读，再同步真实方法框及inventory并逐文件立即回读。两inline均SourceLocated / CandidateMapped / Reviewed，finding=NeedsEvidence I008，非Equivalent/Passed；getter身份局部映射不证明活跃入口、借用/逃逸寿命及关闭排空等价。问题8、Confirmed0、NotImplemented0。完整分母Unknown / MethodInventoryIncomplete，不以known201替代模块完整分母。A03支持及A04配置/宏、映射/CandidateOnly和验收父门仍未勾。

下一真实队列组已从[queue-a](../../plans/m01-av/queue-a.md)读取：A05 — F042 milav.cpp；F043 milav.h（公共入口→状态调用→释放；ABI/异常转换）。本轮仅返回组名，不读取源码、不展开方法、不调度新审。旧A03/A04下一方法均失效；以下所有旧累计与旧调度仅为历史，不覆盖本段。x86/x64/托管NotRun；无委派、终端、脚本、运行、构建、测试、源码修改或artifacts整理。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。

历史索引记录：M01累计Reviewed199 / known199；D01已知8/8、D02已知18/18、D03已知36/36、D04已知21/21、D05已知64/64；A01已审19/known19；A02已审27/known27；A03已审6/known6，已知方法余0。六方法独立报告及真实方法框已交付；inventory六行均为Reviewed，M006最后写入行本轮已实际回读。仅同步既有交付196→199，不新增或重复计审。[I008](../../issues/m01-av/M01-AV-I008.md)已建立并完整回读，问题8、Confirmed0、NotImplemented0。完整分母Unknown / MethodInventoryIncomplete，不把known199当模块完整分母。

## 当前唯一续接（覆盖以下全部历史调度）

> 此标题为 M01 历史调度留档，不再生效。当前调度仅见[阶段二唯一续接](#stage2-evidence-blocker)。

[A02支持分类review](a02-support-disposition.md)已实际写后完整回读，S01–S06分类子框随后同步并回读；仅声明、函数指针/前向声明、本地inline/生成include、宏配置、外部导入/全局寿命及候选入口均有限列账。四个完整支持/验收父门仍未勾；SystemMediaModule.cs仅2行注释，文件局部显式可调用方法/CandidateOnly为0，不代表全候选域闭合，不推NotImplemented。A02仍27/known27 Reviewed，不重复计审。

A03既有完整文件枚举见[types-a03](../../inventory/m01-av/types-a03.md)、[methods-a03](../../inventory/m01-av/methods-a03.md)及[每签名框](../../checklists/m01-av/methods-a03.md)。6个显式定义与6声明去重，全部SourceLocated / UnmappedNeedsEvidence / Reviewed / finding=NeedsEvidence，非Equivalent/Passed；证据为[M001](M01-A03-M001.md)、[M002](M01-A03-M002.md)、[M003](M01-A03-M003.md)、[M004](M01-A03-M004.md)、[M005](M01-A03-M005.md)、[M006](M01-A03-M006.md)。2个跨组inline声明仍归A04/F041待展开，2个私有禁拷贝声明独立分类；支持宏、声明、生成/配置、继承与外部寿命、候选双向映射及CandidateOnly全量均未闭合，支持父门不勾。A04未读取，不虚构定义位置。I008保持NeedsEvidence，问题8、Confirmed0、NotImplemented0。

当前A03六个显式方法已全部Reviewed（6/6），不再调度M001–M006。本轮仅末尾文档同步与回读；下一仅保留A03支持闭包待证，须另行授权，不调查新方法、不展开A04。以下旧累计及下一方法均为历史，不作为当前状态或调度。x86/x64/托管NotRun；无委派、终端、脚本、运行、构建、测试或源码修改。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。

## A02历史续接（不再作为当前调度）
M021/M022既有独立报告、已勾签名框及inventory Reviewed行已实读；M023报告完整回读后补勾真实框并回读，inventory补Reviewed。仅收敛既有三项186→189，A02 23/known27；不重复计新审。第一小批[M024/M025独立段](M01-A02-M024-025.md)已落盘完整回读，随后勾真实框并同步inventory；新增2，189→191，A02 25/known27。第二小批[M026/M027独立段](M01-A02-M026-027.md)亦已完整写后回读，真实方法框及inventory同步；新增2，191→193，A02 27/known27。本轮仅新增4，既有3项不重复计数。全部SourceLocated / UnmappedNeedsEvidence / Reviewed，非Equivalent/Passed。配置/宏生成、候选映射、声明支持及外部生命周期父门未满，不勾；完整分母Unknown / MethodInventoryIncomplete，193不是模块完整分母。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。x86/x64/托管NotRun；无委派、终端、脚本、运行或源码修改，不扩A03。下一仅队列：A02支持闭包。I007 NeedsEvidence，问题7、Confirmed0、NotImplemented0。以下旧续接为历史，不再调度。

### 既有历史续接
M016–M020既有[五个独立段](M01-A02-M016-020.md)、已勾真实方法框及inventory Reviewed行已实际回读；inventory页尾已补同步并回读。仅补既有181→186，不计本轮新审。I007仍NeedsEvidence，问题7、Confirmed0、NotImplemented0。
下一唯一M01-F006-M021 `HRESULT CAVLoaderInternal::GetEVRLoadRef()` cpp:698–724 / 声明cpp:59；随后M022–M024为首批，再M025–M027为第二批。Unknown配置/候选闭包/声明支持门不勾，完整分母Unknown，不以known193替代全M01。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权；x86/x64/托管NotRun。

## 最新唯一交付与续接（覆盖以下全部历史累计及调度）

M011/M012按已交付独立报告、已勾方法框及inventory Reviewed行补记；[M013](M01-A02-M013.md)独立报告与已勾框已完整回读，缺失inventory行已补Reviewed并立即回读。先补既有3项176→179，不计本轮新审。

随后仅新增[M014构造](M01-A02-M014.md)、[M015析构](M01-A02-M015.md)两个方法，179→181。构造cpp:361–375及析构cpp:386–393完整实读，声明/字段、全局对象、Startup/Shutdown/Init和Locks.h仅作必要上下文，不计新审。两个独立review均落盘后立即完整回读，再勾真实方法框并同步inventory，各文件写后立即回读；I007已同步并回读。M011–M015均SourceLocated / UnmappedNeedsEvidence / Reviewed；I007仍NeedsEvidence，问题7、Confirmed0、NotImplemented0，非Equivalent/Passed。初始化失败/未Startup时析构可达性、退出并发排空、锁与候选映射尚待证，不修复。

下一唯一M01-F006-M016 `HRESULT CAVLoaderInternal::Init()`，avloader.cpp:404–419 / 类内声明cpp:36；保持NotReviewed、未勾，本轮停止。Unknown支持/父门不勾，完整分母Unknown / MethodInventoryIncomplete；Stage3 GlobalLocked直到全部13模块第二阶段完成，之后仍需独立修复授权。x86/x64/托管NotRun；无委派、终端、脚本、运行、构建、测试、源码/expected修改或artifacts整理。

## 历史交付（以下旧累计与下一项不再调度）

A02 M006–M010完整收尾：先完整核读M009既有报告并补真实方法框、立即回读；M006–M008既有报告/已勾方法框/inventory Reviewed行亦已实际回读，M009 inventory已补Reviewed并回读。关联报告：[M006](M01-A02-M006.md)、[M007](M01-A02-M007.md)、[M008](M01-A02-M008.md)、[M009](M01-A02-M009.md)。仅补旧批4项171→175，不重复计本轮新审。

本轮唯一新增[M010 ReleaseEVRLoadRef](M01-A02-M010.md)1项175→176：完整原包装、内部锁内递减/归零卸载、装载配对、实际释放消费点与相关候选已核读；独立review落盘后立即完整回读，随后勾真实M010框并同步inventory，各次修改立即回读。[方法框](../../checklists/m01-av/methods-a02.md)、[inventory](../../inventory/m01-av/methods-a02.md)及[I007](../../issues/m01-av/M01-AV-I007.md)已实际同步回读。M006–M010均SourceLocated / UnmappedNeedsEvidence / Reviewed；I007仍NeedsEvidence，问题7、Confirmed0、NotImplemented0，非Equivalent/Passed。原CleanupEVR不检查FreeLibrary返回值，不据其S_OK认证系统卸载成功；零计数可达性、全局标志失败恢复、对象/并发排空、候选双向映射及配置闭包继续待证，不修复。必要内部实现/调用方/候选不新增审查计数。

下一唯一M01-F006-M011 `static HRESULT CAVLoader::ReleaseDXVA2LoadRef()`，原avloader.cpp:317–321 / avloader.h:62，仍NotReviewed、未勾，本轮不扩审。所有Unknown支持/父门保持未勾；Stage3 GlobalLocked直到全部13模块第二阶段全局门完成，之后仍须独立修复授权。x86/x64/托管NotRun；无委派、终端、脚本、运行、构建、测试、源码/expected修改或artifacts整理。本轮交付为1新方法加旧批状态收尾。

## 历史记录（不作为当前调度或当前累计）

M001/M002既有报告、签名框及inventory已回读，I007缺单已创建并回读，状态NeedsEvidence；补既有2项166→168，不重复计新审。问题7、Confirmed0、NotImplemented0。M003/M004旧批报告、两个已勾签名框及inventory Reviewed行已实际完整核读，I007关联已补写回读；仅补既有2项168→170，不重复计新审。本轮仅新增[M005](M01-A02-M005.md)一项170→171：完整原包装、内部实现及相关候选已只读核审，独立报告写后立即完整回读，再勾真实签名框、同步inventory与I007并逐文件写后回读。SourceLocated / UnmappedNeedsEvidence / Reviewed，I007仍NeedsEvidence，非Equivalent/Passed、非Confirmed/NotImplemented。本轮到此停止，M006/M007保持未审未勾；下一唯一M01-F006-M006 `static HRESULT CAVLoader::GetEVRLoadRefAndCreateEnhancedVideoRendererForDShow(__in IUnknown *pOuterIUnknown, __deref_out_ecount(1) IUnknown **ppInnerIUnknown)` cpp:230–237 / h:46–49。A01四个私有禁拷贝声明已由[a01-declaration-support](a01-declaration-support.md)作DeclarationOnly / NonCopyableSupport处置，不新增方法；配置/宏生成/继承COM/M10及CandidateOnly闭包仍待证，支持父门不勾。此段取代下述历史下一项；Stage3 GlobalLocked直到全部13模块第二阶段完成，x86/x64/托管NotRun。

F002第二小批：[M004–M006三个独立段](M01-A01-F002-M004-006.md)已写后完整回读，真实方法框及inventory已同步Reviewed，I006补写；新增3，163→166。先补M013既有1至160，再两小批3+3，新增审查仅6，不重复计数。六宏均SourceLocated / UnmappedNeedsEvidence / Reviewed；I006保持NeedsEvidence，累计问题6、Confirmed0、NotImplemented0，非Equivalent/Passed。

下一唯一为A01支持处置（不是新增可执行方法或修复）：先D001–D004仅声明全树/配置证据，再宏生成/PERFMETER/DBG/SDK、继承/模板实例/COM身份/M10引用及CandidateOnly全量清单与逐方法映射闭包。四声明及所有支持/Unknown父门保持未勾；完整分母Unknown，不以166/166冒充阶段二完成。全部13模块第二阶段完成之前Stage3 GlobalLocked，不能以本组审完修复。x86/x64/托管NotRun；无委派、终端、脚本、运行或源码修改。下述所有旧下一项及历史累计不再调度。

F002第一小批：[M001–M003独立段](M01-A01-F002-M001-003.md)已完整回读，三个真实方法框与inventory已同步，I006补写；新增Reviewed3，160→163。下一唯一第二小批F002-M004–M006，须本批同步回读后才进入。均UnmappedNeedsEvidence / I006 NeedsEvidence；问题6、Confirmed0、NotImplemented0。四声明、配置/候选闭包及Unknown父门不勾；Stage3 GlobalLocked、运行NotRun。以下续接均为历史。

M013收尾：独立报告、已勾方法框及inventory Reviewed行已实际完整回读，I006关联已补写回读；补既有1项159→160，不重复计为本轮新审。下一唯一F002-M001–M003三方法有限批，随后M004–M006；下方旧下一项均为历史，不作调度。四声明、配置/候选闭包及Unknown父门不勾，Stage3 GlobalLocked；x86/x64/托管NotRun。

M011/M012旧批实际收尾：[构造](M01-A01-M011.md)、[析构](M01-A01-M012.md)两份报告已完整回读，两个已勾方法框已核读；M011 inventory原已Reviewed，M012已补Reviewed并回读，I006关联已补写回读。仅补旧批2项，157→159，非本轮新审；均SourceLocated / UnmappedNeedsEvidence / Reviewed，I006仍NeedsEvidence，问题6、Confirmed0、NotImplemented0。

历史恢复核账：已实际完整核读[M008](M01-A01-M008.md)、[M009](M01-A01-M009.md)、[M010](M01-A01-M010.md)三份既有报告及三个已勾方法框；M008/M009 inventory原已Reviewed，M010原NotReviewed，本次补为Reviewed并实际回读。仅补旧批累计3项，154→157，不作为本轮新审。均UnmappedNeedsEvidence / Reviewed，I006仍NeedsEvidence，累计问题6、Confirmed0、NotImplemented0。下述旧M007及更早续接均为历史，不能用于调度。

M007单方法收尾：[DetachObject独立review](M01-A01-M007.md)已写后立即完整回读，随后仅勾M007并回读方法框，inventory及I006逐文件写后回读。本方法新增Reviewed1，由153至154；SourceLocated / UnmappedNeedsEvidence / Reviewed，I006保持NeedsEvidence，累计问题6、Confirmed0、NotImplemented0。原锁内移出/清空缓存、锁外释放及正常返回S_OK与候选相关关闭路径均已记录，未建立候选映射，不推Equivalent/Passed。必要兄弟和候选上下文不新增计数。M008未审、未勾。所有变更仅审查文档，无源码修改或运行。

A01旧批收尾：已实际核读M003–M006四份独立review与四个已勾方法框；M003–M005 inventory原已Reviewed，补齐M006 inventory及I006关联/必要证据并逐文件写后回读。仅补索引滞后4项，由149至153，不重复计审。四方法均SourceLocated / UnmappedNeedsEvidence / Reviewed，I006仍NeedsEvidence；非Equivalent/Passed、非Confirmed/NotImplemented。

A01首批已收尾：[M001构造与M002析构两个独立段](M01-A01-M001-002.md)已实际写后完整回读，再同步并逐文件回读[19签名及4声明门](../../checklists/m01-av/methods-a01.md)、[方法inventory](../../inventory/m01-av/methods-a01.md)和[类型inventory](../../inventory/m01-av/types-a01.md)。本批仅新增Reviewed2；此前known147加已枚举A01的19至known166，4仅声明不计。两方法SourceLocated / UnmappedNeedsEvidence / Reviewed；独立[M01-AV-I006](../../issues/m01-av/M01-AV-I006.md)已落盘回读，NeedsEvidence，累计问题6、Confirmed0、NotImplemented0；非Equivalent/Passed。必要基类、兄弟方法、候选MF运行时所有者不重计。构造缓存锁初始化失败、基类析构按有效标志销毁的原证据已记录，不把MFStartup/MFShutdown或托管lock假设为等价映射。

下一唯一精确签名：M01-F001-M013 `HRESULT MFActivate::Init(void)`，activate.cpp:324–342 / activate.h:129–132，仍NotReviewed且未勾；A01未审7。本轮仅领取M013一个方法。四声明门、配置/宏/生成/继承/COM/候选闭包与A01父门保持未勾。Stage3 GlobalLocked直到13模块阶段二全部完成；x86/x64/托管NotRun。仅静态核读与文档，无子委派、终端、脚本、运行、源码修改或修复。本轮到此停止。

## 历史147收尾（非当前调度）

R062–R064最终收尾：[AddRef、Release、QueryInterface三个独立段](M01-D05-R062-064.md)已分别实际写后回读；随后F077-M010–M012的inventory三行Reviewed和三个方法框已同步并回读，I005末批证据及支持边界已写后回读。仅新增3项至147/147、D05已知64/64，不重计必要基类/候选桥；SourceLocated / UnmappedNeedsEvidence / Reviewed，I005仍NeedsEvidence，非Equivalent/Passed、非Confirmed/NotImplemented。已知实体齐备不代表完整分母或组验收完成；完整分母Unknown / MethodInventoryIncomplete，支持、宏配置、候选闭包及未知父门保持未勾。Stage3 GlobalLocked直到全部13模块阶段二完成；x86/x64/托管NotRun，无委派、终端、脚本、运行、源码修改或修复。

下一唯一计划fileId：M01-F001（queue-a A01：core/av/activate.cpp；同组M01-F002 activate.h）。仅从[queue-a](../../plans/m01-av/queue-a.md)读取计划名称，未展开、未审、未勾。以下全部为历史记录，历史累计及下一项不作当前调度。

R059–R061收尾：已实际回读三个独立review段、F077-M007–M009方法框与inventory三行Reviewed，I005已补写。累计补齐至144/147、D05 61/64，不重复计审；下一唯一F077-M010 AddRef，有限末批M010–M012。支持、配置及未知父门不勾，完整分母Unknown，Stage3 GlobalLocked，x86/x64/托管NotRun。以下均为历史记录，不作当前调度。

第一批[R056–R058](M01-D05-R056-058.md)三个独立段已逐段落盘回读，F077-M004–M006各自方法框和inventory已同步Reviewed。新增3项；I005第一批证据已补写并回读，本索引141/147、D05 58/64收尾回读后才进入第二批。下一唯一F077-M007 operator delete[]，第二批M007–M009。均UnmappedNeedsEvidence / I005，非Equivalent/Passed、非Confirmed/NotImplemented。完整分母Unknown，支持及父门不勾；Stage3 GlobalLocked，未运行、未改源码。以下为历史收尾记录。

R053–R055收尾：已实际回读三个独立段、F077-M001–M003三个已勾方法框及inventory三行Reviewed；[报告](M01-D05-R053-055.md)与I005同步。仅补累计3项至138/147、D05 55/64，不重复计审。下一唯一M01-F077-M004 operator new(size_t cb)，其后M005–M012共九个宏实体，按三批各三串行静态排查。完整分母Unknown / MethodInventoryIncomplete，支持及未知父门未勾；Stage3 GlobalLocked，x86/x64/托管NotRun。以下为历史记录，不作当前调度。

## 历史M052（非当前调度）

M052单方法交付：[R052 RaiseEvent](M01-D05-R052.md)已写后立即完整回读，随后仅勾M052并逐文件写后回读方法框、inventory及I005。原cpp:1138–1152 / h:151–155、必要原事件桥与候选事件桥的错误传播/引用所有权证据已落盘；SourceLocated / UnmappedNeedsEvidence / Reviewed，I005仍NeedsEvidence，非Equivalent/Passed、非Confirmed/NotImplemented，不修复。仅新增1项至135/147、D05 52/64；必要上下文不计审。

下一唯一为真实清单顺序第53项：M01-F077-M001，HRESULT STDMETHODCALLTYPE CWmpEventHandler::GetIDsOfNames(__in REFIID riid, __in_ecount(cNames) OLECHAR FAR *FAR *rgszNames, __in unsigned int cNames, __in LCID lcid, __out_ecount(cNames) DISPID FAR *rgDispId)，F077:50–56。签名仅从methods-d05-003读取，不另造M053编号，不审正文，保持NotReviewed且未勾。D05已知未审12；完整分母Unknown / MethodInventoryIncomplete，支持/未知父门不勾。第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun。无委派、终端、脚本、运行、源码修改或修复；本次到此停止。

## 历史M047–M051（非当前调度）

M047–M051收尾：已核前四独立段、四个方法框及inventory均为Reviewed；补写[R051 MouseUp独立段](M01-D05-R047-051.md#r051--m01-f076-m051mouseup)并立即回读，随后勾M051且逐文件回读inventory与方法框。五段全部SourceLocated / UnmappedNeedsEvidence / Reviewed，沿I005；非Equivalent/Passed、非Confirmed/NotImplemented。补齐索引滞后共5项至134/147、D05 51/64，不重计前四项。

下一唯一M01-F076-M052：HRESULT CWmpEventHandler::RaiseEvent(__in AVEvent avEventType, __in HRESULT failureHr)，默认S_OK在h:151–155，cpp:1138–1152；尚未勾。D05已知未审13；完整分母Unknown / MethodInventoryIncomplete。支持/未知父门不勾；第三阶段GlobalLocked直到13模块第二阶段全部完成；x86/x64/托管NotRun。仅静态排查与文档，无源码修改或运行。

## 历史M042–M046（非当前调度）

有限批M042–M046已全部交付：[R042–R046五个独立段](M01-D05-R042-046.md)，依真实清单顺序PlayerReconnect、Click、DoubleClick、KeyDown、KeyPress。实际核读五个source完整体、h匹配声明、Invoke必要分派及候选完整必要方法；各段有signature/source/candidate/结论/问题，每段落盘立即实际回读后才勾对应方法框并同步inventory。五个方法框与五行Reviewed、未审下一项和支持/未知父门已实际回读；本索引写后再与报告全文及记录最终回读。五个原完整体均仅TRACEF(NULL)后return，候选注册/过滤/排队仅RelatedCandidate，全部SourceLocated / UnmappedNeedsEvidence / Reviewed，沿I005；非Equivalent/Passed、非Confirmed/NotImplemented。累计5问题NeedsEvidence、Confirmed0、NotImplemented0。本批仅新增5至129/147、D05 46/64，必要上下文不重计。

下一唯一M01-F076-M047：void STDMETHODCALLTYPE CWmpEventHandler::KeyUp(short nKeyCode, short nShiftState)，WmpEventHandler.cpp:1056–1061 / WmpEventHandler.h:122，真实清单NotReviewed且未勾；邻接读取仅确认签名、不计审。D05已知未审18；完整分母Unknown / MethodInventoryIncomplete，支持及未知父门不勾。第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun。仅文档编辑及静态核读，无子委派、终端、脚本、运行、构建测试、源码/expected修改、artifacts整理或修复；本批停止，不扩下一方法。

## 历史批次（以下累计与下一项不作当前调度）

有限批M037–M041已全部交付：[R037–R041五个独立段](M01-D05-R037-041.md)，依真实清单顺序OpenPlaylistSwitch、DomainChange、SwitchedToPlayerApplication、SwitchedToControl、PlayerDockedStateChange。逐项核读source完整体、匹配声明/分派及候选必要上下文，各段具真实签名/source/candidate/结论/问题；每段写后立即实际回读，再勾对应方法框并同步inventory。五项方法框、inventory及支持/未知父门已最终回读确认。五个原完整体均仅TRACEF(NULL)后return，候选通用注册/过滤/排队仅RelatedCandidate，全部SourceLocated / UnmappedNeedsEvidence / Reviewed，沿I005；非Equivalent/Passed、非Confirmed/NotImplemented。累计5问题NeedsEvidence、Confirmed0、NotImplemented0。上批先补最终回读并实际修正119/147、D05 36/64，本批仅新增5至124/147、41/64；必要上下文和邻接M042不计审。

下一唯一M01-F076-M042：void STDMETHODCALLTYPE CWmpEventHandler::PlayerReconnect(void)，WmpEventHandler.cpp:986–991 / WmpEventHandler.h:117，真实清单NotReviewed且未勾。D05已知未审23；完整分母Unknown / MethodInventoryIncomplete，支持及未知父门不勾。第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun。仅文档编辑及静态核读，无子委派、终端、脚本、运行、构建测试、源码/expected修改或修复；本批停止，不扩下一方法。以下记录均为历史，不作当前调度。

M032–M036收尾核实：已实际回读[R032–R036五个独立段](M01-D05-R032-036.md)、methods-d05五个已勾方法框及methods-d05-002五行Reviewed记录，补齐上批最终回读并将索引114/31同步为119/36；本次补录不新增计审。下一唯一M01-F076-M037：void STDMETHODCALLTYPE CWmpEventHandler::OpenPlaylistSwitch(__in_ecount(1) IDispatch *pItem)，WmpEventHandler.cpp:916–921 / WmpEventHandler.h:112。D05已知未审28；全部UnmappedNeedsEvidence，沿I005，累计5问题NeedsEvidence、Confirmed0、NotImplemented0。完整分母Unknown / MethodInventoryIncomplete；支持和未知父门不勾，第三阶段GlobalLocked直到全部13模块第二阶段完成，x86/x64/托管NotRun。以下旧批进度为历史，不作当前调度。

M027–M031收尾核实：已实际回读[R027–R031五个独立段](M01-D05-R027-031.md)、methods-d05的五个已勾方法框及methods-d05-002五行Reviewed记录，修正本索引此前滞后的109/26。五项仅静态Reviewed，全部UnmappedNeedsEvidence，沿I005；累计5问题NeedsEvidence，Confirmed0、NotImplemented0。下一唯一M01-F076-M032：void STDMETHODCALLTYPE CWmpEventHandler::PlaylistCollectionPlaylistAdded(BSTR bstrPlaylistName)，WmpEventHandler.cpp:812–817 / WmpEventHandler.h:107。D05已知未审33；完整分母Unknown / MethodInventoryIncomplete，支持及未知父门不勾，第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun。下方旧批进度均为历史，不作当前调度。

有限批M022–M026已全部文档交付并停止：[R022–R026五个独立段](M01-D05-R022-026.md)各有完整签名/source/candidate/状态/差异NeedsEvidence，按真实清单依次CurrentPlaylistChange、CurrentPlaylistItemAvailable、MediaChange、CurrentMediaItemAvailable、CurrentItemChange。每段写后立即实际回读，再勾各自独立方法框并同步inventory；五个方法框及inventory已实际回读。仅本五方法从上次唯一索引Reviewed104新增5至109，必要入口和候选上下文不计审，不扩下一批。原五完整体均仅TRACEF(NULL)后return，通用候选注册/过滤/排队及字符串或代理引用不证明逐方法等价，全部SourceLocated / UnmappedNeedsEvidence / Reviewed，沿I005；累计5问题NeedsEvidence，Confirmed0、NotImplemented0。下一唯一M01-F076-M027：void STDMETHODCALLTYPE CWmpEventHandler::MediaCollectionChange(void)，WmpEventHandler.cpp:730–735 / WmpEventHandler.h:102，真实清单NotReviewed，本批未审（必要邻接读取不计审）。D05已知未审38；支持/未知父门未勾，完整分母Unknown / MethodInventoryIncomplete。第三阶段GlobalLocked直到全部13模块第二阶段全审完成，未知不等价、不Confirmed、不修复；x86/x64/托管NotRun。仅文档，无子委派、终端、脚本、运行、构建测试、源码/expected修改或artifacts整理。

## 历史记录（以下累计与下一项均非当前调度）

当前调度：已实际回读D05 types-d05-001、methods-d05-001/002/003及methods-d05独立框。真实清单64=52 cpp+3 inline+6分配宏+3 COM宏；known147=既有83+64，匹配声明不重计。已交付[构造M001 / R001](M01-D05-R001.md)、[析构M002 / R002](M01-D05-R002.md)、[Create M003 / R003](M01-D05-R003.md)。本批唯一执行者串行：R002先实际落盘全文回读，方法框/inventory/index同步回读后才核读Create；R003已实际落盘全文回读，方法框/inventory/index同步。仅新增Reviewed2。下一精确方法M01-F076-M004：HRESULT STDMETHODCALLTYPE CWmpEventHandler::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)，WmpEventHandler.cpp:87–121 / WmpEventHandler.h:138，仍NotReviewed，本批停止不继续审。新增独立[I005 NeedsEvidence](../../issues/m01-av/M01-AV-I005.md)，累计问题5项NeedsEvidence、Confirmed0、NotImplemented0。其余61定义、支持及父门未勾；完整M01分母Unknown / MethodInventoryIncomplete，第三阶段GlobalLocked直到全部13模块第二阶段完成。x86/x64/托管NotRun；不委派、不运行、不修源码/expected。下方全部“当前/下一”记录为历史，不作调度。

当前实际交付9项：同一执行者串行三小批各3，[R013–R015](M01-D04-R013-015.md)、[R016–R018](M01-D04-R016-018.md)、[R019–R021](M01-D04-R019-021.md)，对应M01-F038-M001–M009各独立签名/证据/候选或UnmappedNeedsEvidence及复选框。前两批各报告全文、方法框、inventory和本索引写后回读才进入下批；最后一批同样同步回读后停止。真实宏文本展开有证，分配/释放/placement与禁复制声明分开，配置闭包仍Unknown。局部已知定义未审0；known83仅局部，完整分母Unknown，不等于M01或全阶段二完成。问题4项NeedsEvidence、Confirmed0、NotImplemented0；4仅声明、未知支持与父门仍未勾。下一精确项（仅声明处置，另派，本次未审）：D04-D001 `CMediaEventProxy::EventItem::EventItem(__in const EventItem &)`，mediaeventproxy.h:125–127，private禁复制声明，不计定义Reviewed；下一可执行方法未由本批分派。第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun，无子委派、终端、脚本、运行、构建测试、源码/expected修改或artifacts整理。以下第二小批及更早计数/续接均为历史，不作当前调度。

当前宏第二小批：[R016–R018](M01-D04-R016-018.md)，M01-F038-M004–M006各独立Reviewed。第一小批已完整落盘回读后再审本批；真实数组释放、placement清零及非空placement释放各自取证，均UnmappedNeedsEvidence，配置仍Unknown。局部已知未审3；下一唯一M01-F038-M007 `ULONG STDMETHODCALLTYPE CMediaEventProxy::EventItem::AddRef(void)`，h:72→milcom.h:54。4仅声明另派，完整分母Unknown，父门未勾，问题4项NeedsEvidence、Confirmed0、NotImplemented0，第三阶段GlobalLocked直到全部13模块第二阶段完成，x86/x64/托管NotRun。以下第一小批及更早进度均为历史。

当前宏第一小批：[R013–R015](M01-D04-R013-015.md)，M01-F038-M001–M003各独立Reviewed；真实宏体、完整签名及候选边界已核，分配/数组/释放不混同，映射和配置继续NeedsEvidence/Unknown。局部已知未审6，完整分母Unknown；下一唯一M01-F038-M004 `inline void __cdecl CMediaEventProxy::EventItem::operator delete[](void *pv)`，h:69→MemUtils.h:233。4仅声明另派，支持与父门不勾；问题4项NeedsEvidence、Confirmed0、NotImplemented0。第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun，无委派或运行/源码修改。以下R012及更早计数/续接均为历史，不作当前调度。

当前交付[R012 / M01-F037-M012 EventItem::Init](M01-D04-R012.md)：原完整方法及候选字符串捕获、CopyHeapString完整必要上下文、分配失败、null/空串、长度溢出和错误传播已核；报告先写并全文回读，M012方法框及inventory已写后回读，M011既有交付已回读确认且不重复计审。沿I004 NeedsEvidence，不新增问题、不修复；问题4项NeedsEvidence、Confirmed0、NotImplemented0。局部已知未审9，完整分母Unknown。下一唯一M01-F038-M001 `__allocator inline __bcount(cb) void * __cdecl CMediaEventProxy::EventItem::operator new(size_t cb)`，h:69→shared/util/UtilLib/MemUtils.h:230，仍NotReviewed；后9宏、4仅声明、未知支持及父门不勾。第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun。仅更新R012、方法框、inventory、本索引和I004五文件并逐文件写后回读；无子委派、终端、脚本、运行、源码/expected修改或artifacts整理。以下R011及更早计数/续接为历史，不作当前调度。

当前交付[R011 / M01-F037-M011 EventItem析构](M01-D04-R011.md)：原方法/完整候选及代理、字符串、部分初始化和队列处置必要上下文已核；报告全文回读、方法框与inventory已同步回读。沿I004 NeedsEvidence（关联I003），不新增问题、不修复；问题4项NeedsEvidence、Confirmed0、NotImplemented0。局部已知未审10，完整分母Unknown。下一唯一M01-F037-M012 `HRESULT CMediaEventProxy::EventItem::Init(__in_opt PCWSTR type, __in_opt PCWSTR param)`，cpp:409–423/h:116–120，仍NotReviewed。支持/父门未知不勾；第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun。以下R010及更早计数和续接均为历史，不作当前调度。

当前交付[R010 / M01-F037-M010 EventItem构造](M01-D04-R010.md)：原方法/完整候选及所有权、字符串、初始化失败、事件参数已核，报告全文回读，方法框与inventory已同步回读。沿I004 NeedsEvidence，不新增问题、不修复；问题4项NeedsEvidence、Confirmed0、NotImplemented0。局部已知未审11，完整分母Unknown。下一唯一M01-F037-M011 `virtual CMediaEventProxy::EventItem::~EventItem()`，cpp:396–407/h:112–114，仍NotReviewed。支持及父门未知不勾；第三阶段GlobalLocked直到全部13模块第二阶段完成；x86/x64/托管NotRun。以下R009及更早计数和续接均为历史，不作当前调度。

最新交付[R009 / M01-F037-M009 EventItem::Run](M01-D04-R009.md)：仅落地此1方法已有审查结论，新增Reviewed。报告已先写并全文回读，M009方法框已勾、inventory行已逐文件同步回读。序列化已有实现；准入取消、锁外回调、异常与关闭合同沿[I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)，关联I002/I003，不判缺实现，不新增Confirmed，不修复。问题4项NeedsEvidence、Confirmed0、NotImplemented0；局部已知未审12，完整分母Unknown。下一唯一M01-F037-M010 `CMediaEventProxy::EventItem::EventItem(__in UINT uiID, __in CEventProxy *pCEventProxy, __in AVEvent eventType, __in HRESULT failureHr)`，原cpp:378–394/h:105–110，CandidateMapped C:50–69/110，仍NotReviewed，本次不审。支持项及父门未满不勾；第三阶段GlobalLocked直到全部13模块第二阶段全局门完成。x86/x64/托管NotRun；无子委派、终端、脚本、运行或源码修改。本次只更新报告、方法框、inventory、本索引及I004五文件，不同步其余入口。下方R008及更早计数/续接均为历史，不作当前调度。

最新交付[R008 / M01-F037-M008 EventItem::HrFindInterface](M01-D04-R008.md)：仅此1方法新增Reviewed；完整原方法/候选项、COM身份、输出指针、真实查询宏与基类查询链已核，映射沿I004 NeedsEvidence，不判缺实现。报告全文已回读，方法框及inventory已同步回读；I004及D04父组同步后回读，父门保持未勾。问题4项NeedsEvidence、Confirmed0、NotImplemented0；局部已知未审13，完整分母Unknown。下一唯一M01-F037-M009 `__override void CMediaEventProxy::EventItem::Run(void)`，原cpp:283–376/h:98–102，仍NotReviewed；其后M010也未审。本批停止，运行NotRun，第三阶段GlobalLocked直到全部13模块第二阶段完成。下方R007及更早进度/续接均为历史。

最新交付[R007 / M01-F037-M007 EventItem::Create](M01-D04-R007.md)：仅此复杂单方法新增Reviewed；原完整方法与候选创建链、参数/分配/复制/引用/Init失败清理/HRESULT/提交边界已核。报告全文回读、方法框已勾，inventory及I004已同步回读，父组未知闭包保持未勾。问题4项NeedsEvidence、Confirmed0、NotImplemented0；局部已知未审14，完整分母Unknown。下一唯一M01-F037-M008 `HRESULT STDMETHODCALLTYPE CMediaEventProxy::EventItem::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv)`，原cpp:247–271/h:90–93，仍NotReviewed。本批停止，不扩审；运行NotRun，第三阶段GlobalLocked直到全部13模块第二阶段完成。下方R006及更早进度/续接均为历史。

当前已回读并收尾[R006 / M01-F037-M006 带字符串RaiseEvent](M01-D04-R006.md)：方法框已勾，inventory及I004同步；未重复计审。局部已知未审15。下一唯一M01-F037-M007 `static HRESULT CMediaEventProxy::EventItem::Create(__in UINT id, __in CEventProxy *pCEventProxy, __in AVEvent eventType, __in_opt PCWSTR type, __in_opt PCWSTR param, __in HRESULT failureHr, __deref_out EventItem **ppEventItem)`。问题4项NeedsEvidence、Confirmed0、NotImplemented0；完整分母Unknown，父门未勾，第三阶段GlobalLocked。下方R005及更早计数/续接仅历史。

最新交付[R005 / M01-F037-M005 无字符串RaiseEvent](M01-D04-R005.md)，原完整方法/候选及创建、队列引用、失败和关闭准入必要上下文已核；I004 NeedsEvidence（调度关联I003）。局部已知未审16；下一唯一M01-F037-M006 `HRESULT CMediaEventProxy::RaiseEvent(__in AVEvent eventType, __in_opt PCWSTR type, __in_opt PCWSTR param, __in HRESULT failureHr = S_OK)`。下方R004时点计数及M005下一实体仅历史，不作当前调度。

当前新增[R004 / M01-F037-M004 Init](M01-D04-R004.md)，原完整方法与候选初始化/失败/锁/线程发布/引用必要上下文已核；关联I004 NeedsEvidence及线程I003，不新增Confirmed。方法框与inventory已逐文件写后回读。局部已知未审17；下一唯一M01-F037-M005 `HRESULT CMediaEventProxy::RaiseEvent(__in AVEvent eventType, __in HRESULT failureHr = S_OK)`。问题4项均NeedsEvidence、Confirmed0、NotImplemented0；完整分母Unknown，未知支持/父门未勾，第三阶段GlobalLocked，x86/x64/托管NotRun。以下D04 3/21及M004待审叙述为历史批记录，不作当前调度。

D04已交付[M01-D04-R001](M01-D04-R001.md) / M001 Shutdown、[M01-D04-R002](M01-D04-R002.md) / M002构造及[M01-D04-R003](M01-D04-R003.md) / M01-F037-M003析构，方法行/独立框已勾，关联[I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)及I002。本轮仅新增M003：原完整析构与候选Dispose、引用释放/事件状态/回调在途线程必要上下文已核；排队准入、释放时点、最终线程及部分初始化合同待证，不新增Confirmed、不修复、不扩审。报告先落盘回读，再逐份同步回读方法框、inventory、本索引及问题依据。D04清单为21定义（12显式+9宏inline）及另4仅声明；局部已知未审18，完整方法及未审分母Unknown。下一唯一方法：M01-F037-M004 `HRESULT CMediaEventProxy::Init(void)`，本轮不审。以下D03的62/known62及未启动D04叙述仅为历史批记录，不作当前状态；当前问题4项均NeedsEvidence，Confirmed0，NotImplemented0；所有未知支持/父门未勾，第三阶段GlobalLocked直到全部13模块第二阶段完成，x86/x64/托管NotRun。D03两文件全文已读，24显式定义+12宏inline已展开，另5仅声明，见[methods-003](../../inventory/m01-av/methods-003.md)、[types-003](../../inventory/m01-av/types-003.md)、[独立签名框](../../checklists/m01-av/methods-d03.md)。模块known定义62（26+36），已知定义未审0（不代表完整未审为0）；完整方法及完整未审分母Unknown / MethodInventoryIncomplete，不将known作完整分母。本次先实际回读B025关联7份文档，基线27/known62/问题3一致，记录见[B025回读节](M01-B025.md)；随后仅[B026 / M01-F060-M002](M01-B026.md)析构独立Reviewed并勾，UnmappedNeedsEvidence，关联[I003](../../issues/m01-av/M01-AV-I003.md)，未穷尽派生寿命或大类。[B027](M01-B027.md)已独立交付M003 Init并勾，空成功基体与候选合并映射关联I003 NeedsEvidence。[B028](M01-B028.md)已独立交付M004 Cancel并勾，取消/处置协议关联I003 NeedsEvidence。[B029](M01-B029.md)独立交付M005 IsAnOwner并勾，IUnknown身份与owner取消映射沿用I003 NeedsEvidence；已纠正两清单陈旧续接。[B030](M01-B030.md)独立交付M006 Initialize并勾，NeedsEvidence(mapping)/NoneRecorded，初始化失败及双分支支持门未勾。[B031](M01-B031.md)独立交付M007 FinalShutdown并勾，CandidateMapped/Issue I003 NeedsEvidence，清槽后释放/线程退出与宿主接入未闭包。[B032](M01-B032.md) / M008 CreateApartmentThread与[B033](M01-B033.md) / M009 CreateEventThread已独立交付并勾，本次先回读两报告及方法行/框，补齐I003及本索引；未重复计审。[B034](M01-B034.md)独立交付M010 CreateStateThread，CandidateMapped / Issue I003 NeedsEvidence，已同步方法框/行及问题证据。[B035](M01-B035.md)独立交付M011 QueryInterface，UnmappedNeedsEvidence / I003 NeedsEvidence，已同步方法框/行。[B036](M01-B036.md)独立交付M012 AddRef，NeedsEvidence(mapping) / I003 NeedsEvidence，旧计数返回与独立入口待证，已同步方法框/行。[B037](M01-B037.md)独立交付M013 Release，CandidateMapped / I003 NeedsEvidence，归零清槽/等待及拆分回收待证，已同步方法框/行。

[B038](M01-B038.md)已独立交付M014 AddItem，先回读B037及39/D03 13/36基线，完整核读原候选方法与必要调度/关闭上下文；去重/重排队/引用和唯一所有权差异关联I003 NeedsEvidence，报告先落盘后勾框并同步方法行。本批仅1方法，上下文未扩审。[B039](M01-B039.md)独立交付M015 ReleaseItem：原解链未清queued、锁外释放及与消费竞争已核，候选按项移除映射UnmappedNeedsEvidence，沿用I003；报告先写后勾并同步方法行/问题依据。[B040](M01-B040.md)独立交付M016 GetThreadId，CandidateMapped / NoneRecorded，核了Win32 ID、初始化发布及无锁getter边界，未关闭支持门。[B041](M01-B041.md)独立交付M017 CancelAllItemsWithOwner，筛选/临时链/未清queued、锁外Cancel/Release及调用者锁边界已核，NeedsEvidence(mapping) / I003 NeedsEvidence。[B042](M01-B042.md)独立交付M018构造，初始引用/句柄/空队列、外部锁/槽与候选字段资源/未启动Thread已核，CandidateMapped / I003 NeedsEvidence。本轮按真实顺序仅M015–M018四方法，各报告落盘后同步并回读。[B043](M01-B043.md)独立交付M019析构，原等待/关句柄与候选Release/finally拆分、自线程归零及余项处置闭包沿用I003 NeedsEvidence。[B044](M01-B044.md)独立交付M020 Init，事件/线程创建、成功时点与部分失败回收沿用I003 NeedsEvidence。[B045](M01-B045.md)独立交付M021 ThreadThunk，入口转换/状态通道/this寿命与ABI待证，沿用I003。[B046](M01-B046.md)独立交付M022 Thread，COM apartment/初始化通知、队列退出及异常失败证据已核，CandidateMapped / I003 NeedsEvidence，已勾并同步inventory。[B047](M01-B047.md)独立交付M023 ThreadLoop，消息泵/队列锁及重排队、等待失败/退出状态差异已核，CandidateMapped / I003 NeedsEvidence，已勾并同步inventory。[B048](M01-B048.md)已独立交付M024 WaitForInitialization，初始化等待/失败/发布竞争沿用I003 NeedsEvidence，已勾并同步inventory。[B049](M01-B049.md) / M025（M01-F061-M001）已独立Reviewed，完整注解签名、source/candidate及I003 NeedsEvidence见报告/公共宏证据；已同步方法勾选与inventory，不重复计审。[B050](M01-B050.md) / M026（M01-F061-M002）已独立交付数组new[]，Unmapped / Reviewed / I003 NeedsEvidence，已同步方法框/inventory。[B051](M01-B051.md) / M027（M01-F061-M003）已独立交付标量delete，Unmapped / Reviewed / I003 NeedsEvidence，已同步方法框/inventory。本批仅M025–M027三实体，各独立报告及方法框/行/索引逐项落盘回读；公共证据[d03-macro-evidence](d03-macro-evidence.md)，不新增问题、不修复、不运行。[B052](M01-B052.md)已独立交付M028（M01-F061-M004）数组delete[]，Unmapped / Reviewed / I003 NeedsEvidence；报告先落盘，已同步方法框/inventory并实际回读。[B053](M01-B053.md)独立交付M029（M01-F061-M005）placement new，补齐__bcount(cb)完整签名，外来缓冲清零/失败回收边界沿用I003 NeedsEvidence；已同步方法框/inventory并实际回读。[B054](M01-B054.md)独立交付M030（M01-F061-M006）placement delete，明确第二形参未使用、ProcessHeap释放非no-op，失败可达性/分配域仍I003 NeedsEvidence；已同步方法框/inventory。本批M028–M030共3实体各报告先落盘再同步回读，到此停止。续批已先补记[B054](M01-B054.md)的M030方法框/inventory/index/I003实际回读，一致且不重计。

[B055](M01-B055.md)独立交付M031（M01-F061-M007）标量new，完整注解签名及ProcessHeap/Mt分配域/失败传播待证，Unmapped / Reviewed / I003 NeedsEvidence；已同步方法框/inventory/I003。[B056](M01-B056.md) / M032（M01-F061-M008）报告、方法框及inventory已实读，补齐本索引和I003：数组new[]为Unmapped / Reviewed / I003 NeedsEvidence；本次仅补同步、不重复计审。M032补齐后已实际回读index/I003。[B057](M01-B057.md)独立交付M033（M01-F061-M009）标量delete：原宏/Free两配置包装、原标量delete消费与候选资源处置已核；Unmapped / Reviewed / I003 NeedsEvidence。报告先落盘后同步方法框/inventory/index/I003并实际回读。上一批仅收尾M032及独立交付M033。[B058](M01-B058.md)独立交付M034（M01-F061-M010）数组delete[]，ProcessHeap释放不等于元素析构或候选资源Dispose，Unmapped / Reviewed / I003 NeedsEvidence；先报告后同步方法框/inventory/index/I003。[B059](M01-B059.md) / M035（M01-F061-M011）报告、方法框及inventory已实读，本次补齐index/I003并逐文件回读，不重复计审；外来缓冲清零及失败配对映射Unmapped / Reviewed / I003 NeedsEvidence。[B060](M01-B060.md)独立交付M036（M01-F061-M012）placement delete：真实宏及Free两配置包装、候选已核；第二形参未使用，第一参数按ProcessHeap释放，非no-op；Unmapped / Reviewed / I003 NeedsEvidence。报告先落盘回读，已勾真实方法并同步inventory/index/I003、逐文件立即回读。本次唯一交付为M035补同步及M036新增计审，D03仅36个已知定义审完，不关闭完整性或父门。续批已实际交付[D03五声明支持处置](d03-declaration-support.md)：D001–D005各独立静态支持框已勾，纯虚Run消费者/五处派生定义另owner，四private用户声明禁复制/赋值非隐式生成或模板；方法Reviewed增量0，仍62/known62。D03-S001–S005及模块完整门未勾，具体CandidateOnly/宏WPP缺证留支持页和I003。下一唯一逻辑组：D04 / F037 mediaeventproxy.cpp、F038 mediaeventproxy.h，补未读头尾及嵌套EventItem完整签名/定义清单后拆1–5项有限批；待另派，本批不启动D04，不在宏配置无限打转。问题3：I001/I002/I003均NeedsEvidence，Confirmed0，NotImplemented0；不修复。D03五仅声明静态处置已完成；配置/WPP/SDK/ABI、包含者/派生生命周期与CandidateOnly完整闭包仍Unknown；D01/D02/D03/子域/M01父门均未完成，Stage3=GlobalLocked直到全部13模块第二阶段完成。x86/x64/托管=NotRun；revision/dirty/hash=Unknown，不称冻结或等价。当前进度只维护本索引及方法清单，不同步历史规划入口。

<a id="d01-existing-reports"></a>

| batchId | 原methodId | 方法 | 静态状态 | 问题 | 执行 |
|---|---|---|---|---|---|
| [M01-B001](M01-B001.md) | M01-F012-M001 | CompositionNotifier::CompositionNotifier(void) | SourceLocated / CandidateMapped / Reviewed / NoneRecorded | 生命周期关联I001，不重复计问题 | x86/x64 NotRun |
| [M01-B002](M01-B002.md) | M01-F012-M002 | CompositionNotifier::~CompositionNotifier(void) | SourceLocated / Unmapped / Reviewed / Issue | [M01-AV-I001](../../issues/m01-av/M01-AV-I001.md)：NeedsEvidence | x86/x64 NotRun |
| [M01-B003](M01-B003.md) | M01-F012-M003 | CompositionNotifier::Init(__in MediaInstance* pMediaInstance) | SourceLocated / CandidateMapped / Reviewed / Issue | [M01-AV-I001](../../issues/m01-av/M01-AV-I001.md)：NeedsEvidence，不重复计问题 | x86/x64 NotRun |
| [M01-B004](M01-B004.md) | M01-F012-M004 | CompositionNotifier::RegisterResource(__in CMilSlaveVideo* pCMilSlaveVideo) | SourceLocated / CandidateMapped / Reviewed / Issue | I001 NeedsEvidence，不重复计问题 | x86/x64 NotRun |
| [M01-B005](M01-B005.md) | M01-F012-M005 | CompositionNotifier::UnregisterResource(__in CMilSlaveVideo* pCMilSlaveVideo) | SourceLocated / CandidateMapped / Reviewed / Issue | I001 NeedsEvidence，不重复计问题 | x86/x64 NotRun |
| [M01-B006](M01-B006.md) | M01-F012-M006 | CompositionNotifier::NotifyComposition(void) | SourceLocated / CandidateMapped / Reviewed / Issue | I001 NeedsEvidence；锁/标记时序差异，不判等价 | x86/x64 NotRun |
| [M01-B007](M01-B007.md) | M01-F012-M007 | CompositionNotifier::InvalidateLastCompositionSampleTime(void) | SourceLocated / CandidateMapped / Reviewed / Issue | I001 NeedsEvidence；快照/锁及在途寿命合同待证 | x86/x64 NotRun |
| [M01-B008](M01-B008.md) | M01-F012-M008 | CompositionNotifier::NeedUIFrameUpdate(void) | SourceLocated / CandidateMapped / Reviewed / Issue | I001 NeedsEvidence；置位无独立已证违约，消费时点/真实接入待证 | x86/x64 NotRun |
| [M01-B009](M01-B009.md) | M01-F019-M001 | CEventProxyDescriptor::CEventProxyDescriptor() | SourceLocated / CandidateMapped / Reviewed / NoneRecorded | 无新增问题；ABI/配置/发布链支持待证见D02 | x86/x64 NotRun |
| [M01-B010](M01-B010.md) | M01-F019-M002 | CEventProxy::CEventProxy() | SourceLocated / CandidateMapped / Reviewed / Issue | [I002](../../issues/m01-av/M01-AV-I002.md) NeedsEvidence：跟踪初始化/支持映射 | x86/x64 NotRun |
| [M01-B011](M01-B011.md) | M01-F019-M003 | CEventProxy::~CEventProxy() | SourceLocated / NeedsEvidence(mapping) / Reviewed / Issue | [I002](../../issues/m01-av/M01-AV-I002.md) NeedsEvidence：关闭SEH/线程/持有合同 | x86/x64 NotRun |
| [M01-B012](M01-B012.md) | M01-F019-M004 | CEventProxy::Create(const CEventProxyDescriptor &epd, CEventProxy **ppEventProxy) | SourceLocated / CandidateMapped / Reviewed / Issue | [I002](../../issues/m01-av/M01-AV-I002.md) C项 NeedsEvidence：空参返回码/失败接管所有权合同 | x86/x64 NotRun |

| [M01-B013](M01-B013.md) | M01-F019-M005 | CEventProxy::RaiseEvent(BYTE *pb, ULONG cb) | SourceLocated / CandidateMapped / Reviewed / Issue | [I002 D项](../../issues/m01-av/M01-AV-I002.md) NeedsEvidence：回调并发/关闭/在途所有权；纠正未兑现勾选/回读 | x86/x64 NotRun |

| [M01-B014](M01-B014.md) | M01-F019-M006 | void CEventProxy::Shutdown(void) | SourceLocated / CandidateMapped / Reviewed / Issue | [I002 D项](../../issues/m01-av/M01-AV-I002.md) NeedsEvidence：关闭返回边界、重入及处置合同 | x86/x64 NotRun |

| [M01-B018](M01-B018.md) | M01-F019-M010 | HRESULT CEventProxy::Init(const CEventProxyDescriptor &epd) | SourceLocated / NeedsEvidence(mapping) / Reviewed / Issue | [I002 C项](../../issues/m01-av/M01-AV-I002.md) NeedsEvidence：字段接管/锁初始化/失败HRESULT与Dispose责任 | x86/x64 NotRun |
| [M01-B017](M01-B017.md) | M01-F019-M009 | HRESULT CEventProxy::QueryInterface(REFIID riid, void **ppvObject) | SourceLocated / CandidateMapped / Reviewed / Issue | [I002 F项](../../issues/m01-av/M01-AV-I002.md) NeedsEvidence：身份/引用/HRESULT合同 | x86/x64 NotRun |

- 累计及下一实体只维护于本索引首段；局部方法数不是M01全模块分母，方法详情见[清单](../../inventory/m01-av/methods-002.md)。
- D01 CompositionNotifier本组无AddRef真实定义，不伪造该方法；eventproxy的AddRef M01-F019-M007已由[B015](M01-B015.md)独立Reviewed，Issue I002 E项 NeedsEvidence，x86/x64 NotRun。D01 Init已在B003静态交付，B009不重复或扩审其他方法。
- 问题3个：I001/I002/[I003](../../issues/m01-av/M01-AV-I003.md)均NeedsEvidence，NeedsEvidence 3、Confirmed 0；NotImplemented 0；静态Reviewed不等于Equivalent/Passed。
- [B025](M01-B025.md) / M01-F060-M001：CStateThreadItem::CStateThreadItem(void)，SourceLocated / UnmappedNeedsEvidence / Reviewed / Issue I003；仅初始排队状态与候选唯一所有权映射待证，未认定可达缺陷；实际勾选见[methods-d03](../../checklists/m01-av/methods-d03.md)。
- B003已记录Init构造拆并/失败路径及原List默认空状态证据；完整失败清理/ABI暴露、最终Release线程与关闭排空、候选真实业务接入/发布/持有/注销链及资源可达性仍Unknown；详情见批记录/问题单。
- 本轮无终端、脚本、构建、测试、发布、运行、子委派、源码/expected修改或artifacts整理；托管=NotRun。
- B004先落盘既有结论并勾M004；B005已核身份删除、缺项、锁、节点/强引用释放与必要调用者切片并勾M005；两批均关联I001，生命周期仍待证。
- [B015](M01-B015.md) AddRef、[B016](M01-B016.md) Release、[B017](M01-B017.md) QueryInterface及[B018](M01-B018.md) Init各独立Reviewed；方法详情与finding见清单，不重复授权。
- [B019](M01-B019.md) / M01-F019-M011 ExceptionFilter：SourceLocated / Unmapped / Reviewed / Issue I002 B项 NeedsEvidence；x86/x64/托管NotRun。每方法落地同步后实际回读，不追认历史全量回读。
- [B020](M01-B020.md) / M01-F019-M012 Dispose：SourceLocated / Unmapped / Reviewed / Issue I002 B项 NeedsEvidence；x86/x64/托管NotRun。已补尾部索引及组页同步，不追认历史回读。
- [B021/M001](M01-B021-M001.md) / F020-M001 / D02 M013：标量new，SourceLocated / Unmapped / Reviewed / NoneRecorded；UnmappedNeedsEvidence，宏支持验收待证，x86/x64/托管NotRun。
- [B021/M002](M01-B021-M002.md) / F020-M002 / D02 M014：数组new[]，SourceLocated / Unmapped / Reviewed / NoneRecorded；UnmappedNeedsEvidence，宏支持验收待证，x86/x64/托管NotRun。
- [B022/M003](M01-B022-M003.md) / F020-M003 / D02 M015：标量delete，SourceLocated / Unmapped / Reviewed / NoneRecorded；UnmappedNeedsEvidence，支持验收待证，x86/x64/托管NotRun。
- [B026](M01-B026.md) / M01-F060-M002：CStateThreadItem::~CStateThreadItem(void)，SourceLocated / UnmappedNeedsEvidence / Reviewed / Issue I003；空基析构不承担取消/出队或指定销毁线程，候选Dispose为派生处置协议，寿命闭包仍待证。本批仅1方法，先写报告再勾；已实际回读B025补记、B026报告、methods-003方法行/续接、methods-d03实际框/支持门、checklist-002 D03段及I003，本索引更新后另行回读。问题仍3、Confirmed0；父门不勾，Stage3=GlobalLocked。
- 导航：[方法清单](../../inventory/m01-av/methods-001.md) · [计划](../../plans/m01-av/index.md) · [队列](../../plans/m01-av/queue.md)。
