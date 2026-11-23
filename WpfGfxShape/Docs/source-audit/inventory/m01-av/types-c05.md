# C05 SampleScheduler 完整本地清单

owner=M01；F056=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/samplescheduler.cpp`（1090行），F057=同目录`SampleScheduler.h`（273行）。本次已连续实读cpp1–1090、h1–273；revision/hash Unknown。

唯一显式定义类型SampleScheduler（h24–272），无显式基类；CWmpStateEngine仅前向声明（h22），不是第二个本地定义类型。成员含SampleQueue、两个CCriticalSection、MediaInstance/CWmpStateEngine/IMFSample指针、冻结计数与状态、采样/通知时间和两个静态常量；这些外部类型不增加本地方法计数。

| 分页 | 数量 | 完整签名框 |
|---|---|---|
| [M001–M008](methods-c05-001.md) | 8 | [001](../../checklists/m01-av/methods-c05-001.md) |
| [M009–M016](methods-c05-002.md) | 8 | [002](../../checklists/m01-av/methods-c05-002.md) |
| [M017–M025](methods-c05-003.md) | 可执行7；声明支持2（不计known） | [003](../../checklists/m01-av/methods-c05-003.md) |

InventoryComplete仅指这两个文件的文本清单：23个cpp显式定义，与h对应23个声明按限定名/参数类型去重；另有h两个private仅声明的禁拷贝成员，另列声明支持2，不计可执行known；可执行known23。M024/M025仅声明不等于缺实现，不要求在本批补实现。手写inline0、模板0、本地方法生成宏调用0、文本条件编译分支0；不展开隐式特殊成员或外部类型。ChangeMediaType形参名cpp pIMediaType/h pIVideoMediaType不制造重复签名。TRACEF、IFC/IFCN、RRETURN、EXPECT_SUCCESS、SetInterface/ReleaseInterface、CGuard和日志调用是体内支持，不新增方法。precomp.hpp、SampleScheduler.tmh实际包含/宏配置及生成内容Unknown，不虚构构建配置副本。

候选根A=`WpfGfxShape/Code/WpfGfxShape/Core/Av/`。直接入口候选：IndependentVideoPlaybackOwner.cs（时间/命令队列/线程）、IndependentVideoFrameOwner.cs（帧引用/锁）、MediaFoundationSample.cs（sample资源/错误）、VideoSlave.cs（composition时间）。候选均CandidateOnly / NeedsEvidence，清单不是逐方法替代证明；不要求全渲染系统证明。

有限静态独立报告/N01链接：[M001构造](../../reviews/m01-av/M01-C05-M001.md)、[M002析构](../../reviews/m01-av/M01-C05-M002.md)、[M003 Init](../../reviews/m01-av/M01-C05-M003.md)、[M004 GetCompositionSample](../../reviews/m01-av/M01-C05-M004.md)、[M005 ReturnCompositionSample](../../reviews/m01-av/M01-C05-M005.md)、[M006 ClockPaused](../../reviews/m01-av/M01-C05-M006.md)、[M007 ClockStarted](../../reviews/m01-av/M01-C05-M007.md)、[M008 GetMixSample](../../reviews/m01-av/M01-C05-M008.md)、[M009 ReturnMixSample](../../reviews/m01-av/M01-C05-M009.md)、[M010 Flush](../../reviews/m01-av/M01-C05-M010.md)、[M011 CalculateNextCallbackTime](../../reviews/m01-av/M01-C05-M011.md)。本页仅登记报告链接；真实Reviewed及累计以[库存001](methods-c05-001.md)/[002](methods-c05-002.md)、[真实框001](../../checklists/m01-av/methods-c05-001.md)/[002](../../checklists/m01-av/methods-c05-002.md)和[review索引](../../reviews/m01-av/index.md)为准。本批既有报告全文回读并登记：[M012 NotifyCompositionIfNecessary/N01](../../reviews/m01-av/M01-C05-M012.md)、[M013 InvalidateDevice/N01](../../reviews/m01-av/M01-C05-M013.md)、[M014 ChangeMediaType/N01](../../reviews/m01-av/M01-C05-M014.md)、[M015 BeginScrub/N01](../../reviews/m01-av/M01-C05-M015.md)。四份先登记至M01 Reviewed888/known896、C05 Reviewed15/known23；随后[M016 EndScrub/N01](../../reviews/m01-av/M01-C05-M016.md)实际写入并全文回读1–12后登记，当前M01 Reviewed889/known896，C05 Reviewed16/known23、NotReviewed7。本批新增有限静态Reviewed5、known0。随后既有五报告各全文1–12回读并核对已勾完整签名，仅补登记不重审：[M017 BeginFakePause/N01](../../reviews/m01-av/M01-C05-M017.md)、[M018 EndFakePause/N01](../../reviews/m01-av/M01-C05-M018.md)、[M019 BeginStopToPauseFreeze/N01](../../reviews/m01-av/M01-C05-M019.md)、[M020 EndStopToPauseFreeze/N01](../../reviews/m01-av/M01-C05-M020.md)、[M021 GetCompositionSampleFromQueue/N01](../../reviews/m01-av/M01-C05-M021.md)。当前M01 Reviewed894/known896，C05 Reviewed21/known23、NotReviewed2；[库存003](methods-c05-003.md)/[真实框003](../../checklists/m01-av/methods-c05-003.md)同步，五方法各仅计一次。上述894/896为五旧报告登记中间节点；随后仅实读M022/M023完整原体及直接必要候选/调用局部，新建[M022 CalculateNextCompositionNotificationTime/N01](../../reviews/m01-av/M01-C05-M022.md)、[M023 AvalonShutdown/N01](../../reviews/m01-av/M01-C05-M023.md)，各全文1–12回读后勾真实框003并同步库存003。最终M01 Reviewed896/known896，C05 Reviewed23/known23、NotReviewed0，003页Reviewed7/known7；本次新审2、known新增0，既有五项不重审不重复计数。M023实际候选为CloseAsync及关闭链，不沿用Dispose标签作已证映射。两个新N01仍NeedsEvidence、Confirmed0；private声明支持2仍另列未勾，不计known。可执行23/23不意味着支持、映射或任何父验收完成。
- [ ] 实际宏配置/包含链/支持闭包：Unknown。
- [ ] 候选逐方法映射及问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。

Confirmed0；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档；无委派、终端、脚本、运行、源码/expected修改、修复或artifacts整理。
