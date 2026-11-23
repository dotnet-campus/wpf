# M01 A05 方法分页 001

[类型与支持分类](types-a05.md) · [签名框](../../checklists/m01-av/methods-a05.md) · [唯一进度索引](../../reviews/m01-av/index.md)。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；C=WpfGfxShape/Code/WpfGfxShape/。
F042 milav.cpp / F043 milav.h 共4个显式定义，按条件键展开5行；声明去重，A06 14个关联定义不计入本组。当前 SourceLocated=5，Reviewed=5；本页 known5 仅为已展开方法键，模块完整分母 Unknown / MethodInventoryIncomplete。M004 两配置键不得合并计审；配置实际构建适用性 Unknown。所有行 x86/x64/托管 NotRun。

| methodId | 完整签名与原定位 | branch | source | candidate（C相对） | mapping | review | finding | x86 | x64 | 报告 |
|---|---|---|---|---|---|---|---|---|---|---|
| M01-F042-M001 | HRESULT AvDllInitialize(void)，cpp:33–48；internal.h:90–93 | default | SourceLocated | Core/Av/SystemMediaModule.cs:1–2；StateThread.cs:14–107、MediaEventProxy.cs:24–39仅延迟取得线索 | NeedsEvidence | Reviewed | NeedsEvidence/I009 | NotRun | NotRun | [M001](../../reviews/m01-av/M01-A05-M001.md)已完整回读 |
| M01-F042-M002 | void AvDllShutdown(void)，cpp:59–67；internal.h:95–98 | default | SourceLocated | Core/Av/StateThread.cs:73–171局部关闭；生产调用待证 | NeedsEvidence | Reviewed | NeedsEvidence/I009 | NotRun | NotRun | [M002](../../reviews/m01-av/M01-A05-M002.md)已完整回读 |
| M01-F042-M003 | static HRESULT CMILAV::CreateMedia(__in CEventProxy *pEventProxy,__in bool canOpenAnyMedia,__deref_out IMILMedia **ppMedia)，cpp:74–98；h:33–37 | default | SourceLocated | Abi/MediaExports.cs:11–23→Core/Av/SystemMediaSource.cs:12–29→IndependentMediaIdentity.cs:57–74局部工厂链 | NeedsEvidence | Reviewed | NeedsEvidence/I009 | NotRun | NotRun | [M003](../../reviews/m01-av/M01-A05-M003.md)已完整回读 |
| M01-F042-M004-R | static HRESULT CMILAV::ChoosePlayer(__in MediaInstance *pMediaInstance,__in bool canOpenAnyMedia,__deref_out IMILMedia **ppMedia)，cpp:105–270；h:40–44 | !(DBG&&PRERELEASE) | SourceLocated | Abi/MediaExports.cs:11–23→Core/Av/SystemMediaSource.cs:12–29→IndependentMediaIdentity.cs:139–218、255–365局部延迟选择链 | NeedsEvidence | Reviewed | NeedsEvidence/I009 | NotRun | NotRun | [M004-R](../../reviews/m01-av/M01-A05-M004-R.md)已完整回读 |
| M01-F042-M004-D | static HRESULT CMILAV::ChoosePlayer(__in MediaInstance *pMediaInstance,__in bool canOpenAnyMedia,__deref_out IMILMedia **ppMedia)，cpp:105–270；h:40–44 | DBG&&PRERELEASE | SourceLocated | Abi/MediaExports.cs:11–23→Core/Av/SystemMediaSource.cs:12–29→IndependentMediaIdentity.cs:139–218、255–365；原注册表fake配置未建对应 | NeedsEvidence | Reviewed | NeedsEvidence/I009 | NotRun | NotRun | [M004-D](../../reviews/m01-av/M01-A05-M004-D.md)已完整回读 |

本次续接核对：M002/M003先按既有报告及真实框确认204/known206基线；R/D独立短证据段各自写后完整回读，再同步本页及真实框。工作区原已206，本次仅复核不新增，累计仍Reviewed206 / known206；旧ID保持不变，五配置键不是五个同时实现。所有Unknown继续NeedsEvidence，父项不闭包。

M001候选列中 SystemMediaModule.cs 和 StateThread.cs 均位于 Core/Av/。完整候选映射/CandidateOnly、宏生成/导出/配置、仅声明与跨组闭包仍待证。M001–M003既有交付不重复计审；M004-R/D两个互斥配置已各自独立报告完整写后回读，再勾方法框并同步本页。A05已知5/5 Reviewed，4显式定义而非5同时实现；累计见唯一索引206/known206，模块完整分母仍Unknown。下一只读队列名A06，不展开或调度新方法；父组/配置/支持/验收仍未闭合。不推 NotImplemented 或 Equivalent。
