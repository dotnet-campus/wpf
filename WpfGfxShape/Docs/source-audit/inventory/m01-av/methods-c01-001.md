# C01 方法001：M001–M010

[类型/去重](types-c01.md)；[下一页](methods-c01-002.md)。所有ID前缀M01-F010-，定义F010 ClockWrapper.cpp，声明F011 ClockWrapper.h，default（无显式条件分体）。本页M001–M010全部source=SourceLocated，review=Reviewed（有限静态），mapping=NeedsEvidence，finding=NeedsEvidence，x86/x64/托管=NotRun；下表逐行给出既有报告证据。本页Reviewed10/known10；组与模块当前汇总以[review index](../../reviews/m01-av/index.md)为唯一真源，模块分母Unknown。

候选入口：C=`WpfGfxShape/Code/WpfGfxShape/`；Core/Av/WasapiSharedOutput.cs（IAudioClock COM/频率）、AudioConsumptionTimeline.cs（时域换算）、IndependentVideoPlaybackOwner.cs（Stopwatch时钟/锁）、VideoComposition.cs（消费）。均仅定位/待证，未审不判映射等价。

| methodId | 完整限定签名 | 定义；声明行 | review/证据 |
|---|---|---|---|
| M001 | void TimerWrapper::SetUnderlyingClock(__in IMFClock *pIMFClock) | cpp:18–41；h:65–68 | Reviewed；mapping=NeedsEvidence；finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M001.md)写后全文读；[I001](../../issues/m01-av/M01-C01-I001.md)已建回读；x86/x64/托管NotRun；当前计数见[review index](../../reviews/m01-av/index.md)；支持/父门Unknown未勾 |
| M002 | IMFClock * TimerWrapper::GetUnderlyingClockNoAddRef(void) | cpp:43–50；h:70–73 | Reviewed（有限静态）；mapping=NeedsEvidence；finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M002.md)已全文回读；[M002-N01](../../issues/m01-av/M01-C01-I001.md#m002-n01借用指针与观察责任)；x86/x64/托管NotRun |
| M003 | void TimerWrapper::ClockPaused(void) | cpp:61–74；h:90–93 | Reviewed（有限静态）；mapping=NeedsEvidence；finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M003.md)已全文回读；[M003-N01](../../issues/m01-av/M01-C01-I001.md#m003-n01暂停状态与冻结时间)；x86/x64/托管NotRun |
| M004 | void TimerWrapper::ClockStopped(void) | cpp:85–98；h:95–98 | Reviewed（有限静态）；mapping=NeedsEvidence；finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M004.md)已全文回读；[M004-N01](../../issues/m01-av/M01-C01-I001.md#m004-n01停止通知与重置责任)；x86/x64/托管NotRun |
| M005 | HRESULT TimerWrapper::GetTime(__in LONGLONG defaultTime, __out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey) | cpp:109–202；h:213–218 | Reviewed（有限静态）；复杂独占；mapping=NeedsEvidence；finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M005.md)已全文回读；[M005-N01](../../issues/m01-av/M01-C01-I001.md#m005-n01取时状态错误连续性与单位)；x86/x64/托管NotRun |
| M006 | HRESULT TimerWrapper::GetRenderTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey) | cpp:216–224；h:106–110 | Reviewed（有限静态）；mapping=NeedsEvidence；finding=NeedsEvidence；[独立shortreport](../../reviews/m01-av/M01-C01-M006.md)已全文回读；[M006-N01](../../issues/m01-av/M01-C01-I001.md#m006-n01render默认值与候选调度入口)；x86/x64/托管NotRun |
| M007 | HRESULT TimerWrapper::GetMixTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey) | cpp:248–256；h:100–104 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M007-M011.md#m007getmixtime)已全文回读；I001 M007-N01；x86/x64/托管NotRun |
| M008 | TimerWrapper::TimerWrapper(void) | cpp:261–271；h:43–45 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M007-M011.md#m008timerwrapper构造)已全文回读；I001 M008-N01；x86/x64/托管NotRun |
| M009 | TimerWrapper::~TimerWrapper(void) | cpp:273–282；h:47–50 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M007-M011.md#m009timerwrapper析构)已全文回读；I001 M009-N01；x86/x64/托管NotRun |
| M010 | HRESULT TimerWrapper::Init(__in UINT uiID, __in EvrPresenter *pEvrPresenter, __in InvokeMethod method) | cpp:293–313；h:52–57 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M007-M011.md#m010init)已全文回读；I001 M010-N01；x86/x64/托管NotRun |

页摘要：本页Reviewed10/known10，M007–M010逐行Reviewed与既有真实勾选一致；M011见次页。本次仅补齐既有报告登记，不重复增加Reviewed，known不变；组/模块当前计数及唯一下项见[review index](../../reviews/m01-av/index.md)。支持/映射/父验收Unknown未勾，Confirmed0。

默认参数NULL只在声明，不另造签名。完整读取为清单取证，不自动Reviewed。[真实框001](../../checklists/m01-av/methods-c01-001.md)；支持门见其末尾，尚未验收。
