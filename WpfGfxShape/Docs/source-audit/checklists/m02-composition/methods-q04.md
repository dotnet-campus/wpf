# M02-S2-Q04：客户端通道表签名清单

[组复选框](checklist-001.md#q04) · [原队列 Q04](../../plans/m02-composition/queue-001.md#L15) · [物理清单 F006/F007](../../inventory/m02-composition/files-001.md#L18) · [规则](../rules.md) · [唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner：**M02 / A / Q04**。仅展开 F006/F007；Q21/Q22 及连接调用者只作依赖锚点，不扩组。原路径前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`；候选前缀 `WpfGfxShape/Code/WpfGfxShape/`。revision/hash 未知，不绑定已发布二进制。

## 原始签名（8 个独立方法，8 Reviewed）

F006 `clientchanneltables.cpp` 已读 1–153，F007 `clientchanneltables.h` 已读 1–70。原队列无既有方法/方法批 ID；首次按 F006 物理定义顺序登记 M001–M008，F007 对应声明只回连，不另计。未勾项 `source=SourceLocated / mapping=NeedsEvidence / review=NotReviewed / finding=NoneRecorded`；定义 `default`（方法体无本地预处理分支，非架构实测）。本组没有独立自由函数、显式运算符、模板定义、匿名体或头内可执行方法；编译器隐式特殊成员不是本组显式定义，不另编号。

<a id="m001"></a>

- [x] **M02-F006-M001** `CMilClientChannelTable::CMilClientChannelTable()` — F006:21–25；F007:36；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M001.md)。

<a id="m002"></a>

- [x] **M02-F006-M002** `CMilClientChannelTable::~CMilClientChannelTable()` — F006:27–29；F007:37；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M002.md)。

<a id="m003"></a>

- [x] **M02-F006-M003** `HRESULT CMilClientChannelTable::Initialize()` — F006:31–39；F007:39；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M003.md)。
<a id="m004"></a>

- [x] **M02-F006-M004** `HRESULT CMilClientChannelTable::GetMasterTableEntry(__in HMIL_CHANNEL hChannel, __out_ecount(1) CLIENT_CHANNEL_HANDLE_ENTRY **ppMasterEntry)` — F006:42–58；F007:55–58；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M004.md)。

<a id="m005"></a>

- [x] **M02-F006-M005** `HRESULT CMilClientChannelTable::GetMasterTableEntryThreadSafe(__in HMIL_CHANNEL hChannel, __out_ecount(1) CLIENT_CHANNEL_HANDLE_ENTRY *pMasterEntry)` — F006:60–78；F007:60–63；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M005.md)。

<a id="m006"></a>

- [x] **M02-F006-M006** `HRESULT CMilClientChannelTable::GetNewChannelEntry(__out_ecount(1) HMIL_CHANNEL *phChannel, __out_ecount(1) CLIENT_CHANNEL_HANDLE_ENTRY **ppEntry)` — F006:81–107；F007:46–49；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M006.md)。

<a id="m007"></a>

- [x] **M02-F006-M007** `HRESULT CMilClientChannelTable::AssignChannelEntry(__in HMIL_CHANNEL hChannel, __out_ecount(1) CLIENT_CHANNEL_HANDLE_ENTRY **ppEntry)` — F006:109–130；F007:41–44；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M007.md)。

<a id="m008"></a>

- [x] **M02-F006-M008** `VOID CMilClientChannelTable::DestroyHandle(__in HMIL_CHANNEL hChannel)` — F006:133–150；F007:51–54（声明参数名 `object`，定义名 `hChannel`，同一签名）；`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun；[静态审查](../../reviews/m02-composition/M02-F006-M008.md)。

拟定顺序：生命周期 M001 → M002 → M003；插入/查询 M006 → M007 → M004 → M005；释放 M008。每项一批；M001–M008 均已交付，本组无未审方法；唯一续接见动态索引。

## 支持项、分支与归属

| 物理归属 / 读取范围 | 已登记的支持合同与处置 |
|---|---|
| F006 · M02 · 1–153 | 8 个显式可执行定义均在本文件。15 行 `precomp.hpp`；`precomp.hpp:87` → `uce.h:29–35` → F007。`uce.vcxproj:9–27,29–57` 的静态库/PCH 配置与无条件 `ClCompile` 文件项是构建引用，不另计 Q04 文件；Win32/x64 为现行对照架构，ARM64 只登记项目配置、不作验证。 |
| F007 · M02 · 15–22 | `MtExtern(CMilConnection)`：`shared/inc/AvalonDebugP.h:192,216,229–235` 在 `PERFMETER` 下产生外部声明，其他分支为空；生产符号锚点 `connection.cpp:18`，不把外部定义计进 Q04。三条 `DEVICE_ENTRY*` 宏是整数常量（1/2/3），F006:91、121 实际消费 `DEVICE_ENTRY`；其他两项没有 F006 消费点，不从同名 server 宏推断等价。两条前置声明不产生方法。 |
| F007 · M02 · 24–31,33–68 | `CLIENT_CHANNEL_HANDLE_ENTRY` 布局 `DWORD type`、`CMilChannel *pMilChannel`、`IMilBatchDevice *pCompDevice`、`CMilSlaveHandleTable *pht`、`HANDLE hSyncFlushEvent`；F006 构造按 `sizeof` 传给 `HANDLE_TABLE`，相关方法按类型访问或复制该布局。表类成员 `UINT m_nOfChannels`、`CCriticalSection m_csChannelTable` 为状态/锁，不是方法；八条声明都已回连。全头无本地显式方法定义，计 0；架构实际布局和锁/所有权留各方法批核对。 |
| F006 · M02 · 31–150（宏调用点） | `IFC`/`IFCW32`/`RRETURN`、SAL、`ENTRY_RECORD`、`CGuard<CCriticalSection>`、基类方法均保留为调用依赖。`handletable.h:45–53` 的 `ENTRY_RECORD` 是可执行地址计算，实例归 F006:54 的 M004 方法体，不造独立方法或重复计外部宏定义。诊断/错误宏实际构建展开留相关方法批；不把此处无本地 `#if` 当作配置等价。 |

## 候选边界（定位，不是逐方法审查）

实际读 `Core/GeneratedProtocol.cs:627–877`、`Core/SameThreadChannel.cs:1–27,332–357,651–685`、`Abi/UceChannelExports.cs:149–202`（创建入口有限段），及候选 `WpfGfxShape.csproj:1–44`（SDK、托管验收/AOT 条件；不证实实际运行配置）。候选路径为入口与调用边，不增加原文件/方法分母。

- [候选 C4](../../plans/m02-composition/mapping.md#L15) `GeneratedProtocolHandleTable`（627–772）是 **按资源句柄** 查找 `GeneratedProtocolResource` 的表。`GeneratedProtocolChannelRegistry`（774–795）是 **按通道 ID** 查找资源表的注册表。`GeneratedProtocolProductionContext`（797–877）从注册表定位当前/目标通道后处理资源命令。两层都不能直接代替原 `CLIENT_CHANNEL_HANDLE_ENTRY`（包括同步事件字段）；C4 `Create(uint, MilResourceType)` 是创建资源，不是创建客户端通道、分配其槽位或初始化整张表。
- 生产连接点：`UceChannelExports` 的 `Channels`（26 搜索定位；创建段 156–181）是外部通道身份入口；`SameThreadPartition.Channels`（17）是分区注册表；`SameThreadChannel` 构造/注册（334–357）连接资源表和分区 ID，清理入口 `ReleaseResources`（651–685）分别涉及事件、注销与资源释放。只用作候选锚点，不将 ABI 身份、分区 ID、资源句柄互认，也不将候选消息事件等同原同步 flush 事件。
- **CandidateOnly 候选侧登记（不计原分母，尚未确认一一对应）**：C4 资源表构造 `GeneratedProtocolHandleTable(IVideoCompositionOwner? videoComposition = null, GeneratedTargetRegistry? targets = null)`（634）、属性 `Action? BadShaderNotification { get; set; }`（632）、`int Create(uint handle, MilResourceType resourceType)`（640）、`void ReleaseAll()`（669）、`int Delete(uint handle, MilResourceType resourceType)`（681）、`int DuplicateTo(uint original, GeneratedProtocolHandleTable target, uint duplicate)`（695）、`bool TryGetResource(uint handle, out GeneratedProtocolResource? resource)`（710）、`bool TryGetResource(uint handle, MilResourceType resourceType, out GeneratedProtocolResource? resource)`（715）、`int ProcessStateCommand(MilCommand command, uint handle, ReadOnlySpan<byte> packet)`（726）、`int ProcessUpdate(MilCommand command, uint handle, ReadOnlySpan<byte> value)`（759）。注册表 `bool TryAdd(uint channel, GeneratedProtocolHandleTable table)`（778）、`int Count` getter（784）、`void Remove(uint channel)`（786）、`bool TryGet(uint channel, out GeneratedProtocolHandleTable? table)`（791）；无显式构造/析构。其余上述候选类型仅是调用依赖，不在本组登记为候选方法分母。

<a id="pending-evidence"></a>

## 待证登记（唯一 owner M02/Q04；不是问题确认）

| 原方法 | 本轮定位边界 / 不能据此下的结论 | 缺证影响和后续有限动作 |
|---|---|---|
| [M001](../../reviews/m02-composition/M02-F006-M001.md) | 原为连接按值持有的空槽表；候选静态 ABI 身份表、分区注册表及通道资源表的键、归属与创建时点各异，未证同职责映射。 | 验收待证：追两种传输的身份发布、注册/锁边及通知消费者，核空态、计数、所有权和失败传播。 |
| [M002](../../reviews/m02-composition/M02-F006-M002.md) | 原先销毁锁成员再释放基类槽存储，显式销槽与条目事件另有调用边；候选断开、通道清理、资源表释放不是同一职责。 | 验收待证：追原连接最后一次释放和候选最后通道注销，核异步入队失败、回调重入、完成等待及最后条目/事件/目标持有者。 |
| [M003](../../reviews/m02-composition/M02-F006-M003.md) | 原逐连接表锁失败在发布前沿 HRESULT 返回，不写调用方句柄；候选类型级 ABI 锁、共享调度器及分区注册职责不同，候选连接导出先清零输出。 | 验收待证：从两种传输的身份消费者追同步边界，从导出调用方核失败后是否读取输出；不阻塞下一方法。 |
| [M004](../../reviews/m02-composition/M02-F006-M004.md) | 原无效句柄返回 `E_HANDLE` 且不写输出，成功返回表槽借用地址；候选 ABI/分区查询返回不同对象，有不同错误传播和锁边。 | 验收待证：对齐同职责消费者及配置可达性、失败输出/HRESULT、注销或扩容时的借用寿命及同步边界；不阻塞下一方法。 |
| [M005](../../reviews/m02-composition/M02-F006-M005.md) | 原表锁内浅拷贝，`E_HANDLE` 不写输出；不保活引用或事件。原生产树只见定义/声明，真实 flush 用 M004；候选 ABI 查询与调度 barrier 仅为功能近邻。 | 验收待证：同职责消费与实际可达性、失败 HRESULT/输出、发布/销毁共锁及锁外引用寿命；未关闭。 |
| [M006](../../reviews/m02-composition/M02-F006-M006.md) | 原版事件失败后不回滚已标记槽，不写两项输出；候选 ABI 先清输出并有注册失败清理，消息事件不是 flush 回复事件。 | 验收待证：核两种传输的失败输出消费者、暂存身份可见性、销毁与 flush 完成交错，并对齐失败 HRESULT 与残留状态；不阻塞下一方法。 |
| [M007](../../reviews/m02-composition/M02-F006-M007.md) | 原按指定句柄占空槽，成功返回借用地址、失败不写输出；UCE 同名调用属于服务端表，候选生产注册使用内部分配键。 | 验收待证：定位实际客户端消费者及候选指定键入口，核错误码、失败输出/残留状态与地址同步边界；不阻塞下一方法。 |
| [M008](../../reviews/m02-composition/M02-F006-M008.md) | 原无效槽不改状态，有效槽在锁内关事件（不检查返回值）、清槽、减计数；候选 ABI 身份与分区注册分别移除，消息事件并非 flush 回复。 | 验收待证：核实际传输/调用方串行约束、异常占槽可达性、在途 flush/回复及重复销毁，并对齐关闭/入队/清理失败后的身份、计数及最后资源持有者。 |

定位限上述文件行和原 UCE 的表调用点、候选生产 Core/Abi 的类型/注册点搜索；不宣称候选全域闭包，不报 `NotImplemented`、`Equivalent` 或 Confirmed。方法审查 8/8 完成；支持项已登记，实际配置分支/诊断展开、架构布局及剩余映射待证未获最终处置，不能据方法框关闭验收。组/A 子域/M02/全局父门均不勾。

<a id="first-batch"></a>
## 已交付的静态审查

[M001 构造](../../reviews/m02-composition/M02-F006-M001.md)、[M002 析构](../../reviews/m02-composition/M02-F006-M002.md)、[M003 初始化](../../reviews/m02-composition/M02-F006-M003.md)、[M004 查询](../../reviews/m02-composition/M02-F006-M004.md)、[M005 锁内快照](../../reviews/m02-composition/M02-F006-M005.md)、[M006 分配](../../reviews/m02-composition/M02-F006-M006.md)、[M007 指定句柄插入](../../reviews/m02-composition/M02-F006-M007.md)、[M008 销毁](../../reviews/m02-composition/M02-F006-M008.md)静态 Reviewed；本批 Reviewed +1，已登记定义、Confirmed、NotImplemented 净增均为 0。方法勾选不关闭对应验收待证；唯一下一项由动态索引调度。

x86 Managed / x64 Managed / x86 Native / x64 Native 均 **NotRun**；**Stage3GlobalLocked**。
