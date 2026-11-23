# E01 F014 可执行清单 005

## 当前第二十六批（覆盖以下历史）
[H793/H805/H811三独立段报告](../../reviews/m01-av/M01-E01-H793-H811.md)已写后全文回读1–32行，再勾checklist006三个Reviewed框并全文回读1–17行。M01 Reviewed647/known647，E01 Reviewed128/known128；本页22/22余0，checklist005 25/25、checklist006 3/3。本批三项source/candidate Reviewed/Reviewed限完整原宏及DXVA/decoder有限搜索、MF Reader协商与设备入口必要局部；精确mapping Unknown / candidate NeedsEvidence。Confirmed/候选NotImplemented新增0，不因原E_NOTIMPL stub或候选无同名判缺实现，不判等价、不修复。
20仅声明/外部定义owner、SDK/ABI/配置及candidate闭包仍Unknown / NeedsEvidence；完整分母Unknown / MethodInventoryIncomplete，SupportClosureUnknown。方法验收、支持、E01/M01及全部父门保持未勾，不能用128已知方法Reviewed代替组验收。全部13模块二阶段完成前第三阶段GlobalLocked，之后仍须独立授权；x86/x64/托管NotRun。下一真实queue组仅名称：E02 dxvamanagerwrapper（queue-e）；仅读名称，未展开、不自动授权。以下均历史。

## 历史第二十五批（不覆盖当前进度）
[H748/H758/H766/H787/H790五独立段报告](../../reviews/m01-av/M01-E01-H748-H790.md)已写后全文回读1–46行，再勾checklist005本批五Reviewed框并全文回读1–48行。M01 Reviewed644/known647、E01 Reviewed125/known128；本页19/22余3，checklist005 25/25余0，checklist006 0/3。本批五项source/candidate Reviewed/Reviewed仅完整原宏与有限候选/搜索，精确mapping Unknown / candidate NeedsEvidence；Confirmed/NotImplemented新增0，不判等价或缺实现，不修复。其余H793/H805/H811仍NotReviewed/NotReviewed，仅清单签名已读，未扩审原体或候选。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持及全部父门未勾。Stage3GlobalLocked至全部13模块二阶段完成且另获授权；x86/x64/托管NotRun。以下均历史。

## 历史第二十四批（不覆盖当前进度）
[H729/H736/H739/H742/H745五独立段报告](../../reviews/m01-av/M01-E01-H729-H745.md)已全文写后回读1–46行，再勾checklist005对应五Reviewed框并全文回读1–45行。M01 Reviewed639/known647、E01 Reviewed120/known128；本页14/22余8，checklist005 20/25余5。source/candidate Reviewed/Reviewed仅五完整源宏及必要呈现、等待和设备状态候选局部；优先级get/set仅等待邻接旁证，精确mapping Unknown / candidate NeedsEvidence。Confirmed/NotImplemented新增0，不判等价或缺实现，不修复；其余8项NotReviewed/NotReviewed。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；全部验收与父门未勾，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。下一真实五ID仅据本页：H748/H758/H766/H787/H790；仅inventory签名已读，未读其源体/候选，不计Reviewed。以下均历史。

## 历史第二十三批（不覆盖当前进度）
[H690/H694/H699/H706/H717五独立段报告](../../reviews/m01-av/M01-E01-H690-H717.md)已全文写后回读1–39行，再勾checklist005对应五Reviewed框。M01 Reviewed634/known647、E01 Reviewed115/known128；本页9/22余13，checklist005 15/25余10。source/candidate Reviewed/Reviewed仅完整源宏及必要设备query、资源合成、卷积和呈现局部；mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0。不判等价或缺实现，不修复。其余13项NotReviewed/NotReviewed。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；全部验收与父门未勾，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。下一真实项H729六参数PresentEx，后续H736/H739/H742/H745；以下均历史。

## 当前第二十二批（覆盖末尾历史）
[H660/H666/H672/H678/H684五独立段报告](../../reviews/m01-av/M01-E01-H660-H684.md)已全文写后回读1–47行；本页H666/H672/H678/H684 source/candidate Reviewed/Reviewed，仅完整源宏及必要bool设置缓存与patch绘制旁证，本页4/22余18。checklist005本批五框随后已勾并全文回读，10/25余15；inventory004 28/28余0。M01 Reviewed629/known647、E01 Reviewed110/known128；mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0，不判等价或缺实现。其余18项NotReviewed/NotReviewed。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；全部验收与父门未勾，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。下一真实ID仅据本页为M01-F014-H690 `STDMETHOD(CD3DDeviceWrapper::DeletePatch)(UINT Handle)`，本轮未读其源体；不扩审H694 CreateQuery。以下末尾转录进度为历史，不覆盖本节。

历史候选VideoComposition.cs、IndependentVideoFrameOwner.cs仍NeedsEvidence，mapping Unknown。[001](methods-e01-001.md)规则；ID前缀M01-F014-，所有签名owner CD3DDeviceWrapper。PresentEx两重载按参数数唯一，THIS_保留SDK宏，不另算隐藏方法。

| ID | 完整签名 | H位置/体 |
|---|---|---|
|H666|`STDMETHOD(SetPixelShaderConstantB)(UINT StartRegister, CONST BOOL* pConstantData, UINT BoolCount)`|666–670 N|
|H672|`STDMETHOD(GetPixelShaderConstantB)(UINT StartRegister, BOOL* pConstantData, UINT BoolCount)`|672–676 N|
|H678|`STDMETHOD(DrawRectPatch)(UINT Handle, CONST float* pNumSegs, CONST D3DRECTPATCH_INFO* pRectPatchInfo)`|678–682 N|
|H684|`STDMETHOD(DrawTriPatch)(UINT Handle, CONST float* pNumSegs, CONST D3DTRIPATCH_INFO* pTriPatchInfo)`|684–688 N|
|H690|`STDMETHOD(DeletePatch)(UINT Handle)`|690–692 N|
|H694|`STDMETHOD(CreateQuery)(D3DQUERYTYPE Type, IDirect3DQuery9** ppQuery)`|694–697 N|
|H699|`STDMETHOD(SetConvolutionMonoKernel)(UINT width, UINT height, float* rows, float* columns)`|699–704 N|
|H706|`STDMETHOD(ComposeRects)(IDirect3DSurface9* pSrc, IDirect3DSurface9* pDst, IDirect3DVertexBuffer9* pSrcRectDescs, UINT NumRects, IDirect3DVertexBuffer9* pDstRectDescs, D3DCOMPOSERECTSOP Operation, int Xoffset, int Yoffset)`|706–715 N|
|H717|`STDMETHOD(PresentEx)(CONST RECT* pSourceRect, CONST RECT* pDestRect, HWND hDestWindowOverride, CONST RGNDATA* pDirtyRegion, DWORD dwFlags)`|717–723 N|
|H729|`STDMETHOD(PresentEx)(CONST RECT *pSourceRect, CONST RECT *pDestRect, HWND hTargetWindow, CONST RGNDATA *pDestinationRegion, DWORD dwFlags, IDirect3DSurface9 *pSourceSurfaceOverride)`|729–734 N|
|H736|`STDMETHOD(GetGPUThreadPriority)(INT *pPriority)`|736–737 N|
|H739|`STDMETHOD(SetGPUThreadPriority)(INT Priority)`|739–740 N|
|H742|`STDMETHOD(WaitForVBlank)(UINT SwapChain)`|742–743 N|
|H745|`STDMETHOD(CheckDeviceState)(HWND hWindow)`|745–746 N|
|H748|`STDMETHODIMP CreateRenderTargetEx(UINT cpWidth, UINT cpHeight, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultiSampleQuality, BOOL Lockable, IDirect3DSurface9 **ppSurface, HANDLE* pSharedHandle, DWORD Usage)`|748–756 N|
|H758|`STDMETHODIMP CreateOffscreenPlainSurfaceEx(UINT Width, UINT Height, D3DFORMAT Format, D3DPOOL Pool, IDirect3DSurface9** ppSurface, HANDLE* pSharedHandle, DWORD Usage)`|758–764 N|
|H766|`STDMETHODIMP CreateDepthStencilSurfaceEx(UINT cpWidth, UINT cpHeight, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultiSampleQuality, BOOL Discardable, IDirect3DSurface9 **ppSurface, HANDLE* pSharedHandle, DWORD Usage)`|766–774 N|
|H787|`STDMETHOD(SetMaximumFrameLatency)(UINT MaxLatency)`|787–788 N|
|H790|`STDMETHOD(GetMaximumFrameLatency)(UINT *pMaxLatency)`|790–791 N|
|H793|`STDMETHOD(GetDXVACompressedBufferInfo)(THIS_ GUID* pGuid, DXVAUncompDataInfo* pUncompData, DWORD* pNumBuffers, DXVACompBufferInfo* pBufferInfo)`|793–798 N|
|H805|`STDMETHOD(GetDXVAInternalInfo)(THIS_ GUID* pGuid, DXVAUncompDataInfo* pUncompData, DWORD* pMemoryUsed)`|805–809 N|
|H811|`STDMETHOD(GetUncompressedDXVAFormats)(THIS_ GUID* pGuid, DWORD* pNumFormats, D3DFORMAT* pFormats)`|811–815 N|

22项；本轮全文回读本页，对照header H666–839至EOF核对完整签名、两PresentEx重载、三STDMETHODIMP及末尾带分号的NOTIMPL_METHOD，22个N在precomp.hpp:65展开为真实体，不因宏体后分号误作仅声明。总22+28+28+28+22=128，其中显式8、NOTIMPL114、allocation6。另20仅声明，不增known。SourceLocated，source-review/candidate-review仍NotReviewed/NotReviewed；全部已按[分页表](types-e01.md)转录至checklist005/006，方法框均未勾Reviewed0。支持/验收不勾，Stage3GlobalLocked。
