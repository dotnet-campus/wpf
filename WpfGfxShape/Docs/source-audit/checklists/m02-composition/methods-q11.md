# M02-S2-Q11：跨线程交接签名与支持

[组清单](checklist-001.md#q11-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L22) · [物理清单](../../inventory/m02-composition/files-001.md#L31) · [续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner M02/B/Q11。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。F019 `crossthreadcomposition.cpp` 至 537 行，15 个类外定义；F020 `crossthreadcomposition.h` 至 137 行，8 个宏实例（6 分配、2 引用），无额外自由函数、模板、lambda 或显式类内定义。以类、完整签名及物理定义去重；头部声明回连 F019，默认参数和 override 只在声明出现，基类实现与其他类宏实例不重计。无 CandidateOnly。已展开：23/23 静态 Reviewed（F019 15/15，F020 8/8；仅静态方法完成），共 18 批。

<a id="cross-thread-constructor-next"></a>

## B01 · 跨线程构造（静态已审）
- [x] **M02-F019-M001** `CCrossThreadComposition::CCrossThreadComposition(__in MilMarshalType::Enum marshalType)` · cpp:35–46，h:41 · [review](../../reviews/m02-composition/M02-F019-M001.md)。

<a id="cross-thread-factory-next"></a>

## B02 · 工厂（独占，静态已审）
- [x] **M02-F019-M003** `static HRESULT CCrossThreadComposition::Create(__in MilMarshalType::Enum marshalType, __out_ecount(1) CCrossThreadComposition **ppCrossThreadComposition)` · cpp:74–97，h:49–52 · [review](../../reviews/m02-composition/M02-F019-M003.md)。

<a id="cross-thread-allocation-next"></a>

## B03 · 常规分配与释放（静态已审）
- [x] **M02-F020-M001** `__allocator inline __bcount(cb) void * __cdecl CCrossThreadComposition::operator new(size_t cb)` · h:39，MemUtils.h:230 · [review](../../reviews/m02-composition/M02-F020-M001-M004.md)。
- [x] **M02-F020-M002** `__allocator inline __bcount(cb) void * __cdecl CCrossThreadComposition::operator new[](size_t cb)` · h:39，MemUtils.h:231 · [review](../../reviews/m02-composition/M02-F020-M001-M004.md)。
- [x] **M02-F020-M003** `inline void __cdecl CCrossThreadComposition::operator delete(void *pv)` · h:39，MemUtils.h:232 · [review](../../reviews/m02-composition/M02-F020-M001-M004.md)。
- [x] **M02-F020-M004** `inline void __cdecl CCrossThreadComposition::operator delete[](void *pv)` · h:39，MemUtils.h:233 · [review](../../reviews/m02-composition/M02-F020-M001-M004.md)。

<a id="cross-thread-placement-next"></a>

## B04 · 定位分配与释放（静态已审）
- [x] **M02-F020-M005** `inline __bcount(cb) void * __cdecl CCrossThreadComposition::operator new(size_t cb, __bcount(cb) void *pv)` · h:39，MemUtils.h:234 · [review](../../reviews/m02-composition/M02-F020-M005-M006.md)。
- [x] **M02-F020-M006** `inline void __cdecl CCrossThreadComposition::operator delete(void *pv, void*)` · h:39，MemUtils.h:235 · [review](../../reviews/m02-composition/M02-F020-M005-M006.md)。

<a id="cross-thread-ref-next"></a>

## B05 · 引用计数转发（静态已审）
- [x] **M02-F020-M007** `STDMETHOD_(ULONG, AddRef)(void) override` · `CCrossThreadComposition::AddRef`，h:46，RefCountBase.h:75 · [review](../../reviews/m02-composition/M02-F020-M007-M008.md)。
- [x] **M02-F020-M008** `STDMETHOD_(ULONG, Release)(void) override` · `CCrossThreadComposition::Release`，h:46，RefCountBase.h:76 · [review](../../reviews/m02-composition/M02-F020-M007-M008.md)。

<a id="cross-thread-submit-next"></a>

## B06 · 提交与拒绝（独占，静态已审）
- [x] **M02-F019-M004** `HRESULT CCrossThreadComposition::SubmitBatch(__in CMilCommandBatch *pBatch) override` · cpp:112–172，h:62–64；日志条件 cpp:119–121，运行时接受/拒绝 · [review](../../reviews/m02-composition/M02-F019-M004.md)。

<a id="cross-thread-enqueue-next"></a>

## B07 · 原子入队（静态已审）
- [x] **M02-F019-M005** `void CCrossThreadComposition::EnqueueBatch(__inout_ecount(1) CMilCommandBatch *pBatch) override` · cpp:186–196，h:67–69；日志条件 cpp:193–195 · [review](../../reviews/m02-composition/M02-F019-M005.md)。

<a id="cross-thread-schedule-next"></a>

## B08 · 请求额外合成（静态已审）
- [x] **M02-F019-M006** `void CCrossThreadComposition::ScheduleCompositionPass() override` · cpp:214–218，h:72 · [review](../../reviews/m02-composition/M02-F019-M006.md)。

<a id="cross-thread-pending-next"></a>

## B09 · 队列交接（独占，静态已审）
- [x] **M02-F019-M011** `void CCrossThreadComposition::GetPendingBatches()` · cpp:356–380，h:89；日志条件 cpp:371–373 · [review](../../reviews/m02-composition/M02-F019-M011.md)。

<a id="cross-thread-process-batches-next"></a>

## B10 · 批处理（独占，静态已审）
- [x] **M02-F019-M013** `HRESULT CCrossThreadComposition::ProcessBatches(bool fProcessBatchCommands = true)` · cpp:418–460，h:95–97；默认值仅声明，日志条件 cpp:438–440 · [review](../../reviews/m02-composition/M02-F019-M013.md)。

<a id="cross-thread-begin-next"></a>

## B11 · 合成开始（独占，静态已审）
- [x] **M02-F019-M007** `HRESULT CCrossThreadComposition::OnBeginComposition() override` · cpp:231–256，h:76；媒体控制/QPC 运行门 · [review](../../reviews/m02-composition/M02-F019-M007.md)。

<a id="cross-thread-end-next"></a>

## B12 · 合成结束（独占，静态已审）
- [x] **M02-F019-M008** `HRESULT CCrossThreadComposition::OnEndComposition() override` · cpp:269–293，h:79；非无限超时门 · [review](../../reviews/m02-composition/M02-F019-M008.md)。

<a id="cross-thread-zombie-next"></a>

## B13 · 僵死分区处理（独占，静态已审）
- [x] **M02-F019-M010** `HRESULT CCrossThreadComposition::OnZombieComposition() override` · cpp:323–340，h:85 · [review](../../reviews/m02-composition/M02-F019-M010.md)。

<a id="cross-thread-release-pending-next"></a>

## B14 · 待处理批排空（独占，静态已审）
- [x] **M02-F019-M012** `void CCrossThreadComposition::ReleasePendingBatches()` · cpp:393–405，h:92 · [review](../../reviews/m02-composition/M02-F019-M012.md)。

<a id="cross-thread-shutdown-next"></a>

## B15 · 停机钩子（静态已审）
- [x] **M02-F019-M009** `void CCrossThreadComposition::OnShutdownComposition() override` · cpp:306–310，h:82 · [review](../../reviews/m02-composition/M02-F019-M009.md)。

<a id="cross-thread-destructor-next"></a>

## B16 · 析构（独占，静态已审）
- [x] **M02-F019-M002** `virtual CCrossThreadComposition::~CCrossThreadComposition()` · cpp:56–60，h:43 · [review](../../reviews/m02-composition/M02-F019-M002.md)。

<a id="cross-thread-dbg-init-next"></a>

## B17 · 诊断初始化（静态已审）
- [x] **M02-F019-M014** `void CCrossThreadComposition::DbgInitialize()` · cpp:473–483，h:102；媒体控制/QPC 运行门 · [review](../../reviews/m02-composition/M02-F019-M014.md)。

<a id="cross-thread-performance-next"></a>

## B18 · 性能采集（独占，静态已审）
- [x] **M02-F019-M015** `void CCrossThreadComposition::DbgEndPerformanceDataCollection(LARGE_INTEGER compositionStartTime)` · cpp:497–534，h:100；媒体控制/QPC 与时间窗运行门 · [review](../../reviews/m02-composition/M02-F019-M015.md)。

**已交付：[Q11 局部静态对账](../../reviews/m02-composition/q11-static-reconciliation.md)**；不替代支持与映射验收。

<a id="pending-evidence"></a>

## 支持与映射（未验收）

- [ ] **F019:M015 性能采集。** [B18](../../reviews/m02-composition/M02-F019-M015.md) 已核窗口与字段写入；实际布局、时基、读者及控制寿命待证。

- [ ] **F019:M014 诊断初始化。** [B17](../../reviews/m02-composition/M02-F019-M014.md) 已核基准字段及运行门；QPC 失败、初始化/统计配对和绑定待证。

- [ ] **F019:M002 析构。** [B16](../../reviews/m02-composition/M02-F019-M002.md) 已核末引用与基类顺序；部分构造、排空与停机并发待证。

- [ ] **F019:M009 停机钩子。** [B15](../../reviews/m02-composition/M02-F019-M009.md) 已核关闭顺序及委托；生产者停止、回告和寿命仍待证。

- [ ] **F019:M012 待处理批排空。** [B14](../../reviews/m02-composition/M02-F019-M012.md) 已核两链顺序；失败尾、生产者停机及释放责任待证。

- [ ] **F019:M010 僵死分区处理。** [B13](../../reviews/m02-composition/M02-F019-M010.md) 已核摘链和控制命令；失败尾、ABI 与寿命仍待证。

- [ ] **F019:M008 合成结束。** [B12](../../reviews/m02-composition/M02-F019-M008.md) 已核重调度与诊断边；实际时序、计时配对及 ABI 待证。

- [ ] **F019:M007 合成开始。** [B11](../../reviews/m02-composition/M02-F019-M007.md) 已核计时门与正常批；失败尾、采集配对及实际虚槽待证。

- [ ] **F019:M013 批处理。** [B10](../../reviews/m02-composition/M02-F019-M013.md) 已核推进链头与负值退出；失败批/尾部寿命、ETW 与候选映射待证。

- [ ] **F019:M011 队列交接。** [B09](../../reviews/m02-composition/M02-F019-M011.md) 已核原子摘链与反转；旧活动链前置、并发与绑定待证。

- [ ] **F019:M006 请求额外合成。** [B08](../../reviews/m02-composition/M02-F019-M006.md) 已核置位与唤醒；实际消费、合并和停止待证。

- [ ] **F019:M005 原子入队。** [B07](../../reviews/m02-composition/M02-F019-M005.md) 已核链头发布；对齐、内存可见性、失败所有权与停止待证。

- [ ] **F019:M004 提交与拒绝。** [B06](../../reviews/m02-composition/M02-F019-M004.md) 已核拒绝分流；批与频道寿命、停止竞态及绑定待证。

- [ ] **F020:M007–M008 引用转发。** [B05](../../reviews/m02-composition/M02-F020-M007-M008.md) 已核原子计数与末释放；真实槽、回调及排空保活、候选映射待证。

- [ ] **F020:M005–M006 定位分配与释放。** [B04](../../reviews/m02-composition/M02-F020-M005-M006.md) 已核外供清零和 ProcessHeap 释放；存储来源、SLIST 对齐及构造失败选槽待证。

- [ ] **F020:M001–M004 常规分配与释放。** [B03](../../reviews/m02-composition/M02-F020-M001-M004.md) 已核独立宏实例；选槽、ABI、堆来源及候选映射待证。

- [ ] **F019:M003 工厂。** [B02](../../reviews/m02-composition/M02-F019-M003.md) 已核成功交付与失败不写；输出 ABI、部分初始化及分区寿命待证。

- [ ] **F019:M001 构造。** [B01](../../reviews/m02-composition/M02-F019-M001.md) 已核首引用与链初始化；布局、部分构造和线程寿命待证。

- [ ] **构建/PCH/计量。** `uce.vcxproj:65` 编译 F019；cpp:23 → `precomp.hpp:87` → `uce.h:52` → F020。h:23 的 `MtExtern` 连接 cpp:25 的 `MtDefine`。`uce.h:23` 文本定义 `ENABLE_PARTITION_MANAGER_LOG`，四处消费者归其所属方法；实际双架构预处理、PCH 和计量绑定待证。
- [ ] **宏/布局/诊断。** h:39 的 `DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CCrossThreadComposition))` 回连 `shared/util/UtilLib/MemUtils.h:229–235,244`；h:46 的 `DEFINE_REF_COUNT_BASE` 回连 `common/shared/RefCountBase.h:74–76`。h:104–134 的两张链表、监控和 QPC 字段是数据支撑，不重计；SLIST 对齐、计数槽、ETW 及媒体控制有效绑定待证。
- [ ] **候选与直接依赖。** 仅按签名核批移交、唤醒、拒绝、排空、时序及所有权。Q08/Q28/Q41 只作直接依赖，不扩审。正式门未勾，四格 NotRun，Stage3GlobalLocked。
