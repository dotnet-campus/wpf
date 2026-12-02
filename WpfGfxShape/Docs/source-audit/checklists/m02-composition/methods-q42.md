# M02-S2-Q42：服务端通道

[组](checklist-002.md#q42-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L26) · [物理登记](../../inventory/m02-composition/files-002.md#L40) · [证据账](../../reviews/m02-composition/q42-server-channel.md)。owner M02/A/Q42。

F077 `serverchannel.cpp:1–187` 九类外定义；F078 `serverchannel.h:1–81` 一个显式内联、h:34 清零堆六实例和 h:35 两个覆盖实例（`RefCountBase.h:74–76`）。签名均属 `CMilServerChannel`，省略 SAL；无本地条件定义，配对声明、共享模板及 Q23 从表不重计。

- [x] <a id="q42-b01"></a>B01 · F077:M002 `CMilServerChannel(CConnectionContext* pTransport, IMilBatchDevice* pdevTarget, HMIL_CHANNEL hChannel)` · 69–88。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b01)
- [x] B01 · F077:M003 `virtual ~CMilServerChannel()` · 90–94。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b01)
- [x] <a id="q42-b02"></a>B02 · F077:M001 `static HRESULT Create(CConnectionContext* pTransport, IMilBatchDevice* pdevTarget, HMIL_CHANNEL hChannel, CMilServerChannel** ppChannel)` · 29–65，独占。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b02)
- [x] <a id="q42-b03"></a>B03 · F077:M004 `HRESULT SubmitBatch(CMilCommandBatch* pBatch)` · 99–103，独占。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b03)
- [x] <a id="q42-b04"></a>B04 · F077:M005 `VOID SignalFinishedFlush(HRESULT hrReported)` · 108–137，独占。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b04)
- [x] <a id="q42-b05"></a>B05 · F077:M006 `VOID SetServerSideFlushEvent(HANDLE hSyncFlushEvent)` · 142–145。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b05)
- [x] B05 · F077:M009 `HRESULT PostMessageToChannel(const MIL_MESSAGE* pNotification)` · 180–185。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b05)
- [x] <a id="q42-b06"></a>B06 · F077:M007 `CMilSlaveHandleTable* GetChannelTable()` · 157–160。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b06)
- [x] B06 · F077:M008 `CComposition* GetComposition()` · 164–167。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b06)
- [x] B06 · F078:M009 `HMIL_CHANNEL GetChannel() const` · h:52–55。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b06)
- [x] <a id="q42-b07"></a>B07 · F078:M007 `ULONG STDMETHODCALLTYPE AddRef() override` · h:35。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b07)
- [x] B07 · F078:M008 `ULONG STDMETHODCALLTYPE Release() override` · h:35。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b07)
- [x] <a id="q42-b08"></a>B08 · F078:M001 `inline void* __cdecl operator new(size_t cb)` · h:34。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b08)
- [x] B08 · F078:M002 `inline void* __cdecl operator new[](size_t cb)` · h:34。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b08)
- [x] B08 · F078:M003 `inline void __cdecl operator delete(void* pv)` · h:34。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b08)
- [x] B08 · F078:M004 `inline void __cdecl operator delete[](void* pv)` · h:34。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b08)
- [x] <a id="q42-b09"></a>B09 · F078:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:34。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b09)
- [x] B09 · F078:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:34。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-b09)

- [x] <a id="q42-s01"></a>S01 · F077 PCH、计量、诊断与协议分派支持。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-s01)
- [x] <a id="q42-s02"></a>S02 · F078 布局、声明、引用/堆与包含支持。[证据](../../reviews/m02-composition/q42-server-channel.md#q42-s02)
- [x] <a id="q42-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q42-server-channel.md#q42-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
