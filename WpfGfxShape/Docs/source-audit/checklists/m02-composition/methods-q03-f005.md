# M02-S2-Q03：客户端通道签名（F005）、支持与候选

[F004 签名及有限批](methods-q03.md) · [组复选框](checklist-001.md#q03) · [原物理清单](../../inventory/m02-composition/files-001.md#L16) · [C1/C2](../../plans/m02-composition/mapping.md#实际候选入口)

## F005 独立定义（18 个，18 项静态 Reviewed）

前 8 项由 F005:64–65 的两个宏调用点生成；定义键归 F005，宏模板物理归属不变、不重复计数。其余 10 项为 8 个类内定义和 2 个自由函数。F004 的 25 个配对声明按[主清单](methods-q03.md)回连，不另计。未勾项 `source=SourceLocated / mapping=NeedsEvidence / review=NotReviewed / finding=NoneRecorded`，四格 NotRun。方法体无本地预处理变体；宏参数的配置差异见下。

<a id="allocation-next"></a>

- [x] **M02-F005-M001** `void * __cdecl CMilChannel::operator new(size_t cb)` — F005:64；MemUtils.h:230（`__allocator`、`__bcount(cb)`）。[静态审查](../../reviews/m02-composition/M02-F005-M001-M002.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
- [x] **M02-F005-M002** `void * __cdecl CMilChannel::operator new[](size_t cb)` — F005:64；MemUtils.h:231（同注解）。[静态审查](../../reviews/m02-composition/M02-F005-M001-M002.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。

<a id="delete-next"></a>

- [x] **M02-F005-M003** `void __cdecl CMilChannel::operator delete(void *pv)` — F005:64；MemUtils.h:232。[静态审查](../../reviews/m02-composition/M02-F005-M003-M004.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
- [x] **M02-F005-M004** `void __cdecl CMilChannel::operator delete[](void *pv)` — F005:64；MemUtils.h:233。[静态审查](../../reviews/m02-composition/M02-F005-M003-M004.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="placement-next"></a>

- [x] **M02-F005-M005** `void * __cdecl CMilChannel::operator new(size_t cb, __bcount(cb) void *pv)` — F005:64；MemUtils.h:234（返回注解 `__bcount(cb)`）。[静态审查](../../reviews/m02-composition/M02-F005-M005.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。

<a id="placement-delete-next"></a>

- [x] **M02-F005-M006** `void __cdecl CMilChannel::operator delete(void *pv, void *)` — F005:64；MemUtils.h:235。[静态审查](../../reviews/m02-composition/M02-F005-M006.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。

<a id="addref-next"></a>

- [x] **M02-F005-M007** `STDMETHOD_(ULONG, CMilChannel::AddRef)(void) override` — F005:65；RefCountBase.h:75（宏内未限定名 `AddRef`）。[静态审查](../../reviews/m02-composition/M02-F005-M007.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。

<a id="release-next"></a>

- [x] **M02-F005-M008** `STDMETHOD_(ULONG, CMilChannel::Release)(void) override` — F005:65；RefCountBase.h:76（宏内未限定名 `Release`）。[静态审查](../../reviews/m02-composition/M02-F005-M008.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。

<a id="channel-accessors-next"></a>

本批仅 M009、M010、M015、M016 已交付；不含夹在签名顺序中的 M011–M014。四签名均为 `source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`，四格 NotRun。
- [x] **M02-F005-M009** `HMIL_CHANNEL CMilChannel::GetChannel() const` — F005:120–123。[独立证据](../../reviews/m02-composition/M02-F005-M009-M010-M015-M016.md#m009)。
- [x] **M02-F005-M010** `MilMarshalType::Enum CMilChannel::GetMarshalType() const` — F005:125–128。[独立证据](../../reviews/m02-composition/M02-F005-M009-M010-M015-M016.md#m010)。
<a id="free-index-next"></a>

- [x] **M02-F005-M011** `UINT CMilChannel::GetFreeIndex() const` — F005:136–139。[静态审查](../../reviews/m02-composition/M02-F005-M011-M012.md#m011)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。
- [x] **M02-F005-M012** `void CMilChannel::SetFreeIndex(UINT idx)` — F005:141–144。[静态审查](../../reviews/m02-composition/M02-F005-M011-M012.md#m012)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。
<a id="zombie-disconnect-next"></a>

- [x] **M02-F005-M013** `void CMilChannel::Zombie(HRESULT hrZombie)` — F005:171。[静态审查](../../reviews/m02-composition/M02-F005-M013-M014.md#m013)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。
- [x] **M02-F005-M014** `void CMilChannel::Disconnect()` — F005:173。[静态审查](../../reviews/m02-composition/M02-F005-M013-M014.md#m014)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。
- [x] **M02-F005-M015** `void CMilChannel::SetReceiveBroadcastMessages(bool fReceiveBroadcast)` — F005:175–178。[独立证据](../../reviews/m02-composition/M02-F005-M009-M010-M015-M016.md#m015)。
- [x] **M02-F005-M016** `bool CMilChannel::ReceivesBroadcastMessages() const` — F005:180–183。[独立证据](../../reviews/m02-composition/M02-F005-M009-M010-M015-M016.md#m016)。

<a id="channel-handle-conversion-next"></a>

本批仅 M017、M018 已交付。两签名均为 `source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`，四格 NotRun。
- [x] **M02-F005-M017** `inline CMilChannel *HandleToPointer(MIL_CHANNEL hChannel)` — F005:244–247。[独立证据](../../reviews/m02-composition/M02-F005-M017-M018.md#m017)。
- [x] **M02-F005-M018** `inline MIL_CHANNEL PointerToHandle(__in_ecount_opt(1) CMilChannel *pChannel)` — F005:249–252。[独立证据](../../reviews/m02-composition/M02-F005-M017-M018.md#m018)。

<a id="pending-evidence"></a>

## 支持项、producer/consumer 与配置（已登记，正式处置待证）

| 键 | 静态证据与边界 |
|---|---|
| S01 构建/包含 | F004:28 消费 `precomp.hpp`；`precomp.hpp:87` 消费 `uce.h`，`uce.h:29–38` 引入表/连接/批依赖及 F005（37）。`uce.vcxproj:3–27,29–59` 声明 Debug/Release × Win32/x64/arm64 原生静态库，`precomp.cpp` 创建 PCH、其余默认使用，F004 是无条件 `ClCompile` 项；F005 不作独立编译单元计数。只登记配置，arm64 不作为本轮验证架构。编译器实际宏值/ABI 未实测。 |
| S02 计量与初始化 | F005:43 的 `MtExtern(CMilChannel)` 配对 F004:39 `MtDefine`，F004:40 定义消息计量供 F004:864–868 消费；类分配在 F005:64 消费通道计量。`shared/inc/AvalonDebugP.h:192,214–218,229–235`：`PERFMETER` 下生成全局声明/带 `DbgExMtRegister` 动态初始化的变量，不为初始化表达式伪造方法；关闭时定义/声明消失、`Mt` 降为零。`Graphics.props:33–38` 的 Debug 项追加 `PERFMETER=1`；未对 Release 的继承宏或实际二进制作结论。 |
| S03 预发布诊断 | F004:30–37 仅 `#if PRERELEASE` 定义 `ENABLE_BACKCHANNEL_FUZZING 0`；F004/F005 全文未见消费者或条件方法体。仅为本地配置证据，不推断全树无消费者或发布属性。 |
| S04 共享宏及布局 | `shared/util/UtilLib/MemUtils.h:229–235,240–244` 提供 `DECLARE_METERHEAP_CLEAR` 与 `ProcessHeap`；`common/shared/RefCountBase.h:44–62,74–76` 提供基类及转发宏（分析器条件影响 `override` 拼写，不增方法）。F005:45–51、201–242 前置声明/友元、基类、队列节点 `LOCAL_MESSAGE_QUEUE : LIST_ENTRY` 与字段/位域属类型和布局支持，供 F004 对象、批及消息方法消费；嵌套类型无显式方法，`DynArray<…>`/`CGuard<…>` 是模板使用而非本组模板定义。未见独立匿名可执行体或需另计的隐式特殊成员；外部堆、模板、基类实现不收归 Q03。 |

## 候选近邻（只定位，不评判）

候选路径前缀 `WpfGfxShape/Code/WpfGfxShape/`。以下边界只覆盖已读片段或明确搜索命中；候选不进入原方法分母。

| 范围 | 定位证据、影响与后续 |
|---|---|
| C1 生命周期及 ABI | `Abi/UceChannelExports.cs:13–38,149–255`：连接/通道记录与身份表，`CreateChannel` → `new SameThreadChannel` → 直接 `Register` 或提交注册工作；`DestroyChannel` → 直接销毁或提交销毁工作。原 `connection.cpp:179` 搜索命中 `CMilChannel::Create`，仅调用边；候选 core 构造/注册锚点 `Core/SameThreadChannel.cs:248,334–357`。[M020 独占审查](../../reviews/m02-composition/M02-F004-M020.md)已核输出发布、引用与同步/异步失败回滚，候选为功能近邻，不作一一映射。 |
| C1/C2 资源与命令 | `Abi/UceChannelExports.cs` 搜索命中 :257,272,290,308,321,333,344,357；`Core/SameThreadChannel.cs:164–241,359–398` 见句柄表、命令打开/追加/结束与 `DuplicateTo` / `CreateOrAddRef`。原 F004 方法体已经定位，但句柄/录制器的内部访问器、引用覆盖与堆宏未证有独立对应；后续按调用、回滚与状态合同逐项补证，不由无同名推断缺实现。 |
| C1/C2 提交、等待与通知 | `Abi/UceChannelExports.cs` 搜索命中 :122,433,444,464；`Abi/UceChannelExports.Notifications.cs:18–74` 见 marshal、广播设置、窗口通知及等待的提交/等待分流；`Core/SameThreadChannel.cs:245–315` 见队列、自动重置事件、投递和等待。`Core/PartitionScheduler.cs:139,164` 仅 `Compose` 搜索近邻。原批所有权、锁/唤醒、失败传播及同步与异步路径待逐批核读。 |
| CandidateOnly（近邻登记） | `UceChannelExports.cs:29–38` 的托管身份分配/线程筛选帮助方法当前无独立原签名对应，单列为候选侧近邻，不计原分母，也不作为差异结论；后续以原句柄转换及生命周期调用边核实对应关系。 |

Q03 支持配置及映射的唯一 owner 为 M02/A/Q03，正式处置仍待证。[M020](../../reviews/m02-composition/M02-F004-M020.md) 的待证项：ABI 消费者能否观察失败输出差异、原配置与直接/worker 注册的 HRESULT 对齐、部分分配/诊断或清理失败及断连交错下两层身份与资源回收。影响为失败合同尚不可验收；下次补证须按报告的失败点核输出、完成结果和各层最后持有者。[M001](../../reviews/m02-composition/M02-F004-M001.md) 的待证项：实际配置中的槽/分区 ID 绑定、连接及对象的最后持有者、消息事件构造时序差异是否可观察；经另行分派按调用方、身份发布顺序及构造失败边补证，不以托管引用或队列直接判等。[M002](../../reviews/m02-composition/M02-F004-M002.md) 的待证项：原锁/事件与候选事件失败的 HRESULT、部分构造中的事件最后持有者、直接/worker 注册与输出可见性；失败合同尚不可验收，另派后按失败点补证输出、两层身份及事件释放。[M003](../../reviews/m02-composition/M02-F004-M003.md) 的待证项：等待与销毁交错下的最后引用、消息事件句柄寿命，以及 flush/提交失败后的未提交闭合批归属；生命周期验收保持待证，另派后按调用者同步约束、直接/worker 销毁完成及失败路径核对最后释放者。[M021](../../reviews/m02-composition/M02-F004-M021.md) 的待证项：原 close 批、拆表和调用方引用消耗与候选直接/worker 完成时点、失败结果不等同；失败后句柄可用性、端点可见性和未处理批/事件/原生引用的最后释放者尚未验收。另派后按报告逐边对齐提交失败、拒收、重入及清理中断。[F005:M001–M002](../../reviews/m02-composition/M02-F005-M001-M002.md) 的待证项：实际配置的零状态依赖/计量 OOM、候选异常及清理的可观察结果、数组分配与释放的调用可达性；另派后核配置及调用索引并逐失败点核输出、身份和资源回收。

[F005:M005](../../reviews/m02-composition/M02-F005-M005.md) 的待证项：实际 placement 调用、调用者存储来源和构造失败时的释放责任；清零时序与失败回收合同尚不能映射验收。另派后按实际配置索引核调用、所选配对及最后释放者，再与候选可观察结果对照。

[F005:M003–M004](../../reviews/m02-composition/M02-F005-M003-M004.md) 的待证项：实际配置的标量最终释放者和诊断路径、数组分配/释放及部分构造失败的可达性、候选资源清理时点的可观察差异；释放合同未验收。另派后按实际配置调用索引、删除重载选择及最后持有者补证。

[F005:M006](../../reviews/m02-composition/M02-F005-M006.md) 的待证项：实际 placement 调用及存储堆来源、构造失败时的匹配释放函数和最后释放者、候选可观察回收结果。另派后按实际配置及调用索引补证；未验收，不判不可达、等价或缺实现。

[F005:M007](../../reviews/m02-composition/M02-F005-M007.md) 的待证项：直接/worker、拆表或断连交错下的身份和对象可用期，以及实际 ABI 绑定与计数返回的消费者。另派后核真实消费者、发布/失效时点及最后持有者；不以 GC 持有或锁判等，不判缺实现。

[F005:M008](../../reviews/m02-composition/M02-F005-M008.md) 的待证项：实际配置/ABI 绑定、计数返回消费者、拆表/断连与等待或重入交错时的最后持有者，以及清理失败后的身份和资源状态。另派后按真实调用索引，对照直接/worker 的失效、完成和事件、批、资源最终释放；验收不关闭，不判等价或缺实现。

[F005:M009–M010、M015–M016](../../reviews/m02-composition/M02-F005-M009-M010-M015-M016.md) 的待证项：M009 槽与外部身份的发布/失效及诊断消费者；M010 实际枚举 ABI、非创建线程和失效身份的失败输出；M015 原 `bool` 与候选 `byte`、写入寿命和同步；M016 实际广播投递消费者与筛选可见性。另派后依报告逐边补证；通道身份、传输属性与广播行为均未验收。

[F005:M017–M018](../../reviews/m02-composition/M02-F005-M017-M018.md) 的待证项：M017 的实际 ABI、消费者同步约束及销毁交错下的最后持有者和失效时点；M018 的实际导出绑定、失败输出与直接/worker 发布及回滚时两层身份的可见性。另派后以真实消费者、架构绑定及失败/销毁完成边补证；外部调用合同未验收。

[F004:M004](../../reviews/m02-composition/M02-F004-M004.md) 的待证项：实际 ABI 和消费者对通道线程约束、资源号复用/延迟回收、类型及计数边界的可观察差异，录制失败后的表和录制器状态，以及直接/worker 消费失败的传播。影响资源身份及失败合同验收；另派后绑定实际配置与消费者，逐边核对原位输出、剩余状态和消费结果。

[F004:M005](../../reviews/m02-composition/M02-F004-M005.md) 的待证项：实际 ABI 及 `HostVisual` 跨 Dispatcher 路径下两端创建线程、同分区身份、源/目标消费顺序，以及录包失败或消费异常后的目标槽、共享资源最后持有者及直接/worker 的错误可见性。另派后按实际配置与调用者逐边核验；资源身份、线程及失败回滚合同未验收。

[F004:M006](../../reviews/m02-composition/M02-F004-M006.md) 的待证项：实际 ABI/调用者可见的线程筛选和失败输出、录包失败后的剩余状态、提交失败与槽回收、直接/worker 消费错误、GlyphRun 处理及共享资源最后持有者。释放合同未验收。

[F004:M007](../../reviews/m02-composition/M02-F004-M007.md) 的待证项：实际 x86/x64 导出和调用者的可空输出、创建线程校验、失败输出保留，以及最后释放至槽回收窗口的 HRESULT/计数差异与托管消费者可达性。引用计数查询合同未验收；另派后按实际绑定逐支核验。

[F004:M008](../../reviews/m02-composition/M02-F004-M008.md) 的待证项：实际 ABI 标志编组及线程筛选、长度与开放命令的错误优先级、独立批排队与消费顺序、失败后的原批与临时批状态及最后持有者。录制与批所有权合同未验收，待另派后按实际配置和消费者逐边补证。

[F004:M009](../../reviews/m02-composition/M02-F004-M009.md) 的待证项：实际 ABI 与托管包装绑定、线程和长度校验优先级、预留与实际追加量、容量失败后的剩余批状态、原版首段写入失败路径的可达性及后续状态。录制合同未验收，另派后按实际配置和消费者逐边补证。

[F004:M010](../../reviews/m02-composition/M02-F004-M010.md) 的待证项：实际 x86/x64 ABI 和托管包装绑定；创建线程筛选、超 `int.MaxValue` 时的错误优先级、零长与实际容量边界；常规拒绝后继续追加/结束，以及原版后置计数失败的可达性和记录状态。追加合同未验收，另派后按配置和消费者补证。

[F004:M011](../../reviews/m02-composition/M02-F004-M011.md) 的待证项：实际 x86/x64 ABI 和托管包装绑定、创建线程拒绝及 HRESULT 传播、项长/对齐和消费边界、原版 writer 失败可达性及后续批状态、候选 OOM 后是否可继续或重试。结束记录合同未验收，另派后补证。

[F004:M014](../../reviews/m02-composition/M02-F004-M014.md) 的待证项：实际 x86/x64 调用配置、长度前缀与对齐边界、块头/累计计数和数组限长的 HRESULT、首次建批与扩块失败后的容量状态及重试、消费者可观察的记录边界。容量预留合同未验收，另派后补证。

[F004:M015](../../reviews/m02-composition/M02-F004-M015.md) 的待证项：实际 x86/x64 调用绑定、首次及闭批后惰性建批、批对象与 writer 块失败和后续容量失败的区别、候选数组或列表分配失败、独立批失败后的保留状态、重试 HRESULT 与消费者所见批次。录制器创建与所有权合同未验收，另派后补证。

[F004:M016–M018](../../reviews/m02-composition/M02-F004-M016-M018.md) 的待证项：实际配置及 x86/x64 调用绑定、预留失败后的状态、零长与实际容量边界、计数/对齐失败的可达性、调用方所见 HRESULT、重试及消费者项边界、候选 OOM 后的开放状态。录制项合同未验收，另派后依短账补证。

[F004:M012](../../reviews/m02-composition/M02-F004-M012.md) 的待证项：实际 x86/x64 导出及托管包装绑定、根通道线程例外、空批和开放命令优先级、原版空闲索引转移及入队失败重试、候选分配失败重试及消费者结果。关批合同未验收，另派后补证。

[F004:M013](../../reviews/m02-composition/M02-F004-M013.md) 的待证项：实际 x86/x64 ABI 与托管绑定、线程及同步/异步分支、空批和已有失败的 HRESULT、原版失败后的数组槽和句柄回收、候选排队与 worker 错误传播及消费者次序。提交与所有权合同未验收，另派后补证。

[F004:M022](../../reviews/m02-composition/M02-F004-M022.md) 的待证项：实际四格 ABI/托管绑定、空批和开放命令、线程与重入限制、present/失败唤醒与 HRESULT 优先级、等待期间通道与事件寿命、队列提交失败后的归属和重试。同步 flush 合同未验收，另派后补证。

[F005:M011–M012](../../reviews/m02-composition/M02-F005-M011-M012.md) 的待证项：实际绑定下主表槽复用与候选单调编号的消费者可观察性、候选编号耗尽、录制/入队/提交失败后的链头及重试、同线程与 worker 删除消费时点。回收合同未验收，另派后补证。

[F004:M019](../../reviews/m02-composition/M02-F004-M019.md) 的待证项：实际导出与托管绑定、创建线程筛选、窗口替换/撤销和销毁与积压或已投递通知的交错、投递/入队顺序及失败的消费者可见性。通知窗口合同未验收，另派后补证。

[F004:M023](../../reviews/m02-composition/M02-F004-M023.md) 的待证项：实际四格绑定及消息布局、队列快照与数组引用的归属、销毁交错、投递和事件置位失败的可见性、分配失败传播、常规通知与 zombie/flush 旁路。通知投递合同未验收，另派后补证。

[F004:M024](../../reviews/m02-composition/M02-F004-M024.md) 的待证项：实际四格绑定、原生/托管/候选消息尺寸和输出尾部、零长/空指针与短缓冲区、候选创建线程筛选、销毁交错及 FIFO 消费结果。取队合同未验收，另派后补证。

[F004:M025](../../reviews/m02-composition/M02-F004-M025.md) 的待证项：四格实际绑定与 ABI；提交与等待顺序、队列快路径和外部句柄排序、wait-any / wait-all、超时/废弃/失败的 HRESULT 和输出；分区失败及断开/销毁交错、事件寿命与托管互锁循环可见性。等待合同未验收，另派后补证。

[F005:M013–M014](../../reviews/m02-composition/M02-F005-M013-M014.md) 的待证项：M013 核实际绑定下两通道共享分区、重复失败/成功回复、普通等待与 flush 的唤醒和返回码先后；M014 核通道内联位域可达性，并区分连接导出在仍有通道、身份失效和末通道销毁/注册回滚时的持有者。两合同未验收，另派后按报告补证。

Q03 方法账结清：静态 Reviewed 43/43、未审 0；F004 25/25、F005 18/18。定义、Confirmed、NotImplemented 净增 0，其他组未扩审。支持最终处置及候选映射验收仍待证，正式组门不勾。唯一后继见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。
