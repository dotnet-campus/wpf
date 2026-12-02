# M02-S2-Q39：同线程合成证据账

[签名](../../checklists/m02-composition/methods-q39.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/B/Q39。

<a id="q39-b01"></a>
## B01 · 同线程构析

F072:M001（35–40）把 marshalType 传给 CComposition，派生体不加资源；清零来自 F073:40。M002（50–52）空虚析构，不能代证基类关闭。候选 `SameThreadChannel.cs:6–27` 直接初始化通道/目标表并可绑定调度，非同一基类链。待核默认状态、基类初始化失败和末次引用边。

<a id="q39-b02"></a>
## B02 · 工厂（独占）

F072:M003（67–88）只断言 SameThread；普通 new 后 IFCOOM，调用基类 Initialize，成功 SetInterface 写输出，Cleanup 总释放本地引用。初始化失败本体不写出；Q08 基类分步资源不重计。候选 `SameThreadChannel.cs:23–27` 托管分区构造无等价 HRESULT/out，待核失败哨兵、初始/交付引用与基类清理。

<a id="q39-b03"></a>
## B03 · 同线程提交（独占）

F072:M004（104–137）条件日志包围当前线程的 FPU 作用域；`MIL_THR` 记录处理结果而不跳过随后的 FlushChannels(false)，最后返处理 HRESULT。参数按值，无本体写回 NULL 或独立 zombie 门；批所有权看 Q08 ProcessPartitionCommand。候选 `SameThreadChannel.cs:437–490` 有重入/销毁门、闭批队列和逐包 Failure 检查，`PartitionScheduler.cs:158–196` 另有 worker 完成边。待核失败后 flush 顺序、处理次数及已移交内存，不由注释推定清零。

<a id="q39-b04"></a>
## B04 · 入队拒绝与空调度

F072:M005（151–156）只发 RIP，不入队、不释放输入、无 HRESULT；M006（171–174）完全空操作，不保证任何额外帧。B03 是该派生的同步处理边。候选 `PartitionScheduler.cs:22–29,90–112` 在启用调度器时确实入队/唤醒；它与 `SameThreadChannel.cs:437–451` 的直接提交是不同路径。待核实际 marshal 路由、意外入队的诊断与批寿命、不依赖空钩子的下一帧触发。

<a id="q39-b05"></a>
## B05 · 合成阶段钩子

F072:M007/M008（191–194、211–214）开始/结束恒 S_OK；M009（231–234）关闭空体；M010（251–254）zombie 恒 S_OK。均无本体清理、通知或设备调用，基类 Q08 仍负责外层行为。候选 `SameThreadChannel.cs:29–45,670–686` 合成含视频/目标及失败门，关闭有队列和资源清理，不是独立空钩子。待核实际虚分派及基类关闭、失败与同步回报边。

<a id="q39-b06"></a>
## B06 · 清零堆分配与归还

F073:40 / `MemUtils.h:229–233`：M001/M002 标量、数组均把字节数、本类计量和 ProcessHeap 交 WPFAllocClear；M003/M004 将地址交同堆 WPFFree，无本地判空或 HRESULT。B02 只证标量调用和 OOM 处理；候选 `SameThreadChannel.cs:23–27` 非同一原生堆。待核绑定、清零与分配/释放匹配。

<a id="q39-b07"></a>
## B07 · 定位构造与删除

F073:M005/M006（h:40；`MemUtils.h:234–235`）定位 new 清输入地址 cb 字节并返回同址，不另分配；配对 delete 忽略第二地址，将首地址交 ProcessHeap 的 WPFFree。B02 普通 new 与候选托管分区均非此接口。待核是否绑定、可写容量与失败构造时堆归属。

<a id="q39-s01"></a>
## S01 · F072 编译与条件日志支持

F072:23–25 引 PCH、定义 MILRender 计量；`uce.vcxproj:90` 编入，`precomp.hpp:87` 经 `uce.h:53` 聚合。`uce.h:23` 定义日志开关，F072:111–113/127–129 向 Q27 日志发送批标识；关闭不改变同步处理路径。FPU guard 属外部定义（Q28/S01），不加键。候选窗口的诊断见 B03，不能代证相同跟踪。待核实际开关、指针截取与 PCH/计量绑定。

<a id="q39-s02"></a>
## S02 · F073 声明与堆支持

F073:23/40 计量声明及六个清零实例对应 F072 和 B06/B07；37 的基类、42–84 的签名回连具体定义，未新增字段或本地条件。53–59 的移交/置 NULL 注释必须与 B03 的按值实际合同分开；`uce.h:53` 是包含消费。候选托管队列与上下文不是 native ABI。待核实际清零堆、基类布局及批所有权/同步边。

<a id="q39-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L35) ↔ [队列](../../plans/m02-composition/queue-002.md#L23) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q39-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q39.md) ↔ 本账。F072 十类外定义、F073 六清零堆实例，共 16 个已勾签名；S01/S02 不增键，声明、基类、日志分支与共享宏不重计。本组无遗漏、重复或未分派。M02/B/Q39 保留批所有权、flush/失败、FPU/配置与候选映射待证；父门未勾，四格 NotRun，Stage3GlobalLocked。
