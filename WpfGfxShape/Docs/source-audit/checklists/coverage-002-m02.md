# C14 Partial：M02 组/fileId 双向覆盖核对

[总索引](index.md) · [M01既有证据](coverage-001-m01.md)

## 范围与实际读取证据

本轮仅文档核对M02并落盘本记录与总索引；未子委派，未使用终端/脚本，未运行、构建、测试，未读取或修改源码，未核M03/M04或其他模块。
重新读取以下六页全部内容后逐组核对，不仅沿用前次未落盘结论：
- 清单[001](m02-composition/checklist-001.md)第1–108行、[002](m02-composition/checklist-002.md)第1–112行。
- 原queue [001](../plans/m02-composition/queue-001.md)第1–45行、[002](../plans/m02-composition/queue-002.md)第1–44行。
- inventory [files-001](../inventory/m02-composition/files-001.md)第1–60行（45个文件行）、[files-002](../inventory/m02-composition/files-002.md)第1–63行（46个文件行）。

结论：清单 ↔ queue 的51个组逐组同键、同子域、同fileId集合；inventory的91个fileId均能反向唯一归回原queue及清单稳定任务。稳定任务ID为 `M02-S2-<原组键>`，无重复任务ID、孤立组、缺失组、错组或多余/遗漏/重复fileId。两页分别25组/45文件、26组/46文件，合计51组/91文件。

## 逐组双向核对结果

fileId省略 `M02-` 前缀；每行集合是确切集合，不以范围外推组。页号同时指对应清单、queue及inventory页；“一致/唯一”表示正向清单→queue→inventory一致，反向该集合内每个inventory ID→原组→稳定任务唯一且一致。任务列加 `M02-S2-` 即完整稳定ID。

| 原组/任务后缀 | 子域 | 确切fileId集合 | 页 | 正向/反向结果 |
|---|---|---|---|---|
| Q01 | C | F001,F002 | 001 | 一致/唯一 |
| Q02 | A | F003 | 001 | 一致/唯一 |
| Q03 | A | F004,F005 | 001 | 一致/唯一 |
| Q04 | A | F006,F007 | 001 | 一致/唯一 |
| Q05 | C | F008,F009 | 001 | 一致/唯一 |
| Q06 | A | F010,F011 | 001 | 一致/唯一 |
| Q07 | F | F012 | 001 | 一致/唯一 |
| Q08 | B | F013,F014 | 001 | 一致/唯一 |
| Q09 | A | F015,F016 | 001 | 一致/唯一 |
| Q10 | A | F017,F018 | 001 | 一致/唯一 |
| Q11 | B | F019,F020 | 001 | 一致/唯一 |
| Q12 | C | F021,F022 | 001 | 一致/唯一 |
| Q13 | D | F023,F024 | 001 | 一致/唯一 |
| Q14 | C | F025,F026 | 001 | 一致/唯一 |
| Q15 | E | F027 | 001 | 一致/唯一 |
| Q16 | E | F028,F029 | 001 | 一致/唯一 |
| Q17 | D | F030 | 001 | 一致/唯一 |
| Q18 | F | F031,F032 | 001 | 一致/唯一 |
| Q19 | E | F033,F034 | 001 | 一致/唯一 |
| Q20 | C | F035,F036 | 001 | 一致/唯一 |
| Q21 | A | F037,F038 | 001 | 一致/唯一 |
| Q22 | A | F039,F040 | 001 | 一致/唯一 |
| Q23 | A | F041,F042 | 001 | 一致/唯一 |
| Q24 | D | F043,F044 | 001 | 一致/唯一 |
| Q25 | C | F045 | 001 | 一致/唯一 |
| Q26 | B | F046,F047 | 002 | 一致/唯一 |
| Q27 | B | F048,F049 | 002 | 一致/唯一 |
| Q28 | B | F050,F051 | 002 | 一致/唯一 |
| Q29 | F | F052,F053 | 002 | 一致/唯一 |
| Q30 | C | F054,F055 | 002 | 一致/唯一 |
| Q31 | C | F056,F057 | 002 | 一致/唯一 |
| Q32 | D | F058,F059 | 002 | 一致/唯一 |
| Q33 | C | F060,F061 | 002 | 一致/唯一 |
| Q34 | C | F062,F063 | 002 | 一致/唯一 |
| Q35 | D | F064,F065 | 002 | 一致/唯一 |
| Q36 | D | F066,F067 | 002 | 一致/唯一 |
| Q37 | E | F068,F069 | 002 | 一致/唯一 |
| Q38 | A | F070,F071 | 002 | 一致/唯一 |
| Q39 | B | F072,F073 | 002 | 一致/唯一 |
| Q40 | F | F074 | 002 | 一致/唯一 |
| Q41 | B | F075,F076 | 002 | 一致/唯一 |
| Q42 | A | F077,F078 | 002 | 一致/唯一 |
| Q43 | A | F079,F080 | 002 | 一致/唯一 |
| Q44 | F | F081 | 002 | 一致/唯一 |
| Q45 | F | F082 | 002 | 一致/唯一 |
| Q46 | F | F083 | 002 | 一致/唯一 |
| Q47 | E | F084,F085 | 002 | 一致/唯一 |
| Q48 | E | F086,F087 | 002 | 一致/唯一 |
| Q49 | E | F088,F089 | 002 | 一致/唯一 |
| Q50 | D | F090 | 002 | 一致/唯一 |
| Q51 | C | F091 | 002 | 一致/唯一 |

反向按inventory行序核读F001–F045及F046–F091，各ID在上表恰出现一次；清单与queue的集合并集均等于这91个ID。001页20对+5单=45文件，单组Q02/Q07/Q15/Q17/Q25；002页20对+6单=46文件，单组Q40/Q44/Q45/Q46/Q50/Q51。无跨页重复或缺口。以上逐组表同时保留原子域，不新增或改变分母。

## C14 组/fileId 快照的边界与当时状态（历史，不作当前调度）

- 本记录仅证明既有文档之间组/fileId覆盖；不证明物理目录现状，不重新执行目录枚举，不核源码内容或方法语义。
- Q15的inl包含位置、case所属方法及去重未展开；Q16生成头可执行析构及定义位置未展开；Q17物理owner保留M02，不转其他模块。
- Q07/Q18/Q29/Q40/Q44/Q45/Q46等配置、全局、PCH、数据、聚合、布局支持项仅确认有唯一组，不据扩展名认定零方法；Generated/Build/Data仍在91文件分母中。Q51模板/内联仍待签名展开。
- 所有组仍PendingExpansion / NotReviewed；方法分母Unknown / MethodInventoryIncomplete。未新增方法页、review或审查勾选，未完成支持处置、候选映射、调用链或issues全链核对。
- x86/x64/托管仍NotRun，模块验收未完成，Stage3=GlobalLocked。M01-B004不启动。
- C14仍Partial：沿用M01既有51组/85文件证据，加本轮M02的51组/91文件，累计102组/176文件。其余11模块874组/1180文件及root全局双向核对未执行；976组/1356文件仅是既有清单创建累计，不是审查完成数。

## 阶段二模块级对账续账

[模块门](m02-composition/index.md#m02-module-reconciliation) · [唯一调度](../reviews/m01-av/index.md#stage2-evidence-blocker) · [验收规则](rules.md#模块与全局完成门)

按 Q01→Q51 取连续有限批，默认一组一批；大组按物理文件或已有分册/批锚切片，整组累齐并反查后才计组。复用本账及原组证据账，不为小批建文件。逐项记录文件路径及 owner、原组及稳定任务、文件/限定类型/完整签名/分支键（宏实例按调用点）、支持片、review 键及待证/问题回边；分别报告各边两侧差集、重复/跨组归属和正式剩余。反查限实际读取与标明的检索范围；只从登记汇总不能证明无漏。组内零差不外推模块，跨组键、共享定义、CandidateOnly 与全模块 review/issues 反向扫尾另核。历史 C14 组/fileId 核对不代替本续账。

### Q01 · F001/F002

- 物理与任务：inventory 001:13–14 的 `alphamaskwrapper.cpp` / `alphamaskwrapper.h`（均 NE，原根见 inventory）↔ queue 001:12 `Q01/C/{F001,F002}` ↔ [M02-S2-Q01](m02-composition/checklist-001.md#q01-expansion-next)。原组回到同两路径，方法页也回连原登记、queue 与任务。inventory 两条用途仍写「待核」，不是漏组或正式处置。
- [签名/支持页](m02-composition/methods-q01.md) ↔ [原组证据账](../reviews/m02-composition/q01-alpha-mask.md)全文正反核：B01=F001:M001/M002；B02=F001:M003；B03=F001:M008；B04=F001:M004/M005/M006/M007、F002:M007；B05=F002:M001/M002/M003/M004；B06=F002:M005/M006。F002:M001–M006 是同一宏调用点六个不同签名；配对声明、共享模板、Q30/B08 消费都不增键。S01→F001 编译/计量，S02→F002 声明/布局/堆；两个证据锚均回到本组签名及支持页。无独立分支键见于该范围的现有登记，不外推未登记源码。
- **有限覆盖差集：** inventory↔queue↔checklist 的两侧均空；上述 15 个登记签名与 B01–B06 之间及两支持片与 S01/S02 之间，两侧均空、无局部重复或未分派。反向文件名 `q01` 与 review 正文 `M02-S2-Q01|F00[12]:M00` 检索落到同账；issues 目录按组/文件 ID、类型或物理名未命中。未见本组正式问题引用或对应孤立问题；这是有边界的检索，不证明无缺陷或全模块无孤立条目。
- **正式剩余：** owner M02/C/Q01；B01–B04 跨帧内外界、刷引用与同对象替换、工厂 OOM 输出待证；B05/B06、S01/S02 实际包含/计量、堆绑定、构造失败与双架构布局待证。候选图层临时蒙版与边界栈只是已定位近邻；下一动作是补实际持有者/调用边、失败路径和配置/布局反证，不能由近邻断定等价或缺实现。局部 Reviewed/支持证据已交付 ≠ 静态取证穷尽；正式支持、映射和处置决定都未完成，不勾正式门。

<a id="m02-q02-branch-reconciliation"></a>

### Q02 · F003

- 物理与任务：inventory 001:15 的 `apifunc.cpp`（NE，owner M02）↔ queue 001:13 `Q02/A/{F003}` ↔ [M02-S2-Q02](m02-composition/checklist-001.md#q02-expansion-next)；inventory 经签名页局部对账回本组，方法页反链任务、queue、物理登记。两侧文件/组差集均空。
- [签名/支持页](m02-composition/methods-q02.md) ↔ [证据账](../reviews/m02-composition/q02-flat-api.md)：同属 F003。逐锚 B01→M001；B02→M002–004；B03→M005–006；B04–B07 分别→M007、008、009、010；B08→M011–013；B09–B12 分别→M014、015、016、017；B13→M018–019；B14→M020–021；B15→M022；B16→M023–025；B17–B20 分别→M026、027、028、029；B21→M030–031；B22–B29 分别→M032、033、034、035、036、037、038、039。S01→PCH/导出/调用者/配置，S02→计量/仪表全局/生成协议；均回到同一签名页，不增键。
- **有限覆盖差集：** 39 已登记签名↔29 证据批、2 支持片↔S01/S02 双向差集空，无局部重复或未分派登记键。review 正文按 `M02-S2-Q02|(?:M02-)?F003[:-]M0` 反查仅本账；物理名另命中其他组调用证据（如 Q03/F004:M025），不是本组定义报告；issues 目录按组/文件 ID 或物理名未命中，未见本组正式问题引用。Q51 是历史调度，不是续接。
- **限定分支登记差项已关闭：** [静态四键](m02-composition/methods-q02.md#q02-player-branches) ↔ [B22](../reviews/m02-composition/q02-flat-api.md#q02-b22)/[B23](../reviews/m02-composition/q02-flat-api.md#q02-b23) 逐键互链。F003:802–853 的两个定义各登记 `ORDINARY` 和 `PRERELEASE`，四键仅计分支，不增定义、Reviewed、CandidateOnly、Confirmed 或 NotImplemented。差集为空只限该四键，不外推 M039 或全模块。
- **实际配置与绑定差项仍开放：** [项目/宏声明](../reviews/m02-composition/q02-flat-api.md#q02-player-config)未启用 `PRERELEASE`，无覆盖时 Win32/x64 的 Debug/Release 路径均为普通分支。Win32 和 x64 各自的实际有效宏、编译/链接归属、PE 导出、ABI 与行为未验收；候选只有普通分支的静态对照，预发布 callee/映射仍 `NeedsEvidence`。
- **B29 别名登记差项已关闭：** [F003:M039](../reviews/m02-composition/q02-flat-api.md#q02-b29) 仍为一个定义；`_M_AMD64` 只改变 intrinsic 调用名，两侧原型仅声明，归既有 S01 配置支持而非独立条件键。原定义、条件分支、支持片、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0；候选仅作静态对照。实际有效宏、编译器展开/链接、导出及 x86/x64 ABI 仍 `NeedsEvidence`，不作正式处置。
- **B29/S01 单一导出名文档差项已关闭：** [静态声明链](../reviews/m02-composition/q02-flat-api.md#q02-s01-b29-export) 上，UCE 项目引用、`.def` → `.i` → DLL 链接输入、`MilCore` → 同名 P/Invoke 均有源码回边；候选显式 `EntryPoint` 与原隐式名称仅为声明形式差。仅限 `GetNextPerfElementId`，不重计定义、支持片或 Reviewed。实际生成/符号、PE 导出、模块解析和 x86/x64 ABI 仍 `NeedsEvidence`，不作正式处置。
- **B29/S01 直接消费者已静态落账：** [PerfService 调用点及判据](../reviews/m02-composition/q02-flat-api.md#q02-s01-b29-consumer)区分表取值工厂、缓存命中、ETW 与程序集 ID；仅关闭直接用途的文档取证，实际并发、ETW、加载及 ABI 仍待验收。不增定义、分支、支持片、Reviewed、CandidateOnly、Confirmed 或 NotImplemented。
- **B27/B28 缓冲所有权已静态落账：** [取得、拷贝、缺省/失败及配对释放判据](../reviews/m02-composition/q02-flat-api.md#q02-glyph-buffer-contract)。托管拷贝前后异常的释放路径不同；实际触发、堆与引用余额、候选 sink 寿命、模块绑定及 ABI 仍待证。不增既有定义、分支、支持片或审查/问题计数；Q02、A、M02 与全局正式门保持未勾。
- **B25 瓦片画刷映射已静态落账：** [组账判据](../reviews/m02-composition/q02-flat-api.md#q02-b25-mapping-contract) ↔ [组待证](m02-composition/methods-q02.md#q02-b25-mapping-disposition)。实际导出/加载、双架构 ABI 和布局、退化/非有限值及舍入输出仍待证；不新增定义、支持片、Reviewed 或问题计数，不关闭正式门。
- **Q02 正式剩余（owner M02/A/Q02）：** ① 公共配置与互操作（S01）：有效宏、生成/链接、PE 导出、模块解析及双架构调用/布局；B22/B23 另留预发布 callee、候选映射。② 通道与调度（B01–B16、B20–B21、B24）：版本/错误码、身份和线程、失败输出、队列、锁域与失败传播。③ 对象与协议（B17–B19、S02）：引用/持有期、媒体与位图包偏移和长度、生成分派及运输引用。④ 专用合同（B25–B29）：矩阵/空输出，仪表位与呈现通知，字形序列及缓冲所有权，元素 ID 并发、ETW 和加载边界。可静态补的调用/所有权边与反证先补；实机证据另行授权。以上未宣告静态取证穷尽，不作正式静态交付处置。

### Q03 · F004 切片

- inventory 001:16 `clientchannel.cpp`（NE、owner M02）↔ queue 001:14 `Q03/A/{F004,F005}` ↔ [M02-S2-Q03](m02-composition/checklist-001.md#q03) ↔ [F004 签名](m02-composition/methods-q03.md)。本批只核 F004；F005 在同组，未当作差项或已核文件。
- 正向独立已勾签名 M001–M015、M019–M025 各连同号报告；M016/M017/M018 三框共用 [录制项报告](../reviews/m02-composition/M02-F004-M016-M018.md)。反查 review 标题与报告内 `methods-q03.md#` 入链：22 单签名报告回到同号锚，组合报告回到三框共用锚，其他报告引用是交接/调用边，不另增定义。25 个 F005 配对声明仅回连 F004；现有登记无本地条件方法体，不重审源码。
- **切片差集：** 本切片文件归属、25 个签名↔23 证据报告两侧无缺或重复。issues 按 Q03/文件键及 `methods-q03.md` 检索无命中；待证有 [组账回边](m02-composition/methods-q03-f005.md#pending-evidence)，不外推无问题。跨组及 F005 支持/声明反向闭合尚未核。
- **正式剩余：** owner M02/A/Q03。现有报告保留初始化/销毁引用和事件寿命、资源表的句柄及失败输出、录制/提交容量与重试、通知/等待 ABI、线程时序等待证。继续按原报告及组账补实际配置、上下游绑定及失败反证；文件切片对账不等于静态穷尽或正式处置。

### Q03 · F005 切片及整组归并

- inventory 001:17 `clientchannel.h`（NE、owner M02）↔ queue 001:14 ↔ [Q03 组门](m02-composition/checklist-001.md#q03) ↔ [F005 页](m02-composition/methods-q03-f005.md)。同前切片合得 F004/F005 两文件。F005 的 25 个配对声明归 F004；M001–M006 与 M007–M008 按 F005:64/65 宏调用点分别登记，不重计外部模板/基类；M009–M016 属类内、M017–M018 属自由函数。S01 构建/包含、S02 计量、S03 预发布诊断、S04 宏/布局在同页具 producer/consumer 与限制，不是额外方法或正式支持处置。
- 18 个独立勾覆盖 M001–002、003–004、005、006、007、008、{009,010,015,016}、011–012、013–014、017–018，分别指向 10 份报告。反查 Q03/F005 标题及签名回链，分别回到 allocation、delete、placement、placement-delete、addref、release、channel-accessors、free-index、zombie-disconnect、channel-handle-conversion 锚；末三类多签名报告同样按独立勾而非文件数计。`CandidateOnly` 身份分配/线程筛选近邻单列，不增原键。
- **整组差集：** 两文件与组号双向无差；F004/F005 的已登记签名与 23+10 报告范围双向无差；S01–S04 都有文档路径，未见无归属物理片。共享配置、分支及候选去重仍需模块扫尾。issues 按 Q03/完整文件键检索未命中；以 [组待证页](m02-composition/methods-q03-f005.md#pending-evidence)承载剩余，不把既有报告的历史交接当作新任务。
- **正式剩余：** M02/A/Q03 保留包含、计量宏、诊断适用性及布局支持处置；候选身份与调用链只定位，F005 分配/引用宏、槽回收、广播、Zombie/Disconnect 等尚需核实际绑定、状态可达性、失败所有权与时序。结合 F004 上述剩余，贴原待证锚补证；无静态穷尽或正式处置决定。

### Q04 · F006/F007

- inventory 001:18–19 `clientchanneltables.cpp` / `clientchanneltables.h`（NE、owner M02）↔ queue 001:15 `Q04/A/{F006,F007}` ↔ [组门](m02-composition/checklist-001.md#q04) ↔ [签名/支持](m02-composition/methods-q04.md)。F006/M001–M008 各有独立勾及同号报告；反向按 review 标题和签名锚检索，八份报告逐一回到 `m001`–`m008` 及同一待证页。F007 八个配对声明只回 F006，零本地显式定义，不另起方法。
- **有限覆盖差集：** 两文件↔任务、八勾↔八报告两侧无差。四行支持分别归 F006（PCH/构建、方法体宏）与 F007（计量/常量、类型布局）；`ENTRY_RECORD` 归 M004 的方法体依赖，不增键；外部计量和服务端同名表不纳入。issues 按任务、文件键及类型/物理名未命中；以 [待证账](m02-composition/methods-q04.md#pending-evidence)保留八方法回边，未证明不存在其他问题。
- **正式剩余：** M02/A/Q04。实际宏配置、布局及通道身份/分区/资源表三套键的边界未处置；继续从同职责消费者补证失败输出、借用与锁外寿命、槽位回滚、flush 事件与注销竞合。仅定位候选，不认定穷尽或正式验收。

### Q05 · F008/F009

- inventory 001:20–21 `clipstack.cpp` / `clipstack.h`（NE、M02）↔ queue 001:16 `Q05/C/{F008,F009}` ↔ [组门](m02-composition/checklist-001.md#q05) ↔ [签名页](m02-composition/methods-q05.md)。复用[既有局部逐键表](../reviews/m02-composition/M02-Q05-static-evidence-reconciliation.md)，逐行核当前独立勾及同号报告标题：F008:M001–005、F009:M001–010，共 15 个；报告到签名的正文回链沿用局部逐键核读，不重审语义。F009 五条声明回 F008；三条模板转发按定义登记，外部实例不重计；登记 `default` 不覆盖外部诊断配置。
- **有限差集：** 文件、任务与登记签名↔15 个主报告无差。组框/签名页可达五份支持补证（PCH、F009 成员计量与堆、F008 矩形、Verify、HRESULT 宏）；另有 F008:M003 映射短账和组级汇总，均不是额外方法。issues 按任务、文件键、`clipstack` 无命中；Q25 仅依赖，不归 Q05。反查粒度为 review 标题、链接与局部对账，不证明覆盖所有源码或无孤立 issues。
- **正式剩余：** M02/C/Q05；[待证页](m02-composition/methods-q05.md#pending-evidence)保留目标配置/PCH/预处理、堆计量与故障复位、矩形边界与 ABI、诊断/HRESULT，以及 C6 原值入栈的同职责消费边。补证仍有限，无静态穷尽或正式决定。

### Q06 · F010/F011

- inventory 001:22–23 `cmdbatch.cpp` / `cmdbatch.h`（NE、M02）↔ queue 001:17 `Q06/A/{F010,F011}` ↔ [组门](m02-composition/checklist-001.md#q06) ↔ [签名页](m02-composition/methods-q06.md)。逐勾与 review 标题双核：F010:M001–005 五个各自入同号报告；F011 分别为 M001–002、003–004、005、006、007–009、010–011 六报告。F011 六运算符归宏调用点，五配对声明回 F010；纯虚 `SubmitBatch`、外部覆写、共享模板和计量初始化不增方法。
- **有限差集：** 两物理文件、任务、16 个独立勾↔11 份主报告在已核标题与链接粒度双向无差。四支持边复用[局部对账](../reviews/m02-composition/M02-Q06-support-evidence-reconciliation.md)：声明、包含构建、计量堆、常量类型布局；反向标题检索归这四报告、局部汇总及主报告。issues 按组键、文件键和物理名检索未命中；Q03/Q42 只作依赖，C2/C3 候选近邻不计原键。
- **正式剩余：** M02/A/Q06；[待证](m02-composition/methods-q06.md#pending-evidence)保留实际包含/条件、堆绑定和所有权、虚表与批次失败/拒收清理和通知、两架构 ABI/布局及逐方法候选绑定。局部报告分列可静态再查的入口及实际目标证据，不视为静态穷尽或正式处置。

### Q07 · F012

- inventory 001:24 `compatsettings.h`（NE、M02）↔ queue 001:18 `Q07/F/{F012}` ↔ [组门](m02-composition/checklist-001.md#q07) ↔ [签名/支持](m02-composition/methods-q07.md)。M001 独立勾↔构造报告↔`initialization-next`；M002/M003 两独立勾↔读写报告的 `m002`/`m003`↔`policy-accessors-batch`。三定义均登记 `default`；字段初值与 pragma 不另计。
- **有限差集：** 一文件、一个任务、三勾↔两报告在标题和实际锚回链粒度双向无差。支持保存在签名页（头内、包含/配置、原生生产消费、候选近邻），不需独立报告或新增方法。issues 按组键、文件键和物理/类型名无命中；Q08/Q45 仅依赖。
- **正式剩余：** M02/F/Q07；[配置/映射门](m02-composition/methods-q07.md#pending-evidence)保留管理器值成员与候选静态槽的重建/清零与作用域、命令写入及首消费/通知时序、跨分区可见性与两架构配置，已定位但未穷尽，不转正式处置。

### Q08 · F013 切片

- inventory 001:25 `composition.cpp`（NE、M02）↔ queue 001:19 `Q08/B/{F013,F014}` ↔ [组门](m02-composition/checklist-001.md#q08) ↔ [F013 签名](m02-composition/methods-q08-f013.md)。以[局部对账](../reviews/m02-composition/q08-static-reconciliation.md)作全行索引，本批反核 B01–B41 的 review 标题/归属，回读签名页首段及 B32–B41；未在本轮逐个重读 B01–B31 的签名正文或所有报告。
- **切片差集（报告索引粒度）：** B01–B41 均有报告入口；B33/F013:M013、B37/F013:M043 共用呈现短账的两个锚，其余批各一报告；B29、B30、B36、B39 各双键。反查标题及两呈现签名链，覆盖登记范围 M001–M045；issues 按组键、文件键、呈现签名无命中。F013 页首「27 已审/18 未审」与页尾、局部账及 inventory 的 45/45 不一致，是文档摘要差项，不是正式结论或新增未审键；待核对其余独立框后再同步。F014 不在本切片，不计整组。
- **正式剩余：** M02/B/Q08。F013 的 DBG/DEBUG/PRERELEASE、构建/PCH 及生成分发绑定需保留待证；F027/Q15 是生成片所有者，不能归 F013 或重复计数。B33/B37 已登记时序判据不等于行为验收；所有权、错误传播、重入与设备/呈现仍待证。

- **独立签名复核：** 逐批核 B01–B41 的 45 个独立勾及报告入链、回链。B01–B31 为 33 键，B32–B41 为 12 键；组合报告范围与各独立框相符。B33、B37 分别经呈现短账各自锚回到 `present-next`、`notify-present-listeners-next`。登记方法和对应报告范围双向无差。本轮仅修正 F013 当前页首为 45 Reviewed、0 未审；上述 27/18 差异记录及原历史快照保留。

### Q08 · F014 切片及整组归并

- inventory 001:26 `composition.h`（NE、M02）↔ queue 001:19 ↔ 组门 ↔ [独立签名页](m02-composition/methods-q08-f014.md)。19 个勾逐键与七份报告的标题及反向批锚核对：B42=M001–004，B43=M005–006，B44=M007–008，B45=M009–011，B46=M012，B47={M013,M014,M016}，B48={M015,M017,M018,M019}。八宏定义归 h:73/80 的调用点，11 个类内定义保留；配对声明归 F013，纯虚、基类及 DBG 字段不增键。
- **整组差集：** 两物理文件、64 个登记签名与 48 个报告批锚双向无差（B33/B37 共用一个报告文件）；F013 当前摘要差项已修。支持/候选证据回 [Q08 待证](m02-composition/methods-q08.md#pending-evidence)；限定 issues 检索未见正式条目。正式剩余含宏/计量、布局与虚槽、目标配置、生成分发及候选合同，未作穷尽或验收处置。

### Q09 · F015/F016

- inventory 001:27–28 `connection.cpp` / `connection.h` ↔ queue 001:20 `Q09/A/{F015,F016}` ↔ [组门](m02-composition/checklist-001.md#q09-expansion-next) ↔ [签名/支持](m02-composition/methods-q09.md)；[局部账](../reviews/m02-composition/q09-static-reconciliation.md)用于定位。逐框和回链核 B01–B03→F015:{001,003,004}；B04–B08→F016:{010–012,001–004,005–006,007–008,009}（按批分组）；B09–B16→F015:{007,006,009,{010,012},011,008,005,002}。24 个独立勾与 16 个主报告同键，标题和签名锚均相合，无登记差项。
- 九宏实例按 F016 调用点归属，配对声明、基类及宏来源不增键；`OnVersionReplyNotification` 保留声明待证，不判缺实现。issues 按任务、文件键与声明名无命中。M02/A/Q09 [正式待证](m02-composition/methods-q09.md#pending-evidence)含实际编译/PCH、计量/ABI/布局、通道发布、失败回收、事件与末引用生命周期及候选绑定，未穷尽；不扩 Q27。

### Q10 · F017/F018

- inventory 001:29–30 `connectioncontext.cpp` / `connectioncontext.h` ↔ queue 001:21 ↔ [Q10 组门](m02-composition/checklist-001.md#q10-expansion-next) ↔ [签名/支持](m02-composition/methods-q10.md)；[局部账](../reviews/m02-composition/q10-static-reconciliation.md)作索引。逐勾、报告标题与回链：B01→F017:M001；B02–B05→F018:{001–004,005–006,007–008,009}；B06–B16→F017:{{004,014},013,005,007,{009,015},011,003,010,008,012,{006,002}}。24 键、16 报告批双向无差。F018 九宏按本地调用点，配对声明和共享宏/类不重计。
- issues 按任务、文件键及类型名无命中。M02/A/Q10 [待证](m02-composition/methods-q10.md#pending-evidence)保留实际 PCH/计量、布局和诊断，释放/关闭补偿、回告与事件保活、候选绑定；Q28/Q41 仍只是依赖，未作正式处置。

### Q11 · F019/F020

- inventory 001:31–32 `crossthreadcomposition.cpp` / `.h` ↔ queue 001:22 `Q11/B/{F019,F020}` ↔ [组门](m02-composition/checklist-001.md#q11-expansion-next) ↔ [签名/支持](m02-composition/methods-q11.md)；[局部账](../reviews/m02-composition/q11-static-reconciliation.md)仅作索引。独立勾和报告回锚：B01–02→F019:{001,003}；B03–05→F020:{001–004,005–006,007–008}；B06–18→F019:{004,005,006,011,013,007,008,010,012,009,002,014,015}（均为 M 后缀）。23 键↔18 批双向无差；八宏实例按 F020 调用点归属，配对声明、基类及宏来源不增键。
- issues 按任务、文件键及类型名未命中。M02/B/Q11 [正式待证](m02-composition/methods-q11.md#pending-evidence)保留有效构建/PCH、日志及计量、SLIST/媒体字段与 ABI、拒收唤醒、排空及回告寿命、统计时基及候选绑定；未作穷尽或正式处置。

### Q12 · F021/F022

- inventory 001:33–34 `dirtyregion.cpp` / `.h` ↔ queue 001:23 ↔ [Q12 组门](m02-composition/checklist-001.md#q12-expansion-next) ↔ [签名/支持](m02-composition/methods-q12.md)。[局部账](../reviews/m02-composition/q12-static-reconciliation.md)定位后逐框、逐报告回锚：B01–04→F021:M005、F021:M008、F022:M004–007、F022:M008–009；B05→F021:M015–016+F022:M001–002；B06→F021:M007+F022:M003；B07→F021:M001/M010/M011+F022:M010；B08–14→F021:{009,013,012,014,003–004,002,006}。两文件、26 勾↔14 批无登记差项；两个 Inflate 重载分别计，F022:M002 明记 `DBG==1`，六个宏实例归 h:118，配对声明、共享宏不重计。
- issues 按任务、文件键及类型未命中。M02/C/Q12 [待证](m02-composition/methods-q12.md#pending-evidence)保留生效 PCH/计量/浮点与双架构布局、诊断分支、退化/合并阈值、结果借用及统计时序和候选消费，未作正式处置。

### Q13 · F023/F024

- inventory 001:35–36 `DpiProvider.cpp` / `DpiProvider.h` ↔ queue 001:24 ↔ [Q13 组门](m02-composition/checklist-001.md#q13-expansion-next) ↔ [签名/支持](m02-composition/methods-q13.md)。以[局部账](../reviews/m02-composition/q13-static-reconciliation.md)定位，逐勾比对四份报告回锚：B01→F024:M001/M002；B02→F023:M002/M004；B03→F023:M001；B04→F023:M003/M005。七键双向无差，纯虚/配对声明、接口/类头宏及 V2 常量不增键。
- issues 按任务及文件键未命中。[M02/D/Q13 待证](m02-composition/methods-q13.md#pending-evidence)保留物理大小写与项目项差异、实际 PCH/SDK、双架构虚槽/出参/布局、控制 IUnknown 寿命、比例与感知传播及候选映射；Q24/M09 不扩，未正式处置。

### Q14 · 生命周期分册 B01–B24

- inventory 001:37–38 `drawingcontext.cpp` / `.h` ↔ queue 001:25 ↔ [组门](m02-composition/checklist-001.md#q14-expansion-next) ↔ [Q14 总账](m02-composition/methods-q14.md)。以[局部账](../reviews/m02-composition/q14-static-reconciliation.md)导航，逐行核[分册](m02-composition/methods-q14-lifecycle.md)独立勾，并反查 24 份报告的分册锚：B01–14→F025:{001,002,003,009,010,011,004,005,006,007,008,012,013,014}；B15/16→F026:M001–004/M005–006；B17–24→F026:M007–014。28 个登记键↔24 批无文档差项；六宏按 F026:h186 调用点、不重计模板；配对声明及条件实参留原行，非已证实际布局。
- [Q14 组待证](m02-composition/methods-q14.md#pending-evidence)不关闭；本切片只核报告回锚，不宣告静态穷尽。绘制 B25–B72、遍历 B73–B97 和 Q14 issues 反查仍待核，不计整组。

### Q14 · 绘制分册 B25–B72

- [绘制分册](m02-composition/methods-q14-drawing.md)第 7–54 行逐键核对：B25–B72 与 F025:M015–M062 同序一一对应（批号减 10 为方法序号）。逐行确认独立勾、同号报告文件及报告第 3 行回到该行锚，48 键↔48 报告双向无差。M021 为自由函数；DrawBitmap、DrawDrawing 和栈操作重载按各自签名，不按名称合并。B64/B65 条件诊断或实参仍为已登记边界，不证实际配置。
- 正式待证保留在 Q14 总账；本切片不含 B73–B97 或组级 issues 反查。

### Q14 · 遍历分册 B73–B97 及整组归并

- [遍历分册](m02-composition/methods-q14-render.md)第 7–31 行逐键核：B73–B97→F025:M063–M087 同序；25 个独立勾、同号报告及报告第 3 行回锚均相合。B73/76–78/87 的条件或实参按现有行保留，B93 媒体门为运行条件；不外推有效配置。
- 三册集合无交叠：F025:M001–M087、F026:M001–M014，101 键↔97 批无登记差项；两物理键一致。issues 按组键、文件键与 `CDrawingContext` 未命中。M02/C/Q14 [正式待证](m02-composition/methods-q14.md#pending-evidence)保留构建配置、诊断/ABI、资源与借用寿命、效果/失败恢复和候选映射；不认定静态穷尽或正式处置。

### Q15 · F027 生成支持

- inventory 001:39 ↔ queue 001:26 ↔ [Q15 组门](m02-composition/checklist-001.md#q15-expansion-next) ↔ [支持清单](m02-composition/methods-q15.md)。逐片比对 63 个独立勾及同号报告回链：B01–B10 经同号独立入口，B11–B30 回第一卷、B31–B45 回第二卷、B46–B63 回第三卷同号锚；局部汇总不是第 64 片。按已登记支持片及回链无差；B02/B03 是物理末段，不能按批号推定行序。
- owner M02/E/Q15，F027 保留在物理分母；case 是 Q08/F013:M005 的包含体，处理器及生成器定义不迁入，独立方法增量 0。issues 按任务、文件键及物理名未命中。正式待证保留生成输入/产物及实际包含、Win32/x64 `DEBUG`、解码、候选 handler 绑定、完成与资源寿命、错误/ABI；文件有审查路径不等于正式支持处置。
- <a id="m02-q15-b03-reconciliation"></a>[B03 变长更新合同](../reviews/m02-composition/q15-b01-transport.md#q15-b03-update-contract)已静态补证；[B03 验收待证](m02-composition/methods-q15.md#q15-b03-pending)保留实际产物/入口、HRESULT、状态、通知与消费。Q15 仍为 63 个既有支持片、独立方法 0，不重计 Q08/Q14；正式门不变，四格 NotRun，Stage3GlobalLocked。

- <a id="m02-q15-b63-reconciliation"></a>[B63 依赖替换合同](../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b63-replacement-contract) ↔ [B63 验收待证](m02-composition/methods-q15.md#q15-b63-pending)。只补既有支持片合同；实际绑定、订阅/引用、通知和消费仍待证，与 B03 共用生产绑定取证，不重计定义/Reviewed 或改正式门。

### Q16 · F028/F029

- inventory 001:40–41 ↔ queue 001:27 ↔ [组门](m02-composition/checklist-001.md#q16-expansion-next) ↔ [签名页](m02-composition/methods-q16.md) ↔ [工厂报告](../reviews/m02-composition/q16-resource-factory.md)。B01 为 F028:M001 `Create`，B02 为 F029:M001 私有虚析构；两勾各至同号锚，B01 由报告标题与页首签名页链接回连，B02 有直接签名锚，局部对账回物理/队列。无登记差项；F029 的 `Create` 声明、生成器、构造器与消费者不增键。
- issues 按任务、文件和类型键未命中。M02/E/Q16 保留生成输入/产物及 PCH、实际枚举/ABI、析构虚槽、分配失败与外层清理及所有权待证；无正式处置。

### Q17 · F030

- inventory 001:42 `geometry_api.cpp` ↔ queue 001:28 ↔ [组门](m02-composition/checklist-001.md#q17-expansion-next) ↔ [签名](m02-composition/methods-q17.md) ↔ [报告](../reviews/m02-composition/q17-geometry-bridge.md)。B01→M001/M002，B02–B13→M003–M014 同序；14 勾↔13 批无键遗漏。B11–B13 原有证据锚但无逐批签名回链，已仅补三处链接并复核。PCH、计量、回调 typedef 不增键，M04/M10 仅引用。
- issues 按组键/文件键未命中。实际导出、回调和结构/BOOL 布局、诊断和候选行为待证；修链接不等于验收。

### Q18 · F031/F032

- inventory 001:43–44 ↔ queue 001:29 ↔ [组门](m02-composition/checklist-001.md#q18-expansion-next) ↔ [签名](m02-composition/methods-q18.md) ↔ [报告](../reviews/m02-composition/q18-global-lifecycle.md)。B01→F031:M001，B02→M002，B03→M003/M004。四勾↔三报告锚；原仅页级回链，补三条直接链接并复核。F032 四配对声明及 extern 不增键，PCH/诊断、锁/计数/媒体指针与 PRERELEASE 开关留支持。
- 实际项目/PCH、负计数诊断及配置、全局对象起停与 ABI 仍待证；无正式处置。

### Q19 · F033/F034

- inventory 001:45–46 ↔ queue 001:30 ↔ [组门](m02-composition/checklist-001.md#q19-expansion-next) ↔ [签名](m02-composition/methods-q19.md) ↔ [报告](../reviews/m02-composition/q19-glyph-cache.md)。F033 B01–B08→{001/003,002,004,005,006/011,007,008,009/010}；F034 B09–B11→{001–004,005–006,007–008}。19 勾↔11 批无键遗漏；报告原仅回整页，补一行 B01–B11 直接签名索引并回读。F034 六宏归 h:27；配对声明、计量/PCH 和 typedef 不增键。
- Q18/Q19 issues 按组键、文件键及字形缓存类型无命中。Q19 保留实际 DBG/PCH 和堆计量、借用工厂、缓存/帧及回调寿命与候选绑定待证；未作正式处置。

### Q20 · F035/F036

- inventory 001:47–48 `graphwalker.cpp` / `.h` ↔ queue 001:31 ↔ [组门](m02-composition/checklist-001.md#q20-expansion-next) ↔ [签名](m02-composition/methods-q20.md) ↔ [报告](../reviews/m02-composition/q20-graph-walker.md)。F035 B01–B04→{001–004,005,006–007,008}；F036 B05–B08→{{001,002,011,012},003–006,007–008,009–010}。20 勾↔8 批无键遗漏；报告原仅回整页，补一行逐批签名索引并回读。F036 六宏归 h:143，纯虚/配对声明、栈模板及 PCH/计量不增键。
- issues 按组/文件键和 `CGraphWalker` 未命中。M02/C/Q20 保留 PCH/DBG、计量堆、借用节点/栈复用、回调及候选 ABI 待证，不作正式处置。

### Q21 · F037/F038

- inventory 001:49–50 `handletable.cpp` / `.h` ↔ queue 001:32 ↔ [组门](m02-composition/checklist-001.md#q21-expansion-next) ↔ [签名](m02-composition/methods-q21.md) ↔ [报告](../reviews/m02-composition/q21-handle-table.md)。B01→F037:M001/M002+F038:M001；B02–B07→F037:{003,004,005,006,007–009,010}；B08–B09→F038:{002–005,006–007}。17 勾↔9 批无键遗漏；报告原仅回整页，补一行直接索引并回读。F038 宏归 h:211，声明、计量/条目宏不增键。
- issues 按组键/文件键未命中；Q23 引用是底表依赖，不重计。M02/A/Q21 保留 DBG/NEVER、项目与计量堆、生效步长/类型布局、调用者寿命及候选绑定待证。

### Q22 · F039/F040

- inventory 001:51–52 `htmaster.cpp` / `.h` ↔ queue 001:33 ↔ [组门](m02-composition/checklist-001.md#q22-expansion-next) ↔ [签名](m02-composition/methods-q22.md) ↔ [报告](../reviews/m02-composition/q22-master-handles.md)。B01–B06→F039:{001–002,003,004,005,006,007}；B07–B08→F040:{001–004,005–006}。13 勾↔8 批无键遗漏；报告原仅回整页，补逐批直接索引并回读。F040 六宏归 h:36；配对声明、条目布局/回收链及 PCH/计量留支持，不增键。
- issues 按组键/文件键未命中。M02/A/Q22 保留锁与借用寿命、主从表及提交顺序、诊断、PCH/堆及双架构 ABI 待证，不作正式处置。

### Q23 · F041/F042

- inventory 001:53–54 `htslave.cpp` / `.h` ↔ queue 001:34 ↔ [组门](m02-composition/checklist-001.md#q23-expansion-next) ↔ [签名/支持](m02-composition/methods-q23.md) ↔ [报告](../reviews/m02-composition/q23-slave-handles.md)。B01–B10→F041:{{002,004,011},006,007,001,005,009,010,012,008,003}，B05 含 F042:M007；B11–B13→F042:{008–010,001–004,005–006}。另 S01→F041 包含/计量/跟踪、S02→F042 声明/布局/包含/计量；六宏归 h:34，不重复计源模板或配对声明。
- 22 勾↔13 批，2 支持片↔2 证据锚，无键遗漏。原报告页级回链补为一行逐批和逐片直链并回读。issues 按组/文件键未命中。M02/A/Q23 保留 PCH/布局、资源及循环链寿命、失效/清理、实际候选绑定待证，不作正式处置。

### Q24 · F043/F044

- inventory 001:55–56、queue 001:35 ↔ [组门](m02-composition/checklist-001.md#q24-expansion-next) ↔ [独立勾](m02-composition/methods-q24.md) ↔ [组账](../reviews/m02-composition/q24-hwnd-target.md)。B01–B15→F043:{001,008,009–010,011,012,013–014,016–017,018,019,020,015,021–022,003,004,023}；B16→F043:024+F044:012；B17–B19→F043:{005,006,{007,025,027,028}}；B20→F043:029+F044:010–011；B21→F043:002/026；B22–B24→F044:{007–009,001–004,005–006}。S01/S02 分属 F043/F044，不增方法。逐勾比对同号证据锚，41 键、24 批、2 支持片未见登记遗漏或重复。
- 报告反向可回整页、组门、队列和 inventory，但 B01–B24/S01–S02 未有逐项指向清单同号锚的直接链接；记录为文档粒度差项，未修，不把页级回边当逐锚直链。issues 按组键/文件键未命中。M02/D/Q24 保留目标配置、失效与呈现、ABI/所有权及候选映射待证。

### Q25 · F045

- inventory 001:57 `idrawingcontext.h` ↔ queue 001:36 ↔ [组门](m02-composition/checklist-001.md#q25-expansion-next) ↔ [签名/支持](m02-composition/methods-q25.md) ↔ [报告](../reviews/m02-composition/q25-drawing-interface.md)。B01↔F045:M001；S01↔九绘图声明，S02↔七栈声明与 ApplyRenderState。独立勾与三个同号证据锚相合；补三条直接回链并回读。17 纯虚声明及 Q14 覆盖不计本组方法。
- issues 按组键/文件键未命中；保留双架构虚槽、默认/两遍分派、资源栈与候选映射待证。

### Q26 · F046/F047

- inventory 002:9–10 `partition.cpp` / `.h` ↔ queue 002:10 ↔ [组门](m02-composition/checklist-002.md#q26-expansion-next) ↔ [签名/支持](m02-composition/methods-q26.md) ↔ [报告](../reviews/m02-composition/q26-partition.md)。B01→F047:M001–002，B02→M004–008，B03→M003/M009–012，B04→F046:M001–002；S01/S02 分属 F046/F047。14 勾、4 批及 2 支持片同号相合；原报告仅回整页，补六条直链并回读。当前签名页首「九个查询」与十个独立查询框及报告不符，仅改为「十个」，未改键或历史快照。
- issues 按组键/文件键未命中。枚举、纯虚、派生实现不重计。实际日志、状态与锁域、布局/虚槽及候选绑定仍待证。

### Q27 · F048/F049

- inventory 002:11–12 ↔ queue 002:11 ↔ [组门](m02-composition/checklist-002.md#q27-expansion-next) ↔ [签名/支持](m02-composition/methods-q27.md) ↔ [报告](../reviews/m02-composition/q27-partition-manager.md)。F048 按 B01–B21 依次为 {002,004,006,024,008,005,009,010–011,012–013,015,016,022,014,017,021,020,023,018,003/007,001,019}；F049 在 B06 为 M007–009，B22–24 依次 M010–012/M001–004/M005–006。36 勾与 24 同号证据锚相合，S01/S02 分属 F048/F049；日志、DBG/DBG_ANALYSIS 条件及 h:192 宏实例保留原归属。报告反向为页级，缺 B01–24/S01–02 直接回清单锚，登记未修，不算定义遗漏。
- issues 按组/文件键未命中。实际日志/布局、工作线程和分区状态/锁域、停机持有及候选映射待证；正式门不动。

### Q28 · F050/F051

- inventory 002:13–14 ↔ queue 002:12 ↔ [组门](m02-composition/checklist-002.md#q28-expansion-next) ↔ [签名/支持](m02-composition/methods-q28.md) ↔ [报告](../reviews/m02-composition/q28-partition-thread.md)。B01–B07→F050:{002,004,001,007,005,006,003}，另 B01→F051:M007，B07→M008–011，B08→M001–004，B09→M005–006。18 勾、9 个证据锚相合；S01→F050 编译/FPU/分派，S02→F051 布局/所有权。仅页级返回清单，B01–09/S01–02 直链差项登记未修。禁止复制的两条声明与 Q27 管理器不计入。
- issues 按组/文件键未命中。线程/句柄寿命、启动失败和退出、FPU/虚槽与候选调度仍待验收。

### Q29 · F052/F053

- inventory 002:15–16 ↔ queue 002:13 ↔ [组门](m02-composition/checklist-002.md#q29-expansion-next) ↔ [支持勾](m02-composition/methods-q29.md) ↔ [报告](../reviews/m02-composition/q29-uce-pch.md)。S01↔F052 生产单元；S02/S03↔F053:20–75/77–91。三勾与证据同号锚相合，报告仅页级回链，三处直链差项登记未修。零本地定义来自已登记包含/对象式宏与条件边界，不移入 SDK 或聚合头定义。
- issues 按组/文件键未命中。有效 PCH 创建/使用、SDK 宏与包含顺序、实际架构配置及候选支持正式处置仍待证。

### Q30 · F054/F055

- inventory 002:17–18 ↔ queue 002:14 ↔ [组门](m02-composition/checklist-002.md#q30-expansion-next) ↔ [签名/支持](m02-composition/methods-q30.md) ↔ [报告](../reviews/m02-composition/q30-precompute.md)。B01–B14→F054:{002–003,001,004,005,006,007–008,009,010,011,012,013,014,015,016}；F055 分属 B14:M009–011、B15:M007/M008/M012–014、B16:M001–004、B17:M005–006。30 勾、17 批及 S01/S02 与报告同号锚相合；反向页级回链仍缺逐锚直链，登记未修。共享宏、布局和配对声明不增键。
- issues 按组/文件键未命中。保留实际配置/诊断、脏区与滚动/缓存时序、借用寿命、ABI 和候选绑定待证；Q01 的遮罩历史消费不重计。

### Q31 · F056/F057

- inventory 002:19–20 ↔ queue 002:15 ↔ [组门](m02-composition/checklist-002.md#q31-expansion-next) ↔ [签名/支持](m02-composition/methods-q31.md) ↔ [报告](../reviews/m02-composition/q31-prerender3d.md)。B01→F057:M001+F056:M003，B02/B03→F056:M001/M002，B04→F057:M008–009，B05/B06→F056:M004/M005，B07/B08→F057:M002–005/M006–007。14 勾、8 批和 S01/S02 与同号锚相合；仅页级返回清单，逐锚直链差项登记未修。宏实例归 h:41，三个 Compute 签名不合并；Q14/Q20/M03 只是依赖。
- issues 按组/文件键未命中。实际遍历和灯光/裁剪平面、矩阵/输出状态、堆和布局/ABI、候选绑定待证，未正式处置。

### Q32 · F058/F059

- inventory 002:21–22 ↔ queue 002:16 ↔ [组门](m02-composition/checklist-002.md#q32-expansion-next) ↔ [签名/支持](m02-composition/methods-q32.md) ↔ [报告](../reviews/m02-composition/q32-print-target.md)。B01→F058:M001–002，B02→M005，B03→M003，B04→M004/M006+F059:M007，B05/B06→F059:M001–004/M005–006。13 勾及 S01/S02 均达同号证据锚；报告仅页级返回，八处逐锚直链差项保留。配对声明、DBG_ANALYSIS 实参、Q35 基类不另计。
- issues 按组/文件键未命中；保留实际配置、渲染目标引用及绘制/呈现分派、布局 ABI 和候选映射待证。

### Q33 · F060/F061

- inventory 002:23–24 ↔ queue 002:17 ↔ [组门](m02-composition/checklist-002.md#q33-expansion-next) ↔ [签名/支持](m02-composition/methods-q33.md) ↔ [报告](../reviews/m02-composition/q33-render3d.md)。B01→F061:M001+F060:M002，B02–B05→F060:{001,003,004,005}，B06/B07→F061:M002–005/M006–007。12 勾和 S01/S02 均达同号证据锚；报告仅页级回链，九处逐锚直链待补。DBG 归 Render，Q31 和 walker 仅依赖。
- issues 按组/文件键未命中；构建配置、矩阵和访问状态、堆/ABI、候选绑定维持待证。

### Q34 · F062/F063

- inventory 002:25–26 ↔ queue 002:18 ↔ [组门](m02-composition/checklist-002.md#q34-expansion-next) ↔ [签名/支持](m02-composition/methods-q34.md) ↔ [报告](../reviews/m02-composition/q34-content-bounds.md)。B01–B05→F062:{001–002,003,004,005,006}，B06/B07→F063:M001–004/M005–006。12 勾及 S01/S02 对应同号报告锚；反向仅回页，九处直链待补。宏实例归 h:43，条件诊断和配对声明不另计，Q14/Q30 仅依赖。
- issues 按组/文件键未命中。实际配置/DBG、边界分派和失败输出、堆与布局、候选绑定待证。

### Q35 · F064/F065

- inventory 002:27–28 ↔ queue 002:19 ↔ [组门](m02-composition/checklist-002.md#q35-expansion-next) ↔ [签名/支持](m02-composition/methods-q35.md) ↔ [报告](../reviews/m02-composition/q35-render-target.md)。B01–B04→F064:{001–002,003–004,005,006}；B05–B09→F065:{007–009,010–012,013–016,001–004,005–006}。22 勾与 S01/S02 均达同号报告锚；反向仅回页，十一处直链待补。纯虚声明及 Q24/Q32 覆盖不重计。
- issues 按组/文件键未命中。根与绘图上下文所有权、默认虚分派、实际堆/布局 ABI 及候选绑定待证。

### Q36 · F066/F067

- inventory 002:29–30 ↔ queue 002:20 ↔ [组门](m02-composition/checklist-002.md#q36-expansion-next) ↔ [签名/支持](m02-composition/methods-q36.md) ↔ [报告](../reviews/m02-composition/q36-target-manager.md)。B01–B23→F066:{001,003,017,018,002/005,006/007,009,010,013,011,004,014,024,025,012,008,015,016,019,020,021,022/023,026}；B24/B25→F067:M001–004/M005–006。32 独立勾与 25 批锚、S01/S02 与两文件支持对应；逆向页级回链，逐锚直链未补，不阻塞后续组。DBG 和共享模板不增键。
- issues 按组/文件键未命中。呈现与 DWM/GPU/VBlank 时序、引用/错误、配置与 ABI、候选映射仍待证。

### Q37 · F068/F069

- inventory 002:31–32 ↔ queue 002:21 ↔ [组门](m02-composition/checklist-002.md#q37-expansion-next) ↔ [签名/支持](m02-composition/methods-q37.md) ↔ [报告](../reviews/m02-composition/q37-resource-notifiers.md)。F068 的 B01/02/03/05/06/08/09/12→{001,002,003,006,007,005,004,008–009}；F069 的 B01/04/07/09/10/11/12/13→{001–003,008–009,010–011,012–014,015–017,018,019–020,004–007}。29 勾和 S01/S02 对应同号锚；逆向仅页级。模板与 COM 实例按本地键，位域、纯虚及 Q23 调用不增键。
- issues 按组/文件键未命中；通知、循环链/引用、布局与候选绑定保留待证。

### Q38 · F070/F071

- inventory 002:33–34 ↔ queue 002:22 ↔ [组门](m02-composition/checklist-002.md#q38-expansion-next) ↔ [签名/支持](m02-composition/methods-q38.md) ↔ [报告](../reviews/m02-composition/q38-graphics-stream.md)。B01→F070:M001，B02→M002–003；S01→F070 动态签名/临界区/仪表，S02→F071 配对声明和零定义。三勾与两支持片均有同号锚，逆向仅页级。OS 分支不新增定义。
- issues 按组/文件键未命中；实际 OS/导出、动态绑定与窗口合同、ABI 及候选映射待证。

### Q39 · F072/F073

- inventory 002:35–36 ↔ queue 002:23 ↔ [组门](m02-composition/checklist-002.md#q39-expansion-next) ↔ [签名/支持](m02-composition/methods-q39.md) ↔ [报告](../reviews/m02-composition/q39-same-thread.md)。B01–B05→F072:{001–002,003,004,005–006,007–010}；B06/B07→F073:M001–004/M005–006；S01/S02 分属 F072/F073。16 勾及两支持片对应同号证据锚，逆向仅页级。日志条件归 SubmitBatch，声明和基类不重计。
- issues 按组/文件键未命中。直接提交与停机钩子、实际日志/堆、ABI 和候选映射保留待证。

### Q40 · F074

- inventory 002:37 ↔ queue 002:24 ↔ [组门](m02-composition/checklist-002.md#q40-expansion-next) ↔ [支持勾](m02-composition/methods-q40.md) ↔ [报告](../reviews/m02-composition/q40-schedule-manifest.md)。S01/S02/S03 ↔ F074:1–91/92–204/206–350，同号证据锚相合；205 为空行。16 个 GUID 不计定义，零方法键。报告反向仅回支持页，缺三条逐片直链，登记未修。
- issues 按组/文件键未命中；实际提供器、历史解码、有效配置和候选映射待证。

### Q41 · F075/F076

- inventory 002:38–39 ↔ queue 002:25 ↔ [组门](m02-composition/checklist-002.md#q41-expansion-next) ↔ [签名/支持](m02-composition/methods-q41.md) ↔ [报告](../reviews/m02-composition/q41-schedule-manager.md)。B01–B11→F075:{007,008,009,012,010,011,013,014,015–017,001–004,005–006}；F076 在 B04/B12/B13 分别为 M007–008/M001–004/M005–006。25 勾、13 批、S01/S02（F075/F076）相合；两处分配实例分别归 cpp:30、h:65。报告仅有页级回链，缺 15 条逐批/片直链；inventory 保留 NE 待核旧描述且无方法页直链，均登记未修。
- issues 按组/文件键未命中；回绕、回调重入、锚寿命、唤醒接线、ABI/配置与候选映射待证。

### Q42 · F077/F078

- inventory 002:40–41 ↔ queue 002:26 ↔ [组门](m02-composition/checklist-002.md#q42-expansion-next) ↔ [签名/支持](m02-composition/methods-q42.md) ↔ [报告](../reviews/m02-composition/q42-server-channel.md)。B01–B06→F077:{002–003,001,004,005,006/009,007–008}；F078 在 B06–B09 依次为 M009、M007–008、M001–004、M005–006。18 勾、9 批及 S01/S02（F077/F078）相合；清零堆和引用覆盖分属 h:34/35，从表及共享模板不重计。报告反向仅页级；inventory 保留 NE 待核旧描述且无方法页直链，登记未修。
- issues 按组/文件键未命中；批所有权、事件/同步回包、借用、配置/ABI 和候选映射待证。

### Q43 · F079/F080

- inventory 002:42–43 ↔ queue 002:27 ↔ [组门](m02-composition/checklist-002.md#q43-expansion-next) ↔ [签名/支持](m02-composition/methods-q43.md) ↔ [报告](../reviews/m02-composition/q43-server-channel-table.md)。B01–B03→F079:{001–003,004/006/007,005}；F080 零定义，S01/S02 分属 F079/F080。7 勾、3 批、2 片与同号证据锚相合；Q21/Q42 及配对声明不重计。报告仅页级回链；inventory 保留 NE 待核旧描述且无方法页直链，登记未修。
- issues 按组/文件键未命中；借用、断链、布局/配置、候选映射待证。

### Q44 · F081

- inventory 002:44 ↔ queue 002:28 ↔ [组门](m02-composition/checklist-002.md#q44-expansion-next) ↔ [支持勾](m02-composition/methods-q44.md) ↔ [报告](../reviews/m02-composition/q44-uce-aggregate.md)。S01/S02 ↔ F081:1–55/57–95，同号证据锚相合；56 为空行，对象宏和包含不增键，零定义。报告缺两条逐片直链；inventory 保留 NE 待核旧描述且无支持页直链，登记未修。
- issues 按组/文件键未命中；生效包含、ABI/配置、候选映射待证。

### Q45 · F082

- inventory 002:45 ↔ queue 002:29 ↔ [组门](m02-composition/checklist-002.md#q45-expansion-next) ↔ [配置支持勾](m02-composition/methods-q45.md) ↔ [报告](../reviews/m02-composition/q45-uce-project.md)。同号 S01/S02 对应输出/导入和 PCH/编译项，零定义。[S01 组账](../reviews/m02-composition/q45-uce-project.md#q45-s01)已将第 1 行 XML 版本/编码声明归入既有 S01；清单与组账均为 1–41、98–99，原范围差集 {1} 归零，仅关闭该文档差项。S02 仍为 42–97，本批未复审。报告缺两条逐片反向直链、inventory 仅文本组键，均保留未修。
- issues 按组/文件键未命中。六组配置、静态库属性、导入顺序和工程引用属文本声明；有效平台匹配、解析后的导入、工具集及链接输入需实际配置，库来源/架构/ABI、最终链接及 [Q02/S01](../reviews/m02-composition/q02-flat-api.md#q02-s01) 实际导出/绑定需对应产物。PCH、候选映射仍待证；未求值。

### Q46 · F083

- inventory 002:46 ↔ queue 002:30 ↔ [组门](m02-composition/checklist-002.md#q46-expansion-next) ↔ [签名/支持](m02-composition/methods-q46.md) ↔ [报告](../reviews/m02-composition/q46-uce-types.md)。B01↔F083:M001（30–63），S01↔布局和消费支撑；两勾与同号证据锚相合。DBG_ANALYSIS 只分布局，隐式成员及 Q14 消费者不重计。报告仅页级回链；inventory 保留 NE 待核旧描述且无方法页直链，登记未修。
- issues 按组/文件键未命中；实际配置、布局、对象寿命及候选映射待证。

### Q47 · F084/F085

- inventory 002:47–48 ↔ queue 002:31 ↔ [组门](m02-composition/checklist-002.md#q47-expansion-next) ↔ [签名/支持](m02-composition/methods-q47.md) ↔ [报告](../reviews/m02-composition/q47-visual-cache.md)。B01–B15→F084:{001–002,005,003–004,007,006/012/013,011,008,009,010,014,018,015,016,017,019}；F085 在 B03/B07/B09/B16/B17 分别为 M007/M008/M009/M001–004/M005–006。28 勾及 S01/S02 与证据同号锚相合，DBG_ANALYSIS 参数及共享模板不重复计。报告回签名为页级；签名页及报告缺物理登记直链，inventory 保留 NE 待核旧描述与文本组键，登记未修。
- issues 按组/文件键未命中；硬软实现、脏区、失效、失败恢复、寿命、ABI/配置与候选映射待证。

### Q48 · F086/F087

- inventory 002:49–50 ↔ queue 002:32 ↔ [组门](m02-composition/checklist-002.md#q48-expansion-next) ↔ [签名/支持](m02-composition/methods-q48.md) ↔ [报告](../reviews/m02-composition/q48-visual-cache-manager.md)。B01–B06→F086:{001–002,003,004/006/007,005,008,009}；B07/B08→F087:M001–004/M005–006；S01/S02 分属 F086/F087。15 勾、8 批及 2 片与同号证据相合，DBG_ANALYSIS 不另计；报告反向仅页级，inventory 留 NE 待核旧描述与文本组键，登记未修。
- issues 按组/文件键未命中；非持有列表、失败尾部重标、设备寿命/回退、ABI 与候选映射待证。

### Q49 · F088/F089

- inventory 002:51–52 ↔ queue 002:33 ↔ [组门](m02-composition/checklist-002.md#q49-expansion-next) ↔ [签名/支持](m02-composition/methods-q49.md) ↔ [报告](../reviews/m02-composition/q49-visual-cache-set.md)。B01–B18→F088:{001,006,002,003–005/007,008,009/011/013,010/012,014,015,016,017,018,019/021,020,022,023,024,025}；B19/B20→F089:M001–004/M005–006。31 勾、20 批及 S01/S02 与同号证据相合；DBG/DBG_ANALYSIS、静态模式字段、token 及 Q47/Q48 跨组引用不另计。报告反向仅页级，inventory 留 NE 待核旧描述与文本组键，登记未修。
- issues 按组/文件键未命中；模式迁移/失败、计数寿命、失效刷新、配置/ABI、候选映射待证。

### Q50 · F090

- inventory 002:53 ↔ queue 002:34 ↔ [组门](m02-composition/checklist-002.md#q50-expansion-next) ↔ [签名/支持](m02-composition/methods-q50.md) ↔ [报告](../reviews/m02-composition/q50-visual-target.md)。B01/B02↔F090:M001/M002；S01↔PCH/导出/表/锁。同号证据相合，数组、导出声明、Q38 不增键。报告反向仅页级，末尾指 Q01 的展开语句是历史；inventory 留 NE 待核旧描述与文本组键，登记未修。
- issues 按组/文件键未命中；锁域、导出/ABI、窗口句柄寿命及候选映射待证。

### Q51 · F091

- inventory 002:54 ↔ queue 002:35 ↔ [组门](m02-composition/checklist-002.md#q51-expansion-next) ↔ [签名/支持](m02-composition/methods-q51.md) ↔ [报告](../reviews/m02-composition/q51-z-ordered-rect.md)。B01/B02↔F091:M001/M002（20–23/25–28）；S01↔1–19、29–33，24 为空行；同号锚相合，报告反向仅页级。组门、方法页与报告的原 Q51 链接现均到队列 L35；仅补导航粒度，不处置正式待证。_PREFIX_/_PREFAST_ 分支在 B02 报告中单列，属共享基类构造的配置差异，不另计 F091 定义；Q12/Q34、包含、模板及 CandidateOnly 近邻不迁入。
- issues 按组/文件键未命中；实际配置、ABI、消费者及候选映射待证。

<a id="m02-shared-evidence-order"></a>

### M02 正式阻碍：共享证据与恢复顺序

以下覆盖模块验收门的阻碍类型，不替代上方 Q01–Q51 的逐组差项与 owner。顺序按证据依赖，不是多个可领取任务；复核只沿共享证据，不重审既有签名。

| 顺序 / 共用证据 | 尚缺与下一动作 |
|---|---|
| 1. 物理归属、定义分母及文档差集 | 既有键已对账不等于全部条件定义已枚举。先对反向扫尾所列旧 inventory 摘要、页级回链及条件/宏归属按同类小批核读，逐条区分导航差项与实际覆盖缺口。Q45/S01 第 1 行已有归类；Q51 队列行锚本批补齐。完整分母仍 `Unknown / MethodInventoryIncomplete`。 |
| 2. 配置、生成与生产绑定 | 先按共同入口串行核查 Q07/Q18/Q29/Q40/Q44–Q46 的配置、PCH、聚合与支持来源，串 Q08/F013:M005 → Q15/F027 和 Q16 的生成声明/工厂，串 Q02/S01 与 Q45 的导出/含入路径。当前可静态核 producer/consumer、声明、条件及项目进口；实际双架构配置、生成产物、链接结果、ABI/布局须凭对应产物证据，不以文本代证。 |
| 3. 候选映射、反证及支持处置 | 从 Q02–Q06 的导出、通道、句柄和调度，再沿 Q08/Q14/Q15/Q16 的分发、绘制和资源入口核候选反向调用；Q47–Q50 的缓存/目标另按共享消费者核。保留原组 owner，逐项记录实际检索、正反边及边界；CandidateOnly 不进原定义分母，未找到同名不判缺实现。此簇仍有静态取证，不标为仅运行。 |
| 4. 合同行为与验收 | 用前两类的实际绑定约束验收：Q02/Q03/Q04 的 ABI/所有权与失败，Q08 的呈现时序，Q15 B03/B63 的通知/引用/后续消费，及各组原账的设备、资源、数值语义。源码可先补共同清理、传播与状态边；生产观测及端到端结果仍待证。没有逐项静态穷尽、未证风险、未来任务及明确交付决定，不勾静态交付处置。 |

[规则](rules.md#唯一串行与阶段锁)约束同一时间只有一个串行任务；[模块与全局完成门](rules.md#模块与全局完成门)约束父门，不要求先关闭 M02 的局部待证才可静态审查独立模块。M02 留存以上恢复顺序，调度只由[动态索引](../reviews/m01-av/index.md#stage2-evidence-blocker)领取；不改变验收、四格 `NotRun` 或 `Stage3GlobalLocked`。

<a id="m02-module-reverse-sweep-next"></a>

### M02 模块级反向扫尾（有限文档范围）

- **原定义归属。** 以 Q01–Q51 逐组续账的既有键集合为基线，从 F001–F091 反查原组与任务：51 组、91 文件各有唯一归属；组间 fileId 交集为空，941 个已登记签名键未发现跨组重复领取。键按物理文件、限定签名及已有分支标记识别，不按同名去重。`MemUtils.h` / `RefCountBase.h` / `milcom.h` 的共享模板不迁入，展开按各类的调用点归属（如 F005:64/65、F014:73/80、F026:186、F078:34/35）；配对声明回体。Q15/F027 的 63 片归 Q15 支持，消费者 Q08/F013:M005 只计一次；Q16 的 F028 工厂与 F029 析构各归实定义，Q25/F045 的声明不复制 Q14 覆写，Q29/Q44/Q45 的 PCH/聚合/编译清单不领取被包含定义，Q51/F091 不领取 `MILRect.h` 模板。不由既有签名零差推定条件分支零差。
- **CandidateOnly。** 反查 M02 清单和 review 中的 `CandidateOnly`，并在计划及 inventory 查同标记。明确条目归 [Q03](m02-composition/methods-q03-f005.md#pending-evidence)（`Abi/UceChannelExports.cs:29–38` 身份/线程帮助范围，未拆成逐签名键）、[Q04](m02-composition/methods-q04.md)（`Core/GeneratedProtocol.cs` 资源表 10 项、通道注册表 4 项；属性按已登记粒度）、[Q06](m02-composition/methods-q06.md)（`PartitionScheduler.Work` 主构造、`SameThreadChannel.DetachBatches`、`CommitSubmitted` 三项）。三处显式登记的定义位置不相交；Q06 共用的 Q03 导出入口、其他报告的命中与比较边不是再登记。未证 Q03 范围内逐签名或候选全集，不给候选完整分母，不加原 941，也不判无原对应。
- **review 双向差集。** 正向复用上方逐组证据路径，未见既有签名/支持批无报告入口；反向按 `reviews/m02-composition` 的 `.md` 文件名、标题/组标记及例外回链归并（不逐篇重读正文）。Q03–Q14 的独立/共享报告按实际键而非文件名区间计；Q14 清点索引、进度与六个签名范围页是辅助证据，归 Q14 三分册；Q15 首卷、两续卷与独立报告归同一支持清单。反向发现两个空的 Q08 旧路径，已改为 [M013 导航](../reviews/m02-composition/M02-F013-M013.md)、[M043 导航](../reviews/m02-composition/M02-F013-M043.md)，分别回现行 B33/B37 证据和独立勾，不算额外报告。Q15 B01 消费者名与登记不一致，已按 [F013:M005](../reviews/m02-composition/M02-F013-M005.md) 订正并直连；三处均已回读。按此范围未见仍无归属的报告键；页级回链、旧 inventory 摘要和 Q45/S01 的 `{1}` 范围差项仍记录，不当作链路断裂或验收通过。
- **issues 双向差集。** 递归列举 `issues/`，现有文件仅 M01；按 M02 稳定任务、文件/问题 ID、模块路径和 `CMilChannel`、`CMilSlaveHandleTable`、`CComposition`、`CDrawingContext`、`CZOrderedRect` 反查未命中 M02 条目。反查 M02 清单和 review 的问题单链接/ID 也未命中。这个显式关联集合内，两侧无孤立条目；组/方法内嵌的 `NeedsEvidence` 保留原 owner 与证据，不等同于问题单，也不证明无缺陷或所有待证已处置。
- **文档交付与验收。** 逐组累计 51/51 组、91/91 文件、941 个既有签名键；本批定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。完整方法分母仍 Unknown / MethodInventoryIncomplete；有效配置、生成/支持、ABI、候选映射与行为等待证。未宣告静态取证穷尽，未作正式静态交付处置；组、子域、模块和全局正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="m02-q02-branch-disposition-next"></a>

**本批交付：** [Q02 高价值待证处置汇总](../reviews/m02-composition/q02-flat-api.md#q02-high-value-disposition) ↔ [静态交付处置空框](m02-composition/methods-q02.md)。仅归类和登记未来冻结判据，不新增定义、Reviewed 或问题计数；[正式剩余](#m02-q02-branch-reconciliation)未闭。暂无可单独领取的 Q02 静态新收益，不重拆已审签名；动态取证仅留作未来任务。

<a id="m02-q45-s01-classification-next"></a>

**本批交付：** [M02/F/Q45 · F082/S01](../reviews/m02-composition/q45-uce-project.md#q45-s01)仅补第 1 行归类和有效配置证据边界，回链 Q02/S01；只关闭[第 1 行范围差项](#q45--f082)。不求值、不扩至 S02 或其他组；定义、支持片和状态计数均无净增，正式门不动，四格 NotRun，Stage3GlobalLocked。唯一调度以[动态索引](../reviews/m01-av/index.md#stage2-evidence-blocker)为准。
