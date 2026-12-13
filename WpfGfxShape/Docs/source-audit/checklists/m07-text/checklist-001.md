# M07 组页001

[模块索引](index.md) · [规则](../rules.md) · [原queue](../../plans/m07-text/queue-001.md) · [物理文件路径](../../inventory/m07-text/files-001.md)

8组/13文件；S-storage、S-base、T-painter、D-bitmap、D-perf 已交付有限本地方法批；A-build、A-pch、A-export 已交付有限本地支持证据，正式验收仍待证。全模块方法分母 Unknown / MethodInventoryIncomplete。下列 fileId 沿用原 inventory；组父框须三个子门及规则要求全部完成才可勾。
三个子门分别包含完整签名/定义行/条件/原methodId与共享去重、有限逐方法静态审查及支持/映射处置、证据状态同步回读。支持文件须核实执行内容，零方法须证据；无法解析保持NeedsEvidence。Unmapped不得跳审原方法或凭同名缺失判NotImplemented。

<a id="a-build-task"></a>

- [ ] M07-S2-A-build — F007；[queue A-build](../../plans/m07-text/queue-001.md#L11)；[本地项目声明已交付](support-a-build-pch.md#a-build-local)，正式验收待证。
  - [ ] 已核 F007 本体零方法；导入与配置支持闭包未证，见[同源有效记录缺件](a-build-effective-evidence-blocker.md#a-build-effective-blocker)。
  - [ ] 已交付编译项、PCH 及[项目配置选择与消费对账](a-build-reference-reconciliation.md#a-build-reconciliation)；最终求值、实际绑定和 C0 映射[待证](support-a-build-pch.md#acceptance-pending)。
  - [ ] 局部证据已同步至[模块现行账](index.md#a-build-pch-local)；完整组闭环待正式验收。

<a id="a-pch-task"></a>

- [ ] M07-S2-A-pch — F012/F013；[queue A-pch](../../plans/m07-text/queue-001.md#L12)；[本地 PCH 声明已交付](support-a-build-pch.md#a-pch-local)，独立归属，正式验收待证。
  - [ ] 已核 F012/F013 本体各零方法；不把传递包含计为本地定义，支持闭包未证。
  - [ ] 已交付直接 include 与[创建/消费对账](a-pch-consumer-reconciliation.md#a-pch-reconciliation)；实际解析、配置与 C0 映射[待证](support-a-build-pch.md#acceptance-pending)。
  - [ ] 局部证据已同步至[模块现行账](index.md#a-build-pch-local)；完整组闭环待正式验收。

<a id="a-export-task"></a>

- [ ] M07-S2-A-export — F006；[queue A-export](../../plans/m07-text/queue-001.md#L13)；[本地静态支持证据已交付](support-a-export.md#a-export-local)，正式验收待证。
  - [ ] 已核 F006 本体零方法及[四条转发边对账](a-export-forwarding-reconciliation.md#a-export-reconciliation)；传递支持闭包待证，不重计被包含方法。
  - [ ] 已记录实际源码消费者的普通字形接口和虚声明/布局边界；目标 ABI 及 C0 映射留 E1–E2 待证。
  - [ ] 有限证据已同步至[模块账](index.md#a-export-local)；完整组闭环待正式验收。

<a id="s-storage-task"></a>

- [ ] M07-S2-S-storage — F008/F009；[queue S-storage](../../plans/m07-text/queue-001.md#L14)；[`CGlyphRunStorage` 本地签名证据已交付](methods-s-storage.md#cglyphrunstorage)，正式组验收待证。
  - [ ] 本地定义及配对声明已登记，[F008 计量支持](s-storage-meter-support.md#s-storage-meter)已交付；[组静态对账](s-storage-group-reconciliation.md#s-storage-reconciliation)已结转，声明闭包与有效产物待证。
  - [ ] 本地签名静态项已勾；A 域配置、跨模块合同及候选映射仍待证，见证据账 L1–L3。
  - [ ] 本类已同步；完整组回读与闭环对账留待组验收，不以局部交付勾正式子门。
<a id="s-base-task"></a>

- [ ] M07-S2-S-base — F003；[queue S-base](../../plans/m07-text/queue-001.md#L15)；[`CBaseGlyphRun` 本体静态证据已交付](methods-s-base.md#cbaseglyphrun)，正式组验收待证。
  - [ ] [F003 组静态对账](s-base-group-reconciliation.md#s-base-reconciliation)已交付，显式定义及局部支持无未展开差集；配置与有效支持闭包仍待证。
  - [ ] 本地签名静态项已勾；派生借用、状态消费、布局与候选对照见 B1–B3，未作正式处置。
  - [ ] 本类已同步至[模块现行账](index.md#next-base-glyph-class)；完整组闭环留待正式验收。
<a id="t-painter-task"></a>

- [ ] M07-S2-T-painter — F001/F002；[queue T-painter](../../plans/m07-text/queue-001.md#L16)；[`CBaseGlyphRunPainter` 本地静态证据已交付](methods-t-painter.md#cbaseglyphrunpainter)，正式组验收待证。
  - [ ] [F001/F002 组对账](t-painter-group-reconciliation.md#t-painter-reconciliation)已交付，显式定义及本地支持无未展开差集；预合成定义及配置/支持闭包待证。
  - [ ] 本地签名静态项已勾；空间/对齐、realization 与 alpha 合同及候选映射留 T1–T2，未作正式处置。
  - [ ] 本类已同步至[模块现行账](index.md#next-base-glyph-painter-class)；完整组闭环留待正式验收。
<a id="d-bitmap-task"></a>

- [ ] M07-S2-D-bitmap — F004/F005；[queue D-bitmap](../../plans/m07-text/queue-001.md#L17)；[`CBitmapReader`](methods-d-bitmap.md#cbitmapreader)及 [`CFileReader`](methods-d-bitmap.md#file-reader-methods)及 [`CFileWriter`](methods-d-bitmap.md#file-writer-methods)与 [`CBitmapWriter`](methods-d-bitmap.md#bitmap-writer-methods)已交付；[组静态对账](d-bitmap-group-reconciliation.md#d-bitmap-reconciliation)已结转。
  - [ ] 可见定义、条件、配对与支持项已盘点；有效配置/支持闭包未证。
  - [ ] 四类签名静态项均已勾；D1–D3 的配置/映射、布局/数值、借用/析构仍待证，未作正式处置。
  - [ ] 本地对账已同步至[模块现行账](index.md#next-d-bitmap)；完整组闭环留待正式验收。
<a id="d-perf-task"></a>

- [ ] M07-S2-D-perf — F010/F011；[queue D-perf](../../plans/m07-text/queue-001.md#L18)；[首批计量](methods-d-perf.md#d-perf-local)与 [`CDumper` 整类](d-perf-dumper-review.md#d-perf-dumper)已交付。
  - [ ] [整组对账](d-perf-group-reconciliation.md#d-perf-reconciliation)已交付，本地定义和支持无未展开差集；实际配置及支持闭包仍待证。
  - [ ] [`CPerfAcc` 外层余项](d-perf-acc-review.md#d-perf-acc)及[计数源](d-perf-counter-review.md#d-perf-counter)已交付；本地定义审查已收齐，[P1–P3](methods-d-perf.md#待证唯一-ownerm07-d-perf)未正式处置。
  - [ ] 有限交付同步至[模块现行账](index.md#next-d-perf)；完整组闭环留待正式验收。
