# M02-S2-Q46：UCE 图层类型证据账

[签名与支持](../../checklists/m02-composition/methods-q46.md) · [续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q46。

<a id="q46-b01"></a>
## B01 · 图层构造（独占）

F083:M001（30–63）清目标/输出指针及 offset 标志，保存 alpha、mask/effect/shape 指针（无 AddRef），按输入复制 bounds 或置空；两个矩阵字节清零，不是单位矩阵，比例为一、中间尺寸为零、dummy 为假。未显式写位置/DBG 坐标。`drawingcontext.cpp:2757,2956,5215` 有带参数、默认及仅 bounds 的调用；`GeneratedVisualRenderer.cs:7–14` 的托管 ImageDraw 记录图层动作，不证同布局与初始化。待核无界限与空界限区别、借用寿命、后续填充矩阵/位置及两架构 ABI。

<a id="q46-s01"></a>
## S01 · 条件布局与图层消费

F083:14–15 为前置声明；65–109 的目标/输出、蒙版、边界和效果中间值由 B01 提供部分初态，Q14 的 `drawingcontext.h:411–414` 按值传 CLayer；`drawingcontext.cpp:3469,3643` 记录/读取 DBG_ANALYSIS 坐标，107–109 唯一本地布局分支，非架构宏。`uce.h:67` 聚合；隐式成员不另计。候选 ImageDraw 与绘制会话只提供语义近邻。待核实际字段对齐、指针宽度、调试开关及资源释放；不从缺产物推定等价。

<a id="q46-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L46) ↔ [队列](../../plans/m02-composition/queue-002.md#L30) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q46-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q46.md) ↔ 本账。F083 一构造及一支持片，均已勾；字段、预处理分支和外部消费者不增键。本组无遗漏、重复、未分派。M02/F/Q46 保留实际配置、布局、对象寿命及候选映射待证；四格 NotRun，父门未勾，Stage3GlobalLocked。
