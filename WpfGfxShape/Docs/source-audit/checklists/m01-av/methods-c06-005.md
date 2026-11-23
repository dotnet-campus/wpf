# C06 签名框005：M053–M065（有限静态Reviewed）

[规则](../rules.md)；[库存005](../../inventory/m01-av/methods-c06-005.md)；[types](../../inventory/m01-av/types-c06.md)；[队列](../../plans/m01-av/c06-expansion-queue.md)；[唯一索引](../../reviews/m01-av/index.md)。F023=core/av/evrpresenter.cpp，F024=同目录EvrPresenter.h；完整路径见库存。本次仅M065–M069五份既有报告状态登记闭环，五报告已逐份全文读取并按methodId及完整签名核对；本页补勾M065并附N65，库存005既有M065登记核实保留、不重复计数；M066–M069见[真实签名框006](methods-c06-006.md)。M053–M064保留既有Reviewed。不读新源码、不新增结论。头声明同键去重，支持读取不另计Reviewed。

- [x] M01-F023-M053 `EvrPresenter::AVSurfaceRenderer::AVSurfaceRenderer(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine)`；Reviewed；[独立报告/N53](../../reviews/m01-av/M01-C06-M053.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2610–2614；初始化列表2614–2630；完整定义2610–2635；体2631–2635；h341–344。
- [x] M01-F023-M054 `EvrPresenter::AVSurfaceRenderer::~AVSurfaceRenderer(void)`；Reviewed；[独立报告/N54](../../reviews/m01-av/M01-C06-M054.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2637–2640；完整定义2637–2651；体2641–2651；h346–348。
- [x] M01-F023-M055 `HRESULT EvrPresenter::AVSurfaceRenderer::Init(__in EvrPresenter *pEvrPresenter, __in RenderClock *pRenderClock)`；Reviewed；[独立报告/N55](../../reviews/m01-av/M01-C06-M055.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2663–2667；完整定义2663–2708；体2668–2708；h350–354。
- [x] M01-F023-M056 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::QueryInterface(__in REFIID riid, __deref_out void **ppvObject)`；Reviewed；[独立报告/N56](../../reviews/m01-av/M01-C06-M056.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2713–2718；完整定义2713–2750；体2719–2750；h359–362。
- [x] M01-F023-M057 `STDMETHODIMP_(ULONG) EvrPresenter::AVSurfaceRenderer::AddRef(void)`；Reviewed；[独立报告/N57](../../reviews/m01-av/M01-C06-M057.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2752–2756；完整定义2752–2759；体2757–2759；h364–366。
- [x] M01-F023-M058 `STDMETHODIMP_(ULONG) EvrPresenter::AVSurfaceRenderer::Release(void)`；Reviewed；[独立报告/N58](../../reviews/m01-av/M01-C06-M058.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2761–2765；完整定义2761–2768；体2766–2768；h368–370。
- [x] M01-F023-M059 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pIsNewFrameReady)`；Reviewed；[独立报告/N59](../../reviews/m01-av/M01-C06-M059.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2783–2791；完整定义2783–2881；体2792–2881；h375–381，头pbFrameReady同键。
- [x] M01-F023-M060 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_opt_out_ecount(1) IWGXBitmapSource **ppWGXBitmapSource)`；Reviewed；[独立报告/N60](../../reviews/m01-av/M01-C06-M060.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2894–2901；完整定义2894–2972；体2902–2972；h383–386。
- [x] M01-F023-M061 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::EndRender()`；Reviewed；[独立报告/N61](../../reviews/m01-av/M01-C06-M061.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2985–2988；完整定义2985–2993；体2989–2993；h388–389。
- [x] M01-F023-M062 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::EndComposition(__in CMilSlaveVideo *pCaller)`；Reviewed；[独立报告/N62](../../reviews/m01-av/M01-C06-M062.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3004–3008；完整定义3004–3040；体3009–3040；h391–393。
- [x] M01-F023-M063 `HRESULT EvrPresenter::AVSurfaceRenderer::PostCompositionPassCleanup(void)`；Reviewed；[独立报告/N63](../../reviews/m01-av/M01-C06-M063.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3042–3046；完整定义3042–3115；体3047–3115；h499–502。
- [x] M01-F023-M064 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::GetContentRect(__out_ecount(1) MilPointAndSizeL *prcContent)`；Reviewed；[独立报告/N64](../../reviews/m01-av/M01-C06-M064.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3126–3131；完整定义3126–3162；体3132–3162；h395–397。
- [x] M01-F023-M065 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent)`；Reviewed；[独立报告/N65](../../reviews/m01-av/M01-C06-M065.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3173–3178；完整定义3173–3201；体3179–3201；h399–401。

cpp2610–3235连续分窗实读；h337–505核读；3203–3205 Normal methods自然边界停页。本页known13 / Reviewed13 / NotReviewed0；全局动态计数仅见唯一索引，known不增加、历史不重计。M053–M065有限静态Reviewed已勾。Reviewed非等价、非验收通过。本文件写后立即分窗回读全部改段。

历史枚举续接（非当前调度）M01-F023-M066 `HRESULT EvrPresenter::AVSurfaceRenderer::ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)`：cpp签名3217–3222、体始3223、h403–406；完整定义终点未核定，下页从3217重读。预读3206–3235不计known。嵌套余段、ProcessSamplesData构造3638–3646及外层尾部3648–3741继续串行展开。

- [ ] F025仅归C07；8 inline头声明不重计，4禁拷贝仅声明单列types；宏/生成实体/包含链/实际配置Unknown。
- [ ] 候选仅VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs粗入口，CandidateOnly / NeedsEvidence。
本页方法M053–M065均有限静态Reviewed；不代表支持或父验收完成。完整C06/M01分母Unknown / MethodInventoryIncomplete。
- [ ] N53–N65合同及候选问题验收：NeedsEvidence，未知不等价、不推缺实现、不修复。
- [ ] 支持/候选及C06/M01/全部13模块第二阶段父验收未完成。
- [ ] 第三阶段GlobalStage3Locked（台账Stage3GlobalLocked），全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次仅M065–M069既有报告状态登记；下一真实未勾M070仅见[签名框006](methods-c06-006.md)，不启动审查，queue不改。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N65–N69 finding=NeedsEvidence，Confirmed0。不新增结论，支持/宏/inline/实际配置及支持验收、C06/M01/全部13模块第二阶段父验收Unknown未勾，Stage3GlobalLocked保持。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。
