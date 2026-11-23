# M01 A02 完整方法清单

[类型/完整读取](types-a02.md) · [签名框](../../checklists/m01-av/methods-a02.md) · [进度真源](../../reviews/m01-av/index.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F006=avloader.cpp，F007=avloader.h。known27，按cpp定义物理顺序稳定编号；声明不重复计数。所有行SourceLocated / UnmappedNeedsEvidence / Reviewed，finding=NeedsEvidence；报告链接见逐行，无运行结论。
D=定义本体无显式条件编译；宏/SDK/生成配置闭包Unknown，见类型页分列表。Q=queue-a A02文件级候选`WpfGfxShape/Code/WpfGfxShape/Core/Av/SystemMediaModule.cs`，不是逐方法映射。

| methodId（M01-F006-前缀） | 精确限定签名 | cpp定义 | 声明来源（去重） | 宏/仅声明 | mapping | 映射来源 | review |
|---|---|---|---|---|---|---|---|
| M001 | static HRESULT CAVLoader::Startup() | 129–135 | F007:32 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M001.md)，I007 NeedsEvidence | Reviewed |
| M002 | static void CAVLoader::Shutdown() | 146–153 | F007:33 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M002.md)，I007 NeedsEvidence | Reviewed |
| M003 | static HRESULT CAVLoader::GetEVRLoadRefAndCreateMedia(__deref_out_ecount(1) IMFSample **ppIMFSample) | 165–171 | F007:35–37 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M003.md)，I007 NeedsEvidence | Reviewed |
| M004 | static HRESULT CAVLoader::GetEVRLoadRefAndCreateDXSurfaceBuffer(__in REFIID riid, __in IUnknown* punkSurface, __in BOOL fBottomUpWhenLinear, __deref_out IMFMediaBuffer **ppIMFBuffer) | 183–198 | F007:39–44，末参名ppBuffer | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M004.md)，I007 NeedsEvidence | Reviewed |
| M005 | static HRESULT CAVLoader::GetDXVA2LoadRefAndCreateVideoAccelerationManager(__out UINT* resetToken, __deref_out_ecount(1) IDirect3DDeviceManager9** ppDXVAManager) | 211–218 | F007:51–54 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M005.md)，I007 NeedsEvidence | Reviewed |
| M006 | static HRESULT CAVLoader::GetEVRLoadRefAndCreateEnhancedVideoRendererForDShow(__in IUnknown *pOuterIUnknown, __deref_out_ecount(1) IUnknown **ppInnerIUnknown) | 230–237 | F007:46–49 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M006.md)，I007 NeedsEvidence | Reviewed |
| M007 | static HRESULT CAVLoader::GetEVRLoadRef() | 248–252 | F007:56 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M007.md)，I007 NeedsEvidence | Reviewed |
| M008 | static HRESULT CAVLoader::GetDXVA2LoadRef() | 263–267 | F007:58 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M008.md)，I007 NeedsEvidence | Reviewed |
| M009 | static HRESULT CAVLoader::GlobalGetEVRLoadRef() | 278–291 | F007:64 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M009.md)，I007 NeedsEvidence | Reviewed |
| M010 | static HRESULT CAVLoader::ReleaseEVRLoadRef() | 302–306 | F007:60 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M010.md)，I007 NeedsEvidence | Reviewed |
| M011 | static HRESULT CAVLoader::ReleaseDXVA2LoadRef() | 317–321 | F007:62 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M011.md)，I007 NeedsEvidence | Reviewed |
| M012 | static HRESULT CAVLoader::GlobalReleaseEVRLoadRef() | 332–344 | F007:66 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M012.md)，I007 NeedsEvidence | Reviewed |
| M013 | static HRESULT CAVLoader::CreateWmpOcx(__deref_out_ecount(1) IWMPPlayer **ppPlayer) | 346–350 | F007:68 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M013.md)，I007 NeedsEvidence | Reviewed |
| M014 | CAVLoaderInternal::CAVLoaderInternal() | 361–375 | F006:33 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M014.md)，I007 NeedsEvidence | Reviewed |
| M015 | CAVLoaderInternal::~CAVLoaderInternal() | 386–393 | F006:34 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M015.md)，I007 NeedsEvidence | Reviewed |
| M016 | HRESULT CAVLoaderInternal::Init() | 404–419 | F006:36 | D/有定义 | UnmappedNeedsEvidence | Q；[review独立M016段](../../reviews/m01-av/M01-A02-M016-020.md)，I007 NeedsEvidence | Reviewed |
| M017 | HRESULT CAVLoaderInternal::GetEVRLoadRefAndCreateMedia(__deref_out_ecount(1) IMFSample **ppIMFSample) | 431–474 | F006:38–40 | D/有定义 | UnmappedNeedsEvidence | Q；[review独立M017段](../../reviews/m01-av/M01-A02-M016-020.md)，I007 NeedsEvidence | Reviewed |
| M018 | HRESULT CAVLoaderInternal::GetEVRLoadRefAndCreateDXSurfaceBuffer(__in REFIID riid, __in IUnknown* punkSurface, __in BOOL fBottomUpWhenLinear, __deref_out IMFMediaBuffer **ppIMFBuffer) | 486–534 | F006:42–47，末参名ppBuffer | D/有定义 | UnmappedNeedsEvidence | Q；[review独立M018段](../../reviews/m01-av/M01-A02-M016-020.md)，I007 NeedsEvidence | Reviewed |
| M019 | HRESULT CAVLoaderInternal::GetDXVA2LoadRefAndCreateVideoAccelerationManager(__out UINT* resetToken, __deref_out_ecount(1) IDirect3DDeviceManager9** ppDXVAManager) | 546–606 | F006:49–52 | D/有定义 | UnmappedNeedsEvidence | Q；[review独立M019段](../../reviews/m01-av/M01-A02-M016-020.md)，I007 NeedsEvidence | Reviewed |
| M020 | HRESULT CAVLoaderInternal::GetEVRLoadRefAndCreateEnhancedVideoRendererForDShow(__in IUnknown *pOuterIUnknown, __deref_out_ecount(1) IUnknown **ppInnerIUnknown) | 618–687 | F006:54–57 | D/有定义 | UnmappedNeedsEvidence | Q；[review独立M020段](../../reviews/m01-av/M01-A02-M016-020.md)，I007 NeedsEvidence | Reviewed |
| M021 | HRESULT CAVLoaderInternal::GetEVRLoadRef() | 698–724 | F006:59 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M021.md)，I007 NeedsEvidence | Reviewed |
| M022 | HRESULT CAVLoaderInternal::GetDXVA2LoadRef() | 735–762 | F006:61 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M022.md)，I007 NeedsEvidence | Reviewed |
| M023 | HRESULT CAVLoaderInternal::ReleaseEVRLoadRef() | 773–791 | F006:63 | D/有定义 | UnmappedNeedsEvidence | Q；[review](../../reviews/m01-av/M01-A02-M023.md)，I007 NeedsEvidence | Reviewed |
| M024 | HRESULT CAVLoaderInternal::ReleaseDXVA2LoadRef() | 802–820 | F006:65 | D/有定义 | UnmappedNeedsEvidence | Q；[独立M024段](../../reviews/m01-av/M01-A02-M024-025.md#m024--releasedxva2loadref)，I007 NeedsEvidence | Reviewed |
| M025 | HRESULT CAVLoaderInternal::CleanupEVR() | 831–851 | F006:67 | D/有定义 | UnmappedNeedsEvidence | Q；[独立M025段](../../reviews/m01-av/M01-A02-M024-025.md#m025--cleanupevr)，I007 NeedsEvidence | Reviewed |
| M026 | HRESULT CAVLoaderInternal::CleanupDXVA2() | 862–880 | F006:69 | D/有定义 | UnmappedNeedsEvidence | Q；[独立M026段](../../reviews/m01-av/M01-A02-M026-027.md#m026--cleanupdxva2)，I007 NeedsEvidence | Reviewed |
| M027 | HRESULT CAVLoaderInternal::CreateWmpOcx(__deref_out_ecount(1) IWMPPlayer **ppPlayer) | 882–897 | F006:71 | D/有定义 | UnmappedNeedsEvidence | Q；[独立M027段](../../reviews/m01-av/M01-A02-M026-027.md#m027--createwmpocx)，I007 NeedsEvidence | Reviewed |

F007没有独立方法体，不发重复methodId；4个函数指针typedef不计方法，CEvrFilterWrapper前向声明不计方法。共享宏展开支持单列类型页，未认证零生成实体。
当前M001–M027共27/known27为Reviewed。M021–M023既有报告/方法框实读，补齐M023后收敛186→189，不重复计数；M024/M025与M026/M027按2+2交付独立完整签名段，各报告写后完整回读再勾真实框并同步本表。仅新增4，M01累计Reviewed193/known193，已知方法余0，不是模块完整分母。I007 NeedsEvidence，非Equivalent/Passed、非Confirmed/NotImplemented；完整分母Unknown / MethodInventoryIncomplete，Unknown支持父门不勾；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权；x86/x64/托管NotRun，不扩A03。以[review索引](../../reviews/m01-av/index.md)为唯一累计与调度真源。

当前续接覆盖上段历史调度：[A02支持分类review](../../reviews/m01-av/a02-support-disposition.md)已列账并回读，分类子框已勾，完整支持门仍未勾；继续真实queue A03，新增6个显式唯一定义仅枚举。M01 Reviewed193 / known199。下一唯一M01-F039-M001 `static HRESULT MediaInstance::Create(__in CEventProxy *pCEventProxy, __deref_out MediaInstance **ppMediaInstance)`，MediaInstance.cpp:31–58 / h:35–40，见[methods-a03](methods-a03.md)；未审未勾，Stage3仍GlobalLocked。
