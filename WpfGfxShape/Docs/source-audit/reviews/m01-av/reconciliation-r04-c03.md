# R04/C03：CFakePP 有限既有文档对账

范围：[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)、[C03 队列](../../plans/m01-av/queue-c.md#L10)、[物理库存](../../inventory/m01-av/files-001.md#L37)、[类型与去重](../../inventory/m01-av/types-c03.md#L12)。仅对账 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/` 的 F026 `fakepp.cpp`、F027 `fakepp.h` 既有文档；`DBG!=0` 是文本配置键，不证明实际编译配置，revision/hash Unknown。

| 顺序片（各自落盘并全文回读） | 真实定义键 | 报告序号 | 片内覆盖 | 组内累计 |
|---|---|---|---:|---:|
| [S01](reconciliation-r04-c03-s01.md) | F026 M001–M015 | M001–M015 | 15 | 15 |
| [S02](reconciliation-r04-c03-s02.md) | F026 M016–M030 | M016–M030 | 15 | 30 |
| [S03](reconciliation-r04-c03-s03.md) | F026 M031–M043 | M031–M043 | 13 | 43 |
| [S04](reconciliation-r04-c03-s04.md) | F027 M001–M014 | M044–M057 | 14 | 57 |

四片互不重叠，逐键列签名、物理 owner、配置、唯一库存状态、原/候选报告窗口与真实子框，反查 57 份独立报告及四页 57 个真实 Reviewed `[x]`。D（库存）=R（专属报告键）=C（真实 Reviewed 键）={F026 M001–M043, F027 M001–M014}；D−R、R−D、D−C、C−D、R−C、C−R 均仅限上述文档集为空。报告对邻接方法和支持的转引不另计；真实映射仍 CandidateOnly / NeedsEvidence。

## 声明、实例与待证

- F026 43 显式体各与 F027 声明按限定名、参数、调用约定及文本条件配对；声明不再加键。无剩余本地仅声明方法或纯虚键；F027:28 `CMediaEventProxy` 前向声明、外部基类/接口、Status 枚举、计量登记与隐式成员均隔离为非本地定义支持。
- F027 14 体 = 5 手写 inline（82、189–192）+ 3 COM 宏实例（49）+ 6 分配宏实例（37）。分别按 CFakePP 的调用点归属 F027；`milcom.h`:53–57、`MemUtils.h`:229–235 共享模板只作支持，不重复计到本组或 C02。CLEAR placement 的清零和释放语义按 S04 区分；调用/ABI 合同未证。
- 实际 DBG/PERFMETER、SDK/PCH、包含/链接与生成、堆绑定、外部类型和消费者仍 Unknown / NeedsEvidence。原→候选缺 DBG fake 创建/接口路由、状态/事件与时间、renderer 借用配对、COM 寿命及分配失败合同；候选→原缺合成、播放 owner、身份/音频服务、绘制及通知消费者的反向归属。57 份报告 N01 保持 NeedsEvidence；最小后续证据（另授权）是实际 DBG 绑定与双方直接消费者/所有权路径，再分别核生成、COM 和 heap/ABI；不作为本轮下一任务或既有等价结论。
- 物理表 F026/F027 仍 NE/P/待建；[组父清单](../../checklists/m01-av/checklist-002.md#L14)仍 PendingExpansion；库存003/004 与旧报告的 M01 计数和“下一”是历史。差异留档，不改原库存、报告、真实子框或父门。

## 组账、门禁与续接

四片只进 C03 组账一次：**有限文档组 +1、覆盖键 +57、组外片 +0**。累计 **20/51 组（375 键）+ B07 十二组外片（113 键）= 488 键**；余 31 组含 B07，85 物理文件尚未全核。C03 Reviewed57/known57、M01 Reviewed1026/known1026 不变，known/Reviewed/Confirmed/NotImplemented 均 +0；完整分母 Unknown / MethodInventoryIncomplete。

只勾阶段二计划 C03 有限文档子门；C03 整组、R04、E012/支持闭包、M01 和全 13 模块阶段二父验收保持未勾。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码，未构建、测试或执行，未用终端或脚本、未再次委派、未处理 artifacts。

唯一下一候选待监督者单独分派：**R04/C04（F050 `PresenterWrapper.cpp`、F051 `PresenterWrapper.h`）有限既有文档定义与配对声明对账**；见[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)的 C04 项，仅备输入，不执行，不开放 C05–C07、E012/支持闭包验收或 Balance/Rate。
