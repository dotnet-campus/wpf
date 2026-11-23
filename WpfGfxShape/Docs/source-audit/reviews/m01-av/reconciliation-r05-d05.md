# R05/D05：WmpEventHandler 64 键有限既有文档对账

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [D 队列](../../plans/m01-av/queue-d.md) · [F076/F077 物理库存](../../inventory/m01-av/files-002.md#L40) · [类型与支持](../../inventory/m01-av/types-d05-001.md) · [真实方法框](../../checklists/m01-av/methods-d05.md) · [I005](../../issues/m01-av/M01-AV-I005.md)。定义 owner 为 M01/F076 `core/av/WmpEventHandler.cpp`、M01/F077 `core/av/WmpEventHandler.h`；下列行号、签名、条件和候选窗均来自既有库存和报告，不是本轮源码核读。

| 组内片 / 唯一库存 | 键与专属报告（同一范围按序逐项对应） | 真实 Reviewed[x] |
|---|---|---|
| S01 · [库存001](../../inventory/m01-av/methods-d05-001.md) | F076 M001–M026：单篇 [001](M01-D05-R001.md)、[002](M01-D05-R002.md)、[003](M01-D05-R003.md)、[004](M01-D05-R004.md)、[005](M01-D05-R005.md)、[006](M01-D05-R006.md)、[007](M01-D05-R007.md)；专属段 [008–010](M01-D05-R008-010.md)、[011–015](M01-D05-R011-015.md)；单篇 [016](M01-D05-R016.md)、[017](M01-D05-R017.md)；专属段 [018–021](M01-D05-R018-021.md)、[022–026](M01-D05-R022-026.md)。cpp:21–721 范围中的 26 个定义（精确窗、签名与头声明见逐行库存）。 | [26 框](../../checklists/m01-av/methods-d05.md#L9) |
| S02 · [库存002](../../inventory/m01-av/methods-d05-002.md) | F076 M027–M052：专属段 [027–031](M01-D05-R027-031.md)、[032–036](M01-D05-R032-036.md)、[037–041](M01-D05-R037-041.md)、[042–046](M01-D05-R042-046.md)、[047–051](M01-D05-R047-051.md)，单篇 [052](M01-D05-R052.md)。cpp:730–1152 范围中的 26 个定义。M050 为断连，不是空回调；M052 的默认参数只在头声明，不另计重载。 | [26 框](../../checklists/m01-av/methods-d05.md#L35) |
| S03 · [库存003](../../inventory/m01-av/methods-d05-003.md) | F077 M001–M003 ↔ [053–055](M01-D05-R053-055.md)，h:50–56/58–62/64–68 三个显式 `STDMETHOD` inline，返回 `E_NOTIMPL` 且不写输出；不据此标候选缺实现。M004–M006 ↔ [056–058](M01-D05-R056-058.md)，M007–M009 ↔ [059–061](M01-D05-R059-061.md)：h:35 `DECLARE_METERHEAP_CLEAR` → M11 `MemUtils.h`:230–235 六个分配/释放实例。M010–M012 ↔ [062–064](M01-D05-R062-064.md)：h:37 `DECLARE_COM_BASE` → `milcom.h`:54–57 三个 COM 实例。 | [12 框](../../checklists/m01-av/methods-d05.md#L64) |

逐键按 physical owner、签名、定义/宏实例位置、专属报告单元及真实框正反查：三页库存 64 行、23 份报告中的 64 个专属单元、64 个真实 Reviewed[x] 为同一键集合。库存↔报告、库存↔框、报告↔框六向差集仅限既有文档为空。R053–R064 是交付序号，不是 F076 方法键。F077 的 52 条配对声明只回连 F076；本组已有文档中独立仅声明方法 0。前置类型、继承/SDK 外部合同、隐式成员及共享宏模板不增键；两处宏调用点仅各计其真实实例。

物理表 `NE/P/待建` 及旧报告的阶段计数为历史口径；库存002页尾原「F077 12 项仍 NotReviewed」已改为回连库存003。逐行以专属库存、报告和真实框为准。已同步 D05 组框和队列，旧 `PendingExpansion` 不再调度。所有键为已知静态 Reviewed，候选仅相关或未映射待证，不改为 Equivalent/Passed/Confirmed/NotImplemented。

- **配置/支持**：D05-S001–S005 保持未勾。PCH、`WmpEventHandler.tmh`/WPP/Mt、SDK/SAL/调用约定、DBG/PERFMETER/new、x86/x64 ABI 及实际预处理/链接配置仍 Unknown / NeedsEvidence；宏文本与实际配置不是一回事。
- **原→候选**：`HrFindInterface`/`Invoke`、连接点回退与 IDispatch 失败输出、回调接纳/忽略、通知顺序和 HRESULT 责任、断连/在途排空、原生分配域与 COM 引用链均未闭合。
- **候选→原**：`IndependentMediaIdentity` 的 owner/代际过滤、`MediaEventProxy` 的异步队列及 Completion、媒体身份/事件代理 ABI 和最终释放，未逐项追到对应原 owner、消费者或明确的 CandidateOnly 处置。最小正式补证另派：原 Advise→回调→断连/Unadvise/最后引用与候选注册→转发→失效/排空的双向责任链，标明通知顺序和返回码归属。I005 不关闭；待证不阻塞下一有限文档组。

有限组 +1、覆盖键 +64、组外片 +0；known/Reviewed/Confirmed/NotImplemented 均 +0。仅有限子门，D05/R05/M01 与全 13 模块正式父门不勾；完整分母 Unknown / MethodInventoryIncomplete。x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun；Stage3GlobalLocked。仅文档，无源码读改、构建测试或执行、终端脚本、再委派及 artifacts 处理。
