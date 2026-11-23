# M01 A02 方法签名检查框

[完整方法/定义/声明/映射分列表](../../inventory/m01-av/methods-a02.md) · [完整文件类型与宏支持](../../inventory/m01-av/types-a02.md)。
27个已知唯一定义均已Reviewed；各真实方法框在独立报告交付并实际回读后勾选，不把清单当审查；支持父门仍未满足。cpp=avloader.cpp；头声明avloader.h与类内声明不重复计数。

- [x] M01-F006-M001 `static HRESULT CAVLoader::Startup()` — cpp:129–135
- [x] M01-F006-M002 `static void CAVLoader::Shutdown()` — cpp:146–153
- [x] M01-F006-M003 `static HRESULT CAVLoader::GetEVRLoadRefAndCreateMedia(__deref_out_ecount(1) IMFSample **ppIMFSample)` — cpp:165–171
- [x] M01-F006-M004 `static HRESULT CAVLoader::GetEVRLoadRefAndCreateDXSurfaceBuffer(__in REFIID riid, __in IUnknown* punkSurface, __in BOOL fBottomUpWhenLinear, __deref_out IMFMediaBuffer **ppIMFBuffer)` — cpp:183–198
- [x] M01-F006-M005 `static HRESULT CAVLoader::GetDXVA2LoadRefAndCreateVideoAccelerationManager(__out UINT* resetToken, __deref_out_ecount(1) IDirect3DDeviceManager9** ppDXVAManager)` — cpp:211–218
- [x] M01-F006-M006 `static HRESULT CAVLoader::GetEVRLoadRefAndCreateEnhancedVideoRendererForDShow(__in IUnknown *pOuterIUnknown, __deref_out_ecount(1) IUnknown **ppInnerIUnknown)` — cpp:230–237；[review](../../reviews/m01-av/M01-A02-M006.md)
- [x] M01-F006-M007 `static HRESULT CAVLoader::GetEVRLoadRef()` — cpp:248–252；[review](../../reviews/m01-av/M01-A02-M007.md)
- [x] M01-F006-M008 `static HRESULT CAVLoader::GetDXVA2LoadRef()` — cpp:263–267；[review](../../reviews/m01-av/M01-A02-M008.md)
- [x] M01-F006-M009 `static HRESULT CAVLoader::GlobalGetEVRLoadRef()` — cpp:278–291；[review](../../reviews/m01-av/M01-A02-M009.md)
- [x] M01-F006-M010 `static HRESULT CAVLoader::ReleaseEVRLoadRef()` — cpp:302–306；[review](../../reviews/m01-av/M01-A02-M010.md)
- [x] M01-F006-M011 `static HRESULT CAVLoader::ReleaseDXVA2LoadRef()` — cpp:317–321；[review](../../reviews/m01-av/M01-A02-M011.md)
- [x] M01-F006-M012 `static HRESULT CAVLoader::GlobalReleaseEVRLoadRef()` — cpp:332–344；[review](../../reviews/m01-av/M01-A02-M012.md)
- [x] M01-F006-M013 `static HRESULT CAVLoader::CreateWmpOcx(__deref_out_ecount(1) IWMPPlayer **ppPlayer)` — cpp:346–350；[review](../../reviews/m01-av/M01-A02-M013.md)
- [x] M01-F006-M014 `CAVLoaderInternal::CAVLoaderInternal()` — cpp:361–375；[review](../../reviews/m01-av/M01-A02-M014.md)
- [x] M01-F006-M015 `CAVLoaderInternal::~CAVLoaderInternal()` — cpp:386–393；[review](../../reviews/m01-av/M01-A02-M015.md)
- [x] M01-F006-M016 `HRESULT CAVLoaderInternal::Init()` — cpp:404–419；[独立review段](../../reviews/m01-av/M01-A02-M016-020.md#m016--init独立方法段)
- [x] M01-F006-M017 `HRESULT CAVLoaderInternal::GetEVRLoadRefAndCreateMedia(__deref_out_ecount(1) IMFSample **ppIMFSample)` — cpp:431–474；[review独立M017段](../../reviews/m01-av/M01-A02-M016-020.md)
- [x] M01-F006-M018 `HRESULT CAVLoaderInternal::GetEVRLoadRefAndCreateDXSurfaceBuffer(__in REFIID riid, __in IUnknown* punkSurface, __in BOOL fBottomUpWhenLinear, __deref_out IMFMediaBuffer **ppIMFBuffer)` — cpp:486–534；[review独立M018段](../../reviews/m01-av/M01-A02-M016-020.md)
- [x] M01-F006-M019 `HRESULT CAVLoaderInternal::GetDXVA2LoadRefAndCreateVideoAccelerationManager(__out UINT* resetToken, __deref_out_ecount(1) IDirect3DDeviceManager9** ppDXVAManager)` — cpp:546–606；[review独立M019段](../../reviews/m01-av/M01-A02-M016-020.md)
- [x] M01-F006-M020 `HRESULT CAVLoaderInternal::GetEVRLoadRefAndCreateEnhancedVideoRendererForDShow(__in IUnknown *pOuterIUnknown, __deref_out_ecount(1) IUnknown **ppInnerIUnknown)` — cpp:618–687；[review独立M020段](../../reviews/m01-av/M01-A02-M016-020.md)
- [x] M01-F006-M021 `HRESULT CAVLoaderInternal::GetEVRLoadRef()` — cpp:698–724；[review](../../reviews/m01-av/M01-A02-M021.md)
- [x] M01-F006-M022 `HRESULT CAVLoaderInternal::GetDXVA2LoadRef()` — cpp:735–762；[review](../../reviews/m01-av/M01-A02-M022.md)
- [x] M01-F006-M023 `HRESULT CAVLoaderInternal::ReleaseEVRLoadRef()` — cpp:773–791；[review](../../reviews/m01-av/M01-A02-M023.md)
- [x] M01-F006-M024 `HRESULT CAVLoaderInternal::ReleaseDXVA2LoadRef()` — cpp:802–820；[独立段](../../reviews/m01-av/M01-A02-M024-025.md#m024--releasedxva2loadref)
- [x] M01-F006-M025 `HRESULT CAVLoaderInternal::CleanupEVR()` — cpp:831–851；[独立段](../../reviews/m01-av/M01-A02-M024-025.md#m025--cleanupevr)
- [x] M01-F006-M026 `HRESULT CAVLoaderInternal::CleanupDXVA2()` — cpp:862–880；[独立段](../../reviews/m01-av/M01-A02-M026-027.md#m026--cleanupdxva2)
- [x] M01-F006-M027 `HRESULT CAVLoaderInternal::CreateWmpOcx(__deref_out_ecount(1) IWMPPlayer **ppPlayer)` — cpp:882–897；[独立段](../../reviews/m01-av/M01-A02-M026-027.md#m027--createwmpocx)

## 独立支持/父门

分类证据：[A02支持处置review](../../reviews/m01-av/a02-support-disposition.md)已写后完整回读；分类框不是合同闭包框，不增加方法计数。

- [x] S01：27匹配声明去重处置；无额外未匹配手写声明（既有完整清单）。
- [x] S02：前向声明及4个函数指针typedef按非方法分类。
- [x] S03：既有本地inline分类与precomp/tmh生成include边界列账；不认证生成零方法。
- [x] S04：宏/DBG/SDK/架构待证项、影响及最小补证动作已独立列账；下列闭包门仍未勾。
- [x] S05：全局/锁/动态导入/COM外部依赖与待证动作已列账；不认证外部生命周期。
- [x] S06：完整读取候选占位文件2行，文件局部可调用方法及CandidateOnly均0；全域映射仍待证。

- [ ] 宏/生成、DBG/SDK与架构配置闭包完成（本地无显式条件编译不等于该门完成）。
- [ ] 全局对象、CGuard/CCriticalSection和模块/COM外部入口支持合同闭合。
- [ ] CandidateOnly全量清单与逐方法双向映射完成；queue-a文件级入口不能代替方法证据。
- [ ] A02全方法及支持闭包完成。

无额外仅声明方法待处置，匹配声明和4个函数指针typedef不设重复方法框。M001–M027共27/known27已Reviewed，全部SourceLocated / UnmappedNeedsEvidence，finding=NeedsEvidence；不代表Equivalent/Passed。
M021–M023既有报告完整回读后收敛186→189，不重复计数；M024/M025、M026/M027按2+2交付独立完整签名段，写后完整回读再勾真实框，同步inventory、I007及唯一index。仅新增4，M01累计193/known193。I007 NeedsEvidence，问题7、Confirmed0、NotImplemented0；完整分母Unknown / MethodInventoryIncomplete，四项支持/父门保持未勾。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权；x86/x64/托管NotRun，不扩A03。累计与调度以[review索引](../../reviews/m01-av/index.md)为唯一真源。

当前续接覆盖上段历史“不扩A03”：支持项已有限分类列账，四项完整闭包/父门仍未勾，转入真实queue A03。新增6个显式定义仅枚举未审，M01 Reviewed193 / known199；下一唯一M01-F039-M001 `static HRESULT MediaInstance::Create(__in CEventProxy *pCEventProxy, __deref_out MediaInstance **ppMediaInstance)`，cpp:31–58。见[最新index](../../reviews/m01-av/index.md)。
