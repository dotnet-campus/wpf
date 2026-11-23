# R04/C04：PresenterWrapper 有限既有文档定义与配对声明对账

范围：[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)、[C04 队列](../../plans/m01-av/queue-c.md#L11)、[物理库存](../../inventory/m01-av/files-002.md#L14)、[类型与去重](../../inventory/m01-av/types-c04.md)。仅对账 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/` 下 F050 `PresenterWrapper.cpp` 与 F051 `PresenterWrapper.h` 的既有记录；不读取原件或候选源码。revision/hash Unknown。

## 定义键、配对声明与专属证据

表内 Mnnn 均为 `M01-F050-Mnnn`；每行唯一物理定义 owner=F050，唯一库存状态 `SourceLocated / Reviewed（有限静态）`，真实框均 `[x]`。F051 栏为同签名声明窗口，不是定义；类型库存未列文本条件分支，不造配置副键，实际配置 Unknown。候选窗口沿用各报告，不把局部或声明扩大为完整合同。候选路径均相对 `WpfGfxShape/Code/WpfGfxShape/Core/`：A=`Av/VideoComposition.cs`，B=`Av/VideoSlave.cs`，P=`Av/IndependentVideoPlaybackOwner.cs`，F=`Av/IndependentVideoFrameOwner.cs`，S=`Av/MediaFoundationSample.cs`，G=`GeneratedMediaPlayerResource.cs`。

| 定义键 / 完整签名 | F050 定义 / F051 声明 | 库存 / 真实框 | 专属报告 / 候选证据窗口 |
|---|---|---|---|
| M001 `PresenterWrapper::PresenterWrapper(__in UINT id)` | 9–19 / 10–12 | [001:7](../../inventory/m01-av/methods-c04-001.md#L7) / [001:5](../../checklists/m01-av/methods-c04-001.md#L5) | [M001](M01-C04-M001.md)：A 1–58；B 1–109，构造 44–48，更新只到 109 |
| M002 `PresenterWrapper::~PresenterWrapper(void)` | 21–28 / 14–16 | [001:8](../../inventory/m01-av/methods-c04-001.md#L8) / [001:6](../../checklists/m01-av/methods-c04-001.md#L6) | [M002](M01-C04-M002.md)：B 1–109、107–226、212–233（结束 178–195、最终释放 212–232）；G 75–155 |
| M003 `HRESULT PresenterWrapper::Init(void)` | 30–37 / 18–21 | [001:9](../../inventory/m01-av/methods-c04-001.md#L9) / [001:7](../../checklists/m01-av/methods-c04-001.md#L7) | [M003](M01-C04-M003.md)：A 1–58；B 1–109、107–226、212–233（更新体按本报告 51–112）；G 75–155 |
| M004 `void PresenterWrapper::BeginScrub(void)` | 39–61 / 27–30 | [001:10](../../inventory/m01-av/methods-c04-001.md#L10) / [001:8](../../checklists/m01-av/methods-c04-001.md#L8) | [M004](M01-C04-M004.md)：A 1–58；B 132–176；P 47–77、187–219、221–290 局部 |
| M005 `void PresenterWrapper::EndScrub(void)` | 63–85 / 32–35 | [001:11](../../inventory/m01-av/methods-c04-001.md#L11) / [001:9](../../checklists/m01-av/methods-c04-001.md#L9) | [M005](M01-C04-M005.md)：A 1–58；B 114–195；P 47–77、187–219、221–290 局部 |
| M006 `void PresenterWrapper::BeginFakePause(void)` | 87–108 / 37–40 | [001:12](../../inventory/m01-av/methods-c04-001.md#L12) / [001:10](../../checklists/m01-av/methods-c04-001.md#L10) | [M006](M01-C04-M006.md)：P 47–77、173–219、221–290 局部；F 13–33、35–44 入口；A 1–58；B 132–195 |
| M007 `void PresenterWrapper::EndFakePause(void)` | 110–132 / 42–45 | [001:13](../../inventory/m01-av/methods-c04-001.md#L13) / [001:11](../../checklists/m01-av/methods-c04-001.md#L11) | [M007](M01-C04-M007.md)：P 47–77、173–219、221–290 局部；A 1–58；B 132–195；F 13–33、35–44 入口 |
| M008 `void PresenterWrapper::BeginStopToPauseFreeze(void)` | 134–156 / 47–50 | [002:7](../../inventory/m01-av/methods-c04-002.md#L7) / [002:5](../../checklists/m01-av/methods-c04-002.md#L5) | [M008](M01-C04-M008.md)：P 47–77、173–219、221–290 局部；A 1–58；B 132–195；F 13–33、35–44 入口 |
| M009 `void PresenterWrapper::EndStopToPauseFreeze(bool doFlush)` | 158–180 / 52–55 | [002:8](../../inventory/m01-av/methods-c04-002.md#L8) / [002:6](../../checklists/m01-av/methods-c04-002.md#L6) | [M009](M01-C04-M009.md)：P 47–77、173–219、221–248 局部；A 1–58；B 132–195 |
| M010 `HRESULT PresenterWrapper::GetSurfaceRenderer(__deref_out_opt IAVSurfaceRenderer **ppISurfaceRenderer)` | 182–208 / 60–63 | [002:9](../../inventory/m01-av/methods-c04-002.md#L9) / [002:7](../../checklists/m01-av/methods-c04-002.md#L7) | [M010](M01-C04-M010.md)：B 5–27 声明、132–195；A 1–58；实际 provider 待证 |
| M011 `DWORD PresenterWrapper::DisplayWidth(void)` | 210–233 / 68–71 | [002:10](../../inventory/m01-av/methods-c04-002.md#L10) / [002:8](../../checklists/m01-av/methods-c04-002.md#L8) | [M011](M01-C04-M011.md)：P 294–303；S 235–267；A 1–58；B 5–27、132–195 |
| M012 `DWORD PresenterWrapper::DisplayHeight(void)` | 235–258 / 73–76 | [002:11](../../inventory/m01-av/methods-c04-002.md#L11) / [002:9](../../checklists/m01-av/methods-c04-002.md#L9) | [M012](M01-C04-M012.md)：P 294–303；S 235–267；A 1–58；B 5–27、51–114 |
| M013 `void PresenterWrapper::SetPresenter(__in EvrPresenterObj *pEvrPresenter)` | 260–306 / 78–81 | [002:12](../../inventory/m01-av/methods-c04-002.md#L12) / [002:10](../../checklists/m01-av/methods-c04-002.md#L10) | [M013](M01-C04-M013.md)：B 5–27、51–114、212–232；A 1–58；P 47–77、173–219、305–320 |

正向逐键核两页库存、13 份独立报告专属段及两页 13 个真实 Reviewed 框；反查每份报告的 methodId 和每个已勾签名的定义 owner。D（库存定义键）= R（专属报告键）= C（真实 Reviewed 键）= {F050 M001–M013}；D−R、R−D、D−C、C−D、R−C、C−R 仅在上述文档集内均为空。报告转引相邻定义、外部调用或候选声明不另计。B 的 ProcessUpdate 窗口/末端按报告分别记录（M001 局部、M003 标作 51–112、M012/M013 标作 51–114），不据此判定统一源码边界；不影响真实定义键匹配。

## 去重、质量差异与待证

- F051 的 13 个声明按限定名和参数逐键回连 F050；既有清单无额外仅声明/纯虚方法、独立 inline、模板或本地方法生成宏实例。隐式成员、字段与外部类型/锁、COM 引用、EvrPresenter、SampleScheduler、SampleQueue 和设备所有权是支持，不并入 C04，也不提前计入 C05/C06/C07 或 E 组。TRACEF、IFC、RRETURN、EXPECT_SUCCESS 及接口引用辅助只作体内支持。
- `precomp.hpp`、`PresenterWrapper.tmh` 的实际包含、宏展开、生成、SDK/PCH、编译链接配置及设备支持闭包 Unknown / NeedsEvidence。物理库存已记 C04 本地定义与声明去重，但分类仍待证；[组父框](../../checklists/m01-av/checklist-002.md#L18)仍 PendingExpansion。保留原库存、报告及真实子框，不用有限账修历史文字或完成支持验收。
- 原→候选仍缺创建/Init失败与发布、析构/排空、三类冻结的计数/通知/flush、renderer 空输出及引用移交、动态尺寸 PAR/aperture、替换时状态重放和旧 presenter/设备关闭的逐项映射。
- 候选→原仍缺组合注册/回滚和最终释放、provider/renderer 所有权、seek/命令及异常完成、帧和元数据发布与关闭消费者的反向归属。各报告 N01 保持 NeedsEvidence，映射仍 CandidateOnly / NeedsEvidence；不判 Equivalent、Passed 或 NotImplemented。最小追加证据（另授权）为真实创建/发布、替换/关闭及双方直接调用者和 owner，再按冻结、输出引用与尺寸逐项闭合；不作为本轮下一任务。

## 组账、门禁与续接

本短账只计一次：**有限文档组 +1、覆盖键 +13、组外片 +0**。累计 **21/51 组（388 键）+ B07 十二组外片（113 键）= 501 键**；余 30 组含 B07，85 物理文件尚未全核。C04 Reviewed13/known13、M01 Reviewed1026/known1026 不变，known/Reviewed/Confirmed/NotImplemented 均 +0；完整分母 Unknown / MethodInventoryIncomplete。

仅同步阶段二计划的 C04 有限文档子门；C04 整组、R04、E012/支持闭包、M01 与全 13 模块阶段二父验收均未勾。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码，未构建、测试或执行，未用终端或脚本、未再次委派、未处理 artifacts。

唯一下一候选待监督者单独分派：**R04/C05（F056 `samplescheduler.cpp`、F057 `SampleScheduler.h`）有限既有文档定义、配对声明与仅声明支持对账**。输入见[阶段二计划](../../plans/m01-av/stage2-reconciliation.md) C05 项；仅备输入，未对账，不开放 C06–C07、E012/支持闭包验收或 Balance/Rate。
