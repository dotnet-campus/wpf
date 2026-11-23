# M01 B07 方法目录 004：protected完整小区

## M037当前局部审查登记（覆盖下方M037旧续接）

M037 `__override void CWmpStateEngine::Run(void)` cpp:1278–1290、h:228–232，按已写且全文回读的[四方法报告](../../reviews/m01-av/M01-B07-M037-M040.md#m037--run)登记source-review/candidate-review=Reviewed/Reviewed；source=SourceLocated，mapping/finding=NeedsEvidence，I017，x86/x64/托管NotRun。原Run记录DBG线程ID后调用HandleStateChange；候选V=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentVideoPlaybackOwner.cs`，完整`private void Run()` 327–387、`private Task Enqueue(Action action)` 90–106及构造81–88仅为线程/命令调度局部证据，不是已证一对一映射。前序证据来源是监督者转交前序审查核读记录，本轮必要定向复核见报告。

本页Reviewed2/known2、未审0；本批M037–M041仅Reviewed+5：M01 438→443/known515、已知未审72；B07 36→41/known113、未审72。known不增，支持不重复计数；非Equivalent/Passed/Confirmed/NotImplemented。全部验收gate及父门未勾，完整分母和支持闭包Unknown，Stage3GlobalLocked。下一M042仅见005签名清单，NotReviewed/NotReviewed，不扩审。以下均历史快照，不覆盖本节。

## 历史局部审查登记（以下E004为历史展开快照）

M036按已写且全文回读的[五段报告](../../reviews/m01-av/M01-B07-M032-M036.md#m036--hrfindinterface)登记source=SourceLocated、source-review/candidate-review=Reviewed/Reviewed；mapping/finding=NeedsEvidence，I017；x86/x64/托管NotRun。真实签名`STDMETHODIMP CWmpStateEngine::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv)`，cpp:1255–1266、h:220–223。候选C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`：完整private static unsafe int Query(nint self, Guid* iid, nint* output)，898–913；private static uint AddRef(nint self)，915–919；Release 921–933及FreeIdentityAsync 935–948仅支持、不新增计数。基类扩展钩子与公开QI不能直接等同；参数清零、错误优先级、引用获取及继承/ABI闭包NeedsEvidence。前序证据来源为监督者转交前序审查子智能体核读记录（非用户证据确认），本轮复核范围见报告，不伪称全链核读。

本页known2 / Reviewed1 / NotReviewed1；M037 Run保持NotReviewed/NotReviewed、candidate精确映射Unknown，为唯一下一未审，cpp:1278–1290、h:228–232，不扩审。本批仅M032–M036增Reviewed5：M01 433→438/known515、已知未审77；B07 31→36/known113、未审77，known不增。非Equivalent/Passed/Confirmed/NotImplemented；全部验收及父门未勾，Stage3GlobalLocked。

## E004历史签名展开（不覆盖当前登记）

E004仅签名展开：F080 cpp:1253–1292完整逻辑区，2个实际完整定义M036–M037；不足10不凑数，不进入private定义枚举。与本轮003合计新增5项，非行为审查、非Ready。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=`wmpstateengine.cpp`，F081=`WmpStateEngine.h`；F082 inline归B08。
统一逐项：source=SourceLocated；source-review/candidate-review=NotReviewed/NotReviewed；candidate精确入口/签名/位置Unknown；mapping/finding=NeedsEvidence；x86/x64/托管=NotRun。

| methodId | 完整定义签名 | F080完整定义范围 | F081完整声明/差异 |
|---|---|---|---|
| M01-F080-M036 | STDMETHODIMP CWmpStateEngine::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv) | 1255–1266（签名1255–1260） | 220–223：STDMETHOD(HrFindInterface)(__in_ecount(1) REFIID riid, __deref_out void **ppv); |
| M01-F080-M037 | __override void CWmpStateEngine::Run(void) | 1278–1290（签名1278–1283） | 228–232：__override void Run(void); |

保留源STDMETHODIMP/STDMETHOD宏拼写、SAL及__override；不推演宏/ABI展开，不把声明与定义计两次。本页均非static、无const方法限定、无默认参数。
唯一键为owner F080 + CWmpStateEngine + 方法名/参数类型/限定；与001–003及F082去重。Run已从cpp实际定义确认，不是依据头声明造数。
该小区无显式#if/#else定义变体；Run内DBG_CODE仅登记配置支持待证，不增加方法数；宏、继承、生成及全配置闭包Unknown。
候选仅queue-b粗入口：`WpfGfxShape/Code/WpfGfxShape/Core/Av/`下IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs；未审候选，不要求全候选映射，精确映射与CandidateOnly反向闭包NeedsEvidence。

本页known+2 / Reviewed+0 / NotReviewed2；本轮003+004合计known+5。B07累计known37 / Reviewed0 / NotReviewed37；M01 known437→439（本轮434→439），Reviewed402不变；Confirmed新增0、NotImplemented新增0。完整B07、M01及未枚举全局分母Unknown。
下一唯一任务E005-01 / M01-F080-M038：private标记cpp:1293；签名1295–1300（1300同时开始初始化列表） `CWmpStateEngine::CWmpStateEngine(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __in SharedState *pSharedState)`；h:241–245。完整定义结束行待下一页核实，不计入本页known。按实际顺序最多10–20个完整定义，复制/赋值h:259–266仍DeclarationOnly / Unknown。
[同号checklist](../../checklists/m01-av/methods-b07-004.md)；[展开队列](../../plans/m01-av/b07-expansion-queue.md)。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked。无委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。
