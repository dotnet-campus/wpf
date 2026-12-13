# M10 I01–I05 问题与待证双向对账

[原组账](checklist-003.md#i01-task) · [模块差集](module-candidate-issue-difference.md) · [唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。以原账 P 包为清单，核 `NeedsEvidence`、待证措辞和既有编号；只查文档命中及其归口，不复审行为。I01–I05 未命中独立编号；P 标记不是问题 ID。下文只闭合证据到原组的回链，各项仍开放。

<a id="i01-issues"></a>
## I01：托管前端（M10-S2-I01）

[原组](checklist-003.md#i01-task) 的 P01–P31 对应以下 12 个追踪簇。每行回该 owner；原生通道、协议消费及 M12 生成布局只作交叉证据。不得从同名声明推出实际纳入或绑定。[P31 纳入与配置证据](i01-p31-frontend-source-config-delta.md)已处置该簇限定静态余边，有效纳入、生成与绑定留原簇；P01–P05 的两簇另见[锁、导入与消息直接证据](i01-p01-p05-direct-import-message-delta.md)；P06–P11 三簇见[通道寿命、提交、记录器与通知](i01-p06-p11-channel-direct-delta.md)。P12–P19、P30 的 3 簇见[资源键、映射容器与分发](i01-resource-map-dispatch-delta.md)。P20–P25 两簇见[视觉树与 3D](i01-visual-tree-3d-direct-delta.md)。P26–P29 最后一簇见[窗口、目标与策略事件](i01-p26-p29-window-policy-direct-delta.md)。累计处置 12 簇限定直接静态余边；12 个正式簇均继续开放。

| 待证来源 | 影响及下一只读静态动作 | 正式递延 |
|---|---|---|
| [P01](i01-p01-lock-copy-resource-imports.md#L6-L9) | 对接锁进入／退出、线程、复制缓冲域及资源输出声明与原生消费 | 实际绑定、线程配对、缓冲边界及引用归属 |
| [P02](i01-p02-channel-imports.md#L14)／[P03](i01-p03-command-imports.md#L7)／[P04](i01-p04-channel-message-imports.md#L7)／[P05](i01-p05-message-layout.md#L8) | 对照 19 个导入的 P01–P04 原声明链和 M12 消息布局；保留枚举、保留位、嵌套尺寸、未表示消息及数组形状 | 实际 DLL／入口、x86/x64 消息长度及封送、错误传播和句柄合同 |
| [P06](i01-p06-channel-lifetime.md#L13)／[P07](i01-p07-channel-submit.md#L12) | 沿连接、分区、`MediaContext` 与批队列核关闭责任、提交失败与同步完成点 | 实际线程、关闭失败后所有权与可观察呈现 |
| [P08](i01-p08-channel-resources.md#L12)／[P09](i01-p09-channel-command.md#L13)／[P10](i01-p10-channel-safehandles.md#L8) | 对照句柄表、分段记录器、媒体桥接和丢批路径，追复制提交、缓冲寿命与 SafeHandle 转交 | 有效线程条件、失败回滚与读写槽、调用期保活及丢批释放 |
| [P11](i01-p11-channel-notifications.md#L10) | 由原生入口、候选状态及调用方核窗口停用、等待／断开、队列与缓冲声明 | 实际交错、消息封送、长短缓冲消费 |
| [P12](i01-p12-single-channel-resource.md#L11)／[P13](i01-p13-resource-handle.md#L9) | 追值复制别名、锁、零哨兵和句柄表释放 | 实际 `ref` 封送、最后引用、调试约束和键失效 |
| [P14](i01-p14-generic-map-core.md#L11)／[P15](i01-p15-generic-map-read.md#L9)／[P16](i01-p16-map-core.md#L11)／[P17](i01-p17-map-read.md#L9) | 配对调用者键域、索引、锁与结构复制；保留空键、零值、共享别名和候选快照疑点 | 有效调试／头标记、失败约束、并发枚举及跨读取一致性 |
| [P18](i01-p18-multichannel-lifetime.md#L9)／[P19](i01-p19-multichannel-query.md#L12)／[P30](i01-p30-resource-interface.md#L10) | 追具体资源实现、拥有者锁和源批；核接口分发、原生成功而记录失败时归属及枚举边界 | 实际引用、复制交付、枚举一致性及候选对应 |
| [P20](i01-p20-visual-properties.md#L13)／[P21](i01-p21-visual-render-properties.md#L11)／[P22](i01-p22-visual-children.md#L9)／[P23](i01-p23-visual-guidelines.md#L9) | 核属性、渲染／裁剪标志、树变更及指导线的路由、记录器、协议和消费声明 | 栈数据复制时点、索引／非有限值、提交顺序、引用及分段失败状态 |
| [P24](i01-p24-viewport3d.md#L9)／[P25](i01-p25-visual3d.md#L11) | 追 3D 协议到子树消费与提交链、零键、父关系和监听 | 真实布局、批顺序、失败状态与所有权 |
| [P26](i01-p26-hwnd-target.md#L8)／[P27](i01-p27-generic-target.md#L10)／[P28](i01-p28-window-settings.md#L8)／[P29](i01-p29-tail-notifications.md#L8) | 对接 HWND／通用目标、DPI 与窗口路由、批队列和显示策略；ETW 消费者未定位不判缺实现 | 指针／句柄位宽与寿命、窗口重排、透明／颜色／软件路径、策略及事件观察 |
| [P31](i01-p31-source-reconciliation.md#L15-L17) | 追静态导入、共享项及生成接线；`Common/Graphics/exports.cs` 不是 `include/exports.cs`，区分两者来源；核线程宏与 DEBUG 的配置入口 | 有效 Compile 纳入、构建选支、生产绑定和跨 owner 映射 |

<a id="i02-i05-issues"></a>
## I02–I05：生成及声明支持

原组号为 `M10-S2-` owner 后缀。I02 保留生成器，I03 保留项目与发布，M12 仍持生成产物；I04/I05 不领用消费者本体。[I02／I03 生成发布证据](i02-i03-schema-generation-support-delta.md)已处置三簇限定仓内前置与声明缺口；有效生成、实际产物和行为保留。

| 原组 | 待证来源与下一只读静态动作 | 正式递延 |
|---|---|---|
| [I02](checklist-003.md#i02-task) | [P01](i02-p01-generator-entry.md#L10)／[P02](i02-p02-generator-blocks.md#L10)：追环境、schema 触发、外部嵌入、模板终止及写出责任 | 生效工具链、实际包含、部分输出处置、头部及消费者 |
| [I02](checklist-003.md#i02-task) | [P03](i02-p03-generator-csharp.md#L9)／[P04](i02-p04-generator-cpp-reconciliation.md#L7)：原 schema 对照 M12 静态产物，两侧输出、共享状态和宏／数值边界各留来源 | 有效模板选支、写出失败、产物消费及 C#/C++ ABI |
| [I03](checklist-003.md#i03-task) | [P01](i03-p01-graphics-include-project.md#L9)：[有界核查已交付](module-support-effective-input-gate.md)：缺历史导入及可回配材料，等待明确输入，不重复查找 | 生效导入、目标/Copy 和消费为静态验收待证；增量及行为观察另列 |
| [I04](checklist-003.md#i04-task) | [P01](i04-p01-internal-guids.md#L16)：[静态处置](i04-guid-storage-consumption-delta.md)：头路径、宏配置、存储候选与直接 QI 消费 | 有效宏、唯一存储、跨项目链接、GUID 身份与引用 |
| [I05](checklist-003.md#i05-task) | [P01](i05-p01-string-readonly-annotations.md#L9)／[P02](i05-p02-pointer-count-annotations.md#L7-L10)／[P03](i05-p03-string-fallback.md#L9)：[静态处置](i05-sal-consumer-contract-delta.md)：基础宏与选支边界、计数单位、只读/可空及替代空宏的直接消费 | 实际 SDK 展开、适用配置及分析效果 |

**有限闭合集：** I01 31 包／12 簇，I02–I05 9 包／5 簇；共 **5 组／40 包／17 个开放追踪簇**。各 P 包有归口，各簇均回原证据和 owner，正式父项不重计。没有新增定位、Reviewed 或正式通过；未核候选全集与模块问题差集不报零。四格 `NotRun`，`Stage3=GlobalLocked`。
