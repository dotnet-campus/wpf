# M07 text 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m07-text/index.md) · [queue](../../plans/m07-text/queue-001.md) · [inventory](../../inventory/m07-text/files-001.md)

清单覆盖8组/13物理文件。全模块方法分母 Unknown / MethodInventoryIncomplete；S-storage、S-base、T-painter、D-bitmap、D-perf 已交付有限本地方法批，A-build、A-pch、A-export 已交付有限本地支持批，均非正式验收。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun；Stage3GlobalLocked。

## 模块与子域父项

- [ ] M07 模块审查/验收完成：下列子域及全部模块验收门均完成才可勾。
  - [ ] A 配置/PCH/公开聚合：3组4文件，A-build/A-pch/A-export。
  - [ ] S 存储/基础run：2组3文件，S-storage/S-base。
  - [ ] T 基础glyph绘制：1组2文件，T-painter。
  - [ ] D 位图辅助/计量：2组4文件，D-bitmap/D-perf。

## 分页与覆盖

- [组页001](checklist-001.md)：8组13文件，queue-001全部真实组，F001–F013各一次。A3+S2+T1+D2=8组；4+3+2+4=13文件。
- fileId 为原 M07 局部 ID；物理路径由 inventory 回连。只在实际展开时登记定义键与签名页，按现行规则整类或有限职责片交付，不预造空 review。

## 模块验收门

- [ ] 所有组完整展开；每个文件均能回连到方法或支持处置，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly已去重并说明边界。
- [ ] 非方法支持/生成/构建/数据/调试文件均有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响和下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

## 调度边界

<a id="first-glyph-class"></a>

**前批已交付：** [`CGlyphRunStorage`（F008/F009）](methods-s-storage.md#cglyphrunstorage)，局部定义 F008 两个、F009 九个；两条配对声明去重，另有一条仅声明未计。[F008 计量支持](s-storage-meter-support.md#s-storage-meter)与[组范围对账](s-storage-group-reconciliation.md#s-storage-reconciliation)已交付；显式定义及本地支持无未展开差集，不增加定义或 Reviewed；静态复选框不代表候选等价。L1–L3 的字体交接/缓存、配置合同及声明闭包验收待证。S-storage 组及子门、S 子域、模块与全局正式门均未勾。[依赖计划](../../plans/m07-text/dependencies.md#L14)中的跨模块效果合同不属本批。

<a id="next-base-glyph-class"></a>

**前批已交付：** [S-base／`CBaseGlyphRun`（F003）](methods-s-base.md#cbaseglyphrun)，显式定义 16 个，全部本地静态 Reviewed；[F003 组对账](s-base-group-reconciliation.md#s-base-reconciliation)已交付。B1–B3 的借用、配置、状态与兼容闭包待证；S-base 组及子门、S 子域、模块与全局正式门未勾。

<a id="next-base-glyph-painter-class"></a>

**前批已交付：** [T-painter／`CBaseGlyphRunPainter`（F001/F002）](methods-t-painter.md#cbaseglyphrunpainter)。[组静态对账](t-painter-group-reconciliation.md#t-painter-reconciliation)已交付；四条配对声明去重、两条仅声明不计。T1–T2 及配置/支持闭包待证；T-painter 组及子门、T 子域、模块与全局正式门未勾。

<a id="next-d-bitmap"></a>

**D-bitmap 当前：** [`CBitmapReader`](methods-d-bitmap.md#cbitmapreader)、[`CFileReader`](d-bitmap-file-reader.md#cfilereader)、[`CFileWriter`](d-bitmap-file-writer.md#cfilewriter)及 [`CBitmapWriter`](d-bitmap-bitmap-writer.md#cbitmapwriter)已审，共 **36 / 36 已登记定义**（F004 14＋F005 22）。[组定义／支持／候选对账](d-bitmap-group-reconciliation.md#d-bitmap-reconciliation)已结转；两文件四类已覆盖，未展开定义／自由定义差集为零。D1–D3 待证，正式门未勾。

<a id="next-d-perf"></a>

**D-perf 当前：** [首批计量](methods-d-perf.md#d-perf-local)后，已交付 [`CDumper` 整类](d-perf-dumper-review.md#d-perf-dumper)，原 F011:M003–M006 静态 Reviewed 净增 4、定义体净增 0。续交付 [外层 `CPerfAcc`](d-perf-acc-review.md#d-perf-acc)（F011:M001、M007，Reviewed +2／定义体 +0）。独立[计数源](d-perf-counter-review.md#d-perf-counter)（F011:M008，Reviewed +1／定义体 +0）结清本地定义静态覆盖：D-perf **Reviewed 12 / 已登记定义体 12**（F010 2、F011 10）。F010 两个互斥定义体对应同一签名，外部声明不另计。[整组支持与候选对账](d-perf-group-reconciliation.md#d-perf-reconciliation)已交付，源码范围无未展开差集。P1–P3 待证；D-perf 组及子门、D 子域、模块与全局正式门均未勾。

[模块本地覆盖与正式门差集](module-local-reconciliation.md#m07-local-reconciliation)已对账：8 原组 / 13 文件的本地显式定义和支持均已展开，正式验收仍待证；[A-build 同源记录缺件](a-build-effective-evidence-blocker.md#a-build-effective-blocker)已登记。

**M07 当前权威计数：Reviewed 88 / 已登记定义体 88**；完整方法分母 Unknown / MethodInventoryIncomplete。`Confirmed`／`NotImplemented` 净增 0，四格 NotRun，Stage3GlobalLocked。唯一续接仅见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="a-build-pch-local"></a>

**前批已交付：** [A-build（F007）](support-a-build-pch.md#a-build-local)及紧邻 [A-pch（F012/F013）](support-a-build-pch.md#a-pch-local)，合记一批声明支持证据（2 原组／3 文件），原组、fileId 和 M07 owner 均不变。[A-build 项目选择与消费对账](a-build-reference-reconciliation.md#a-build-reconciliation)和 [A-pch 创建/消费对账](a-pch-consumer-reconciliation.md#a-pch-reconciliation)已补齐两原组声明性范围。仅证项目 XML 与 PCH 文件本体的声明、零本地方法和直接支持边，不推导入、包含、编译与链接绑定；[正式验收待证](support-a-build-pch.md#acceptance-pending)包含实际配置与绑定、C0 合同。没有新增方法登记或 Reviewed。两组及子门、A 子域、模块与全局正式门均未勾。

<a id="a-export-local"></a>

**本批已交付：** [A-export（F006）](support-a-export.md#a-export-local)仅核聚合声明、实际源码消费者的普通字形接口及虚声明/布局静态边界。F006 本体零方法，[转发与候选对账](a-export-forwarding-reconciliation.md#a-export-reconciliation)已结转；配置/包含/绑定、实际 ABI 及 C0 映射保留 E1–E2 待证。该支持批不增定义体或 Reviewed；现行计数见 [D-perf 结转](#next-d-perf)。全模块分母仍 Unknown / MethodInventoryIncomplete。各组正式验收待证保留原归属；组及子门、A 子域、模块和全局正式门未勾。唯一续接见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
