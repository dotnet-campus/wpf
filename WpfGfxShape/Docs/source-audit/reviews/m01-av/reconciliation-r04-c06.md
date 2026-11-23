# R04/C06：EvrPresenter 有限既有文档对账

范围：[阶段二计划](../../plans/m01-av/stage2-reconciliation.md#L111) · [队列](../../plans/m01-av/queue-c.md#L13) · [物理库存](../../inventory/m01-av/files-001.md#L34) · [类型](../../inventory/m01-av/types-c06.md) · [头目录](../../inventory/m01-av/c06-header-closure.md)。只对账 `core/av/` 的 F023 `evrpresenter.cpp` 与 F024 `EvrPresenter.h` 既有文档，revision/hash Unknown。不扩 F025/C07。

| 子片（依次落盘、逐片全文回读） | 定义键 | 专属报告或段 | 片内 | 组内累计 |
|---|---|---|---:|---:|
| [S01](reconciliation-r04-c06-s01.md) | F023 M001–M011 | 11 份 | 11 | 11 |
| [S02](reconciliation-r04-c06-s02.md) | F023 M012–M022 | 11 份 | 11 | 22 |
| [S03](reconciliation-r04-c06-s03.md) | F023 M023–M033 | 11 份 | 11 | 33 |
| [S04](reconciliation-r04-c06-s04.md) | F023 M034–M052 | 19 份 | 19 | 52 |
| [S05](reconciliation-r04-c06-s05.md) | F023 M053–M065 | 13 份 | 13 | 65 |
| [S06](reconciliation-r04-c06-s06.md) | F023 M066–M083 | 18 份 | 18 | 83 |
| [S07](reconciliation-r04-c06-s07.md) | F024 M001–M011 及头分类 | 3 份，11 段 | 11 | 94 |

D（唯一库存定义键）=R（专属报告键）=C（真实 Reviewed 键）={F023 M001–M083, F024 M001–M011}。七页库存、86 份报告的 94 个专属证据单元及七页 94 个真实 `[x]` 逐键反查；D−R、R−D、D−C、C−D、R−C、C−R 仅限这组文档键集合为空，不是候选或全配置差集为空。原/候选证据范围和逐项未决见各片；M080–M083 专属报告只有转述的绘制/格式候选边界，精确文件/行 Pending，不以邻报告补齐。

## 头分类、去重及未决

- 83 个 F024 配对声明只回连 F023（外层 58、renderer 24、ProcessSamplesData 1）；F023 M077 是 cpp inline，不借 F025 owner。F024 5 个 NOTIMPL 有体、h61 产生 6 个分配宏体，一律按物理调用点计入，各计一次；共享模板、签名宏和转引不再计。
- 2 项普通仅声明为 DeclarationOnly / DefinitionUnknown；4 项禁复制仅作支持；8 项 F025 inline 头声明只交叉登记、不纳入 C06，不读其定义。头文本 108 项分类不是定义分母，字段、类型及宏支持不算方法。详见 S07。
- [物理表](../../inventory/m01-av/files-001.md#L34)仍 NE/P/待建，[C06 组父框](../../checklists/m01-av/checklist-002.md#L26)仍 PendingExpansion；历史头目录的 11 宏 NotReviewed 及旧库存/报告快照不覆盖当前真实 Reviewed。仅在账中列差异，不改原表、报告、真实框或问题单。
- 实际宏展开、SDK/PCH、EvrPresenter.tmh/WPP 生成、布局/COM、序列和堆的实际配置及支持消费者闭包仍 Unknown / NeedsEvidence。原→候选缺真实 COM/工厂、服务/时钟、样本/设备、渲染属性、宏分配与释放的映射；候选→原缺播放/reader、位图/绘制、通知、GDI 与堆操作的反向 owner/调用槽。另获授权时最小取证是恢复 M080–M083 候选文件/行出处并定位直接适配调用者；配置和全量闭包独立待证，不把它排成本轮续接。

## 计数与下一个入口

七片只在 C06 组账计一次：**有限文档组 +1、覆盖键 +94、组外片 +0**。累计 **23/51 组（505 键）＋B07 十二组外片（113 键）＝618 键**，余 28 组含 B07；85 物理文件尚未全核。R04 有限文档 6/7 组。C06 Reviewed94/known94、M01 Reviewed1026/known1026 不变；known/Reviewed/Confirmed/NotImplemented 均 +0，完整分母 Unknown / MethodInventoryIncomplete。

只登记 C06 有限文档子门；C06 整组、R04、B07/B08 整组与 R03、E012/支持闭包、M01 及全 13 模块阶段二父验收均不勾。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码或候选正文，未构建、测试、执行，未用终端或脚本，未再次委派、未处理 artifacts。唯一下一候选待监督者单独分派：**R04/C07（F025 `EvrPresenter.inl`）有限既有文档对账**；只给出[队列](../../plans/m01-av/queue-c.md#L14)与[既有库存入口](../../inventory/m01-av/methods-c07.md)，本次未执行。不开放 E012/支持闭包验收或 Balance/Rate。
