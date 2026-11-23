# E01 F014 方法checklist 005：第101–125项

[组门](checklist-002.md) · [E01索引](../../inventory/m01-av/types-e01.md) · [inventory004](../../inventory/m01-av/methods-e01-004.md) · [inventory005](../../inventory/m01-av/methods-e01-005.md)

唯一owner M01/E01/F014/CD3DDeviceWrapper；签名隐含 `CD3DDeviceWrapper::`，保留原ABI宏。以下25项均为N（NOTIMPL_METHOD有体），PresentEx两重载独立列项。每个框独立表示Reviewed；已勾二十五项source-review/candidate-review=Reviewed/Reviewed仅限对应报告；候选NeedsEvidence，mapping Unknown，不表示验收。

- [x] M01-F014-H634 · `STDMETHOD(SetPixelShader)(IDirect3DPixelShader9* pShader)` · [source H634–636][H]
- [x] M01-F014-H638 · `STDMETHOD(GetPixelShader)(IDirect3DPixelShader9** ppShader)` · [source H638–640][H]
- [x] M01-F014-H642 · `STDMETHOD(SetPixelShaderConstantF)(UINT StartRegister, CONST float* pConstantData, UINT Vector4fCount)` · [source H642–646][H]
- [x] M01-F014-H648 · `STDMETHOD(GetPixelShaderConstantF)(UINT StartRegister, float* pConstantData, UINT Vector4fCount)` · [source H648–652][H]
- [x] M01-F014-H654 · `STDMETHOD(SetPixelShaderConstantI)(UINT StartRegister, CONST int* pConstantData, UINT Vector4iCount)` · [source H654–658][H]
- [x] M01-F014-H660 · `STDMETHOD(GetPixelShaderConstantI)(UINT StartRegister, int* pConstantData, UINT Vector4iCount)` · [source H660–664][H]
- [x] M01-F014-H666 · `STDMETHOD(SetPixelShaderConstantB)(UINT StartRegister, CONST BOOL* pConstantData, UINT BoolCount)` · [source H666–670][H]
- [x] M01-F014-H672 · `STDMETHOD(GetPixelShaderConstantB)(UINT StartRegister, BOOL* pConstantData, UINT BoolCount)` · [source H672–676][H]
- [x] M01-F014-H678 · `STDMETHOD(DrawRectPatch)(UINT Handle, CONST float* pNumSegs, CONST D3DRECTPATCH_INFO* pRectPatchInfo)` · [source H678–682][H]
- [x] M01-F014-H684 · `STDMETHOD(DrawTriPatch)(UINT Handle, CONST float* pNumSegs, CONST D3DTRIPATCH_INFO* pTriPatchInfo)` · [source H684–688][H]
- [x] M01-F014-H690 · `STDMETHOD(DeletePatch)(UINT Handle)` · [source H690–692][H]
- [x] M01-F014-H694 · `STDMETHOD(CreateQuery)(D3DQUERYTYPE Type, IDirect3DQuery9** ppQuery)` · [source H694–697][H]
- [x] M01-F014-H699 · `STDMETHOD(SetConvolutionMonoKernel)(UINT width, UINT height, float* rows, float* columns)` · [source H699–704][H]
- [x] M01-F014-H706 · `STDMETHOD(ComposeRects)(IDirect3DSurface9* pSrc, IDirect3DSurface9* pDst, IDirect3DVertexBuffer9* pSrcRectDescs, UINT NumRects, IDirect3DVertexBuffer9* pDstRectDescs, D3DCOMPOSERECTSOP Operation, int Xoffset, int Yoffset)` · [source H706–715][H]
- [x] M01-F014-H717 · `STDMETHOD(PresentEx)(CONST RECT* pSourceRect, CONST RECT* pDestRect, HWND hDestWindowOverride, CONST RGNDATA* pDirtyRegion, DWORD dwFlags)` · [source H717–723][H]
- [x] M01-F014-H729 · `STDMETHOD(PresentEx)(CONST RECT *pSourceRect, CONST RECT *pDestRect, HWND hTargetWindow, CONST RGNDATA *pDestinationRegion, DWORD dwFlags, IDirect3DSurface9 *pSourceSurfaceOverride)` · [source H729–734][H]
- [x] M01-F014-H736 · `STDMETHOD(GetGPUThreadPriority)(INT *pPriority)` · [source H736–737][H]
- [x] M01-F014-H739 · `STDMETHOD(SetGPUThreadPriority)(INT Priority)` · [source H739–740][H]
- [x] M01-F014-H742 · `STDMETHOD(WaitForVBlank)(UINT SwapChain)` · [source H742–743][H]
- [x] M01-F014-H745 · `STDMETHOD(CheckDeviceState)(HWND hWindow)` · [source H745–746][H]
- [x] M01-F014-H748 · `STDMETHODIMP CreateRenderTargetEx(UINT cpWidth, UINT cpHeight, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultiSampleQuality, BOOL Lockable, IDirect3DSurface9 **ppSurface, HANDLE* pSharedHandle, DWORD Usage)` · [source H748–756][H]
- [x] M01-F014-H758 · `STDMETHODIMP CreateOffscreenPlainSurfaceEx(UINT Width, UINT Height, D3DFORMAT Format, D3DPOOL Pool, IDirect3DSurface9** ppSurface, HANDLE* pSharedHandle, DWORD Usage)` · [source H758–764][H]
- [x] M01-F014-H766 · `STDMETHODIMP CreateDepthStencilSurfaceEx(UINT cpWidth, UINT cpHeight, D3DFORMAT Format, D3DMULTISAMPLE_TYPE MultiSample, DWORD MultiSampleQuality, BOOL Discardable, IDirect3DSurface9 **ppSurface, HANDLE* pSharedHandle, DWORD Usage)` · [source H766–774][H]
- [x] M01-F014-H787 · `STDMETHOD(SetMaximumFrameLatency)(UINT MaxLatency)` · [source H787–788][H]
- [x] M01-F014-H790 · `STDMETHOD(GetMaximumFrameLatency)(UINT *pMaxLatency)` · [source H790–791][H]

## 当前第二十五批（覆盖以下历史进度）
[H748/H758/H766/H787/H790五独立段报告](../../reviews/m01-av/M01-E01-H748-H790.md)已写后全文回读1–46行，随后仅勾本批五Reviewed框。Reviewed25/25余0；M01 Reviewed644/known647、E01 Reviewed125/known128；inventory005 19/22余3，checklist006 0/3。source/candidate Reviewed/Reviewed限报告完整原宏与有限候选/搜索，mapping Unknown / candidate NeedsEvidence；Confirmed/NotImplemented新增0，不判等价或缺实现、不修复。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、支持及所有父门未勾。Stage3GlobalLocked至全部13模块二阶段完成且另获授权；x86/x64/托管NotRun。下一三真实ID仅取清单H793/H805/H811，未扩审。

## 历史第二十四批（不覆盖当前进度）
[H729/H736/H739/H742/H745五独立段报告](../../reviews/m01-av/M01-E01-H729-H745.md)已全文写后回读1–46行，随后仅勾对应五Reviewed框。Reviewed20/25余5；M01 Reviewed639/known647、E01 Reviewed120/known128；source/candidate Reviewed/Reviewed仅完整源宏及报告有限候选局部，精确mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0。不判等价或缺实现，不修复。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收与全部父门未勾，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。下一真实五ID仅据inventory005：H748/H758/H766/H787/H790，未扩审。

## 历史第二十三批（不覆盖当前进度）
[H690–H717报告](../../reviews/m01-av/M01-E01-H690-H717.md)已全文写后回读1–39行，随后五Reviewed框已勾。Reviewed15/25余10；M01 Reviewed634/known647、E01 Reviewed115/known128；source/candidate Reviewed/Reviewed仅报告局部，mapping Unknown / candidate NeedsEvidence。末尾第二十一/二十二批进度均为历史，不覆盖此节。

## 验收gate（非方法计数）
- [ ] 25项逐方法证据与候选映射验收完成。
- [ ] 声明owner、支持/包含/SDK/ABI/配置与隐式实体闭包验收完成。

[第二十一批五独立段报告](../../reviews/m01-av/M01-E01-H634-H654.md)已全文写后回读；H634/H638/H642/H648/H654 source/candidate Reviewed/Reviewed，仅完整源宏与报告列出的必要候选局部，mapping Unknown / candidate NeedsEvidence。[第二十二批五独立段报告](../../reviews/m01-av/M01-E01-H660-H684.md)已全文写后回读1–47行；H660/H666/H672/H678/H684随后勾Reviewed，source/candidate Reviewed/Reviewed仅完整源宏及必要I/B设置缓存与patch绘制旁证；mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0。其余NotReviewed/NotReviewed。Reviewed10/25余15；M01 Reviewed629/known647、E01 Reviewed110/known128；完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；支持父门、E01组及全局父门未勾。Stage3GlobalLocked：全部13模块二阶段完成前禁止修复，之后仍须另获授权。不创建空review，不新增行为结论。

[H]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/d3ddevicewrapper.h
