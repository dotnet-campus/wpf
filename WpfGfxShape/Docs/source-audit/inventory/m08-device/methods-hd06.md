# HD06 资源与管理器：独立静态证据

<a id="hd06-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd06)。只读实核 `core/hw/d3dresource.cpp`（011:1–1492）和 `core/hw/d3dresource.h`（012:1–365）至 EOF。键 `M08-HDF<文件号>-L<名行>`；行列中的每一物理名行独立，状态为 `SourceLocated / Reviewed / Unmapped`。

## 011：38 体／38 键

| 名行 | 签名（组内简写） | 静态合同 |
|---|---|---|
| 38,60 | `CD3DResource::CD3DResource()`；`CD3DResource::~CD3DResource()` | 基池初始无 manager，置尺寸零、invalid、不可淘汰及空节点；析构断言 manager 已解绑。 |
| 75 | `void CD3DResource::Init(IMILPoolManager*,UINT)` | 保存尺寸（允许 0）、置有效、登记到具体管理器，后存基接口。 |
| 104,110 | `CD3DResourceManager& CD3DResource::Manager() const`；`CD3DDeviceLevel1& CD3DResource::Device() const` | 断言管理器存在并借引用；设备从管理器借。 |
| 129 | `void CD3DResource::DestroyAndRelease()` | 正引用/线程保护合同；尚有效才置 invalid 并通知，回调后原子减调用者的引用、零删对象，不走 unused 队列。 |
| 179,221 | `void CD3DResource::SetAsEvictable()`；`bool CD3DResource::DbgIsAssociatedWithDevice(const CD3DDeviceLevel1*) const` | 置可淘汰；已有上下文直接 Use，否则临时守卫进入与退出；DBG 查询只比较设备地址。 |
| 238 | `bool CD3DResourceManager::AreActiveResources()` | 四个活动链任一非空。 |
| 254 | `void CD3DResourceManager::RegisterResource(CD3DResource*)` | 不持引用；按可淘汰位进当前使用链并 Use 或进不可淘汰链；累加计量。 |
| 320,358 | `void CD3DResourceManager::AddToVideoMemoryUsage(UINT)`；`void CD3DResourceManager::SubtractFromVideoMemoryUsage(UINT)` | 加减本地总量，加时更新峰值；有媒体控制且非 SW 才原子增减共享计数，分别比较最大、最小。 |
| 392,427,458 | `CD3DResourceManager::CD3DResourceManager()`；`CD3DResourceManager::~CD3DResourceManager()`；`void CD3DResourceManager::Init(CD3DDeviceLevel1*)` | 初始化四链、释放队列和计量/深度；析构只断言已清理；Init 借设备作线程保护。 |
| 484,535 | `void CD3DResourceManager::UnusedNotification(CMILPoolResource*)`；`void CD3DResourceManager::UnusableNotification(CMILPoolResource*)` | 有效无引用对象原子推入释放链（`NEVER` 才可能立即清）；invalid 在保护下销毁，再清旧延迟批。 |
| 578 | `void CD3DResourceManager::DestroyAllResources()` | 有活动资源时清旧批、销毁可处理活动项，等待释放链深度等于预期，最后无延迟排空。 |
| 635,660 | `UINT CD3DResourceManager::DestroySomeActiveResources()`；`UINT CD3DResourceManager::DestroyListOfResources(LIST_ENTRY*)` | 按四链累加预期入释放链的数目；临时加引用后若仅 1 则还原为零并留给释放链，否则失效销毁后减引用，归零才删。 |
| 744,793 | `UINT CD3DResourceManager::DestroyListOfReleasedResources(SLIST_ENTRY*)`；`void CD3DResourceManager::DestroyResource(CD3DResource*)` | 链遍历先保存下一节点，再释放并删；单项先调用 `ReleaseD3DResources`，后清 manager、摘链、减计量。 |
| 866,938 | `void CD3DResourceManager::EndFrame()`；`UINT CD3DResourceManager::DestroyReleasedResourcesFromLastFrame()` | 常规帧末拼接本帧非使用链到历史链；step present 条件提前返回。旧延迟批先摘空再删，返回数量。 |
| 962 | `UINT CD3DResourceManager::DestroyResources(DestroyResourcesStyle)` | 原子摘取新释放链；WithDelay 且资源要求延迟才转入等待链，其余销毁删除并计数。 |
| 1011,1105 | `void CD3DResourceManager::ExitUseContext(UINT)`；`void CD3DResourceManager::Use(const CD3DResource&)` | 退出时从尾部移出当前深度连续段、保序转本帧未使用、减深度；Use 仅移动可淘汰且尚无活动深度的节点。 |
| 1142,1174 | `void CD3DResourceManager::InvalidateAndDestroyResource(CD3DResource*)`；`CD3DResource* CD3DResourceManager::GetUnusedResourceFromList(const LIST_ENTRY*,const LIST_ENTRY*) const` | 先清有效位再销毁；取节点时排除哨兵，且断言有效、可淘汰及未使用。 |
| 1201,1223 | `CD3DResource* CD3DResourceManager::FindLRUResourceInAPreviousFrame() const`；`CD3DResource* CD3DResourceManager::FindMRUResourceInCurrentFrame() const` | 分别取历史头、当前未使用尾。 |
| 1260 | `bool CD3DResourceManager::FreeSomeVideoMemory(HRESULT)` | 仅显存不足或 SW 内存不足才回收；旧批→WithDelay 新批→旧批，再历史 LRU／本帧 MRU。若遇竞争下刚归零项，还原引用、短等并返回可重试，不声称已实际释放。 |
| 1361,1374 | `CD3DUseContextGuard::CD3DUseContextGuard(CD3DDeviceLevel1&)`；`CD3DUseContextGuard::~CD3DUseContextGuard()` | 借设备，进入后保存深度，析构原样传回退出。 |
| 1389,1415 | `static bool DbgFindEntryInList(const LIST_ENTRY*,const LIST_ENTRY*)`；`bool CD3DResourceManager::DbgResourceIsActive(const CD3DResource*)` | 分别沿链按节点地址找、对四活动链作或。 |
| 1446,1465 | `void CD3DResourceManager::DbgAssertThreadProtection() const`；`void CD3DResourceManager::DbgAssertPrevFrameListSorted()` | 断言设备保护；历史可淘汰链须已使用过、帧序非降、当前不用。 |

## 012：7 体／7 键

| 名行 | 完整限定签名 | 静态合同 |
|---|---|---|
| 85,90 | `bool CD3DResource::IsEvictable() const`；`bool CD3DResource::RequiresDelayedRelease() const` | 前者返回旗标；后者为虚方法默认 false。 |
| 201,233,241 | `CD3DDeviceLevel1& CD3DResourceManager::Device() const`；`UINT CD3DResourceManager::EnterUseContext()`；`bool CD3DResourceManager::IsInAUseContext() const` | 借设备，前增深度，判断正深度。 |
| 343,358 | `UINT CD3DResource::GetResourceSize() const`；`bool CD3DResource::IsValid() const` | 读估算尺寸、有效位；80/81 配对声明不重计。 |

## 条件、支持与候选

完整条件体为 011:221（DBG）和 1389/1415/1446/1465（DBG_ANALYSIS），均无替代体。011:21–25 的 `AssertThreadProtection` 两宏分支仅转发断言或为空；`NEVER` 511–520 包内部立即清理片段，不据名称推断有效值。其余内部 `DBG`/`DBG_ANALYSIS` 支持位：42–44、263–265、280–282、304–306、405–411、415–417、445–447、643–646、802–818、846–852、915–922、1042–1063、1113–1115、1291–1293；868–875 为 `DBG_STEP_RENDERING` 的帧末跳过。012:138–140、298–315 条件成员和声明与实现分记；`DBG` 消费 `DBG_ANALYSIS` 定义的有效配置组合不推断。

012:80–136、181–272、300–304、321–322 为声明或上表列出的头内定义入口；`GetPerfMeterTag`（PERFMETER 131）、`ReleaseD3DResources`（136）为纯虚声明，270–272 `TryReleaseNonResidentVideoMemoryResourcesInList` 本组无体、原生根只命中声明。其余外定义声明回配 011；012:53–54、70 是前置／友元，链指针、枚举、计数、阈值都是数据。

012:163–165 `DEFINE_RESOURCE_REF_COUNT_BASE` 提供两体的宏模板，转发基资源 AddRef/Release，本组无实例；HD02:004:37 等使用点归使用文件。`CMILPoolResource` 池生命周期保持原 owner；`d3ddevice.h:191` 的作用域宏由 011:203 消费，守卫体已在 011 计入。不另计 `MtDefine`（011:19）、MtAdd、`CONTAINING_RECORD`、`MIL_FORCEINLINE`、SAL 或 warning pragmas；无显式模板实例。项目 72、PCH 011:14、`hw.h` 21 为文本纳入；H15/H17 只回关联，不迁键。

候选 `Code/WpfGfxShape/Core/Direct3D9Resource.cs:9–19,49–74` 的构造及 `SetAsEvictable()` 对照登记和作用域，但有效位时序与析构/引用协议不等同；`Direct3D9ResourceManager.cs:324–356,366–400` 的 `FreeSomeVideoMemory(int,bool)`、LRU/MRU 选择、旧批释放有相同高层顺序，改用托管列表与有效性检查，不见竞态归零等待分支；`Direct3D9Device.cs:1583,1590` 仅定位旧批消费。均为静态候选边，不证明绑定或等价。

组内显式体位差集为空，38＋7＝**45 键**，其中 5 个完整条件体，宏模板另列。候选映射、有效宏、外部池/派生回调生产绑定、验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
