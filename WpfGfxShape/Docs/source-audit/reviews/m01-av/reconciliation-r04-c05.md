# R04/C05：SampleScheduler 有限既有文档对账

范围：[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)、[队列](../../plans/m01-av/queue-c.md#L12)、[物理库存](../../inventory/m01-av/files-002.md#L20)、[类型与去重](../../inventory/m01-av/types-c05.md)。F056=`samplescheduler.cpp`，F057=`SampleScheduler.h`，均属原 WpfGfx `core/av/`。仅核文档，不读原件或候选正文；revision/hash Unknown。

## F056 定义键与 F057 配对声明

Mnnn 均为 `M01-F056-Mnnn`，每行唯一物理定义 owner=F056、库存 `SourceLocated / Reviewed（有限静态）`、真实框 `[x]`。行号按既有报告；表中分片链接同时适用于该片每行。F057 列仅配对声明。文本无条件副键，实际生成/配置 Unknown。候选路径相对 `WpfGfxShape/Code/WpfGfxShape/Core/`：P=`Av/IndependentVideoPlaybackOwner.cs`，F=`Av/IndependentVideoFrameOwner.cs`，S=`Av/MediaFoundationSample.cs`，G=`GeneratedMediaPlayerResource.cs`，V=`Av/VideoSlave.cs`，N=`Av/CompositionNotifier.cs`，T=`GeneratedProtocol.cs`。候选仅为报告所载局部，非等价证明。

### M001–M008：[库存001](../../inventory/m01-av/methods-c05-001.md#L7) / [真实框001](../../checklists/m01-av/methods-c05-001.md#L5)

| 定义键及完整签名 | F056 体 / F057 声明 | 专属报告 / 候选证据窗口 |
|---|---|---|
| M001 `SampleScheduler::SampleScheduler(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine)` | 12–43 / 28–31 | [M001](M01-C05-M001.md)：P 9–49、81–88；F 5–11 |
| M002 `SampleScheduler::~SampleScheduler(void)` | 45–53 / 33–35 | [M002](M01-C05-M002.md)：P 305–325、367–386；F 84–89 |
| M003 `HRESULT SampleScheduler::Init(void)` | 64–81 / 37–40 | [M003](M01-C05-M003.md)：P 81–88；S 34–67 |
| M004 `HRESULT SampleScheduler::GetCompositionSample(__in LONGLONG currentTime, __inout LONGLONG *pLastCompositionSampleTime, __deref_out CMFMediaBuffer **ppCMFMediaBuffer, __out BOOL *pIsNewFrame)` | 83–153 / 58–64 | [M004](M01-C05-M004.md)：F 35–82；V 调用未核 |
| M005 `HRESULT SampleScheduler::ReturnCompositionSample(__out bool *pShouldSignalMixer)` | 156–181 / 66–69 | [M005](M01-C05-M005.md)：F 35–44、71–82、84–89 |
| M006 `HRESULT SampleScheduler::ClockPaused(__in LONGLONG currentTime)` | 192–225 / 51–54 | [M006](M01-C05-M006.md)：P 187–195、90–105 |
| M007 `HRESULT SampleScheduler::ClockStarted(void)` | 236–271 / 46–49 | [M007](M01-C05-M007.md)：P 90–105、187–195、55–77 |
| M008 `HRESULT SampleScheduler::GetMixSample(__in LONGLONG currentTime, __out IMFSample **ppIMFSample)` | 286–320 / 71–75 | [M008](M01-C05-M008.md)：S 34–67；P 222–292、329–366 |

### M009–M016：[库存002](../../inventory/m01-av/methods-c05-002.md#L7) / [真实框002](../../checklists/m01-av/methods-c05-002.md#L5)

| 定义键及完整签名 | F056 体 / F057 声明 | 专属报告 / 候选证据窗口 |
|---|---|---|
| M009 `HRESULT SampleScheduler::ReturnMixSample(__in LONGLONG currentTime)` | 332–427 / 77–80 | [M009](M01-C05-M009.md)：P 222–292、389–420、329–366；F 13–33 |
| M010 `void SampleScheduler::Flush(__in LONGLONG currentTime)` | 438–476 / 82–85 | [M010](M01-C05-M010.md)：P 197–220、222–241、90–105、329–366 |
| M011 `LONGLONG SampleScheduler::CalculateNextCallbackTime(__in LONGLONG currentTime)` | 489–534 / 87–90 | [M011](M01-C05-M011.md)：P 389–420、329–353、222–292、354–366；原 546–577 是支持转引，不重计 M012 |
| M012 `void SampleScheduler::NotifyCompositionIfNecessary(__in LONGLONG currentTime)` | 546–577 / 92–95 | [M012](M01-C05-M012.md)：P 389–420；G 39–60；V 210、132–176；T 599–620；N 64–85、101–107 |
| M013 `HRESULT SampleScheduler::InvalidateDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE deviceType)` | 588–626 / 97–102 | [M013](M01-C05-M013.md)：F 13–33、35–73（不含完整 finally）；P 407–420、329–362 |
| M014 `HRESULT SampleScheduler::ChangeMediaType(__in_opt IMFVideoMediaType *pIMediaType)` | 639–709 / 104–107 | [M014](M01-C05-M014.md)：S 611–675（格式/错误局部）；P 243–292、389–420、329–362；F 13–33 |
| M015 `void SampleScheduler::BeginScrub(void)` | 725–750 / 113–116 | [M015](M01-C05-M015.md)：P 197–219、90–106、221–292、329–362；F 13–33 |
| M016 `void SampleScheduler::EndScrub(void)` | 762–782 / 118–121 | [M016](M01-C05-M016.md)：P 187–219、221–292、329–362 |

### M017–M023：[库存003](../../inventory/m01-av/methods-c05-003.md#L7) / [真实框003](../../checklists/m01-av/methods-c05-003.md#L5)

| 定义键及完整签名 | F056 体 / F057 声明 | 专属报告 / 候选证据窗口 |
|---|---|---|
| M017 `void SampleScheduler::BeginFakePause(void)` | 794–824 / 123–126 | [M017](M01-C05-M017.md)：P 187–195、55–77、90–106、329–362、221–292 |
| M018 `void SampleScheduler::EndFakePause(void)` | 836–873 / 128–131 | [M018](M01-C05-M018.md)：P 187–195、55–77、90–106、221–292、329–362 |
| M019 `void SampleScheduler::BeginStopToPauseFreeze(void)` | 885–926 / 133–136 | [M019](M01-C05-M019.md)：P 187–195、197–219、55–77、90–106、221–292、329–362 |
| M020 `void SampleScheduler::EndStopToPauseFreeze(bool doFlush)` | 938–973 / 138–141 | [M020](M01-C05-M020.md)：P 197–219、187–195、221–292、90–106、329–362 |
| M021 `HRESULT SampleScheduler::GetCompositionSampleFromQueue(__in LONGLONG currentTime, __deref_out IMFSample **ppIMFSample)` | 992–1013 / 161–165 | [M021](M01-C05-M021.md)：F 35–82、13–33；P 389–420、221–292；原调用局部回连 M004，不重计 |
| M022 `LONGLONG SampleScheduler::CalculateNextCompositionNotificationTime(void)` | 1025–1064 / 167–170 | [M022](M01-C05-M022.md)：P 389–420、18–31、44–77、272–292；原调用局部回连 M012，不重计 |
| M023 `void SampleScheduler::AvalonShutdown(void)` | 1079–1088 / 143–146 | [M023](M01-C05-M023.md)：P 305–319、321–325、327–387、389–420、69–77；原消费局部回连 M009，不重计 |

逐键核对三页库存、23 份专属报告与三页 23 个真实 Reviewed 框并反查各报告/勾选的键、签名及物理 owner。D=库存定义键，R=专属报告键，C=真实 Reviewed 键；D=R=C={F056 M001–M023}。D−R、R−D、D−C、C−D、R−C、C−R 仅在已核文档集均为空，不代表源码或候选全量差集为空。

## 声明支持、质量差异与待证

- F057 的 23 个配对声明按限定名与参数类型回连 F056；M014 形参名 `pIVideoMediaType` 对 `pIMediaType` 不拆键。另有 `M01-F057-M024` `SampleScheduler::SampleScheduler(__in const SampleScheduler &)`（h152–154）、`M01-F057-M025` `SampleScheduler & SampleScheduler::operator=(__in const SampleScheduler &)`（h156–159）；在[库存003](../../inventory/m01-av/methods-c05-003.md#L14)和[声明支持框](../../checklists/m01-av/methods-c05-003.md#L13)核为 private 仅声明、支持 Unknown，不勾、不判缺实现、不计定义或增加 Reviewed。
- 既有文本清单不列独立手写 inline、模板、本地方法生成宏实例或条件定义。CWmpStateEngine 前向声明、其他外部类型、SampleQueue、锁、引用辅助、日志与体内宏是支持；不重复计入 C04/C06/C07 或 E 组，不验证外部支持闭包。
- 物理库存 F056/F057 仍 NE/P/待建，组父框仍 PendingExpansion；库存/框 001–002 的 16/23、报告尾部的旧“下一”和类型页的 896/896 是旧登记快照，不替代方法行或唯一动态索引。保留各报告候选范围（如 P 197–219/220、221–292/222–292）；M002/M023 以 CloseAsync 及直接关闭链为候选，不把 PlaybackOwner.Dispose 旧标签当已证替代。
- `precomp.hpp`、`SampleScheduler.tmh` 的实际包含/生成、宏展开、SDK/PCH、编译链接配置、SampleQueue/消费者支持闭包均 Unknown / NeedsEvidence。原→候选仍缺引用与锁初始化/释放、按 composition 时钟选帧与归还、缓存/设备/格式变更、叠加冻结、flush/通知水位及 Avalon 局部断联的责任映射。
- 候选→原仍缺命令串行与错误完成、reader flush/PTS、帧快照/租约、发布事件/UI 消费、整体 CloseAsync 关闭各项的反向归属。23 项 N01 仍 NeedsEvidence，不判 Equivalent、Passed 或 NotImplemented。另获授权后的最小追加证据为双方直接调用者与 owner 的时钟、队列/帧寿命、通知及局部断联关系，再逐项核失败和重复调用边界；本轮不取证。

## 组账与门禁

仅 C05 有限文档子门可勾。有限文档组 +1、覆盖键 +23、组外片 +0；known/Reviewed/Confirmed/NotImplemented 均 +0。C05 Reviewed23/known23，累计见[唯一动态索引](index.md)；完整分母 Unknown / MethodInventoryIncomplete。[C05 整组父框](../../checklists/m01-av/checklist-002.md#L22)、R04、B07/B08 整组及 R03、E012/支持闭包、M01 及全 13 模块阶段二父门保持未勾。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码，未构建、测试、执行，未使用终端或脚本，未再次委派，未操作 artifacts。唯一下一候选 R04/C06（F023/F024）仅登记[输入入口](../../plans/m01-av/stage2-reconciliation.md)，待监督者单独分派；不启动 C06/C07、E012/支持闭包验收或 Balance/Rate。
