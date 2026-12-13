# M09／M13 — `CMetaRenderTarget` 启用槽查询与普通派发

<a id="m13-enabled-slots-evidence"></a>

[原组](checklist-001.md#m13-task) · [原队列](../../plans/m09-targets/queue-001.md#L31) · [物理键](../../inventory/m09-targets/files-001.md#L43-L44)。唯一串行批，原根为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/`；M13a=`metart.cpp`，M13b=`metart.h`。本批核读 a1298–1425、a1562–1620、b199–246（声明及槽字段）、b281–295；按原 fileId＋定义起始行计键，配对声明不重计。生命周期四键只[回链](m13-meta-target-lifetime.md#m13-lifetime-evidence)。

### 共享槽合同

- 槽表长度为 `m_cRT`，按索引顺序读取 `fEnable`；禁用不等于槽未分配。查询槽标志的两键不访问 `pInternalRT`；向子目标查询或派发的四键只用启用槽，要求该槽的目标在同步调用期间有效。聚合方法不另增引用、不转移所有权，不加锁，也不提供独立槽快照。本批不推导调用者的线程、重入或设备失效保证。
- `GetType`、`SetClearTypeHint` 使用同一 [M12 迭代器合同](m12-meta-iterator.md#m12-iterator-evidence)：首项命中后才构造；准备一次，每次设置 NoAddRef 目标再同步调用，推进跳过禁用槽。两者对迭代器的裁剪、边界、变换、上下文、位图参数均传 `NULL`。`IFC` 遇失败离开到 Cleanup；借用不会越过迭代作用域。`GetNumQueuedPresents`、`HasEnabledDeviceIndex` 则直接扫槽；前者聚合最大值，后者首个匹配即停。
- 所列定义无自身 `#if` 分体；`FindFirstEnabledRT` 为头内定义，`ReadEnabledDisplays` 保留长度断言，`GetType` 保留诊断跟踪及子类型断言。`shared/util/UtilLib/instrumentationapi.h:242–243,699–707` 作 HRESULT 宏文本支持，不据此认定生效配置，也不把非失败结果一律改写成 `S_OK`。

### 逐键静态证据

- [x] `M13b:281` `BOOL CMetaRenderTarget::FindFirstEnabledRT(UINT *) const`（b281–295 ↔ b230–232）：写首个启用槽的索引后返回 `TRUE`；空表或全禁用返回 `FALSE`，不写输出（不是写 0 或哨兵）。调用者只在命中分支消费该索引；命中时输出须可写。
- [x] `M13a:1299` `HRESULT CMetaRenderTarget::ReadEnabledDisplays(DynArray<bool> *)`（a1298–1310 ↔ b199–201）：调用者提供已定长的可写数组；计数等于 `m_cRT` 是断言前提，不是 HRESULT 校验。按输出数组计数逐项覆盖为 `!!fEnable`，禁用写 `false`；匹配的空数组不写、全禁用数组全写 `false`，返回 `S_OK`。不分配、不改槽标志。
- [x] `M13a:1328` `HRESULT CMetaRenderTarget::GetType(DWORD *)`（a1327–1377 ↔ b206）：默认软件类型，任一启用子目标报告硬件即把聚合值设为硬件，但仍查询后续槽；仅软件或 dummy、空表或全禁用，均保留软件默认。准备、设置或子查询失败直接返回，未到最终赋值则调用者输出不变，即使此前已见硬件。子类型枚举范围由断言表达。
- [x] `M13a:1390` `HRESULT CMetaRenderTarget::SetClearTypeHint(bool)`（a1389–1425 ↔ b211–213）：按槽序派发同一提示；空表或全禁用不调用子目标并返回初始 `S_OK`。准备、设置或子调用失败即停，未调用后面的槽，也不撤销已发出的提示。改的是子目标提示，不是聚合槽启用标志；无输出参数或引用交接。
- [x] `M13a:1563` `HRESULT CMetaRenderTarget::GetNumQueuedPresents(UINT *)`（a1562–1590 ↔ b234–236）：先清调用者输出，只查启用槽，每槽计数从零初始化；遍历完成才发布最大值，空表或全禁用 `S_OK`／0。子查询失败即停，输出仍为零，不发布部分最大值；不同于 `GetType` 的失败不写。
- [x] `M13a:1603` `bool CMetaRenderTarget::HasEnabledDeviceIndex(IMILResourceCache::ValidIndex)`（a1602–1620 ↔ b224）：短路跳过禁用槽，只对启用子目标读取实现缓存索引；首次相等即返回 `true`，空表、全禁用或无匹配为 `false`。无 HRESULT 或输出参数，本定义不转译查询结果；虚调用目标是槽内子目标，不是直接调用聚合类自己的同名索引 getter。

### 调用边与候选边界（不另计方法）

- `desktoprt.cpp:1354–1369`：滚动决策先按当前显示数准备掩码，再读取并消费 `true` 槽；这是定长调用实例，不证明所有配置下该显示数总与聚合槽数一致。`desktoprt.cpp:1313–1320` 转发排队计数；首项输出的即时消费见 a1336–1352、a1396–1412。对 `HasEnabledDeviceIndex` 在原 `WpfGfx` 根按名称加左括号查找，仅见该定义及声明，不据此断言无间接调用。
- 当前在 `WpfGfxShape/Code` 按 `FindFirstEnabledRT|ReadEnabledDisplays|HasEnabledDeviceIndex|SetClearTypeHint|GetNumQueuedPresents|HWRasterRenderTarget|SWRasterRenderTarget` 搜索：两个首项／索引筛选原名未见；其余有叶目标邻近入口。[C7／C0](../../plans/m09-targets/mapping.md#L9-L18) 保留候选，不是聚合绑定。实际核读 `Core/Direct3D9SurfaceRenderTarget.cs:688–705,738–765,789–806`：固定报告硬件、保存一个提示、从单设备读缓存索引、按关联显示索引写至多一个 `true`、有效时在设备 guard 内查单设备排队数；均不是本批所见的多槽聚合。`Core/Direct3D9SoftwareIntermediateRenderTargetCreator.cs:96–148` 则取并释放当前显示集合、检查输出长度，最多标一个关联显示且成功后才复制。两种托管掩码入口不能替代原聚合槽表；本轮未沿 ABI 生产调用链证明对应关系，不以同名或未命中判对等或缺实现。

<a id="m13-ne02"></a>

- [ ] **M13-NE02（owner=M09／M13）**：六键 `source=SourceLocated`、`review=Reviewed`（有限原生静态）；`mapping=NeedsEvidence`、`finding=NeedsEvidence`（验收缺口，非确认缺陷）。另获授权后，从 C7 的生产 ABI 入口沿显示槽创建、状态发布和消费查聚合 owner，并核有效配置及双架构兼容验收。判据分别保留：空集首项不写、掩码逐槽覆盖、仅启用槽参与、硬件类型优先且失败不写、提示首败停且无回滚、队列首败停且输出 0、索引首个匹配即停；这些是待验合同，不是实测结果。[M13-NE01](m13-meta-target-lifetime.md#m13-ne01) 及 M11／M12 待证留原处。

本批不扩绘制分派、层操作、槽状态修改或生命周期复审；后继仅见[唯一串行登记](../../reviews/m01-av/index.md#m09-m13-layer-dispatch-next)。四格 `NotRun`（x86/x64 Managed、x86/x64 Native），`Stage3=GlobalLocked`；未关闭完整方法分母或正式门。
