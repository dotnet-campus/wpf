# M02-S2-Q36：渲染目标管理器

[组](checklist-002.md#q36-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L20) · [物理登记](../../inventory/m02-composition/files-002.md#L29) · [组账](../../reviews/m02-composition/q36-target-manager.md)。owner M02/D/Q36。

F066 `rendertargetmanager.cpp:1–1366` 含 26 个类外定义。F067 `rendertargetmanager.h:1–194` 含 h:48 六个 `DECLARE_METERHEAP_ALLOC` 实例；无其他显式内联。下列签名属 `CRenderTargetManager`，省略 SAL。配对声明、函数指针 typedef、常量及仪表列表不另计；DBG 体归所属定义。Q08/Q24/Q35 只引用。

- [x] <a id="q36-b01"></a>B01 · F066:M001 `CRenderTargetManager(CComposition* pComposition)` · 29，独占；DBG。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b01)
- [x] <a id="q36-b02"></a>B02 · F066:M003 `static HRESULT Create(CComposition* pComposition, CRenderTargetManager** ppRenderTargetManager)` · 83，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b02)
- [x] <a id="q36-b03"></a>B03 · F066:M017 `HRESULT AddRenderTarget(CRenderTarget* pTarget)` · 874，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b03)
- [x] <a id="q36-b04"></a>B04 · F066:M018 `void RemoveRenderTarget(CRenderTarget* pTarget)` · 910，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b04)
- [x] <a id="q36-b05"></a>B05 · F066:M002 `virtual ~CRenderTargetManager()` · 67。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b05)
- [x] B05 · F066:M005 `void ReleaseTargets()` · 166。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b05)
- [x] <a id="q36-b06"></a>B06 · F066:M006 `HRESULT NotifyDisplaySetChange(bool invalid, int displayCount)` · 198。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b06)
- [x] B06 · F066:M007 `HRESULT UpdateRenderTargetFlags()` · 224。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b06)
- [x] <a id="q36-b07"></a>B07 · F066:M009 `HRESULT Render(bool* pfPresentNeeded)` · 325，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b07)
- [x] <a id="q36-b08"></a>B08 · F066:M010 `HRESULT HandleRenderErrors(HRESULT hr)` · 407，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b08)
- [x] <a id="q36-b09"></a>B09 · F066:M013 `HRESULT Present(UINT* puiRefreshRate, MilPresentationResults::Enum* pePresentationResults, QPC_TIME* pqpcPresentationTime)` · 588，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b09)
- [x] <a id="q36-b10"></a>B10 · F066:M011 `HRESULT HandlePresentErrors(HRESULT hr)` · 468，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b10)
- [x] <a id="q36-b11"></a>B11 · F066:M004 `HRESULT InitializeForDWM()` · 116，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b11)
- [x] <a id="q36-b12"></a>B12 · F066:M014 `HRESULT WaitToPresent(UINT* puiRefreshRate, MilPresentationResults::Enum* pePresentationResults, QPC_TIME* pqpcPresentationTime)` · 670，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b12)
- [x] <a id="q36-b13"></a>B13 · F066:M024 `HRESULT WaitForDwm(UINT* puiRefreshRate, MilPresentationResults::Enum* pePresentationResults, QPC_TIME* pqpcPresentationTime, QPC_TIME qpcCurrentTime)` · 1154，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b13)
- [x] <a id="q36-b14"></a>B14 · F066:M025 `HRESULT WaitForTarget(UINT* puiRefreshRate, MilPresentationResults::Enum* pePresentationResults, QPC_TIME* pqpcPresentationTime, QPC_TIME qpcCurrentTime)` · 1232，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b14)
- [x] <a id="q36-b15"></a>B15 · F066:M012 `UINT GetSyncDisplayID(UINT cDisplays)` · 534，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b15)
- [x] <a id="q36-b16"></a>B16 · F066:M008 `HRESULT IsGPUThrottlingEnabled(bool* pfEnabled)` · 252，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b16)
- [x] <a id="q36-b17"></a>B17 · F066:M015 `HRESULT WaitForGPU()` · 735，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b17)
- [x] <a id="q36-b18"></a>B18 · F066:M016 `void SleepForGPUThrottling(int iTimeToSleep)` · 792，独占；DBG。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b18)
- [x] <a id="q36-b19"></a>B19 · F066:M019 `HRESULT EnableVBlankSync(CMilServerChannel* pChannel)` · 942，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b19)
- [x] <a id="q36-b20"></a>B20 · F066:M020 `void DisableVBlankSync(CMilServerChannel* pChannel)` · 1006。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b20)
- [x] <a id="q36-b21"></a>B21 · F066:M021 `HRESULT WaitForVBlank()` · 1035，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b21)
- [x] <a id="q36-b22"></a>B22 · F066:M022 `void AdvanceFrame()` · 1085。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b22)
- [x] B22 · F066:M023 `HRESULT GetNumQueuedPresents(UINT* puNumQueuedPresents)` · 1112。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b22)
- [x] <a id="q36-b23"></a>B23 · F066:M026 `HRESULT GetHardwareRenderInterface(IRenderTargetInternal** ppIRT)` · 1322，独占。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b23)
- [x] <a id="q36-b24"></a>B24 · F067:M001 `inline void* __cdecl operator new(size_t cb)` · h:48。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b24)
- [x] B24 · F067:M002 `inline void* __cdecl operator new[](size_t cb)` · h:48。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b24)
- [x] B24 · F067:M003 `inline void __cdecl operator delete(void* pv)` · h:48。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b24)
- [x] B24 · F067:M004 `inline void __cdecl operator delete[](void* pv)` · h:48。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b24)
- [x] <a id="q36-b25"></a>B25 · F067:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:48。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b25)
- [x] B25 · F067:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:48。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-b25)

- [x] <a id="q36-s01"></a>S01 · F066 PCH、计量、条件诊断与分派支持。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-s01)
- [x] <a id="q36-s02"></a>S02 · F067 字段、常量、动态 API 签名及包含支持。[证据](../../reviews/m02-composition/q36-target-manager.md#q36-s02)
- [x] <a id="q36-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q36-target-manager.md#q36-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
