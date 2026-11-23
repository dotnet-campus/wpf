# R03/B07 E003：F080 第三片有限既有文档定义对账

## 范围与输入

仅 [queue-b B07](../../plans/m01-av/queue-b.md)、[展开队列 E003](../../plans/m01-av/b07-expansion-queue.md)指定的 F080 `wmpstateengine.cpp` cpp:1164–1249，M01-F080-M033–M035。[物理库存](../../inventory/m01-av/files-002.md#L44-L45)登记 F080/F081；定义唯一 owner 为 F080/B07、`CWmpStateEngine`，F081 `WmpStateEngine.h` 是本片三条配对声明的 owner，不重复计入定义。F082 归 B08。本片不包含 M032、M036、后续片或 F081 定义/宏。

## 逐键核对

下表中 M033–M035 均带 `M01-F080-` 前缀。签名保留 SAL，均非 static、无 const 限定或默认参数。库存003记载本段无显式 `#if/#else`，不据此认定实际配置闭合。D 为[库存003](../../inventory/m01-av/methods-b07-003.md)唯一 `SourceLocated`、`Reviewed/Reviewed` 定义键，R 为一份报告中的专属段，C 为[复选页003](../../checklists/m01-av/methods-b07-003.md)的真实 `Reviewed[x]`（非验收框）。

| 键与完整定义签名 | F080 定义（签名）／F081 声明 | D / R / C |
|---|---|---|
| M033 `HRESULT CWmpStateEngine::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppISurfaceRenderer)` | cpp:1164–1183（1164–1168）；h:205–208 | D9 / [R M033](M01-B07-M032-M036.md#m033--getsurfacerenderer)（16–23）/ C6 `[x]` |
| M034 `void CWmpStateEngine::NeedUIFrameUpdate(void)` | cpp:1194–1201（1194–1198）；h:210–213 | D10 / [R M034](M01-B07-M032-M036.md#m034--needuiframeupdate)（25–32）/ C8 `[x]` |
| M035 `HRESULT CWmpStateEngine::Shutdown(__in int placeholder)` | cpp:1212–1249（1212–1216）；h:197–200 | D11 / [R M035](M01-B07-M032-M036.md#m035--shutdown)（34–41）/ C10 `[x]` |

由各报告段和各已勾方法框反查，签名、范围及物理 owner 均回到同一库存键。D=R=C={M033,M034,M035}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片已读文档。共享报告的 M032 和 M036 段不计入本片；候选锚点不计作原定义键。

## 报告证据与双向缺口

R 文件锚点指 `Core/Av/VideoSlave.cs`，C 文件锚点指 `Core/Av/IndependentMediaIdentity.cs`（下列文件缩写与上表集合无关）。以下只转记报告的原体、头声明及候选局部范围；前序桥接/通知/清理核读为报告所述交接，并非本次重新读源码或完整调用链证明。[I017 对应三项](../../issues/m01-av/M01-AV-I017.md#L268-L270)和三个方法验收框均未勾。

| 键 | 报告已记录的局部证据 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M033 | 原 wrapper 成功且空才取 dummy；R:197–208 `GetSurfaceRenderer` 清空输出、released 报错、非空 AddRef；R:178–195 `EndComposition` 释放 | player-provider 真实入口、dummy/成功 null、关闭与错误优先级、COM/托管输出引用合同 | 当前合成 renderer、成功 null 和 `EndComposition` 释放的原层归属；不能把 VideoSlave 当成已证 provider |
| M034 | 原 void 转发 `CompositionNotifier`；C:599–609 `RequestUiFrame`、611–612 `UiFrame`、583–597 `OnFrame` 展示候选请求代登记/消费与通知 | 请求合并、无新帧/关闭竞态、唤醒、错误与真正合成确认 | 候选请求代、旧 owner 过滤及错误结果对应的原消费者/可观察合同；通知不等于合成确认 |
| M035 | 原更新状态、忽略 `RemoveOcx` 错误、释放 DXVA、通知并取消 owner 队列后返回 S_OK；C:959–960 `Shutdown`、819–863 `BeginClose`、892–896 `CompleteCloseAsync` 区分逻辑 Closed 与异步排空 | 重复关闭、注册/回调与线程/事件寿命、DXVA/owner 释放、同步成功与异步失败的对应 | 候选 terminal、代际失效及异步任务排空的原责任归属；不强配 placeholder，不断言无泄漏 |

F081 三个配对声明仅作签名和 owner 佐证，计入0；其他仅声明/纯虚、宏模板及实例不在本片。生成、实际编译/链接配置、DBG/WPP、SDK/PCH、继承/ABI 和支持闭包仍 Unknown / Pending；CandidateOnly 全量反查及候选双向覆盖仍 Pending / NeedsEvidence，不填零。

质量差异只登记：物理库存 F080/F081 的 `NE/P/待建`、展开队列的旧 `NotReviewed` 总述，不覆盖逐键局部 Reviewed 记录；库存/复选页003的旧计数及 M037「下一未审」不是当前对账计数或续接。未修正这些历史页。后续验收的最小补证范围为 provider 输出与释放、UI 请求到实际合成、关闭到资源排空的原/候选对应，以及各自实际配置；本片不补证、不修复。I017 仍 NeedsEvidence；Confirmed 新增0、NotImplemented 新增0，不判 Equivalent 或 Passed。

## 交付与唯一续接

E003 三个既有键有限对账完成；独立片+1、组+0、known+0/Reviewed+0。B07 E001–E003 共三片35键（12+20+3）；组仍16/51、余35组含B07，有限对账累计255+35=290键，不宣称85物理文件均已核。M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。只同步 E003 有限子门；方法验收、B07 整组、R03、M01 及全13模块阶段二父门保持未勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同不变。未读改源码，未运行、构建、测试、使用终端或脚本、再委派或处理 artifacts。

唯一下一待单独领取：**R03/B07 E004，F080 cpp:1255–1290，M01-F080-M036–M037（HrFindInterface、Run）**有限既有文档定义对账；按[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)交独立短账并回读。本次未执行 E004；E005 及后续片、F081 定义/宏、B08 和 Balance/Rate 不自动开放。
