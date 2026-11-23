# M01 A09 显式方法签名框

[inventory](../../inventory/m01-av/methods-a09.md) · [类型/去重](../../inventory/m01-av/types-a09.md) · [宏及支持续页](methods-a09-002.md)

owner F015 DummyPlayer.cpp；h F016 DummyPlayer.h；default，实际配置Unknown。初建全部未勾，仅独立report写后回读后勾对应项。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。

- [x] M01-F015-M001 `static HRESULT DummySurfaceRenderer::Create(__in MediaInstance *pMediaInstance, __deref_out DummySurfaceRenderer **ppDummySurfaceRenderer)` cpp:29–61 / h:35–40。[独立报告](../../reviews/m01-av/M01-A09-M001.md)已写后完整回读；仅已有静态结论文档交付，mapping/finding NeedsEvidence，候选RelatedCandidate，非Equivalent/Passed。
- [x] M01-F015-M002 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pbFrameReady)` cpp:66–93 / h:47–53。
- [x] M01-F015-M003 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_out_ecount(1) IWGXBitmapSource **ppMILBitmapSource)` cpp:95–114 / h:55–58。
- [x] M01-F015-M004 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::EndRender(void)` cpp:116–122 / h:60–61。
- [x] M01-F015-M005 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::EndComposition(__in CMilSlaveVideo *pCaller)` cpp:124–130 / h:63–65。
- [x] M01-F015-M006 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::GetContentRect(__out_ecount(1) MilPointAndSizeL *prcContent)` cpp:132–153 / h:67–69。
- [x] M01-F015-M007 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent)` cpp:155–177 / h:71–73。
- [x] M01-F015-M008 `void STDMETHODCALLTYPE DummySurfaceRenderer::SetIDirect3DDevice9(__in IDirect3DDevice9 *pIDirect3DDevice9)` cpp:179–188 / h:75–77。
- [x] M01-F015-M009 `HRESULT STDMETHODCALLTYPE DummySurfaceRenderer::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` cpp:202–232 / h:92–95。
- [x] M01-F015-M010 `DummySurfaceRenderer::DummySurfaceRenderer(__in MediaInstance *pMediaInstance)` cpp:237–248 / h:111–113；[独立报告](../../reviews/m01-av/M01-A09-M010.md)已写后完整回读。
- [x] M01-F015-M011 `DummySurfaceRenderer::~DummySurfaceRenderer(void)` cpp:250–257 / h:115–117；[独立报告](../../reviews/m01-av/M01-A09-M011.md)已写后完整回读。
- [x] M01-F015-M012 `HRESULT DummySurfaceRenderer::InitializeDummySource(__in UINT width, __in UINT height)` cpp:259–285 / h:119–123；[独立报告](../../reviews/m01-av/M01-A09-M012.md)已写后全文回读，mapping/finding NeedsEvidence(I012)。
- [x] M01-F015-M013 `void DummySurfaceRenderer::ForceFrameUpdate(__in UINT mediaWidth, __in UINT mediaHeight)` cpp:287–305 / h:82–86（声明名width/height）；[独立报告](../../reviews/m01-av/M01-A09-M013.md)已写后全文回读，mapping/finding NeedsEvidence(I012)，RelatedCandidate。

本批先实际回读M007/M008报告、已勾框及inventory行，M009报告/已勾框回读后补缺失inventory行，旧账补至Reviewed279 / known292、A09 9/22；不重复计审。仅新审M010构造与M011真实后继析构，完整原体、必要宏/基类/创建上下文及两个相关候选实际核读；两独立报告分别写后完整回读才勾框/登记。上述M010/M011为历史交付。M012报告与本页已勾框实际全文回读后，补齐inventory/I012/index旧账至Reviewed282 / known292、A09 12/22，不重复计审；mapping/finding NeedsEvidence([I012](../../issues/m01-av/M01-AV-I012.md))，RelatedCandidate，非Equivalent/Passed。上述282为M012历史补账。本次M013既有核读结论独立落盘并全文回读后勾框，仅新增1：当前Reviewed283 / known292，A09 13/22（显式13/13、宏0/9）。先置ready、初始化失败保留旧源/尺寸及ready、固定AVMediaFailed/E_OUTOFMEMORY事件见M013报告；候选责任对应仍待证。M012报告和本次涉及的旧账文档逐文件回读收尾，不重复计审；余9宏未审，不展开。宏0/9；支持/配置/双向映射/验收Unknown，父门不勾，NotRun；全13模块第二阶段结束且另获授权前GlobalStage3Locked。无委派/终端/脚本/运行/源码修改/artifacts整理。
