# M02-S2-Q06：命令批签名与静态审查

[组复选框](checklist-001.md#q06) · [原队列 Q06](../../plans/m02-composition/queue-001.md#L17) · [物理清单 F010/F011](../../inventory/m02-composition/files-001.md#L22) · [规则](../rules.md) · [唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner：**M02 / A / Q06**。原始根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`，候选根 `WpfGfxShape/Code/WpfGfxShape/`。原始范围仅 F010 `cmdbatch.cpp:1–124`、F011 `cmdbatch.h:1–117`；其他文件仅作定义模板、引用或候选入口锚点。Q03/Q42 不扩审，Q04 不重开；revision/hash Unknown，不绑定二进制。

## 去重原定义：16 个，16 Reviewed，0 未审（F010 5/5，F011 11/11）

原队列只有组键、fileId 和候选入口，无既有方法/方法批键。本次按物理定义顺序登记 F010:M001–M005、F011:M001–M011。两文件没有本地预处理分支；下列定义均属 `default`，宏计量参数分支见支持项，不增加定义数。独立方法签名均已交付静态审查，正式验收另列；全部方法四格 NotRun。未见本地独立自由函数、模板定义、匿名可执行体；不编号隐式特殊成员或外部继承实现。

### F010：5 个文件内定义；F011 对应声明只回连

<a id="m001"></a>

- [x] **M02-F010-M001** `CMilCommandBatch::CMilCommandBatch()` — F010:36–39；F011:33（private）；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F010-M001.md)。
<a id="m002"></a>

- [x] **M02-F010-M002** `CMilCommandBatch::~CMilCommandBatch()` — F010:49–51；F011:43；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F010-M002.md)。
<a id="m003"></a>

- [x] **M02-F010-M003** `HRESULT CMilCommandBatch::Create(UINT cbSize, __out CMilCommandBatch **ppBatch)` — F010:61–77；F011:38（static）；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F010-M003.md)。
<a id="m004"></a>

- [x] **M02-F010-M004** `HRESULT CMilCommandBatch::Create(__out CMilCommandBatch **ppBatch)` — F010:87–91；F011:39（static）；与 M003 为不同重载。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F010-M004.md)。
<a id="m005"></a>

- [x] **M02-F010-M005** `void CMilCommandBatch::SetChannelPtr(CMilServerChannel *pChannel)` — F010:109–121；F011:54；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F010-M005.md)。

### F011：6 个宏生成运算符 + 5 个类内定义

六运算符归 F011:41 `DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CMilCommandBatch))` 的类内实例；共享模板仍归 `shared/util/UtilLib/MemUtils.h`（相对于 WpfGfx 根），包含者不重复计数。

<a id="allocation-next"></a>

- [x] **M02-F011-M001** `void * __cdecl CMilCommandBatch::operator new(size_t cb)` — F011:41；MemUtils.h:230（`__allocator`、返回 `__bcount(cb)`）；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M001-M002.md)。
- [x] **M02-F011-M002** `void * __cdecl CMilCommandBatch::operator new[](size_t cb)` — F011:41；MemUtils.h:231（同注解）；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M001-M002.md)。
- [x] **M02-F011-M003** `void __cdecl CMilCommandBatch::operator delete(void *pv)` — F011:41；MemUtils.h:232；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M003-M004.md)。
- [x] **M02-F011-M004** `void __cdecl CMilCommandBatch::operator delete[](void *pv)` — F011:41；MemUtils.h:233；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M003-M004.md)。
<a id="placement-next"></a>

- [x] **M02-F011-M005** `void * __cdecl CMilCommandBatch::operator new(size_t cb, __bcount(cb) void *pv)` — F011:41；MemUtils.h:234（返回 `__bcount(cb)`）；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M005.md)。
<a id="placement-delete-next"></a>

- [x] **M02-F011-M006** `void __cdecl CMilCommandBatch::operator delete(void *pv, void *)` — F011:41；MemUtils.h:235（`inline`，`default`）；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M006.md)。
- [x] **M02-F011-M007** `void CMilCommandBatch::SetChannel(HMIL_CHANNEL hChannel)` — F011:57–60；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M007-M009.md)。
- [x] **M02-F011-M008** `CMilServerChannel *CMilCommandBatch::GetChannelPtr()` — F011:62；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M007-M009.md)。
- [x] **M02-F011-M009** `HMIL_CHANNEL CMilCommandBatch::GetChannel() const` — F011:64–67；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M007-M009.md)。
- [x] **M02-F011-M010** `UINT CMilCommandBatch::GetFreeIndex() const` — F011:87–90；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M010-M011.md)。
- [x] **M02-F011-M011** `void CMilCommandBatch::SetFreeIndex(UINT idx)` — F011:92–95；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；[本批报告](../../reviews/m02-composition/M02-F011-M010-M011.md)。

## 声明、条件和支持项（正式处置待证）

- [ ] **F011 声明支持** `virtual HRESULT IMilBatchDevice::SubmitBatch(__in CMilCommandBatch *ppBatch) = 0` — F011:110–114，继承 `IMILRefCount`，无本组方法体；F011:18 为已登记前置声明。[独立支持报告](../../reviews/m02-composition/M02-Q06-SubmitBatch-support.md)已交付并全文回读：调用边转发覆写 HRESULT；连接上下文接批后即使失败也负清理责任，跨线程拒收可保持 `S_OK` 并删除批。实际 ABI/覆写绑定、下游最终回收、通知可见性及候选绑定仍待证，正式支持项不勾；覆写实现归各自文件，不计 Q06。
- [ ] **构建与包含** F010:24 → `precomp.hpp:87` → `uce.h:30` → F011；`uce.vcxproj:61` 静态列入 F010。[独立支持短账](../../reviews/m02-composition/M02-Q06-build-include-support.md)已交付并全文回读：F011 类内定义和宏实例按定义归属单计。实际配置纳入、包含路径／预编译头、宏值及布局待证，正式支持项不勾。
- [ ] **计量与堆** [独立支持短账](../../reviews/m02-composition/M02-Q06-meter-heap-support.md)已交付并全文回读：F010:26 的 `MtDefine` 与 F011:12 的 `MtExtern` 配对，F011:41 消费 `ProcessHeap` 与 `Mt(CMilCommandBatch)`。`PERFMETER` 已定义时声明并定义计量符号且以注册调用初始化；未定义时声明/定义宏展开为空，`Mt` 表达式结果为零。注册初始化不单列方法，六个既有运算符不重计。实际宏定义状态、堆绑定/初始化、运行行为及候选绑定仍待证，正式支持项不勾。F010:62–90 的 `IFC`/`IFCOOM`/`RRETURN` 和 SAL 仍仅作调用与注解依赖登记，不属本批。
- [ ] **常量、类型和布局** [独立支持短账](../../reviews/m02-composition/M02-Q06-constants-types-layout-support.md)已交付并全文回读。F011:14 的 `INITIAL_BATCH_SIZE` 值为 `0x1000`，`clientchannel.cpp:628` 和 `connectioncontext.cpp:75` 均在批指针为空时传入 `Create`。已核 F011:16–18,21–29,77–79,101–107 的声明及 F010:38、F011:57–67,87–95 的字段访问。实际 x86/x64 ABI 与布局、外部字段写入/消费及候选绑定仍待证；正式支持项不勾，不增加方法计数。

## 候选入口及归属（仅定位，不计原分母）

- [C2](../../plans/m02-composition/mapping.md#L13) `Core/SameThreadChannel.cs`：:6 `SameThreadPartition`，:156 `SameThreadChannel`，:167–168 `_closed` / `_open`；:416 `int Send(ReadOnlySpan<byte> packet, bool separate)`、:425 `int CloseBatch()`、:437 `int Commit()` 是录制/封装/提交近邻。`Abi/UceChannelExports.cs:439,445–453` 仅作通道调用入口锚点，与 Q03 共用，不再登记为本组独立候选方法。
- [C3](../../plans/m02-composition/mapping.md#L14) `Core/PartitionScheduler.cs`：:8 `Work`，:90 `Work SubmitBatches(SameThreadChannel channel, bool destroy = false, bool barrier = false)`，:105 `void Submit(Work work)`；`Abi/PartitionManagerExports.cs:22` `int Acquire(out PartitionScheduler? scheduler)` 仅是调度入口定位，不作批分配等价体。
- **CandidateOnly（候选侧近邻，去重引用）**：`Core/PartitionScheduler.cs:8` `Work(SameThreadChannel channel, Queue<List<byte[]>>? batches, bool destroy = false, bool register = false)` 主构造；`Core/SameThreadChannel.cs:453` `Queue<List<byte[]>> DetachBatches()`、:461 `int CommitSubmitted(Queue<List<byte[]>> batches)`。按各自定义位置只列一次；与其他组共享时只转引，不增原分母，不等于已经证实从无原对应。

<a id="pending-evidence"></a>

## 验收待证（owner M02/A/Q06）

- [ ] 支持项最终处置、分配/封装/交接的逐方法候选绑定尚未完成。当前只覆盖两原文件及上述离散锚点：集合表示、Work 构造或提交入口不能证明原生批容量、初始化/输出、通道关联、引用和交接失败合同，也不能据未见独立入口判 Unmapped 或 NotImplemented。[M003](#m003) 已核工厂分配、初始化失败、输出发布及首段所有权；候选绑定、实际配置与失败对外可见性仍待证，见[报告](../../reviews/m02-composition/M02-F010-M003.md)。[M001](#m001) 已核分配清零、基类初始化和命令类别初值各自的责任；候选映射、实际配置及消费者可见性仍待证。[M004](#m004) 已核零容量转发、HRESULT、输出与控制批调用边；实际配置、候选绑定和 ABI 消费者可见的失败与补偿责任仍待证。[F011:M001–M002](#allocation-next) 已核进程堆、计量/诊断分支、原请求清零和候选异常边；实际目标配置、数组调用、失败时点与候选所有权仍待证，见[报告](../../reviews/m02-composition/M02-F011-M001-M002.md)。其余合同按有限批核查；无新增确认问题单。

- [ ] [F011:M005](#placement-next) 已核调用者供存储、按 `cb` 原地清零及同址返回；未定位实际 placement 调用，存储来源/失败责任、目标配置及候选绑定仍待证。见[报告](../../reviews/m02-composition/M02-F011-M005.md)；M006 另列。

- [ ] [F011:M006](#placement-delete-next) 已核配对与条件性构造失败释放，区别于工厂 `Initialize(cbSize)` 的 HRESULT 清理；实际调用、目标配置、存储是否可由进程堆释放、异常后唯一清理方与候选绑定待证，见[报告](../../reviews/m02-composition/M02-F011-M006.md)。

- [ ] [F011:M007–M009](#channel-access-next) 已核句柄写入、原样读回、可空借用指针及其路由/控制/拒收边；实际传输配置、候选绑定、失败/通知与通道寿命的可见合同待证，见[报告](../../reviews/m02-composition/M02-F011-M007-M009.md)。F010:M005 不在本批。

- [ ] [F011:M010–M011](#free-index-next) 已核关批写入与提交前回收；目标配置、候选绑定，以及失败与重试对槽复用和删除包消费的影响仍待证，见[报告](../../reviews/m02-composition/M02-F011-M010-M011.md)。

- [ ] [F010:M005](#m005) 已核先释放旧引用再增持新引用及提交、清除和拒收边；实际配置、调用期间保活、开通道失败批回收、通知/唤醒及候选绑定待证，见[报告](../../reviews/m02-composition/M02-F010-M005.md)。

- [ ] [F010:M002](#m002) 已核空派生析构、基类缓冲清理与删批前显式清通道引用；控制批失败后最终归属、实际配置及候选释放时点待证，见[报告](../../reviews/m02-composition/M02-F010-M002.md)。不含释放运算符。

- [ ] [F011:M003–M004](#deallocation-next) 已核标量/数组各自的分配配对及进程堆释放路径；未定位实际数组配对，目标配置、数组 ABI、失败后所有权及候选绑定仍待证，见[报告](../../reviews/m02-composition/M02-F011-M003-M004.md)。

<a id="channel-access-next"></a>

## 已交付：F011:M007–M009（通道封装）

仅 `cmdbatch.h:57–67` 的三条独立签名及必要调用边已静态 Reviewed，见[本批报告](../../reviews/m02-composition/M02-F011-M007-M009.md)。

<a id="free-index-next"></a>

## 已交付：F011:M010–M011（空闲索引）

仅 `cmdbatch.h:87–95` 的两条独立签名及必要调用边已静态 Reviewed，见[本批报告](../../reviews/m02-composition/M02-F011-M010-M011.md)。不含 F010:M005。

<a id="set-channel-ptr-next"></a>

## 已交付：F010:M005（通道指针交接）

仅 `cmdbatch.cpp:109–121` 的[独立签名](#m005)及必要调用边已静态 Reviewed，见[本批报告](../../reviews/m02-composition/M02-F010-M005.md)。

<a id="destructor-next"></a>

## 已交付：F010:M002（命令批析构）

仅 `cmdbatch.cpp:49–51` 的[独立签名](#m002)及必要生命周期边已静态 Reviewed，见[本批报告](../../reviews/m02-composition/M02-F010-M002.md)。不含释放运算符。

<a id="deallocation-next"></a>

## 已交付：F011:M003–M004（标量／数组释放运算符）

仅 `cmdbatch.h:41` / `MemUtils.h:232–233` 两条签名及必要配对调用边已静态 Reviewed，见[本批报告](../../reviews/m02-composition/M02-F011-M003-M004.md)；不含 F011:M006，不重审 F010:M002。

<a id="submit-batch-support-next"></a>

## 已交付：Q06 `IMilBatchDevice::SubmitBatch` 声明支持

[独立支持报告](../../reviews/m02-composition/M02-Q06-SubmitBatch-support.md)已落盘并全文回读。仅核纯虚声明、接口调用及已登记覆写处的 HRESULT／批交接，不审实现组；定义和 Reviewed 净增 0，正式支持处置仍待证。

<a id="build-include-support-next"></a>

## 已交付：Q06 构建与包含支持

[独立支持短账](../../reviews/m02-composition/M02-Q06-build-include-support.md)已落盘并全文回读。仅核已登记包含链和 `uce.vcxproj:61`；F011 仍按定义归属单计 11 个，实际配置待证，方法计数不变。

<a id="meter-heap-support-next"></a>

## 已交付：Q06 计量与堆支持

[独立支持短账](../../reviews/m02-composition/M02-Q06-meter-heap-support.md)已落盘并全文回读。仅核既定锚点；计量分支、声明／定义配对及堆参数已有静态证据，实际配置、堆绑定与运行行为仍待证。静态 Reviewed 维持 16/16、未审 0，正式门不勾。

<a id="constants-types-layout-support-next"></a>

## 已交付：Q06 常量、类型与布局支持

[独立支持短账](../../reviews/m02-composition/M02-Q06-constants-types-layout-support.md)已落盘并全文回读。仅核已登记声明、字段访问及两个外部引用；静态声明不证明实际 x86/x64 ABI 或布局，不作正式处置，不增方法计数。

<a id="support-evidence-reconciliation-next"></a>

## 已交付：Q06 支持与待证文档对账

[对账报告](../../reviews/m02-composition/M02-Q06-support-evidence-reconciliation.md)串联 F010/F011 的物理清单、原队列、组/方法清单及四份支持报告；逐项分列可另派静态核查与目标配置、实际 ABI/行为取证。不新增方法或确认问题，不关闭支持与映射待证。缺口仅约束 Q06 相应验收；唯一续接以动态索引为准。

Q06、A 子域、M02 与全局正式门均未勾；M02 全量方法分母仍 Unknown / MethodInventoryIncomplete。x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。
