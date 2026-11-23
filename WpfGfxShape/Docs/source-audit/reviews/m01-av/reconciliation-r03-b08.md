# R03/B08：F082 四个 inline 的有限既有文档定义对账

仅核既有文档。[B08 队列](../../plans/m01-av/queue-b.md#L17)、[物理库存](../../inventory/m01-av/files-002.md#L46)与[定义库存](../../inventory/m01-av/methods-b08-001.md)均指向 `core/av/WmpStateEngine.inl`，唯一物理 owner 为 M01/F082/B08。F082:1–98（含文件尾）是前序记录，不是本轮源码核读。物理库存仍为 NE/P/待建，是与详细方法库存的文档差异，本轮不改原记录。

## 定义、报告、真实框双向核对

键前缀 `M01-F082-`；H 为 B07/F081 `WmpStateEngine.h`。前三项的 `static` 来自 private 头声明，M004 为 public 非 static；四项均 inline，既有签名未列默认实参或尾部限定。表内定位均为既有文档证据；候选仅对应报告实际窗口。

| 键与完整签名 | F082 定义（签名/体）；F081 声明与支持 | 报告专属段及候选窗口 | 库存行；真实框行 |
|---|---|---|---|
| M001 `static inline bool CWmpStateEngine::IsStatePartOfSet(__in ActionState::Enum playerState, __in_ecount(cPlayerState) const ActionState::Enum *aPlayerState, __in int cPlayerState)` | 23–45（23–30/31–45）；H580–586、`playerstate.h`23–36 | [5–12](M01-B08-M001-M004.md#L5)；`IndependentMediaIdentity.cs`6–39 | [7](../../inventory/m01-av/methods-b08-001.md#L7)；[5–7](../../checklists/m01-av/methods-b08-001.md#L5) |
| M002 `static inline bool CWmpStateEngine::EvrStateToIsEvrClockRunning(__in RenderState::Enum renderState)` | 47–71（47–52/53–71）；H574–578、`EvrPresenter.h`31–41 | [14–21](M01-B08-M001-M004.md#L14)；`IndependentVideoPlaybackOwner.cs`143–171、327–387 | [8](../../inventory/m01-av/methods-b08-001.md#L8)；[8–10](../../checklists/m01-av/methods-b08-001.md#L8) |
| M003 `static inline LONGLONG CWmpStateEngine::SecondsToTicks(__in double seconds)` | 73–81（73–78/79–81）；H602–606、`globals.h`28–36 | [23–30](M01-B08-M001-M004.md#L23)；`IndependentAudioPlaybackOwner.cs`30–61 | [9](../../inventory/m01-av/methods-b08-001.md#L9)；[11–13](../../checklists/m01-av/methods-b08-001.md#L11) |
| M004 `inline HRESULT CWmpStateEngine::AddItem(__in CStateThreadItem *pItem)` | 83–95（83–88/89–95）；H67–71 声明，H47、63–66 支持 | [32–39](M01-B08-M001-M004.md#L32)；`IndependentVideoPlaybackOwner.cs`81–106、327–387 | [10](../../inventory/m01-av/methods-b08-001.md#L10)；[14–16](../../checklists/m01-av/methods-b08-001.md#L14) |

D 为库存定义键，R 为一份报告四个专属段的键，C 为真实清单中四行方法的 source/candidate Reviewed 双勾对应键。以物理 owner、稳定 ID 和限定签名逐键正查，再从各段与各框反查：D = R = C = {M01-F082-M001–M004}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片已读文档。四个方法验收框仍未勾；既有 Reviewed 不等于精确映射或验收。

## B07 去重及待证边界

- [B07 头声明账](reconciliation-r03-b07-e006-e008-e012.md#L34)与[头声明库存](../../inventory/m01-av/b07-header-closure.md#L26)对应上表四个 H 声明；F081 h:816 只含入 F082，枚举、常量和注释均为支持，不另建键。H588–594 是 WMPPlayState 重载，仍为 B07 D003 DeclarationOnly，不代填 M001 的 ActionState 定义。B07 转引计入 0，B07 的 113 个既有键不变。
- 原→候选：[I017](../../issues/m01-av/M01-AV-I017.md#L3)的四项仍 Pending / NeedsEvidence：M001 的状态集合、计数及存储有效性；M002 的时钟状态、RatePaused/Shutdown 可达性及 RIP；M003 的 double 输入域、舍入/溢出与整数时钟换算；M004 的入队所有权、HRESULT/Task、关闭准入及析构寿命。候选→原：三个候选入口的反向归属和 CandidateOnly 全量闭包仍 Unknown / NeedsEvidence。未判 Equivalent、Passed、Confirmed 或 NotImplemented。
- 如另行授权补证，先逐键核对调用方与候选职责锚点并反查，再用实际配置证据核实 RIP、EXTERN/EQ、RRETURN、生成与编译链接行为；不从四窗口推全部配置、实例或支持闭包，不把 Unknown 写为 0。本轮不取证、不修复。

## 计数、门禁与续接

本次交付一份独立短账，按 **B08 有限文档组 +1、覆盖键 +4** 记账，不再作为组外片叠加。累计 **17/51 组（259 键）+ B07 十二片（113 键）= 372 键**；余 34 组（含 B07），85 物理文件未全核。新增 known/Reviewed/Confirmed/NotImplemented 均为 0；B08 Reviewed4/known4、B07 Reviewed113/known113、M01 Reviewed1026/known1026 不变。519 是前序静态批次历史值；完整分母仍 Unknown / MethodInventoryIncomplete。

仅同步 B08 有限文档子门。四方法验收、B07 E012/支持闭包、B07/B08 整组验收、R03、M01 及全 13 模块阶段二父门保持未勾。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码，未构建、测试或执行，未用终端或脚本、未再次委派、未处理 artifacts。

唯一下一候选待监督者单独分派：**R04/C01（F010 `ClockWrapper.cpp`、F011 `ClockWrapper.h`）有限既有文档定义与声明对账**，从[阶段二对账计划](../../plans/m01-av/stage2-reconciliation.md)与[C01 队列行](../../plans/m01-av/queue-c.md#L8)定位，仅核既有文档；本轮不领取，不开放 C02–C07、E012/支持闭包验收或 Balance/Rate。
