# M01 A09 方法 inventory 1/2：显式定义

[类型/声明去重](types-a09.md) · [宏续页](methods-a09-002.md) · [签名框](../../checklists/m01-av/methods-a09.md)

S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；cpp=DummyPlayer.cpp，h=DummyPlayer.h；owner F015，branch default（实际配置Unknown）。source SourceLocated；显式13项M001–M013均Reviewed；余9宏NotReviewed（见续页）；mapping/finding NeedsEvidence；execution NotRun。

| methodId | 完整签名（声明SAL保留，参数名差异注明） | cpp / h | review |
|---|---|---|---|
| M01-F015-M001 | static HRESULT DummySurfaceRenderer::Create(__in MediaInstance *pMediaInstance, __deref_out DummySurfaceRenderer **ppDummySurfaceRenderer) | 29–61 / 35–40 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M001.md)已写后回读；mapping/finding NeedsEvidence，候选RelatedCandidate |
| M01-F015-M002 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pbFrameReady) | 66–93 / 47–53 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M002.md)已写后回读；mapping/finding NeedsEvidence(I012) |
| M01-F015-M003 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_out_ecount(1) IWGXBitmapSource **ppMILBitmapSource) | 95–114 / 55–58 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M003.md)已写后回读；mapping/finding NeedsEvidence(I012) |
| M01-F015-M004 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::EndRender(void) | 116–122 / 60–61 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M004.md)已写后回读；mapping/finding NeedsEvidence(I012) |
| M01-F015-M005 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::EndComposition(__in CMilSlaveVideo *pCaller) | 124–130 / 63–65 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M005.md)已写后回读；mapping/finding NeedsEvidence(I012) |
| M01-F015-M006 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::GetContentRect(__out_ecount(1) MilPointAndSizeL *prcContent) | 132–153 / 67–69 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M006.md)已写后回读；mapping/finding NeedsEvidence(I012) |
| M01-F015-M007 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent) | 155–177 / 71–73 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M007.md)已写后完整回读；mapping/finding NeedsEvidence(I012)，RelatedCandidate |
| M01-F015-M008 | void STDMETHODCALLTYPE DummySurfaceRenderer::SetIDirect3DDevice9(__in IDirect3DDevice9 *pIDirect3DDevice9) | 179–188 / 75–77 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M008.md)已写后完整回读；mapping/finding NeedsEvidence(I012)，RelatedCandidate |
| M01-F015-M009 | HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject) | 202–232 / 92–95 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M009.md)已实际完整回读；mapping/finding NeedsEvidence(I012)，RelatedCandidate |
| M01-F015-M010 | DummySurfaceRenderer::DummySurfaceRenderer(__in MediaInstance *pMediaInstance) | 237–248 / 111–113 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M010.md)已写后完整回读；mapping/finding NeedsEvidence(I012)，RelatedCandidate |
| M01-F015-M011 | DummySurfaceRenderer::~DummySurfaceRenderer(void) | 250–257 / 115–117 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M011.md)已写后完整回读；mapping/finding NeedsEvidence(I012)，RelatedCandidate |
| M01-F015-M012 | HRESULT DummySurfaceRenderer::InitializeDummySource(__in UINT width, __in UINT height) | 259–285 / 119–123 | Reviewed；[报告](../../reviews/m01-av/M01-A09-M012.md)已实际全文回读；mapping/finding NeedsEvidence(I012)，RelatedCandidate |
| M01-F015-M013 | void DummySurfaceRenderer::ForceFrameUpdate(__in UINT mediaWidth, __in UINT mediaHeight) | 287–305 / 82–86（声明名width/height） | Reviewed；[报告](../../reviews/m01-av/M01-A09-M013.md)已写后全文回读；mapping/finding NeedsEvidence(I012)，RelatedCandidate |

cpp的SetIDirect3DDevice9定义写void，h以STDMETHOD_(void, ...)声明；保留声明调用约定，不制造第二方法。先实际回读M007/M008报告、已勾框和inventory行，M009报告/已勾框回读后补齐缺行，旧账补至Reviewed279 / known292、A09 9/22，不重复计审。本批仅新审M010构造与M011析构，两独立报告分别写后完整回读，再勾框登记；原体、必要宏/基类/创建及两个候选相关上下文实际核读。上述M010/M011交付为历史281。M012报告及已勾框实际全文回读后补齐本页Reviewed行、I012和索引旧账：当前Reviewed282 / known292，A09 12/22（显式12/13、宏0/9），本次补账不重复计审；完整M01分母Unknown。mapping/finding NeedsEvidence(I012)，RelatedCandidate，非Equivalent/Passed/Confirmed/NotImplemented。上述282为M012历史补账。本次仅M013既有核读结论独立落盘并全文回读、真实框勾选后登记，新增1：当前Reviewed283 / known292，A09 13/22（显式13/13、宏0/9）。原先置ready再初始化，失败保留旧源/尺寸与ready，固定提交AVMediaFailed/E_OUTOFMEMORY；候选对应和事件消费闭包待证。M012报告及本次涉及旧账逐文件回读收尾，不重复计审。余9宏NotReviewed，本次不展开。支持/配置/验收Unknown，父项不勾，NotRun；全13模块第二阶段结束且另获授权前GlobalStage3Locked。无委派/终端/脚本/运行/源码修改/artifacts整理。
