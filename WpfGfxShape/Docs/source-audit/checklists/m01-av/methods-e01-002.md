# E01 F014 方法checklist 002：第26–50项

## 当前第十批登记收尾（覆盖以下历史）
[H352/H357/H362/H367/H372报告](../../reviews/m01-av/M01-E01-H352-H372.md)已完整回读，五个真实完整签名已逐项核对，下列五Reviewed框据既有报告勾选。M01 Reviewed569/known647，E01 Reviewed50/known128；本页Reviewed25/25余0，inventory002 Reviewed28/28余0；本批+5、known+0。source/candidate Reviewed/Reviewed仅报告窗口，mapping Unknown / NeedsEvidence，Confirmed/NotImplemented新增0；不是等价、修复或验收闭包。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持/候选闭包、页组及全部13模块二阶段父门保持未勾，Stage3GlobalLocked至全二阶段结束且另获授权。x86/x64/托管NotRun，仅串行文档，无委派、终端脚本、构建测试、运行或源码修改。下一真实ID仅据inventory003首项M01-F014-H377 SetRenderState，仍NotReviewed；仅登记，不拓下一组。

## 历史第九批
[H331/H335/H339/H343/H347报告](../../reviews/m01-av/M01-E01-H331-H347.md)已写后全文回读；下列五Reviewed框据此勾选。M01 Reviewed564/known647，E01 Reviewed45/known128；本页Reviewed20/25余5，inventory002 Reviewed23/28余5。source/candidate Reviewed/Reviewed仅报告窗口；mapping Unknown / NeedsEvidence，Confirmed/NotImplemented新增0。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持/候选闭包、页组及全13模块二阶段父门未勾，Stage3GlobalLocked至全二阶段结束且另获授权。不修复，不判等价；NotRun，仅串行文档。下一真实H352/H357/H362/H367/H372未审。

## 当前第八批（覆盖以下历史）
[H297/H300/H315/H320/H325五独立段报告](../../reviews/m01-av/M01-E01-H297-H325.md)已写后全文回读，随后勾本批五Reviewed框。source/candidate Reviewed/Reviewed仅报告窗口，mapping Unknown / NeedsEvidence。M01 Reviewed559/known647，E01 Reviewed40/known128；本页Reviewed15/25余10，本批+5、known+0，Confirmed/NotImplemented新增0。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持/候选闭包、页组及全部13模块二阶段父门不勾。Stage3GlobalLocked至全部二阶段完成且另获授权前禁止修复。x86/x64/托管NotRun；唯一串行，仅文档，无委派、终端脚本、运行、源码修改。下一真实H331 SetViewport，未审。

## 当前第七批（以下旧当前段为历史）
[H243/H248/H286/H290/H294五独立段报告](../../reviews/m01-av/M01-E01-H243-H294.md)已实际写后全文回读，随后勾下列五Reviewed框。source/candidate Reviewed/Reviewed仅报告窗口，精确mapping Unknown / NeedsEvidence；本页Reviewed10/25、余15，M01 Reviewed554/known647，E01 Reviewed35/known128，本批+5、known+0。Confirmed/NotImplemented新增0。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；验收gate、支持/候选闭包、页组及全部13模块二阶段父门保持未勾。Stage3GlobalLocked至全部二阶段完成且另获授权，运行NotRun；仅串行文档，无委派、终端脚本、运行、源码修改或artifacts整理。下一真实H297 EndScene未审。

## 当前第六批（以下初始状态为历史）
[H200–H238五独立段报告](../../reviews/m01-av/M01-E01-H200-H238.md)已写后全文回读；下列H200/H209/H220/H231/H238五框勾选，仅source/candidate Reviewed/Reviewed窗口。本页Reviewed5/25；M01 Reviewed549/known647，E01 Reviewed30/known128。mapping Unknown / NeedsEvidence，完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收/支持/父门均不勾，Stage3GlobalLocked至全部13模块二阶段完成且另获授权，运行NotRun。下一真实H243未审。

[组门](checklist-002.md) · [E01索引](../../inventory/m01-av/types-e01.md) · [inventory002](../../inventory/m01-av/methods-e01-002.md)

唯一owner M01/E01/F014/CD3DDeviceWrapper；签名隐含 `CD3DDeviceWrapper::`，保留原ABI宏。以下25项均为N（NOTIMPL_METHOD有体），仅转录，不读取行为。每个框独立表示Reviewed，全部NotReviewed；source-review/candidate-review=NotReviewed/NotReviewed，候选NeedsEvidence，mapping Unknown。

- [x] M01-F014-H200 · `STDMETHOD(CreateIndexBuffer)(UINT Length, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DIndexBuffer9** ppIndexBuffer, HANDLE* pSharedHandle)` · [source H200–207][H]
- [x] M01-F014-H209 · `STDMETHOD(CreateRenderTarget)(UINT Width, UINT Height, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultisampleQuality, BOOL Lockable, IDirect3DSurface9** ppSurface, HANDLE* pSharedHandle)` · [source H209–218][H]
- [x] M01-F014-H220 · `STDMETHOD(CreateDepthStencilSurface)(UINT Width, UINT Height, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultisampleQuality, BOOL Discard, IDirect3DSurface9** ppSurface, HANDLE* pSharedHandle)` · [source H220–229][H]
- [x] M01-F014-H231 · `STDMETHOD(UpdateSurface)(IDirect3DSurface9* pSourceSurface, CONST RECT* pSourceRect, IDirect3DSurface9* pDestinationSurface, CONST POINT* pDestPoint)` · [source H231–236][H]
- [x] M01-F014-H238 · `STDMETHOD(UpdateTexture)(IDirect3DBaseTexture9* pSourceTexture, IDirect3DBaseTexture9* pDestinationTexture)` · [source H238–241][H]
- [x] M01-F014-H243 · `STDMETHOD(GetRenderTargetData)(IDirect3DSurface9* pRenderTarget, IDirect3DSurface9* pDestSurface)` · [source H243–246][H]
- [x] M01-F014-H248 · `STDMETHOD(GetFrontBufferData)(UINT iSwapChain, IDirect3DSurface9* pDestSurface)` · [source H248–251][H]
- [x] M01-F014-H286 · `STDMETHOD(SetDepthStencilSurface)(IDirect3DSurface9* pNewZStencil)` · [source H286–288][H]
- [x] M01-F014-H290 · `STDMETHOD(GetDepthStencilSurface)(IDirect3DSurface9** ppZStencilSurface)` · [source H290–292][H]
- [x] M01-F014-H294 · `STDMETHOD(BeginScene)()` · [source H294–295][H]
- [x] M01-F014-H297 · `STDMETHOD(EndScene)()` · [source H297–298][H]
- [x] M01-F014-H300 · `STDMETHOD(Clear)(DWORD Count, CONST D3DRECT* pRects, DWORD Flags, D3DCOLOR Color, float Z, DWORD Stencil)` · [source H300–307][H]
- [x] M01-F014-H315 · `STDMETHOD(SetTransform)(D3DTRANSFORMSTATETYPE State, CONST D3DMATRIX* pMatrix)` · [source H315–318][H]
- [x] M01-F014-H320 · `STDMETHOD(GetTransform)(D3DTRANSFORMSTATETYPE State, D3DMATRIX* pMatrix)` · [source H320–323][H]
- [x] M01-F014-H325 · `STDMETHOD(MultiplyTransform)(D3DTRANSFORMSTATETYPE, CONST D3DMATRIX*)` · [source H325–328][H]
- [x] M01-F014-H331 · `STDMETHOD(SetViewport)(CONST D3DVIEWPORT9* pViewport)` · [source H331–333][H]
- [x] M01-F014-H335 · `STDMETHOD(GetViewport)(D3DVIEWPORT9* pViewport)` · [source H335–337][H]
- [x] M01-F014-H339 · `STDMETHOD(SetMaterial)(CONST D3DMATERIAL9* pMaterial)` · [source H339–341][H]
- [x] M01-F014-H343 · `STDMETHOD(GetMaterial)(D3DMATERIAL9* pMaterial)` · [source H343–345][H]
- [x] M01-F014-H347 · `STDMETHOD(SetLight)(DWORD Index, CONST D3DLIGHT9*)` · [source H347–350][H]
- [x] M01-F014-H352 · `STDMETHOD(GetLight)(DWORD Index, D3DLIGHT9*)` · [source H352–355][H]
- [x] M01-F014-H357 · `STDMETHOD(LightEnable)(DWORD Index, BOOL Enable)` · [source H357–360][H]
- [x] M01-F014-H362 · `STDMETHOD(GetLightEnable)(DWORD Index, BOOL* pEnable)` · [source H362–365][H]
- [x] M01-F014-H367 · `STDMETHOD(SetClipPlane)(DWORD Index, CONST float* pPlane)` · [source H367–370][H]
- [x] M01-F014-H372 · `STDMETHOD(GetClipPlane)(DWORD Index, float* pPlane)` · [source H372–375][H]

## 验收gate（非方法计数）
- [ ] 25项逐方法证据与候选映射验收完成。
- [ ] 声明owner、支持/包含/SDK/ABI/配置与隐式实体闭包验收完成。

当前Reviewed25/25（此前Reviewed20/25、15/25、10/25及初始Reviewed0/25为历史）；支持父门、E01组及全局父门未勾。Stage3GlobalLocked：全部13模块二阶段完成前禁止修复，之后仍须另获授权。不创建空review，不新增行为结论。

[H]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/d3ddevicewrapper.h
