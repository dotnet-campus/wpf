# M01 R01 / A04 有限既有文档对账

范围：M01-F041 MediaInstance.inl，物理owner=M01。仅既有文档，不读取源码/候选正文、不委派、不运行、不修复。

已全文读取[queue-a](../../plans/m01-av/queue-a.md)、[types-a04](../../inventory/m01-av/types-a04.md)、[唯一库存](../../inventory/m01-av/methods-a04.md)、[真实Reviewed框](../../checklists/m01-av/methods-a04.md)、下表两份报告及[A03四声明支持报告](a03-support-disposition.md)；物理库存见[files-001](../../inventory/m01-av/files-001.md):52。source/candidate行号是报告既有陈述，本次不重新认证源码、revision或配置。

| 完整methodId / 完整签名 | 定义/声明/条件 | 全文report专属证据与candidate Pending | I / K及反查 |
|---|---|---|---|
| M01-F041-M001 `inline CompositionNotifier& MediaInstance::GetCompositionNotifier(void)` | F041 inl6–14 / F040 h58–62；default无本地#if | [M001](M01-A04-M001.md)整页：本体及h95、cpp60–74/111–117、WmpPlayer585–635；候选MediaInstance.cs1–36的12/17构造/getter，identity1–84仅相关；`.Notifier`局部未命中不证明缺实现。活跃资源桥、借用/逃逸、Dispose后消费与并发注销Pending | 唯一SourceLocated/CandidateMapped/Reviewed；同签名真实[x]链同报告；报告仅本ID计审，反查一致 |
| M01-F041-M002 `inline CMediaEventProxy& MediaInstance::GetMediaEventProxy(void)` | F041 inl16–24 / F040 h52–56；default无本地#if | [M002](M01-A04-M002.md)整页：本体、cpp60–74/94–117、proxy139–190/40–68/126–134、notifier12–60/115–160及WmpPlayer897–918；候选MediaInstance1–36的11/16、MediaEventProxy1–108必要切片。成功发布、队列回调持有/排空、关闭并发及实际入口Pending | 唯一SourceLocated/CandidateMapped/Reviewed；同签名真实[x]链同报告；报告专属M002反查一致 |

## 差集与支持去重

D=I=R=K={M01-F041-M001,M01-F041-M002}；库存→专属报告→真实框及报告/框→唯一owner双向一致，有限文档差集D−R、R−D、D−K、K−D为空。不是完整候选差集为0。两报告均已全文核，不以报告存在认定证据齐全。

真实支持分类[x]对应types-a04及A03支持报告：类归F040/A03，不重复造typeId；A03 S02→本组M001、S01→本组M002，F040声明/h101包含者不计定义。F041无本地宏/额外类/自由函数/分支的结论仅为既有显式文档边界；传递宏/生成/PCH/SDK/DBG/架构配置未知，不能以无本地#if证明配置闭包。

质量Pending：physical inventory F041仍NE / P / 待建，与方法库存两Reviewed不一致，保留陈旧记录不改；方法库存201历史累计及M001报告称M002未审均为时点记录，以唯一index1026及当前两真实[x]为当前账，不重计。两报告source有本体但全消费者/成员与宿主寿命、宏及实际配置支持不足；revision/hash Unknown。

原→候选两项均只局部身份CandidateMapped，finding仍NeedsEvidence I008；候选→原所有活跃入口、CandidateOnly全量与反向闭包Pending，不填0。下一最小证据：资源桥到getter的可达边、原借用持有/注销与候选逃逸/关闭后消费、队列排空和配置来源；本次不新增调查。

- [x] A04两inline定义及跨A03支持去重的有限文档对账完成。
- [ ] A04完整覆盖/支持/配置/候选验收：Unknown / Pending / NeedsEvidence。

A04仍2/2，本次新增known0/Reviewed0；M01仍1026/1026，完整分母Unknown / MethodInventoryIncomplete。不关闭I008或其他NeedsEvidence。x86/x64/托管NotRun；全部13模块二阶段完成且另获授权前Stage3GlobalLocked。
