# M02-S2-Q37：从端资源与依赖通知

[组](checklist-002.md#q37-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L21) · [物理登记](../../inventory/m02-composition/files-002.md#L31) · [证据账](../../reviews/m02-composition/q37-resource-notifiers.md)。owner M02/E/Q37。

F068 `resslave.cpp:1–234` 九个类外定义。F069 `resslave.h:1–360` 十七个显式定义（含模板）与 h:70 三个 COM 宏实例；仅在物理定义处计，纯虚声明、位域、共享模板及 Q23 调用点不另计。签名省略 SAL。

- [x] <a id="q37-b01"></a>B01 · F069:M001 `NotificationEventArgs::NotificationEventArgs()` · h:33。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b01)
- [x] B01 · F069:M002 `CMilSlaveResource::CMilSlaveResource()` · h:55–58。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b01)
- [x] B01 · F069:M003 `virtual HRESULT CMilSlaveResource::Initialize()` · h:65。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b01)
- [x] B01 · F068:M001 `virtual CMilSlaveResource::~CMilSlaveResource()` · 23。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b01)
- [x] <a id="q37-b02"></a>B02 · F068:M002 `HRESULT CMilSlaveResource::RegisterNotifier(CMilSlaveResource* pNotifier)` · 36，独占。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b02)
- [x] <a id="q37-b03"></a>B03 · F068:M003 `void CMilSlaveResource::UnRegisterNotifierInternal(CMilSlaveResource* pNotifier)` · 67，独占。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b03)
- [x] <a id="q37-b04"></a>B04 · F069:M008 `template<class TResourceType> void CMilSlaveResource::UnRegisterNotifier(TResourceType*& pNotifier)` · h:94–108。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b04)
- [x] B04 · F069:M009 `virtual void CMilSlaveResource::UnRegisterNotifiers()` · h:115–117。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b04)
- [x] <a id="q37-b05"></a>B05 · F068:M006 `HRESULT CMilSlaveResource::RegisterNNotifiersInternal(CMilSlaveResource** prgResource, UINT n)` · 131，独占。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b05)
- [x] <a id="q37-b06"></a>B06 · F068:M007 `void CMilSlaveResource::UnRegisterNNotifiersInternal(CMilSlaveResource** prgResource, UINT n)` · 173，独占。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b06)
- [x] <a id="q37-b07"></a>B07 · F069:M010 `template<class TResourceType> inline HRESULT CMilSlaveResource::RegisterNNotifiers(TResourceType** prgNotifiers, UINT n)` · h:124 起。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b07)
- [x] B07 · F069:M011 `template<class TResourceType> inline void CMilSlaveResource::UnRegisterNNotifiers(TResourceType** prgNotifiers, UINT n)` · h:139 起。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b07)
- [x] <a id="q37-b08"></a>B08 · F068:M005 `VOID CMilSlaveResource::NotifyOnChanged(CMilSlaveResource* pSender, NotificationEventArgs::Flags e)` · 105，独占。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b08)
- [x] <a id="q37-b09"></a>B09 · F068:M004 `virtual BOOL CMilSlaveResource::OnChanged(CMilSlaveResource* pSender, NotificationEventArgs::Flags e)` · 91。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b09)
- [x] B09 · F069:M012 `VOID CMilSlaveResource::NotifyOnChanged(CMilSlaveResource* pSender)` · h:157–160。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b09)
- [x] B09 · F069:M013 `void CMilSlaveResource::SetDirty(BOOL fDirty)` · h:166–169。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b09)
- [x] B09 · F069:M014 `BOOL CMilSlaveResource::IsDirty() const` · h:171–174。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b09)
- [x] <a id="q37-b10"></a>B10 · F069:M015 `bool CMilSlaveResource::EnterResource()` · h:197–202。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b10)
- [x] B10 · F069:M016 `void CMilSlaveResource::LeaveResource()` · h:204–208。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b10)
- [x] B10 · F069:M017 `bool CMilSlaveResource::CanEnterResource() const` · h:210–213。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b10)
- [x] <a id="q37-b11"></a>B11 · F069:M018 `template<class TResourceType> HRESULT CMilSlaveResource::AddHandleToArrayAndReplace(HMIL_RESOURCE UNALIGNED* phObject, MIL_RESOURCE_TYPE resType, DynArray<TResourceType*, TRUE>* prgpResource, CMilSlaveHandleTable* pHandleTable)` · h:242–283，独占。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b11)
- [x] <a id="q37-b12"></a>B12 · F068:M008 `CMilCyclicResourceListEntry::CMilCyclicResourceListEntry(CMilSlaveHandleTable* pHTable)` · 208。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b12)
- [x] B12 · F068:M009 `CMilCyclicResourceListEntry::~CMilCyclicResourceListEntry()` · 227。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b12)
- [x] B12 · F069:M019 `void CMilCyclicResourceListEntry::MarkAsUnlisted()` · h:342–347。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b12)
- [x] B12 · F069:M020 `void CMilCyclicResourceListEntry::RemoveFromList()` · h:349–353。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b12)
- [x] <a id="q37-b13"></a>B13 · F069:M004 `ULONG STDMETHODCALLTYPE CMilSlaveResource::AddRef()` · h:70。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b13)
- [x] B13 · F069:M005 `ULONG STDMETHODCALLTYPE CMilSlaveResource::Release()` · h:70。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b13)
- [x] B13 · F069:M006 `HRESULT STDMETHODCALLTYPE CMilSlaveResource::QueryInterface(REFIID riid, void** ppvObject)` · h:70。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b13)
- [x] B13 · F069:M007 `HRESULT STDMETHODCALLTYPE CMilSlaveResource::HrFindInterface(REFIID riid, void** ppvObject)` · h:72–75。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-b13)

- [x] <a id="q37-s01"></a>S01 · F068 编译、计量与通知分派支持。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-s01)
- [x] <a id="q37-s02"></a>S02 · F069 布局、纯虚声明、模板与包含支持。[证据](../../reviews/m02-composition/q37-resource-notifiers.md#q37-s02)
- [x] <a id="q37-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q37-resource-notifiers.md#q37-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
