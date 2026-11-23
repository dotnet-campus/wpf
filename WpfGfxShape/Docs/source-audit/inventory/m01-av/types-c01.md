# C01 类型、定义闭包与去重

owner=M01；F010=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/ClockWrapper.cpp`，F011=同目录`ClockWrapper.h`。本轮直接完整读取F010:1–1000、F011:1–251（截断处另续读覆盖）；revision/hash Unknown。

| 类型/实体 | 证据与处置 |
|---|---|
| RenderClock | F011:24–32；纯虚 HRESULT GetRenderTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey = NULL)=0；仅声明，无本地可执行体，不计方法分母。 |
| TimerWrapper : RenderClock | F011:34–249；F010十八个显式定义，M001–M018；声明与定义同键，不重复计数。 |
| TimerWrapper::PresenterInvoker : IMFAsyncCallback, CStateThreadItem | F011:118–199；F010十个定义，M019–M028；嵌套类型独立限定名。 |
| EvrPresenter | F011:22前置声明，不是本组定义。 |
| InvokeMethod | F011:37–41成员函数指针typedef：HRESULT (EvrPresenter::*)(__in IMFAsyncResult *pIResult)；不是函数体。 |

## 仅声明及非方法支持

- D001 F011:186–188 `TimerWrapper::PresenterInvoker::PresenterInvoker(__in const PresenterInvoker &)`。
- D002 F011:190–193 `TimerWrapper::PresenterInvoker & TimerWrapper::PresenterInvoker::operator=(__in const PresenterInvoker &)`。
- D003 F011:204–206 `TimerWrapper::TimerWrapper(__in const TimerWrapper &)`。
- D004 F011:208–211 `TimerWrapper & TimerWrapper::operator=(__in const TimerWrapper &)`。
四项私有禁止复制声明，在这两文件无定义，不纳入28个本地可执行体；全树定义闭包Unknown，绝不据此推缺实现。

F011没有显式inline函数体、模板、自由函数、匿名函数或操作符定义。F010没有额外自由/匿名/模板体。STDMETHOD/IMP及_(ULONG)是接口签名宏写法，按可见体分别计QueryInterface/AddRef/Release/GetParameters/Invoke，不新增重复方法。__override与SAL为修饰；TRACEF/LogAVDataM/IFC/THR/RRETURN/EXPECT_SUCCESS/ReleaseInterface是体内调用或宏，未在本组定义新方法；宏展开/WPP生成细节与包含链配置仍NeedsEvidence，不把它们计为已审。F010:6–7 precomp.hpp、ClockWrapper.tmh的生产/消费与配置验收未闭环。

两文件无显式#if分体；default键仅指可见源文本，x86/x64均NotRun，不能推全部配置等价。F011:248 `static const LONGLONG msc_timerAccuracy = 10000`为数据初始化（100ns时域使用见F010:620–631），不另计方法。

清单：[001](methods-c01-001.md)→[002](methods-c01-002.md)→[003](methods-c01-003.md)；[真实签名框](../../checklists/m01-av/methods-c01-001.md)。本地显式定义InventoryComplete=28；包含/宏/配置及声明全树闭包NeedsEvidence，C01父验收未完成，M01完整分母Unknown。候选新增实现不塞入原分母。

批次按定义序M001起，最多1–3简单方法；GetTime/SetTimer等复杂体独占。本轮仅首方法审查，未审体的完整读取仅用于枚举。支持/映射待证逐项保留在签名框；Stage3GlobalLocked至全部13模块阶段二完成并另获授权。
