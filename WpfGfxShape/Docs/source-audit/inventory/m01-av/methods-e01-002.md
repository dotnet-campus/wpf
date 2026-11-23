# E01 F014 可执行清单 002

## 当前第十批登记收尾（覆盖以下历史）
[H352/H357/H362/H367/H372报告](../../reviews/m01-av/M01-E01-H352-H372.md)已完整回读并核对五个完整签名；checklist002五Reviewed框已勾，写后立即回读确认，验收gate未勾。五项source/candidate Reviewed/Reviewed仅既有报告窗口，mapping Unknown / NeedsEvidence。本页Reviewed28/known28余0；M01 Reviewed569/known647，E01 Reviewed50/known128；checklist002 Reviewed25/25余0，本批+5、known+0，Confirmed/NotImplemented新增0。有限静态Reviewed不是等价、修复或验收闭包。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持/候选闭包、页组及全部13模块二阶段父门保持未勾。Stage3GlobalLocked至全部二阶段结束且另获授权。x86/x64/托管NotRun；仅串行文档，无委派、终端脚本、构建测试、运行、源码修改或artifacts整理。
下一真实ID仅取自[inventory003](methods-e01-003.md)首项：M01-F014-H377，`STDMETHOD(CD3DDeviceWrapper::SetRenderState)(D3DRENDERSTATETYPE State, DWORD Value)`，H377–380 N，仍NotReviewed/NotReviewed；仅登记，不启动下一组。

## 历史第九批
[H331/H335/H339/H343/H347报告](../../reviews/m01-av/M01-E01-H331-H347.md)已写后全文回读，五Reviewed框已勾；五项source/candidate Reviewed/Reviewed仅报告窗口，mapping Unknown / NeedsEvidence。本页Reviewed23/known28余5；M01 Reviewed564/known647，E01 Reviewed45/known128，本批+5、known+0；checklist002 Reviewed20/25余5。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown，方法验收/支持/候选闭包/页组与全13模块二阶段父门不勾。Stage3GlobalLocked至全二阶段结束且另获授权；NotRun，不判等价/缺实现、不修复。下一真实后五：H352 GetLight、H357 LightEnable、H362 GetLightEnable、H367 SetClipPlane、H372 GetClipPlane，均未审。

## 当前第八批（覆盖以下历史）
[H297/H300/H315/H320/H325五独立段报告](../../reviews/m01-av/M01-E01-H297-H325.md)已写后全文回读，checklist002对应五Reviewed框已勾并全文回读。五项source/candidate Reviewed/Reviewed仅报告完整体及必要局部；mapping Unknown / NeedsEvidence。本页Reviewed18/known28、未审10；M01 Reviewed559/known647，E01 Reviewed40/known128，本批+5、known+0；checklist002 Reviewed15/25余10，Confirmed/NotImplemented新增0。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持/候选闭包、页组及全13模块二阶段父门不勾。Stage3GlobalLocked至全部13模块二阶段完成且另获授权前禁止修复。x86/x64/托管NotRun；唯一串行，仅文档，无委派、终端脚本、运行或源码修改，不由有限无命中推缺实现，不判等价。
下一真实清单五项（均未审）：H331 `STDMETHOD(SetViewport)(CONST D3DVIEWPORT9* pViewport)`；H335 `STDMETHOD(GetViewport)(D3DVIEWPORT9* pViewport)`；H339 `STDMETHOD(SetMaterial)(CONST D3DMATERIAL9* pMaterial)`；H343 `STDMETHOD(GetMaterial)(D3DMATERIAL9* pMaterial)`；H347 `STDMETHOD(SetLight)(DWORD Index, CONST D3DLIGHT9*)`。owner均CD3DDeviceWrapper，完整ABI沿下表；仅登记，不继续调查。

## 当前第七批（以下旧当前段为历史）
[H243/H248/H286/H290/H294报告](../../reviews/m01-av/M01-E01-H243-H294.md)已写后全文回读，随后checklist002对应五Reviewed框实际勾选并全文回读；这五项source/candidate Reviewed/Reviewed仅报告局部窗口，精确mapping Unknown、finding NeedsEvidence。当前本页Reviewed13/known28、未审15；M01 Reviewed554/known647，E01 Reviewed35/known128，本批+5、known+0。checklist002 Reviewed10/25。Confirmed/NotImplemented新增0，不由有限无命中推缺实现，不判等价。
完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持/候选闭包、页组及全13模块二阶段父门未勾。Stage3GlobalLocked至全部13模块二阶段完成且另获授权前禁止修复。x86/x64/托管NotRun；唯一串行，无委派、终端脚本、运行、源码修改或artifacts整理。下一真实H297 EndScene未审。本段覆盖下方建表及旧批次状态，不改变known或owner。

## 当前第六批（覆盖以下历史）
[H200–H238报告](../../reviews/m01-av/M01-E01-H200-H238.md)已全文写后回读；H200/H209/H220/H231/H238 source/candidate Reviewed/Reviewed仅报告窗口，checklist002五Reviewed框已勾。本页Reviewed8/known28、未审20；M01 Reviewed549/known647，E01 Reviewed30/known128，本批+5、known+0。mapping Unknown / NeedsEvidence；完整分母Unknown / MethodInventoryIncomplete、父支持SupportClosureUnknown，验收/支持/页组与全13模块二阶段父门不勾，Stage3GlobalLocked至全部二阶段完成且另获授权，NotRun。下一真实H243 GetRenderTargetData，未审。

## 当前第五批（覆盖以下建表历史）
[H147–H191报告](../../reviews/m01-av/M01-E01-H147-H191.md)已全文写后回读；本页H169/H181/H191三项source/candidate Reviewed/Reviewed，仅有限候选窗口，checklist001对应三框已勾；其余25项NotReviewed/NotReviewed。本页Reviewed3/known28，E01 Reviewed25/known128，M01 Reviewed544/known647；本次两批+10、known+0。mapping Unknown，NeedsEvidence，完整分母Unknown / MethodInventoryIncomplete、父支持SupportClosureUnknown；方法验收/支持/页组及全13模块二阶段父门未勾。Stage3GlobalLocked至全二阶段完成且另获授权；运行NotRun，不修复。下一真实H200：`STDMETHOD(CD3DDeviceWrapper::CreateIndexBuffer)(UINT Length, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DIndexBuffer9** ppIndexBuffer, HANDLE* pSharedHandle)`，仍未审。

以下为建表历史：全部NotReviewed / NotReviewed；candidate VideoComposition.cs、IndependentVideoFrameOwner.cs NeedsEvidence；mapping Unknown。沿用[001](methods-e01-001.md)唯一owner/ABI/N/I规则。ID前缀M01-F014-；以下所有签名owner均CD3DDeviceWrapper，不复制M08。

| ID | 完整签名 | H位置/体 |
|---|---|---|
|H169|`STDMETHOD(CreateVolumeTexture)(UINT Width, UINT Height, UINT Depth, UINT Levels, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DVolumeTexture9** ppVolumeTexture, HANDLE* pSharedHandle)`|169–179 N|
|H181|`STDMETHOD(CreateCubeTexture)(UINT EdgeLength, UINT Levels, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DCubeTexture9** ppCubeTexture, HANDLE* pSharedHandle)`|181–189 N|
|H191|`STDMETHOD(CreateVertexBuffer)(UINT Length, DWORD Usage, DWORD FVF, D3DPOOL Pool, IDirect3DVertexBuffer9** ppVertexBuffer, HANDLE* pSharedHandle)`|191–198 N|
|H200|`STDMETHOD(CreateIndexBuffer)(UINT Length, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DIndexBuffer9** ppIndexBuffer, HANDLE* pSharedHandle)`|200–207 N|
|H209|`STDMETHOD(CreateRenderTarget)(UINT Width, UINT Height, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultisampleQuality, BOOL Lockable, IDirect3DSurface9** ppSurface, HANDLE* pSharedHandle)`|209–218 N|
|H220|`STDMETHOD(CreateDepthStencilSurface)(UINT Width, UINT Height, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultisampleQuality, BOOL Discard, IDirect3DSurface9** ppSurface, HANDLE* pSharedHandle)`|220–229 N|
|H231|`STDMETHOD(UpdateSurface)(IDirect3DSurface9* pSourceSurface, CONST RECT* pSourceRect, IDirect3DSurface9* pDestinationSurface, CONST POINT* pDestPoint)`|231–236 N|
|H238|`STDMETHOD(UpdateTexture)(IDirect3DBaseTexture9* pSourceTexture, IDirect3DBaseTexture9* pDestinationTexture)`|238–241 N|
|H243|`STDMETHOD(GetRenderTargetData)(IDirect3DSurface9* pRenderTarget, IDirect3DSurface9* pDestSurface)`|243–246 N|
|H248|`STDMETHOD(GetFrontBufferData)(UINT iSwapChain, IDirect3DSurface9* pDestSurface)`|248–251 N|
|H286|`STDMETHOD(SetDepthStencilSurface)(IDirect3DSurface9* pNewZStencil)`|286–288 N|
|H290|`STDMETHOD(GetDepthStencilSurface)(IDirect3DSurface9** ppZStencilSurface)`|290–292 N|
|H294|`STDMETHOD(BeginScene)()`|294–295 N|
|H297|`STDMETHOD(EndScene)()`|297–298 N|
|H300|`STDMETHOD(Clear)(DWORD Count, CONST D3DRECT* pRects, DWORD Flags, D3DCOLOR Color, float Z, DWORD Stencil)`|300–307 N|
|H315|`STDMETHOD(SetTransform)(D3DTRANSFORMSTATETYPE State, CONST D3DMATRIX* pMatrix)`|315–318 N|
|H320|`STDMETHOD(GetTransform)(D3DTRANSFORMSTATETYPE State, D3DMATRIX* pMatrix)`|320–323 N|
|H325|`STDMETHOD(MultiplyTransform)(D3DTRANSFORMSTATETYPE, CONST D3DMATRIX*)`|325–328 N|
|H331|`STDMETHOD(SetViewport)(CONST D3DVIEWPORT9* pViewport)`|331–333 N|
|H335|`STDMETHOD(GetViewport)(D3DVIEWPORT9* pViewport)`|335–337 N|
|H339|`STDMETHOD(SetMaterial)(CONST D3DMATERIAL9* pMaterial)`|339–341 N|
|H343|`STDMETHOD(GetMaterial)(D3DMATERIAL9* pMaterial)`|343–345 N|
|H347|`STDMETHOD(SetLight)(DWORD Index, CONST D3DLIGHT9*)`|347–350 N|
|H352|`STDMETHOD(GetLight)(DWORD Index, D3DLIGHT9*)`|352–355 N|
|H357|`STDMETHOD(LightEnable)(DWORD Index, BOOL Enable)`|357–360 N|
|H362|`STDMETHOD(GetLightEnable)(DWORD Index, BOOL* pEnable)`|362–365 N|
|H367|`STDMETHOD(SetClipPlane)(DWORD Index, CONST float* pPlane)`|367–370 N|
|H372|`STDMETHOD(GetClipPlane)(DWORD Index, float* pPlane)`|372–375 N|

28项；本轮全文回读本页，对照header H169–375完整参数、声明间隙、NOTIMPL_METHOD后缀及precomp.hpp:65真实宏体，28个N均为定义，不是接口纯声明。SourceLocated，source-review/candidate-review仍NotReviewed/NotReviewed；支持/配置Unknown，Stage3GlobalLocked。前三项归checklist首25项，余25项已转录至[checklist002](../../checklists/m01-av/methods-e01-002.md)，全部未勾，Reviewed0，详见[分页表](types-e01.md)。
