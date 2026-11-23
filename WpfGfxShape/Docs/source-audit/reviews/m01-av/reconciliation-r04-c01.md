# R04/C01：ClockWrapper 有限既有文档定义与声明对账

范围：[C01 队列](../../plans/m01-av/queue-c.md#L8)、[物理库存](../../inventory/m01-av/files-001.md#L21)、[类型/去重](../../inventory/m01-av/types-c01.md)。M01/C01 内，F010 `ClockWrapper.cpp` 是 28 个定义键的唯一物理 owner；F011 `ClockWrapper.h` 是声明/支持 owner，不增加本地定义键。原目录 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；前序文档记录 F010:1–1000、F011:1–251，本轮未读源码。全部键为 `M01-F010-` + 表中 ID，配置键 `default` 只表示可见文本，无显式条件分体；不是实编配置结论。

## 定义、报告、真实框双向核对

逐键按完整限定签名、F010 定义与 F011 对应声明定位，回连 [库存001](../../inventory/m01-av/methods-c01-001.md#L7)/[002](../../inventory/m01-av/methods-c01-002.md#L7)/[003](../../inventory/m01-av/methods-c01-003.md#L7) 与 [真实框001](../../checklists/m01-av/methods-c01-001.md#L5)/[002](../../checklists/m01-av/methods-c01-002.md#L5)/[003](../../checklists/m01-av/methods-c01-003.md#L5)。每页均从首条数据起按连续 ID 顺序对应；28 行均为既有 Reviewed `[x]`，不是验收框。签名中 `T` = `TimerWrapper`，`P` = `TimerWrapper::PresenterInvoker`；默认实参/`__override` 在声明侧，不拆键。候选窗口为报告实际记录的局部锚点（非精确映射或全量），均相对 `WpfGfxShape/Code/WpfGfxShape/Core/Av/`：V=`IndependentVideoPlaybackOwner.cs`，W=`WasapiSharedOutput.cs`，A=`IndependentAudioPlaybackOwner.cs`，L=`AudioConsumptionTimeline.cs`，C=`VideoComposition.cs`，R=`MediaFoundationReaderCallback.cs`，S=`MediaFoundationSample.cs`。

| 键 | 限定签名 | F010 定义 / F011 声明 | 报告专属段；候选局部锚点 |
|---|---|---|---|
| M001 | `void T::SetUnderlyingClock(__in IMFClock *pIMFClock)` | 18–41 / 65–68 | [M001](M01-C01-M001.md#L5)；W 17–21,76–98,120–136,153–161,331–340；V 14–80 |
| M002 | `IMFClock * T::GetUnderlyingClockNoAddRef(void)` | 43–50 / 70–73 | [M002](M01-C01-M002.md#L5)；W 131–136,153–161；V 47–77；A 46 |
| M003 | `void T::ClockPaused(void)` | 61–74 / 90–93 | [M003](M01-C01-M003.md#L5)；V 47–77,187–195；W 258–279；A 55–61 |
| M004 | `void T::ClockStopped(void)` | 85–98 / 95–98 | [M004](M01-C01-M004.md#L5)；V 47–77,187–195,197–218,221–241；W 258–279；A 55–61 |
| M005 | `HRESULT T::GetTime(__in LONGLONG defaultTime, __out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey)` | 109–202 / 213–218 | [M005](M01-C01-M005.md#L5)；W 131–136,153–162,258–279,292–296；A 30–61；L 16–37,51–80；V 47–79,236 |
| M006 | `HRESULT T::GetRenderTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey)` | 216–224 / 106–110 | [M006](M01-C01-M006.md#L5)；V 47–77,389–419；W 153–162,292–296；A 55–61；L 51–80；C 32–56 |
| M007 | `HRESULT T::GetMixTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey)` | 248–256 / 100–104 | [M007](M01-C01-M007-M011.md#m007getmixtime)；V 47–77,173–195,236–240,389–419；W 153–169；L 16–27,51–80 |
| M008 | `T::TimerWrapper(void)` | 261–271 / 43–45 | [M008](M01-C01-M007-M011.md#m008timerwrapper构造)；V 9–49,81–88（消费者局部见报告） |
| M009 | `T::~TimerWrapper(void)` | 273–282 / 47–50 | [M009](M01-C01-M007-M011.md#m009timerwrapper析构)；V 305–325,364–385,389–419 |
| M010 | `HRESULT T::Init(__in UINT uiID, __in EvrPresenter *pEvrPresenter, __in InvokeMethod method)` | 293–313 / 52–57 | [M010](M01-C01-M007-M011.md#m010init)；V 40–43,81–104,108–127,305–325,364–385,417–418 |
| M011 | `void T::SetUnderlyingTimer(__in IMFTimer *pIMFTimer)` | 324–346 / 75–78 | [M011](M01-C01-M007-M011.md#m011setunderlyingtimer)；V 9–31,47–77,90–104,187–195,236,305–319,389–419 |
| M012 | `IMFTimer * T::GetUnderlyingTimerNoAddRef(void)` | 348–355 / 80–83 | [M012](M01-C01-M012-M016.md#m012getunderlyingtimernoaddref)；V 9–30,90–105,305–318 |
| M013 | `void T::ClockStarted(void)` | 369–428 / 85–88 | [M013](M01-C01-M012-M016.md#m013clockstarted)；V 69–77,90–105,143–170,389–405 |
| M014 | `void T::Shutdown(void)` | 439–489 / 59–63 | [M014](M01-C01-M012-M016.md#m014shutdown)；V 305–325,327–386；S 278–282；R 204–212 |
| M015 | `HRESULT T::SetTimer(__in DWORD continuityKey, __in LONGLONG clockTime)` | 500–693 / 112–115 | [M015](M01-C01-M012-M016.md#m015settimer复杂独占)；V 9–30,90–105,327–346,389–418 |
| M016 | `void T::CallbackOccurred(void)` | 704–717 / 220–223 | [M016](M01-C01-M012-M016.md#m016callbackoccurred)；V 305–325,407–419；R 204–212 |
| M017 | `void T::CancelAndReleaseTimer(void)` | 729–786 / 225–228 | [M017](M01-C01-M017.md#L5)；V 305–386,389–431；S 275–290；R 204–220 |
| M018 | `HRESULT T::DoCallbackThroughStateThread(void)` | 788–801 / 230–233 | [M018](M01-C01-M018.md#L5)；V 90–115,305–386,389–431 |
| M019 | `P::PresenterInvoker(void)` | 818–825 / 123–125 | [M019](M01-C01-M019-M023.md#m019presenterinvoker构造)；R 9–43；V 81–87 |
| M020 | `P::~PresenterInvoker(void)` | 827–837 / 127–129 | [M020](M01-C01-M019-M023.md#m020presenterinvoker析构)；R 77–81,204–212,250–254；V 305–386 |
| M021 | `HRESULT P::Init(__in UINT uiID, __in EvrPresenter *pPresenter, __in TimerWrapper *pTimerWrapper, __in InvokeMethod method)` | 848–870 / 131–137 | [M021](M01-C01-M019-M023.md#m021init)；V 90–105,108–115,327–386,407–418；R 96–131 |
| M022 | `HRESULT P::QueryInterface(__in REFIID riid, __deref_out void **ppvObject)` | 875–912 / 142–145 | [M022](M01-C01-M019-M023.md#m022queryinterface)；R 60–71 |
| M023 | `ULONG P::AddRef(void)` | 914–921 / 147–149 | [M023](M01-C01-M019-M023.md#m023addref)；R 68–81；V 的锁/Join 仅作责任区别 |
| M024 | `ULONG P::Release(void)` | 923–930 / 151–153 | [M024](M01-C01-M024-M028.md#m024release)；R 73–81,250–254；V 的 CloseAsync/Join 仅作责任区别 |
| M025 | `void P::Run(void)` | 932–952 / 169–173 | [M025](M01-C01-M024-M028.md#m025run)；V 90–105,327–365,407–418；R 96–138 |
| M026 | `bool P::IsAnOwner(__in IUnknown *pIUnknown)` | 954–962 / 175–179 | [M026](M01-C01-M024-M028.md#m026isanowner)；R 60–81,204–212；V 90–105,305–325 |
| M027 | `HRESULT P::GetParameters(__out_ecount(1) DWORD *pdwFlags, __out_ecount(1) DWORD *pdwQueue)` | 967–975 / 158–161 | [M027](M01-C01-M024-M028.md#m027getparameters)；R 45–54；V 327–346,389–405 |
| M028 | `HRESULT P::Invoke(__in IMFAsyncResult *pResult)` | 977–997 / 163–165 | [M028](M01-C01-M024-M028.md#m028invoke)；R 96–138,204–212,250–254；V 305–386,407–418 |

反查 12 份报告的 28 个专属段及三页签名框的 28 个 `[x]`：D（唯一定义库存）= R（专属段）= C（真实 Reviewed 键）= {M01-F010-M001–M028}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限所核文档。报告中的调用方、被调局部与跨组转引不记键。M001–M018 属 T，M019–M028 属 P；C01 Reviewed28/known28，非完整支持或全树闭包。

## 声明、支持与未决

- F011 的 28 条配对声明均回连 F010 同键。F011:24–32 `RenderClock::GetRenderTime` 是基类纯虚声明（可选 key 默认 `NULL`），不与 F010/M006 的 override 混为一个定义。F011:186–188/190–193/204–206/208–211 是 D001–D004 私有禁止复制声明（P 拷贝构造/赋值、T 拷贝构造/赋值）；本地无定义，不计键，全树声明 owner/消费者闭包仍 Pending。
- F011:22 `EvrPresenter` 前置声明、37–41 `InvokeMethod` 成员函数指针 typedef、继承基类、成员与 :248 数据初始化均为支持。`STDMETHOD`/`STDMETHODIMP`（含 `_(ULONG)`）仅规范接口签名，SAL/override 不增定义；未见本地显式 inline/模板/自由或匿名函数体。`precomp.hpp`、`ClockWrapper.tmh`/WPP、诊断与清理宏的生成、producer/consumer、实际 SDK/PCH/编译链接及配置仍 Unknown / NeedsEvidence。
- 原→候选：[M01-C01-I001](../../issues/m01-av/M01-C01-I001.md) 的绑定/借用引用、时域与默认值/continuity key、取消/回调/线程寿命、COM 身份/失败输出仍 NeedsEvidence；候选→原：IAudioClock/消费时间线、PTS/Stopwatch、reader 回调与 owner 线程只在报告所列窗口作局部对照，CandidateOnly 反向归属及全量闭包待证。若另获授权，先以 I001 各键的输入、输出、所有权和关闭前置补配对及反查，再独立核配置与消费者；本轮不取新证、不判等价或缺实现。
- 文档质量待补：物理库存 F010/F011 的 H/P/待建及部分读摘要、队列的原始部分读提示、早期报告/签名框的旧计数及“后页尚未审”和旧下一项均为历史口径；不覆盖逐行已核的 Reviewed，也不据此修改原证据页或勾完整验收。

## 计数、门禁与续接

有限文档组 +1、覆盖键 +28、组外片 +0：**18/51 组（287 键）+ B07 十二片（113 键）= 400 键**；余 33 组（含 B07），85 个物理文件未全核。新增 known/Reviewed/Confirmed/NotImplemented 均为 0；M01 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。

仅同步阶段二计划中 C01 有限文档子门；C01 整组、R04、R03（含 B07/B08 整组、E012/支持闭包）、M01 及全 13 模块阶段二父门均保持未勾。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

未读改源码，未构建、测试或执行，未用终端或脚本、未再次委派、未处理 artifacts。

唯一下一候选待监督者单独分派：**R04/C02（F021 `EvrFilterWrapper.cpp`、F022 `EvrFilterWrapper.h`）有限既有文档定义、配对声明与宏实例对账**。精确输入及 owner 边界见[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)的 R04/C02 待领项。本轮只准备范围，不执行 C02，不开放 C03–C07 或支持闭包验收。
