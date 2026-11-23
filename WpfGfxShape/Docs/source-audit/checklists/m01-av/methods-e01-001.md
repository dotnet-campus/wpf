# E01 F014 方法checklist 001：首25签名

## 当前第五批 / 本次十方法交付（覆盖以下历史）
[H147–H191报告](../../reviews/m01-av/M01-E01-H147-H191.md)已落盘并全文回读后勾五Reviewed框。连同[首五报告](../../reviews/m01-av/M01-E01-H120-H143.md)，本次+10、known+0；M01 Reviewed544/known647，E01 Reviewed25/known128；本页25/25仅有限静态Reviewed，未审0，不是页验收。source/candidate Reviewed/Reviewed仅报告窗口；mapping Unknown，NeedsEvidence，完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。验收/支持/页组与全13模块二阶段父门未勾；Stage3GlobalLocked至全二阶段完成且另获授权。x86/x64/托管NotRun。下一真实H200 CreateIndexBuffer见inventory002，未审。

## 当前第四批（覆盖以下历史）
[H120–H143报告](../../reviews/m01-av/M01-E01-H120-H143.md)已写后全文回读，五Reviewed框据此勾选。M01 Reviewed539/known647；E01 Reviewed20/known128；本页20/25 Reviewed，余5未审。source/candidate Reviewed/Reviewed仅报告窗口，mapping Unknown，NeedsEvidence；验收/支持/父门未勾，Stage3GlobalLocked至全13模块二阶段完成且另获授权。运行NotRun。下一真实H147/H153/H169/H181/H191。

## 当前第三批（覆盖下方历史计数）
[H097/H103/H107/H112/H117五独立shortreport](../../reviews/m01-av/M01-E01-H097-H117.md)已全文写后回读，随后五个Reviewed框勾选。累计M001–M006、H065/H068/H071/H091/H097/H103/H107/H112/H117共15项source/candidate Reviewed/Reviewed，仅限报告窗口；本页已审15/未审10。M01 Reviewed534/known647，E01 Reviewed15/known128；本批+5、known+0。精确mapping Unknown，finding NeedsEvidence，补证逐项留报告，无新增必要独立问题单。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；所有验收gate、支持与父门未勾。Stage3GlobalLocked至全部13模块二阶段结束且另获授权前；不修复、不判等价。下一真实五项H120/H124/H131/H138/H143，仅登记。下方旧当前与未完成边界中的初始计数均为历史。

[组门](checklist-002.md) · [原queue E01](../../plans/m01-av/queue-e.md) · [类型/核验证据与后续分页](../../inventory/m01-av/types-e01.md) · [inventory001](../../inventory/m01-av/methods-e01-001.md) · [inventory002](../../inventory/m01-av/methods-e01-002.md)

当前M001–M006、H065、H068、H071、H091共10项已有限静态source/candidate Reviewed/Reviewed；第二批见[五独立段报告](../../reviews/m01-av/M01-E01-M006-H091.md)，已全文写后回读，五方法框据此勾选。本批+5、known不变，M01 Reviewed529/known647、E01 Reviewed10/known128；本页25项已审10、未审15。精确mapping Unknown，finding NeedsEvidence逐项留报告，无新必要独立问题单。支持闭包/完整分母仍Unknown，验收及全部父门不勾。下方旧首批/建框计数为历史，不覆盖本段。

首批M001–M005证据见[五独立段报告](../../reviews/m01-av/M01-E01-M001-M005.md)，写后全文回读才勾方法框；其余NotReviewed。方法验收、支持闭包及全部父门仍未勾。下述全部NotReviewed为建框历史，不覆盖本段。H=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/d3ddevicewrapper.h；A=同根shared/util/UtilLib/MemUtils.h:229–235；N=core/av/precomp.hpp:65真实NOTIMPL_METHOD体。唯一physical owner M01/E01/F014/CD3DDeviceWrapper；不复制M08设备职责或M11宏支持体。全部SourceLocated，source-review/candidate-review=NotReviewed/NotReviewed，mapping/finding=NeedsEvidence，精确候选映射Unknown；不扩候选调查，不记录缺实现结论。签名保留STDMETHOD/STDMETHOD_原ABI宏，类限定是清单表示。

- [x] M01-F014-M001 · `__allocator inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new(size_t cb)` · H38/A230
- [x] M01-F014-M002 · `__allocator inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new[](size_t cb)` · H38/A231
- [x] M01-F014-M003 · `inline void __cdecl CD3DDeviceWrapper::operator delete(void * pv)` · H38/A232
- [x] M01-F014-M004 · `inline void __cdecl CD3DDeviceWrapper::operator delete[](void * pv)` · H38/A233
- [x] M01-F014-M005 · `inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new(size_t cb, __bcount(cb) void * pv)` · H38/A234
- [x] M01-F014-M006 · `inline void __cdecl CD3DDeviceWrapper::operator delete(void* pv, void*)` · H38/A235
- [x] M01-F014-H065 · `STDMETHOD(CD3DDeviceWrapper::TestCooperativeLevel)()` · H65–66/N
- [x] M01-F014-H068 · `STDMETHOD_(UINT, CD3DDeviceWrapper::GetAvailableTextureMem)()` · H68–69/显式体
- [x] M01-F014-H071 · `STDMETHOD(CD3DDeviceWrapper::EvictManagedResources)()` · H71–72/N
- [x] M01-F014-H091 · `STDMETHOD(CD3DDeviceWrapper::SetCursorProperties)(UINT XHotSpot, UINT YHotSpot, IDirect3DSurface9* pCursorBitmap)` · H91–95/N
- [x] M01-F014-H097 · `STDMETHOD_(void, CD3DDeviceWrapper::SetCursorPosition)(int X, int Y, DWORD Flags)` · H97–101/显式体
- [x] M01-F014-H103 · `STDMETHOD_(BOOL, CD3DDeviceWrapper::ShowCursor)(BOOL bShow)` · H103–105/显式体
- [x] M01-F014-H107 · `STDMETHOD(CD3DDeviceWrapper::CreateAdditionalSwapChain)(D3DPRESENT_PARAMETERS* pPresentationParameters, IDirect3DSwapChain9** pSwapChain)` · H107–110/N
- [x] M01-F014-H112 · `STDMETHOD(CD3DDeviceWrapper::GetSwapChain)(UINT iSwapChain, IDirect3DSwapChain9** pSwapChain)` · H112–115/N
- [x] M01-F014-H117 · `STDMETHOD_(UINT, CD3DDeviceWrapper::GetNumberOfSwapChains)()` · H117–118/显式体
- [x] M01-F014-H120 · `STDMETHOD(CD3DDeviceWrapper::Reset)(D3DPRESENT_PARAMETERS* pPresentationParameters)` · H120–122/N
- [x] M01-F014-H124 · `STDMETHOD(CD3DDeviceWrapper::Present)(CONST RECT* pSourceRect, CONST RECT* pDestRect, HWND hDestWindowOverride, CONST RGNDATA* pDirtyRegion)` · H124–129/N
- [x] M01-F014-H131 · `STDMETHOD(CD3DDeviceWrapper::GetBackBuffer)(UINT iSwapChain, UINT iBackBuffer, D3DBACKBUFFER_TYPE Type, IDirect3DSurface9** ppBackBuffer)` · H131–136/N
- [x] M01-F014-H138 · `STDMETHOD(CD3DDeviceWrapper::GetRasterStatus)(UINT iSwapChain, D3DRASTER_STATUS* pRasterStatus)` · H138–141/N
- [x] M01-F014-H143 · `STDMETHOD(CD3DDeviceWrapper::SetDialogBoxMode)(BOOL bEnableDialogs)` · H143–145/N
- [x] M01-F014-H147 · `STDMETHOD_(void, CD3DDeviceWrapper::SetGammaRamp)(UINT iSwapChain, DWORD Flags, __in_ecount(1) CONST D3DGAMMARAMP* pRamp)` · H147–151/显式体
- [x] M01-F014-H153 · `STDMETHOD_(void, CD3DDeviceWrapper::GetGammaRamp)(UINT iSwapChain, __out_ecount(1) D3DGAMMARAMP* pRamp)` · H153–156/显式体
- [x] M01-F014-H169 · `STDMETHOD(CD3DDeviceWrapper::CreateVolumeTexture)(UINT Width, UINT Height, UINT Depth, UINT Levels, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DVolumeTexture9** ppVolumeTexture, HANDLE* pSharedHandle)` · H169–179/N
- [x] M01-F014-H181 · `STDMETHOD(CD3DDeviceWrapper::CreateCubeTexture)(UINT EdgeLength, UINT Levels, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DCubeTexture9** ppCubeTexture, HANDLE* pSharedHandle)` · H181–189/N
- [x] M01-F014-H191 · `STDMETHOD(CD3DDeviceWrapper::CreateVertexBuffer)(UINT Length, DWORD Usage, DWORD FVF, D3DPOOL Pool, IDirect3DVertexBuffer9** ppVertexBuffer, HANDLE* pSharedHandle)` · H191–198/N

## 未完成边界（非方法审查框）

本页25个独立方法框全部未勾；E01 inventory已核128个定义、20仅声明不计known，E01 Reviewed0，M01 known647 / Reviewed519，新增Reviewed0。六页已建128/128方法框（25/25/25/25/25/3），全部未勾；002–006新增103项按真实inventory转录并逐页写后全文回读，未新增Reviewed。仅声明实际定义owner、支持/包含/SDK/ABI/配置及隐式实体闭包Partial / NeedsEvidence，E01组、M01及全局父门保持未勾。

全部分页见[类型/分页索引](../../inventory/m01-av/types-e01.md)。下一首审方法仅读签名：M01-F014-M001 `__allocator inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new(size_t cb)`（H38/A230）；本轮不读实现行为，不创建空review。

- [ ] 本页25项逐方法证据与候选映射验收完成。
- [ ] 声明owner、支持/包含/SDK/ABI/配置与隐式实体闭包验收完成。

Stage3GlobalLocked直到全部13模块二阶段全局门完成，修复仍需另获授权。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。
