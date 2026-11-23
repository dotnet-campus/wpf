# C06 EvrPresenter 类型及实现目录（头文本已对账，配置闭包Unknown）

## 当前 F024 宏批3
[批3 M009–M011三独立段报告](../../reviews/m01-av/M01-C06-F024-batch3.md)：[M009](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m009-数组-operator-delete)、[M010](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m010-placement-operator-new)、[M011](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m011-双参数-operator-delete)。

## 历史 F024 宏批2
[批2 M005–M008逐项报告](../../reviews/m01-av/M01-C06-F024-batch2.md)已写后全文回读；[真实框007](../../checklists/m01-av/methods-c06-007.md)四框已勾，[库存007](methods-c06-007.md)四行同键Reviewed并链接独立段。普通new/new[]真实清零分配、普通delete真实堆释放，不能假no-op。source/candidate仅有限静态Reviewed；mapping/finding=CandidateOnly / NeedsEvidence，Confirmed0。实际配置/支持/声明及父验收Unknown，Stage3GlobalLocked保持；完整M01分母Unknown。动态汇总仅见[唯一索引](../../reviews/m01-av/index.md)；无源码修改或运行。

## 历史 F024 宏批1
[批1 M001–M004逐项shortreport](../../reviews/m01-av/M01-C06-F024-batch1.md)已全文写读；[真实签名框007](../../checklists/m01-av/methods-c06-007.md)四框已勾，[库存007](methods-c06-007.md)同键Reviewed并附逐项报告链接，均已写后回读。source/candidate仅有限静态Reviewed；mapping/finding=CandidateOnly / NeedsEvidence，Confirmed0。NOTIMPL实例与RIP/RRETURN支持、candidate尺寸/缓冲局部已核；实际COM/配置/包含链闭包Unknown。完整M01分母Unknown；支持不另计，known不增。动态汇总仅见[唯一索引](../../reviews/m01-av/index.md)。
- [ ] 支持/配置/候选及父验收：Unknown / NeedsEvidence。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。
仅串行静态文档，无委派、终端脚本、运行、源码修改或artifacts整理；x86/x64/托管NotRun。下文为历史，不作当前调度。


当前仅C06 M080–M083四份有限静态报告：[M080/N80 SetVideoPosition](../../reviews/m01-av/M01-C06-M080.md)、[M081/N81 GetVideoPosition](../../reviews/m01-av/M01-C06-M081.md)、[M082/N82 SetRenderingPrefs](../../reviews/m01-av/M01-C06-M082.md)、[M083/N83 GetRenderingPrefs](../../reviews/m01-av/M01-C06-M083.md)。四报告均实际落盘并逐份全文读回；[真实签名框006](../../checklists/m01-av/methods-c06-006.md)四框已勾，[库存006](methods-c06-006.md)同键登记Reviewed及独立报告，均写后立即回读全部改段。本页仅补报告链接，动态计数只见[唯一索引](../../reviews/m01-av/index.md)。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping/finding=CandidateOnly / NeedsEvidence，Confirmed0。candidate局部承接前序智能体已核证据，非用户确认；支持不另计Reviewed，known不增、历史不重计。未知不等价、不推缺实现、不修复。

- [ ] N80–N83候选映射及问题验收：NeedsEvidence。
- [ ] 支持/实际配置及支持验收：Unknown。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次止于M083，不开新范围；x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改。本文件写后立即回读全部改段。以下全部为历史，不作当前状态或调度。

历史仅C06 M075–M079五份既有报告状态登记收尾：[M075/N75 RemoveCompositingResource](../../reviews/m01-av/M01-C06-M075.md)、[M076/N76 DumpResourceList](../../reviews/m01-av/M01-C06-M076.md)、[M077/N77 ProcessSamplesData构造](../../reviews/m01-av/M01-C06-M077.md)、[M078/N78 SetVideoWindow](../../reviews/m01-av/M01-C06-M078.md)、[M079/N79 GetVideoWindow](../../reviews/m01-av/M01-C06-M079.md)。五报告已逐份全文读取，真实methodId M01-F023-M075–M079及完整签名与[库存006](methods-c06-006.md)、[真实签名框006](../../checklists/m01-av/methods-c06-006.md)同键核对。五个Reviewed框已实际勾选并各附独立报告；库存006五行已登记Reviewed及报告，两文件均写后立即分窗全文回读核实。

本次仅签名框006、库存006、types及[唯一索引](../../reviews/m01-av/index.md)四份文档有限纯状态同步；本页补齐五报告链接，全局动态汇总仅见唯一索引，不复制可变计数。报告及queue不改；known不增加、历史不重计、支持读取不另计Reviewed。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N75–N79 finding=NeedsEvidence，Confirmed0。Reviewed只代表有限静态交付，不升级Equivalent、NotImplemented或验收通过；未知保持NeedsEvidence，不推出不等价或缺实现，不新增结论、不修复。本文件写后立即回读全部改段。

- [ ] N75–N79候选映射及问题验收：CandidateOnly / NeedsEvidence，保留报告未决。
- [ ] 支持/宏/inline/实际配置闭包及支持验收：Unknown。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown，未完成；完整M01分母Unknown / MethodInventoryIncomplete。
- [ ] GlobalStage3Locked（台账Stage3GlobalLocked）：全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

止于M079；下一真实未勾M01-F023-M080 `HRESULT EvrPresenter::SetVideoPosition(__inout_opt const MFVideoNormalizedRect *pnrcSource, __inout_opt const LPRECT prcDest)`，签名仅摘自真实签名框006，NotReviewed、仅清单，不启动、不新读源码。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。以下均为历史，不作当前状态或调度。

历史C06 M054–M058五份既有有限静态报告登记闭环：[M054/N54 AVSurfaceRenderer析构](../../reviews/m01-av/M01-C06-M054.md)、[M055/N55 Init](../../reviews/m01-av/M01-C06-M055.md)、[M056/N56 QueryInterface](../../reviews/m01-av/M01-C06-M056.md)、[M057/N57 AddRef](../../reviews/m01-av/M01-C06-M057.md)、[M058/N58 Release](../../reviews/m01-av/M01-C06-M058.md)。五报告已逐份全文读取，真实methodId M01-F023-M054–M058及完整签名与[真实签名框005](../../checklists/m01-av/methods-c06-005.md)、[库存005](methods-c06-005.md)同键核实；五个Reviewed框已实际勾选，库存五行已登记Reviewed，各附独立报告，两个文件均写后立即分窗全文回读。框005与库存005均known13 / Reviewed6 / NotReviewed7，M053保持既有Reviewed，M059–M065保持未勾。本页补齐五报告链接，写后立即回读改段；唯一索引仅补计这五份既有报告，动态汇总仅见唯一索引，known不增加、历史不重计、支持读取不另计Reviewed。本次仅签名框005、库存005、types和唯一索引四文档纯状态同步，报告及queue不改。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N54–N58 finding=NeedsEvidence，Confirmed0。未知不等价、非缺实现，不新增实质结论、不修复。支持/宏/实际配置及支持验收、C06/M01/全部13模块第二阶段父验收均Unknown未勾；Stage3GlobalLocked保持至全部13模块第二阶段全部结束且另获授权。止于M058；下一M01-F023-M059完整签名仅读真实清单，NotReviewed、不启动，不读新源码。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。以下全部为历史，不作当前状态或调度。

历史C06 M051–M053既有有限静态报告末登记闭环：[M051/N51 FlushSamples](../../reviews/m01-av/M01-C06-M051.md)、[M052/N52 SetMediaType](../../reviews/m01-av/M01-C06-M052.md)、[M053/N53 AVSurfaceRenderer构造](../../reviews/m01-av/M01-C06-M053.md)。承接三报告已全文读取及库存004/005写后回读记录，本次实际回读[真实签名框005](../../checklists/m01-av/methods-c06-005.md)：M053已勾并附N53，M054–M065未勾；并核对[真实签名框004](../../checklists/m01-av/methods-c06-004.md)的M051/M052已勾及N51/N52链接。[库存004](methods-c06-004.md)与框004均known19 / Reviewed19 / NotReviewed0；[库存005](methods-c06-005.md)与框005均known13 / Reviewed1 / NotReviewed12，真实状态一致，无需重写。仅本页和唯一索引补齐三报告链接及有限状态，各文件写后立即回读；报告、库存、签名框及queue不改，动态计数仅见唯一索引，历史不重计、known不增加、支持读取不另计Reviewed。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence，finding=NeedsEvidence，Confirmed0；非等价、非缺实现、不新增实质结论。支持/实际配置闭包及支持验收、C06/M01/全部13模块第二阶段父验收Unknown未勾；Stage3GlobalLocked保持至全部13模块第二阶段全部结束且另获授权。止于M053，M054仅未勾目录，不启动、不读新源码、不修复。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。下文批次说明均为历史，不作当前状态或调度。

历史M046–M050既有有限静态报告登记闭环：[M046/N46 CancelStep](../../reviews/m01-av/M01-C06-M046.md)、[M047/N47 ValidateMixerHasCorrectType](../../reviews/m01-av/M01-C06-M047.md)、[M048/N48 MediaFinished](../../reviews/m01-av/M01-C06-M048.md)、[M049/N49 NotifyEvent](../../reviews/m01-av/M01-C06-M049.md)、[M050/N50 NotifyStateEngineOfState](../../reviews/m01-av/M01-C06-M050.md)。五报告已逐份全文读取，按完整签名及真实methodId M01-F023-M046–M050核对[库存004](methods-c06-004.md)五行；库存Reviewed及报告链接一致，无需重写。[真实签名框004](../../checklists/m01-av/methods-c06-004.md)五个真实Reviewed框已实际勾选并各附报告，写后立即分窗全文回读。本页仅补五报告链接和有限状态，写后立即回读改段；唯一索引补计既有五报告，历史不重审、不重计，known不增加，支持读取不另计Reviewed。止于M050，M051仅为未勾目录，不启动、不读新源码、不新增结论、不改报告、不修复，queue不动。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence，finding=NeedsEvidence，Confirmed0。未知不等价、非缺实现；支持/实际配置闭包及支持验收、C06/M01/全部13模块第二阶段父验收Unknown未勾。Stage3GlobalLocked保持至全部13模块第二阶段全部结束且另获授权。动态计数仅见唯一索引；仅真实签名框、types及唯一索引三文档有限状态同步，逐文件写后立即回读。x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。

历史有限静态报告链接：[M041/N41](../../reviews/m01-av/M01-C06-M041.md)、[M042/N42](../../reviews/m01-av/M01-C06-M042.md)、[M043/N43](../../reviews/m01-av/M01-C06-M043.md)、[M044/N44](../../reviews/m01-av/M01-C06-M044.md)、[M045/N45](../../reviews/m01-av/M01-C06-M045.md)。

owner=M01；当前review状态及计数仅见[唯一审查索引](../../reviews/m01-av/index.md)，本页不复制动态计数。历史批次说明（不作当前状态或调度，旧文中的“其余未审”“下一”仅指当时）：既有有限静态报告：[M001/N01](../../reviews/m01-av/M01-C06-M001.md)、[M002/N02](../../reviews/m01-av/M01-C06-M002.md)、[M003/N03](../../reviews/m01-av/M01-C06-M003.md)、[M004/N04](../../reviews/m01-av/M01-C06-M004.md)、[M005/N05](../../reviews/m01-av/M01-C06-M005.md)、[M006/N06](../../reviews/m01-av/M01-C06-M006.md)、[M007/N07](../../reviews/m01-av/M01-C06-M007.md)、[M008/N08](../../reviews/m01-av/M01-C06-M008.md)、[M009/N09](../../reviews/m01-av/M01-C06-M009.md)、[M010/N10](../../reviews/m01-av/M01-C06-M010.md)、[M011/N11](../../reviews/m01-av/M01-C06-M011.md)、[M012/N12](../../reviews/m01-av/M01-C06-M012.md)、[M013/N13](../../reviews/m01-av/M01-C06-M013.md)、[M014/N14](../../reviews/m01-av/M01-C06-M014.md)、[M015/N15](../../reviews/m01-av/M01-C06-M015.md)、[M016/N16](../../reviews/m01-av/M01-C06-M016.md)、[M017/N17](../../reviews/m01-av/M01-C06-M017.md)、[M018/N18](../../reviews/m01-av/M01-C06-M018.md)、[M019/N19](../../reviews/m01-av/M01-C06-M019.md)、[M020/N20](../../reviews/m01-av/M01-C06-M020.md)、[M021/N21](../../reviews/m01-av/M01-C06-M021.md)、[M022/N22](../../reviews/m01-av/M01-C06-M022.md)、[M023/N23](../../reviews/m01-av/M01-C06-M023.md)、[M024/N24](../../reviews/m01-av/M01-C06-M024.md)。Reviewed不代表等价或验收；其余方法未审。本批仅M020–M024既有五报告登记收尾，均已全文回读并与库存/清单完整签名核对；[真实签名框002](../../checklists/m01-av/methods-c06-002.md)后三框、[真实签名框003](../../checklists/m01-av/methods-c06-003.md)前两框保持实际已勾并附报告链接；[库存002](methods-c06-002.md)、[库存003](methods-c06-003.md)状态及报告链接一致，本次全文核读、无需重写。无新审查或新结论。止于M024，下一M01-F023-M025 `DWORD EvrPresenter::DisplayHeight(void)`仅从真实签名框003取清单、NotReviewed，不启动审查，不读新源码、不扩范围、不修复，queue不改。

历史M025–M029有限静态报告链接（当前状态以唯一索引为准，上述批次说明为历史）：[M025/N25](../../reviews/m01-av/M01-C06-M025.md)、[M026/N26](../../reviews/m01-av/M01-C06-M026.md)、[M027/N27](../../reviews/m01-av/M01-C06-M027.md)、[M028/N28](../../reviews/m01-av/M01-C06-M028.md)、[M029/N29](../../reviews/m01-av/M01-C06-M029.md)。

历史M035–M039登记说明（非当前状态或调度）：先完整读取并登记四份既有报告：[M035/N35 Flush](../../reviews/m01-av/M01-C06-M035.md)、[M036/N36 ProcessInputNotify](../../reviews/m01-av/M01-C06-M036.md)、[M037/N37 InvalidateMediaType](../../reviews/m01-av/M01-C06-M037.md)、[M038/N38 GetBestMediaType](../../reviews/m01-av/M01-C06-M038.md)。[M039/N39 ProcessOneSample](../../reviews/m01-av/M01-C06-M039.md)既有独立报告本次已全文读取，并与[库存004](methods-c06-004.md)及[真实签名框004](../../checklists/m01-av/methods-c06-004.md)核对：M035–M039均已勾并附报告，M039保持有限静态Reviewed。本次仅M039已审报告末状态收尾，不修改报告、不读新源码、不新增行为结论；CandidateOnly / NeedsEvidence、Confirmed0，非等价、非缺实现、不修复。支持/宏/实际配置闭包及支持验收、C06/M01/全部13模块第二阶段父验收保持Unknown且未勾；Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁。计数仅见唯一索引，known不增加、queue不改。下一真实未勾M01-F023-M040 `HRESULT EvrPresenter::ProcessSamples(__inout ProcessSamplesData *pProcessSamplesData, __in LONGLONG currentTime)`仅为清单，不启动审查。本段写后立即回读。

历史M030–M034既有报告登记闭环（非本批状态或调度）：[M030/N30 TimeCallback](../../reviews/m01-av/M01-C06-M030.md)、[M031/N31 EvrPresenter构造](../../reviews/m01-av/M01-C06-M031.md)、[M032/N32 ~EvrPresenter](../../reviews/m01-av/M01-C06-M032.md)、[M033/N33 GetInterface](../../reviews/m01-av/M01-C06-M033.md)、[M034/N34 ProcessInvalidateMediaType](../../reviews/m01-av/M01-C06-M034.md)。五份均已全文读取并按真实完整签名核对；[库存003](methods-c06-003.md)、[库存004](methods-c06-004.md)五行Reviewed与[真实签名框003](../../checklists/m01-av/methods-c06-003.md)、[真实签名框004](../../checklists/m01-av/methods-c06-004.md)五个已勾方法框及报告链接一致，各登记文件写后立即全文回读。本页不复制动态计数；唯一汇总见索引。历史不重审、不重计，known不增加。本批止于M034；下一M01-F023-M035 `HRESULT EvrPresenter::Flush(void)`仅为未勾清单，不启动审查，不读新源码，不新增行为结论，不修复，queue不改。

F023=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp，3743行；F024=同目录EvrPresenter.h，716行；revision/hash Unknown。既有cpp连续读取已至EOF，头h1–716已与001–006对账，均为承接历史，本次不重读。[真实头闭包短页](c06-header-closure.md)逐组列出83键、所有余声明、宏调用与排除项。

| 类型/结构 | 头范围 | 实现owner/处置 |
|---|---|---|
| RenderState::Enum | h31–41 | 枚举无方法 |
| EvrPresenter | h50–713 | F023 M001–M052、M078–M083共58；F024宏生成11 |
| EvrPresenter::AVSurfaceRenderer : IAVSurfaceRenderer | h337–544 | F023 M053–M076共24 |
| EvrPresenter::ProcessSamplesData | h546–556 | F023 M077 inline构造cpp3638–3646，初始化列表3642–3645、空体3646；不是F025 |
| 前向/别名 | h24–26、43、45 | 不增方法 |

外层显式基类h50–57：IMFVideoPresenter、IMFVideoDeviceID、IMFRateSupport、IMFGetService、IMFTopologyServiceLookupClient、IMFVideoDisplayControl；h53是注释。外层public h59–310、protected h311–327、private h328–713；renderer字段h507–543、ProcessSamplesData字段h552–555、外层字段h679–712，不计方法。

| 已落盘库存 | 方法键范围 |
|---|---|
| [001](methods-c06-001.md) | M01-F023-M001–M011 |
| [002](methods-c06-002.md) | M012–M022 |
| [003](methods-c06-003.md) | M023–M033 |
| [004](methods-c06-004.md) | M034–M052 |
| [005](methods-c06-005.md) | M053–M065 |
| [006](methods-c06-006.md) | M066–M083 |
| [007](methods-c06-007.md) | M01-F024-M001–M011 |

001–006历史不重计。007已登记11真实宏体：5 NOTIMPL_METHOD（precomp.hpp65，h171–174、202–218）+6 operator（DECLARE_METERHEAP_CLEAR h61，MemUtils.h229–235）。库存007及[签名框007](../../checklists/m01-av/methods-c06-007.md)既有写读完成；键归调用点F024，不重算宏定义支持文件owner；STDMETHOD只配签名，不单独增加方法。限定类名+参数类型去重，不因返回宏、SAL、参数名或void/空参制造重复。

历史M040登记说明（非当前状态或调度）：仅[M040/N40 ProcessSamples](../../reviews/m01-av/M01-C06-M040.md)已审报告登记收尾：报告已全文读取，完整签名`HRESULT EvrPresenter::ProcessSamples(__inout ProcessSamplesData *pProcessSamplesData, __in LONGLONG currentTime)`与[库存004](methods-c06-004.md)及[真实签名框004](../../checklists/m01-av/methods-c06-004.md)同键。库存M040已登记Reviewed并附报告；真实方法框M040已勾并附N40链接，最终写入后回读确认。source=SourceLocated，source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence，finding=NeedsEvidence，Confirmed0，不等于等价、缺实现或验收通过，不修复、不新增结论。下一真实未勾M01-F023-M041 `void EvrPresenter::ProcessSampleDataOutsideOfLock(__in const ProcessSamplesData &processSamplesData)`仅清单，不启动审查。仅同步库存、types、唯一索引及真实签名框四文档，逐文件写后立即回读；报告不改、不读新源码，known不增加、支持读取不另计Reviewed、queue不改。动态计数仅见唯一索引。支持/实际配置闭包及支持验收、C06/M01/全部13模块第二阶段父验收保持Unknown未勾；Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁。

## 声明/inline/配置处置

- 普通仅声明2：renderer ChooseSample h438–443，既有全src/工作区检索无该定义键；外层CancelAndReleaseTimer h668–671，既有全src仅此owner声明，同名ClockWrapper.cpp729–733定义属于TimerWrapper，不合并。均DeclarationOnly / DefinitionUnknown，不判缺实现，不增known。
- 禁复制仅声明4：外层h561–568、renderer h429–436；不计可执行known、不判缺实现。
- C07/F025 inline声明8：IsSoftwareFallbackError h287–291、TreatNonSoftwareFallbackErrorAsUnknownHardwareError h293–297、IsMandatorySoftwareFallbackError h299–303、GetSampleScheduler h305–309、CheckForShutdown h673–677；renderer CurrentRenderDevice h418–422、FallbackToSoftwareIfNecessary h462–466、IsTransientError h478–482。仅交叉登记，h715包含F025；本次不读、不重计，定义对应待C07。
- 头文本102显式方法签名（83配对+2普通声明+4禁复制+8 C07+5 NOTIMPL），h61另生6体；不是全配置完整分母。头文本未见条件方法分支/模板定义；MtExtern/MtDefine及静态数据不计方法。
- 实际ABI、预处理包含链、precomp.hpp/EvrPresenter.tmh及WPP生成实体/变体Unknown；不虚造配置副本。完整C06及M01分母Unknown / MethodInventoryIncomplete。

既有报告所列candidate必要局部仅为支持证据：VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs不能据此证明全EVR或具体presenter映射。上列报告均CandidateOnly / NeedsEvidence，不推等价、不判缺实现、不确认缺陷。历史M020–M024登记说明（非本次操作）：五份既有报告与[真实签名框002](../../checklists/m01-av/methods-c06-002.md)、[真实签名框003](../../checklists/m01-av/methods-c06-003.md)、[库存002](methods-c06-002.md)、[库存003](methods-c06-003.md)登记已核对；M001–M019历史不重审不重计，001页不改。库存及签名框一致不重写，本次仅补齐本页五份报告链接并同步唯一索引；登记文件逐份写后立即回读全部改段。支持读取不另登记Reviewed，known不增加，支持/实际配置闭包仍Unknown。

- [ ] C06完整方法目录/支持配置闭包：Unknown。
- [ ] 候选映射及问题验收：NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked，全部13模块第二阶段全完且另获授权前不解锁、不修复。

x86/x64/托管NotRun；本批仅既有有限静态报告的文档登记闭环，无委派、终端脚本、运行、构建测试发布、源码/expected修改、修复或artifacts整理。
