# M02-S2-Q40：旧版 ETW 数据证据账

[支持清单](../../checklists/m02-composition/methods-q40.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q40。

<a id="q40-s01"></a>
## S01 · 容器与等待布局

F074:1–17 自述供 XPerfInfo 独立解码旧 ETW，不是完整应用清单；未据此推定当前构建消费。18–91 同为 eventID=1/版本0/level1，以各 GUID 和分类区分：GPC 起止空载荷；GPS 起止空，Info 四个 UInt32 后接 SyncQPC UInt64；WFVB End 是两个 UInt32；WFW End 是 WorkType UInt32。XML 无代码体。原 `src/Microsoft.DotNet.Wpf` 搜索文件名及 GPC/QPC_FAILURE 键只命中清单，不据此认定生产者不存在；待用有效提供器/解码样本校对 GUID、分类与字段宽度，不执行跟踪。

<a id="q40-s02"></a>
## S02 · 帧处理、呈现与统计布局（独占）

F074:92–204 六个 GUID：ProcessFrame 起止空、Info 两 UInt32；Render End 一 UInt32；Present Start 四 UInt64 加一 UInt32、End 空。Tuning Info 四 UInt32；Statistics Info 前四 UInt32、末尾样本数 UInt64（不要套 Tuning 宽度）。Rate Info 的两组分子/分母、每帧刷新数及 p1 为 UInt32，三个周期字段为 UInt64，按模板顺序保留。均为 v0 旧解码布局，S01 的生产者检索边界不支持当前事件绑定；Q36 的同类时序变量仅近邻。待核各 GUID/分类实际载荷、padding 与历史解码器适用性。

<a id="q40-s03"></a>
## S03 · 帧、方案与抖动布局（独占）

F074:206–350 六个 v0 GUID：Frame 混合 UInt64 时间/刷新字段与 UInt32 的 DX、状态及 p1/p3/p4；Time 五个 UInt64；Scheme 同一 GUID 以 Info 四个 UInt32、Checkpoint 两个 UInt32 区分；Glitch Info 十个 UInt64，后接 cMonitors 和四组 DX 刷新字段（九个 UInt32）；Reset 起止与 QPC_FAILURE Info 空载荷。模板不执行脚本、不代表现在启用。S01 范围内未见实际提供器绑定；待核历史数据样本的字段顺序、宽度、分类和候选消费者。204 后至 206 前空行不另立键。

<a id="q40-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L37) ↔ [队列](../../plans/m02-composition/queue-002.md#L24) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q40-expansion-next) ↔ [支持清单](../../checklists/m02-composition/methods-q40.md) ↔ 本账。F074 全文三片涵盖 16 个 GUID（4+6+6），零本地定义；S01–S03 均勾，模板分类不是独立方法。本组无遗漏、重复、未分派。实际提供器、历史解码、有效配置及候选映射由 M02/F/Q40 保留待证；父门未勾，四格 NotRun，Stage3GlobalLocked。
