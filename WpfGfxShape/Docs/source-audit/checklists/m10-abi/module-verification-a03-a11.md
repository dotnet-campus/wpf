# M10 模块核验 — A03–A11 共用对账

[规则](../rules.md#层级与任务键) · [物理底账](../../inventory/m10-abi/files-001.md#L17-L34) · [原队列](../../plans/m10-abi/queue-001.md#L14-L22) · [模块核验账](module-static-verification.md) · [唯一续接](../../reviews/m01-av/index.md#m10-module-static-verification-next)。只读既有文档，不重审源码。首批只领取 A03；后续完整职责逐组追加在本页。共用表的汇总核验不替代各组的完整职责。原分组、独立签名框和问题 owner 不合并。

<a id="group-reconciliation"></a>

## 一张表：原组 ↔ 既有对账 ↔ 静态处置 ↔ 权威账

清单、队列与原组逐组往返：每行恰有同号的 `a/b` 两个物理键，均归 `M10-S2-<组键>`，本范围物理差集 0／0。有限键按既有两向对账复用；若对账只含显式键，则加静态收口中按类、调用点和签名独立勾选的宏体。共享宏源、被调体、声明及跨组回链均不新增键。不复制签名，不以等量代替键相等。

| 原组 | 对账基数＋后补独立宏体 | 静态处置 ↔ 权威账 | 本次核验与待证边界 |
|---|---|---|---|
| [A03](checklist-001.md#a03-task) | [P40](a03-p40-shader-placement-reconciliation.md#a03-finite-key-reconciliation) 已含 43 源＋27 头＋30 分配＋15 COM | [处置](a03-brush-static-closure.md#a03-disposition) ↔ [权威](index.md#a03-closeout) **115／115** | **完整职责结转**；K3、`CandidateOnly` 边界及唯一 A03-NE01 见下文。 |
| [A04](checklist-001.md#a04-task) | [条件键对账](a04-codec-factory.md#a04-finite-reconciliation) 3＋0 | [处置](a04-codec-static-closure.md#a04-disposition) ↔ [权威](index.md#a04-closeout) **3／3** | [完整职责已结转](#a04-verification)；K2 局部激活不证明同一缓存或装载合同，[NE01](a04-codec-factory.md#a04-ne01) 保留。 |
| [A05](checklist-001.md#a05-task) | [P22](a05-p22-reconciliation.md#evidence) 15＋6 分配＋3 COM | [处置](a05-factory-static-closure.md#a05-disposition) ↔ [权威](index.md#a05-closeout) **24／24** | [完整职责已结转](#a05-verification)；K1 工厂出口有 [D05 回链](d05-p03-com-factory-exports.md)，K2/A04 缓存边不转 owner，[NE01](a05-p11-create-factory.md#a05-ne01) 保留。 |
| [A06](checklist-001.md#a06-task) | [P21](a06-p21-reconciliation.md#evidence) 35＋6 分配 | [处置](a06-lightdata-static-closure.md#a06-disposition) ↔ [权威](index.md#a06-closeout) **41／41** | [完整职责已结转](#a06-verification)；K4 未绑定聚合对象，NE01–08 保留。 |
| [A07](checklist-001.md#a07-task) | [P14](a07-p14-reconciliation.md#evidence) 21＋24 分配 | [处置](a07-lights-static-closure.md#a07-disposition) ↔ [权威](index.md#a07-closeout) **45／45** | [完整职责已结转](#a07-verification)；K4 托管光源不等于原内嵌或计量分配合同，NE01–06 保留。 |
| [A08](checklist-001.md#a08-task) | [P15](a08-mesh3d.md#p15) 29＋6 分配＋3 COM | [处置](a08-mesh3d-static-closure.md#a08-disposition) ↔ [权威](index.md#a08-closeout) **38／38** | [模块核验已结转](#a08-verification)，NE01–10 保留。 |
| [A09](checklist-001.md#a09-task) | [P08](a09-renderstate.md#p08) 10＋6 分配＋3 COM | [处置](a09-renderstate-static-closure.md#a09-disposition) ↔ [权威](index.md#a09-closeout) **19／19** | [模块核验已结转](#a09-verification)，NE01–05 保留。 |
| [A10](checklist-001.md#a10-task) | [P15](a10-shader.md#p15) 25＋24 分配＋9 COM | [处置](a10-shader-static-closure.md#a10-disposition) ↔ [权威](index.md#a10-macro-closeout) **58／58** | [模块核验已结转](#a10-verification)，NE01–09 保留。 |
| [A11](checklist-001.md#a11-task) | [P04](a11-utils.md#p04) 1＋0 | [处置](a11-api-utils-static-closure.md#a11-disposition) ↔ [权威](index.md#a11-local) **1／1** | [模块核验已结转](#a11-verification)，[NE01](a11-utils.md#a11-ne01) 保留。 |

本表核得 **9 组／18 文件、344／344 既有键**；本表各组已完成模块核验结转，候选全集和正式待证不因此闭合。较早的局部累计仅是快照；尤其 A10 P15 的 25／25 不含后续 33 个宏键，不是差异。A05 旁引 A06 清单起行偏一，以本表实际清单、队列和原组的 fileId 为准，不是物理漏项。

<a id="a03-verification"></a>

## A03：本次完整职责

- [首片与十窗定位](a03-remainder-tenth-window.md#a03-located-reconciliation) ↔ [P40 逐窗到批及逆查](a03-p40-shader-placement-reconciliation.md#a03-finite-key-reconciliation) ↔ [原组 P01–P40 独立框](checklist-001.md#a03-task) ↔ [现行静态处置](a03-brush-static-closure.md#a03-disposition)。传递复用既有全键核对：定位减勾选、勾选减定位和重复均为 0。定向回查三处易混边界：[十窗](checklist-001.md#a03-remainder-tenth-window-located) 当时只定位的两键已在 [P32](checklist-001.md#a03-p32-shader-interface-pass) 勾选；[P33](a03-p33-shader-com-debug.md#a03-p33-evidence) 三个 COM 槽与两个仅 DBG 的显式体不混计；同在着色器分配调用点的 P39 五键与 [P40 第六键](checklist-001.md#a03-p40-signatures) 独立。首片 A03-NE01 的“余窗未盘点”是历史，不据此恢复静态差集。
- [K3](../../plans/m10-abi/mapping.md#L14) 来回仅按已登记对照：固色/资源实现器 owner 与借用视图回 [P03–P05](a03-p05-placement.md#a03-p05-evidence)，位图相对布局与 source 持有回 [P06](a03-p06-bitmap-lifetime.md#a03-p06-create)，着色器 pass、存储和失败释放回 [P32](a03-p32-shader-interface-pass.md#a03-p32-evidence)／[P40](a03-p40-shader-placement-reconciliation.md#a03-p40-evidence)。借用槽不独立持有，固定大小 owner 不证明数组或 placement 合同。P03 的 K0 只是转发边，原出口归 [A16](module-verification-a01.md#候选回查与问题处置)；K3 邻近的效果表消费回 [I14](i14-p03-interface-consumption.md)，不据此给 A03 添键。已核对照中误归 A03 本地 `CandidateOnly` 为 0，未登记 A03 本地候选独有键；候选生产全集与 K9 两条线索仍未核，不判候选完整差集为零或缺实现。
- [原组未勾待证](checklist-001.md#a03-task) ↔ [A03-NE01](a03-solid-inventory.md#a03-solid-support) ↔ [静态处置](a03-brush-static-closure.md#a03-disposition)。P01–P31 的批待证锚及 P32–P40 正文回同一 owner `M10-S2-A03`，不是 40 个问题。已登记待证往返差集 0／0，1 项仍开放；在 `issues/` 按 A03-NE01、原 owner 未见独立条目，不据此判无问题。尚可静态追踪的边是实际对象生产者 → 首末引用、分配表达式 → 存储来源/对齐及失败配对、着色器弱引用 → pass 消费；影响借用有效期、释放责任与失败回退，现有证据不补齐。另获授权后再以冻结的 PCH/SDK/宏配置核有效展开、实际绑定及 x86/x64 布局和槽位；不把待证一律归作运行递延。

## A03 首批处置

首批只结转 A03；A04–A11 的组级结果当时仅为诊断，后续只按下文实际核验结果结转。新增定位／Reviewed **0／0**，原组静态差集 **0 组／0 文件**；模块层未结转范围见[权威核验账](module-static-verification.md#已结转与剩余核验范围)。完整方法分母仍 `Unknown / MethodInventoryIncomplete`，正式父门全不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a04-verification"></a>

## A04：完整模块核验职责

- **覆盖与链接：** [物理清单 A04a/b](../../inventory/m10-abi/files-001.md#L19-L20) ↔ [队列 A04](../../plans/m10-abi/queue-001.md#L15) ↔ [原组独立签名框](checklist-001.md#a04-task) ↔ [既有条件键双向对账](a04-codec-factory.md#a04-finite-reconciliation) ↔ [静态处置](a04-codec-static-closure.md#a04-disposition)／[权威账](index.md#a04-closeout)。一组两文件，三个既有条件键；物理和签名双向差集均为 **0／0**，重复 0。头中声明、静态数据和共享 FPU guard 不计方法；新增定位／Reviewed **0／0**。
- **K2 反查：** [候选账](../../plans/m10-abi/mapping.md#L13)的位图包装入口反查 [D05 P09 的 Q02/M027](d05-p09-player-messages-commands.md#L24)，其查询失败后转换路径中的局部 COM 工厂回 [A04 有界对照](a04-codec-factory.md#a04-codecdll-reviewed)与 [I17 palette 证据](i17-wic-private-static-closure.md#L40-L43)。候选局部激活并释放工厂，不等于原条件装载、版本转发或缓存接口交接。其余 K2 入口：色彩代理回 [A16 P41](a16-p41-wic-context.md)及 [D05 P10](d05-p10-geometry-tail.md#L33-L35)，双缓冲、流创建及写入回 [D05 P07 所列 A16 证据](d05-p07-buffer-stream-version.md#L7-L12)，流接口消费仍归 I17。上述邻接边不迁 owner；在已登记边内未见 A04 本地 `CandidateOnly` 键或归属冲突。候选全集、工厂同合同映射和 K9 仍待证，不判全量差集为零或缺实现。
- **问题与支持：** [原组未勾项](checklist-001.md#a04-task) ↔ [A04-NE01](a04-codec-factory.md#a04-ne01) ↔ [缓存现场](a04-codec-factory.md#a04-cmil-reviewed)及[接线/装载支持](a04-codec-static-closure.md)。已登记待证一项、双向差集 **0／0**，归 `M10-S2-A04`，保持开放；`issues/` 按编号及 owner 无命中，不据此判无问题。[A05 P12 构析](a05-p12-factory-lifetime.md#evidence)只证显示集及设备管理器，A05 静态处置明示不迁 A04；I17 只证临时工厂与 palette 引用，不补齐 A04 缓存。可静态追踪的缺口为有效配置接线、缓存声明／初始化／释放及调用者串行约束，影响成功引用、失败出参与释放责任。实际 DLL 解析与寿命、有效绑定和双架构 ABI 等另待授权取证；不勾正式验收，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a05-verification"></a>

## A05：完整模块核验职责

- **覆盖与链接：** [物理清单 A05a/b](../../inventory/m10-abi/files-001.md#L21-L22) ↔ [队列 A05](../../plans/m10-abi/queue-001.md#L16) ↔ [原组签名账](checklist-001.md#a05-task) ↔ [P22 显式双向对账](a05-p22-reconciliation.md#evidence)＋[静态收口独立宏键](a05-factory-static-closure.md) ↔ [权威账](index.md#a05-closeout)。一组两文件，物理双向差集 **0／0**；15 个显式键、6 个分配及 3 个 COM 宏键，共 **24／24**。P06 切断只作边界，合并后的已登记签名双向差集 **0／0**，重复 0；宏共享体及 A04、A16 支持边不重计；新增定位／Reviewed **0／0**。
- **K1/K2 反查：** [候选账](../../plans/m10-abi/mapping.md#L12-L13)的 `:62` 反查 [D05 P03](d05-p03-com-factory-exports.md#L10) → [A05 P11](a05-p11-create-factory.md#evidence)；`:78/391` 是 [A16 包装](a16-p16-factory-target.md)／[D05 文本出口](d05-p04-factory-resource-target.md#L8-L12)，对接 A05 [位图槽 P14](a05-p14-bitmap-target.md#evidence)／[WIC 槽 P15](a05-p15-wic-target.md#evidence)，不转为 A05 原出口；`:163/202` 回 [A16 P19](a16-p19-get-bitmap.md)／[P20](a16-p20-clear.md)。`Drawing/Internal` 和 `Layers` 只回 [M09 绘制与内部表](../m09-targets/m13-drawing-dispatch.md#L22-L23)及 [M09 层栈](../m09-targets/t04-layer-stack-lifetime.md#L25)，不计工厂方法。候选初始化不等于原构析与锁失败链；[媒体槽](a05-p16-media.md#evidence)及[桌面目标](a05-p21-desktop-target.md#evidence)的有界差异不证明候选全局缺实现。K2 复用 [A04 反查](#a04-verification)：缓存待证留 A04，局部激活为支持，不把位图、双缓冲或 stream 归 A05。已登记边中未见 A05 本地 `CandidateOnly` 或归属冲突；候选全集、实际槽绑定与 K9 仍待证。
- **问题归属：** [原组未勾项](checklist-001.md#a05-task) ↔ [A05-NE01](a05-p11-create-factory.md#a05-ne01) ↔ [静态处置](a05-factory-static-closure.md#a05-disposition)。已登记待证一项、双向差集 **0／0**，归 `M10-S2-A05`，未关闭；`issues/` 按编号及 owner 无命中，不据此判无问题。[构析和初始化失败](a05-p12-factory-lifetime.md#evidence)及[接口查找](a05-p13-interface.md#evidence)回同一待证。还须静态追踪实际导出声明／消费者、常量与清理宏接线、成功引用及锁失败回滚；影响接口调整、IUnknown 身份、出参及末次释放责任。双架构有效构建／绑定及故障、寿命观察另待授权。正式验收不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a06-verification"></a>

## A06：光照数据模块核验

- **覆盖／链接：** [物理清单 A06a/b](../../inventory/m10-abi/files-001.md#L23-L24) ↔ [队列](../../plans/m10-abi/queue-001.md#L17) ↔ [原组](checklist-001.md#a06-task) ↔ [P21 逐键原证据](a06-p21-reconciliation.md#evidence)＋[静态宏增补](a06-lightdata-static-closure.md) ↔ [权威账](index.md#a06-closeout)。P01–P12 定位簇与 P13–P19 审查簇既有对账为源 26＋头 9；P08/P09 仅续同体。P20 当时只挂宏支持，静态收口后按 A06b 单调用点另计 6 键，非 35 键中的重复。合计 **41／41**；1 组／2 文件，物理、已登记签名双向差集均 **0／0**，重复 0，本次新增定位／Reviewed **0／0**。
- **候选归属：** [K4](../../plans/m10-abi/mapping.md#L15) 的投影、几何回 [D05 P10 原定义定位](d05-p10-geometry-tail.md#L9-L26)，tile／像素拷贝回 [D05 P09](d05-p09-player-messages-commands.md#L9-L10)，不转入 A06。[A07 分类型资源](a07-lights-static-closure.md#L39)不是 A06 聚合类；[P13 pass](a06-p13-shader-pass.md#a06-ne01)与 [P14 CPU](a06-p14-cpu-light.md#a06-ne02)只证邻接回调／上传路径，不证同一状态或逐顶点计算绑定。内嵌消费不证明调用分配重载；已核回边无 A06 本地 `CandidateOnly` 或归属冲突，候选全集、等责聚合对象、有效绑定及 K9 均未闭。
- **原组待证往返：** [NE01 pass/常量](a06-p13-shader-pass.md#a06-ne01)、[NE02 CPU/退化输入](a06-p14-cpu-light.md#a06-ne02)、[NE03 材质/失效](a06-p15-material.md#a06-ne03)、[NE04 注册/计数](a06-p16-light-registration.md#a06-ne04)、[NE05 借用/复制](a06-p17-light-lifetime.md#a06-ne05)、[NE06 空间/开关](a06-p18-light-space.md#a06-ne06)、[NE07 RGB 边界](a06-p19-rgb-helpers.md#a06-ne07)、[NE08 PCH/堆](a06-p20-shared-support.md#a06-ne08)各回原组与静态处置，归 `M10-S2-A06`，双向差集 **0／0**，8 项全部开放。`issues/` 未见这些编号或 owner 的独立项。静态后续沿回调生产者、材质／采集到实际消费者及释放链补证，影响写入、失败与所有权；有效配置、双架构 ABI 和失败／寿命观察不在本批。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a07-verification"></a>

## A07：光源对象模块核验

- **覆盖／链接：** [A07a/b](../../inventory/m10-abi/files-001.md#L25-L26) ↔ [队列](../../plans/m10-abi/queue-001.md#L18) ↔ [原组](checklist-001.md#a07-task) ↔ [P14 逐键原证据](a07-p14-reconciliation.md#evidence)＋[静态宏增补](a07-lights-static-closure.md) ↔ [权威账](index.md#a07-closeout)。定位簇 P01–P07 与审查簇 P08–P12 已有对账为源 15＋头 6；P13 仅支持，后续四个派生类各补六个独立分配键，共 **45／45**。共享宏体、计量声明、DBG 状态和 A06 集合消费不重计。1 组／2 文件；物理、已登记签名双向差集均 **0／0**、重复 0，本次新增定位／Reviewed **0／0**。
- **候选归属：** K4 的出口反查复用 [A06 K4 回链](#a06-verification)，不因几何／投影邻接计入 A07。[四类托管资源与原资源内嵌边](a07-lights-static-closure.md#L39)只支持分类对照；不证明同一对象布局、分配重载或 shader 上传绑定。[A06 注册](a06-p16-light-registration.md#a06-ne04)是集合消费，保留 A06 owner，不转成本组构造或寿命证据。已核回边未见本地 `CandidateOnly` 或归属冲突，候选全集、实际生产绑定及 K9 仍待证。
- **原组待证往返：** [NE01 构造/DBG](a07-p08-constructors.md#a07-ne01)、[NE02 设置/颜色](a07-p09-setters.md#a07-ne02)、[NE03 变换/空间](a07-p10-transforms.md#a07-ne03)、[NE04 上传/部分写入](a07-p11-shader-upload.md#a07-ne04)、[NE05 查询/边界](a07-p12-light-queries.md#a07-ne05)、[NE06 计量/释放](a07-p13-shared-support.md#a07-ne06)各回原组和静态处置，归 `M10-S2-A07`，双向差集 **0／0**，6 项保持开放。`issues/` 未见编号或 owner 独立项。后续查构造到首次消费、属性变更到 shader/查询及分配配对，区分文本接线与有效宏、双架构 ABI 和失败观察；不执行正式递延。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a08-verification"></a>

## A08：网格模块核验

- [物理键](../../inventory/m10-abi/files-001.md#L27-L28) ↔ [队列](../../plans/m10-abi/queue-001.md#L19) ↔ [原组](checklist-001.md#a08-task) ↔ [P15 逐键对账](a08-mesh3d.md#p15)＋[宏增补](a08-mesh3d-static-closure.md) ↔ [权威](index.md#a08-closeout)。P01–P04 对 P05–P13 的 19 源／10 头键，首窗截断不重计；P14 线索由静态处置另记 6 分配＋3 COM，不再计声明。合计 **38／38**。
- K4 出口沿 [A06 回查](#a06-verification)保留原归属；[投影与绘制槽](a08-mesh3d.md#a08-ne01)及[资源数组复制](a08-mesh3d-static-closure.md#L19)分列，不证明 COM 发布或借用。K0 [查询转发](a08-mesh3d.md#a08-ne09)回 [A16](a16-p15-query.md)，不是网格 IID 或偏移证据。已核回边不增本地 `CandidateOnly`；生产全集未核。
- [P15 的 NE01–10 原锚](a08-mesh3d.md#L264)往返原组与静态处置，归 `M10-S2-A08`。创建／失败、借用／写入、缓存／法线、接口和堆各留本簇；下一证据是生产者到实际消费者及失败清理，不能由投影或托管复制推等价。物理、签名、已登记待证双向差集均 **0／0**；10 项开放。

<a id="a09-verification"></a>

## A09：渲染状态模块核验

- [物理键](../../inventory/m10-abi/files-001.md#L29-L30) ↔ [队列](../../plans/m10-abi/queue-001.md#L20) ↔ [原组](checklist-001.md#a09-task) ↔ [P08 逐键对账](a09-renderstate.md#p08)＋[宏增补](a09-renderstate-static-closure.md) ↔ [权威](index.md#a09-closeout)。P01/P02 对 P03–P06 的 9 源／1 头键，P07 支持另列，静态处置按调用点补 6 分配＋3 COM，合计 **19／19**。
- [K1/K3 回边](a09-renderstate.md#a09-ne03)的上下文快照不是内嵌可写借用；[工厂／位图 QI](a09-renderstate.md#a09-ne04)回 [A05/A16 出口及槽边](#a05-verification)，画刷布局只作邻接，不转归 A09。已核范围不增本地 `CandidateOnly`；生产全集未核。
- [P08 的 NE01–05 原锚](a09-renderstate.md#L128)往返原组与静态处置，归 `M10-S2-A09`。默认值、创建、缓存失效、借用/QI 及宏堆保留；先追上下文生产、重复设置与缓存消费者，再核有效绑定和 ABI。物理、签名、已登记待证双向差集均 **0／0**；5 项开放。

<a id="a10-verification"></a>

## A10：着色器模块核验

- [物理键](../../inventory/m10-abi/files-001.md#L31-L32) ↔ [队列](../../plans/m10-abi/queue-001.md#L21) ↔ [原组](checklist-001.md#a10-task) ↔ [P15 逐键对账](a10-shader.md#p15)＋[分配](a10-shader-static-closure.md#allocation)／[COM](a10-shader-static-closure.md#com) ↔ [权威](index.md#a10-macro-closeout)。P01–P06 对 P07–P14 已对齐 17 源／8 头，P15 的 25 键不含后补的 4×6 分配与 3×3 COM，合计 **58／58**。
- K3 [材质分派](a10-shader-static-closure.md#L64-L66)只证带 brush 依赖的托管资源，默认 Material9 也不是 shader IID 发布；[realizer 消费](a10-shader.md#a10-ne03)不迁画刷 owner 或证明原虚槽。已核回边不增本地 `CandidateOnly`；生产全集未核。
- [P15 的 NE01–09 原锚](a10-shader.md#L277-L280)往返原组与静态处置，归 `M10-S2-A10`。持有、转发、参数、接口身份和堆的待证保留；先查实际材质调用、动态类型与清理接线，有效配置和 ABI 另留。物理、签名、已登记待证双向差集均 **0／0**；9 项开放。

<a id="a11-verification"></a>

## A11：API 工具模块核验

- [物理键](../../inventory/m10-abi/files-001.md#L33-L34) ↔ [队列](../../plans/m10-abi/queue-001.md#L22) ↔ [原组](checklist-001.md#a11-task) ↔ [P04 逐键对账](a11-utils.md#p04) ↔ [静态处置](a11-api-utils-static-closure.md#a11-disposition)／[权威](index.md#a11-local)。P02 闭合、P03 审查，源 1／头 0、无增补宏体，合计 **1／1**。生成枚举留 M12，PCH 和聚合头留 A12/A14。
- K4 投影回 [D05 P10 原定义定位](d05-p10-geometry-tail.md#L26)，K5 进程策略仅作邻接，如系统更新回 [A16 P40](a16-p40-system-update.md)；硬件创建回 [A05 P21 同一邻接窗口](a05-p21-desktop-target.md#evidence)，非 A11 联合校验替身。空 HWND、旗标、校验顺序及出参合同不可互推。已核回边不增本地 `CandidateOnly`；生产全集未核。
- [A11-NE01](a11-utils.md#a11-ne01)往返原组与静态处置，归 `M10-S2-A11`，追有效枚举／消费者及窗口状态、选路与 HRESULT；A05 调用者及 Desktop Create 只作支持。物理、签名、已登记待证双向差集均 **0／0**；1 项开放。

**本批边界（A08→A11）：** 每组两原文件，合计 4 组／8 文件、116 个既有签名，新增定位／Reviewed **0／0**。`issues/` 按四组编号或 owner 未见独立项，不表示无问题；25 项继续原归属。仅复用已有证据，未核全量候选、K9、有效生产配置或正式验收；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a12-verification"></a>

## A12：API PCH 模块核验

- [物理键](../../inventory/m10-abi/files-001.md#L35-L36) ↔ [队列](../../plans/m10-abi/queue-001.md#L23) ↔ [原组](checklist-001.md#a12-task) ↔ [P03 双向对账](a12-pch.md#p03) ↔ [EOF 与零本地方法证据](a12-pch-static-closure.md)／[权威](index.md#a12-local)。A12a 创建翻译单元、A12b 包含簇各一键；既有全文处置为零本地显式／宏定义，不把传递定义或 12 个项目消费项记入分母。物理与签名双向差集 **0／0**；1 组／2 文件、**0 个既有签名**，新增定位／Reviewed **0／0**。
- 项目 Create/Use 与默认包含为文本接线，项目元数据回 [A13](a13-project.md)、聚合头回 [A14 原组](checklist-001.md#a14-task)，A10/A11 的直接消费不转给 A12。[K9](../../plans/m10-abi/mapping.md#L20) 的 SDK/NativeAOT 项目是邻接路径，不配成原 C++ PCH；`NativeMethods.txt` 及两条诊断入口保持原候选线索，不归 A12 本地 `CandidateOnly`，不提前结转其候选职责。实际替代路径及候选全集仍待证。
- [A12-NE01](a12-pch.md#a12-ne01)往返原组与静态处置，归 `M10-S2-A12`；双向差集 **0／0**，1 项开放。`issues/` 未见独立编号或 owner。下一证据是 A13 导入／覆盖到 x86/x64 实际创建和消费的绑定，影响搜索顺序、宏集和传递定义可见性。未经有效配置证据不判等价或缺实现，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
