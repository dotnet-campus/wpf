# M09 targets 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m09-targets/index.md) · [原queue](../../plans/m09-targets/queue-001.md) · [物理清单](../../inventory/m09-targets/files-001.md)

清单创建覆盖21组/33物理文件，全部 `PendingExpansion`。完整方法分母 `Unknown / MethodInventoryIncomplete`；局部审查见下方权威账，未审仍 `NotReviewed`。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="t01-local"></a>

## T01 有限静态权威账

[组内签名框](checklist-001.md#t01-task) ↔ [基础状态、创建与引用](t01-base-state-creation-reference.md)及其[未闭环项](t01-base-state-creation-reference.md#t01-needs-evidence) ↔ [失效、裁剪和 alpha](checklist-001.md#t01-region-clip-alpha) ↔ [本批呈现决策与类内尾项](t01-present-tail.md)。原类尾合批一次结转 **+2 已定位显式定义 / +2 有限静态 Reviewed**（T01a:363、455，后者为 `#if DBG`）；旧 12 键回链、不重计。[本轮串行回核](t01-present-tail.md#t01-explicit-delta)的剩余显式定义差集为空，结转净增 **+0 已定位 / +0 有限静态 Reviewed**。T01 局部累计 **14 已定位显式定义 / 14 有限静态 Reviewed**（T01a 12、T01b 2），覆盖该类本地显式定义，不等于完整配置或模块分母。配对声明、包含与宏支持不计方法，物理分母不变，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[呈现、诊断和支持验收](t01-present-tail.md#t01-present-tail-needs-evidence)仍 `NeedsEvidence`，实际生产映射未闭环；T01 仍 `PendingExpansion`，三个子门、B、M09 和全局正式门保持未勾。M08 未审内容和正式待证保持原状。后继仅由[唯一动态索引](../../reviews/m01-av/index.md#m09-t02-surface-state-next)调度。

<a id="t02-local"></a>

## T02 有限静态权威账

[基础表面状态与生灭接缝：既有五键](checklist-001.md#t02-surface-state)只回链、不重计。[完整层状态包](checklist-001.md#t02-layer-state-package)（a43、a212、a285、a441、b143）和[同组局部捕获](checklist-001.md#t02-partial-layer-capture)（a365）合并一次结转 **+6 已定位显式定义 / +6 有限静态 Reviewed**；T02 局部累计 **11 / 11**（T02a 6、T02b 5）。`DbgAssertBoundsState` 为同签名的两个互斥物理定义；配对声明和显式实例化不重计。`Confirmed`／`NotImplemented` 净增 0，[验收待证](checklist-001.md#t02-layer-state-evidence)保留。[条件支持边界](checklist-001.md#t02-support-next)仅用既有证据一次结转 **1 个支持包／2 个既有物理键**，方法账净增 **0／0**，不重审 11 键；生产绑定挂起，按该节恢复条件另行授权。

该账不代表完整配置或组内方法分母；M09 物理分母仍 21 组/33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。T02 保持 `PendingExpansion`，其三个子门、B、M09 和全局正式门均未勾；四格 `NotRun`，`Stage3=GlobalLocked`。后继仅由[唯一动态索引](../../reviews/m01-av/index.md#m09-t02-surface-state-next)调度。

<a id="t04-local"></a>

## T04 有限静态权威账

[层状态与寿命整类](t04-layer-lifetime.md#t04-layer-evidence)既有 **2／2**（T04a:46、54）只回链，不重计；T02 寿命接缝不重复计入。先写并全文回读[栈类证据](t04-layer-stack-lifetime.md#t04-stack-evidence)，再按[组内五条签名](checklist-001.md#t04-stack-reviewed)一次结转 **+5 已定位显式定义／+5 有限静态 Reviewed**（T04a:108、T04b:34／59／86／103）。T04 局部 **7／7**（T04a 3、T04b 4），T01/T02/T04 局部账合计 **32／32**；完整方法分母仍 `Unknown / MethodInventoryIncomplete`，物理分母不变，`Confirmed`／`NotImplemented` 净增 0。

[T04-NE01](t04-layer-lifetime.md#t04-ne01) 和 [T04-NE02](t04-layer-stack-lifetime.md#t04-ne02) 保留。[T03](checklist-001.md#t03-task) 同次只结转 1 个文本支持包／2 个原物理键，定义／Reviewed 净增 0，实际合同待证。T03、T04 及各自三个子门、L、M09 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。历史续接见[动态索引的 T05 交付记录](../../reviews/m01-av/index.md#m09-t05-shape-clipper-next)。

<a id="t05-local"></a>

## T05 有限静态权威账

[主类逐定义证据](t05-shape-clipper.md#t05-shape-clipper-evidence)及[同上下文辅助类](t05-shape-clipper.md#t05-snapping-task-evidence)先写并全文回读，再按[组内签名](checklist-001.md#t05-shape-clipper-reviewed)一次结转 **+13 已定位显式定义／+13 有限静态 Reviewed**：主类 **9／9**（T05a 3、T05b 6），`CSnappingTask` **4／4**（全在 T05a，原 owner=M09/T05）。T05 局部 **13／13**（T05a 7、T05b 6），T01/T02/T04/T05 局部累计 **45／45**；头声明、PCH、跨模块调用与候选文本不重复计数。物理分母仍 21 组／33 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[C5 生产绑定及验收 T05-NE01](t05-shape-clipper.md#t05-ne01)仍 `NeedsEvidence`，T05 保持 `PendingExpansion`，三个子门、G、M09 和全局正式门均不动；四格 `NotRun`，`Stage3=GlobalLocked`。同域后继见 [M06 交付记录](../../reviews/m01-av/index.md#m09-m06-aliased-clip-next)；其余域按原队列保留，不启动。

<a id="m06-local"></a>

## M06 有限静态权威账

先写并全文回读[整类证据](m06-aliased-clip.md#m06-aliased-clip-evidence)，再按[七条独立签名](checklist-001.md#m06-aliased-clip-reviewed)一次结转 **+7 已定位显式定义／+7 有限静态 Reviewed**，含两条 `#if DBG` 定义。M06 局部 **7／7**，T01/T02/T04/T05/M06 局部累计 **52／52**。声明、基类、迭代器、PCH、跨模块表示及候选邻边只回链并留原归属；不新增物理键或支持方法计数。物理分母 21 组／33 文件不变，完整方法分母 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[C5 生产绑定及验收 M06-NE01](m06-aliased-clip.md#m06-ne01) 保持 `NeedsEvidence`；M06 仍 `PendingExpansion`，三个子门、G、M09 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。同域后继见 [M07 交付记录](../../reviews/m01-av/index.md#m09-m07-bitmap-source-next)。

<a id="m07-local"></a>

## M07 有限静态权威账

先写并全文回读[整类证据](m07-bitmap-source.md#m07-bitmap-source-evidence)，再按[七条独立签名](checklist-001.md#m07-bitmap-source-reviewed)一次结转 **+7 已定位显式定义／+7 有限静态 Reviewed**，含两条 `#if DBG` 定义。M07 局部 **7／7**，T01/T02/T04/T05/M06/M07 局部累计 **59／59**。声明及直接支持边不另计，原归属不变。物理分母 21 组／33 文件不变，完整方法分母 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[C5/C1 生产映射及兼容验收 M07-NE01](m07-bitmap-source.md#m07-ne01)保持 `NeedsEvidence`；M07 仍 `PendingExpansion`，三个子门、G、M09 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。同域后继见 [M08 交付记录](../../reviews/m01-av/index.md#m09-m08-bounds-next)。

<a id="m08-local"></a>

## M08 有限静态权威账

先写并全文回读[整类证据](m08-bounds.md#m08-bounds-evidence)，再按[四条独立签名](checklist-001.md#m08-bounds-reviewed)一次结转 **+4 已定位显式定义／+4 有限静态 Reviewed**。M08 局部 **4／4**，T01/T02/T04/T05/M06/M07/M08 局部累计 **63／63**。未合批；声明及直接支持边不重计，原归属不变。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[C5 生产映射及兼容验收 M08-NE01](m08-bounds.md#m08-ne01) 保持 `NeedsEvidence`；M08 及三个子门、G、M09 和全局正式门不动，M08 仍 `PendingExpansion`；四格 `NotRun`，`Stage3=GlobalLocked`。后继仅由[唯一动态索引](../../reviews/m01-av/index.md#m09-m08-bounds-next)调度。

<a id="m09-local"></a>

## M09 组有限静态权威账

先写并全文回读[整类证据](m09-adjust-object.md#m09-adjust-object-evidence)，[原清单八条独立签名](checklist-001.md#m09-adjust-object-reviewed)均已有勾选及证据，M09 组局部为 **8／8**。历史一次结转记为 **+7／+7**，使 T01/T02/T04/T05/M06/M07/M08/M09 历史累计为 **70／70**（按实证为 **71／71**）；差额只在[模块文档对账](#module-reconciliation)统一校正，不新增审查。两个诊断包装仅函数体条件化，不按配置重复计。不合批，声明及支持边不重计，各 owner 不变。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[C5 生产绑定及验收 M09-NE01](m09-adjust-object.md#m09-ne01) 仍 `NeedsEvidence`；M09 组保持 `PendingExpansion`，组及三个子门、G、M09 模块和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。同域后继仅见[唯一动态索引](../../reviews/m01-av/index.md#m09-m10-adjust-transforms-next)。

<a id="m10-local"></a>

## M10 有限静态权威账

[整类及同批适配证据](m10-adjust-transforms.md#m10-adjust-transforms-evidence)先写并全文回读，按[九条独立签名](checklist-001.md#m10-adjust-transforms-reviewed)一次结转 **+9 已定位显式定义／+9 有限静态 Reviewed**：`CAdjustTransform` 7、同一借用入口的 `PVariantInMultiOutSpaceMatrix` 2，均属 M09／M10。声明、实例化使用及支持边不重计。M10 局部 **9／9**；历史按前批 70／70 结转至 **79／79**（按实证为 **80／80**）。前批 [M09 组签名](checklist-001.md#m09-adjust-object-reviewed)八条已勾、历史记七条的差额，统一见[模块文档对账](#module-reconciliation)，不重写历史滚存。物理分母仍 21 组／33 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[M10-NE01](m10-adjust-transforms.md#m10-ne01) 保留生产映射、有效配置与兼容验收 `NeedsEvidence`；M10 仍 `PendingExpansion`，组及三个子门、G、M09 模块和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继仅由[唯一动态索引](../../reviews/m01-av/index.md#m09-m11-meta-bitmap-target-next)登记。

<a id="m11-local"></a>

## M11 有限静态权威账

[创建、构造及释放的七条定义](checklist-001.md#m11-creation-reviewed)已写入并回读，一次结转 **+7 已定位显式定义／+7 有限静态 Reviewed**（M11a 5、M11b 2）；声明及支持边不重计，owner 保持 M09／M11。M11 局部 **7／7**；沿用前批权威账 **79／79 → 86／86**，不追改既有 M09 组差异，不视作跨批逐签名对账。物理分母 21 组／33 文件、完整方法分母 `Unknown / MethodInventoryIncomplete` 不变；`Confirmed`／`NotImplemented` 净增 0。

[新增逐键表](checklist-001.md#m11-remaining-reviewed)回读后一次结转 **+16 已定位显式定义／+16 有限静态 Reviewed**（M11a 16、M11b 0），与原七键无交集。M11 局部 **7／7 → 23／23**（M11a 21、M11b 2）；M09 模块有限账面累计 **86／86 → 102／102**，保留前批已注明的 M09 组账差异，不视作跨批逐签对账。配对声明、基类直接边及宏不计；`Confirmed`／`NotImplemented` 净增 0。

[M11-NE01](checklist-001.md#m11-ne01) 保持 `NeedsEvidence`；M11 保持 `PendingExpansion`，组及三个子门、I、M09 模块和全局正式门不动；物理分母 21 组／33 文件、完整方法分母 `Unknown / MethodInventoryIncomplete` 不变，四格 `NotRun`，`Stage3=GlobalLocked`。[M09／M12](#m12-local) 已有限交付；M11 待证留原处。

<a id="m12-local"></a>

## M12 有限静态权威账

[七条逐键证据](m12-meta-iterator.md#m12-iterator-evidence)已全文回读，一次结转 **+7 已定位显式定义／+7 有限静态 Reviewed**（M12a 5、M12b 2），局部 **7／7**。M09 有限账面 **102／102 → 109／109**；沿用前批账面，不追改既有 M09 组差异。配对声明与外组支持不重计，`Confirmed`／`NotImplemented` 净增 0。物理分母 21 组／33 文件不变，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。[M12-NE01](m12-meta-iterator.md#m12-ne01) 保持 `NeedsEvidence`；M12 及三个子门、I、M09 和全局正式门不动。四格 `NotRun`，`Stage3=GlobalLocked`；后继仅见[动态索引](../../reviews/m01-av/index.md#m09-m13-lifetime-next)。

<a id="m13-local"></a>

## M13 有限静态权威账

[生命周期四条逐键证据](m13-meta-target-lifetime.md#m13-lifetime-evidence)只回链。先写并全文回读[启用槽查询与普通派发六条逐键证据](m13-enabled-slots.md#m13-enabled-slots-evidence)，再一次结转 **+6 已定位显式定义／+6 有限静态 Reviewed**（M13a 5、M13b 1）。M13 局部 **10／10**（M13a 8、M13b 2），M09 有限账面 **113／113 → 119／119**，沿用前批账面，不追改既有 M09 组差异。配对声明、宏及外组支持不计，`Confirmed`／`NotImplemented` 净增 0。

[层派发三条逐键证据](m13-layer-dispatch.md#m13-layer-dispatch-evidence)已全文回读，一次结转 **+3 已定位显式定义／+3 有限静态 Reviewed**（均 M13a）。声明、支持边及既有十键不重计。M13 局部 **10／10 → 13／13**（M13a 11、M13b 2）；M09 有限账面 **119／119 → 122／122**，保留既有 M09 组账差异；`Confirmed`／`NotImplemented` 净增 0。

[3D 开始／结束两条逐键证据](m13-3d-dispatch.md#m13-3d-dispatch-evidence)已全文回读，一次结转 **+2 已定位显式定义／+2 有限静态 Reviewed**（均 M13a）。M13 局部 **13／13 → 15／15**（M13a 13、M13b 2）；M09 有限账面 **122／122 → 124／124**，保留既有 M09 组账差异。配对声明、支持边及既有键不重计，`Confirmed`／`NotImplemented` 净增 0。

[清空、有效边界与普通 2D 绘制六条逐键证据](m13-drawing-dispatch.md#m13-drawing-evidence)已全文回读，一次结转 **+6 已定位显式定义／+6 有限静态 Reviewed**（均 M13a）。M13 局部 **15／15 → 21／21**（M13a 19、M13b 2）；M09 有限账面 **124／124 → 130／130**，沿用既有组账差异。声明、支持边及原十五键不重计，`Confirmed`／`NotImplemented` 净增 0。

[共享槽上下文续批四条逐键证据](m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)已全文回读，一次结转 **+4 已定位显式定义／+4 有限静态 Reviewed**（M13a:35、683、908、1457）。M13 局部 **21／21 → 25／25**（M13a 23、M13b 2）；M09 有限账面 **130／130 → 134／134**，沿用既有组账差异。既有键、配对声明、宏及外组支持不重计；`Confirmed`／`NotImplemented` 净增 0。两物理文件的显式定义差集 **8 → 4**，仅作本地队列核对。

[接口识别与设备查询尾包](m13-interface-device-tail.md#m13-interface-device-tail-evidence)及其[双向差集核对](m13-interface-device-tail.md#本地显式定义双向核对)和 [M13-NE07](m13-interface-device-tail.md#m13-ne07) 已全文回读。按 `M13a:{72,568,1437}`、`M13b:{226}` 一次结转 **+4 已定位显式定义／+4 有限静态 Reviewed**；M13 局部 **25／25 → 29／29**（M13a 26、M13b 3），两物理文件显式定义差集 **4 → 0**。M09 有限账面承接历史基线 **134／134 → 138／138**，保留既有组账差异，不反算历史或重计既有 25 键、配对声明及支持边；`Confirmed`／`NotImplemented` 净增 0。

物理分母 21 组／33 文件不变，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。[M13-NE01](m13-meta-target-lifetime.md#m13-ne01)、[M13-NE02](m13-enabled-slots.md#m13-ne02)、[M13-NE03](m13-layer-dispatch.md#m13-ne03)、[M13-NE04](m13-3d-dispatch.md#m13-ne04)、[M13-NE05](m13-drawing-dispatch.md#m13-ne05)、[M13-NE06](m13-drawing-dispatch.md#m13-ne06) 和 [M13-NE07](m13-interface-device-tail.md#m13-ne07) 均保持 `NeedsEvidence`；[M13](checklist-001.md#m13-task) 仍 `PendingExpansion`，三个子门、I、M09 和全局正式门不动。四格 `NotRun`，`Stage3=GlobalLocked`；后继由[唯一动态索引](../../reviews/m01-av/index.md#m09-m14-pch-first-next)调度。

<a id="m14-local"></a>

## M14 有限支持权威账

[M14a／M14b PCH 入口与聚合头](m14-meta-pch.md#m14-meta-pch-evidence)证据已全文回读，一次结转 **1 个支持包／2 个既有物理键**；显式定义／有限静态 Reviewed 净增 **0／0**，M09 历史有限账面保持 **138／138**，物理分母 21 组／33 文件不变。实际构建绑定和消费者范围见 [M14-NE01](m14-meta-pch.md#m14-ne01)，仍 `NeedsEvidence`。M14 保持 `PendingExpansion`，三个子门、A、M09 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[项目声明与六个直接消费者配置接缝](m14-meta-pch.md#m14-pch-config-evidence)补记同一支持包，支持包／物理键净增 **0／0**，方法账不变；M05 与消费者各归原组。[唯一后继](../../reviews/m01-av/index.md#m09-m01-hwnd-contract-next)仅登记、未启动。

<a id="m01-local"></a>

## M01 有限静态权威账

[HWND 关联初态与创建接缝五条逐键证据](checklist-001.md#m01-hwnd-creation-static)已落盘并回读。按 `M01a:{145,163,202}`、`M01b:{64,65}` 一次结转 **+5 已定位显式定义／+5 有限静态 Reviewed**，M01 局部 **0／0 → 5／5**，M09 有限账面沿用历史基线 **138／138 → 143／143**。配对声明及 M02 创建回链不重计；`Confirmed`／`NotImplemented` 净增 0。物理分母 21 组／33 文件不变，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；M01 仍 `PendingExpansion`，三个子门、D、M09 和全局正式门不动。四格 `NotRun`，`Stage3=GlobalLocked`。

[HWND 位置／尺寸变更四条证据](m01-hwnd-position-size.md#m01-position-size-evidence)已全文回读，按 `M01a:{56,242,442,1002}` 一次结转 **+4 已定位显式定义／+4 有限静态 Reviewed**；M01 局部 **5／5 → 9／9**，M09 有限账面 **143／143 → 147／147**。旧五键、配对声明、体内诊断及外组交接不重计；`Confirmed`／`NotImplemented` 净增 0。[M01-NE01](m01-hwnd-position-size.md#m01-position-size-ne01) 待证，物理分母 21 组／33 文件、完整方法分母 `Unknown / MethodInventoryIncomplete` 和全部正式门不变。四格 `NotRun`，`Stage3=GlobalLocked`。

[HWND 失效区导出证据](m01-hwnd-position-size.md#m01-invalid-regions-evidence)已回读，按[组内签名](checklist-001.md#m01-invalid-regions-reviewed)仅 `M01a:769` 一次结转 **+1 已定位显式定义／+1 有限静态 Reviewed**；M01 局部 **9／9 → 10／10**，M09 有限账面 **147／147 → 148／148**。配对声明、旧键、体内诊断和外组生命周期边不重计；`Confirmed`／`NotImplemented` 净增 0。[M01-NE02](m01-hwnd-position-size.md#m01-ne02) 保留待证；物理分母 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。M01 仍 `PendingExpansion`，三个子门及 D、M09、全局正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。[该批后继](../../reviews/m01-av/index.md#m09-m01-hwnd-present-next)见动态索引交付记录。

[HWND 呈现入口及同次显示状态收尾](m01-hwnd-position-size.md#m01-hwnd-present-evidence)已写入并全文回读，按[组内签名](checklist-001.md#m01-hwnd-present-reviewed)仅 `M01a:1110` 一次结转 **+1 已定位显式定义／+1 有限静态 Reviewed**；M01 局部 **10／10 → 11／11**，M09 有限账面 **148／148 → 149／149**。声明、已审定位、M02 与调用方交接边及支持包均不重计；`Confirmed`／`NotImplemented` 净增 0。[M01-NE03](m01-hwnd-position-size.md#m01-ne03) 保持 `NeedsEvidence`；物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。M01 仍 `PendingExpansion`，三个子门、D、M09、全局正式门未勾；四格 `NotRun`，`Stage3=GlobalLocked`。[属性续接](../../reviews/m01-av/index.md#m09-m01-hwnd-present-properties-next)见交付记录。

[窗口呈现属性五键](m01-hwnd-position-size.md#hwnd-present-properties-evidence)已逐键落盘并回读。M01 仅按[两条签名](checklist-001.md#m01-hwnd-present-properties-reviewed)结转 `M01a:{1030,1163}`，**+2 已定位／+2 有限静态 Reviewed**，局部 **11／11 → 13／13**；基类三键归 M02，不在此重计。

<a id="m02-local"></a>

## M02 有限静态权威账

按[三条签名](checklist-001.md#m02-hwnd-present-properties-reviewed)结转 `M02a:{1189,1238}`、`M02b:92`，**+3 已定位／+3 有限静态 Reviewed**，局部 **0／0 → 3／3**。五键合计使 M09 有限账面 **149／149 → 154／154**；物理分母仍为 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。M01／M02 仍 `PendingExpansion`，[生产绑定与兼容验收](m01-hwnd-position-size.md#hwnd-present-properties-ne)仍 `NeedsEvidence`；`Confirmed`／`NotImplemented` 净增 0，正式父门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[呈现节奏三条证据](m02-frame-pacing.md#m02-frame-pacing-evidence)已全文回读，按[组内签名](checklist-001.md#m02-frame-pacing-reviewed)只对 `M02a:{1259,1293,1313}` 一次结转 **+3 已定位／+3 有限静态 Reviewed**；M02 局部 **3／3 → 6／6**，M09 有限账面 **154／154 → 157／157**。旧五键、配对声明、M13 转发边、子目标与条件支持不重计；物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。[节奏待证](m02-frame-pacing.md#m02-frame-pacing-ne)与属性待证均保留；M02 仍 `PendingExpansion`，`Confirmed`／`NotImplemented` 净增 0，正式父门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[滚动与相邻失效三条证据](m02-scroll-dispatch.md#m02-scroll-evidence)已全文回读，按[组内签名](checklist-001.md#m02-scroll-reviewed)仅对 `M02a:{793,890,1341}` 一次结转 **+3 已定位／+3 有限静态 Reviewed**；M02 局部 **6／6 → 9／9**，M09 有限账面 **157／157 → 160／160**。配对声明、旧键、外组和子目标边不重计；物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。[滚动与失效待证](m02-scroll-dispatch.md#m02-scroll-ne)留原归属，属性及呈现节奏待证不变；M02 仍 `PendingExpansion`，三个子门及 D、M09、全局正式门不动。`Confirmed`／`NotImplemented` 净增 0，四格 `NotRun`，`Stage3=GlobalLocked`。[后继交付](../../reviews/m01-av/index.md#m09-m02-intermediate-bitmap-next)见动态索引。

[中间位图目标、对象接口与所有权](m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-evidence)已逐键落盘并全文回读，按[组内签名](checklist-001.md#m02-bitmap-ownership-reviewed)仅对 `M02a:{58,151,193,466,487,517,1125}` 一次结转 **+7 已定位显式定义／+7 有限静态 Reviewed**；M02 局部 **9／9 → 16／16**，M09 有限账面 **160／160 → 167／167**。显式定义差集 **16 → 9**，旧键、配对声明、COM 宏支持及外组交接不重计。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；[本包待证](m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-ne)与原待证均保留，M02 仍 `PendingExpansion`，三个子门及 D、M09、全局正式门不动。`Confirmed`／`NotImplemented` 净增 0，四格 `NotRun`，`Stage3=GlobalLocked`。

[普通渲染与呈现派发](m02-render-present.md#m02-render-present-evidence)逐键落盘并回读，按[组内签名](checklist-001.md#m02-render-present-reviewed)只对 `M02a:{552,572,585,605}` 一次结转 **+4 已定位显式定义／+4 有限静态 Reviewed**；M02 局部 **16／16 → 20／20**，M09 有限账面 **167／167 → 171／171**。本地显式定义差集 **9 → 5**，剩余仅五个独立 DBG 转发，见[唯一续接登记](../../reviews/m01-av/index.md#m09-m02-dbg-drawing-next)。配对声明、旧键、`Present` 内联 DBG 和外组交接不重计。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；[生产绑定和兼容验收](m02-render-present.md#m02-render-present-ne)仍待证，M02 仍 `PendingExpansion`，三个子门及 D、M09、全局正式门不动。`Confirmed`／`NotImplemented` 净增 0，四格 `NotRun`，`Stage3=GlobalLocked`。

[五个 DBG 绘制转发](m02-dbg-drawing.md#m02-dbg-drawing-evidence)已全文回读，按[原组签名](checklist-001.md#m02-dbg-drawing-reviewed)仅对 `M02a:{982,1009,1040,1074,1095}` 一次结转 **+5 已定位显式定义／+5 有限静态 Reviewed**；M02 局部 **20／20 → 25／25**（M02a 24、M02b 1），M09 有限账面 **171／171 → 176／176**。两文件本地显式定义差集 **5 → 0**，配对声明、已审基类、旧键和方法内 DBG 支持不重计。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；[本批待证](m02-dbg-drawing.md#m02-dbg-drawing-ne)与原待证均保留，M02 仍 `PendingExpansion`，三个子门及 D、M09、全局正式门不动。`Confirmed`／`NotImplemented` 净增 0，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m03-local"></a>

## M03 有限静态权威账

[身份与寿命四键](m03-dummy.md#m03-dummy-identity-evidence)已全文回读，按[原组签名](checklist-001.md#m03-dummy-identity-reviewed)一次结转 **+4 已定位显式定义／+4 有限静态 Reviewed**；M03 局部 **4／4**，M09 有限账面 **176／176 → 180／180**。静态实例、空派生类、常量指针及配对声明不另计。

[普通 dummy 39 键证据](m03-dummy.md#m03-dummy-contract-evidence)已全文回读，按[原组逐键框](checklist-001.md#m03-dummy-contract-reviewed)一次结转 **+40 已定位显式定义／+39 有限静态 Reviewed**：39 键勾选，`M03a:387` 只计定位、不勾；前 4 键只回链。M03 局部 **44／43**（M03a **42／41**、M03b **2／2**），M09 有限账面 **180／180 → 220／219**。[M03-NE01 生产绑定与验收](m03-dummy.md#m03-dummy-ne)及 [M03-NE02 诊断与支持边界](m03-dummy.md#m03-dummy-remainder)仍待证；[独立后继](../../reviews/m01-av/index.md#m09-m04-meta-aggregation-next)仅登记。M03 仍 `PendingExpansion`，原三个子门及 I、M09、全局正式门不动；物理分母仍 21 组／33 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`，`Confirmed`／`NotImplemented` 净增 0，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m04-local"></a>

## M04 有限静态支持权威账

[既有聚合证据](m04-meta-aggregation.md#m04-meta-aggregation-evidence)已全文回读，按[原组](checklist-001.md#m04-task)一次结转 **1 个支持包／1 个既有物理键**（5 条包含边、7 个直接文本消费者）。本地无独立方法定义，已定位／有限静态 Reviewed 净增 **0／0**，M09 累计仍 **220／219**；被包含声明、定义及消费者不重计。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。

[M04-NE01](m04-meta-aggregation.md#m04-ne01)保留候选入口及生产可见性待证；M04 仍 `PendingExpansion`，三个子门及 A、M09、全局正式门不动。`Confirmed`／`NotImplemented` 净增 0，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一动态索引](../../reviews/m01-av/index.md#m09-m05-meta-project-next)。

<a id="m05-local"></a>

## M05 有限静态支持权威账

[meta 静态库项目全文简表](m05-meta-project.md#m05-meta-project-evidence)先写并全文回读，按[原组](checklist-001.md#m05-task)一次结转 **1 个支持包／1 个既有物理键 M05**。项目本体无可计方法；M14 既有项目接缝及其他组消费者只回链。已定位／有限静态 Reviewed 净增 **0／0**，M09 累计仍 **220／219**；`Confirmed`／`NotImplemented` 净增 0。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。

[M05-NE01](m05-meta-project.md#m05-ne01)保留有效配置、生产绑定与验收待证；M05 仍 `PendingExpansion`，组三个子门及 A、M09、全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一动态索引](../../reviews/m01-av/index.md#m09-t06-targets-aggregation-next)。

<a id="t06-t07-local"></a>

## T06／T07 有限静态支持权威账

[证据页](t06-t07-targets-text-support.md)已全文回读，按[原组](checklist-001.md#t06-t07-text-support)一次结转 **1 个支持包／2 个既有物理键**：T06 聚合含 6 条直接包含、10 处直接文本消费者；T07 项目声明与 T03 PCH 接缝只作静态文本核对。T06、T07 各留原归属，T03 不重计；方法已定位／有限静态 Reviewed 净增 **0／0**，沿用 M09 有限账面 **220／219**，不是模块完整覆盖。`Confirmed`／`NotImplemented` 净增 0。

[T06-NE01、T07-NE01](t06-t07-targets-text-support.md#t06-t07-ne01)各留本组，不推有效配置、生产绑定或产物。物理分母仍 21 组／33 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；两组仍 `PendingExpansion`，各三个子门、A、M09 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

物理范围仅 core/targets 与 core/meta；T/M是原组键前缀，不是其他模块owner。同名PCH按完整路径区分，RTLayer.inl及五个metaadjust头均保留，不按扩展名推零方法。

<a id="module-reconciliation"></a>

## 模块有限文档对账（已闭环）

[对账证据](module-reconciliation.md)覆盖原 21 组／33 文件的有限交付入口（15 方法组／25 文件，6 支持组／8 文件）。上方滚存为历史口径；`CAdjustObject` 原有八条 Reviewed，历史少入一条，统一作一次 **+1 已定位／+1 有限静态 Reviewed** 的账面校正，**220／219 → 221／220**，不是新增审查。`M03a:387` 已含于 M03 的 **44／43**，仅已定位、仍 `NotReviewed`／`NeedsEvidence`，原框不勾、待证不关闭。`Confirmed`／`NotImplemented` 净增 0。

完整方法分母仍 `Unknown / MethodInventoryIncomplete`；组及三个子门、六子域、模块及全局正式门不变，四格 `NotRun`，`Stage3=GlobalLocked`。这不是完整覆盖或验收，唯一后继仍由[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)调度。

## 模块与互斥子域父项

- [ ] M09 模块审查/验收完成：六子域和全部验收门完成才可勾。
  - [ ] A 配置/聚合：6组8文件；T03/T06/T07/M04/M05/M14。
  - [ ] B 基础目标：2组4文件；T01/T02。
  - [ ] L 层：1组2文件；T04。
  - [ ] G 裁剪/调整：6组7文件；T05/M06/M07/M08/M09/M10。
  - [ ] D 桌面目标：2组4文件；M01/M02。
  - [ ] I 聚合/位图/迭代：4组8文件；M03/M11/M12/M13。

## 分页与创建覆盖对账

| 页 | 原组集合 | 组/文件 | 来源 |
|---|---|---:|---|
| [001](checklist-001.md) | T01–T07、M01–M14 | 21/33 | queue-001、files-001 |

targets为7组12文件，meta为14组21文件；12双文件组+9单文件组=33文件。六域组数6+2+1+6+2+4=21，文件数8+4+2+7+4+8=33。组页保留各确切fileId集合，每个原文件仅出现一次；每组稳定任务ID、原queue链接和三个缩进未勾子门齐全。
上述仅创建层对账，不从物理分母推导方法数，不预造空方法页或review。完整签名、定义行、条件分支、模板/宏/内联、共享定义及包含者去重待实际展开；零方法须证据，无法解析保持NeedsEvidence；Unmapped不跳审，不凭无同名命中判缺实现。

## 模块验收门

- [ ] 所有组完整展开；每个文件回连到方法或支持处置，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly去重并说明边界。
- [ ] 非方法支持/生成/构建/数据文件有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响及下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

## 调度边界

C09–C10 清单创建及 M01-B004 为历史，不作为本页当前调度。唯一续接见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)，后继仅登记；全部模块阶段二达门前第三阶段全局锁定，达门后仍须独立授权。
只读指定源码范围，只修改审计文档并实际回读；不子委派，不使用终端，不执行脚本或启动程序／沙盒，不构建／测试／发布，不修改源码、配置或 artifacts。
