# C01 完整签名框002

[前页](methods-c01-001.md) · [inventory002](../../inventory/m01-av/methods-c01-002.md) · [后页](methods-c01-003.md)。ID前缀M01-F010-；default；8体，本页Reviewed8/known8。组/模块当前计数以[review index](../../reviews/m01-av/index.md)为准。

- [x] M011 `void TimerWrapper::SetUnderlyingTimer(__in IMFTimer *pIMFTimer)` cpp:324–346；有限静态Reviewed；[独立段报告](../../reviews/m01-av/M01-C01-M007-M011.md#m011setunderlyingtimer)已全文回读；I001 M011-N01 NeedsEvidence。
- [x] M012 `IMFTimer * TimerWrapper::GetUnderlyingTimerNoAddRef(void)` cpp:348–355；h:80–83；有限静态Reviewed；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m012getunderlyingtimernoaddref)已写后全文回读；I001 M012-N01 NeedsEvidence。
- [x] M013 `void TimerWrapper::ClockStarted(void)` cpp:369–428；h:85–88；有限静态Reviewed；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m013clockstarted)已写后全文回读；I001 M013-N01 NeedsEvidence。
- [x] M014 `void TimerWrapper::Shutdown(void)` cpp:439–489；h:59–63（__override）；有限静态Reviewed；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m014shutdown)已写后全文回读；I001 M014-N01 NeedsEvidence。
- [x] M015 `HRESULT TimerWrapper::SetTimer(__in DWORD continuityKey, __in LONGLONG clockTime)` cpp:500–693；h:112–115；复杂独占；有限静态Reviewed；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m015settimer复杂独占)已写后全文回读；I001 M015-N01 NeedsEvidence。
- [x] M016 `void TimerWrapper::CallbackOccurred(void)` cpp:704–717；h:220–223；有限静态Reviewed；[独立段](../../reviews/m01-av/M01-C01-M012-M016.md#m016callbackoccurred)已写后全文回读；I001 M016-N01 NeedsEvidence。
- [x] M017 `void TimerWrapper::CancelAndReleaseTimer(void)` cpp:729–786；h:225–228；有限静态Reviewed；[独立shortreport](../../reviews/m01-av/M01-C01-M017.md)已写后全文回读；I001 M017-N01 NeedsEvidence。
- [x] M018 `HRESULT TimerWrapper::DoCallbackThroughStateThread(void)` cpp:788–801；h:230–233；有限静态Reviewed；[独立shortreport](../../reviews/m01-av/M01-C01-M018.md)已写后全文回读；I001 M018-N01 NeedsEvidence。

支持/父验收统一见前页未勾门；mapping/finding=NeedsEvidence，Confirmed0，x86/x64/托管NotRun。NeedsEvidence不等价、不推缺实现、不修复；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。
