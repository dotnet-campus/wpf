# M02-S2-Q02：MIL 平面 API 证据账

[签名](../../checklists/m02-composition/methods-q02.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q02。

<a id="q02-b01"></a>
## B01 · 版本检查

F003:M001（37–57）`HRESULT WINAPI MilVersionCheck(UINT)`，值参数无持有或输出；严格等于 SDK 常量才 S_OK，否则跟踪并返 WGXERR_UNSUPPORTEDVERSION（`wgx_error.h:43` 别名）。`wpfgfx.def:57` 列出导出，`wgx_sdk_version.h:17` 与 processed 头均列 0x200184C0。候选 `ComIdentityExports.cs:8–9` Stdcall、uint→int、同一版本值，拒绝返回 0x88982F0B，不见原跟踪。待核实际导出/生成版本、x86/x64 调用及错误数值，不据源码判等价。

<a id="q02-b02"></a>
## B02 · 分区管理器导出

F003:M002/M003（72–78、91–97）`HRESULT WINAPI` 接 int 优先级，无输出/引用参数，分别直接传播 Ensure/Update；M004（110–116）无参，Release 后恒返 S_OK。`global.cpp:105–200`：原 Ensure 在锁内先增初始化计数，初次建失败仍需配对释放；Update 无本地空管理器门；Release 归零才 Shutdown/Delete。候选 `PartitionManagerExports.cs:21–56,58–99` Stdcall，初始化先筛优先级，失败不提交初始化计数，更新无实例返错误，重复反初始化无计数直接成功。待核失败配对、已初始化再进和线程归属，保留 ABI/锁待证。

<a id="q02-b03"></a>
## B03 · 同线程呈现与系统策略

F003:M005（129–139）HRESULT WINAPI，以 HMIL_CONNECTION 转指针后直接调用 PresentAllPartitions，无本地空值、线程或引用检查。候选 `UceChannelExports.cs:80–113` Stdcall，在 gate 下验证身份、线程和同步模式，再选根分区逐一处理。M006（149–170）BOOL WINAPI，无参，仅 Vista 区间以索引 0 枚举，只有 S_OK 置 TRUE，不传播枚举错误；候选 `SystemPolicyExports.cs:23–28` 同区间及严格零值门，内部导入差异见 Q38。待核身份前提、失败分区和各 OS/枚举结果，不认定等价。

<a id="q02-b04"></a>
## B04 · 创建连接（独占）

F003:M007（186–207）`HRESULT WINAPI` 接 C++ bool 和连接输出，先查输出地址，按 bool 选 SameThread/CrossThread 并创建，成功才把指针句柄移交，统一释放未移交局部引用；失败未主动清输出。候选 `UceChannelExports.cs:40–79` Stdcall 接 byte，先清输出，gate 内建立身份，异步持 scheduler 并在失败时锁外归还。待核 bool 宽度、失败输出哨兵、身份发布和引用释放。

<a id="q02-b05"></a>
## B05 · 断开连接

F003:M008（212 起）HRESULT WINAPI，先检查句柄非空，再对转换出的对象 Release 一次，无输出、身份表或线程检查。候选 `UceChannelExports.cs:134–148` 验证登记身份及同步线程，摘身份；无通道时才在锁外释放 scheduler。待核重复断开、仍持通道及末次引用，不从 Release 推定立即销毁。

<a id="q02-b06"></a>
## B06 · 创建通道（独占）

F003:M009（228–259）检查输出和连接，来源可空，非空时借读来源通道号，交 CreateChannel；成功发布句柄并发创建事件，失败本体不清输出。候选 `UceChannelExports.cs:151–215` 先清零，验证来源与连接同属及线程，登记后在锁外等异步完成，失败撤登记。待核来源归属、失败输出、登记和持有时点。

<a id="q02-b07"></a>
## B07 · 销毁通道

F003:M010（261–274）转换句柄并查非空，委托 Destroy，转发错误；本体不清句柄或另做 Release。候选 `UceChannelExports.cs:218–253` 验证身份，直接销毁或入队清理并摘身份，避免在 worker 自等，可能最后释放 scheduler。待核无效输入、路径失败及同步返回后的关闭责任（Q04）。

<a id="q02-b08"></a>
## B08 · 关闭批、提交及同步刷新

F003:M011–M013（276–321）同为 HRESULT WINAPI、单通道句柄；转换后检查非空，各自委托 CloseBatch、Commit、SyncFlush 并回传 HRESULT，无输出或本地持有。候选 `UceChannelExports.cs:433–484` 验证生命周期；Close 仅封批，异步 Commit 入队即返，SyncFlush 先封批再同步提交或在锁外等 barrier，worker 自等拒绝。待核空批、异步失败可见时点及关闭交错（Q03/Q04/Q42）。

<a id="q02-b09"></a>
## B09 · 取下一条消息

F003:M014（323–341）检查通道、消息地址及 BOOL 输出，原样交 size_t 缓冲长度给 PeekNextMessage；本体不写输出或处理空队列。候选 `UceChannelExports.cs:121–132` 允许 NULL+零长度，校验身份后钳制跨度至 64 并写取得标志。待核小/大尺寸、空消息、无效身份和两架构 size_t；不从外层推定下游队列消费一致。

<a id="q02-b10"></a>
## B10 · 等待消息（独占）

F003:M015（343–382）先查通道，其后拒绝 NULL 输出、非零计数缺数组、超过 MAXIMUM_WAIT_OBJECTS−1；原样委托 BOOL 等待模式与超时，未主动写结果或持有输入句柄。候选 `UceChannelExports.Notifications.cs:52–81` 先筛输出/63 限制，gate 内查身份/Failure 并封批、提交，锁外实际等待。待核错误先后、计数 0/63/64、超时输出和提交失败时序，Q03 的等待合同不重计。

<a id="q02-b11"></a>
## B11 · 创建或增加资源引用

F003:M016（385–401）查通道与 in/out 句柄地址，不预清值，把类型和原地址交通道并传播 HRESULT；资源归 Q22 主表合同。候选 `UceChannelExports.cs:257–270` 先筛地址、锁内验证身份后以 ref 转发并映射异常。待核零/非零句柄、失败保留及异步入包责任。

<a id="q02-b12"></a>
## B12 · 跨通道复制（独占）

F003:M017（403–422）转换并检查源/目标和输出地址，原句柄不在本层验证，不预清输出；直接委托源通道 DuplicateHandle，引用及提交留 Q22/Q23。候选 `UceChannelExports.cs:272–288` 验证登记及同连接，在 gate 内调用 DuplicateTo，仅成功写外部输出。待核同/异连接与分区、原句柄缺失、下层失败的输出和排包。

<a id="q02-b13"></a>
## B13 · 释放及查询资源引用

F003:M018/M019（425–460）均先检查通道及非零资源句柄，输出可空；分别交 ReleaseOnChannel 或 GetRefCount，不在包装层初始化输出或另变更引用。候选 `UceChannelExports.cs:290–305,344–355` 验证身份；释放先清可选删除标志然后写 removed，查询仅成功且输出非空才写。待核可选输出、删除/非删除、缺资源时错误与哨兵（Q22）。

<a id="q02-b14"></a>
## B14 · 广播订阅与传输类型

F003:M020（463–477）查通道后转发 bool 设置，成功返回 S_OK；M021（481–496）另查输出地址，写实取传输枚举，无引用变化。候选 `UceChannelExports.Notifications.cs:18–38` Stdcall，验证身份、byte 以非零判真，按 scheduler 是否存在写 1/2。待核 bool ABI、关闭身份、模式枚举及广播实际消费。

<a id="q02-b15"></a>
## B15 · 发送命令

F003:M022（499–520）仅拒绝 NULL 加正长度，再查通道；数据、UINT32 长度和 C++ bool separate 原样交通道，传播 HRESULT，本体不解析包或持有缓冲。候选 `UceChannelExports.cs:357–390` Stdcall/byte，在进入 State.Send 前检验头长度、托管跨度上限、若干包 ABI 与内部命令边。待核空/短输入、分批标志、协议校验归属及失败后的引用。

<a id="q02-b16"></a>
## B16 · 开始、追加及结束命令

原生 `apifunc.cpp:522–583` 三入口均为 HRESULT WINAPI，先转换并检查通道非空，再委托；候选 `UceChannelExports.cs:308–342` 为 Stdcall，使用身份查询和 gate。二者不接管调用者缓冲或在这些入口显式转移 COM 引用；成功写入复制字节，不等于批已提交给设备。

- **F003:M023 Begin（523）**：原包装拒绝 NULL 头或小于 `sizeof(MILCMD)`（E_INVALIDARG）。`clientchannel.cpp:379–440` 拒绝已开命令（MISSINGENDCOMMAND），以 UIntAdd 检查头+extra，预留后开 recorder item 并写头。写头失败时尝试 EndItem，但仍把通道标记为 open 并返回写头错误，不能视作回滚。候选先筛头（最少 4 字节）再查身份，跨度过大/分配失败可返 OOM；`SameThreadChannel.cs:177–204` 同样检查状态和加法，但复制头后才发布 `_command`，预留的容量账可先变化。
- **F003:M024 Append（547）**：原包装拒绝 NULL 加正长度，允许 NULL+0；通道无开放命令返 MISSINGBEGINCOMMAND，否则交 writer（`clientchannel.cpp:454–474,665–672`；`core/common/memwriter.cpp:152–188`）。writer 在无 item 或剩余容量不足时返 E_UNEXPECTED，复制及计数属于既有 item，不按本次失败撤销先前追加。候选先筛指针/长度，`size > int.MaxValue` 返 E_UNEXPECTED；`SameThreadChannel.cs:206–213` 以开放缓冲的剩余容量检查后复制并增长长度。两边均非按声明 extra 做精确耗尽校验。
- **F003:M025 End（570）**：`clientchannel.cpp:488–506,685–689` 拒绝未开启；开启时调用 EndItem，但忽略其 HRESULT 并清开放标志，因此 S_OK 不保证 recorder 已完成对齐及写入长度（`memwriter.cpp:197–240`）。候选 `SameThreadChannel.cs:215–224` 复制实际长度并加入 `_open` 后才扣容量和清开放状态；导出捕获 OOM，复制/追加失败时不会走清开放语句。二者此处仅结束记录，不执行 CloseBatch/Commit。

**待证验收**：分别核 NULL+0、短头、重复 Begin、无 Begin 的 Append/End、容量不足，以及写头/封项/托管分配失败时的 HRESULT、开放状态、已写前缀和再次 End 的结果。以实际头/负载字节、封批前后可见性、两架构入参与引用计数为判据；未运行，不认定复刻。

<a id="q02-b17"></a>
## B17 · 发送媒体命令（独占）

F003:M026（599–621）`HRESULT WINAPI` 只检通道，将句柄、通过 `ULONG_PTR` 扩展的媒体指针和通知标志封成 `MILCMD_MEDIAPLAYER`，传播 SendCommand 结果，本体不 AddRef。原 `MediaPlayerState.cs:985–1015` 由主端先 AddRef，并明确记录丢命令时可能漏清；`videoslave.cpp:244–292` 消费该引用（Cleanup Release），另 QI renderer provider；首次存入 provider 后注册，已有不同 provider 返 E_INVALIDARG。候选 `UceChannelExports.cs:417–431` Stdcall/byte，gate 下查身份、归一化标志、复制入队并转换 OOM，本体同样不 AddRef；`SameThreadChannel.cs:513–515,583–592` 记录资源接管条件及未接管包的释放操作；`GeneratedMediaPlayerResource.cs:142–199` 有高位校验、内部源/外部 QI 两条路径，并可替换已保存的媒体引用。待证：x86 高位及 packet 布局、无效通道/资源、丢包/关闭、重复或更换 provider、注册失败及通知时序，逐项核引用余额与 HRESULT。静态 Reviewed；Q02 26/39，M02 926/939；映射 NeedsEvidence。

<a id="q02-b18"></a>
## B18 · 创建 WIC 包装位图（独占）

F003:M027（661–715）拒绝空输入/输出，依次读格式、大小、DWORD 对齐 stride，`height >= INT_MAX/stride` 返 VALUEOVERFLOW；QI `IWICBitmap` 失败则用 WIC factory 建 NoCache bitmap。`bitmapwrappers.cpp:724–752` 构造持有 bitmap 引用，Create 加一包装引用；成功才写 WIC 源输出，统一清理中间对象。候选 `BitmapSourceExports.cs:9–42` Stdcall 直接走槽 4/3/0，未知 bpp 拒绝，额外明确拒绝零 stride 和 stride 大于 INT_MAX，QI 失败转 `BitmapFormatConverter`，由 adapter 最终 QI 写输出；finally 释放 adapter/bitmap。待证格式集合与 stride 边界、输入 QI 失败/NoCache 像素可见性、最终 QI 失败的输出状态、双视图身份及引用余额。Q02 27/39，M02 927/939；映射 NeedsEvidence。

<a id="q02-b19"></a>
## B19 · 发送位图源（独占）

F003:M028（717–753）先查源及通道，再 AddRef 一次封 `MILCMD_BITMAP_SOURCE`；Send 失败释放额外引用，成功移交。原 `generated_process_message.inl:262–289` 仅 DEBUG 核长度，资源类型不符在 ProcessSource 前拒绝。候选 `UceChannelExports.cs:392–415` Stdcall，gate/身份检查后 AddRef，非负 Send 才移交；OOM 转 HRESULT，finally 未入队即释放。`SameThreadChannel.cs:480–490,571–581` 依精确包长和存活的位图资源决定接管。待证两个架构的指针宽度/封包，重复更新、错资源、发送拒绝、分区失败/销毁和下游 QI 失败的引用余额及 HRESULT。Q02 28/39，M02 928/939；映射 NeedsEvidence。

<a id="q02-b20"></a>
## B20 · 通知窗口

F003:M029（756–773）验通道后传 HWND/UINT，`clientchannel.cpp:694–716` 在队列锁内更新字段并返 S_OK，不持有窗口、不重放通知。候选 `UceChannelExports.Notifications.cs:41–50` Stdcall 加身份 gate；`SameThreadChannel.cs:253–279` 在消息锁更新，入队时只在空→非空且 HWND 非零时 PostMessageW，忽略其返回值，再置事件。待证清窗口、非空队列改窗口、销毁和发送竞合、HWND 失效/消息号边界。Q02 29/39，M02 929/939。

<a id="q02-b21"></a>
## B21 · 组合引擎锁

F003:M030/M031（782–786、796–800）无参 VOID WINAPI，直接 Enter/Leave 同一 `g_csCompositionEngine`，无 HRESULT 或资源引用转移；原 `global.cpp:111,145,194–218` 分区管理路径、`htmaster.cpp:75,174,273` 主句柄表共享该锁。候选 `UceChannelExports.Notifications.cs:9–13` Stdcall，Monitor.Enter/Exit `PartitionManagerExports.CompositionGate`；不能把独立的 UCE identity gate 当同一锁。待证同线程成对/递归、跨线程争用、与分区及句柄表操作的锁域与顺序；违约路径不可由 void ABI 视作 HRESULT。Q02 31/39，M02 931/939。

<a id="q02-b22"></a>
## B22 · 创建记录包播放器

F003:M032（802–822）`HRESULT WINAPI MilPlayer_Create(HMIL_PLAYER*)`；公共前置（808）先判空。`instrumentationapi.h:659–673,694–707` 给出 `CHECKPTRARG` 返 `E_INVALIDARG` 和 `IFC` 失败跳转语义；`include/processed/wgx_core_types.h:66` 的 `HMIL_PLAYER` 为 `void*`。以下判据未执行，统一以[实际绑定前提](#q02-player-config)为准。

- <a id="q02-m032-ordinary"></a>[F003:M032/ORDINARY](../../checklists/m02-composition/methods-q02.md#q02-m032-ordinary)（816–818）：候选 `Abi/RetailPlayerExports.cs:8–10` 的 `Create(nint*)` 与此包装层相对照。普通目标的可判边界：空地址 → `E_INVALIDARG`（`0x80070057`）；有效可写槽预置非零哨兵 → `E_NOTIMPL`（`0x80004001`），槽值原样且不创建播放器。
- <a id="q02-m032-prerelease"></a>[F003:M032/PRERELEASE](../../checklists/m02-composition/methods-q02.md#q02-m032-prerelease)（810–815）：空地址不进工厂；有效地址进入 `CMilRecordPacketPlayer::CreateRecordPacketPlayer`。可判边界：工厂失败则原 HRESULT、槽保持哨兵；工厂成功则传播 HRESULT 并写回所得句柄。工厂、所有权与对应释放链待证；候选只有 retail stub，不验收预发布链，也不判缺实现。

<a id="q02-b23"></a>
## B23 · 处理记录播放包（独占）

F003:M033（824–853）`HRESULT WINAPI MilPlayer_Process(HMIL_PLAYER, const BYTE*, const BYTE*, const BYTE*, UINT)`；公共前置（834–835）先核 player，再核主头，未在包装层校验可选 RDP 头、数据或数据长度。以下判据未执行。

- <a id="q02-m033-ordinary"></a>[F003:M033/ORDINARY](../../checklists/m02-composition/methods-q02.md#q02-m033-ordinary)（847–849）：候选 `Abi/RetailPlayerExports.cs:12–14` 的 `Process(nint, byte*, byte*, byte*, uint)` 与此包装层相对照。普通目标的可判边界：player、主头任一为空（分别与同时）→ `E_INVALIDARG`；两必需项非空，交叉核可选指针空/非空与长度零/非零 → `E_NOTIMPL`，不解引用缓冲、不修改输入、不进入回放。
- <a id="q02-m033-prerelease"></a>[F003:M033/PRERELEASE](../../checklists/m02-composition/methods-q02.md#q02-m033-prerelease)（837–846）：任一必需项为空 → `E_INVALIDARG`、不调 callee；通过门控后，以所得 player 为接收者，将主头/RDP 头转为对应 `const` 结构指针并与原数据地址及 `UINT` 长度一同转交 `ProcessFilePacketContents`，验证转发及成功/失败 HRESULT 原样返回。包装不复制、不移交引用；实际包布局、可选组合的下游有效性、缓冲持有期及回放副作用须由 callee 合同判定。无已定位候选预发布边，不判缺实现。

<a id="q02-player-config"></a>
### B22/B23 · 共同配置证据（仅静态）

- 入口是 `#if PRERELEASE`，不是 `#ifdef`：有效值非零选预发布，未定义或为 0 选普通。`core/uce/uce.vcxproj:3–35,42–56,98` 声明 Debug/Release × Win32/x64（另列 arm64，本批不判），无条件编译 `apifunc.cpp`，使用 `precomp.hpp` 并导入 `WpfCppProps`。`eng/WpfArcadeSdk/Sdk/Sdk.props:55` 指向 `Wpf.Cpp.props`；后者 19–21、202–215、288–308 将 Win32 映射 x86，列 `_X86_`/`_AMD64_`、Debug 的 `_DEBUG`/`DEBUG`/原生 `DBG=1` 与 Release 的 `NDEBUG`，继承已有宏，未声明 `PRERELEASE`。在仓库 `src` 对该宏的 `#define/#undef` 和项目 `/D`/属性项作定向检索，未定位启用声明。故四个项目组合在上述声明且无覆盖时均走普通分支；不以配置名、版本标签或源码可见性证明实际绑定。原生 Win32 与 x64 的实际生效宏（含导入、PCH、外部覆盖）、编译分支及 callee 链接各自仍为 `NeedsEvidence`。
- `core/dll/wpfgfx.vcxproj:52,151–160` 引用 UCE 项目并将 `wpfgfx.def` 生成的 `wpfgfx.i` 声明为链接输入；`wpfgfx.def:74–75` 无条件列两名。这只是项目/导出声明；实际两架构仍须分别以同一目标的有效预处理输入、翻译单元/链接归属与 PE 导出互证，并核 x86 `WINAPI`/Stdcall 栈约定及 x64 指针宽度/调用约定（两边 HRESULT 与 `UINT` 边界均为 32 位），再按各分支判据验收。
- 候选两入口的 `[UnmanagedCallersOnly]` 均声明 Stdcall，源码无预发布分支。候选 `WpfGfxShape.csproj:3–23` 声明 NativeAOT Shared，所列条件常量为诊断用途，不建立 `PRERELEASE` 选择或实际 PE 证据。在原 `src/Microsoft.DotNet.Wpf` 按播放器类型、两 callee 及包头名定位，只见本包装引用、未找到预发布定义；候选 `WpfGfxShape/Code` 的同名入口只见 `RetailPlayerExports.cs`，按 `PRERELEASE`、播放器/包头名也未定位对应实现。此为限定范围的搜索结论；两普通边仅为静态对照，预发布边及行为保留 `mapping=NeedsEvidence`，不增加定义、Confirmed 或 NotImplemented。

<a id="q02-b24"></a>
## B24 · 取得组合事件 ID

F003:M034（865–870）HRESULT WINAPI，原样传 UINT 输出指针，无本地校验。`global.cpp:209–220` 持全局锁访问分区管理器；`partitionmanager.cpp:165–183` 持管理器锁选首线程，无线程返 WGXERR_NOTINITIALIZED；`partitionthread.h:42–47` 默认成功但不写输出。候选 `UceChannelExports.Notifications.cs:15–16` Stdcall，`PartitionManagerExports.cs:8–17` 先拒绝空输出，按 scheduler 存在性返回 0x88982F0C 或 S_OK，均不写槽；不转移事件句柄。待证初始化/销毁边界、输出哨兵和实际派生线程差异。Q02 34/39，M02 934/939。

<a id="q02-b25"></a>
## B25 · 瓦片画刷映射（独占）

F003:M035（886–940，名称实际在 888，886 为分隔行）VOID WINAPI，借用可选变换，原地回写 viewport/viewbox，内容缩放固定为 1，不取中间矩阵。`TileBrushUtils.cpp:88–185,217–255` 先相对转绝对，再判空；空时不写最终矩阵；有效时按 stretch/alignment 建内容→视口，再后乘视口→世界。候选 `TileMappingExports.cs:10–60,62–75` Stdcall，Matrix4x4、双精度矩形及 int BOOL，按相对模式先回写矩形，判空后置标志且不写矩阵；非空时再做相对/绝对变换组合。无持有与 HRESULT。待证矩阵/矩形双架构布局、空矩形哨兵、零/负尺寸及非有限值、无效枚举、非方形 bounds 下斜切和平移及浮点舍入。Q02 35/39，M02 935/939。

<a id="q02-b25-mapping-contract"></a>
### B25 · 瓦片画刷映射验收判据（仅静态）

[签名与待证](../../checklists/m02-composition/methods-q02.md#q02-b25-mapping-disposition) · [模块差项](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)。原导出声明见 `wpfgfx.def:77`、定义见 `apifunc.cpp:888–940`；候选为 `Abi/TileMappingExports.cs:10–81` 的同名 Stdcall 入口（`Matrix4x4*`、`MilRectD*`、`int*`）。以下是源码推导的预期，不是运行结果。

| 场景 | 可观测判据 |
| --- | --- |
| 输入与绝对化 | 两个变换可空；其余按有效调用提供边界槽、可写 viewport/viewbox、矩阵及 BOOL 槽。内容缩放固定为 1，不返回中间矩阵。绝对单位保留原矩形；相对 viewport 用形状填充边界、相对 viewbox 用内容边界，分别按 `边界原点 + 相对原点 × 边界尺寸`、`相对尺寸 × 边界尺寸` 回写；两次转换都先于判空（`TileBrushUtils.cpp:88–165,217–255`，`BrushTypeUtils.cpp:306–325`；候选 16–23、54–60）。 |
| 坐标与顺序 | 内容先经 Viewbox→Viewport：None 保持单位缩放，Fill 按轴取尺寸比，Uniform/UniformToFill 取两轴尺寸比的较小/较大值，随后对齐对应边或中心。再按形状边界归一化、应用 RelativeTransform、还原，最后应用 Transform；行向量组合为 `映射 × 相对变换绝对化 × 绝对变换`。非方形边界的 `M12` 乘 `H/W`、`M21` 乘 `W/H`，平移含边界原点补偿（`TileBrushUtils.cpp:126–165,267–347`，`BrushTypeUtils.cpp:47–123,139–240`；候选 24–51、62–81）。 |
| 非方形顺序反例 | 以边界 `(10,20,80,40)`、内容边界 `(-8,4,40,20)`，相对 viewport `(.25,.125,.5,.5)`、viewbox `(.25,.25,.5,.5)`，Fill/Left/Top 和非对易的相对 `(u+.5v+.125, .25u+v-.25)`、绝对 `(2x+3,3y-4)` 为输入。应写 `empty=0`，回写 `(30,25,40,20)` / `(2,9,20,10)`，并把内容点 `(2,9)` / `(4,13)` 分别映到 `(93,48.5)` / `(117,74)`；不能只比单位矩阵或正方形边界。 |
| 空与消费 | 预填 16 个可区分的矩阵哨兵。以负尺寸或任一字段 NaN 触发判空，预期 `empty=1`、矩阵逐位未写；绝对矩形保留，相对转换若收到无效矩形/边界则写 `(0,0,-1,-1)`，另一矩形仍按自身单位处理（`basetypes.h:121–166`、`processed/wgx_core_types.h:3372`；候选 16–23、54–60）。`TileBrush.cs:56–155` 默认输出 `Matrix.Identity`，相对 viewbox 的内容边界为 `Rect.Empty` 时跳过调用；另一路传两个局部矩形和两个转换后的矩阵，BOOL 非零时忽略原生矩阵并保留 Identity，BOOL 为零才读回六个仿射分量；不向上返回回写矩形（`UnsafeNativeMethodsMilCoreApi.cs:56–71`，`MILUtilities.cs:27`、`:61` 起的两个转换方法）。 |
| 退化与失败边界 | 零尺寸本身不判空；用绝对矩形和零宽/零高形状边界隔离检查：应跳过相对变换，仍应用存在的绝对变换。零 viewbox 配非 None 可进入除法；坐标 ±∞、尺寸 +∞ 本身也不触发矩形判空，换算后出现 NaN 则按实际字段重新判定。未知单位不转换、未知 stretch 走按轴尺寸比、未知对齐该轴平移/对齐项保持零，这是分支观察，不是受支持的失败合同。入口为 void，必需槽空指针无约定失败输出，不与空画刷混同。 |

仍为 `mapping=NeedsEvidence`：实际 PE 导出/模块解析、x86/x64 调用与矩阵/矩形/BOOL 布局，以及退化、非有限值和浮点舍入的输出逐位差异未验证。`PublicAbi/TileMappingContract.cs:15–71` 仅是既有静态观测入口（记录 BOOL、两矩形和 16 个矩阵槽），不引用其历史结果，也不替代相对斜切判据或托管消费验收。

<a id="q02-b26"></a>
## B26 · 性能仪表标志

F003:M036（952–956）VOID WINAPI，按值全量替换初始为零的 UINT 全局，非按位累加。原 `hwndtarget.cpp:263–288` 在需要且可呈现的路径、Present 非失败后，依据 SignalPresent 位发 WM_USER (123,456)。候选 `PerformanceInstrumentation.cs:7–21` Stdcall、Volatile 写/读，依据 signalPresent、非负结果和位 2 决定 PostMessageW；无引用、无输出。置位/清零、未知位、呈现跳过/失败和并发可见性仍待证。Q02 36/39，M02 936/939。

<a id="q02-b27"></a>
## B27 · 字形轮廓（独占）

F003:M037（969–1011）HRESULT WINAPI，double 缩窄 float，单个 USHORT 字形、无 advance/offset，sideways 原值、RTL=false；原仅 Assert face，创建 sink 后传 DirectWrite；ProduceGeometryData 产生 size/fill，成功转移几何缓冲，Cleanup 删除未移交缓冲并释放 sink 与主端预加的 face 引用。候选 `GlyphOutlineExports.cs:34–65,71–84` Stdcall/byte，先验四个指针，通过 face 槽 14 调单字形，检查 geometry 状态及序列化校验，NativeMemory 分配复制后写三输出；OOM 转 HRESULT，finally 清 sink/GCHandle 并释放 face。待证字号收窄、sideways、无轮廓与分段序列、各失败输出哨兵、两架构 sink ABI、face 引用余额及缓冲释放配对。Q02 37/39，M02 937/939。

<a id="q02-b28"></a>
## B28 · 释放路径几何缓冲

F003:M038（1023–1031）HRESULT WINAPI，把字节指针转为 MilPathGeometry 并 delete，随后 S_OK；无输出、不清调用者指针、无 COM Release。候选 `GlyphOutlineExports.cs:68–69` Stdcall，以 NativeMemory.Free 配对 B27 的 NativeMemory.Alloc，随后返回 0。NULL 不另报错；不承诺重复释放、跨实现混用或任意内存可释放。待证同模块单次配对及双架构 ABI。Q02 38/39，M02 938/939。

<a id="q02-glyph-buffer-contract"></a>
### B27/B28 · 字形轮廓缓冲所有权验收场景（仅静态）

[签名与待证](../../checklists/m02-composition/methods-q02.md#q02-glyph-buffer-disposition) · [模块差项](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)。以下是判据，非运行结果；缓冲所有权与字体面 COM 引用分别核对。

| 场景 | 静态路径与可观测判据 |
| --- | --- |
| **取得有轮廓字形** | `FontFace.cpp:34–38` 为 native 调用额外 `AddRef`；`GlyphTypeface.cs:1260–1276` 的 `finally` 归还的是包装对象，`apifunc.cpp:986–1009` 的已进入调用负责归还传入的额外引用。`GlyphRunGeometrySink.cpp:251–290,752–835` 先生成连续缓冲，再写长度/填充规则并标记已产出；B27 写指针并清本地指针，sink 不再释放该缓冲。判据：成功三项输出一致，指针非空，长度为完整序列长度；sink 清理后数据仍可拷贝，额外引用净余额为零。 |
| **托管拷贝与异常分界** | `GlyphTypeface.cs:1278–1294` 先分配数组，再受检转换长度并 `Marshal.Copy`，随后调用 B28，最后仅用托管字节和 fill 解析。正常应准确复制 `size` 字节并释放原指针一次；解析异常发生在释放之后。**静态反例：**成功取得后，若数组分配、受检转换或拷贝抛出，现有顺序没有缓冲 `finally`，会跳过 B28；不得将字体包装 `finally` 算作缓冲释放。验收应分别观察释放前异常与解析异常的调用次数；前者不能记为满足单次释放。异常能否在实际供给下触发及实际堆余额未知。 |
| **无轮廓、缺省及原版失败** | 无 figure 且正常关闭时，原版仍分配仅含 `MilPathGeometry` 头的连续块（`GlyphRunGeometrySink.cpp:45–56,89–95,752–830`），未收到 fill 回调时为 `Alternate`；仍走一次 B28。sink 创建、DirectWrite 或产出失败时，原版不发布三项输出；分别用不同的指针、长度、fill 哨兵验证保持原值，托管 `HRESULT.Check` 失败不进入拷贝/B28。未交付数据由 sink（未关闭的片或已关闭但未移交的块，`:149–170`）或 B27 本地清理负责。原版 face 只有断言，不能将空 face/出参视作约定的 HRESULT 路径。 |
| **候选取得、失败与引用** | `GlyphOutlineExports.cs:34–65,87–102,166–172`：四指针校验失败返 `E_INVALIDARG`；负的 DirectWrite HRESULT 或已记录的 sink 错误原样返回，未结束 figure/校验失败返 `E_FAIL`，捕获的 OOM 返 `E_OUTOFMEMORY`，均在三项写出前。无 figure、无 fill 回调且通过校验时写出 48 字节头、fill 0，仍返回非空分配；不能用空指针表示无轮廓。`finally` 释放临时 sink/GCHandle；`Direct3D9Factory.Release` 对非零 face 走 COM Release，故出参被拒而 face 有效时仍消耗额外引用，零 face 不释放。判据：有效输出槽哨兵未变，未交付缓冲无调用者所有权，face 余额独立核对。候选 `Outline` 不单独要求 `Closed`，而原版产出会补 `Close`；候选 sink 回调引用计数不控制 `finally` 直接释放。实际回调是否留存、分配后发布前的异常边及异常跨导出边界仍待证。 |
| **配对释放** | 原版 `GlyphRunGeometrySink.cpp:762` 的 `WPFAlloc(ProcessHeap)` → 同实现 B28 `delete`；`MemUtils.cxx:726–759` 的两种源码全局 delete 路径均回 `WPFFree(ProcessHeap)`，不证明实际链接选择。候选 `GlyphOutlineExports.cs:54–69` 为 `NativeMemory.Alloc` → 同实现 `NativeMemory.Free`。判据：成功返回的原地址仅交回其分配实现一次，释放后不再访问原块，只读托管副本；B28 不改调用者指针、也不释放 face。`NULL` 另列为返回成功的空操作；不把重复释放、任意指针或跨实现配对作为支持场景。 |

`wpfgfx.def:129–130` 与 `UnsafeNativeMethodsMilCoreApi.cs:166–180` 仅证明原导出名/托管声明；候选同名 Stdcall 是静态对照，不证明实际托管替换、同模块 PE 绑定、bool/byte 与 x86/x64 调用和布局、DirectWrite/sink ABI、堆跟踪或失败注入结果。已有 `ProjectionGlyphPerfContract.cs:143–162` 只作 raw 调用场景参考，不证明托管拷贝或异常清理。本批 `mapping=NeedsEvidence / finding=NeedsEvidence`，不新增问题单，不另计定义、分支、支持片、Reviewed、CandidateOnly、Confirmed 或 NotImplemented；四格 NotRun，Stage3GlobalLocked。

<a id="q02-b29"></a>
## B29 · 性能元素 ID（独占）

F003:M039（`apifunc.cpp:1054–1065`）只有一个无参 `LONGLONG WINAPI GetNextPerfElementId()` 定义：静态 `volatile __int64` 从零起，用 CAS 重试，成功返回旧值加一；无指针/引用参数或 HRESULT。1044–1052 的 `extern "C"` 块中，`defined(_M_AMD64)` 一侧仅声明 `_InterlockedCompareExchange64_np` 并以 `#define` 改写 1063 的调用名；另一侧仅声明未带 `_np` 的原名。两者都无本地函数体；这是编译器 intrinsic 的预处理别名入口，不是第二个定义或独立行为分支键，归既有 [S01 配置支持](#q02-s01)。

`uce.vcxproj:3–35,42–56` 声明 Debug/Release × Win32、x64、arm64，三平台共用无条件列入的 `apifunc.cpp` 与 PCH。导入的 `Wpf.Cpp.props:6–10,19–21,211–215` 声明 v143，并将 Win32 映射为 x86、x64/arm64 保持同名架构；项目宏 `_X86_`/`_AMD64_`/`_ARM64_` 不是源码判定的 `_M_AMD64`。按 MSVC 目标预定义且无覆盖，x64 走 `_np`，Win32/arm64 走原名；这不是已观察到的预处理、编译器 intrinsic 展开或链接结果。

候选 `Abi/SystemPolicyExports.cs:9,31–32` 的同名导出近邻为无参 Stdcall/`long`，直接 `Interlocked.Increment(ref _elementId)` 返回加后值，所读实现没有架构别名；`WpfGfxShape.csproj:7–11` 的 NativeAOT 共享库设置不证明产物。原 `wpfgfx.def:136` 是导出清单项，`SafeNativeMethodsMilCoreApi.cs:29–43` 是托管包装及 P/Invoke 声明，不是额外的 F003 定义。实际目标宏、intrinsic 的代码生成或符号绑定、PE 导出、x86/x64 64 位返回与托管调用 ABI、并发唯一性及模块/加载边界仍待证；不承诺跨进程或溢出后的全局唯一，不判等价或缺实现。

<a id="q02-s01"></a>
## S01 · PCH、导出、调用者与配置

F003:15–20 引入 `precomp.hpp`、OS 版本辅助及外部诊断声明；`precomp.hpp:17–75` 接入基础类型/渲染协议、scanop、glyph/geometry/av 等，不是 F003 定义。`wpfgfx.def:57–99,114,129–136` 逐组覆盖 39 个本组名称，夹杂其他 TU 入口不归 F003。`Common/Graphics/exports.cs:159–190` 显示分段命令及 SafeMediaHandle/BitmapSourceSafeMILHandle 边；MediaPlayerState 预加引用（B17）、GlyphTypeface.cs:1260–1292 调用时取得 DWrite 引用、拷贝后成对释放；TileBrush.cs:124–144 使用矩阵和空标志。PRERELEASE 只改变 M032/M033 分支，AMD64 只替换 M039 intrinsic 名；源码导出表与候选 Stdcall 属性不替代 PE/实机验证。静态支持片 +1，方法净增 0；Q02 39/39，M02 939/939，展开 50/51，四格 NotRun。

<a id="q02-s01-b29-export"></a>

**B29 单一导出名静态闭环。** `uce.vcxproj:30,56` 将 F003 纳入静态库；`wpfgfx.vcxproj:30,40,51–52,151–160` 引用该库项目，声明 `wpfgfx.def` → `wpfgfx.i`，并以 `$(IntermediateOutputPath)wpfgfx.i` 作 DLL 链接定义。`Sdk.props:34,56` 接入默认后缀和生成目标；`GenerateModuleDefinitionFile.targets:4–10,42–60,64–74` 声明默认两步预处理（以目标名定义 `DLL_NAME`），再于链接前移入中间目录。`wpfgfx.def:6–8,136` 在 `EXPORTS` 中列裸名 `GetNextPerfElementId`，无该项专属条件、别名或序号；未核实际生成文件或链接符号。

`PresentationCore.csproj:42` 纳入 `Shared/RefAssemblyAttrs.cs`；其 25、67–71 行的 `DllImport.MilCore` 是 `wpfgfx_cor3.dll`，与 `wpfgfx$(WpfVersionSuffix)` 和 `VersionSuffix.props:3` 的默认目标名相符。`SafeNativeMethodsMilCoreApi.cs:29–43` 的包装转调同名、无参、返回 `long` 的 P/Invoke；没有显式 `EntryPoint` 或 `CallingConvention`，声明请求同名并用默认 Winapi。候选 `SystemPolicyExports.cs:31–32` 用不同 C# 方法名，但显式写同一 `EntryPoint`、Stdcall 和无参 `long`。裸导出名、隐式导入名与显式候选入口的写法差异不构成源码名称错配；F003 的 `WINAPI` 不证明符号修饰，intrinsic 的 `extern "C"` 块也不包住 M039。仅关闭声明链文档差项；有效配置、实际 PE 导出与模块解析、x86/x64 调用及 64 位返回 ABI 仍待证。

<a id="q02-s01-b29-consumer"></a>

**B29 托管直接消费者（`Shared/MS/Utility/PerfService.cs:14–62`）。** `GetPerfElementID2` 按对象身份查询 `ConditionalWeakTable<object, object>`，唯一原生调用在取值工厂内（29–33），命中已有关联不取新号；ETW 开关只控制后续诊断，不控制取号。工厂返回装箱的 `eltId`，表保存该值，外层解箱为 `long` 返回。启用 `KeywordGeneral/Verbose` 且 `!ReferenceEquals(key, key.GetType().Assembly)` 时，`PerfElementIDAssignment` 使用本 ID、类型全名、`extraData` 和递归按程序集键取得的 ID（36–52）；引用相同则跳过该事件，仍可取号并缓存。简写入口传空字符串（60–62）；`extraData` 不是缓存键。

**可执行验收判据（仅登记，须另行授权）：**

- 在独立会话对原版和候选分别观察调用次数与返回值。关闭 ETW 时，顺序传入新对象、同一引用（改 `extraData`）、值相等但引用不同的对象：新对象各触发取号且 ID 不同，同一引用重用已缓存 ID 且不再取号；均不发分配事件。再开启 ETW，命中旧关联不补发；对符合事件条件的新键，捕获 `PerfElementIDAssignment`，核对对象 ID 等于返回值、类型名和 `extraData` 正确、程序集 ID 等于其独立查询值；对引用守卫命中情形验证仍返回 ID、但不为该键发分配事件。不把递归为程序集取号误计成同一键重复取号。
- 在同一已加载模块、未溢出范围内并发覆盖同键与异键：同键调用者返回的缓存关联一致，异键关联不冲突；不以工厂恰执行一次、计数连续或 ETW 全局排序为通过条件。分别在 x86/x64 核对实际模块及 PE 入口，经原生调用与托管 P/Invoke 观察同一次返回的完整有符号 64 位值（包含高 32 位非零的观测用例），不以小 ID 接通替代 ABI 验收。

静态只证明本调用点的控制流和数据用途；未验证运行时工厂竞争、ETW 事件实际交付或排序、弱键回收、跨加载/进程或溢出行为，也未验证实际导出、模块绑定及 64 位返回 ABI。候选同名入口只是取号层对照，不能由此推出托管缓存或追踪等价。

<a id="q02-s02"></a>
## S02 · 计量、仪表及生成协议

F003:18/20 是诊断外部声明/标签，658–659 为 BitmapMemory/PaletteMemory 计量，952 是仪表全局，1044–1052 是 intrinsic 声明及别名，均不另计函数；`partitionmanager.h:413–424` 定义位 1 DisableThrottling、位 2 SignalPresent，B26 候选读取位 2 不证明位 1 等价。`Generated/wgx_commands.h:86–92,165–171` 和 processed bitmap 定义区分定宽 UINT64 媒体 + BOOL 与原生宽度 WIC 指针；候选 `GeneratedMediaPlayerResource.cs:5–20` / `GeneratedBitmapSourceResource.cs:5–18` 显式 Pack=1，对应 ulong/int 与 nint。原生成分派 `generated_process_message.inl:262–289,582–608` 仅 DEBUG 检长、均核句柄类型；`bitmapres.cpp:59–81` 通过包装视图转换并在 Cleanup 通知/释放运输引用。实际两架构偏移、长度、指针及生命周期仍待证，不以源码布局替代验收。累计静态支持片 2/2，方法净增 0；Q02 39/39，M02 939/939，展开 50/51。

<a id="q02-high-value-disposition"></a>
## 高价值待证处置汇总

owner M02/A/Q02。复用本账、[正式剩余](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)和[处置规则](../../checklists/rules.md#模块与全局完成门)，不重领签名。以下是证据缺口与验收判据，不是结果。

| 共享证据 | 静态可补，不宣告穷尽 | 冻结目标上的未来取证（另行授权） |
|---|---|---|
| [S01 配置/绑定](#q02-s01)、[播放器](#q02-player-config)、[B29 导出](#q02-s01-b29-export) | 名称、四个播放器分支键和 intrinsic 别名已登记；有新来源才补有效属性/PCH、生成与链接归属、预发布工厂/处理/释放及候选边。限定检索不能宣告找尽或缺实现。 | 逐目标把有效宏、预处理分支、生成输入/输出与链接归属对应到实际 PE 和加载路径/身份。分别观测 x86 调用约定/栈、x64 指针宽度/调用和各槽布局，B29 须包含高 32 位非零的完整返回；普通分支不替代预发布。 |
| [通道与调度](#q02-b01)（B01–B16、B20/B21/B24） | 补已定位的直接调用/锁域/失败槽责任与反证；既有写头失败后仍 open、封项返回被忽略不等于回滚。 | 分同/跨线程，冻结队列初态和失败点；比 HRESULT、非零哨兵、已写前缀、后续可用状态、通知/销毁/争用顺序及引用余额。 |
| [媒体/位图](#q02-b17)（B17–B19）与 [S02](#q02-s02) | 补生成输入→分派→消费者与运输引用的接管/归还边；条件检长、定宽媒体字段和原生宽度位图指针不能相互代替。 | 两架构核包长、字段偏移和指针位宽，观察发送拒绝、丢包、错资源、关闭及下游失败的输出、状态和引用净余额。 |
| [瓦片](#q02-b25-mapping-contract)、[仪表](#q02-b26)、[字形](#q02-glyph-buffer-contract)、[PerfService](#q02-s01-b29-consumer) | 复用非方形顺序、空矩阵哨兵和托管 Identity 判据；字形释放前异常跳过 B28 是静态反例，不代表实际可触发；位 2 消费不证明位 1，直接消费者不证明全部调用边。 | 观测退化/非有限值及舍入、呈现跳过/失败与通知、字形同模块单次释放及 face/sink/堆余额；取号同键关联一致、异键不冲突，核 ETW 字段及实际交付，不要求工厂恰执行一次、号码连续或事件全局有序。 |

**冻结与顺序。** 按[基准](../../source-baseline.md#架构与环境边界)和[既有对照合同](../../../current/current-comparison-contract.md)，先登记原/候选源码与产物身份、目标架构、工具链/SDK、有效配置、runtime、加载路径/hash；再固定场景输入、顺序、故障点和相关 OS/会话、字体、显示及媒体条件。未来首批先取共享绑定/ABI，再做对应行为；按 `original → repeat → candidate` 独立进程对照，各业务进程唯一 gfx，父/观察者零 gfx；不继承历史绿、不改预期或容差。缺冻结前提或观测不可达则保持待证。

**处置决定：不勾。** 产物证据与只能实际执行观测的证据均未取得；有效配置/生成来源、预发布与候选映射、跨组调用/所有权仍不能声明静态穷尽。本节只是分类并冻结未来判据，`NeedsEvidence` 不关闭；正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="q02-reconciliation"></a>
## 组末 · 局部静态对账

队列 Q02、物理索引 F003、`apifunc.cpp:1–1067` 与签名清单同组：1 个物理文件、39 个连续且互异的定义键、29 个证据批。B01–B16 覆盖 M001–M025；B17–B23 覆盖 M026–M033（B21 两键）；B24–B29 覆盖 M034–M039。S01/S02 是支持片，不进入方法分母；M032/M033 的[四个条件分支键](../../checklists/m02-composition/methods-q02.md#q02-player-branches)独立登记、各自归回原定义，不进入方法分母；[B29 的 AMD64 intrinsic 别名](#q02-b29)已复核，归既有 S01 配置支持，不另立分支或支持键。直接依赖只作证据、不转移归属。以下为原签名批历史计数（该批 +6 静态 Reviewed，从 B17 前基线累计 +14）。Q02 39/39、支持 2/2、未审 0；M02 939/939 个已登记定义，50/51 组已展开，完整方法分母仍 Unknown / MethodInventoryIncomplete。已登记定义、Confirmed、NotImplemented 净增均为 0。

只交付局部静态清点。保留 `mapping=NeedsEvidence`：实际 PE 导出/架构布局、调用配置和 PRERELEASE、引用/分配器、失败输出及行为差异尚未正式验收。Q02、子域、M02 与全局正式门未勾；x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun；Stage3GlobalLocked。[模块差项](../../checklists/coverage-002-m02.md#m02-q02-branch-reconciliation)区分登记关闭与实际绑定待证；现行唯一续接见[动态索引](../m01-av/index.md#stage2-evidence-blocker)。
