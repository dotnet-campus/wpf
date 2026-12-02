# M02-S2-Q18：全局定义证据账

[方法清单](../../checklists/m02-composition/methods-q18.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q18。

<a id="q18-b01"></a>
## B01 · EnsurePartitionManager（独占）

[签名](../../checklists/m02-composition/methods-q18.md#q18-b01)。`global.cpp:76–124`：诊断标签设置在锁外；锁内先递增全局初始化计数、只在旧值为零时调用 `CPartitionManager::Create`。IFC 传播创建失败，但不撤销计数；调用方仍承担一次 Release，重复调用不会因管理器为空重新创建。直接入口 `apifunc.cpp:77`，不扩审创建器或诊断宏。

候选 `Abi/PartitionManagerExports.cs:22–40,58–81` 先拒绝不支持的优先级；按调度器是否为空创建，初始化结果失败时不增引用，优先级更新返回失败时显式 Release，只有成功才增 `_initializations`。候选捕获异常支路不据此推定已回滚。判据：首次成功、重复初始化（改变优先级）、创建失败后重试和失败后配对关闭，分别比较 HRESULT、引用与创建次数；实际调用方配对、异常及线程生命周期待证。四格 NotRun，Stage3GlobalLocked。

<a id="q18-b02"></a>
## B02 · ReleasePartitionManager（独占）

[签名](../../checklists/m02-composition/methods-q18.md#q18-b02)。`global.cpp:142–175` 在同一锁内无条件先减计数，只有归零且管理器非空才 Shutdown、SAFE_DELETE；计数负值仅 PRERELEASE 报诊断。首次初始化失败也应配对；`apifunc.cpp:113` 为直接入口。候选 `Abi/PartitionManagerExports.cs:43–56,90–100` 先对 `_initializations` 防零，实际 Release 另检查 `_references`，归零时锁内摘除调度器，普通 Deinitialize 路径在锁外 Dispose。

判据：两个成功持有者依次关闭、首次失败后关闭、额外关闭分别核资源存续、停止次数、诊断和重入可见性；原版持锁关闭与候选先摘除后释放的并发差异仅静态记录，实际绑定与重入待证。

<a id="q18-b03"></a>
## B03 · 调度设置与事件 ID

[两条签名](../../checklists/m02-composition/methods-q18.md#q18-b03)。两条 `global.cpp:189–220` 共用全局 Enter/Leave 与 IFC 返回，无本层管理器判空；`apifunc.cpp:92–96,865` 定位导出边。

- **M003**：`partitionmanager.cpp:1032–1073` 同优先级不重建；变化可停止旧 worker、释放资源，再创建事件和线程，失败传播。候选 `Abi/PartitionManagerExports.cs:84–88` 无调度器返回 E_UNEXPECTED；`Core/PartitionScheduler.cs:70–89` 核优先级并修改现有线程。判据：同值、变更、错误值、重建/设置失败，分别比较 HRESULT、线程与事件身份和后续处理能力。
- **M004**：`partitionmanager.cpp:165–182` 无 worker 返回未初始化，否则转交首线程；`partitionthread.h:42–47` 默认实现成功而不写。候选 `Abi/PartitionManagerExports.cs:12–17` 空输出拒绝，按调度器是否存在返回，成功不写。判据：有管理器但无 worker、活动线程、空输出及预置 ID，分别核 HRESULT 和写入；不以调度器存在代证线程可用。

管理器寿命前提、错误码与真实 ABI/线程行为待证。

<a id="q18-reconciliation"></a>
## 局部静态对账

[队列](../../plans/m02-composition/queue-001.md#L29)、[物理登记](../../inventory/m02-composition/files-001.md#L43)及[签名清单](../../checklists/m02-composition/methods-q18.md)均指向 F031/F032。F031 四个定义分别归 B01、B02、B03（两签名），每项已勾且有证据；F032 配对声明不重复计数。`global.cpp:15–57` 的 PCH、诊断标签、锁/计数、媒体指针和 PRERELEASE 开关以及头文件 extern 保留支持类别，不迁入方法表。

`uce.vcxproj:71` 静态列出 global.cpp。实际项目/PCH、诊断与开关绑定、全局状态生命周期、外层配对、错误传播及双架构 ABI 仍待正式验收。局部对账不关闭正式门，四格 NotRun，Stage3GlobalLocked。
