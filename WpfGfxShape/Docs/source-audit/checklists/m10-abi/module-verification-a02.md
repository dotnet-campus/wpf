# M10 模块核验 — A02 基础画刷

[详细规则](../rules.md#紧凑交付约定q08-试点推广) · [模块核验](module-static-verification.md) · [物理清单](../../inventory/m10-abi/files-001.md#L15-L16) · [原队列](../../plans/m10-abi/queue-001.md#L13) · [原组](checklist-001.md#a02-task) · [静态收口](a02-basebrush-static-closure.md#a02-disposition)。本段只核文档，不重审源码。

## 物理、签名和支持

- `A02a api_basebrushes.cpp` 与 `A02b api_basebrushes.h` 均在原清单、队列和原组各有唯一归属 `M10-S2-A02`；物理双向差集 **0／0**。两文件均有至 EOF 的文本定义盘点，并非零方法支持文件。
- [既有组级双向对账](index.md#a02-finite-reconciliation)承载去重后的完整键集。按[盘点分批](a02-basebrushes-inventory.md#L68-L83)往返核[原组独立签名框](checklist-001.md#a02-p01-reviewed)及各批证据锚：P01–P12 分别为 2、4、1、1、1、1、5、3、1、1、1、2；合计 **23／23**（13 源＋10 头）。`A02b:147` 仅 `DBG`，非 DBG 不另立继承体。盘点减已勾、已勾减盘点均为 **0**，重复键和缺审查回链均为 **0**。沿用原签名框，不复制、不重勾。
- [支持账](a02-basebrushes-inventory.md#a02-support-boundary)与[消费收口](a02-basebrush-static-closure.md)处置 13 条配对声明、2 条纯虚声明、空缓存子类、共享模板及宏；PCH/项目项只说明文本接线，生成产物留 M12。共同缓存、资源渐变写入与软/硬渲染读出属支持边，不另计方法。旧批次的 `PendingExpansion` 是当时状态；现行原组静态父项已勾，正式验收仍未勾。

## K3 候选归属

- [K3](../../plans/m10-abi/mapping.md#L14) 是定位范围，不是候选方法清单。P01/P08 的固色、位图槽位及实现器委托只作对照；固色类型/alpha 回 [A03-P02](a03-p02-color-alpha-type.md)，位图布局/环绕回 [A03-P07](a03-p07-bitmap-tiling-wrap.md)，bitmap token 是 [P07](a02-p07-gradient-properties.md#a02-p07-ne01) 明确排除的同名边，不作 A02 渐变 token。`MilEffectList` 属 K3 邻近定位，A02 未认领其合同（效果表消费见 [I14](i14-p03-interface-consumption.md)）。
- 渐变协议资源构造、writer、`CommitGradient`／`Stops`、依赖提交及 handler/工厂回 [P02](a02-basebrushes-inventory.md#a02-p02-ne01)、[P08](a02-p08-gradient-endpoints-tiling.md#a02-p08-ne01)、[P09](a02-p09-color-data-view.md#a02-p09-ne01)、[P12](a02-p12-gradient-lifetime.md#a02-p12-ne01) 的已有对照。数组替换、纯色 opacity 分支与通用 fallback 不构成原双缓冲借用、渐变三点状态、token 或寿命的直接映射。已登记对照中误计为 A02 本地 `CandidateOnly` **0**；未登记 A02 本地 `CandidateOnly` 键。未穷尽候选生产路径，A02 完整候选差集仍 `Unknown`，不由未命中推 `NotImplemented`。

## 问题与待证往返

[原组各批未勾框](checklist-001.md#a02-p01-reviewed)与[权威账回链](index.md#a02-finite-reconciliation)指向以下 12 个既有 `NE01` 证据锚，按 P01–P12 批键各计一次，唯一 owner 均为 `M10-S2-A02`。问题目录中未命中这些完整批待证键或该 owner；原组证据承载处置，不据此称无问题。

| 既有待证 | 静态余差处置及未决影响 |
|---|---|
| [P01](a02-basebrushes-inventory.md#a02-p01-ne01)／[P02](a02-basebrushes-inventory.md#a02-p02-ne01) | [直接余差已处置](a02-p01-p05-direct-gradient-data-delta.md)：平铺、SourceOver 和采样前置分列；真实派发、采样桥和视图替换可见性仍待证。 |
| [P03](a02-p03-set-colors.md#a02-p03-ne01)／[P04](a02-p04-add-color-with-position.md#a02-p04-ne01)／[P05](a02-p05-copy-from.md#a02-p05-ne01) | [直接余差已处置](a02-p01-p05-direct-gradient-data-delta.md)：已有带位置 stop 生产链、空/单/多、别名及各失败点已区分；候选实际生产与失败观察状态仍待证。 |
| [P06](a02-p06-apply-opacity.md#a02-p06-ne01)／[P07](a02-p07-gradient-properties.md#a02-p07-ne01)／[P08](a02-p08-gradient-endpoints-tiling.md#a02-p08-ne01) | [直接余差已处置](a02-p06-p08-direct-gradient-render-delta.md)：补协议接入、缓存的在用／非在用分支与硬件焦点消费；实际取值、失效观察、DBG 与绘制绑定留待证。 |
| [P09](a02-p09-color-data-view.md#a02-p09-ne01)／[P10](a02-p10-brush-set-colors.md#a02-p10-ne01)／[P11](a02-p11-brush-add-color-with-position.md#a02-p11-ne01)／[P12](a02-p12-gradient-lifetime.md#a02-p12-ne01) | [直接余差及总对账已处置](a02-p09-p12-direct-lifetime-and-definition-reconciliation.md)：区分成员借用、更新失败与 token、提前清缓存与析构；真实调用、持有与观察状态留待证。 |

已登记待证：框减证据 **0**、证据减框 **0**、重复 owner **0**，未关闭 **12**，不另计组验收框。正式取证仍须另获授权：冻结有效 DBG/非 DBG、宏/模板/生成配置，确认实际装接；确有原生边界时核 x86/x64 布局、返回/调用约定与槽位，并在真实绑定下核验可见状态、失败与清理。静态可追的边不宣称已穷尽，也不一律转成运行递延；不新增 Confirmed 或 NotImplemented。

## 处置

A02 完整职责段完成证据核验，方法 **+0／+0**。仅将既有 A02 交付纳入模块核验，不改正式父门、问题状态或物理差集。完整方法分母仍 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。唯一后继由[动态账](../../reviews/m01-av/index.md#m10-module-static-verification-next)登记。
