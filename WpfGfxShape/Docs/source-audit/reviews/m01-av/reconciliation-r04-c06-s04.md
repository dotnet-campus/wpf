# R04/C06 S04：F023 M034–M052

[库存004](../../inventory/m01-av/methods-c06-004.md#L9) · [真实框004](../../checklists/m01-av/methods-c06-004.md#L7)。键前缀 `M01-F023-`，类限定 `EvrPresenter`，物理 owner F023 `evrpresenter.cpp`，唯一库存 SourceLocated / Reviewed（有限静态），各真框 `[x]`。无独立文本条件键，实际配置 Unknown。候选均为 `Core/Av/`：M=MediaFoundationSample.cs，P=IndependentVideoPlaybackOwner.cs，R=MediaFoundationReaderCallback.cs，I=IndependentMediaIdentity.cs，F=IndependentVideoFrameOwner.cs，S=SystemVideoSample.cs，V=VideoComposition.cs。只转录报告局部，N 号同键数字，不代表本轮重新行为审查。

| 键/报告 | 完整成员签名 | F023 定义（体）/ F024 声明 | 候选证据窗口；原→候选待证 |
|---|---|---|---|
| [M034](M01-C06-M034.md) | `HRESULT ProcessInvalidateMediaType(void)` | 1588–1606（1593–1606）/ 580–583 | M 455–493；失效消息、重协商与回滚 |
| [M035](M01-C06-M035.md) | `HRESULT Flush(void)` | 1622–1652（1627–1652）/ 575–578 | P 200–270，M 557–583，R 96–199；先处理后刷新、保留最近帧 |
| [M036](M01-C06-M036.md) | `HRESULT ProcessInputNotify(void)` | 1666–1703（1671–1703）/ 595–598 | P 1–84、200–291、330–355，M 557–564、611–646，R 96–177；无类型拒绝、背压与重试 |
| [M037](M01-C06-M037.md) | `HRESULT InvalidateMediaType(void)` | 1716–1757（1721–1757）/ 600–603 | M 455–548、611–646；mixer/renderer/scheduler 部分提交 |
| [M038](M01-C06-M038.md) | `HRESULT GetBestMediaType(__out IMFMediaType **ppIBestMediaType)` | 1769–1861（1774–1861）/ 585–588 | M 455–548；类型优先级、枚举终止与所有权 |
| [M039](M01-C06-M039.md) | `HRESULT ProcessOneSample(__in LONGLONG currentTime)` | 1874–2005（1879–2005）/ 605–608 | M 611–690；样本时间、错误分类和队列归还 |
| [M040](M01-C06-M040.md) | `HRESULT ProcessSamples(__inout ProcessSamplesData *pProcessSamplesData, __in LONGLONG currentTime)` | 2017–2095（2024–2095）/ 610–614 | P 1–88、90–106、221–292、305–387、389–420、422–430；M 556–564、611–690；R 11–33、95–132、152–177；固定时间、队列上界、错误出口、末帧 |
| [M041](M01-C06-M041.md) | `void ProcessSampleDataOutsideOfLock(__in const ProcessSamplesData &processSamplesData)` | 2106–2151（2111–2151）/ 616–619 | P 221–292、327–387、389–430，M 614–690；软件回退、调度参数、结束通知 |
| [M042](M01-C06-M042.md) | `HRESULT BeginStreaming(void)` | 2162–2176（2167–2176）/ 621–624 | P 108–190、221–292、327–387、389–430，M 614–690；开始消息与拉取时机 |
| [M043](M01-C06-M043.md) | `HRESULT EndStreaming(void)` | 2187–2202（2192–2202）/ 626–629 | P 187–219、221–292、327–387、389–430，M 614–690；无状态消息与停止/结束区分 |
| [M044](M01-C06-M044.md) | `HRESULT EndOfStream(void)` | 2215–2276（2220–2276）/ 631–634 | P 221–292、327–387、389–430，M 614–690；排空及末帧时间阈值 |
| [M045](M01-C06-M045.md) | `HRESULT Step(__in DWORD stepCount)` | 2288–2311（2294–2311）/ 636–639 | P 197–219、221–292、327–387、389–430，M 614–690；RIP 配置、步数、完成 |
| [M046](M01-C06-M046.md) | `HRESULT CancelStep(void)` | 2322–2338（2327–2338）/ 641–644 | P 197–292、327–387、389–430，M 614–690；取消可达性、队列和完成 |
| [M047](M01-C06-M047.md) | `HRESULT ValidateMixerHasCorrectType(__in IMFTransform *pIMixer)` | 2351–2384（2357–2384）/ 646–649 | M 614–690，P 221–292、327–387、389–430；设备 IID 与错误 |
| [M048](M01-C06-M048.md) | `void MediaFinished()` | 2396–2411（2399–2411）/ 651–654 | P 221–292、327–387、389–430，I 77–88、180–219、613–637，M 614–690；结束事件及失败可见性 |
| [M049](M01-C06-M049.md) | `HRESULT NotifyEvent(long EventCode, __in_opt LONG_PTR EventParam1, __in_opt LONG_PTR EventParam2)` | 2422–2466（2429–2466）/ 656–661 | I 77–88、180–219、613–637，P 221–292、327–387、389–430，M 614–690；事件参数、重入和引用 |
| [M050](M01-C06-M050.md) | `HRESULT NotifyStateEngineOfState(RenderState::Enum state)` | 2477–2510（2482–2510）/ 663–666 | I 77–88、613–661，P 221–292、327–387、389–430，M 614–690；状态域、异步提交与完成区分 |
| [M051](M01-C06-M051.md) | `HRESULT FlushSamples(void)` | 2521–2545（2526–2545）/ 282–285 | M 470–690，F 1–89，S 1–85；时间戳、保留最近帧与租约 |
| [M052](M01-C06-M052.md) | `HRESULT SetMediaType(__in_opt IMFMediaType *pIMediaType)` | 2557–2593（2563–2593）/ 590–593 | M 470–690，P 1–132，F 1–89，S 1–85，V 1–58；换型顺序、空类型与部分失败 |

D（库存）=R（专属报告）=C（真实 Reviewed）=F023 M034–M052，六向差集只在所核文档内为空。19 个 F024 配对声明不增键；M040 默认实参、M048 空参数/void、M043 注释误名均不另计。M040 曾独立作复杂行为审查，此处仅对已有记录，不重新审查；F025 转引及邻体、模板、诊断宏和 SDK/PCH/WPP 支持不作本片定义。旧库存/框叙述中的未勾计数是历史；M047 专属范围到 2384，早期支持转引至 2383，不是同 owner 的第二定义。

候选→原仍缺 reader 控制/回调及单帧槽向 EVR mixer/调度器、类型更新及异步代理消费者的反向归属，实际生成配置及候选双向闭包 Unknown / NeedsEvidence。最小后续证据（另授权）：先核消息消费者与类型提交/队列输出/事件订阅的真实调用边。片内 +19，组内累计 52，组/组外片/known/Reviewed/Confirmed/NotImplemented 均 +0。四格 NotRun，Stage3GlobalLocked，正式父门不勾。下一片 F023 库存005 的 M053；不做 C07。
