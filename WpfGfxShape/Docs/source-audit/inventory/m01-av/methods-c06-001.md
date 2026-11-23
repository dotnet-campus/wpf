# C06 方法库存 001：源码顺序首11定义

F023=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp`；F024=同目录`EvrPresenter.h`。当前M001–M011有限静态Reviewed，报告N01–N11 NeedsEvidence；仅代表报告登记，非等价或验收。签名保留实现原返回标记及SAL；static从声明/实现标记登记，STDMETHODIMP不擅作实际配置展开。定义范围包含签名与体，体范围为含首尾花括号闭区间。

| methodId | 完整定义签名（单行合并，省略体内注释） | F023定义范围 | 定义体范围 | F024对应声明 | 状态 |
|---|---|---|---|---|---|
| M01-F023-M001 | `static HRESULT EvrPresenter::Create(__in MediaInstance *pMediaInstance, __in UINT resetToken, __in CWmpStateEngine *pWmpStateEngine, __in CDXVAManagerWrapper *pDXVAManagerWrapper, __deref_out EvrPresenterObj **ppEvrPresenter)` | 44–88 | 53–88 | 63–71 | Reviewed；[独立报告/N01](../../reviews/m01-av/M01-C06-M001.md) NeedsEvidence |
| M01-F023-M002 | `HRESULT EvrPresenter::Init()` | 101–121 | 103–121 | 73–76，`void`等同空参数 | Reviewed；[独立报告/N02](../../reviews/m01-av/M01-C06-M002.md) NeedsEvidence |
| M01-F023-M003 | `STDMETHODIMP EvrPresenter::ProcessMessage(MFVP_MESSAGE_TYPE eMessage, ULONG_PTR ulParam)` | 133–190 | 141–190 | 81–84 | Reviewed；[独立报告/N03](../../reviews/m01-av/M01-C06-M003.md) NeedsEvidence |
| M01-F023-M004 | `STDMETHODIMP EvrPresenter::GetCurrentMediaType(__deref_out IMFVideoMediaType **ppIMediaType)` | 201–223 | 207–223 | 86–88 | Reviewed；[独立报告/N04](../../reviews/m01-av/M01-C06-M004.md) NeedsEvidence |
| M01-F023-M005 | `STDMETHODIMP EvrPresenter::GetDeviceID(__out_ecount(1) IID *pDeviceID)` | 234–251 | 239–251 | 93–95 | Reviewed；[独立报告/N05](../../reviews/m01-av/M01-C06-M005.md) NeedsEvidence |
| M01-F023-M006 | `STDMETHODIMP EvrPresenter::InitServicePointers(__in IMFTopologyServiceLookup *pILookup)` | 263–395 | 269–395 | 100–102 | Reviewed；[独立报告/N06](../../reviews/m01-av/M01-C06-M006.md) NeedsEvidence |
| M01-F023-M007 | `STDMETHODIMP EvrPresenter::ReleaseServicePointers()` | 407–450 | 411–450 | 104–106，`void`等同空参数 | Reviewed；[独立报告/N07](../../reviews/m01-av/M01-C06-M007.md) NeedsEvidence |
| M01-F023-M008 | `HRESULT EvrPresenter::ClockStarted(void)` | 461–505 | 466–505 | 570–573，private | Reviewed；[独立报告/N08](../../reviews/m01-av/M01-C06-M008.md) NeedsEvidence |
| M01-F023-M009 | `STDMETHODIMP EvrPresenter::OnClockStart(MFTIME systemTime, MFTIME startOffset)` | 516–531 | 522–531 | 111–114，SystemTime/StartOffset不另计 | Reviewed；[独立报告/N09](../../reviews/m01-av/M01-C06-M009.md) NeedsEvidence |
| M01-F023-M010 | `STDMETHODIMP EvrPresenter::OnClockStop(MFTIME systemTime)` | 542–567 | 547–567 | 116–118，SystemTime不另计 | Reviewed；[独立报告/N10](../../reviews/m01-av/M01-C06-M010.md) NeedsEvidence |
| M01-F023-M011 | `STDMETHODIMP EvrPresenter::OnClockPause(MFTIME SystemTime)` | 578–609 | 583–609 | 120–122 | Reviewed；[独立报告/N11](../../reviews/m01-av/M01-C06-M011.md) NeedsEvidence |

本页known11 / Reviewed11 / NotReviewed0；头声明与实现同键不双计。M001历史不重审不重计；M002/M003既有独立报告已全文回读并核签名，M004新报告已写入并全文回读，才登记Reviewed并勾[真实完整签名框](../../checklists/m01-av/methods-c06-001.md)。M01当前Reviewed910 / known990 / NotReviewed80；C06 Reviewed14 / known94 / NotReviewed80。known无新增，历史001建目录的896/907及宏11不重计。Reviewed不是等价或验收通过。

候选VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs仅核各报告所列必要局部，CandidateOnly / NeedsEvidence；映射待证见各行真实报告N01–N11，不证明全EVR。宏inline/仅声明/配置未知另见[types-c06](types-c06.md)，F025归C07不重计。

M001–M009历史不重审不重计。本批仅登记M010–M014既有五份独立报告，均已全文回读并核签名；本页M010/M011两行及真实签名框已登记，M012–M014见002。止于M014，不启动M015，无新审查结论。后续目录页已存在，不重新展开计数。完整C06分母Unknown / MethodInventoryIncomplete。

本批五份既有报告均已全文核读，真实签名框已逐项核对；[唯一review索引](../../reviews/m01-av/index.md)同步登记，types只列报告链接，不改queue、不复制动态计数。支持/实际配置仍Unknown，候选及问题仍NeedsEvidence，均非等价、非缺实现、非验收通过。

本页11/11已登记有限静态Reviewed；不代表支持闭包、等价或父验收完成。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] 第三阶段Stage3GlobalLocked，全部13模块第二阶段全结束且另获授权前保持锁定。

x86/x64/托管NotRun；仅文档，无委派、终端脚本、运行、源码修改、修复或artifacts整理。
