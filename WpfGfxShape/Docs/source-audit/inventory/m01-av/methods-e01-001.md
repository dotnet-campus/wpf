# E01 F014 可执行清单 001

## 当前第五批 / 本次十方法交付（覆盖以下历史）
[H147–H191五方法报告](../../reviews/m01-av/M01-E01-H147-H191.md)全文写后回读再勾框；连同[H120–H143](../../reviews/m01-av/M01-E01-H120-H143.md)，本次Reviewed+10、known+0。M01 Reviewed544/known647；E01 Reviewed25/known128。本页全部22/22 source/candidate Reviewed/Reviewed仅报告窗口；002页前三项3/28，checklist001为25/25有限Reviewed，均非验收。精确mapping Unknown，finding NeedsEvidence，Confirmed/NotImplemented新增0，无新增必要独立问题单。完整分母Unknown / MethodInventoryIncomplete、父支持SupportClosureUnknown；方法验收/支持/页组/M01及全13模块二阶段父门未勾。Stage3GlobalLocked至全二阶段结束且另获授权；不修复不判等价，运行NotRun。下一真实H200 CreateIndexBuffer见002，未审。

## 当前第四批（覆盖以下历史）
[H120–H143报告](../../reviews/m01-av/M01-E01-H120-H143.md)已全文写后回读；五Reviewed框已勾。累计M001–M006与H065/H068/H071/H091/H097/H103/H107/H112/H117/H120/H124/H131/H138/H143 Reviewed/Reviewed，仅报告窗口。M01 Reviewed539/known647；E01 Reviewed20/known128；本页20/22，checklist001为20/25；本批+5、known+0。mapping Unknown，NeedsEvidence，无新增Confirmed/NotImplemented或必要独立问题单。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；验收与全13模块父门不勾，Stage3GlobalLocked，二阶段全部结束并另获授权前不修复。运行NotRun。下一真实H147/H153/H169/H181/H191。

## 当前第三批交付（覆盖下方全部历史计数）
[H097/H103/H107/H112/H117五独立shortreport](../../reviews/m01-av/M01-E01-H097-H117.md)已全文写后回读，checklist五Reviewed框已勾并全文回读。累计M001–M006、H065/H068/H071/H091/H097/H103/H107/H112/H117共15项source/candidate Reviewed/Reviewed，仅限真实报告窗口；本页22项已审15/未审7，checklist001的25项已审15/未审10。本批+5、known+0；M01 Reviewed534/known647，E01 Reviewed15/known128。
三显式体与两NOTIMPL宏体的输入、输出不写/返回类型分别记录；候选真实交换链创建/获取能力不机械判不等价，未定位游标/计数同义入口不判缺实现。精确mapping Unknown，finding NeedsEvidence逐项留报告，无新增必要独立问题单、Confirmed/NotImplemented新增0。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；方法验收、页/组与全部二阶段父门未勾。Stage3GlobalLocked：全部13模块二阶段结束且另获授权前不修复、不宣称等价；x86/x64/托管NotRun，无委派、终端脚本、运行、构建测试或源码修改。下一真实五项H120/H124/H131/H138/H143仅登记未审。

## 当前第二批交付（覆盖下方初始登记历史）

M001–M006、H065、H068、H071、H091共10项source/candidate=Reviewed/Reviewed，仅限实际静态窗口；其余12项NotReviewed/NotReviewed。本批五项真实签名和源体/宏、候选局部合同及逐项NeedsEvidence见[第二批五独立段报告](../../reviews/m01-av/M01-E01-M006-H091.md)，已全文写后回读；随后更新方法框。精确mapping Unknown，finding NeedsEvidence，不以候选定位无命中推缺实现，也不把已知源体行为全标Unknown。补证留真实报告，无新增必要独立问题单、无悬空问题链接。

本批Reviewed+5、known+0；M01 Reviewed529/known647，E01 Reviewed10/known128。本页22项Reviewed10、未审12；checklist001跨页25项Reviewed10、未审15。完整分母Unknown / MethodInventoryIncomplete、父支持SupportClosureUnknown；方法验收、页/组及M01/全部13模块二阶段父门均未勾。Stage3GlobalLocked至全部13模块二阶段结束且另获授权前；不修复、不判等价。x86/x64/托管NotRun，唯一串行、无委派/终端脚本/运行/源码修改。下方旧当前/本轮状态仅为历史。

当前M001–M005 source/candidate=Reviewed/Reviewed（仅有限静态窗口），见[首批五独立段报告](../../reviews/m01-av/M01-E01-M001-M005.md)；报告已全文回读，方法框已勾；其余17项NotReviewed/NotReviewed。精确mapping Unknown，finding NeedsEvidence，方法验收及父门未勾。以下为初始登记历史：初始全部NotReviewed / NotReviewed；候选入口VideoComposition.cs、IndependentVideoFrameOwner.cs均NeedsEvidence，精确mapping Unknown。H=types-e01.md唯一物理头；所有owner `CD3DDeviceWrapper` / M01 E01 F014。宏完整限定签名；其余行签名均隐含`CD3DDeviceWrapper::`，STDMETHOD/STDMETHOD_保留原ABI。N=NOTIMPL_METHOD（precomp.hpp65完整体）；I=显式inline；A=H38 allocation宏（MemUtils.h230–235）。配置和支持不重复计数。[类型/声明](types-e01.md)。

| ID（前缀M01-F014-） | 完整签名 | 位置/体 |
|---|---|---|
|M001|`__allocator inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new(size_t cb)`|H38 / A230|
|M002|`__allocator inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new[](size_t cb)`|H38 / A231|
|M003|`inline void __cdecl CD3DDeviceWrapper::operator delete(void * pv)`|H38 / A232|
|M004|`inline void __cdecl CD3DDeviceWrapper::operator delete[](void * pv)`|H38 / A233|
|M005|`inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new(size_t cb, __bcount(cb) void * pv)`|H38 / A234|
|M006|`inline void __cdecl CD3DDeviceWrapper::operator delete(void* pv, void*)`|H38 / A235|
|H065|`STDMETHOD(TestCooperativeLevel)()`|65–66 N|
|H068|`STDMETHOD_(UINT, GetAvailableTextureMem)()`|68–69 I|
|H071|`STDMETHOD(EvictManagedResources)()`|71–72 N|
|H091|`STDMETHOD(SetCursorProperties)(UINT XHotSpot, UINT YHotSpot, IDirect3DSurface9* pCursorBitmap)`|91–95 N|
|H097|`STDMETHOD_(void, SetCursorPosition)(int X, int Y, DWORD Flags)`|97–101 I|
|H103|`STDMETHOD_(BOOL, ShowCursor)(BOOL bShow)`|103–105 I|
|H107|`STDMETHOD(CreateAdditionalSwapChain)(D3DPRESENT_PARAMETERS* pPresentationParameters, IDirect3DSwapChain9** pSwapChain)`|107–110 N|
|H112|`STDMETHOD(GetSwapChain)(UINT iSwapChain, IDirect3DSwapChain9** pSwapChain)`|112–115 N|
|H117|`STDMETHOD_(UINT, GetNumberOfSwapChains)()`|117–118 I|
|H120|`STDMETHOD(Reset)(D3DPRESENT_PARAMETERS* pPresentationParameters)`|120–122 N|
|H124|`STDMETHOD(Present)(CONST RECT* pSourceRect, CONST RECT* pDestRect, HWND hDestWindowOverride, CONST RGNDATA* pDirtyRegion)`|124–129 N|
|H131|`STDMETHOD(GetBackBuffer)(UINT iSwapChain, UINT iBackBuffer, D3DBACKBUFFER_TYPE Type, IDirect3DSurface9** ppBackBuffer)`|131–136 N|
|H138|`STDMETHOD(GetRasterStatus)(UINT iSwapChain, D3DRASTER_STATUS* pRasterStatus)`|138–141 N|
|H143|`STDMETHOD(SetDialogBoxMode)(BOOL bEnableDialogs)`|143–145 N|
|H147|`STDMETHOD_(void, SetGammaRamp)(UINT iSwapChain, DWORD Flags, __in_ecount(1) CONST D3DGAMMARAMP* pRamp)`|147–151 I|
|H153|`STDMETHOD_(void, GetGammaRamp)(UINT iSwapChain, __out_ecount(1) D3DGAMMARAMP* pRamp)`|153–156 I|

22项；本轮完整回读本页，并对照原header H1–168及MemUtils.h:229–235核对完整签名与体边界。6个A、6个I、10个N，均有真实体；不将仅声明/vtable槽计作定义。SourceLocated；source-review/candidate-review仍NotReviewed/NotReviewed，本轮不是行为审查。首25项checklist另含002页前三项，见[首分页](../../checklists/m01-av/methods-e01-001.md)；支持配置闭包Partial/Unknown，不等同验收。
