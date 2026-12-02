# M02-S2-Q28：分区工作线程证据账

[签名与支持](../../checklists/m02-composition/methods-q28.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/B/Q28。

<a id="q28-b01"></a>
## B01 · 构造与默认初始化

F050:M002（63–71）清线程句柄，保存借用管理器和请求优先级；不启动线程，未显式写 TID（清零分配见 B08）。F051:M007（35–38）恒返 S_OK，无资源取得或状态改变；管理器先虚调它再启动，非默认覆盖的结果不能据此推断。候选 `PartitionScheduler.cs:17–44,115–119` 构造直接启动 MTA 并等待 COM 初始化结果，初始化和启动不在同一边界。待核初始化前后的可见句柄/TID、失败状态及管理器寿命。

<a id="q28-b02"></a>
## B02 · 启动线程（独占）

F050:M004（97–116）用 this 启动 ThreadMain，保存句柄及 OS TID；空句柄经 IFCOOM 退出。启动后才设优先级并忽略其返回，不能从 S_OK 推定优先级生效。管理器在锁内调用并随后登记对象（Q27/B05）；候选 `PartitionScheduler.cs:32–44` 等初始化结束，`PartitionManagerExports.cs:57–78` 单独检查设优先级失败并 Release。待核启动失败、优先级失败、首次入口可见时点及句柄归属。

<a id="q28-b03"></a>
## B03 · 线程入口（独占）

F050:M001（27–54）建立 FPU 守卫，由入口参数取线程对象、提前保存管理器，虚调 Run 后调用 ThreadStopped（Q27/B17 摘登记并删除线程对象），此后不访问对象，返回 Run 状态。无空指针校验或异常清理边；不得将注释理解成回调前已删除。候选 `PartitionScheduler.cs:115–119,198–212` 在托管入口设 COM 初始化结果并在成功初始化的循环退出时反初始化，Dispose 另一边 join，不见对应 FPU 或自删除。待证 ABI、正常退出与入口失败、FPU 状态及回调对象寿命。

<a id="q28-b04"></a>
## B04 · 工作循环（独占）

F050:M007（219–248）每轮清分区指针，经管理器 GetWork 取得借用对象与工作类型；render、present、zombie 各分派到独立调用，无额外持有；None 停止并返回 0。非 None 必须有指针只是断言，未列举类型无分支。候选 `PartitionScheduler.cs:122–196` 消费显式 FIFO/调度集合并处理工作错误，合成与呈现不以相同工作枚举分派。待核关闭唤醒、借用分区续存和三种任务选择顺序。

<a id="q28-b05"></a>
## B05 · 渲染分区（独占）

F050:M005（128–163）以 false 初始化待呈现输出再虚调 Compose；失败交管理器 zombify、不在本体 flush，成功需呈现则预约独立 present，成功无需呈现先 FlushChannels 再 CompleteProcessing。无额外引用或锁。候选 `PartitionScheduler.cs:158–196` 从批提交进入 Compose、处理通知及完成结果；`SameThreadChannel.cs:29–45` 在 Compose 内调用可呈现目标，不证明相同的两阶段调度。待核三分支的同步刷新时点与分区寿命。

<a id="q28-b06"></a>
## B06 · 呈现分区（独占）

F050:M006（176–205）将借用管理器传给虚 Present；负 HRESULT 转 zombie 而不在此刷新，其他结果先 FlushChannels 再 CompleteProcessing。无 HRESULT 返回或本地锁；成功分支不能当作每次都提交了可见帧。候选 `GeneratedTargetRegistry.cs:23–42` 在遍历调用内报告成功呈现并提前传播失败，`PartitionScheduler.cs:172–196` 在工作收尾处理失败和结果；未定位独立 present 成功后同序的分区刷新。待核成功、非负特殊状态和失败的刷新/通知顺序。

<a id="q28-b07"></a>
## B07 · 析构与访问器

F050:M003（79–85）空析构，不关线程句柄；Q27/B16 在等待后关闭。F051:M008（42–47）默认返回 S_OK，不写输出；Q27/B06 转发首个 worker，候选 `PartitionManagerExports.cs:12–18` 的成功也不写，但另有空输出校验。M009（52–55）返回当前线程句柄，不复制；M010（57–60）返回已存 OS TID，Q27/B21 消费；M011（75–78）返回借用管理器，B04 使用，无引用延寿。候选 `PartitionScheduler.cs:30–44,204–212` 以托管对象比较并 join，未暴露等价句柄/TID/借用管理器。待核初始化前、有效线程、退出后访问、输出哨兵及最后关闭边界。

<a id="q28-b08"></a>
## B08 · 清零分配与归还

F051:28 / `MemUtils.h:229–233`：M001/M002 标量/数组均向 WPFAllocClear 传 ProcessHeap、管理器计量与字节数，直接返回；M003/M004 各把地址交 WPFFree，无本地判空。Q27/B05 的普通 new 处理空结果；B01 的 TID 初态依赖清零而非构造显式赋值。候选 `PartitionScheduler.cs:32–44` 用托管 Thread，不证明堆或零填充。待核 OOM、数组调用边及档位/释放匹配。

<a id="q28-b09"></a>
## B09 · 定位构造与删除

F051:M005（h:28，`MemUtils.h:234`）在调用方地址清 cb 字节并返回同址，不另分配、不验证缓冲；M006（模板 235）忽略第二参数，将首地址交 ProcessHeap 的 WPFFree。Q27/B05 普通 new 与候选托管构造均非此绑定。待证实际调用、清零边界及失败构造时的释放责任。

<a id="q28-s01"></a>
## S01 · F050 编译与线程入口支持

F050:15 的 PCH 经 `precomp.hpp:87`、`uce.h:48–50` 聚合分区、管理器和线程；`uce.vcxproj:80` 编入实现。CreateThread 的 WINAPI 回调及 VOID* 桥归 B02/B03；FPU 守卫来自 `common/shared/real.h:291–326`（DBG 诊断分支属外部定义），工作枚举来自 Q27，候选托管入口与 COM 收尾见 B03。没有新增 F050 方法键。待核生效包含、双架构调用约定、FPU 保存恢复和入口/退出回调；不认定互换性。

<a id="q28-s02"></a>
## S02 · F051 声明与所有权支持

F051:15–17 前置声明，h:28 共享 F048 的管理器计量但按此物理调用点计六个清零堆运算符；h:30–95 的外部体声明配对 F050，85–86 两条不带体的私有复制接口不另计。102–105 的句柄/TID 由 B01/B02 生产，Q27 停工与调试查询消费；优先级仅供启动，管理器是借用，Q27/B17 删除对象而 B16 分离关句柄。候选 `PartitionScheduler.cs:30–44,204–212` 的托管线程和 Join 不证布局或关闭域。待证双架构字段与调用约定、有效堆计量和借用寿命。

<a id="q28-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L13) ↔ [队列](../../plans/m02-composition/queue-002.md#L12) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q28-expansion-next) ↔ [签名与支持](../../checklists/m02-composition/methods-q28.md) ↔ 本账。F050 七个类外方法、F051 五个内联和六个宏实例共 18 个已勾签名；B01–B09 有证据，S01/S02 不增键。声明、共享宏模板及 Q27 管理器职责不重计；本组遗漏、重复、未分派均为 0。M02/B/Q28 保留 ABI/FPU、调度与刷新、句柄/对象寿命及候选映射待证，正式父门不勾，四格 NotRun，Stage3GlobalLocked。
