# R05/D04：mediaeventproxy 有限既有文档对账

[D 队列](../../plans/m01-av/queue-d.md) · [物理库存](../../inventory/m01-av/files-001.md) · [完整签名/声明/映射](../../inventory/m01-av/methods-d04-001.md) · [真实框](../../checklists/m01-av/methods-d04.md) · [I004](../../issues/m01-av/M01-AV-I004.md)。owner M01/F037 `core/av/mediaeventproxy.cpp`、F038 `mediaeventproxy.h`；按既有本地定义和宏调用点对账，不推实际配置。物理库存 NE/P/待建为历史状态，与专属库存并存；P02-R1 不另计。

| F037 依次键 | 定义与报告 | 候选 `Core/Av/MediaEventProxy.cs` 既有范围 |
|---|---|---|
| M001–M004 | Shutdown 126–134 [R001](M01-D04-R001.md)；构造 139–149 [R002](M01-D04-R002.md)；析构 151–160 [R003](M01-D04-R003.md)；Init 172–191 [R004](M01-D04-R004.md) | 73–80、24/28–39、83–108、7–39；创建失败、关闭与准入不闭合。 |
| M005–M008 | RaiseEvent 40–68 [R005](M01-D04-R005.md)；字符串重载 80–124 [R006](M01-D04-R006.md)；项 Create 203–235 [R007](M01-D04-R007.md)；HrFindInterface 247–271 [R008](M01-D04-R008.md) | 42/46–71、43–71、46–71/110–147、110–147；默认参数在头声明，不重复；COM身份合并待证。 |
| M009–M012 | Run 283–376 [R009](M01-D04-R009.md)；项构造 378–394 [R010](M01-D04-R010.md)；项析构 396–407 [R011](M01-D04-R011.md)；项 Init 409–423 [R012](M01-D04-R012.md) | 112–134/149–172、46–71/110–147、135–146、43–71/110–147与下游149–172；字符串同步复制失败/包与处置合同待证。 |

F038 M001–M006 为 h:69 → M11 MemUtils.h:230–235 六个分配实体：[R013–015](M01-D04-R013-015.md)对应 M001–M003、[R016–018](M01-D04-R016-018.md)对应 M004–M006，各文档三个专属段。标量 new 有候选 58–59/110，数组/标量释放、placement 清零与失败 WPFFree 没有由 110–147/58–69 证明的对应分配域。F038 M007–M009 为 h:72 → milcom.h:54–57 的 AddRef/Release/QueryInterface，[R019–021](M01-D04-R019-021.md)各专属段；候选 50/110–147 的代理引用/Dispose 不证明项 COM 计数与身份。基础宏体、Internal* 及 D02/D03 依赖归各 owner；Run 实体在 F037-M009。

F037 M001–M012 与 F038 M001–M009 对应12份单方法、3份三段报告及21个真实 Reviewed[x]；六向差集仅限既有文档为空。真实框宏节导言概括 NeedsEvidence，逐行以库存和专属段为准（F038-M001 CandidateMapped 且合同待证）。F038 配对声明不重计，[D001–D004 支持页](d04-declaration-support.md)四项 private 禁复制/赋值与四个真实支持勾只确认分类，不新增方法；历史总数 83 非当前索引。

S001–S005、PCH/WPP/Mt、SDK/SAL/调用约定、DBG/PERFMETER/new/架构和实际配置 Unknown。原→候选缺项 COM 身份、分配域、包/字符串失败、关闭准入、取消及完成责任；候选→原缺 Enqueue/BuildPacket、在途 callback 和处置/新增实体的逐项 owner 链。最小补证另派：真实业务提交→取消/排空/最终处置及 ABI 包责任；I004 不关闭，正式父门不勾。有限组 +1、键 +21；组外片及 known/Reviewed/Confirmed/NotImplemented 不变。四格 NotRun，Stage3GlobalLocked。
