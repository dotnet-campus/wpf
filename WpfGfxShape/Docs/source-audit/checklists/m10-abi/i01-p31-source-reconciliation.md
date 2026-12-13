# I01-P31 原文件差集与项目纳入对账

Owner `M10-S2-I01` · [领取](i01-p30-resource-interface.md#next) · [物理账](../../inventory/m10-abi/files-002.md#L26) · [队列](../../plans/m10-abi/queue-001.md#L46) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p31-next)。仅原 `src/Microsoft.DotNet.Wpf/src/WpfGfx/include/exports.cs` 的局部覆盖对账；不把别处的 partial、本地候选或同名文件合进 I01。

| 已核职责 | 既有包 | 既有显式键 |
|---|---|---:|
| 锁与复制 | P01 | 3 |
| `Channel`（含属性访问器） | P06–P11 | 24 |
| `Resource`、`ResourceHandle` | P12–P13 | 5 + 3 |
| 泛型和非泛型 Map（含各自 Entry） | P14–P17 | 8 + 8 |
| `MultiChannelResource` | P18–P19 | 9 |
| `CompositionNode`、视口、`Visual3DNode` | P20–P25 | 14 + 3 + 5 |
| `CompositionTarget`、尾部两个通知 | P26–P29 | 8 + 2 |

按原账已勾行与已有职责片重算得 **92 个既有显式键**，未发现这些片间的重复结转；P08/P17 等处的再引用不增加定义。P01–P04 的 19 个导入、P05 消息布局、P30 七个无体接口声明分账。常量、字段初值、无显式本体的聚合或包装、注释及候选边不造原 methodId。只读文本筛查了 `#if/#endif`：`ENFORCE_CHANNEL_THREAD_ACCESS` 的基类和两处访问检查、`DEBUG` 的 Resource 诊断字段/检查与泛型 Map 断言已分别落在既有职责片；不按分支重计，不宣称已解算编译配置。到达 EOF 与上述局部对账不构成正式分母证明。

项目纳入边界：`PresentationCore/PresentationCore.csproj:18–20,34–41` 禁默认项目项并明确列 `$(WpfCommonDir)\Graphics\exports.cs`，不等于此 I01 路径；实读 `Common/Graphics/exports.cs:55–105` 可见同形但异行锁与复制方法，不能按 basename 合并。仓库 `src/Microsoft.DotNet.Wpf` 内按直接 `include/exports.cs` 或反斜杠拼写搜索未获纳入边；`WpfGfx` 内 `exports.cs` 文字命中未提供该项的直接 Compile 边。这不能排除间接属性、共享项或生成桥接；I01 `NeedsEvidence` 保留有效项目纳入、生产绑定、跨 owner 映射和既有逐包待证。后续查静态导入链与内容来源，再判有效配置，不执行构建或生成器。

本次仅对账：方法 +0／+0，支持包、导入均不增。I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I02-P01：按原队列从 `WpfGfx/include/gencode.pl` 入口的参数解析与输入契约做第一有界只读支持片；只读脚本文本，绝不执行，不代替 I01 项目纳入待证。
