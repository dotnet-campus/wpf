# M02-S2-Q10：连接上下文签名与支持

[组清单](checklist-001.md#q10-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L21) · [Inventory](../../inventory/m02-composition/files-001.md#L29) · [续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner M02/A/Q10。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。F017 `connectioncontext.cpp:1–679` 为 15 个类外定义；F018 `connectioncontext.h:1–109` 为 9 个可执行宏实例（6 分配、3 COM），其余方法声明回连 F017，不重计。声明与定义的参数名可不同，默认参数仅在声明。未发现其他自由函数、内联体、模板、lambda 或文件自有条件预处理；宏的有效配置与诊断尚待证。无 CandidateOnly；已展开，24/24 静态 Reviewed（F017 15/15，F018 9/9；仅静态方法完成）；16 个有限批。

<a id="context-constructor-next"></a>

## B01 · 上下文构造（静态已审）
- [x] **M02-F017-M001** `CConnectionContext::CConnectionContext(MilMarshalType::Enum mType, __in CMilConnection *pNotifTransport)` · cpp:35–45，h:34–37 · [review](../../reviews/m02-composition/M02-F017-M001.md)。

<a id="context-regular-allocation-next"></a>

## B02 · 常规分配与释放（静态已审）
- [x] **M02-F018-M001** `__allocator inline __bcount(cb) void * __cdecl CConnectionContext::operator new(size_t cb)` · h:32，`MemUtils.h:230` · [review](../../reviews/m02-composition/M02-F018-M001-M004.md)。
- [x] **M02-F018-M002** `__allocator inline __bcount(cb) void * __cdecl CConnectionContext::operator new[](size_t cb)` · h:32，`MemUtils.h:231` · [review](../../reviews/m02-composition/M02-F018-M001-M004.md)。
- [x] **M02-F018-M003** `inline void __cdecl CConnectionContext::operator delete(void *pv)` · h:32，`MemUtils.h:232` · [review](../../reviews/m02-composition/M02-F018-M001-M004.md)。
- [x] **M02-F018-M004** `inline void __cdecl CConnectionContext::operator delete[](void *pv)` · h:32，`MemUtils.h:233` · [review](../../reviews/m02-composition/M02-F018-M001-M004.md)。

<a id="context-placement-next"></a>

## B03 · 定位分配与释放（静态已审）
- [x] **M02-F018-M005** `inline __bcount(cb) void * __cdecl CConnectionContext::operator new(size_t cb, __bcount(cb) void *pv)` · h:32，`MemUtils.h:234` · [review](../../reviews/m02-composition/M02-F018-M005-M006.md)。
- [x] **M02-F018-M006** `inline void __cdecl CConnectionContext::operator delete(void *pv, void*)` · h:32，`MemUtils.h:235` · [review](../../reviews/m02-composition/M02-F018-M005-M006.md)。

<a id="context-com-ref-next"></a>

## B04 · COM 引用（静态已审）
- [x] **M02-F018-M007** `STDMETHOD_(ULONG, AddRef)(void)` · `CConnectionContext::AddRef`，h:43，`milcom.h:54` · [review](../../reviews/m02-composition/M02-F018-M007-M008.md)。
- [x] **M02-F018-M008** `STDMETHOD_(ULONG, Release)(void)` · `CConnectionContext::Release`，h:43，`milcom.h:55` · [review](../../reviews/m02-composition/M02-F018-M007-M008.md)。

<a id="context-query-interface-next"></a>

## B05 · 接口查询（独占，静态已审）
- [x] **M02-F018-M009** `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · `CConnectionContext::QueryInterface`，h:43，`milcom.h:56–57` · [review](../../reviews/m02-composition/M02-F018-M009.md)。

<a id="context-borrowed-lookup-next"></a>

## B06 · 查表借用（静态已审）
- [x] **M02-F017-M004** `HRESULT CConnectionContext::GetExistingComposition(HMIL_CHANNEL hChannel, CComposition **ppComposition)` · cpp:91–105，h:78–81 · [review](../../reviews/m02-composition/M02-F017-M004-M014.md)。
- [x] **M02-F017-M014** `HRESULT CConnectionContext::GetServerChannel(HMIL_CHANNEL hChannel, __out CMilServerChannel **ppServerChannel)` · cpp:649–653，h:60 · [review](../../reviews/m02-composition/M02-F017-M004-M014.md)。

<a id="owning-composition-next"></a>

## B07 · 分区归属（独占，静态已审）
- [x] **M02-F017-M013** `HRESULT CConnectionContext::GetOwningComposition(HMIL_CHANNEL hSourceChannel, __out_ecount(1) CComposition **ppComposition)` · cpp:587–643，h:62–65；源频道/新建，同线程/其他 · [review](../../reviews/m02-composition/M02-F017-M013.md)。

<a id="assign-channel-table-next"></a>

## B08 · 表槽关联（独占，静态已审）
- [x] **M02-F017-M005** `HRESULT CConnectionContext::AssignChannelInTable(HMIL_CHANNEL hChannel, HMIL_CHANNEL hSourceChannel, CMilServerChannel *pmilChannel, CComposition *pCompDevice)` · cpp:113–151，h:69–74 · [review](../../reviews/m02-composition/M02-F017-M005.md)。

<a id="context-open-channel-next"></a>

## B09 · 开通频道（独占，静态已审）
- [x] **M02-F017-M007** `HRESULT CConnectionContext::OpenChannel(HMIL_CHANNEL hChannel, HMIL_CHANNEL hSourceChannel)` · cpp:196–289，h:53；分槽后失败补偿 · [review](../../reviews/m02-composition/M02-F017-M007.md)。

<a id="context-submit-notify-next"></a>

## B10 · 批提交与回告转发（静态已审）
- [x] **M02-F017-M009** `HRESULT CConnectionContext::SendBatchToChannel(HMIL_CHANNEL hChannel, __in_ecount(1) CMilCommandBatch *pBatch)` · cpp:356–385，h:55 · [review](../../reviews/m02-composition/M02-F017-M009-M015.md)。
- [x] **M02-F017-M015** `HRESULT CConnectionContext::PostMessageToClient(__in const MIL_MESSAGE *pMsg, HMIL_CHANNEL hChannel)` · cpp:666–673，h:45–47 · [review](../../reviews/m02-composition/M02-F017-M009-M015.md)。

<a id="context-present-all-next"></a>

## B11 · 根分区合成（独占，静态已审）
- [x] **M02-F017-M011** `HRESULT CConnectionContext::PresentAllPartitions()` · cpp:459–525，h:49；无源频道、显示无效重试 · [review](../../reviews/m02-composition/M02-F017-M011.md)。

<a id="context-ensure-recorder-next"></a>

## B12 · 清理记录器（独占，静态已审）
- [x] **M02-F017-M003** `HRESULT CConnectionContext::EnsureRecorder()` · cpp:58–82，h:83；事件/批懒建 · [review](../../reviews/m02-composition/M02-F017-M003.md)。

<a id="context-forced-close-next"></a>

## B13 · 强制关闭（独占，静态已审）
- [x] **M02-F017-M010** `HRESULT CConnectionContext::CloseChannelForced(HMIL_CHANNEL hChannel, BOOL fCleanResource = FALSE)` · cpp:396–442，h:76；默认值仅声明，实参未读取 · [review](../../reviews/m02-composition/M02-F017-M010.md)。

<a id="context-close-channel-next"></a>

## B14 · 普通关闭（独占，静态已审）
- [x] **M02-F017-M008** `HRESULT CConnectionContext::CloseChannel(HMIL_CHANNEL hChannel)` · cpp:297–346，h:54 · [review](../../reviews/m02-composition/M02-F017-M008.md)。

<a id="context-shutdown-all-next"></a>

## B15 · 全频道关闭（独占，静态已审）
- [x] **M02-F017-M012** `HRESULT CConnectionContext::ShutDownAllChannels()` · cpp:535–578，h:50；强制失败继续、普通失败退出 · [review](../../reviews/m02-composition/M02-F017-M012.md)。

<a id="context-removal-destruction-next"></a>

## B16 · 表释放与析构（静态已审）
- [x] **M02-F017-M006** `virtual HRESULT CConnectionContext::RemoveChannelFromTable(HMIL_CHANNEL hChannel)` · cpp:161–179，h:67 · [review](../../reviews/m02-composition/M02-F017-M006-M002.md)。
- [x] **M02-F017-M002** `virtual CConnectionContext::~CConnectionContext()` · cpp:47–49，h:39 · [review](../../reviews/m02-composition/M02-F017-M006-M002.md)。

**已交付：[Q10 局部静态对账](../../reviews/m02-composition/q10-static-reconciliation.md)。** 仅核既有文档和证据边界，不作为最终处置。

<a id="pending-evidence"></a>

## 支持与映射（未验收）

- [ ] **F017:M006、M002 表释放与析构。** [B16](../../reviews/m02-composition/M02-F017-M006-M002.md) 已核退表与隐式析构；事件/批寿命、回告排空、退表重入与实际 ABI 待证。

- [ ] **F017:M012 全频道关闭。** [B15](../../reviews/m02-composition/M02-F017-M012.md) 已核继续/退出；失败残留、等待者、绑定及映射待证。

- [ ] **F017:M008 普通关闭。** [B14](../../reviews/m02-composition/M02-F017-M008.md) 已核关闭批与总是退表；失败覆盖、保活和绑定待证。

- [ ] **F017:M010 强制关闭。** [B13](../../reviews/m02-composition/M02-F017-M010.md) 已核批移交、等待和 Cleanup；失败成员状态、回告寿命及绑定待证。

- [ ] **F017:M003 清理记录器。** [B12](../../reviews/m02-composition/M02-F017-M003.md) 已核事件/批懒建，部分失败后的事件寿命、重复创建与绑定仍待证。

- [ ] **F017:M011 根分区合成。** [B11](../../reviews/m02-composition/M02-F017-M011.md) 已核根遍历及显示失效重试；浮点配置、顺序和保活待证。

- [ ] **F017:M009、M015 批提交与回告。** [B10](../../reviews/m02-composition/M02-F017-M009-M015.md) 已核批交接与 NoRef 转发；失效槽、拆表竞争、实际 ABI 与寿命待证。

- [ ] **F017:M007 开通频道。** [B09](../../reviews/m02-composition/M02-F017-M007.md) 已核关联、批移交和失败补偿；实际可见性、补偿失败与保活仍待证。

- [ ] **F017:M005 表槽关联。** [B08](../../reviews/m02-composition/M02-F017-M005.md) 已核表引用及部分失败回滚；槽残留、布局与退表竞争待证。

- [ ] **F017:M013 分区归属。** [B07](../../reviews/m02-composition/M02-F017-M013.md) 已核增持与工厂成功交付；实际绑定、共享与销毁竞争待证。

- [ ] **F017:M004、M014 查表借用。** [B06](../../reviews/m02-composition/M02-F017-M004-M014.md) 已核输出与错误；实际调用、关闭竞争和借用寿命待证。

- [ ] **F018:M009 接口查询。** [B05](../../reviews/m02-composition/M02-F018-M009.md) 已核成功增持与失败清槽；实际 ABI、IID 消费和回告寿命待证。

- [ ] **F018:M007–M008 COM 引用。** [B04](../../reviews/m02-composition/M02-F018-M007-M008.md) 已核首引用与末释放，双架构槽、回告重入、关闭保活和候选映射待证。

- [ ] **F018:M005–M006 定位分配与释放。** [B03](../../reviews/m02-composition/M02-F018-M005-M006.md) 已核清零及 ProcessHeap 释放；实际重载、异常、存储来源和映射待证。

- [ ] **F018:M001–M004 分配释放。** [B02](../../reviews/m02-composition/M02-F018-M001-M004.md) 已核独立实例；ABI、堆配对及候选映射待证。

- [ ] **F017:M001 上下文构造。** [B01](../../reviews/m02-composition/M02-F017-M001.md) 已核成员表、COM 首引用和 NoRef；布局、失败与回告寿命仍待证。

- [ ] **构建、包含、计量。** `uce.vcxproj:63` 编译 F017；cpp:16 → `precomp.hpp:87` → `uce.h:34` → F018。h:22–23 的 `MtExtern` 对 cpp:18–19 的 `MtDefine`；记录器名只是计量键，不是该物理范围内第二类。cpp:21–22 的 `ExternTag` 保留提供者/实际绑定待证；双架构 PCH、诊断和链接仍待证。
- [ ] **共享宏、类型与成员。** h:32 回连 `shared/util/UtilLib/MemUtils.h:229–235,244`；h:43 回连 `common/shared/milcom.h:53–57`。生成定义只计本类实例，不重计共享宏、基类、Q08/Q09。h:25 前置声明、85–105 数据是支持项；事件、批、表、NoRef 回告字段的 producer/consumer 由 B01/B08/B10/B12–B16 审，当前只登记。TS/RDP 部分注释不作编译分支。实际布局与堆配置待证。
- [ ] **依赖与候选。** Q09 仅直接依赖，不重审；其他传输/分区边只读必要切片。按签名核失效事件、批归属、错误、锁和候选映射。没有支持最终处置决定；Q10/A/M02/全局门未勾，四格 NotRun，Stage3GlobalLocked。
