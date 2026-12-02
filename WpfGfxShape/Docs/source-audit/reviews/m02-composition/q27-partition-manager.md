# M02-S2-Q27：分区管理器证据账

[签名与支持](../../checklists/m02-composition/methods-q27.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/B/Q27。

<a id="q27-b01"></a>
## B01 · 管理器构造

**F048:M002**（93–106）：在日志分支先记录截取的对象标识，然后建立空侵入链表，将 shutdown 置假、工作/heartbeat 句柄清空、事件数置零、优先级置错误哨兵；不初始化调度线程或发布全局指针。`partitionmanager.cpp:138` 起的工厂另处理初始化失败。候选 `PartitionScheduler.cs:17–44` 以托管队列/集合初态起步，但构造器直接启动 MTA 线程并等初始化，未定位原来的未启动空对象契约。待核首次可见状态、事件句柄/优先级哨兵、从构造到初始化的线程时点和日志截取。

<a id="q27-b02"></a>
## B02 · 工厂创建（独占）

**F048:M004**（138–155）：分配后经 IFCOOM，再调用 Initialize；成功写 `*ppm` 并转移对象，失败不写输出，Cleanup 删除本地对象。无全局指针提交及本地同步，初始化的外部副作用不能仅凭 delete 推定回滚。候选 `PartitionManagerExports.cs:21–40,57–78` 在全局 gate 内先令输出 null，必要时构造并检查初始化结果，失败 Dispose、成功发布并增引用；导出之后另设置优先级，失败 Release。合同分层不同。待核 OOM/初始化或优先级失败后的输出、引用、线程和已发布对象状态，不把所有失败视作同一阶段。

<a id="q27-b03"></a>
## B03 · 初始化（独占）

**F048:M006**（195–262）：先清全局 media-control 指针；注册表查询失败或值为零时跳过调试控制。启用时 DBG==1 才切换默认计量，随后格式化含 PID 的名称、初始化 performance counter、创建共享控制；HRESULT 失败立即跳清理。接着初始化临界区，再更新调度设置；所有路径关闭已取得的注册表键，本体不撤销已成功建立的全局控制或计数器。B02 工厂只删除失败对象，不由此推定外部状态已撤销。候选 `PartitionManagerExports.cs:21–40,57–78` 在 gate 内取得调度器并设优先级；`PartitionScheduler.cs:32–44` 等初始化完成并可启用堆诊断，非注册表控制中心。待核键缺失/启用、控制或临界区/调度失败时的 HRESULT、键/线程/全局状态及重试，未证两架构配置。

<a id="q27-b04"></a>
## B04 · 调度设置更新（独占）

**F048:M024**（1032–1072）：全程持 composition-engine 临界区；优先级相同直接成功，不重验线程或事件。不同则以单 worker 为静态前提，线程计数为零仅断言；若已有 work 事件，停止线程后释放调度资源。创建自动复位、初始无信号的工作事件，加入等待数组，清 heartbeat，再创建 worker。错误直接返回；若新事件已进数组而 worker 创建失败，本体没有回滚或恢复旧调度器。候选 `PartitionManagerExports.cs:84–88` 在 gate 内调用同一 scheduler 的 `UpdatePriority`，无实例时返失败；`PartitionScheduler.cs:66–80` 校验合法值并准备设置现有线程优先级，非停旧建新。待按相同/不同优先级、无实例、事件/worker 创建失败与重试核 HRESULT、线程身份、等待数组及资源去向。

<a id="q27-b05"></a>
## B05 · 工作线程创建（独占）

**F048:M008**（302–326）：持管理器锁；shutdown 为真则跳过并返回初始 S_OK。否则分配 CPartitionThread，Initialize、StartThread 成功后追加指针；分配或两个显式 HRESULT 失败时删除本地指针，再解锁。数组 Add 未被检验或写入 hr，不将其当作已处理的失败边。本函数把请求优先级传给线程对象，没有显式写管理器优先级字段。候选 `PartitionScheduler.cs:32–44` 构造即启动 MTA 并等待初始化，`PartitionManagerExports.cs:21–40,57–78` 再检查结果、发布和更新优先级；没有此管理器数组登记顺序。待核关闭期间调用、线程启动失败、数组登记异常及工作线程首次可见时点，由 Q28 保留线程内部验收。

<a id="q27-b06"></a>
## B06 · 事件、线程与兼容设置查询

- **F048:M005**（165–183）持管理器锁，首 worker 存在才虚调用 GetComposedEventId；无 worker 返回 WGXERR_NOTINITIALIZED 且本体不写输出，所有出口解锁。原外层 `global.cpp:215` 消费；候选 `PartitionManagerExports.cs:12–18` 先拒绝空输出，再以 scheduler 是否存在判状态，成功不写 ID，不等于已核每种 worker。
- **F049:M007**（h:242）返回缓存优先级（构造时错误哨兵），不查 OS；**M008**（h:281）返回指针数组实际元素数，不表示可运行数；**M009**（h:283）借出可变设置引用、不复制或延寿，`composition.cpp:644,1227` 消费。三者无内部锁或错误状态。候选 `PartitionScheduler.cs:17–44` 追踪单线程及初始化，`SameThreadChannel.cs:17,41` 的静态兼容开关为近邻，但无这些一对一访问器。

待核有/无 worker、底层失败输出哨兵、计数/优先级快照与兼容引用跨生命周期的有效期。

<a id="q27-b07"></a>
## B07 · 批处理调度（独占）

**F048:M009**（356–389）：锁内仅拒绝 zombie 的普通 PartitionCommandBatch（false，不转移批）；其他批仍虚调用 EnqueueBatch，再置待处理位并唤醒，SetEvent 结果未检查。候选 `PartitionScheduler.cs:90–112,151–160` 锁内分离/入队，按 stopping 拒绝，worker 区分注册、销毁及普通提交；不是同一 zombie×批类型门。待核拒绝后的批所有权、管理批投递、唤醒失败及调度顺序。

<a id="q27-b08"></a>
## B08 · 合成与渲染请求

**F048:M010**（412–423）追加 deferred composition 位；**M011**（437–447）追加直接 render 位。两者均不清其他位，经 SetPartitionState 更新列表后 SetEvent，未检查唤醒结果；本体无显式锁，锁边由辅方法处理。候选 `PartitionScheduler.cs:22–29,124–139` 把合成请求放入 HashSet 并 Pulse，pending 工作优先，未定位第二种直接 render 请求位，亦不推定同样的延迟。待核重复请求合并、与批同时到达时的优先序、唤醒失败及两类请求的执行时点。

<a id="q27-b09"></a>
## B09 · 完成处理与预约呈现

**F048:M012**（463–473）断言 worker、非 zombie，清 BeingProcessed 且置 NeedsPresent；**M013**（487–495）仅断言 worker，清 BeingProcessed、不新增请求。共同经 SetPartitionState 重算列表持有；无本地 SetEvent 或 HRESULT。候选 `PartitionScheduler.cs:124–139,158–163` 消费工作后走合成，`GeneratedTargetRegistry.cs:23–42` 在调用内采集呈现结果；未定位单列 NeedsPresent 交回列表的阶段。待核其他位仍挂起、清最后一位、预约 present 与执行时点及相应列表引用。

<a id="q27-b10"></a>
## B10 · 分区状态与列表引用（独占）

**F048:M015**（563–611）持锁先清再置，重叠位最终置位。需要 attention 且未入队才 AddRef、尾插并设 enqueued；不再需要且已入队则清标记、摘链、Release；其他组合不动引用。日志分支额外临时持有直到记录有效状态后释放，关闭时没有这层持有。本体不唤醒或返回 HRESULT。候选 `PartitionScheduler.cs:17–29,124–136` 在锁内以集合/队列维护调度，不见侵入链引用或位更新对应。待核重复调度、最后引用释放、日志开关及锁边，不把集合成员等同于原状态字。

<a id="q27-b11"></a>
## B11 · 激活延迟分区（独占）

**F048:M016**（627–647）持锁遍历现有列表，跳过正在处理者，任一输入位匹配才置 NeedsRender；不清请求位，不变列表所有权，也不发事件。空列表或零掩码无变化。原 GetWork 以 batch 或 composition 标志触发；候选 `PartitionScheduler.cs:124–139` 取出待合成成员直接执行，无等价掩码提升。待核 0/组合掩码、已处理与回访场景、提升后的优先序。

<a id="q27-b12"></a>
## B12 · 取工作（独占）

**F048:M022**（849–999）先清输出、复位工作事件。锁内跳过处理中分区；单分区按 present→render→batch→deferred→zombie 分类，但跨分区选取优先级为 zombie→render→present，同类保留首个。选中后标处理中且依种类清 render 组或 present 位，借出列表持有的指针，不另 AddRef。无立即工作时，批请求直接提升；否则等待 16ms（有 deferred）或无限，等待后不区分返回原因就尝试提升 deferred。观察到 shutdown 退出时可返 None/null。候选 `PartitionScheduler.cs:122–139` 锁内等待、先 FIFO 再选定调度集合成员，无原分类及 16ms 门。待核跨分区竞态、唤醒、关闭与借用寿命及实际顺序。

<a id="q27-b13"></a>
## B13 · 分区进入 zombie（独占）

**F048:M014**（508–545）断言 worker；先写通知失败原因，显存不足原样、其他 OOM 归 E_OUTOFMEMORY，其余记录诊断并归通用渲染线程失败。随后清普通工作及处理中位，置 zombie 与待通知；此处不直接发通知。候选 `PartitionScheduler.cs:172–196` 保留内部 Failure，再对非管理工作完成结果做类似归类并唤醒消息等待者；未证明该完成即等于原重试通知。待核三类失败首个通知、诊断保留、普通/管理工作分流和待通知位寿命。

<a id="q27-b14"></a>
## B14 · zombie 通知重试（独占）

**F048:M017**（661–684）断言待通知，先虚调 NotifyPartitionIsZombie，调用外层未持本方法自己的锁；成功清所有 attention 位而非清 zombie，失败只清处理中，使待通知仍可被 GetWork 选中。更新列表引用委托 B10，不返通知 HRESULT。候选 `PartitionScheduler.cs:189–196` 唤醒等待者并出完成结果，未定位通知投递失败后的分区重选。待核暂时/持续失败、成功后摘链和保留 zombie 及通知次数。

<a id="q27-b15"></a>
## B15 · 管理器关闭（独占）

**F048:M021**（827–835）依次停止 worker、释放分区、删除全局 media control；本体无状态返回、无外包锁，不关闭调度句柄（见析构批）。候选 `PartitionManagerExports.cs:43–56` 末次引用摘全局 scheduler 后 Dispose，`PartitionScheduler.cs:204–212` 标停止、唤醒并仅从非 worker join；未定位原全局控制删除和侵入列表释放合同。待核无 worker、残留分区及回调中关闭时的停工、释放顺序和重复调用边界。

<a id="q27-b16"></a>
## B16 · 停止工作线程（独占）

**F048:M020**（748–813）锁内置 shutdown，断言至多一线程，恰一时取句柄；解锁后发工作事件，非无效哨兵则无限等待并关闭句柄。未检查事件、等待或关闭返回，最后清 shutdown 并断言数组空；无自等待防护。候选 `PartitionScheduler.cs:204–212` 锁内置停止并 PulseAll，锁外非自身才 Join，未见复位。待核无 worker、停止期间创建、失败句柄及外部/worker 关闭的退出时序，不从断言推定成功。

<a id="q27-b17"></a>
## B17 · 线程退出登记（独占）

**F048:M023**（1009–1018）持锁从数组 Remove，Verify 不是错误分支，随后删除线程对象再解锁；无 HRESULT，不负责 B16 的等待句柄关闭。`partitionthread.cpp:51` 是 worker 退出回调。候选 `PartitionScheduler.cs:202–212` 以单线程退出及外部 Join 收尾，不见数组摘除回调。待核正常退出、登记缺失与停止期间对象/句柄分离，释放后不得再访问对象。

<a id="q27-b18"></a>
## B18 · 释放分区（独占）

F048:M018（692–703）持锁逐个摘头并释放列表引用，空表仅进出锁；不清对象的 enqueued 位，不回报状态。705 起的 DBG_ANALYSIS 属下一定义。B15 在停工后调用；候选 `PartitionManagerExports.cs:43–56` 摘 scheduler、`PartitionScheduler.cs:204–212` 停 worker，不见同层分区摘链。待核外部引用仍存时的标志、末次释放和关闭边界。

<a id="q27-b19"></a>
## B19 · 析构与调度资源释放

F048:M003（116–123）可选记录析构标识，只调用清理句柄，不代替 Shutdown。M007（275–290）依次关闭非空 heartbeat/work 并清句柄，最后清事件数；不检查 CloseHandle、不清数组内容、不加锁。调用者须排除仍在等待者。候选 `PartitionScheduler.cs:204–212` 用托管 gate 唤醒与 join，无相同句柄对；待核失败初始化、重复释放及停工前后句柄寿命。

<a id="q27-b20"></a>
## B20 · 条件日志（独占）

F048:M001（53–81，ENABLE_PARTITION_MANAGER_LOG）CAS 循环抢占索引，1024 槽环绕；索引先推进再写槽，写入 event OR 掩码截取的载荷。无 HRESULT、独立读者同步或溢出报告；不能因索引原子而认定槽已发布。Q26 两个状态写者及 B10 消费；候选 `PartitionScheduler.cs:45–59` 记录诊断文本，不是内存环。待核开关、环绕、并发读写和指针载荷截断。

<a id="q27-b21"></a>
## B21 · 调试工作线程识别

F048:M019（716–734，DBG_ANALYSIS）先取当前 OS TID，再持锁遍历，跳过空指针，首个 ID 匹配返回真，否则假；不转移对象引用。B09/B13 用于断言。候选 `PartitionScheduler.cs:30–36,204–212` 比较托管 Thread 身份，并用于实际避免自 join，非仅诊断。待核空数组、登记前后及退出并发、条件构建与消费者用途。

<a id="q27-b22"></a>
## B22 · 锁辅助

F049:M010（391–394）调用 m_cs.Enter；M011（396–399）调用 Leave；M012（402–405，DBG）只比较 OwningThread 与当前 OS TID，不能取得锁。无 HRESULT 或本地错误恢复；B07→B10 是嵌套进入边，B16 把等待移出锁。候选 `PartitionScheduler.cs:93–101,126–136` 使用 Monitor gate，只有持锁操作层近邻，未定位等价调试所有者检测。待核递归、所有者、诊断分支及等待边界。

<a id="q27-b23"></a>
## B23 · 标量与数组分配归还

F049:192 / `MemUtils.h:221–225`：M001 标量、M002 数组向 WPFAlloc 传 ProcessHeap、管理器计量及字节数，直接返回、不清零；M003 标量、M004 数组传同一堆及地址给 WPFFree，无本地判空或 HRESULT 转换。B02 使用标量 new 并处理失败；候选 `PartitionManagerExports.cs:21–40` 托管分配/Dispose 不证原堆。待核有效计量开关、OOM、数组实际调用及匹配释放。

<a id="q27-b24"></a>
## B24 · 定位构造与删除

F049:M005（h:192，`MemUtils.h:226`）返回调用者提供地址，不清零或分配；M006（模板 227）忽略第二地址，把第一地址归还 ProcessHeap，并非空操作。B02 为普通 new；候选 B23 的托管分配无对应缓冲。待核实际绑定、地址不变以及构造失败选中的删除和堆域，不推定定位调用存在。

<a id="q27-s01"></a>
## S01 · F048 编译与全局诊断支持

`uce.vcxproj:79` 编入 F048；cpp:15–38 包括 PCH、timer 常量、两计量定义、初始空全局管理器及条件日志数据，不加定义键。`uce.h:23,49` 给日志宏和聚合声明；B20 写日志，B10/Q26 提供状态载荷。B03 的注册表门控制命名共享控制，DBG==1 才加局部计量，B15 删除全局 control。候选错误文本及堆诊断见 B03/B20，不证明同一数据消费者。待证实际配置、外部控制接入和日志读写/诊断寿命。

<a id="q27-s02"></a>
## S02 · F049 声明与布局支持

h:15–38 为包含、WorkType 与单 worker 上限（B04/B16 消费）；41–79 日志枚举仅在开关内，`processed/wgx_core_types.h:92–97` 展开为枚举而非执行体，B20 消费。h:85–87 连 cpp 全局与计量，188–330 的非内联声明配对 F048；335–385 布局持有列表、临界区、线程指针数组、等待句柄及设置，消费者见 B04/B06/B10/B16；401–406 DBG 锁判据归 B22。h:413–425 的仪表标志由 `apifunc.cpp:952–955` 写入，SignalPresent 由 Q24/B14 消费。候选 gate、调度集合及兼容开关是语义近邻，不证结构布局。待核双架构、调试/日志分支、实际兼容与仪表绑定。

<a id="q27-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L11) ↔ [队列](../../plans/m02-composition/queue-002.md#L11) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q27-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q27.md) ↔ 本账。F048:M001–M024 共 24 个类外定义；F049:M001–M012 共 6 个内联及 6 个分配实例。B01–B24 覆盖 36 个已勾键；S01/S02 不增键，配对声明、枚举宏、共享模板、Q26/Q28 定义不重计。局部遗漏、重复、未分派均为 0。M02/B/Q27 保留失败恢复、调度顺序、锁/引用、线程与句柄、日志及 ABI 映射待证；父门不勾、四格 NotRun、Stage3GlobalLocked。
