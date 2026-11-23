# C06 方法库存005：嵌套AVSurfaceRenderer首段

## 当前有限审查：M065完成

本页known13 / Reviewed13 / NotReviewed0；M053–M065既有Reviewed登记核实保留。本次全文读取既有M065报告并核对methodId、完整签名和有限静态交付，不新读源码、不重复登记或计数。与[真实签名框005](../../checklists/m01-av/methods-c06-005.md)同键；本批另四方法见[库存006](methods-c06-006.md)。全局计数仅见[唯一索引](../../reviews/m01-av/index.md)，known不增、支持不重计；queue不改。本文件写后立即分窗回读。

- [ ] N65候选及问题验收：CandidateOnly / NeedsEvidence，Confirmed0；非不等价、非缺实现。
- [ ] 支持/实际配置及支持验收：Unknown。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

下方旧批叙述及计数均为历史，不作为当前状态；签名行保留并更新真实Reviewed。

F023=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp`；F024=同目录`EvrPresenter.h`。承接[004](methods-c06-004.md)，本次仅M060–M064五方法独立有限静态审查，完整原体及必要candidate局部实读，五报告逐份写后全文回读；M053–M059保留既有Reviewed，M065仍NotReviewed，finding=NoneRecorded不表示无问题；合并签名空白、去参数间注释，保留实现返回宏/SAL/空参数。

## 完整签名

以下限定前缀均为`EvrPresenter::AVSurfaceRenderer::`，展开后的限定签名为唯一键。

- [x] M01-F023-M053 `EvrPresenter::AVSurfaceRenderer::AVSurfaceRenderer(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine)`；Reviewed；[N53独立报告](../../reviews/m01-av/M01-C06-M053.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M054 `EvrPresenter::AVSurfaceRenderer::~AVSurfaceRenderer(void)`；Reviewed；[N54独立报告](../../reviews/m01-av/M01-C06-M054.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M055 `HRESULT EvrPresenter::AVSurfaceRenderer::Init(__in EvrPresenter *pEvrPresenter, __in RenderClock *pRenderClock)`；Reviewed；[N55独立报告](../../reviews/m01-av/M01-C06-M055.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M056 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::QueryInterface(__in REFIID riid, __deref_out void **ppvObject)`；Reviewed；[N56独立报告](../../reviews/m01-av/M01-C06-M056.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M057 `STDMETHODIMP_(ULONG) EvrPresenter::AVSurfaceRenderer::AddRef(void)`；Reviewed；[N57独立报告](../../reviews/m01-av/M01-C06-M057.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M058 `STDMETHODIMP_(ULONG) EvrPresenter::AVSurfaceRenderer::Release(void)`；Reviewed；[N58独立报告](../../reviews/m01-av/M01-C06-M058.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M059 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pIsNewFrameReady)`；Reviewed；[N59独立报告](../../reviews/m01-av/M01-C06-M059.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M060 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_opt_out_ecount(1) IWGXBitmapSource **ppWGXBitmapSource)`；Reviewed；[N60独立报告](../../reviews/m01-av/M01-C06-M060.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M061 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::EndRender()`；Reviewed；[N61独立报告](../../reviews/m01-av/M01-C06-M061.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M062 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::EndComposition(__in CMilSlaveVideo *pCaller)`；Reviewed；[N62独立报告](../../reviews/m01-av/M01-C06-M062.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M063 `HRESULT EvrPresenter::AVSurfaceRenderer::PostCompositionPassCleanup(void)`；Reviewed；[N63独立报告](../../reviews/m01-av/M01-C06-M063.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M064 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::GetContentRect(__out_ecount(1) MilPointAndSizeL *prcContent)`；Reviewed；[N64独立报告](../../reviews/m01-av/M01-C06-M064.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M065 `STDMETHODIMP EvrPresenter::AVSurfaceRenderer::GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent)`；Reviewed；[N65独立报告](../../reviews/m01-av/M01-C06-M065.md) CandidateOnly / NeedsEvidence，Confirmed0。

## 边界及声明去重（含端点）

| 尾号 | cpp签名 | 完整定义 | 花括号体 | h同键声明 |
|---|---|---|---|---|
| M053 | 2610–2614 | 2610–2635 | 2631–2635 | 341–344 |
| M054 | 2637–2640 | 2637–2651 | 2641–2651 | 346–348 |
| M055 | 2663–2667 | 2663–2708 | 2668–2708 | 350–354 |
| M056 | 2713–2718 | 2713–2750 | 2719–2750 | 359–362 |
| M057 | 2752–2756 | 2752–2759 | 2757–2759 | 364–366 |
| M058 | 2761–2765 | 2761–2768 | 2766–2768 | 368–370 |
| M059 | 2783–2791 | 2783–2881 | 2792–2881 | 375–381 |
| M060 | 2894–2901 | 2894–2972 | 2902–2972 | 383–386 |
| M061 | 2985–2988 | 2985–2993 | 2989–2993 | 388–389 |
| M062 | 3004–3008 | 3004–3040 | 3009–3040 | 391–393 |
| M063 | 3042–3046 | 3042–3115 | 3047–3115 | 499–502 |
| M064 | 3126–3131 | 3126–3162 | 3132–3162 | 395–397 |
| M065 | 3173–3178 | 3173–3201 | 3179–3201 | 399–401 |

M053初始化列表2614–2630单列；签名右括号与冒号同在2614。cpp2610–3235连续分窗实读，截断以2735起窗口补齐；h337–505核读。3203–3205 Normal methods为自然边界，3206–3235只作续接不计known。限定类型+参数类型去重13头声明；M059头pbFrameReady与实现pIsNewFrameReady同键；STDMETHOD/STDMETHOD_与实现宏同键，ABI配置Unknown。

本页known13 / Reviewed13 / NotReviewed0；本文件写后立即回读全部改段，并再次核对M065既有登记；全局动态计数仅见[唯一索引](../../reviews/m01-av/index.md)，known不增加，历史不重计。见[真实签名框005](../../checklists/m01-av/methods-c06-005.md)、[队列](../../plans/m01-av/c06-expansion-queue.md)、[types](types-c06.md)。

历史枚举续接（非当前调度）M01-F023-M066 `HRESULT EvrPresenter::AVSurfaceRenderer::ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)`：cpp签名3217–3222，体始3223，h403–406；下页从3217重读10–20完整定义，完整定义终点尚未核定。嵌套余段至3633、F023 ProcessSamplesData构造3638–3646及外层3648–3741仍待展开。

- [ ] F025仅归C07，8 inline头声明不重计；4禁拷贝仅声明（嵌套h429–436）沿types独列。
- [ ] 宏/生成实体/包含链/实际配置Unknown；完整分母Unknown / MethodInventoryIncomplete。
- [ ] 候选仅VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs粗入口，CandidateOnly / NeedsEvidence。
- [ ] 支持/候选及C06/M01/全部13模块第二阶段父验收未完成。
- [ ] 第三阶段GlobalStage3Locked（台账Stage3GlobalLocked），全13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次仅M065–M069既有报告状态登记；M065保留既有Reviewed，另四项见库存006，下一真实未勾M070仅见[签名框006](../../checklists/m01-av/methods-c06-006.md)，不启动，queue不改。N53–N65合同及candidate映射仍NeedsEvidence；source=SourceLocated，source-review/candidate-review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence，finding=NeedsEvidence，Confirmed0。Reviewed非等价、非NotImplemented、非验收通过；未知不等价、不推缺实现、不修复。支持及父验收Unknown未勾。无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理；x86/x64/托管NotRun。
