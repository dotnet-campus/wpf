# C01 方法002：M011–M018

[前页](methods-c01-001.md) · [类型/去重](types-c01.md) · [后页](methods-c01-003.md)。ID前缀M01-F010-；定义F010 ClockWrapper.cpp，声明F011 ClockWrapper.h；default，无显式#if分体。每行source=SourceLocated、mapping=NeedsEvidence、x86/x64/托管=NotRun；review/finding以行内为准。

候选入口相对WpfGfxShape/Code/WpfGfxShape/Core/Av/：IndependentVideoPlaybackOwner.cs命令/PTS等待/状态锁及关闭，MediaFoundationSample.cs RequestCancel、MediaFoundationReaderCallback.cs RequestClose；只作报告所列必要局部有限对照，不以入口代替逐体映射。

| methodId | 完整限定签名 | 定义；声明行 | review/证据 |
|---|---|---|---|
| M011 | void TimerWrapper::SetUnderlyingTimer(__in IMFTimer *pIMFTimer) | cpp:324–346；h:75–78 | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立段报告](../../reviews/m01-av/M01-C01-M007-M011.md#m011setunderlyingtimer)已全文回读；[M011-N01](../../issues/m01-av/M01-C01-I001.md#m011-n01计时器替换取消与引用) |
| M012 | IMFTimer * TimerWrapper::GetUnderlyingTimerNoAddRef(void) | cpp:348–355；h:80–83 | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m012getunderlyingtimernoaddref)已写后全文回读；I001 M012-N01借用timer观察/寿命 |
| M013 | void TimerWrapper::ClockStarted(void) | cpp:369–428；h:85–88 | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m013clockstarted)已写后全文回读；I001 M013-N01启动恢复/失败状态 |
| M014 | void TimerWrapper::Shutdown(void) | cpp:439–489；h:59–63（__override） | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m014shutdown)已写后全文回读；I001 M014-N01关闭/回调寿命 |
| M015 | HRESULT TimerWrapper::SetTimer(__in DWORD continuityKey, __in LONGLONG clockTime) | cpp:500–693；h:112–115；复杂独占 | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m015settimer复杂独占)已写后全文回读；I001 M015-N01调度/取消/key/错误 |
| M016 | void TimerWrapper::CallbackOccurred(void) | cpp:704–717；h:220–223 | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m016callbackoccurred)已写后全文回读；I001 M016-N01回调标记/再调度 |
| M017 | void TimerWrapper::CancelAndReleaseTimer(void) | cpp:729–786；h:225–228 | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M017.md)已写后全文回读；I001 M017-N01取消协议/回调寿命 |
| M018 | HRESULT TimerWrapper::DoCallbackThroughStateThread(void) | cpp:788–801；h:230–233 | Reviewed（有限静态）；mapping/finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M018.md)已写后全文回读；I001 M018-N01状态线程提交/异步错误 |

页摘要：Reviewed8/known8，[真实框002](../../checklists/m01-av/methods-c01-002.md)M011–M018已勾；本轮M017/M018两份独立报告先写后全文回读再登记，新增Reviewed2、known+0；前位仅支持读过不当作本轮之前已审。M012–M016既有交付不重审不重复计数。M019及后续未审。组/模块当前计数及唯一下一真实项见[review index](../../reviews/m01-av/index.md)。问题证据见[I001](../../issues/m01-av/M01-C01-I001.md)。

本页8个唯一显式体；支持/配置/映射、声明全树闭包及父验收Unknown未勾，NeedsEvidence不等价于Equivalent或NotImplemented，不推缺实现、不修复，Confirmed0。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权；revision/hash Unknown，x86/x64/托管NotRun。
