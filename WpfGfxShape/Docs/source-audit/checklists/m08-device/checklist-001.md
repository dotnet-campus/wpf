# M08 组页001

[模块索引](index.md) · [规则](../rules.md) · [原queue](../../plans/m08-device/queue-001.md) · [物理路径001](../../inventory/m08-device/files-001.md) · [下一页](checklist-002.md)

21组/37文件；创建基线全部 PendingExpansion，方法 Unknown / MethodInventoryIncomplete，NotReviewed；当前局部交付见各组。三个子门按规则执行：完整签名/定义行/条件/原methodId及共享去重；逐签名有限审查及支持/映射处置；证据状态同步回读。零方法须证据，无法解析保持NeedsEvidence；Unmapped不得跳审或凭同名缺失判缺实现。不预造空review。

规范方法键对账的已转范围见[模块方法键账](index.md#m08-method-keys-local)；下列原签名、支持与正式子门沿用原状态。

<a id="h01-task"></a>

- [ ] M08-S2-H01 — H01a/H01b；[queue H01](../../plans/m08-device/queue-001.md#L12)；仍 PendingExpansion / MethodInventoryIncomplete。[B01](methods-h01.md#h01-source-lifetime)／[B02](methods-h01.md#h01-valid-area)／[B03](methods-h01.md#h01-lock) 累计静态 Reviewed 24 项；[待证与类余项](methods-h01.md#h01-class-remainder)；[模块权威账](index.md#h01-local)。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] M08-S2-H02 — H02a/H02b；[queue H02](../../plans/m08-device/queue-001.md#L13)；仍 PendingExpansion / MethodInventoryIncomplete。[B01 创建首片](#h02-b01)／[B02 纹理格式能力](#h02-b02)／[B03 多重采样能力与回退](#h02-b03)／[B04 渲染目标格式检查](#h02-b04)／[B05 基本能力与状态自检](#h02-b05)／[B06 创建期驱动兼容政策](#h02-b06)／[B07 场景生命周期](#h02-b07)／[B08 渲染目标绑定](#h02-b08)／[B09 深度模板绑定与解绑](#h02-b09)／[B10 当前视口／矩形裁剪](#h02-b10)／[B11 3D 变换提交](#h02-b11)／[B12 清屏状态提交](#h02-b12)／[B13 纹理绑定、采样器与阶段状态提交](#h02-b13)／[B14 效果管线着色器对象取得、绑定与回收](#h02-b14)／[B15 浮点格式能力与 Blur 选型](#h02-b15)／[B16 着色器常量与相邻采样提交](#h02-b16)／[B17 已绑定流的三角图元提交](#h02-b17)／[B18 普通 UP 三角图元提交](#h02-b18)／[B19 大图元切分与分批提交](#h02-b19)／[B20 整面纹理复制](#h02-b20)／[B21 表面矩形复制与缩放](#h02-b21)／[B22 系统内存上传](#h02-b22)／[B23 通用纹理创建与兼容路径](#h02-b23)／[B24 系统内存像素引用创建](#h02-b24)／[B25 渲染目标表面创建与资源登记](#h02-b25)／[B26 渲染目标读回提交](#h02-b26)／[B27 附加交换链创建](#h02-b27)／[B28 取得已有交换链](#h02-b28)／[B29 一次呈现与失败传播](#h02-b29)／[B35 普通图形入口保护](#h02-b35)／[B36 顶点／索引缓冲创建](#h02-b36)／[B37 状态块创建与资源管理器借用](#h02-b37)／[B38 深度缓冲创建与同次表面交接](#h02-b38)／[B39 纹理矩形与同次扇形提交](#h02-b39)／[B40 资源使用、借用与释放](#h02-b40)／[B41 媒体设备与帧交接](#h02-b41)／[B46 三个条件诊断](#h02-b46)／[B47 profile 消费与设备对象交接](methods-device-shader-profile-resource.md#h02-b47)；[模块权威账](index.md#h02-local)。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 按同一合同划批、逐签名只读审查，完整状态链一批一次结转；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] M08-S2-H03 — H03a/H03b；[queue H03](../../plans/m08-device/queue-001.md#L14)；PendingExpansion / MethodInventoryIncomplete。[硬件关停交接](#h03-shutdown-handoff)／[管理器调用者租期与末次归还](#h03-manager-caller-lifetime)／[管理器创建与管理锁生命周期](#h03-manager-initialization)／[D3D 引用取得、交接与失败清理](#h03-d3d-reference-loading)／[显示变化与引用交接](#h03-display-change-handoff)／[设备池失效与适配器监听](#h03-device-pool-adapter-listeners)／[可用设备匹配、复用与归还](#h03-available-device-match)／[设备取得与呈现参数交接](#h03-device-acquisition)／[新建设备与创建引用交付](#h03-new-device-creation)／[普通软件设备取得与单例引用交接](#h03-software-device-handoff)／[窗口化硬件设备可用性判断](#h03-windowed-hw-device-existence)／[窗口化目标格式选择与显示格式检查](#h03-format-helpers)；[模块权威账](index.md#h03-format-helpers-next)。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 按同一合同划批、逐签名只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="h03-shutdown-handoff"></a>**硬件关停交接 · 接收侧及共享判据**（[调用侧](checklist-002.md#h47-shutdown-handoff) · [模块主账](index.md#m08-shutdown-handoff-next)）：
    - [x] H03a `void CD3DDeviceManager::Delete()`（`d3ddevicemanager.cpp:75–93`）— 静态 Reviewed 1。操作的是文件静态寿命的全局实例 `g_D3DDeviceManager`（a:37）而非删除实例，无返回值或出参。加载位为真：按顺序释放并清空 `m_pID3D`、`m_pDisplaySet`，再置 `m_fD3DLoaded = false`；加载位为假：仅断言这两个槽为空，不另作释放或改写。两路汇合后都处理 `m_pNextDisplaySet`，不要求已加载，再返回。H03b `D3DDeviceManager.h:47` 是配对声明，计 0。
    - **同形共享静态判据（两物理定义共用，不另计）：** `shared/util/UtilLib/UtilMisc.h:67` 的 `ReleaseInterface` 对非空槽调用一次 `Release()` 后置空，空槽不动作；用同一规则判读三个槽，区分真分支、假分支的空槽前提以及两路共有的待切换显示集收尾。可证到管理器所持引用归还和加载位，不推断所指对象必然销毁，也不把断言当运行时清理或把 `Delete` 当析构／设备池遍历。
    - **边界与待证：** H02 的[设备析构](#h02-b14)、[不可用状态](#h02-b34)、[资源释放与交接](#h02-b40)只回链，净增 0。宏、配对声明、原生调用边不计；管理器建立、调用者租期、显示切换、设备池及析构余项未在本包审查。E1：在 `WpfGfxShape/Code` 限定搜索 `HwShutdown`／`CD3DDeviceManager` 无同名命中；`Abi/HardwareRenderTargetExports.cs:111–121` 只见目标后端实例清理，不能据此认定全局 detach 对应或缺实现。后续需核实际关停入口、归还次序及可观察状态。E2：宏／断言的实际配置、x86/x64 绑定仍待证。正式门不动，四格 NotRun，Stage3=GlobalLocked。
  - <a id="h03-manager-caller-lifetime"></a>**管理器调用者租期与末次归还**（[模块权威账](index.md#h03-manager-caller-lifetime-next) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)）：
    - [x] H03a `CD3DDeviceManager *CD3DDeviceManager::Get()`（`d3ddevicemanager.cpp:105–109`；H03b `D3DDeviceManager.h:49` 为静态声明）— 无参数、无失败返回分支；先 `IncCallers` 再交出全局实例地址（a:37）。这是调用者租期，不是新建对象或 COM `AddRef`；调用方负责配对 `Release`，管理锁不随指针交出。
    - [x] H03a `void CD3DDeviceManager::Release()`（a:120–123；b:50 为静态声明）— 无参数、返回值或 HRESULT，仅对同一实例调用 `DecCallers`；不销毁管理器本体。
    - [x] H03a `void CD3DDeviceManager::IncCallers()`（a:368–373；b:114 为私有声明）— 在 `m_csManagement` 的作用域锁内将 `m_cCallers` 加一，无加载、分配或错误返回；离开作用域解锁。
    - [x] H03a `void CD3DDeviceManager::DecCallers()`（a:384–417；b:115 为私有声明）— 同锁内对正计数做断言并减一；仍非零不清理。归零时断言列表为空且无 SW 设备（受管设备也占调用者份额），不是遍历或回收设备。已加载且 `m_pID3D` 非空：先归还并清空 `m_pNullRefDevice`，调用 `CD3DRegistryDatabase::Cleanup`，再归还并清空 `m_pID3D`；已加载但 `m_pID3D` 为空则跳过这三步。两个已加载分支均归还并清空 `m_pDisplaySet`，再清加载位；未加载则不走此段。归零的所有分支都归还并清空 `m_pNextDisplaySet`，再断言 D3D 和当前显示集槽已空；清理在解锁前完成。断言是合同前提或不变量，不是错误返回或运行时补救。
    - **共享证据与去重：** `Locks.h:90–106,128–148` 核作用域进入／退出；`ReleaseInterface` 沿用[关停共享判据](#h03-shutdown-handoff)，不推断引用所指对象必然销毁。`d3dregistry.cpp:321–330` 仅作直接边：释放计数存储并复位初始化状态。`core/api/api_factory.cpp:106–129` 见工厂构造／析构配对，即使不保存返回指针也占租期；同文件失败清理（86–96）只作调用侧边界。H03b 四处声明、共享助手、调用边及既审 `Delete` 均不重计。只核锁已初始化、调用者正确配对的正常合同；不展开创建初始化、设备池、显示切换、析构或注册表政策。
    - **待证（M08/H03，未运行）：** E1 在 `WpfGfxShape/Code` 限定搜索 `CD3DDeviceManager`／`IncCallers`／`DecCallers` 无命中；不能据此判缺实现或等价。下一次取证沿实际工厂／硬件目标建立和清理定位生产租期边，核非末次归还不清理、末次归还的顺序与空槽／加载位。E2 待核生产锁及断言配置、x86/x64 原生／托管绑定；四格 NotRun，正式门不动，Stage3=GlobalLocked。
  - <a id="h03-manager-initialization"></a>**管理器创建与管理锁生命周期**（[模块权威账](index.md#h03-manager-initialization-next) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：
    - [x] H03a `HRESULT CD3DDeviceManager::Create()`（a:48–64；b:46 `static __checkReturn`）— 对既有静态对象操作（a:37），不分配管理器、不返回指针。断言管理锁无效且 D3D 未加载；实际初始化及失败由 `Init` 经 `IFC`／`RRETURN` 返回，无出参、无额外回滚。
    - [x] H03a `HRESULT CD3DDeviceManager::Init()`（a:219–241；b:108 私有声明）— 先拒绝 D3D 已加载，再拒绝管理锁已有效，两者均返回 `E_UNEXPECTED`，不触及锁初始化。其余调用 `m_csManagement.Init()`；正常为 `S_OK` 且锁有效，失败 HRESULT 沿原链返回，不加载 D3D 或重置业务状态。出口断言为锁有效或调用失败，不把断言当错误处理。
    - [x] H03a `CD3DDeviceManager::CD3DDeviceManager()`（a:152–165；b:57）— 调用者计数与首个不可用索引置零，D3D、当前／待切换显示集、NullRef／SW 设备槽置空，加载位清零；`#if DBG` 另清创建设备诊断位。管理锁成员初始无效；构造不等于 `Create`，没有 HRESULT。
    - [x] H03a `CD3DDeviceManager::~CD3DDeviceManager()`（a:176–208；b:58）— 管理器本体终结，无 HRESULT。`#if DBG` 核未创建设备、设备列表为空及首个不可用索引为零；同分支还含按列表项断言设备非空且引用数为零并删除的循环，正常空表不执行循环，非 DBG 无此段。已加载才归还 NullRef／SW／D3D 引用，两显示集不依赖加载位；这些 `ReleaseInterfaceNoNULL` 调用不清槽，也不证明对象必然销毁。最后显式 `DeInit`，锁成员随后析构时再次进入 `DeInit`，已无效则不重复删除原生锁。仅记析构内直接清理，不展开设备池或异常终结。
    - **共享边与去重：** `Locks.h:52–88,114–117`：初始无效；Win32 临界区初始化成功才置有效位，失败由 `IFCW32` 映射为失败 HRESULT；仅有效时删除并清标志。宏见 `instrumentationapi.h:242–243,707–742`；`UtilMisc.h:67,71` 区分既审 `Delete` 使用的清槽助手与析构的 `ReleaseInterfaceNoNULL`；`Delete` 及租期四签名只回链。`milcoredllentry.cpp:94–96` → `hwinit.cpp:34–43` → `Create` 仅作原调用边；启动调用侧见 [H47 原组签名](checklist-002.md#h47-startup-review)，本 H03 组 `Create`／`Init` 维持既有结转。配对声明、直接边和共享助手不重计；本片未见原独立 methodId，保留 H03a/H03b 与限定签名，不新造 ID。D3D 引用加载、设备池、显示切换未领取。
    - **待证（M08/H03，未运行）：** E1 限 `WpfGfxShape/Code` 搜索 `CD3DDeviceManager`／`HwStartup`／`InitializeD3DReferences`／`InitializeCriticalSectionAndSpinCount` 无命中，不据此判缺实现。后续沿实际图形启动／终结入口定位生产对应，分别核初始化前后锁有效位、失败传播及仅在锁有效时归还；不把设备创建或 `Delete` 当锁初始化／销毁。E2 待核 `DBG`、断言／仪器宏实际配置和 x86/x64 绑定。四格 NotRun，正式门不动，Stage3=GlobalLocked。
  - <a id="h03-d3d-reference-loading"></a>**D3D 引用取得、交接与失败清理**（[模块权威账](index.md#h03-d3d-reference-loading-next) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：
    - [x] H03a `HRESULT CD3DDeviceManager::InitializeD3DReferences(__in_ecount_opt(1) CDisplaySet const *pGivenDisplaySet)`（a:429–524；b:110–112 为私有配对声明）— 无出参。先取得最新显示集的一份引用；若提供的非空显示集与所取对象身份不同，返回 `WGXERR_DISPLAYSTATEINVALID`，不以最新集替代调用方指定集。再向所取显示集借 `IDirect3D9`（不加引用），传播其初始化 HRESULT。非空、调用者计数为正、未加载则设备表为空是断言，不是运行时拒绝分支。
    - **成功交接（a:473–519）：** D3D 指针不同走新绑定，旧 D3D／当前显示集槽为空是断言。注册表数据库初始化成功后，才存入 D3D 指针并 `AddRef`、置加载位、转移显示集引用并清本地槽。指针相同时只断言已加载且当前显示集同一对象，不重复 `AddRef` 或转移；本地多取的一份引用在出口归还。两条成功路径均释放并清空待切换显示集槽，结束其临时模块保活责任，不推断对象或模块立即销毁。
    - **失败清理（a:439–490,521–524）：** 最新显示集获取失败、指定集过期、借 D3D 的初始化 HRESULT 失败、注册表数据库初始化失败均经 `IFC` 跳到同一出口，`RRETURN` 返回该 HRESULT。本地显示集非空时归还；借用 D3D 不 `Release`。失败跳过本函数的新绑定写入以及待切换槽的成功收尾，不是全局回滚：取最新集的调用本身可能已经发出显示切换通知。`ReleaseInterfaceNoNULL` 不清槽，和成功路径用于成员槽的 `ReleaseInterface` 区分（`UtilMisc.h:67,71`；`instrumentationapi.h:707–742` 为 `IFC` 静态判据）。
    - **直接取得、交接与拆除边（不重计）：** M11 `core/common/display.cpp:398–419,519–567` 把持有的最新集引用转到出参；若替换旧集，先退出显示管理锁，再通知并归还旧集。a:133–139 是通知转发；a:572–601 仅证旧集命中后的 D3D／注册表拆除、当前集归还及待切换集保活，不在此审通知或设备失效本体，也不把它当本函数失败出口。`display.cpp:1108–1116` 返回显示集保存的 D3D 指针及初始化 HRESULT，无 `AddRef`。`d3dregistry.cpp:203–218,299–311` 证初始化状态取决于 HRESULT，失败清错误计数存储、退出关闭已开键；根键不可打开在该助手内回退为成功（:266–273），不能据此判本函数失败。三处 H03 直调都在管理锁作用域：`GetSWDevice` 仅 D3D 槽为空时传 `NULL`（a:263–279）；`DoesWindowedHwDeviceExist` 传 `NULL`，该调用失败时返回 `false`（a:718–744）；`GetD3DDeviceAndPresentParams` 传目标所属显示集或 SW 无目标时传 `NULL`，非 SW 无目标在调用前被拒绝（a:910–940）。这些入口各有独立职责，均不作为本包新签名；既审 `Delete`／租期只回链。此包净增 H03a 1、H03b 0；未定位独立原 methodId，不新造。
    - **E1/E2 待证：** `WpfGfxShape/Code` 限定检索及回读定位到候选 `Direct3D9DeviceManager.InitializeDisplaySet`（`Core/Direct3D9DeviceManager.cs:238,313,554–573`）：有对象身份校验、异常 HRESULT 和待切换托管槽清零，但该方法体无对应的 D3D `AddRef` 或新绑定时注册表初始化。`Core/Direct3D9Objects.cs:248–288` 的通用工厂注入最新集提供者并在构造管理器前建立数据库；`Abi/HardwareRenderTargetExports.cs:140` 所见硬件目标路径走另一工厂，不能据同名候选证明生产走通用注入链或整体等价。E1 需核生产选择路径、D3D／显示集实际所有权与失败路径（尤其有无提前写槽、待切换引用是否保留）；E2 需核断言／宏实际配置及 x86/x64 原生／托管绑定。未运行，四格 NotRun；原组与正式父门未勾，Stage3=GlobalLocked。

  - <a id="h03-display-change-handoff"></a>**显示变化通知与当前／待切换显示集引用交接**（[模块权威账](index.md#h03-display-change-handoff-next)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：
    - [x] H03a `void CD3DDeviceManager::NotifyDisplayChange(__in_ecount(1) CDisplaySet const * pOldDisplaySet, __in_ecount(1) CDisplaySet const * pNewDisplaySet)`（a:133–139；b:52–55 为静态配对声明）— 向全局管理器原样转发两指针，不另取或归还引用，无出参或 HRESULT。M11 `core/common/display.cpp:519–567` 仅作调用边：替换后将新集引用移交出参，退出显示管理锁后通知，通知返回才归还本地持有的旧集引用。
    - [x] H03a `void CD3DDeviceManager::HandleDisplayChange(__in_ecount(1) CDisplaySet const * pOldDisplaySet, __in_ecount(1) CDisplaySet const * pNewDisplaySet)`（a:537–603；b:117–120 为私有配对声明）— 管理锁覆盖整次处理；旧集身份与 `m_pDisplaySet` 不同则无槽位改写或失效调用。命中后先逐个调用可用硬件前缀尾项的失效入口（已有设备作用域保护），再调用非空软件设备的失效入口；DBG 仅断言可用边界每轮减一，不把断言当作更新。此处只记调用顺序，不审设备池迁移或监听回调。
    - **同次引用交接（a:572–603）：** 已加载且 D3D 槽非空才先清理注册表数据库，再 `Release` 并置空 D3D 槽；未加载只断言 D3D 槽为空。整个处理不写加载位。命中分支末尾归还并清空当前显示集槽，再替换待切换槽以保留新集的模块保活引用：`shared/util/UtilLib/UtilMisc.h:67,69` 证旧待切换槽非空则先 `Release`，随后写新值并对非空新值 `AddRef`。不推断所指对象立即销毁；已入账的 [InitializeD3DReferences](#h03-d3d-reference-loading) 仅回链其成功后归还待切换引用的边，不重计。
    - **E1/E2 待证与结转范围：** `WpfGfxShape/Code/WpfGfxShape/Core/Direct3D9DeviceManager.cs:428–458` 为候选：先在锁内独立比对并可能更新 `_latestDisplaySet`，命中 `_displaySet` 才清当前槽、写待切换槽；另一次取锁取可用设备快照，再在管理锁作用域外调用失效。候选方法体未显式执行这里的 D3D `Release` 或数据库清理；E1 待核实际生产调用路由、所有权和顺序，不能据候选名判等价或缺实现。E2 待核 DBG／宏实际配置及四格绑定。仅两个 H03a 定义净增 2，H03b 声明、宏、M11/H02/H47 与已审 H03 边均净增 0；未定位独立原 methodId，不新造。原组仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不动、四格 NotRun、Stage3=GlobalLocked。

  - <a id="h03-device-pool-adapter-listeners"></a>**设备池失效／适配器监听**（[模块权威账](index.md#h03-device-pool-adapter-listeners-next)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：
    - [x] H03a `void CD3DDeviceManager::UnusableNotification(__inout_ecount(1) CMILPoolResource *pUnusable)`（a:1206 起）— 断言已加载，在管理锁内只扫描可用硬件前缀；命中先通知失效，再递减边界，必要时交换末个可用项，把失效项移入后缀，仍保留追踪。未命中不迁移、不发通知；DBG 仅在非创建期且非软件设备时查失效后缀并断言，不作运行时补救。
    - [x] H03a `void CD3DDeviceManager::UnusedNotification(__inout_ecount(1) CMILPoolResource *pUnused)`（a:1093 起）— 未加载不处理；加载后在管理锁内复核。软件槽同一设备且引用为零时删除、清槽，再 `DecCallers`，不通知适配器；否则查整个硬件表，未命中或命中但引用非零不删除。硬件零引用命中先补发失效，再删除；原位在可用前缀时递减边界，以末可用项填原位、表尾填新边界，否则直接以表尾填原位；缩减计数，空表收缩，再归还调用者租期。设备销毁先于可能卸载 D3D 的租期归还。
    - [x] H03a `void CD3DDeviceManager::NotifyDeviceLost(D3DDeviceInformation &info)`（a:1858 起）— 按条目而非按适配器全局去重；仅当 `fIsDeviceLost` 为假，先置真，再按表顺序以该条目适配器序号和 `false` 同步调用监听。自身不取锁；本包两个调用点均持管理锁。重复调用不再派发。
    - [x] H03a `HRESULT CD3DDeviceManager::AddAdapterStatusListener(__in IAdapterStatusListener *pListener)`（a:1816 起）— 管理锁内把指针交给监听表 `Add`，原样传回结果；此入口不补发当前状态。
    - [x] H03a `void CD3DDeviceManager::RemoveAdapterStatusListener(__in IAdapterStatusListener *pListener)`（a:1834 起）— 管理锁内调用监听表 `Remove`；无返回值，不发状态通知。
    - **边界与去重：** `GetD3DDeviceAndPresentParams` 在管理锁内调用 `CreateNewDevice`（a:887–1073）；后者仅记恢复通知边（a:1692 起）：原生设备创建成功分支以适配器序号和 `true` 同步派发，早于 Level1 包装建立，不能等同整个创建成功。接收侧 `InteropDeviceBitmap.cpp:367–374,435–443,489–515` 仅证位图锁初始化后注册、析构先解绑、回调取位图锁再按适配器筛选。H02 `MarkUnusable`、H03 [显示变化](#h03-display-change-handoff)／[末次归还](#h03-manager-caller-lifetime)及 H03b 配对声明（b:70–81,165）均只作边界，净增 0；不领取设备创建或位图本体。本包仅五条 H03a 定义，不新造 methodId。
    - **待证（未运行）：** E1 托管候选 `Core/Direct3D9DeviceManager.cs:89–129,920–986` 用两个列表迁移，以设备对象去重；管理器监听在锁内派发，公共互操作监听取快照入队，最外层管理锁退出后派发。`Abi/InteropDeviceBitmapExports.cs:91–136` 可见注册／解绑接缝。仍待核实际生产路由、监听生命周期与通知相对迁移、销毁和恢复的可观察顺序；不据候选判等价或缺实现。E2 待核 DBG 实际配置和 x86/x64 绑定。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不动、四格 NotRun、Stage3=GlobalLocked。

  - <a id="h03-available-device-match"></a>**可用设备匹配、复用与引用归还**（[模块权威账](index.md#h03-available-device-match-next)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：

    | 静态勾证／直接边 | 可证行为与所有权 |
    | --- | --- |
    | ☑ H03a `HRESULT CD3DDeviceManager::FindDeviceMatch(__inout_ecount(1) D3DDeviceCreationParameters *pCreateParams, UINT uStartIndex, UINT uLimitPlusOne, __deref_opt_out_ecount(1) CD3DDeviceLevel1 **ppDeviceLevel1) const`（a:761–819；b:141–146 声明） | 按给定半开区间取首个匹配。先比设备类型；SW 同类型即匹配，其他类型还要求适配器序号相同、行为位除 `D3DCREATE_DISABLE_DRIVER_MANAGEMENT_EX` 外相同。不比较焦点窗口或呈现参数。命中返回 `S_OK`；仅非空出参才 `AddRef` 一次、写设备槽并复制条目完整行为位。空出参命中只报存在；空区间或未命中返回 `E_FAIL`，不写出参或行为位。自身不取管理锁。 |
    | ☑ H03a `HRESULT CD3DDeviceManager::GetAvailableDevice(__inout_ecount(1) D3DDeviceCreationParameters *pCreateParams, __deref_out_ecount(1) CD3DDeviceLevel1 **ppDeviceLevel1) const`（a:835–871；b:148–151 声明） | 先查 `[0, m_iFirstUnusable)`，原样返回该次 HRESULT。仅 `#if DBG` 且前缀未命中才查 `[m_iFirstUnusable, count)`；后缀命中会先经匹配器取引用、覆盖行为位，再 `ReleaseInterface` 归还临时引用、清空出参并记录警告，**不还原行为位，也不把原失败改为成功**。非 DBG 的普通未命中不写出参；调用者预置空，不是本函数清槽。自身不取管理锁。 |
    | 存在性边（a:713–745；`InteropDeviceBitmap.cpp:731–748,808–815`） | `DoesWindowedHwDeviceExist` 持管理锁，在 D3D 初始化及默认桌面窗口 HAL 参数就绪后，以空出参查可用前缀；失败返回 `false`，不借设备。位图只在探查成功后另调取得入口；两次调用不是同一次持锁，不能把探查当成复用或不创建的保证。位图清理先归还实际取得的设备引用，再归还管理器租期，之后报告状态。 |
    | 复用与归还边（a:912–916,1014–1077；`d3ddevice.h:86–93`，`core/common/ResourcePool.cpp:43–73`） | 取得入口先清设备出参，再持管理锁查找；命中沿用匹配器交付的引用及行为位，无新建设备调用；未命中先合成呈现参数，再进入 `CreateNewDevice`。收尾若发现显示集状态已变，归还非空设备出参并清槽，以 `WGXERR_DISPLAYSTATEINVALID` 覆盖此前结果；否则不在此收回成功引用。`ReleaseInterface` 沿用[共享判据](#h03-shutdown-handoff)；受管设备外部引用降到零时经池资源通知[已审 `UnusedNotification`](#h03-device-pool-adapter-listeners)，不能把每次归还等同销毁。 |

    - **E1/E2 待证（未运行）：** 在 `WpfGfxShape/Code` 限定搜索原入口及行为位，定位 `Core/Direct3D9DeviceManager.cs:342–399,893–916`：候选在锁内查可用列表、返回对象或 `null`，取得入口写回实际行为位；候选存在性入口另行比对，所读体未见原生显式引用交接或 DBG 后缀探查。待核生产调用路由、等价所有权和显示变化退出；验收分别核空出参探查无借用、命中只交付一次引用、未命中不交付、DBG 后缀命中保留失败、归还临时引用且保留覆盖后的行为位。E2 待核 DBG 实际配置与 x86/x64 绑定，不据候选判等价或缺实现。
    - **去重与门：** 只计表首两条 H03a 定义；H03b 声明、存在性／取得边、位图、池资源、共享宏和既审失效／归还定义均净增 0，不新造 methodId。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不动、四格 NotRun、Stage3=GlobalLocked。

  - <a id="h03-device-acquisition"></a>**设备取得与呈现参数交接**（[模块权威账](index.md#h03-device-acquisition-next) · [动态索引](../../reviews/m01-av/index.md#h03-device-acquisition-next)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：

    | 静态勾证／直接边 | 正常图形合同、失败与所有权 |
    | --- | --- |
    | ☑ H03a `HRESULT CD3DDeviceManager::GetD3DDeviceAndPresentParams(__in_opt HWND hwnd, MilRTInitialization::Flags dwFlags, __in_ecount_opt(1) CDisplay const *pDisplay, D3DDEVTYPE type, __deref_out_ecount(1) CD3DDeviceLevel1 **ppDeviceLevel1, __out_ecount_opt(1) D3DPRESENT_PARAMETERS *pPresentParams, __out_ecount_opt(1) UINT *pAdapterOrdinalInGroup)`（a:886–1078；b:60–68 声明） · 输入 | 调用者租期是断言前提；先清必需设备槽，再取管理锁，覆盖选择、取得和 Cleanup。目标存在则取其索引及所属显示集；无目标仅 SW 可走适配器 0、传空显示集，否则以 `WGXERR_INVALIDPARAMETER` 走 Cleanup，不调用初始化。其余路径调用[已审 D3D 引用初始化](#h03-d3d-reference-loading)。HAL 在索引越界或适配器被禁用时走 `WGXERR_NO_HARDWARE_DEVICE`，注册表查询本身失败则传播；SW 先确保当前显示集注册光栅器。随后合成创建参数、分配模式数组并读取模式，这些步骤失败均跳到 Cleanup（a:910–1008）。 |
    | 同一入口 · 复用／创建与退出（a:1014–1078；不另计） | 先取[可用设备](#h03-available-device-match)，再合成呈现参数，两条分支都执行；缺省呈现出参使用局部栈对象，不对外返回。命中保留取得的一个引用和匹配器写回的行为位，不创建；查找失败才用同一创建参数、呈现结构和模式数组调用 `CreateNewDevice`，由创建结果替换查找结果。组内序号仅在主流程走通后写回可选槽。早退不写尚未到达的可选出参；进入创建后才失败，呈现参数已写、序号未写，不能假定呈现结构回滚。共同 Cleanup 不论原结果，若当前显示集存在且已变，按[共享判据](#h03-shutdown-handoff)归还非空设备并清槽，强制返回 `WGXERR_DISPLAYSTATEINVALID`，不回滚已写可选出参；否则保留主流程 HRESULT 和成功引用。 |
    | ☑ H03a `HRESULT CD3DDeviceManager::ComposeCreateParameters(__in_opt HWND hwnd, MilRTInitialization::Flags dwFlags, UINT uAdapter, D3DDEVTYPE type, __out_ecount(1) D3DDeviceCreationParameters *pD3DCreateParams) const`（a:1293–1422；b:122–128 声明） | 非空无效窗口给 Win32 转换的 `ERROR_INVALID_WINDOW_HANDLE`；能力查询失败传播，两者均早于写参数。成功填适配器、设备类型、焦点窗口和 RT 标志，固定单适配器组（主序号为输入、组内 0、数量 1）。基线行为位为 `DISABLE_DRIVER_MANAGEMENT_EX` 与 `FPU_PRESERVE`；共享能力加 `SCREENSAVER` 与 `DISABLE_PSGP_THREADING`，未指定单线程才加 `MULTITHREADED`；仅 `#if DBG` 且统计 tag 开启加 `DISABLE_DRIVER_MANAGEMENT`。支持硬件变换且非 SW 用硬件顶点处理，满足 pure 能力且未被 tag 禁用再加 `PUREDEVICE`；否则用软件顶点处理。 |
    | ☑ H03a `HRESULT CD3DDeviceManager::GetDisplayMode(__inout_ecount(1) D3DDeviceCreationParameters *pCreateParams, __out_xcount_full(pCreateParams->NumberOfAdaptersInGroup) D3DDISPLAYMODEEX *rgDisplayModes) const`（a:677–700；b:136–139 声明） | 断言非适配器组设备且组大小为 1；按创建参数的适配器从当前显示集取模式，再校验第 0 项显示格式与目标格式的窗口模式兼容性。任一步失败即传播；格式校验失败时模式可能已写，入口不继续复用或创建。可见体不改创建参数，不转移引用。 |
    | ☑ H03a `void CD3DDeviceManager::ComposePresentParameters(__in_ecount(1) D3DDISPLAYMODEEX const &displayMode, __in_ecount(1) D3DDeviceCreationParameters const &CreateParams, __out_ecount(1) D3DPRESENT_PARAMETERS *pD3DPresentParams)`（a:1434–1499；b:130–134 静态声明） | 不读取模式形参，也不从已有交换链读回。写窗口模式、1×1 单后缓冲、0 刷新率、无多采样及自动深度模板，窗口取焦点窗口。保留内容或步进渲染 tag 选 COPY，否则 DISCARD；未禁用显示裁剪则加 DEVICECLIP，非 HAL 呈现选项则加 LOCKABLE_BACKBUFFER；按立即标志选 IMMEDIATE，否则 ONE。无 HRESULT 或引用交接。 |
    | 直接边（不计） | a:614–665 的自由函数只作本包边证：目标需目标 alpha 选 A8R8G8B8，否则 X8R8G8B8；模式校验以同一选择调用窗口模式 `CheckDeviceType`。创建只核接口接缝（b:153–164；a:1527–1549,1604–1630,1640–1672,1765–1802）：呈现结构为 in/out，传到底层，不承诺与合成值完全相同；创建成功把创建引用交给设备槽，失败保持空槽并在创建侧处理临时包装。调用侧 `hwdisplayrt.cpp:54–77,83–115,125–139` 同时取三项、用后缓冲格式校验并传给目标，收尾归还本次设备引用和管理器租期。 |

    - **去重与状态：** 只新增表中四个 H03a 成员定义；原组未见独立 methodId，不新造。H03b 声明、同一入口的分行、已审匹配／显示引用／池归还、创建本体、自由函数、宏、跨组调用与托管候选不计；既有 19 项不重计。各成员定义无整段条件编译；DBG 及 tag 只按所见分支记录。
    - **E1/E2 待证（未运行）：** 在 `WpfGfxShape/Code` 查原入口及取得、模式、合成、创建候选；`Core/Direct3D9DeviceManager.cs:230–298,383–399` 可见候选先初始化显示集再拒绝无适配器的非 SW 请求，锁围住取得子段，最终显示变化时仅对新建对象调用 `Dispose` 并抛失效 HRESULT；`Core/Direct3D9SurfaceRenderTarget.cs:605–648` 可见请求、参数消费及后续格式检查。待核实际生产路由、外层锁与异常/HRESULT 映射，以及命中引用、创建引用和失效时归还是否等价；不据候选判等价或缺实现。验收区分早退、命中、创建成功／失败与终检失效，分别核 HRESULT、三槽写回时机、引用次数；E2 待核 DBG/tag、适配器及 SW 注册配置、x86/x64 绑定。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

  - <a id="h03-new-device-creation"></a>**新建设备、兼容重试、池登记与创建引用交付**（[模块权威账](index.md#h03-new-device-creation-next) · [动态索引](../../reviews/m01-av/index.md#h03-new-device-creation-next)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：

    | 静态勾证／阶段 | 正常图形合同、失败与所有权 |
    | --- | --- |
    | ☑ H03a `HRESULT CD3DDeviceManager::CreateNewDevice(__inout_ecount(1) D3DDeviceCreationParameters *pD3DCreateParams, __inout_ecount(1) D3DPRESENT_PARAMETERS *pBasePresentParams, __in_xcount(pD3DCreateParams->NumberOfAdaptersInGroup) D3DDISPLAYMODEEX *rgDisplayModes, __deref_out_ecount(1) CD3DDeviceLevel1 **ppDeviceLevel1)`（a:1514–1802；b:153–164 声明） · 前提与预检（a:1527–1601） | [取得入口](#h03-device-acquisition)在管理锁内、复用未命中且参数就绪才调用；本体不另取锁，断言 D3D 已加载且 D3D／显示集非空。先清设备槽，查询 D3D9Ex（不传播查询 HRESULT，按接口指针派发）；呈现结构直接借用输入，断言窗口模式、单适配器、1×1 隐式后缓冲。模式数组形参未读取，9Ex 的全屏模式参数传空。显示集已变直接走失效收尾；否则在创建前经基础 D3D 接口再探适配器模式，所取模式不用于创建。预检失败中 `IsOOM` 为真则保留原 HRESULT，其余映射 `WGXERR_DISPLAYSTATEINVALID`，两者均不创建。 |
    | 同一入口 · 派发与兼容重试（a:1604–1673；不另计） | 有 Ex 接口用 `CreateDeviceEx`，成功后查询基础设备接口并归还临时 Ex 设备引用；无 Ex 才走基础 `CreateDevice`。最终结果（9Ex 包括基础接口查询结果）恰为 `D3DERR_INVALIDCALL` 且仍带 `D3DCREATE_DISABLE_DRIVER_MANAGEMENT_EX` 时，原地清该位并沿同一 API、同一呈现结构重试一次，不从 Ex 降级到基础创建。位清除不因重试或后续失败回滚；呈现参数可由底层修改，本体也不回滚。 |
    | 同一入口 · 失败与恢复通知（a:1675–1729；不另计） | 创建阶段失败先走 `TRACE_DEVICECREATE_FAILURE`（`d3ddevice.h:54–59`，仅 `DBG==1` 生效），再把 `D3DERR_DEVICELOST` 映射为 `WGXERR_DISPLAYSTATEINVALID`，其他失败保留。成功则先向[适配器监听者](#h03-device-pool-adapter-listeners)逐个通知该序号有效；这早于包装、格式检查和池登记，后续失败不撤回该通知。共同收尾先归还查询得到的 D3D9Ex 接口；`#if DBG` 在包装／跟踪段置创建标志供未登记设备通知路径使用。仅成功才调用 H02 `CD3DDeviceLevel1::Create`（传基础设备、对应显示对象、管理器及最终行为位），再逐项校验实际呈现结构中的后缓冲目标格式，遇失败即止。 |
    | 同一入口 · 池登记、交付与退出（a:1732–1802；不另计） | 前序成功才预留一项；预留失败不发布条目。成功扩表，若已有不可用后缀，把原首个不可用项移到新尾，以旧分界槽登记新可用项；保存最终创建参数、设备指针，失设备标志置假，`#if DBG` 保存第 0 项呈现参数。推进分界、增加一次管理器调用者计数，并把**创建引用**直接交付设备槽，不额外 `AddRef`。包装已建却未登记时，先 `Release`（校验回到零；[归还回调](#h03-device-pool-adapter-listeners)找不到该条目），随后显式删除；失败槽仍空。清 DBG 创建标志后归还基础设备临时引用并返回当前 HRESULT；上层取得入口仍可在显示终检时归还成功引用及覆盖结果。 |

    - **E1 待证（未运行）：** `WpfGfxShape/Code` 的 `Core/Direct3D9Objects.cs:379–445,495–530`、`Core/Direct3D9DeviceManager.cs:209–227,383–399,479–524` 为候选。可见重试受独立选项控制，行为位先是局部值、取得路径成功后才回写；管理器候选按 Ex 选项预检，从工厂取得包装后通知，再初始化、查格式、登记；失败处可见 `Dispose`。待核生产路由、预检／通知与包装边界、实际呈现结构和异常映射及等价所有权；不据候选判等价或缺实现。验收分别核显示预检的 OOM／非 OOM、两种 API、无重试条件和同路重试成败、DEVICELOST、通知后包装／格式／预留失败、池分界及输出和临时引用各自的交付／归还次数。
    - **E2 待证（未运行）：** 核实际 `DBG==1` 诊断与 `#if DBG` 标志／快照、D3D9／9Ex 运行选择和 x86/x64 绑定，不从源码可见分支推出配置已覆盖。
    - **去重与门：** 只新增 `CreateNewDevice` 一个 H03a 定义；原组及 H03 inventory 未见独立 methodId，不新造。配对声明、同一定义的分行、取得／匹配／监听／归还、H02 包装、外部接口与诊断宏均不计；不领取独立软件设备／存在性入口或格式自由函数。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

  - <a id="h03-software-device-handoff"></a>**普通软件设备取得与单例引用交接**（[模块权威账](index.md#h03-software-device-handoff-next) · [动态索引](../../reviews/m01-av/index.md#h03-software-device-handoff-next)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：

    - [x] H03a `HRESULT CD3DDeviceManager::GetSWDevice(__deref_out_ecount(1) CD3DDeviceLevel1 **ppDevice)`（a:257–357；b:73 配对声明）。先置空设备槽，再持管理锁贯穿取得、写回与收尾。D3D 槽为空才调用 `InitializeD3DReferences(NULL)`；断言 D3D 与显示集配对后，每次都先确保软件光栅器已注册，命中也不能绕过注册失败。
    - **未命中（a:290–342）：** 用基础 `CreateDevice` 在默认适配器上建 `D3DDEVTYPE_SW`，以桌面窗口作焦点窗口；呈现结构的设备窗口仍为空。窗口模式，1×1 `X8R8G8B8` 单后缓冲、丢弃交换、无自动深度模板；行为位为软件顶点处理、多线程、保留 FPU、禁用扩展驱动管理。不走 `CreateNewDevice`，不做 9Ex 派发或兼容重试。以默认适配器的显示对象和相同行为位创建包装，成功才增加一次管理器调用者计数并写入 `m_pSWDevice`；该槽不持额外引用，不加入普通设备池。
    - **交付与退出（a:344–357）：** 命中和新建共用一次 `AddRef` 后写出；新建的包装临时引用随后归还，因此两路各向调用者交付一个引用。共同收尾归还非空的底层设备和包装临时引用；初始化、注册、创建设备或包装失败时出参保持空，不写单例槽、不增加调用者计数。仅 `D3DERR_DEVICELOST` 映射为 `WGXERR_DISPLAYSTATEINVALID`，其余保留。既审 [归还回调](#h03-device-pool-adapter-listeners)在加载且持锁、身份相同且引用归零时删除包装、清槽并撤销调用者计数（a:1092–1110），仅作所有权边证。原生调用只留 `hwsw3dfallback.cpp:101` 与 `evrpresenter.cpp:3354` 两个接缝。
    - **E1 待证（未运行）：** `Core/Direct3D9DeviceManager.cs:305–330,527–551` 可见持锁、缓存对象直接返回、可选注册回调、基础 SW 参数及禁用重试；`Core/Direct3D9Software3DSurface.cs:88–108` 可见候选消费。待核生产路由、注册回调实绑、HRESULT 映射与缓存／调用方实际所有权；不以直接返回对象推定与原生 `AddRef` 等价或缺实现。验收分别记录首次成功、命中、初始化／注册／创建设备／包装失败及末次归还的结果、输出、槽身份、引用和调用者计数，区分设备丢失和其他失败。
    - **E2 待证（未运行）：** 待核实际 SW 注册与配置、基础 D3D 调用和桌面窗口绑定的 x86/x64 证据；不以候选静态参数替代配置观察。
    - **去重与门：** 仅计 `GetSWDevice` 一个 H03a 定义；组账和 H03 inventory 未见独立 methodId，不新造。配对声明、既审加载／归还、H02 包装、注册／外部 API 与调用点不计；存在性入口和格式自由函数不在本包。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

  - <a id="h03-windowed-hw-device-existence"></a>**窗口化硬件设备可用性判断**（[模块权威账](index.md#h03-windowed-hw-device-existence-next) · [动态索引](../../reviews/m01-av/index.md#h03-windowed-hw-device-existence-next)；a=`d3ddevicemanager.cpp`，b=`D3DDeviceManager.h`）：

    - [x] H03a `bool CD3DDeviceManager::DoesWindowedHwDeviceExist(UINT uAdapter)`（a:713–745；b:83–85 配对声明）。持管理锁调用 `InitializeD3DReferences(NULL)`，再用桌面窗口、`MilRTInitialization::Default`、指定适配器和 `D3DDEVTYPE_HAL` 合成本地参数。随后仅查可用前缀 `[0, m_iFirstUnusable)`；三步任一失败均返回 `false`，匹配成功才返回 `true`，不对外返回 HRESULT。允许初始化管理器 D3D 引用，但查询本身不创建设备、不改变池分界。
    - **同合同直接边（不另计）：** [既审加载](#h03-d3d-reference-loading)和[参数合成](#h03-device-acquisition)只作查询前置证据（窗口有效性、适配器能力及行为位）；[既审匹配](#h03-available-device-match)以空出参仅核 HAL 类型、适配器和除 `D3DCREATE_DISABLE_DRIVER_MANAGEMENT_EX` 外的行为位，不扫不可用后缀，不进行格式预检、`AddRef` 或行为位回写，故本次没有待归还的设备引用。
    - **实际判断接缝（不另计）：** `InteropDeviceBitmap.cpp:715–748,805–818` 的 `CreateFrontBuffer` 先取管理器租期；查询为假时跳过取得，保留初始 `S_OK`、报告失败状态，正常收尾归还租期；为真才另走显示获取／设备取得，收尾先归还实际持有的设备等引用，再归还管理器租期并报告状态。两次管理调用不共用一次锁定；`true` 不是后续复用、成功或不创建的保证。不精审前缓冲创建，不重计创建或取得。
    - **E1/E2 待证（未运行）：** `Core/Direct3D9DeviceManager.cs:342–381` 候选在锁内按 HAL、序号及屏蔽后的行为位查 `_usableDevices`；能力查询回调可选，已释放管理器会抛异常。限定搜索未见候选的生产调用点；待核实际入口、初始化／能力失败的布尔映射及原生与候选的状态通知和所有权，不推等价或缺实现。验收区分可用匹配、仅不可用或行为位不匹配、初始化／合参失败、命中后状态变化；核实际 DBG 行为位、x86/x64 绑定及查询不取得设备引用。
    - **去重与门：** 净增 1（H03a 1、H03b 0）；无独立 methodId，不新造。格式自由函数、外组调用方、配对声明和既审直接边不计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

  - <a id="h03-format-helpers"></a>**窗口化目标格式选择与显示格式检查**（[模块权威账](index.md#h03-format-helpers-next) · [动态索引](../../reviews/m01-av/index.md#h03-format-helpers-next)）：
    - [x] H03a `void ChooseTargetFormat(MilRTInitialization::Flags dwFlags, D3DFORMAT *pFmt)`（`d3ddevicemanager.cpp:614–628`）。有 `NeedDestinationAlpha` 写 `D3DFMT_A8R8G8B8`，否则写 `D3DFMT_X8R8G8B8`；其余标志不影响结果。出参须可写，无空指针检查、HRESULT 或设备能力查询。
    - [x] H03a `HRESULT CheckDisplayFormat(IDirect3D9 *pID3D, UINT Adapter, D3DDEVTYPE DeviceType, D3DFORMAT DisplayFormat, MilRTInitialization::Flags RTInitFlags)`（同文件 :640–665）。先选目标格式，再以传入适配器、设备类型、显示格式和所选目标格式调用 `CheckDeviceType`，固定 `windowed=true`；成功路径保留 `S_OK`，失败经 `IFC`／`RRETURN` 处理，无格式回退、外部出参或引用交接。
    - **既审边与去重：** `GetDisplayMode`（a:688–696）用实际显示模式格式做预检，呈现参数合成（a:1445–1450）复用同一选择写 `BackBufferFormat`；两成员只回链[既审批](#h03-device-acquisition)，同批内部调用、外部 API、宏及配对声明均不另计。两条均为 H03a 自由函数，H03b 净增 0；不新造 methodId。
    - **E1/E2 待证（未运行）：** 实际生产调用路由、目标端 alpha／无 alpha 格式和不支持时的失败映射，以及宏配置、x86/x64 绑定与行为观察仍待证；不推断候选等价或缺实现。仅结转两条静态 Reviewed；组仍 PendingExpansion、分母 Unknown / MethodInventoryIncomplete，正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h04-primitive-vertex-buffer"></a>

- [ ] M08-S2-H04 — H04a/H04b；[queue H04](../../plans/m08-device/queue-001.md#L15)；PendingExpansion。
  - [x] [普通图元顶点缓冲整组有限静态](methods-h04-primitive-vertex-buffer.md#h04-primitive-vertex-buffer-review)：15 个签名独立勾记（H04a 4、H04b 11），共享存储与三种格式包装均核至文件末；[局部权威账](index.md#h04-primitive-vertex-buffer-local)。有效配置、生产绑定、候选映射与验收待证；下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] M08-S2-H05 — H05a/H05b；[queue H05](../../plans/m08-device/queue-001.md)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - [x] <a id="m08-h05-temporary-surface"></a> [`CD3DGlyphBankTemporarySurface` 普通表面生命周期](methods-h05-temporary-surface.md#h05-temporary-surface-review)：七个逐签名定义（a 3、b 4）见证据页；[一次结转](index.md#h05-temporary-surface-local)。H05 已定位普通显式余键为空，两条 `PERFMETER` 条件定义及支持待证留原账；组及三个子门不变。
  - <a id="h05-glyph-bank-allocation-review"></a>**`CD3DGlyphBank` 字形库分配生命周期**（[物理归属](../../inventory/m08-device/files-001.md#L22-L23) · [权威账](index.md#h05-glyph-bank-allocation-local) · [review 索引](../../reviews/m01-av/index.md#m08-h05-glyph-bank-next)）。下列 a/b 分别指 `core/hw/d3dglyphbank.cpp`／`.h`。仅计 bank 成员；tank 内部算法、上传及帧末缓存回收不在本批。
    - [x] H05a `HRESULT CD3DGlyphBank::Init(CD3DDeviceLevel1* pDevice, CD3DResourceManager* pResourceManager)`（a:52–76；b:229–232 声明）。借用设备和管理器，不取得引用；宽／高上限分别取设备能力与 2048／256 的较小值，子字形宽向下取 3 的倍数。宽低于 256 或高低于 64 返回 `E_FAIL`，此时指针及上限字段已写入，但未创建 tank；H02a:523 以 `IFC` 接失败，仅作调用边。
    - [x] H05b `UINT CD3DGlyphBank::GetMaxTankWidth() const`（b:250）。按值返回 `m_uMaxTankWidth`，不查设备、不改状态，无独立失败返回。
    - [x] H05b `UINT CD3DGlyphBank::GetMaxTankHeight() const`（b:251）。按值返回 `m_uMaxTankHeight`，不分配或转移引用。
    - [x] H05b `UINT CD3DGlyphBank::GetMaxSubGlyphWidth() const`（b:252）。按值返回已对齐的 `m_maxSubGlyphWid`，不重新对齐或验证。
    - [x] H05b `UINT CD3DGlyphBank::GetMaxSubGlyphHeight() const`（b:253）。按值返回同一 tank 高度上限；子字形两条查询的直接消费边是 `d3dglyphrun.cpp:203–204`，仅用于分片步长证据。
    - [x] H05a `HRESULT CD3DGlyphBank::AllocRect(UINT uWidth, UINT uHeight, BOOL fPersistent, CD3DGlyphTank** ppTank, POINT* pptLocation)`（a:160–298；b:235–241 声明）。临时路径仅在无临时 tank 或高度不足时按向上取二次幂创建，否则复用；分配失败不另换 tank 重试。持久路径先摘掉无效表头，尝试当前 tank；分配失败且当前高度不等于上限时，先摘链并销毁旧 tank，再按翻倍或请求高度取二次幂重建并重试。否则清 stub，计数等于 10 时摘下最近两帧有用面积最大值最小的 tank（并列取首个），尝试换包装复用其 D3D 资源；复用体高度不足则销毁。无可复用体时，已有持久 tank 或 glyph run 数大于 20 就取最大高度，否则按请求取二次幂。新建失败经 `IFC` 返回；临时／新表头的末次矩形结果经 `MIL_THR` 写入 `hr`，成功才写 `*ppTank`，不加引用，也不清失败出参。持久扩容或淘汰前已摘除的旧 tank 不因后续失败恢复。
    - [x] H05a `HRESULT CD3DGlyphBank::CreateTank(UINT uHeight, BOOL fPersistent)`（a:490–550；b:284 声明）。高度上限／二次幂为断言；用设备 alpha 格式、bank 最大宽、请求高创建默认池单级纹理，取 level 0 表面并分配包装。失败返回相应 HRESULT（包装分配失败 `E_OUTOFMEMORY`），清理局部引用；成功 `AddRef` 后链入持久表头或销毁并替换旧临时 tank，收尾释放局部纹理／表面引用。包装另持两项引用（a:643–674，仅边证），所以清局部引用不撤销成功提交；临时替换前的创建失败保留旧指针。
    - [x] H05a `void CD3DGlyphBank::ReleaseStubs()`（a:562–578；b:282 声明）。遍历持久链，保留有效节点；无效节点先摘链再 `Release`，不再次销毁 D3D 资源，不触碰临时 tank；同一实现供分配及帧末调用，本批只计一次。
    - [x] H05b `UINT CD3DGlyphBank::CountTanks()`（b:285–290）。逐节点计持久链，不过滤有效性、不含临时 tank、无状态写入；分配路径先清 stub 再用计数判断容量。
    - [x] H05a `CD3DGlyphBank::~CD3DGlyphBank()`（a:87–116；b:228 声明）。依次摘链并归还各持久 tank 引用，再归还临时 tank 和暂存表面引用；不主动 `DestroyAndRelease`，清理期销毁由资源管理器负责；不归还借用的设备／管理器引用。
    - **直接边／去重：** tank 的包装持有、换包装、条带分配与归还仅核 a:643–824 和 b:132–134,157；末次请求不合尺寸或剩余高不足可返回 `E_FAIL`，不足发生在关带之后时条带状态可已推进。`d3dglyphrun.cpp:62–82,95–108,122–136` 成功分配后才 `AddRef`，后续失败走 `FreeAlphaMap`，经 `FreeRect`／`Release` 后清指针；并非 bank 输出转交引用。直接边、配对声明、诊断宏及隐式构造均不计本批；所列显式定义无局部条件编译包围，诊断宏有效配置仍待证。未定位既有独立 methodId，不新造。
    - **待证（owner M08/H05）：** 在 `WpfGfxShape/Code` 限定搜索 `GlyphBank|GlyphTank|GlyphAtlas|GlyphCache|GlyphRun`，核 `Core/Direct3D9GlyphModel.cs:73–185` 及 `Direct3D9SurfaceRenderTarget.cs:3267–3305`。候选 `GetOrCreate` 以键取 realization，未命中委托创建，按条目容量与访问 stamp 淘汰；该切片不提供默认池矩形位置、双轨 tank 容量或 COM 借出合同。待追 `CreateRealization` 生产绑定、设备串行化／资源失效、x86/x64 ABI 与 HRESULT／所有权映射；未证等价，亦不判缺实现。验收应区分临时替换失败保留旧对象、持久摘链后创建失败不回滚、容量淘汰和成功借用后归还，未运行。

  - <a id="h05-glyph-bank-upload-review"></a>**`CD3DGlyphBank` 暂存表面复用与字形数据上传**（[物理归属](../../inventory/m08-device/files-001.md#L22-L23) · [权威账](index.md#h05-glyph-bank-upload-local) · [review 索引](../../reviews/m01-av/index.md#m08-h05-glyph-bank-upload-next)；a/b 沿用上批）。
    - [x] H05a `HRESULT CD3DGlyphBank::EnsureTempSurface(UINT uWidth, UINT uHeight, __deref_out_ecount(1) IDirect3DSurface9 **ppTempSurface)`（a:418–478；b:261–265 声明）。缓存非空、有效且宽高都够用时原样复用，不缩容。否则先销毁并归还旧包装、清缓存槽，两维各向上取二次幂，以设备 alpha 格式建系统内存池单级纹理（无 usage／多重采样），取 level 0 表面并包装。包装持额外的表面引用并登记资源（a:893–906），bank 对新包装 `AddRef`；共同收尾归还局部纹理／表面引用。成功只借出裸表面，不 `AddRef`（b:52–54）；创建纹理、取表面或分配包装失败返回对应 HRESULT（包装分配失败为 `E_OUTOFMEMORY`），不写输出槽、不恢复已撤下的旧缓存。已审析构仍是缓存持有引用的末端回链。
    - [x] H05a `HRESULT CD3DGlyphBank::RectFillAlpha(__inout_ecount(1) CD3DGlyphTank* pTank, __in_ecount(1) const POINT& dstPoint, __in_ecount(1) const BYTE* pSrcData, __in_ecount(1) const RECT& fullDataRect, __in_ecount(1) const RECT& srcRect)`（a:315–406；b:242–248 声明）。按请求矩形的尺寸，从原点锁定暂存子矩形（flags=0）；源行距为 `fullDataRect` 宽，目标行距用 `LockRect` 返回的 `Pitch`。按原坐标逐行填充：顶部循环以 `fullDataRect.top` 为止；中段至两底边较小值，有水平交集就复制交集并在两侧补零，无水平交集则整行清零；剩余行至 `srcRect.bottom` 清零。不把该静态流程表述为对任意矩形关系的保证。解锁成功后才将同一暂存子矩形上传到借用的 tank 表面 `dstPoint`；取得、锁定、解锁、上传任一失败即返回该步结果，无重试、额外解锁、引用归还或本地缓存回滚。设备 `UpdateSurface` 断言设备入口、转发并经 `HandleDIE` 返回（H02a `d3ddevice.cpp:2573–2594`）；不把设备包装返回值等同于驱动原始 HRESULT。
    - **直接边与去重：** H06 `d3dglyphrun.cpp:62–108,122–137` 先确保 alpha 数据并分配 tank，调用方自己 `AddRef`；传全图矩形和子字形矩形，上传失败由调用方归还矩形和 tank 引用并清槽。暂存包装的尺寸查询、借出与持有（b:52–54、a:893–906），tank 裸表面借用（b:125）、既审析构、H02 提交、H06 调用点、配对声明及宏均不计。两条定义无局部条件编译包围；原 H05 inventory 未见独立 methodId，不新造。
    - **待证（owner M08/H05，未运行）：** 在 `WpfGfxShape/Code` 限定搜索 `EnsureTempSurface`、`RectFillAlpha`、`GlyphBank`、`GlyphAtlas`、`UpdateSurface(`、`D3DPOOL_SYSTEMMEM`；`Core/Direct3D9SurfaceRenderTarget.cs:3267–3305` 可见字形取得委托 `CreateRealization`，通用系统内存表面／`UpdateSurface` 命中不能证明该委托使用它们。待核字形生产绑定、设备串行化与失效时的借用寿命、有效诊断配置、x86/x64 ABI 及托管所有权／HRESULT 等价；不据此判缺实现。后续验收分别观察命中、尺寸不足／缓存失效重建、三处创建失败后的缓存槽和出参、正常及带补零字形的行距与目标落点、锁定／解锁／提交失败时的上传次数和引用归还。帧末缓存回收与失效未审；H06 不启动。

  - <a id="h05-glyph-bank-frame-cleanup-review"></a>**`CD3DGlyphBank` 帧末缓存回收与失效**（[物理归属](../../inventory/m08-device/files-001.md#L22-L23) · [权威账](index.md#h05-glyph-bank-frame-cleanup-local) · [review 索引](../../reviews/m01-av/index.md#m08-h05-glyph-bank-frame-cleanup-next)；a/b 沿用上批）。仅合批这两个 bank 定义。
    - [x] H05a `void CD3DGlyphBank::CollectGarbage()`（a:128–148；b:234 声明）。先清已失效的持久链节点，再撤下低利用率的非表头 tank，最后对仍在持久链上的每项滚动帧用量；`NewFrame` 把本帧值移到前帧并清零本帧（b:133），不是重置峰值或已损失面积。`CountTanks` 只作诊断计数回链。随后 `CleanHuge` 仅在 alpha 缓冲大小严格大于 16384 字节时释放并清状态（`core/common/lazymem.cpp:30–38,94–101`）；暂存表面非空且包装高度严格大于 32 才销毁并清槽（b:56–60，只看高度），否则此方法不更改该槽。单独的临时 tank 不在此路径滚动、销毁或清槽，即使持久链为空也照常处理 alpha 缓冲和暂存表面。无新分配、出参或 HRESULT。
    - [x] H05a `void CD3DGlyphBank::ReleaseLazyTanks()`（a:609–630；b:283 声明）。空链立即返回；从表头下一项开始，保留当前表头。有效性是断言前置（帧末先由 `ReleaseStubs` 摘除无效项）；条件为 `GetLostLoad() * 2 >= GetPeakLoad()`，等于半数也撤下，用的是累计负载而非最近两帧的有用面积（b:129–134,152–154）。命中先摘链再 `DestroyAndRelease`；未命中保留并推进，不碰临时 tank，也不分配、重试或返回 HRESULT。
    - **所有权／失效直边：** 既审 `ReleaseStubs` 仅归还已失效包装的 bank 引用；主动销毁不同：`d3dresource.cpp:129–168,535–560,793–835` 对仍有效资源先标无效，由管理器回调释放 D3D 资源并撤销跟踪，再归还调用方的一份引用；已无效则不重复通知，包装在引用归零时才删除。tank 回调归还表面及纹理，暂存包装回调归还表面（a:869–881,932–935，仅边证）。子字形仍有自己的引用时可持有失效包装而不是有效纹理；下次消费先判有效性，必要时归还旧引用并重建，失败走原 HRESULT／清理路径（`d3dglyphrun.h:76–77`、`d3dglyphrun.cpp:56–108,122–137`、`d3dglyphpainter.cpp:163–199`）。H06 不展开、不计数。
    - **设备入口／失败边：** `d3ddevice.cpp:3118–3165,3220–3255,3280–3283` 在设备入口保护断言后，若显示已失效则走 `MarkUnusable` 和失败出口，跳过 bank 回收；否则先回收，再走 `EndScene`（若需要）和 HAL／GDI 提交。后续提交失败不回滚已经发生的摘链、失效或清槽；这不等于所有设备失效路径均已覆盖。设备入口、管理器、包装、`NewFrame`／查询、已审 `ReleaseStubs`／`CountTanks`、宏与配对声明不重计。两条新增定义无局部条件包围；原 H05 物理账未定位独立 methodId，不新造。
    - **待证（owner M08/H05，未运行）：** 托管 `Direct3D9GlyphModel.cs:136–196` 可见按条目容量和访问顺序淘汰、按设备标识移除并 `Dispose`，`Direct3D9SurfaceRenderTarget.cs:3276–3305` 经 `CreateRealization` 委托；不能据此认定与原生帧末阈值、保留表头及包装／底层资源分离等价，也不判缺实现。生产绑定、有效诊断配置、设备串行化／失效时的借用寿命、x86/x64 ABI 与 HRESULT／所有权映射仍待证。验收留待观察空链、阈值等于及两侧、临时 tank 与暂存表面分流、持引用失效后重建、显示已失效提前返回及回收后提交失败；本批不启动后继。

  - <a id="h05-glyph-bank-painter-memory-review"></a>**`CD3DGlyphBank` 绘制暂存内存借用与同类差集收尾**（[物理归属](../../inventory/m08-device/files-001.md#L22-L23) · [权威账](index.md#h05-glyph-bank-painter-memory-local) · [review 索引](../../reviews/m01-av/index.md#m08-h05-glyph-bank-painter-memory-next)）。
    - [x] H05b `CGlyphPainterMemory* CD3DGlyphBank::GetGlyphPainterMemory()`（b:255–258）。返回 bank 内嵌可变成员 `&m_glyphPainterMemory`（b:292）；同一存活 bank 返回同一成员地址。无分配、引用计数、所有权转移、状态修改或独立失败返回；调用方不释放该成员，也不能把其寿命延长到 bank 析构之后。
    - **消费／清理直边：** 硬件 `d3dglyphpainter.cpp:76–86` 在粗裁剪通过后把该指针传给基类 `Init`，后者保存借用（`baseglyphpainter.cpp:35–43`）；硬件目标的软件回退 `hwsurfrt.cpp:1913–1926` 亦取同一设备 bank 的内存，`swfallback.cpp:448–463,533` 为接收与转交边。帧末 `CollectGarbage`（a:128–148）不替换成员；`CleanHuge` 仅在 alpha 缓冲严格大于 16384 字节时清该缓冲（`lazymem.cpp:30–38,94–101`），不延长任何内部缓冲借用。bank 析构结束该成员寿命，该成员的各块随 `CLazyMemBlock` 析构清理（a:87–116；`lazymem.h:31–47,100–108`）。
    - **差集／去重：** 仅计 H05b `{255}`；本定义无局部条件编译包围，未定位既有独立 methodId，不新造。直接调用、基类同名 getter、内存块与已审帧末路径不重复计。`CD3DGlyphBank` 普通显式差集清空，不含同文件其他类、条件定义、宏展开、继承或隐式成员；这些不构成 H05 正式完成。
    - **待证（owner M08/H05，未运行）：** 在 `WpfGfxShape/Code` 限定检索 `GlyphPainterMemory|CreateRealization`，所见 `Direct3D9GlyphModel.cs:139–154,279`／`Direct3D9SurfaceRenderTarget.cs:3285` 是 realization 委托边，不能证明共享可变暂存内存、帧末裁剪或借用合同等价，也不判缺实现。生产绑定、实际设备串行化及失效时序、有效诊断配置、x86/x64 ABI 与 HRESULT／所有权映射仍待证。验收区分对象地址复用、阈值两侧的 alpha 缓冲回收，以及 bank 析构终止借用。

- [ ] M08-S2-H06 — H06a/H06b；[queue H06](../../plans/m08-device/queue-001.md)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="h06-painter-lifetime-review"></a>**`CD3DGlyphRunPainter` 构造／析构**（[物理归属](../../inventory/m08-device/files-001.md#L24-L25) · [权威账](index.md#h06-painter-lifetime-local) · [review 索引](../../reviews/m01-av/index.md#m08-h06-painter-lifetime-next)；a/b 指 `core/hw/d3dglyphpainter.cpp`／`.h`）。
    - [x] H06a `CD3DGlyphRunPainter::CD3DGlyphRunPainter()`（a:24–27；b:79 声明）。构造函数体仅把 `VertexFillData` 的硬件纹理颜色源指针置空（b:53–54）；不分配、持有或实现颜色源，不表示其他绘制状态已经初始化。
    - [x] H06a `CD3DGlyphRunPainter::~CD3DGlyphRunPainter()`（a:29–32；b:80 声明）。`ReleaseInterfaceNoNULL` 对空槽无操作，非空时归还一份引用、不清槽（`shared/util/UtilLib/UtilMisc.h:71`）；析构函数体不归还借用的设备、glyph run 或子字形（b:97–99），也不释放 H05 bank 暂存成员。两者无独立 HRESULT 或局部条件编译包围，未定位既有独立 methodId，不新造。
    - **直接边／去重：** `hwsurfrt.cpp:2065–2086` 在硬件分支以栈对象调用 `Paint`，正常离开该块或失败跳到 `Cleanup` 均先离开 painter 作用域；软件回退判定随后才发生。a:371–378 是颜色源出参及其后 `Realize` 的直边：若出参已取得引用而后续实现失败，析构仍看非空槽释放。只计 H06a `{24,29}`；配对声明、类堆分配限制声明、释放宏、`Paint`、`InspectBrush` 与 H05 借用均不计。
    - **待证（owner M08/H06，未运行）：** `Direct3D9GlyphModel.cs:227–251,263–272` 的托管候选保存释放委托并只调用一次，`Direct3D9SurfaceRenderTarget.cs:3297–3305` 以 `using` 绑定作用域；尚未证明 `ReleasePainter` 生产绑定、空槽语义、失败时引用归还及其先于回退的顺序等价，也不判缺实现。有效配置、x86/x64 ABI 与 HRESULT／所有权映射仍待证。验收区分无颜色源、持引用完成绘制、取得引用后绘制准备失败三例。

  - <a id="h06-painter-entry-review"></a>**`Paint` 入口、普通字形资源与变换／失败接口**（[逐签名及未完分片](h06-painter-entry.md) · [权威账](index.md#h06-painter-entry-local)）。
    - [x] H06a `HRESULT CD3DGlyphRunPainter::Paint(DrawGlyphsParameters &, bool, CD3DDeviceLevel1*, MilPixelFormat::Enum)`（a:43–221，键 44；b:82–87 仅声明）：入口、[画刷](h06-painter-brush.md)、[循环与收尾](h06-painter-loop.md)合并完整覆盖。只在[本次局部账](index.md#h06-painter-loop-local)计一次。
    - [x] H06a `ValidateGlyphRun()`（275–298）。
    - [x] H06a `EnsureAlphaMap()`（396–407）。
    - [x] H06b `GetBank() const`（93）。
    - [x] H06b `GetGlyphRun() const`（94）。
    - [x] H06a `IsSubglyphClippedOut(...) const`（238–263）。
    - [x] H06b `GetDevice() const`（92）。

  - <a id="h06-painter-brush-review"></a>**`Paint` 混合／画刷／绘制状态与 `InspectBrush`**（[逐签名及分片证据](h06-painter-brush.md) · [权威账](index.md#h06-painter-brush-local)）。
    - [x] H06a `InspectBrush(DrawGlyphsParameters &, MilPixelFormat::Enum)`（a:312–391，键 313；b:112–115 仅声明）。只结转完整定义，`Paint` 分片及外部直接边不计。

  - <a id="h06-painter-draw-review"></a>**矩形派发与单／三遍扇形策略**（[逐定义及绑定证据](h06-painter-draw.md) · [权威账](index.md#h06-painter-draw-local)）。
    - [x] H06a `template<class TVertex, class TRender> HRESULT CD3DGlyphRunPainter::TDrawRectangle()`（a:510–542，键 511）。
    - [x] H06a `template<class TVertexBuffer> static HRESULT CRenderFan1Pass::Draw(CD3DDeviceLevel1*, TVertexBuffer*, char*, int, DWORD, float)`（a:422–433，键 423）。
    - [x] H06a `template<class TVertexBuffer> static HRESULT CRenderFan3Pass::Draw(CD3DDeviceLevel1*, TVertexBuffer*, char*, int, DWORD, float)`（a:452–506，键 453）。
    - 未定义 `_PREFIX_` 时的五个源码绑定仅列支持证据，不作为新方法；`Paint` 不重计。

  - <a id="h06-painter-vertex-review"></a>**四种顶点填充与纹理准备**（[逐定义、绑定与待证](h06-painter-vertex.md) · [权威账](index.md#h06-painter-vertex-local)）。
    - [x] H06a `void CVertM1::Set(float, float, const VertexFillData*)`（a:552–563，键 553）。
    - [x] H06a `void CVertBM::Set(float, float, const VertexFillData*)`（a:597–614，键 598）。
    - [x] H06a `void CVertM3::Set(float, float, const VertexFillData*)`（a:640–661，键 641）。
    - [x] H06a `static HRESULT CVertM1::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:565–573，键 566）。
    - [x] H06a `static HRESULT CVertM1_CT::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:579–588，键 580）。
    - [x] H06a `static HRESULT CVertBM::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:616–631，键 617）。
    - [x] H06a `static HRESULT CVertM3::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:663–675，键 664）。
    - 继承、条件绑定、隐式实例及跨组直接边不计；[文件尾支持](h05-h06-local-reconciliation.md#h06-tail-support)已按既有文档回链五条绑定，[H05/H06 有限差集及待证](h05-h06-local-reconciliation.md#h05-h06-difference)单列。净增 0，H06 父项及三个子门不勾。

- [ ] M08-S2-H15 — H15a/H15b；[queue H15](../../plans/m08-device/queue-001.md)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="h15-swapchain-create-review"></a>[普通链创建／初始化与部分失败回滚](methods-h15-swapchain-create.md)（有限静态）· [权威账](index.md#h15-swapchain-create-local)。
    - [x] H15a:42 `Create`（a:41–119／b:52–58）：成功返回一份已完成初始化的包装引用；失败返 HRESULT 且出参为空。
    - [x] H15a:132 `operator new`（a:131–158／b:46–47）：对象与尾数组同块分配，不通过大小检查则返回空。
    - [x] H15a:172 `CD3DSwapChain`（a:172–193／b:92–96）：清面槽，持有链引用并尝试取得可选 Ex 引用。
    - [x] H15a:204 `~CD3DSwapChain`（a:204–213／b:97）：释放仍非空的槽和链引用；非工厂失败同步析构保证。
    - [x] H15a:223 `Init`（a:222–259／b:100–102）：先注册，再逐面包装；包装失败先还临时原生面引用，既填槽交管理器路径回收。
    - 创建五键与普通 DC 三键在下列释放包只回链，不重计。
  - <a id="h15-swapchain-release-review"></a>[资源管理器释放与配对释放器](methods-h15-swapchain-release.md)（同一生命周期包，有限静态）· [权威账](index.md#h15-swapchain-release-local)。
    - [x] H15a:304 `ReleaseD3DResources()`（a:303–322／b:118）：已失效或零引用是断言合同；依次归还并清空链、Ex 和面引用，不删除包装体。
    - [x] H15b:45 `operator delete(void *)`：普通对象删除的存储释放器，同一 `ProcessHeap`，不另释放尾数组。
    - [x] H15b:48 `operator delete(void *, size_t)`：同堆的构造未完成回收配对；不是 `Init` 失败的引用回滚路径。
    - 已定位普通显式余键为零；条件诊断、仅声明及生产绑定留原组待证，H15 不关门。
  - <a id="h15-dc-pilot"></a>试点二／包二 · 普通链（H15a 3、H15b 0）。物理前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/`；[物理账](../../inventory/m08-device/files-001.md#L26) · [共用判据与主账](index.md#m08-shared-context-pilot)。
    - [x] `HRESULT CD3DSwapChain::GetBackBuffer(UINT iBackBuffer, CD3DSurface **ppBackBuffer) const` — H15a `d3dswapchain.cpp:268–288`；H15b `d3dswapchain.h:64–67` 仅声明。断言链有效；索引越界返回 `WGXERR_INVALIDPARAMETER`，不写出参；成功返回所选包装面并 `AddRef`，引用由调用方归还，与 HDC 的借还分开。
    - [x] `HRESULT CD3DSwapChain::GetDC(UINT iBackBuffer, const CMilRectU& rcDirty, HDC *phdcBackBuffer) const` — H15a `d3dswapchain.cpp:333–352`；H15b `d3dswapchain.h:73–77` 仅声明。忽略脏矩形、仅断言索引范围，将出参与 HRESULT 接到所选包装面的 `GetDC`，本体不另清出参或持有新引用。
    - [x] `HRESULT CD3DSwapChain::ReleaseDC(UINT iBackBuffer, HDC hdcBackBuffer) const` — H15a `d3dswapchain.cpp:364–373`；H15b `d3dswapchain.h:79–82` 仅声明。按索引将 HDC 交还包装面并返回其 HRESULT；本体不重验索引或句柄，不归还额外的面引用。
    - 直接边证（不计）：`d3dsurface.cpp:201–254` 清 DC 出参；成功移交句柄，失败清理仍持有的非空句柄（忽略清理 HRESULT），原生 `E_FAIL` 有配额重释；`d3dsurface.h:72–77` 透传原生 `ReleaseDC`。不扩审表面组。本试点只覆盖 DC 三项；创建回滚另见上方有限包，通用释放及头文件余项不计入试点。
- [ ] M08-S2-H16 — H16a/H16b；[queue H16](../../plans/m08-device/queue-001.md)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
  - <a id="h16-dc-pilot"></a>试点二／包二 · 软件 DC（H16a 2、H16b 0）。同上物理前缀；[物理账](../../inventory/m08-device/files-001.md#L28) · [普通链](#h15-dc-pilot) · [共用判据与主账](index.md#m08-shared-context-pilot)。
    - [x] `HRESULT CD3DSwapChainWithSwDC::GetDC(UINT iBackBuffer, const CMilRectU& rcDirty, HDC *phdcBackBuffer) const` — H16a `d3dswapchainwithswdc.cpp:154–189`；H16b `d3dswapchainwithswdc.h:37–41` 仅声明。进入设备使用作用域、断言索引；由选定面格式和 `rcDirty.top/left` 计算 DIB 目的偏移，以相同 `rcDirty` 读回到该地址（保持 stride，无缩放参数，缓冲余量是调试分析参数）。读回成功才写成员 HDC，失败传播且本体不写出参（不承诺置空）。
    - [x] `HRESULT CD3DSwapChainWithSwDC::ReleaseDC(UINT iBackBuffer, HDC hdcBackBuffer) const` — H16a `d3dswapchainwithswdc.cpp:200–213`；H16b `d3dswapchainwithswdc.h:43–46` 仅声明。两参忽略，直接 `S_OK`；不还给原生面、不销毁成员 HDC，也不释放面引用。
    - 直接边证（不计）：H16a:58–69 析构负责 `DeleteDC`、`DeleteObject`；H16a:81–136 初始化以 0 号面描述创建并选入 DIB。它们与底层读回、工厂选路均不纳入本包定义；基类 `GetBackBuffer` 只回链 H15，不重计。
    - 软件 DC 两键维持试点归账；原构析边证已在下方独立结转，不回填试点计数。
  - <a id="h16-swdc-lifecycle-review"></a>整类有限静态 · [独立证据](methods-h16-swdc-lifecycle.md) · [M08 权威账](index.md#h16-swdc-lifecycle-local) · [动态入口](../../reviews/m01-av/index.md#m08-h16-swdc-lifecycle-next)。
    - [x] H16a:32 `CD3DSwapChainWithSwDC::CD3DSwapChainWithSwDC(HDC, UINT, IDirect3DSwapChain9 *)` — a:32–45／b:49–53；把尾部面槽交基类，接管兼容 DC，位图及像素地址初始为空。
    - [x] H16a:82 `HRESULT CD3DSwapChainWithSwDC::Init(CD3DResourceManager *)` — a:81–140／b:60–62；基类先行，按 0 号面创建 top-down DIB、计算 stride／大小并选入 DC；失败传回 HRESULT，成员留析构回收。
    - [x] H16a:58 `CD3DSwapChainWithSwDC::~CD3DSwapChainWithSwDC()` — a:58–69／b:56；先删非空 DC，再删非空位图，基类随后处理尚持有的引用。
    - 既审 H16a `{155,201}` 只回链；本包净增 3，整类 5（H16a 5、H16b 0），普通显式差集为空；生产绑定、候选及正式验收待证，三子门不勾。
  - <a id="h15-h16-dc-contract"></a>共用可判合同（静态，不是运行结果）：
    1. **呈现与身份。** [H42](checklist-002.md#h42-present-caller) 决定提交与 COPY 矩形／脏区；[H02/B29](#h02-b29) 按 HAL/GDI 分流，HAL 不走本包 DC；GDI 以同一包装链的 0 号面取引用并按源矩形借 DC，不用 `RGNDATA`。普通链忽略借用矩形，软件链以它限定读回；无显式矩形的非方形后备面须分别对照 B29 源／目标实参，不能假定两者高度相同。
    2. **借还与所有权。** 普通链将成功借出的 HDC 交还同链同索引面；软件链只借成员 HDC，调用同一虚还接口但不销毁。H02 清理对非空后备 HDC 归还，再归还额外的面引用，再结束非空前台 DC；软件读回失败不写输出，须依调用方已初始化输出区分未借出。配对声明、重复调用与直接边均不计。
    3. **提交与结果。** 分开核对 H42 不提交、GDI 借 DC 失败而未绘制、借 DC 成功已置 `processed` 但尚未绘制，以及绘制结果、遮挡和失败失效状态；不能把 `processed`、`S_OK` 或软件 `ReleaseDC` 成功当作已呈现。主失败先按 B29 归一；普通 `ReleaseDC` 的失败只可替换成功结果，不覆盖既有失败，也不回流归一。
  - **待证（不关门）。** 真实生产 HWND／HAL/GDI 与普通或软件包装选路、同一链／0 号面与矩形或脏区实参（尤其非方形）、借还／出参与清理顺序、遮挡或组合失败的可观察 HRESULT 和状态；各生产配置 x86/x64 原生槽与托管绑定未证，候选等价未判。两组仍 PendingExpansion、映射 NeedsEvidence、完整分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。
- [ ] <a id="h17-task"></a>M08-S2-H17 — H17a/H17b；[queue H17](../../plans/m08-device/queue-001.md#L20)；PendingExpansion。
  - [整类逐签名简表及真实余项](methods-h17-texture.md#h17-texture-review) · [权威局部账](index.md#h17-texture-local)。
    - [x] H17a:28 `CD3DTexture()`
    - [x] H17a:41 `~CD3DTexture()`
    - [x] H17a:63 `Init`
    - [x] H17a:103 `InitResource`
    - [x] H17a:158 `ReleaseD3DResources`
    - [x] H17a:174 `GetTextureSize`
    - [x] H17a:193 `GetD3DSurfaceLevel`
    - [x] H17a:255 `UpdateMipmapLevels`
    - [x] H17a:307 `DetermineUsageAndLevels`
    - [x] H17b:31 `GetD3DBaseTexture`
    - [x] H17b:42 `GetD3DTextureNoRef`
    - [x] H17b:50 `D3DSurface0Desc`
    - [x] H17b:52 `Levels`
    - [x] H17b:59 `GetID3DSurfaceLevel`
    - [x] H17b:76 `RequiresDelayedRelease`
  - 普通显式差集为零；H18 交接不重计。生命周期、输出消费、映射及生产绑定待证，三项正式子门不勾。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="h18-task"></a>M08-S2-H18 — H18a/H18b；[queue H18](../../plans/m08-device/queue-001.md#L21)；PendingExpansion。
  - [x] [`CD3DTextureSurface` 整类有限静态证据](methods-h18-texture-surface.md#h18-texture-surface-review) · [权威局部账](index.md#h18-texture-surface-local)。
    - [x] H18a:30 `Create`：包装引用交接、失败输出及 HRESULT。
    - [x] H18a:72 构造：向基类交接同一表面。
    - [x] H18a:87 `Init`：读取表面描述后按零大小登记。
    - [x] H18a:122 `ReleaseD3DResources`：失效／无包装引用断言、释放并清空表面槽。
    - [x] H18b:39 `GetPerfMeterTag`：仅 `PERFMETER` 条件源定义。
    - 普通显式差集为零；直接接口旁证不重计。有效配置、生产绑定、候选映射及验收待证，下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
<a id="h19-vertex-layout-fvf"></a>

- [ ] M08-S2-H19 — H19；[queue H19](../../plans/m08-device/queue-001.md#L22)；PendingExpansion。
  - [x] [三种顶点布局、内联定义与直接 FVF 接缝](methods-h19-vertex-layout-fvf.md#h19-vertex-layout-fvf-review)：32 个签名独立勾记（DUV2 7、DUV6 13、XYZNDSUV4 12），[局部权威账](index.md#h19-vertex-layout-fvf-local)。DUV8 未展开；有效配置、生产绑定、候选映射和验收待证，下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="h20-task"></a>M08-S2-H20 — H20a/H20b；[queue H20](../../plans/m08-device/queue-001.md#L23)；PendingExpansion。
  - [x] [显存纹理包装整类六键与直接接缝](methods-h20-vidmem-texture.md#h20-vidmem-texture-review)（H20a 五键、H20b 一条件键），[局部权威账](index.md#h20-vidmem-texture-local)。已定位显式差集为零；H17／H18／H76 等接缝不重计，正式支持、生产绑定、候选等价与验收待证，下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="h21-task"></a>M08-S2-H21 — H21；[queue H21](../../plans/m08-device/queue-001.md#L24)；PendingExpansion。
  - [x] [整类三签名及直接接缝](methods-h21-delay-computed-bounds.md#h21-delay-computed-bounds-review)，[局部权威账](index.md#h21-delay-computed-bounds-local)。普通显式差集归零；有效条件、实例归属、C5 生产绑定与双架构验收待证，下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="h22-task"></a>M08-S2-H22 — H22a/H22b；[queue H22](../../plans/m08-device/queue-001.md#L25)；PendingExpansion。
  - [x] [普通 GPU marker 自有六签名](methods-h22-gpu-marker.md#h22-gpu-marker-review)：H22a 五键、H22b 一键；[权威局部账](index.md#h22-gpu-marker-local)。H02 B31/B32 只回链；H23/H24 不并入。正式映射、有效配置、生产绑定及验收待证，下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="h23-task"></a>M08-S2-H23 — H23；[queue H23](../../plans/m08-device/queue-001.md#L26)；PendingExpansion。
  - [x] [聚合头文本包含、可见性及直接消费者](support-h23-h24-hardware-header-resource.md#h23-h24-hardware-support-review)，与 H24 共一支持包、保留本组归属；见[权威局部账](index.md#h23-h24-hardware-support-local)。下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
- [ ] <a id="h24-task"></a>M08-S2-H24 — H24；[queue H24](../../plans/m08-device/queue-001.md#L27)；PendingExpansion。
  - [x] [RC 文本包含、资源 ID 与直接消费边](support-h23-h24-hardware-header-resource.md#h23-h24-hardware-support-review)，与 H23 共一支持包、保留本组归属；见[权威局部账](index.md#h23-h24-hardware-support-local)。下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
[H23／H24 静态关组](index.md#h23-h24-static-local)（两原组分别记账，正式子门不改）。

<a id="h25-shared-config"></a>

[H25 静态关组](index.md#h25-h78-h79-static-local)，正式子门不改。
- [ ] M08-S2-H25 — H25；[queue H25](../../plans/m08-device/queue-001.md#L28)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。

  **共享配置支持（有限静态证据）。** 物理归属 [H25 / B](../../inventory/m08-device/files-001.md#L42)，`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj` 1–136。只核项目声明；同次 PCH、目标声明分别落 [H78](checklist-004.md#h78-pch-support)、[H79](checklist-004.md#h79-shader-target-support)，不合并组键。`hw.rc` 仅取直接接线，留原 H24；不审项目所列其他编译单元或 transitive includes。

  | 证据 | 源声明（不等于求值或执行） |
  | --- | --- |
  | H25 2–41、134–136 | `Build` 默认目标；Debug/Release 各声明 Win32、x64、arm64。`StaticLibrary`、`CLRSupport=false`、`TargetName=hw`；显式导入顺序为 C++ Default.props → `$(WpfCppProps)` → C++ props → 本地 `ShaderAssemblies.targets` → C++ targets。六组合不是六格通过。 |
  | H25 42–59、60–133 | `ClCompile` 默认 PCH `Use`/`precomp.hpp`，`precomp.cpp` 声明为 `Create`；C++ 增补当前项目目录和 `ResourceFileIncludePath`，RC 增补同一资源路径。60–130 是本地编译项；`hw.rc` 是 `ResourceCompile`，`$(IntermediateOutputPath)hw.res` 是 `AdditionalLinkerInputs` 声明，均非产物证据。 |
  | 直接 props 线索 | `eng/WpfArcadeSdk/Sdk/Sdk.props:55` 指向 `Wpf.Cpp.props`；后者 6–21 声明 v143、SDK 版本和 `Architecture`（Win32→x86、x64/arm64 沿 `Platform`，空值回退 x64）。`core/Directory.Build.Props:2` 向上导入，`WpfGfx/Directory.Build.Props:2–3` 再引 `Graphics.props`；后者 4–6、33–38、62–92 声明 `UseDirectXMath=true`、Debug `PERFMETER=1`、条件 `DIRECTXMATH`，非 StaticLibrary 的 Link 条件及非 XM 路径的 D3DX SDK 路径 `Unavailable`。这不是六组合有效宏表或 SDK 实装确认。 |

  **实际绑定待证（原 owner H25）。** 未解析外部 C++ props/targets、全局属性和覆盖顺序。缺最终配置/平台映射、有效宏及 include 路径，故不能判定哪个条件分支或路径生效；后续须逐配置核有效导入及项目项元数据，并与 H78/H79 的消费边对照。无新增方法键，不推零方法、生成豁免或任何产物。结转见[模块权威账](index.md#h25-support-local)。

<a id="h26-geometry-stream-buffer"></a>
- [ ] M08-S2-H26 — H26a/H26b；[queue H26](../../plans/m08-device/queue-001.md#L29)；PendingExpansion。[容量与区段选择九键](methods-h26-geometry-stream-buffer.md#h26-geometry-stream-review) · [资源生命周期十二键](#h26-buffer-resource-lifecycle) · [锁／解锁六键](#h26-buffer-lock-unlock) · [索引复制、写入及归还一键](#h26-index-copy-review) · [三维几何流渲染器十四键](methods-h26-geometry-renderer.md#h26-renderer-review) · [权威局部结转](index.md#h26-renderer-local)。组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
<a id="h26-buffer-resource-lifecycle"></a>

### H26／P／C5：顶点与索引缓冲资源生命周期（12 键）

[原文件键](../../inventory/m08-device/files-001.md#L43) · [G→L→A](../../plans/m08-device/dependencies.md#每组通用风险前置键) · [容量九键](methods-h26-geometry-stream-buffer.md#h26-geometry-stream-review)。本节兼方法、review 与待证组账。`a` 为 `hw3dgeometrystreambuffer.cpp`，`b` 为 `Hw3DGeometryStreamBuffer.h`；配对声明不另计。

| 顶点工厂与对象（3 键） | 定义／声明 | 有限静态结论 |
|---|---|---|
| [x] H26a:188 `HRESULT CHwD3DVertexBuffer::Create(CD3DResourceManager*, CD3DDeviceLevel1*, UINT, CHwD3DVertexBuffer** const)` | a:187–217／b:129–134 | 先清出参；分配后加一引用，再初始化，成功转交该引用；失败走局部引用清理。 |
| [x] H26a:229 `CHwD3DVertexBuffer::CHwD3DVertexBuffer(UINT)` | a:229–236／b:154 | 字节容量传定位器；原生指针置空，锁标志为 false。 |
| [x] H26a:248 `CHwD3DVertexBuffer::~CHwD3DVertexBuffer()` | a:248–251／b:155 | 对成员走 `ReleaseInterfaceNoNULL`；不在此做锁操作。 |

| 顶点初始化、释放与借用（3 键） | 定义／声明 | 有限静态结论 |
|---|---|---|
| [x] H26a:263 `HRESULT CHwD3DVertexBuffer::Init(CD3DResourceManager*, CD3DDeviceLevel1*)` | a:262–285／b:157–160 | 以定位器容量创建 `WRITEONLY` 与 `DYNAMIC`、FVF 0、`DEFAULT` 池缓冲；成功后才将管理器和同一容量交基类登记。 |
| [x] H26a:300 `void CHwD3DVertexBuffer::ReleaseD3DResources()` | a:299–311／b:174 | 管理器回调边；断言已失效或引用数为 0、有效标记一致且未锁，再经 `ReleaseInterface` 释放成员；断言不作生产保证。 |
| [x] H26b:150 `IDirect3DVertexBuffer9* CHwD3DVertexBuffer::GetD3DBuffer() const` | b:150–151 | 直接借用成员指针，不加引用，也不判有效性。 |

| 索引工厂与对象（3 键） | 定义／声明 | 有限静态结论 |
|---|---|---|
| [x] H26a:424 `HRESULT CHwD3DIndexBuffer::Create(CD3DResourceManager*, CD3DDeviceLevel1*, UINT, CHwD3DIndexBuffer** const)` | a:423–451／b:200–205 | 加引用、初始化后才写出参，成功转交该引用；失败走局部引用清理。与顶点不同，本体入口不清出参，不把失败出参记为空。 |
| [x] H26a:464 `CHwD3DIndexBuffer::CHwD3DIndexBuffer(UINT)` | a:464–471／b:229 | 字节容量传定位器；原生指针置空，锁标志为 false。 |
| [x] H26a:483 `CHwD3DIndexBuffer::~CHwD3DIndexBuffer()` | a:483–486／b:230 | 对索引成员走 `ReleaseInterfaceNoNULL`；不在此做锁操作。 |

| 索引初始化、释放与借用（3 键） | 定义／声明 | 有限静态结论 |
|---|---|---|
| [x] H26a:498 `HRESULT CHwD3DIndexBuffer::Init(CD3DResourceManager*, CD3DDeviceLevel1*)` | a:497–520／b:232–235 | 以定位器容量创建 `WRITEONLY` 与 `DYNAMIC`、`INDEX16`、`DEFAULT` 池缓冲；成功后才将管理器和同一容量交基类登记。 |
| [x] H26a:535 `void CHwD3DIndexBuffer::ReleaseD3DResources()` | a:534–546／b:249 | 与顶点回调同类前提和断言；经 `ReleaseInterface` 释放索引成员，不能代替实际失效顺序证据。 |
| [x] H26b:225 `IDirect3DIndexBuffer9* CHwD3DIndexBuffer::GetD3DBuffer() const` | b:225–226 | 直接借用成员指针，不加引用，也不判有效性。 |

**待证（原 owner H26）。** 仅回链 [H02/B36](#h02-b36) 设备创建边；定位器、配对声明、基类／管理器与共享清理边不重计。`PERFMETER` 的 `GetPerfMeterTag`（b:162–167、237–242）、分配声明（b:126、197）及 `IFCOOM`／`IFC`／`RRETURN`、断言、释放助手的实际绑定只标待证，不计入本包。实际管理器失效与析构归还次序、借用有效期、失败出参观察、生产配置及托管映射未验收。锁／解锁见下节；写入、提交与渲染器不在本节。组及三个子门仍未完成。

<a id="h26-buffer-lock-unlock"></a>

### H26／P／C5：顶点与索引缓冲锁／解锁（6 键）

[原文件键](../../inventory/m08-device/files-001.md#L43) · [G→L→A](../../plans/m08-device/dependencies.md#每组通用风险前置键) · [定位器](methods-h26-geometry-stream-buffer.md#h26-geometry-stream-review) · [资源生命周期](#h26-buffer-resource-lifecycle)。按顶点、索引各三键核读；`a` 为实现文件，`b` 为头文件。配对声明、定位器及生命周期仅回链。

| 已核定义键与签名 | 定义／声明 | 有限静态结论 |
|---|---|---|
| [x] H26a:323 `HRESULT CHwD3DVertexBuffer::Lock(UINT, UINT, void ** const, UINT * const)` | a:322–383／b:136–141 | 以调用方步幅查容量，推进区段后将起始字节、申请字节数和标志传给原生顶点缓冲；通过地址检查才置锁标志。 |
| [x] H26a:395 `HRESULT CHwD3DVertexBuffer::Unlock(UINT)` | a:394–411／b:146–148 | 原生解锁成功后先回报实际使用顶点数、缩写已登记的区段字节数，再清锁标志。 |
| [x] H26b:143 `bool CHwD3DVertexBuffer::Locked() const` | b:143–144 | 只读包装层锁标志，不查询原生状态。 |
| [x] H26a:558 `HRESULT CHwD3DIndexBuffer::Lock(UINT, WORD ** const, UINT *)` | a:557–617／b:208–212 | 以 `sizeof(WORD)` 查容量并推进区段；通过 `void **` 转交地址出参，传同类字节区段与标志；通过地址检查才置锁标志。 |
| [x] H26a:629 `HRESULT CHwD3DIndexBuffer::Unlock()` | a:628–641／b:223 | 原生解锁成功后清锁标志；不接收使用量，本方法不改写区段记录。 |
| [x] H26b:220 `bool CHwD3DIndexBuffer::Locked() const` | b:220–221 | 只读包装层锁标志，不查询原生状态。 |

**普通状态与失败归还。** 两种 `Lock` 都在原生调用前由定位器登记区段并写起始元素；可追加时用 `D3DLOCK_NOOVERWRITE`，回绕时用 `D3DLOCK_DISCARD`。超容量从 `WGXERR_INSUFFICIENTBUFFER` 分支退出，不推进、不预清两项出参。原生 `Lock` 直接失败时，包装层不回滚已登记区段或已写起始元素，也不替原生接口保证地址出参。原生报成功但地址检查不通过时，先尝试原生 `Unlock`（不以其结果覆盖本分支），再清地址出参并走 `D3DERR_DRIVERINTERNALERROR`；不置锁标志，也不回滚起始元素或区段。显式 `Unlock` 失败在状态更新前退出，保留包装层锁标志；顶点不回报使用量。两类方法均不释放缓冲成员引用。

**待证（原 owner H26）。** 锁前后断言仅说明调用前提；`IFC`／`IGNORE_HR`／`RRETURN` 的实际生产绑定、失败时原生锁是否已归还、调用方后续归还与管理器／析构时序、实际出参与候选映射均未验收。`CopyFromInputBuffer`、写入、提交和渲染器不计入本包；组及三个子门不变。

<a id="h26-index-copy-review"></a>

### H26／P／C5：索引输入复制、写入及归还（1 键）

[原文件键](../../inventory/m08-device/files-001.md#L43) · [G→L→A](../../plans/m08-device/dependencies.md#每组通用风险前置键) · [锁／解锁](#h26-buffer-lock-unlock) · [资源生命周期](#h26-buffer-resource-lifecycle)。只记原生普通路径及返回合同。

| 已核定义键与签名 | 定义／声明 | 有限静态结论 |
|---|---|---|
| [x] H26a:657 `HRESULT CHwD3DIndexBuffer::CopyFromInputBuffer(const UINT*, UINT, UINT* const)` | a:656–697／b:214–218 | 将计数、局部 `WORD*` 地址及调用方起始索引出参交给 `Lock`。锁成功后按输入顺序逐项转为 `WORD` 写入，不重排；转换一致性在源码中以 `Assert` 表达，不另记为生产校验。 |

**写入交还及同职责余项。** 清理按包装层 `m_fLocked` 决定是否调用 `Unlock`；已有失败结果保留，前序成功时以解锁结果返回。起始索引由 `Lock` 写出，本方法不另置空或回滚；解锁及失败后的状态沿用已审配对合同，本方法不转交或释放缓冲引用。H26a:857–865 只作调用边：传入当前索引流片段、复制数量和起始索引出参，调用通过后才推进已处理索引计数并给出图元数；不将调用者定义计入本包。与头文件的索引缓冲类成员对照，此职责下没有另一个未记的普通显式定义；配对声明、锁标志读取、定位、锁／解锁及生命周期均不重计。

**待证（原 owner H26）。** `IFC`／`THR`／`RRETURN`／`Assert` 的生产绑定、实际出参与归还状态、资源寿命、候选映射和验收仍待证。条件计量与宏保留原归属；顶点填充、设备提交及渲染器类簇不计入本包。

- [ ] M08-S2-H27 — H27a/H27b；[queue H27](../../plans/m08-device/queue-001.md#L30)；PendingExpansion。[整类逐签名证据](methods-h27-bitblt-device-bitmap.md#h27-bitblt-device-bitmap-review) · [权威局部结转及待证](index.md#h27-bitblt-device-bitmap-local)。普通显式定义无余键；组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
<a id="h28-task"></a>
- [ ] M08-S2-H28 — H28a/H28b；[queue H28](../../plans/m08-device/queue-001.md#L31)；PendingExpansion。[六键及交接旁证](methods-h28-bitmap-brush.md#h28-bitmap-brush-review) · [权威局部结转及待证](index.md#h28-bitmap-brush-local)。组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。
<a id="h29-task"></a>
- [ ] M08-S2-H29 — H29a/H29b；[queue H29](../../plans/m08-device/queue-001.md#L32)；PendingExpansion。[键、插入与淘汰证据](methods-h29-bitmap-cache.md#h29-bitmap-cache-review) · [权威局部结转及待证](index.md#h29-bitmap-cache-local)。整组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批；保留原methodId、分支及去重。
  - [ ] 逐签名每批1–5方法只读审查；完成支持/生成合同及映射缺口处置。
  - [ ] 方法、review、问题/待证和父项同步，更新唯一续接并回读。

<a id="h02-b01"></a>
## H02 / B01：`CD3DDeviceLevel1` 创建首片

[组任务](#L13) · [模块权威账](index.md#h02-local) · [物理文件 H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [候选 C0](../../plans/m08-device/mapping.md#L11) · [串行索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。本节兼方法、review 与待证账。仅审普通初始化、兼容性及资源寿命。

- **归属与去重。** H02a `core/hw/d3ddevice.cpp` 的三个定义各计一次；H02b `core/hw/d3ddevice.h` 的公共静态声明及私有构造/Init 声明不重计。未找到既有首片方法键，以下用 `H02-B01/M001–M003` 按本片定义顺序登记，不是文件级完整编号。PCH、计量/分配宏及直接调用边不计方法；`DBG_STEP_RENDERING` 和 `DBG` 是各自定义体内分支，不增签名。
- [x] H02-B01/M001 `HRESULT CD3DDeviceLevel1::Create(IDirect3DDevice9 *pID3DDevice, const CDisplay *pPrimaryDisplay, IMILPoolManager *pManager, DWORD dwBehaviorFlags, CD3DDeviceLevel1 ** const ppDevice)`（H02a:182–222；H02b:105–111）：封装调用方传入的设备，不在此创建底层 D3D 设备。先清出参，分配后调用 `Init`；失败直接 `delete` 并清出参，不经依赖池管理器已接通的 `Release`；成功才 `AddRef` 交付。
- [x] H02-B01/M002 `CD3DDeviceLevel1::CD3DDeviceLevel1(IMILPoolManager *pManager, DWORD dwBehaviorFlags)`（H02a:233–299；H02b:764–767）：向池资源基类传管理器，记录行为标志；设备/Ex、当前目标和缓冲指针初始为空，渲染目标探测状态未初始化、缓存 token 无效。计量计数受 `g_pMediaControl` 控制，调试步进成员受 `DBG_STEP_RENDERING` 控制；实际设备绑定留给 `Init`。
- [x] H02-B01/M003 `HRESULT CD3DDeviceLevel1::Init(IDirect3DDevice9 *pID3DDevice, const CDisplay *pDisplay)`（H02a:313–586；H02b:769–772）：先初始化资源管理器，再取显示适配器标识和设备能力；非软件设备低于 PS 2.0 则拒绝，软件设备初始化临界区，非软件设备取显示分级。各向异性上限为零时归一为 1；进入设备作用域后持有 D3D9 引用、可选查询 Ex 并选池。驱动检查有配置和 SW/REF 条件，`DBG` 下可限图元计数。随后取得后缓冲及显示模式，调用格式和多重采样探测，再初始化状态、共享数据、字形库及 IB/VB，调用 Level 1 自检并登记消息。显示模式返回 `D3DERR_DEVICELOST` 时换为 `WGXERR_DISPLAYSTATEINVALID`；清理路径释放临时 `IDirect3D9`，失败再释放已持有的设备接口，最后经 `HandleDIE` 返回。只证调用与本体中的顺序，不审这些被调方法。
- **待证（H02 唯一归属）。** E1 `mapping=NeedsEvidence`：限候选 `Core/` 查原类名未见命中；`Direct3D9Device.cs:501–513` 实见构造时创建管理器并记录设备/Ex/后缓冲，`Direct3D9DeviceManager.cs:479–525` 实见工厂委托、分段初始化及初始化失败时 `Dispose`。这不是原 `HRESULT`/出参、池引用交付和部分初始化清理合同的逐签名映射，不判等价或缺实现；后续取证需对照生产工厂绑定、引用交付与失败清理。E2：H02a:34–35,44–48、H02b:103 仅证可见 PCH/计量/分配入口；宏展开、实际配置及架构绑定待证。未登记问题不表示无缺陷。
- **B01 交付快照。** 3 个静态 Reviewed（H02a 3、H02b 0；三处配对声明）。现状见[模块权威账](index.md#h02-local)。

<a id="h02-b02"></a>
## H02 / B02：纹理格式能力

[组任务](#L13) · [权威汇总](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅审普通纹理格式的探测、缓存读取与选择。H02a 的两个定义及 H02b 的三个内联定义各计一次；配对声明、成员字段、托管候选及外组消费边不重计，不复审 B01 `Init`。

- [x] H02-B02/M001 `void CD3DDeviceLevel1::GatherSupportedTextureFormats(IDirect3D9 *pd3d9)`（H02a:598–694；H02b:774–776）：`Init` 已取得显示模式和临时 D3D9 接口后调用本方法（H02a:467–489）。七次探测均以适配器序号、设备类型、显示模式格式、`Usage=0` 和 `D3DRTYPE_TEXTURE` 为前提；`SUCCEEDED` 写入三个独立的 A8/P8/L8 标志，并自高精度向下写入五个格式映射（H02b:970–979）。`A32B32G32R32F` 成功取 `PRGBA128bppFloat`，失败取 `Undefined`；RGB 浮点槽直接共用该映射。`A2R10G10B10` 失败回退 RGB 浮点槽，`A8R8G8B8` 失败回退 PRGBA 浮点槽；`X8R8G8B8` 失败优先取非 `Undefined` 的 PBGRA 槽（含其浮点回退），否则取 BGR101010 槽。不创建纹理、不转移接口所有权，也不逐次向 `Init` 返回探测 HRESULT。
- [x] H02-B02/M002 `HRESULT CD3DDeviceLevel1::GetSupportedTextureFormat(MilPixelFormat::Enum fmtBitmapSource, MilPixelFormat::Enum fmtDestinationSurface, bool fForceAlpha, MilPixelFormat::Enum &fmtTextureSource) const`（H02a:4476–4584；H02b:513–522）：按强制 Alpha 或源格式带 Alpha 决定是否保留 Alpha。目标为 BGR101010 时，RGB128 浮点源按 Alpha 选两个浮点槽；其余源仅在 ≤32 bpp 且无需 Alpha 时选 BGR101010 槽，否则用 PRGBA 浮点槽。其他目标按 Alpha 选 PBGRA32/BGR32 槽。只读缓存并写出参，`Undefined` 返回 `WGXERR_UNSUPPORTEDPIXELFORMAT`，其余返回 `S_OK`；断言不另计签名。外组 `hwbitmapcolorsource.cpp:1206–1229` 实见边框模式强制 Alpha、且允许回退时把选型失败转为 `E_NOTIMPL`；不审调用方本体或实际回退目标。
- [x] H02-B02/M003 `bool CD3DDeviceLevel1::SupportsD3DFMT_A8() const`（H02b:556）：只读 A8 探测标志，无重探测；供字形 Alpha 纹理首选。
- [x] H02-B02/M004 `bool CD3DDeviceLevel1::SupportsD3DFMT_P8() const`（H02b:557）：只读 P8 探测标志；字形消费端在 A8/L8 均不可用时才取 P8，并另设线性调色板。
- [x] H02-B02/M005 `bool CD3DDeviceLevel1::SupportsD3DFMT_L8() const`（H02b:558）：只读 L8 探测标志；字形消费端在 A8 不可用时优先于 P8。三项共享外组消费证据 `d3drenderstate.cpp:1577–1612`；探测顺序 A8/P8/L8 不是选择优先级 A8/L8/P8，三项均不可用时由消费端返回 `E_FAIL`，不审其本体。

- **候选证据（限 `WpfGfxShape/Code/WpfGfxShape/Core/`）。** M001：`Direct3D9Objects.cs:248–288,328–348` 实见两个管理器工厂传入 `CheckDeviceFormat` 及其原生转发；`Direct3D9DeviceManager.cs:505–517,758–771` 实见初始化调用、无委托时直接返回；有委托时 `Direct3D9TextureFormatSupport.cs:103–162` 按相同七项及回退顺序、用非负 HRESULT 形成记录，`Direct3D9Device.cs:1003–1007` 写回。M002：同文件 1202–1238 实见相同选槽分支及未定义错误路径；M003–M005：738–763 实见对应记录字段的读取，1157–1181 实见字形顺序。仅证所读代码与直接边，不判逐格式、ABI 或运行等价。
- **待证（H02 唯一归属）。** E1/E2 原项保留。B02 补证：候选缺委托时不写缓存，读取会沿现有值（初始记录为默认值）；原 `Init` 在取得 D3D9 接口后必调用探测。两个已核工厂均传入委托，未证其他构造路径能否到达格式消费者；如可达，默认标志/映射会表现为不支持。后续仅在另行授权的验收中核对实际工厂与架构绑定、格式元数据与状态交付，按相同探测输入核对标志、回退选型及 `Undefined` 错误；本轮不执行验证、不将差异判作已确认问题。
- **B02 批界。** 本批不含多重采样（另见 [B03](#h02-b03)）、其他能力、通用状态、设备丢失和释放；正式门和运行状态见[权威汇总](index.md#h02-local)。

<a id="h02-b03"></a>
## H02 / B03：多重采样能力与回退

[组任务](#L13) · [权威汇总](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。单批核正常图形探测、缓存及降级状态；新增静态 Reviewed **5 项（H02a 3、H02b 2）**。三处配对声明、配置/能力辅助边、候选及外组消费边不计；B01 `Init` 和构造只回连，不重计。

- [x] H02-B03/M001 `D3DMULTISAMPLE_TYPE CD3DDeviceLevel1::GetMaxMultisampleTypeWithDepthSupport(IDirect3D9 *pd3d, D3DFORMAT d3dfmtTarget, D3DFORMAT d3dfmtDepth, D3DMULTISAMPLE_TYPE MaxMultisampleType) const`（H02a:711–757；H02b:778–783）：从上限逐级降到 2，按同一适配器/设备类型和窗口模式先测目标；同格式时免第二次探测，否则深度也须成功。不取质量级数；无匹配返回 `D3DMULTISAMPLE_NONE`。16 倍上界在本体中为断言。
- [x] H02-B03/M002 `void CD3DDeviceLevel1::GatherSupportedMultisampleTypes(IDirect3D9 *pd3d)`（H02a:770–820；H02b:785–787）：`Init` 在纹理格式探测后调用（H02a:487–495）；以 LDDM 共享资源能力位决定默认 4 倍或无采样（H02b:547，`HwCaps.h:31–37`），可由 HKLM `Software\Microsoft\Avalon.Graphics` 的 `MaxMultisampleType` 覆盖。`display.cpp:150–190,221–228,238–267` 只作为直接边：读失败保留默认值，临时注册表键由作用域关闭。先以 D24S8 自配对收紧上限（H02a:42），再分别探测 X8R8G8B8/A8R8G8B8/A2R10G10B10 并写三槽（H02b:981–983）。借用 `IDirect3D9` 只查询，不创建设备表面或转移引用。
- [x] H02-B03/M003 `D3DMULTISAMPLE_TYPE CD3DDeviceLevel1::GetSupportedMultisampleType(MilPixelFormat::Enum fmtDestinationSurface) const`（H02a:4596–4619；H02b:524–526）：只读 BGR32/PBGRA32/其余分支的 BGR101010 槽；最后一支断言目标为 BGR101010，不二次探测。
- [x] H02-B03/M004 `bool CD3DDeviceLevel1::ShouldAttemptMultisample() const`（H02b:564–569）：仅当失败标志未置且 Tier ≥ 2.0 才允许尝试；不保证缓存有非零采样。
- [x] H02-B03/M005 `void CD3DDeviceLevel1::SetMultisampleFailed()`（H02b:571）：置设备级标志（构造初始为假，H02a:245）；本批所核路径不清除此标志、不改探测缓存。

- **直接消费及寿命边（不计签名）。** `hwsurfrt.cpp:237–268,395–417`：启用 AA 且允许尝试才取缓存；启用采样时遇 `D3DERR_OUTOFVIDEOMEMORY`，降为无采样、先清当前 3D 目标借用，再释放持有的中间多采样表面（若有）并重试。仅 `Begin3DInternal` 成功且实际采样与请求不同才置失败标志，失败返回本身不置位。不扩审目标本体或一般释放。
- **候选及待证（H02 唯一归属，E1/E2 保留）。** `Core/Direct3D9DeviceManager.cs:505–517,773–787` 见初始化调用及无探测委托时不写缓存；`Direct3D9MultisampleSupport.cs:17–99` 见同批格式/深度探测、回退和注册表读取；`Direct3D9HardwareCapabilities.cs:73–76` 见共享资源能力位。`Direct3D9Objects.cs:248–288,350–369` 的两个工厂均接原生探测边，但仅显示集工厂提供注册表读取，硬件目标工厂沿默认上限（`Abi/HardwareRenderTargetExports.cs:140–146` 有直接创建边）。`Direct3D9Device.cs:937–955,1184–1199,1240–1249` 见写回、读取和失败标志；`Direct3D9SurfaceRenderTarget.cs:4110–4139,4194–4208,4490–4494` 见回退时清活动引用、处置中间表面并在成功降级后置位。配置覆盖可达性、注册表读值口径、第三槽分支断言差异和实际设备/架构绑定仍待证；不据此判等价、缺实现或已确认问题。B03 止于这些直接边。

<a id="h02-b04"></a>
## H02 / B04：渲染目标格式检查

[组任务](#L13) · [权威汇总](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。`GetRenderTargetFormatTestEntry` 所属职责合为一批：槽位、检查、实际探测、GetDC、调试断言及直接状态/释放边。新增静态 Reviewed **5 项（H02a 5、H02b 0）**；五处配对声明、成员字段、条件分支、通用被调方法及候选边不重计。B01 构造只回连：三槽的 `hrTest`、`hrTestGetDC` 均初始化为 `WGXERR_NOTINITIALIZED`（H02a:255–260；H02b:97–100,949–951）。

- [x] H02-B04/M001 `HRESULT CD3DDeviceLevel1::TestRenderTargetFormat(D3DFORMAT fmtRenderTarget, TargetFormatTestStatus *pFormatTestEntry)`（H02a:1016–1235；H02b:794–797）：取临时 `IDirect3D9` 和设备创建参数，仅 HAL 按适配器序号、显示格式和目标格式匹配 D24S8。`DBG_ANALYSIS` 下先置临时成功值以通过创建端断言。无焦点窗口时创建 128×128 无采样可锁定目标；有窗口则创建同尺寸、单后缓冲、窗口化 COPY/立即呈现的可锁定附加交换链，取后缓冲 0 并单独测 GetDC。随后绑定目标、解除深度模板表面绑定、创建同尺寸无采样 BGRA32 可锁定纹理（`m_ManagedPool`），以默认预乘混合绘制。记录探测结果；显存不足、内存不足、驱动内部错误仍返本次失败，但只将 `hrTest` 重置为未测；其他失败仅在 GetDC 槽未初始化时补写该槽。共同清理按表面、纹理、交换链、`IDirect3D9` 顺序释放局部引用，不显式恢复旧目标。
- [x] H02-B04/M002 `void CD3DDeviceLevel1::TestGetDC(CD3DSurface * const pD3DSurface, TargetFormatTestStatus * const pFormatTestEntry)`（H02a:1351–1375；H02b:802–805）：断言 GetDC 槽原未测，记录 `GetDC` HRESULT；归还非空 HDC，不把结果作为主探测返回，也不以归还结果覆盖缓存。`d3dsurface.cpp:201–250` 仅证获取端会重解释 `E_FAIL` 并归还未交付的 HDC。
- [x] H02-B04/M003 `HRESULT CD3DDeviceLevel1::GetRenderTargetFormatTestEntry(D3DFORMAT fmtRenderTarget, TargetFormatTestStatus * &pFormatTestEntry)`（H02a:1500–1534；H02b:789–792）：先清出参，在已进入设备的前提下按 X8R8G8B8/A8R8G8B8/A2R10G10B10 借出对应设备成员；其他格式返回 `E_INVALIDARG`，不做探测、不转移引用。
- [x] H02-B04/M004 `HRESULT CD3DDeviceLevel1::CheckRenderTargetFormat(D3DFORMAT fmtRenderTarget, HRESULT const ** const pphrTestGetDC)`（H02a:1547–1587；H02b:241–244）：设备作用域内先查槽，成功才按需写出 GetDC 槽的借用地址（不是值快照）；未测才探测，已有失败返回该失败，已有成功不重测并从本入口的 `S_OK` 路径退出。失败有适配器诊断。`hwdisplayrt.cpp:79–103` 在主检查成功后仅非 HAL 呈现路径要求该槽已测（断言），GetDC 失败则拒绝硬件目标；不扩大到呈现本体。
- [x] H02-B04/M005 `void CD3DDeviceLevel1::AssertRenderFormatIsTestedSuccessfully(D3DFORMAT fmtRenderTarget)`（H02a:1600–1625；H02b:246–248）：仅 `DBG_ANALYSIS` 进入设备作用域、取槽并断言主结果已测且成功，不触发探测。回连创建目标、创建附加链及硬件表面目标入口（H02a:1901,1984；`hwsurfrt.cpp:51`），与 M001 的临时成功值成对；配置未绑定。

- **直接状态与释放边（不计签名）。** H02a:2770–2875：切换目标会结束已有场景，更新视口/裁剪与变换并开始场景，失败时清当前目标借用；绘制助手要求已入场景，以最近邻纹理状态提交扇形（H02a:4352–4459）。实际表面资源释放时，`d3dsurface.cpp:151–170` 先通知设备再释放底层接口；若仍是当前目标，H02a:2891–2926 清借用、按需结束场景、尝试切哑后缓冲并清深度模板使用。这里不将局部引用释放等同于底层即时释放，不展开通用状态或设备销毁。
- **候选与待证（E1/E2，均不勾）。** `Core/Direct3D9Device.cs:280–285,1977–2273` 与 `Direct3D9Surface.cs:10–73,490–527` 可见三槽、对应探测参数、缓存及 HDC 归还；托管 GetDC 已缓存时跳过重测，原生 `TestGetDC` 仍调用且断言槽未初始化。托管返回可空 HRESULT 值而非借用指针，显示端只拒绝负值（`Direct3D9SurfaceRenderTarget.cs:619–637`）。托管探测在绑定后显式包住场景，`EndScene` 失败只覆盖此前成功的结果，外层 `finally` 处置表面、纹理、交换链；释放通知与哑后缓冲切换另见 `Direct3D9Surface.cs:552–565`、`Direct3D9Device.cs:2519–2565`。这些直接边不证明原托失败优先级、重试后 GetDC、释放时机及断言合同等价；`Direct3D9Objects.cs:248–274` 仅证显示集工厂接格式检查候选，其他入口、委托可达性、`DBG_ANALYSIS` 和实际 x86/x64 配置绑定均待证。不判缺实现，不确认问题。B04 止于本职责，Level 1 通用自检、驱动策略及设备丢失/释放不在本批。

<a id="h02-b05"></a>
## H02 / B05：Level 1 基本能力与渲染状态自检

[组任务](#L13) · [权威汇总](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。本片仅核普通图形接口、局部资源责任和返回。两个本体均在 H02a，只计定义；配对声明、局部宏、候选和直接引用边不重计。

- [x] H02-B05/M001 `HRESULT CD3DDeviceLevel1::TestLevel1Device()`（H02a:1247–1338；H02b:799–800）：先验已采集的能力，再分 0/1 个纹理遮罩两轮；每轮先设预乘 Alpha 纯色状态，再以 `TBM_DEFAULT` 验 None/Diffuse/Specular × 最近邻/线性/三线性。局部 `IFC_RSCHECK` 首次遇到失败即记录并转清理；两轮成功后按 SW/其他设备记录成功。仅设置状态，不提交绘制、不验证像素，也不保存或恢复整组状态。清理无本地资源释放；HAL 失败时除显存不足、内存不足和驱动内部错误外，尝试禁用适配器且不以禁用结果覆盖原 HRESULT；最终 `RRETURN(hr)`。
- [x] H02-B05/M002 `HRESULT HwCaps::CheckDeviceLevel1(const D3DCAPS9 &caps)`（H02a:1388–1488；`HwCaps.h:25–28` 配对声明）：只读能力快照。拒绝强制 2 次幂且不支持条件 NPOT、仅方形纹理、少于两个混合级或同时纹理；非 SW 还需颜色通道写掩码。源混合须 ZERO/ONE/SRCALPHA/INVDESTALPHA，目标须 ZERO/ONE/INVSRCCOLOR/INVSRCALPHA；BLENDFACTOR 非必需。首个不满足项记录诊断并返回 `E_FAIL`，全部满足返回 `S_OK`；不取得资源。`HwCaps.h:39–52` 的 SW 类型和颜色写使能位仅读作判定边。

- **直接边（不计签名）。** `d3drenderstate.cpp:1409–1425,1449–1564`：纯色清着色器绑定并停用级 1；纹理路径清着色器绑定、设置采样/混合/颜色操作与纹理变换，按遮罩数配置附加级并停用后续级，失败沿状态助手返回。`d3dregistry.cpp:83–113` 的禁用边写适配器错误计数，不替代资源清理。H02a:556–585 的既有 B01 调用边证实 IB/VB 建好后才调用自检；自检失败跳过消息注册，由 `Init` 释放临时 D3D9 及已持有的 D3D9/Ex 接口，并经 `HandleDIE` 返回。`Create` 的失败对象清理由 B01 记账；不展开设备销毁、通用状态或丢失。引用路径不新增文件、组或覆盖键。
- **候选与待证（E1/E2，均不勾）。** `Core/Direct3D9Objects.cs:248–274` 可见该工厂绑定自检与禁用委托；`Direct3D9Level1DeviceTest.cs:7–17,35–298` 可见能力入口、纯色/纹理状态委托和负 HRESULT 短路，无采样委托时只做能力及纯色状态。`Direct3D9DeviceManager.cs:509–524,833–855` 可见自检调用、同类 HAL 排除条件、负 HRESULT 转异常以及初始化异常时 `Dispose`。仍待证完整能力位/状态顺序与过滤行为、禁用委托异常和原 HRESULT/托管异常及清理合同、其他入口可达性和实际 x86/x64 配置绑定。不判等价或缺实现，不登记问题。
- **交付快照。** B05 新增 2 个静态 Reviewed（H02a 2、H02b 0）；正式门不动，计数见[模块权威账](index.md#h02-local)。

<a id="h02-b06"></a>
## H02 / B06：创建期驱动兼容政策

[组任务](#L13) · [权威汇总](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。相邻上项为 B04 已审的格式断言，下项 `MarkUnusable` 属设备失效；同合同无第二个紧邻定义。配置、显示快照、诊断和裁剪能力读取仅作直接证据，不重计，不扩至通用状态、丢失或释放。

- [x] H02-B06/M001 `HRESULT CD3DDeviceLevel1::CheckBadDeviceDrivers(const CDisplay *pDisplay)`（H02a:1637–1694；H02b:807–809 私有配对声明）：断言已进入设备作用域且适配器序号与显示索引一致。先拒绝非近期驱动；仅在通过这一判定后才检查已标记的不兼容驱动，两条拒绝均以 `E_FAIL` 到清理出口，不改能力位。后者对 Intel 845G 和其他设备使用不同创建设备诊断（H02b:54–59，宏仅 `DBG==1` 有效）。通过检查即清除本地 `m_caps.RasterCaps` 的 `D3DPRASTERCAPS_SCISSORTEST`，不按厂商区分；注释给出历史裁剪伪影与无可测性能收益的背景。成功返回 `S_OK`；不获取或转移资源。H02b:598 的 `SupportsScissorRect` 只读该位，不是第二条政策定义。
- **调用与配置边。** B01 `Init`（H02a:418–440,577–585）在持有设备引用后、取后缓冲前执行政策；跳过标志为真或设备为 SW/REF 时，拒绝分支与裁剪能力屏蔽均不执行。失败沿既有 `Init` 清理／`HandleDIE` 返回。`d3dregistry.cpp:25,172–175,266–312` 可见跳过标志默认 `false`、访问器只读；限当前 WpfGfx 原生树检索该字段未见赋值入口，不能把 `DisableHWAcceleration` 当作该标志。`Display.h:436,473` 只读快照；`display.cpp:2659–2707,2922–2989` 可见不兼容标志来自独立显示判定（标识查询最终失败或 Intel 845G），近期标志来自通过前置检查后的 WDDM 或近期驱动检查；不将同名显示方法计入 H02。
- **候选与待证（E1/E2，均不勾）。** `Core/Direct3D9DeviceDriverWorkarounds.cs:7–25` 对跳过/SW/REF 原样返回，对非近期或不兼容标志返回通用失败，其余清裁剪位。`Direct3D9DeviceManager.cs:509–524,726–755` 的创建路径在探测纹理前调用；无显示集/空显示列表时直接返回，索引不符时抛显示状态无效；传入固定 `false`，成功回写能力，负 HRESULT 转异常并由外层处置设备。E1 待核显示快照来源、各入口的跳过/缺快照条件、诊断及原 HRESULT 与托管异常/清理是否等价；E2 待核生产工厂、实际 x86/x64 绑定及 DBG 诊断可达性。可见入口差异不外推为缺实现或已确认问题。
- **交付快照。** 仅新增 1 个静态 Reviewed（H02a 1、H02b 0）；未关闭正式门，未领取后继。

<a id="h02-b07"></a>
## H02 / B07：场景生命周期

[组任务](#L13) · [权威汇总](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅核场景配对、布尔状态和返回；下列两个无条件定义计入 H02a。H02b 两条私有配对声明、宏、候选、直接调用及共享错误边均不重计。

- [x] H02-B07/M001 `HRESULT CD3DDeviceLevel1::BeginScene()`（H02a:3775–3794；H02b:811）：断言未在场景内；调用设备 `BeginScene`，先走分配重试循环再由 `IFC` 检查最终 HRESULT。非负时才置 `m_fInScene=true`，失败保留原值；经 `HandleDIE` 返回。
- [x] H02-B07/M002 `HRESULT CD3DDeviceLevel1::EndScene()`（H02a:3805–3817；H02b:812）：断言已在场景内；调用设备 `EndScene`，无分配重试。非负时才清 `m_fInScene`，失败保留原值；同样经 `HandleDIE` 返回。

- **直接合同（不计签名）。** 构造初始为 false（H02a:265；字段 H02b:985）。两入口没有嵌套深度、断言之外的本地配对守卫、局部锁或 COM 引用转移；重复 Begin／未配对 End 不由该包装层提前返回固定 HRESULT。已进入设备作用域的切换调用在目标不变时不动场景，变更时按标志先 End、成功绑定后再 Begin，End 失败不进入绑定（H02a:2684–2738；普通目标回链 [B04](#h02-b04)）。重试条件仅回连 H02a:110–115 与 `d3dresource.cpp:1250–1274`：显存不足或 SW 设备的内存不足才尝试回收，以助手返回 true 为重试条件；不扩审资源回收。H02b:863–875 仅记录驱动内部错误并映射为 `WGXERR_DISPLAYSTATEINVALID`，其他 HRESULT 原样返回；不展开设备失效。
- **候选及待证（仍归 H02 E1/E2）。** `Core/Direct3D9Device.cs:2589–2624` 的两个入口经 Stdcall 槽 41/42，空设备抛 `ObjectDisposedException`，仅在非负结果时更新 `_inScene`，无配对断言和 Begin 重试；错误映射见 :1411–1420。候选普通目标切换 :2280–2340 按目标身份和场景标志避开重复配对；`Direct3D9SurfaceRenderTarget.cs:965–979` 仅在无外层场景时拥有配对，Begin 失败即返回，End 的 HRESULT 仅在先前绘制成功时覆盖结果。共享 wrapper 见 [M01 已审证据](../../reviews/m01-av/M01-E01-H243-H294.md)，不并入本组。E1 待证内存压力下的重试／最终返回、断言与空设备合同及失败后状态是否在实际调用入口等价；后续对照实际入口的调用次数、最终 HRESULT（或异常）和场景标志。E2 待核生产绑定与 x86/x64、调试配置下的适用性。不登记已确认问题，不扩审目标绑定、绘制、设备丢失或释放。

<a id="h02-b08"></a>
## H02 / B08：渲染目标绑定

[组任务](#L13) · [模块权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。两个无条件定义合为同一绑定职责；配对声明、[B04 格式探测](#h02-b04)、[B07 场景配对](#h02-b07)及下列直接边均不重计。

- [x] H02-B08/M001 `HRESULT CD3DDeviceLevel1::SetRenderTarget(CD3DSurface *pD3DSurface)`（H02a:2769–2876；H02b:257）：在设备作用域内按包装对象身份短路；同目标返回 `S_OK`，不重设状态或补开场景。目标变化时，若在场景中先 End，再取目标描述，以 `FreAssert` 检查底层表面非空后绑定槽 0；成功才登记新借用目标并清裁剪标志。用描述宽高生成原点为零的全表面视口，仅支持裁剪矩形时同步裁剪矩形缓存，再设视口和表面到裁剪空间变换，最后 Begin；失败走共同清理。
- [x] H02-B08/M002 `HRESULT CD3DDeviceLevel1::SetRenderTargetForEffectPipeline(CD3DSurface *pD3DSurface)`（H02a:2684–2753；H02b:1124）：同样按包装对象身份短路，变更时按场景标志先 End，先写描述、成功绑定槽 0 后再登记借用目标并清裁剪标志，然后直接 Begin。无普通入口的底层表面 `FreAssert`，不显式同步裁剪矩形缓存、设置视口或更新表面到裁剪空间变换；不把槽 0 绑定本身的视口/裁剪矩形重置与包装层缓存同步混为一谈。

- **状态、引用与错误边（不计签名）。** `d3drenderstate.h:454–480` 转发状态调用；`HwRenderStateManager.cpp:961–966,1392–1414` 可见裁剪矩形通知只写缓存、视口调用失败也记录请求视口；H02a:3931–3938,4069–4082 可见变换写入后提交固定功能状态。两个入口均要求已进入设备作用域，不为 `CD3DSurface` 包装对象增减引用；H02b:953–957 的当前目标字段是借用。`d3dsurface.cpp:152–170` 在释放底层引用前按用途撤销设备缓存使用。H02a:2890–2926 的清理只在有当前借用时作用：End 或槽 0 绑定失败时清的是旧借用（如有）；绑定后的视口、变换或 Begin 失败时清的是新借用。清理先清借用，按场景标志尽力 End、尝试绑定占位后缓冲，再解除关联深度模板使用（H02a:4910–4938）；不恢复描述、旧绑定或其他已写状态，不重开场景，清理失败不覆盖触发清理的 HRESULT，最终走 `HandleDIE`（H02b:863–875）。
- **调用与候选待证（H02 E1/E2）。** `hwsurfrt.cpp:3090–3124` 可见普通 2D/3D 目标选择；`BlurEffect.cpp:1092–1111,1407–1415` 可见效果中间目标与逐通道交替绑定，只作为调用证据。候选 `Core/Direct3D9SurfaceRenderTarget.cs:4609–4622` 接普通选择；`Core/Direct3D9Device.cs:2275–2350,2519–2565` 用非空底层指针判同一目标，经委托或 Stdcall 槽 37 绑定；End 或绑定返回失败时直接退出，未走后续失败所用的解绑路径。限 `WpfGfxShape/Code/WpfGfxShape` 检索效果绑定名称及槽 37，未定位效果专用硬件绑定边，不能判定缺实现或直接以普通绑定代替。E1 待沿实际效果入口核对是否存在对应目标切换，并核目标身份、失败后当前目标/场景/视口与裁剪缓存、最后 HRESULT 或异常；E2 待确认生产委托、调试断言适用性及 x86/x64 实际绑定。未登记已确认问题，不扩审效果算法、设备丢失或一般释放。

<a id="h02-b09"></a>
## H02 / B09：深度模板绑定与解绑

[组任务](#L13) · [模块权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅两个无条件定义；声明、跨组调用、缓存助手及 [B08 目标解绑](#h02-b08)不重计。矩形裁剪另有相交、能力分流与变换合同（H02a:4632–4749），不合批；不展开深度缓冲创建、一般释放或设备丢失。

- [x] H02-B09/M001 `HRESULT CD3DDeviceLevel1::SetDepthStencilSurface(CD3DSurface *pSurface)`（H02a:4847–4897；H02b:465–467）：非空先启用 Z，不改模板开关；空值先关 Z、再关模板。通过状态检查后断言当前渲染目标存在，先写借用包装指针，再提交绑定（空值也进入缓存助手）。失败尽力关 Z、关模板并解绑，不回滚借用字段：前置状态失败保留旧值，提交失败保留已写值。清理 HRESULT 不覆盖原失败，最终经 `HandleDIE`（H02b:863–875）；断言不是运行时返回门。
- [x] H02-B09/M002 `void CD3DDeviceLevel1::ReleaseUseOfDepthStencilSurface(CD3DSurface *pSurface)`（H02a:4910–4940；H02b:469–471）：断言已进入设备作用域；空值无操作，非空不论包装指针是否匹配均通知状态管理器，忽略解绑 HRESULT；只在包装身份匹配时清当前目标的深度借用。此入口不切换 Z/模板，也不释放表面引用。

- **直接状态/寿命边。** H02b:953–957 与 `d3drenderstate.cpp:834–895` 区分包装对象借用与底层表面借用，非空用实际表面大小，空值传零尺寸。`HwRenderStateManager.h:267–308` 按已知底层指针去重，释放时只解绑已知且匹配的指针；`HwRenderStateManager.cpp:546–568` 与 `HwStateTable.h:149–173,440–472` 显示设备调用成功才记尺寸与已知指针，失败标未知，缓存不增引用。`d3dsurface.cpp:152–170` 在释放底层引用前按用途通知；B08 的目标解绑同样回调 M002（H02a:2920）。`hwsurfrt.cpp:3022–3041,3221–3234` 分别给出准备绑定／失败显式传空和绘制前按深度开关绑定；H02a:2965–2976 仅回连尺寸检查后底层解绑的清屏前置，不计 `Clear`。
- **候选与待证（H02 E1/E2）。** `Core/Direct3D9Device.cs:2416–2516,2519–2535,2564–2586` 有状态切换、已知指针缓存、释放通知及委托／Stdcall 槽 39；以底层指针而非包装身份清借用，空设备原生后备可抛异常。`Core/Direct3D9SurfaceRenderTarget.cs:4313–4364,4865–4881` 分为准备与绘制：准备绑定按目标尺寸记缓存且不切换 Z，失败另走空解绑；绘制包装入口传零尺寸，已知同指针时不改尺寸。E1：沿实际准备→绘制→清屏和释放入口，对照首次/同指针绑定、切换及失败后的 Z/模板开关、借用、缓存尺寸与已知性、解绑次数和最终 HRESULT/异常；尺寸差异可能影响清屏前解绑（候选 `Direct3D9Device.cs:2363–2375`），不从静态差异判定实际结果或缺实现。E2：确认生产委托／槽及 x86/x64、调试断言适用性。无已确认问题。

<a id="h02-b10"></a>
## H02 / B10：当前视口／矩形裁剪

[组任务](#L13) · [权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。三条无条件定义归 H02a；配对声明、能力读取、跨组状态助手、调用与消费边均不重计。仅审正常设备兼容性、可见状态及调用返回，不涉及资源所有权转移。

- [x] H02-B10/M001 `HRESULT CD3DDeviceLevel1::SetClipRect(const CMILSurfaceRect *prcClip)`（H02a:4632–4717；H02b:528–530，可空输入）。非空先与当前目标相交，空交集返回 `WGXHR_CLIPPEDTOEMPTY`，不写状态；相同已设交集不提交。空输入仅在曾设裁剪时恢复全目标。支持硬件 scissor 时，全目标禁用 scissor，部分目标提交 scissor；否则先设视口，再走 M003。两步均成功才写逻辑裁剪标志/矩形并发事件；非空全目标请求仍可记为逻辑已设。失败保留逻辑裁剪缓存，不回滚下层已写状态。候选 `Core/Direct3D9Device.cs:3544–3624` 有对应分流及提交顺序，但可选委托会替代本地状态提交路径；适用入口留 E1/E2。
- [x] H02-B10/M002 `void CD3DDeviceLevel1::GetClipRect(MilPointAndSizeL * const prcClipRect) const`（H02a:4728–4749；H02b:532–534，必填输出）。按标志复制逻辑裁剪缓存，否则输出 `(0,0,目标宽,目标高)`；不读取设备视口或 scissor，不修改状态。`d3dglyphpainter.cpp:62` 与 `hwrasterizer.cpp:689` 消费该逻辑值。候选 `Core/Direct3D9Device.cs:3530–3542` 按值返回 `_clip` 或 `_targetSurface`，已处置时抛异常；逻辑裁剪和实际视口缓存仍是两项。
- [x] H02-B10/M003 `HRESULT CD3DDeviceLevel1::SetSurfaceToClippingMatrix(const MilPointAndSizeL *prcViewport)`（H02a:3931–4083；H02b:814–816，必填输入）。由视口重建单位矩阵的 XY 缩放和平移（Y 反向、含视口原点及半像素偏置），保持深度相关分量为单位值；先更新 `m_matSurfaceToClip` 和 2D 投影缓存，再立即提交固定功能 world/view 单位矩阵及 projection，首个提交失败即返回，不回滚已登记矩阵。状态助手清 2D 固定功能及顶点着色器已用标记，固定功能三项成功才记为已提交（`HwRenderStateManager.cpp:1097–1149`）。相邻 3D 读取只回连 H02a:3902,3910，不计 `Set3DTransforms`。候选 `Core/Direct3D9Device.cs:3626–3656` 可见对应投影公式、缓存失效与固定功能提交；委托路径是否采用相同语义仍待证。

- **直接状态及兼容边（不计签名）。** [B06](#h02-b06) 的兼容政策可屏蔽 `D3DPRASTERCAPS_SCISSORTEST`；H02b:598 仅消费该位。`HwRenderStateManager.cpp:943–966,978–1046` 的 scissor 助手为兼容旧驱动在从已知关闭重新启用时重设矩形，即使矩形相同；设备矩形提交失败时尽力关闭，任一失败使 scissor 状态/矩形缓存失效。视口助手设置深度范围 `[0,1]`，即使设备返回失败也写入请求矩形；`GetViewport` 只返回该缓存，顶点缓冲取其 Y（`d3drenderstate.h:454–464`；`HwRenderStateManager.h:516–538`；`HwRenderStateManager.cpp:1391–1414`；`hwvertexbuffer.cpp:1365–1372`）。目标切换回链 [B08](#h02-b08)：普通绑定显式同步全目标视口和变换，效果入口不显式同步，不把设备重置等同于状态缓存重置。
- **待证（仍归 H02 E1/E2）。** 候选直接边见 `Core/Direct3D9Device.cs:2390–2414,3719–3733`（视口委托／Stdcall 槽 47、scissor 后备槽 75）及 `Core/Direct3D9ScissorState.cs:43–87`；裁剪调用见 `Core/Direct3D9SurfaceRenderTarget.cs:4565,4653`。E1 待从实际目标切换及绘制入口核对有／无 scissor、同矩形重启、恢复全目标及提交失败时的设备调用顺序、逻辑裁剪、视口/变换缓存及 HRESULT／异常；区分硬件状态与本地缓存。E2 待核创建后能力位、生产委托和 x86/x64 实际绑定。静态已审不等于映射等价或运行通过；无已确认问题。

<a id="h02-b11"></a>
## H02 / B11：3D 变换提交

[组任务](#L13) · [模块权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只计 H02a 中一个无条件定义；声明、跨组助手及候选不重计。[B10](#h02-b10) 的表面到裁剪空间矩阵只回链。

- [x] H02-B11/M001 `HRESULT CD3DDeviceLevel1::Set3DTransforms(CMILMatrix const *pWorldTransform3D, CMILMatrix const *pViewTransform3D, CMILMatrix const *pProjectionTransform3D, CMatrix<CoordinateSpace::Projection3D,CoordinateSpace::Device> const &matHomogeneousTo2DDevice)`（H02a:3880–3919，H02b:250–255）。三个矩阵指针为必填只读输入，不传递所有权。先提交 World，再提交 View，最后提交 `Projection × (HomogeneousTo2DDevice × SurfaceToClip)`；读取 B10 缓存而不重算视口。首个失败立即返回对应 HRESULT，不回滚先前提交；本入口不经 `HandleDIE`。
- **必需直接边（不计签名）。** `hwsurfrt.cpp:3196–3219,3298–3307`：3D 状态分支传入上下文四个矩阵；变换失败不继续提交 CullMode。`d3drenderstate.h:253–271` 转发到 `HwRenderStateManager.h:435–483`，World 使用独立项，View、Projection 按状态编号。已知且相同则跳过设备写入，不改 2D 标记；实际提交成功才清除固定功能及顶点着色器的 2D 已用标记。`HwRenderStateManager.cpp:613–664` 调用 `IDirect3DDevice9::SetTransform`；`HwStateTable.h:149–173,440–472` 成功记录值及已知状态，失败仅使对应项未知，不覆盖旧值。
- **候选及待证（H02 E1/E2）。** `Core/Direct3D9SurfaceRenderTarget.cs:4846–4863` 同样在失败时阻断 CullMode；`Core/Direct3D9Device.cs:3669–3683` 检查处置状态后按值传入 B10 对应的 `_twoDimensionalProjection`，`Core/Direct3D9TransformState.cs:89–113` 显示相同乘法顺序及失败短路。`Core/Direct3D9Device.cs:2697–2714,2733–2794` 以已知值去重，成功写缓存并清 2D 标记，负 HRESULT 使对应项未知；设备写入经委托或 Stdcall 槽 44，空设备后备会抛出处置异常。E1 待核实际绘制入口、B10 矩阵来源、首次和同值提交、逐项失败后的缓存及 HRESULT／异常；E2 待核生产委托与 x86/x64 实际绑定。未确认映射等价或运行结果，无已确认问题。

<a id="h02-b12"></a>
## H02 / B12：清屏状态提交与显式表面清零

[组任务](#L13) · [模块权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只计 H02a 的两个定义：当前目标颜色／深度清理与显式表面的透明清零共属本批，接口合同分别记录；H02b 声明、条件诊断、B08–B10 及直接边不重计。

- [x] H02-B12/M001 `HRESULT CD3DDeviceLevel1::Clear(DWORD dwCount, const D3DRECT* pRects, DWORD dwFlags, D3DCOLOR d3dColor, FLOAT rZValue, int iStencilValue)`（H02a:2939–3030；H02b:473–480）。要求已进入设备作用域；矩形为可空借用输入，矩形数／指针一致、深度范围及非负模板值是断言。按当前目标描述比较深度模板尺寸；绑定未知或已绑表面任一维偏小则先尝试底层解绑，已知为空不解绑。该分支断言未请求深度／模板清理，不改标志，也不走 B09 切换 Z／模板开关的公开入口。解绑失败不提交清屏；解绑成功后原样转发六参，后续失败不回绑。清理出口经 `HandleDIE`：仅驱动内部错误记录显示无效原因并映射为显示状态无效，其余 HRESULT 原样返回（H02b:863–875）。`DBG` 中，主清屏成功后，仅像素缩放开启、标志仅为颜色、无显式矩形且有当前目标才附加网格；网格清屏返回值不影响主结果（H02a:2991–3026）。
- [x] H02-B12/M002 `HRESULT CD3DDeviceLevel1::ColorFill(IDirect3DSurface9* pSurface, const RECT* pRect, D3DCOLOR color)`（H02a:3043–3058；H02b:482–486）。图层清零使用显式表面和矩形，不依赖当前目标的 `Clear` 裁剪或深度解绑。同一包装也接受空矩形；借用表面和矩形，不转移引用。设置计量标签后直接调用 D3D `ColorFill`，不走 `HandleDIE`，返回设备 HRESULT。

- **必需直接边（不计签名）。** `hwsurfrt.cpp:117–199` 中，颜色清理在设备作用域内检查目标、颜色和裁剪交集；设目标，按格式转换成 sRGB（alpha 格式预乘），经 [B10](#h02-b10) 设裁剪，再以 `0/NULL` 提交 `D3DCLEAR_TARGET`。同文件 `296–350` 先设 3D 目标和裁剪，仅启用 Z 且深度状态准备成功才以 `0/NULL` 提交 `D3DCLEAR_ZBUFFER`；先前步骤失败不清屏。`d3drenderstate.h:495–503`、`d3drenderstate.cpp:834–865`、`HwRenderStateManager.cpp:546–568,1059–1086`：尺寸判断读缓存，底层解绑传空表面和零尺寸；实际设备提交成功才记尺寸，失败使绑定未知；借用和缓存合同见 [B09](#h02-b09)。`hwsurfrt.cpp:2353–2363` 的 alpha 图层经 `ColorFill` 将图层矩形填透明，失败沿原调用清理返回。`BlurEffect.cpp:1008–1015` 仅作先绑中间目标、再清颜色的直接调用证据；`hwdisplayrt.cpp:456–477` 的显示诊断清屏不计为正常路径。
- **候选及待证（H02 E1/E2）。** 限候选 `Core/`：`Direct3D9SurfaceRenderTarget.cs:4220–4255,4537–4580` 展示裁剪后颜色清理及深度就绪后的 Z 清理；颜色入口部分无操作分支另写 `_hasValidContents`。`Direct3D9Device.cs:2353–2387,2567–2577,1411–1419` 的候选包装仅发颜色或 Z 的 `0/null` 调用；有深度绑定委托或设备才尝试尺寸前置，比较同样区分未知、空和偏小；解绑失败短路并经设备错误映射。清屏经 `_clear` 或 Stdcall 槽 43，缺设备后备抛处置异常。已读包装不承载原六参的任意矩形或模板清理，也未见对应的 DBG 网格。图层入口 `Direct3D9SurfaceRenderTarget.cs:3050–3061` 调用 `Direct3D9Device.cs:4951–4964`，后者用可空矩形经槽 35 提交、原样返回 HRESULT，处置／缺设备时抛异常。E1 待沿实际 2D、3D 和图层调用链核对无操作内容标记、尺寸缓存来源、解绑失败与清屏失败的返回和后续状态，并查实有无需要矩形／模板或诊断分支的候选调用方；E2 待核清屏委托及两原生槽的生产配置、诊断分支和 x86/x64 绑定。映射仍 NeedsEvidence，未确认合同等价；无已确认问题，四格 NotRun。

<a id="h02-b13"></a>
## H02 / B13：纹理绑定、采样器与阶段状态提交

[组任务](#L13) · [权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。同一状态链一次结转：仅以下三个 H02a 定义计入；H02b 配对声明、共用错误映射和跨组直接边不重计。

- [x] H02-B13/M001 `HRESULT CD3DDeviceLevel1::SetTexture(DWORD dwTextureStage, CD3DTexture* pD3DTexture)`（H02a:3680–3717；H02b:450–453）。要求设备作用域；非空时断言纹理有效、先 `Use` 再借用 `GetD3DTextureNoRef`；空时直接传空，不触碰包装对象。两路都按传入阶段进入绑定缓存，出口过 `HandleDIE`。
- [x] H02-B13/M002 `HRESULT CD3DDeviceLevel1::SetD3DTexture(DWORD dwTextureStage, IDirect3DTexture9* pD3DTexture)`（H02a:3728–3742；H02b:455–459）。要求设备作用域；原生借用指针可空，不经过包装对象的 `Use`，进入同一绑定缓存；出口也过 `HandleDIE`。
- [x] H02-B13/M003 `HRESULT CD3DDeviceLevel1::DisableTextureTransform(DWORD dwTextureStage)`（H02a:3753–3764；H02b:461）。要求设备作用域；经阶段缓存提交 `D3DTSS_TEXTURETRANSFORMFLAGS=D3DTTFF_DISABLE`，不是解绑、也不写纹理矩阵。出口过 `HandleDIE`。三个入口均仅将驱动内部错误记录并映射为显示状态无效，其他 HRESULT 原样返回（H02b:863–875）。

- **必要直接边（不计签名）。** 字形 `d3dglyphpainter.cpp:565–572` 先绑定原生纹理，再禁用该阶段变换；前者失败则短路。`hwtexturedcolorsource.cpp:301–399` 先按 sampler 设滤波、U/V 寻址（U 为 BORDER 时另设透明边色），再按 stage 设坐标索引与变换；变换按分支禁用或先写矩阵再启用，绑定由派生类负责。`d3drenderstate.cpp:796–821` 逐项提交滤波，首个失败即停止；`d3drenderstate.h:295–354` 转交状态管理器，U/V 零值为断言限制。
- **缓存到设备（不计签名）。** `HwRenderStateManager.h:247–265,310–361`：纹理按阶段及指针（含空）命中跳过；阶段／采样状态按索引和值命中跳过，达到 `m_nMaxTextureBlendStage` 时不提交，超界有断言。`HwRenderStateManager.cpp:320–382,425–447`：未命中走 `ForceSet*` 调实际 D3D device，返回其 HRESULT；坐标索引偏离默认值时提交前清默认标记。三个缓存均走 `HwStateTable.h:438–472`：成功记已知及新值，失败标未知；先前已成功的其他状态不回滚。
- **候选与待证（H02 E1/E2）。** 限候选 `Core/Direct3D9Device.cs:3745–3800,3826–3935`：包装绑定、空绑定及禁用变换有文本对应；候选按已知值跳过提交，返回失败时将相应缓存标未知；设备提交用委托或 Stdcall 槽 65/67/69。候选原生入口接收基类纹理指针且直接返回强制提交结果，只有包装入口在该链上另做设备内部错误映射。E1 待核字形／色源的实际可达入口、原生调用方是否补足错误映射、边界和异常合同、资源使用记账，以及委托抛出时的缓存处置；E2 待核生产委托、原生槽及 x86/x64 配置。仅原定义静态 Reviewed，映射仍 NeedsEvidence；本批未确认问题，四格 NotRun。

<a id="h02-b14"></a>
## H02 / B14：效果管线着色器对象取得、绑定与回收

[组任务](#L13) · [权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。有界合同：默认像素着色器与两档顶点着色器，自设备空槽到按需取得、绑定提交、失败出口及设备析构回收；暂存缓冲只核同入口的顺序和清理。以可见静态路径验收本批，不追溯着色器字节码生成、常量、设备丢失或一般资源释放。

- [x] H02-B14/M001 `HRESULT CD3DDeviceLevel1::SetPassThroughPixelShader()`（H02a:6655–6669；H02b:1123）：空槽才用 `PS_PassThroughShaderEffect` 创建到设备成员；取得失败跳过绑定，绑定失败直返该错误，在此不清已取得成员，也不再过 `HandleDIE`。
- [x] H02-B14/M002 `HRESULT CD3DDeviceLevel1::PrepareShaderEffectPipeline(bool useVS30)`（H02a:6575–6642；H02b:1122）：按布尔值选独立 VS 3.0／2.0 槽，仅空槽创建；按需取得暂存 VB 后才绑定 VS，随后设 FVF、锁定／填充／解锁 VB、提交流源。解锁尝试后清局部锁定指针；清理只在指针仍非空时尝试解锁并忽略该次返回，不回滚已提交状态；出口过 `HandleDIE`。
- [x] H02-B14/M003 `HRESULT CD3DDeviceLevel1::CreatePixelShaderFromResource(UINT uResourceId, IDirect3DPixelShader9 ** const ppPixelShader)`（H02a:4096–4139；H02b:340–343）：断言出参槽为空；在 `g_DllInstance` 查找并加载 `RT_RCDATA`，锁定返回空则 `E_FAIL`，否则委托像素对象创建；有资源句柄则 `GlobalUnlock`，直接 `return hr`。
- [x] H02-B14/M004 `HRESULT CD3DDeviceLevel1::CreateVertexShaderFromResource(UINT uResourceId, IDirect3DVertexShader9 ** const ppVertexShader)`（H02a:4152–4185；H02b:345–348）：同样要求空槽，查找／加载失败走清理、空数据为 `E_FAIL`；委托顶点对象创建，有句柄则 `GlobalUnlock`，以 `RRETURN(hr)` 退出。
- [x] H02-B14/M005 `HRESULT CD3DDeviceLevel1::CreatePixelShader(const DWORD *pdwfnPixelShader, IDirect3DPixelShader9 ** const ppOutShader)`（H02a:4318–4338；H02b:367–370）：在分配循环内将像素输入和出参直接交给本设备的原生 `CreatePixelShader`；出循环才记 HRESULT 并经 `HandleDIE` 返回，本体未另清失败出参。
- [x] H02-B14/M006 `HRESULT CD3DDeviceLevel1::CreateVertexShader(const DWORD *pdwfnVertexShader, IDirect3DVertexShader9 ** const ppOutShader)`（H02a:4287–4307；H02b:362–365）：同一重试框架内调用本设备的原生 `CreateVertexShader`，保留顶点类型出参；最终才记 HRESULT 并经 `HandleDIE` 返回，本体未另清失败出参。
- [x] H02-B14/M007 `CD3DDeviceLevel1::~CD3DDeviceLevel1()`（H02a:832–867；H02b:113）：进入设备作用域并复位标记后释放两档 VS、暂存 VB、默认 PS 成员，先于底层 `m_pD3DDevice` 释放；这些成员释放点没有显式提交空着色器。仅本合同回收片入账，不据此认定一般析构闭包。

- **共享直接证据，不重计。** H02a:199、233–299，H02b:103,1128–1131 与 `MemUtils.h:229–235` 可见普通 `new` 走清零分配，四槽属设备实例而非绑定表；`UtilMisc.h:67` 的 `ReleaseInterface` 对非空成员执行 Release 并置空。H02a:110–115 由 `FreeSomeVideoMemory` 决定重试；`d3dresource.cpp:1259–1279` 可见显存不足（软件设备另含 `E_OUTOFMEMORY`）才进回收分支。`HandleDIE` 回链 B13，不再计数。
- **绑定提交，不重计。** `d3drenderstate.h:356–372` 透传可空 PS／VS；`HwRenderStateManager.h:381–415` 按各自已知指针值命中跳过，否则交 `HwRenderStateManager.cpp:487–535` 调实际设备；`HwStateTable.h:438–472` 成功记已知和新值，失败标未知。这是绑定状态缓存，不替代设备成员持有的对象引用。
- **候选与待证（H02 E1/E2）。** `Core/Direct3D9ShaderResources.cs:352–440` 可见描述符命中、能力判断、失败不入缓存及清表后 Dispose；`Core/Direct3D9Device.cs:2806–2835,2900–2929,4703–4749` 有 PS／VS 绑定缓存和原生创建入口，创建失败清理临时接口，绑定返回失败记未知。E1 待核三个默认资源的逐项生产入口、对象归属和清理顺序、失败出参／重试、暂存流及绑定／异常返回的精确对应；E2 待核资源封装和生产委托／原生槽在两架构的实际绑定。仅 7 个 H02a 原定义静态 Reviewed，非等价或缺实现判定，未确认问题；正式门、四格 NotRun 与阶段锁不变。

<a id="h02-b15"></a>
## H02 / B15：浮点格式能力与 Blur 选型

[组任务](#L13) · [权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

- [x] H02-B15/M001 `bool CD3DDeviceLevel1::Is128BitFPTextureSupported() const`（H02a:6681–6685，符号行 6682；H02b:1125 为配对声明）：只比较缓存的 PRGBA 槽是否等于 `PRGBA128bppFloat`，不重探测、不创建纹理。新增 H02a 1 个静态 Reviewed，H02b 0；以真实定义名入账，不按上方注释名另计。
- **探测与写入（不重计）。** [B01](#h02-b01) 的 `Init` 在 H02a:489 调用 [B02](#h02-b02) M001；H02a:639–652 按适配器、设备类型、显示模式格式，以 `Usage=0`、`D3DRTYPE_TEXTURE` 探测 `D3DFMT_A32B32G32R32F`。非负 HRESULT 写 `PRGBA128bppFloat`，失败写 `Undefined` 而不向 `Init` 传播该探测 HRESULT；RGB 浮点槽共用结果。这不是带 `D3DUSAGE_RENDERTARGET` 的探测；B02 M002 的缓存选型不重计。
- **Blur 消费与普通失败（跨组直接边，不重计）。** `BlurEffect.cpp:964–970,1030–1051,1198–1208,1329–1346`：半径为零不走中间纹理选型；其余仅 Quality 且 M001 为真时创建两个 `A32B32G32R32F` 中间目标，否则（包括探测失败或不支持）走单个 `A8R8G8B8` 中间目标。`Effect.cpp:82–149` 用请求格式及 `D3DUSAGE_RENDERTARGET` 创建；尺寸检查可返回 `WGXERR_UNSUPPORTED_OPERATION`。进入任一分支后，创建或取第 0 层表面失败走 `IFC` 到清理，释放已取得的局部纹理／表面并返回 `hr`；浮点创建失败不会改走 32 位分支。
- **待证仍归 H02 E1/E2。** `Core/Direct3D9TextureFormatSupport.cs:127–130` 可见候选浮点槽的同形赋值；不据此认定 Blur 已消费该槽或两端等价。E1 留实际 Blur 入口、格式分流与创建失败清理／返回；E2 留探测委托、原生槽及架构绑定。不扩审其他格式、着色器常量或设备丢失；正式门、四格 NotRun 与阶段锁不变。

<a id="h02-b16"></a>
## H02 / B16：着色器常量与相邻采样提交

[组任务](#L13) · [权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。静态核读完成；下列勾是 **直接边证，不是原方法账**。H02b:86–94 通过公开基类 `CD3DRenderState` 继承四个入口，H02a/H02b 无同合同另定义。`d3drenderstate.h` 的定义已实读，但其旧 H11 物理归属曾被撤销（[对账记录](../../inventory/reconciliation/part-02-m05-m08.md#L76)）；本批不恢复旧组、不补造 methodId 或迁移归属。状态管理器 H57a/H57b、状态表 H67b（[物理表](../../inventory/m08-device/files-002.md#L38)）只作直接边，不跨组领取。已入账的纹理绑定及着色器对象链分别回连 [B13](#h02-b13)／[B14](#h02-b14)。

- [x] **VS float4**：`HRESULT CD3DRenderState::SetVertexShaderConstantF(UINT StartRegister, const float *pConstantData, UINT RegisterCount)`，`d3drenderstate.h:111–122`，无独立条件分支；转交三参并直接返回。`HwRenderStateManager.cpp:206–222,861–929`：查缓存前先按四寄存器变换窗口判断相交并清 2D 已提交标记（即使值命中或提交失败也不恢复）；否则保留标记。`1160–1218` 的 2D 使用端见标记无效或起始号变化才强制提交转置投影，成功才写起始号和标记；`1229–1309` 的 3D 路径按连续三个四寄存器区间提交世界视图、世界视图投影、法线变换，首个失败停止。
- [x] **PS float4**：`HRESULT CD3DRenderState::SetPixelShaderConstantF(UINT StartRegister, const float *pConstantData, UINT RegisterCount)`，`d3drenderstate.h:124–135`，无独立条件分支；`HwRenderStateManager.cpp:674–735`：与 VS float4 共用下述整段规则，但不用 2D 标记。VS/PS 每寄存器四个 float；整段已知且值匹配时不调设备，空范围不提交；任一项未命中则一次提交原起点、原数据和完整寄存器数，不只发送差异行。
- [x] **PS int4**：`HRESULT CD3DRenderState::SetPixelShaderConstantI(UINT StartRegister, const int *pConstantData)`，`d3drenderstate.h:137–146`，无独立条件分支；`HwRenderStateManager.cpp:745–795`：每次一个寄存器，原生提交完整四个 int，缓存键值只读首分量。普通 WPF 整型属性生产端确实把标量复制到四分量（`PresentationCore/System/Windows/Media/Effects/ShaderEffect.cs:387–391,942–994`），不是假定任意四元组都相等。
- [x] **PS BOOL**：`HRESULT CD3DRenderState::SetPixelShaderConstantB(UINT StartRegister, BOOL constantData)`，`d3drenderstate.h:148–157`，无独立条件分支；`HwRenderStateManager.cpp:805–851`：按该寄存器和 BOOL 值命中；未命中以值地址及数量 1 提交，不把它当 int4，也不在包装中归一化。VS I/B 在所核继承链没有同合同入口；`core/av/d3ddevicewrapper.h:561–595,642–677` 的 COM 占位及 `ShaderGen` 的 stub 不属于此图形职责。
- [x] **范围、缓存和错误。** `HwRenderStateManager.cpp:150–164,189–191,2057–2071` 的缓存容量为 VS float4 256、PS float4 224、PS int4/BOOL 各 16；`HwStateTable.h:80–95,149–166,438–472` 在 DBG 核表索引／支持项，命中需已知且值相等。容量不是设备能力承诺或发布态 HRESULT 校验；普通 WPF PS 属性按版本和类型筛寄存器（`PresentationCore/.../Effects/ShaderEffect.cs:339–395,1092–1095`：2.0 float 32，3.0 float 224、int/bool 各 16）。原生调用非负则记值为已知，失败使本次请求的整段或单槽未知，未触及的槽不回滚；再次请求可重交。四包装本身不经 `HandleDIE`，原生失败经 `IFC` / `RRETURN` 传回，外层下一步不执行。
- [x] **同一绘制的采样与常量顺序。** `core/resources/ShaderEffect.cpp:195–299,307–322,618–651,904–942`：先逐采样器绑纹理，再配置采样；`Effect.cpp:247–298` 按 U/V Clamp → Min/Mag，Nearest 为 Point、Bilinear/Auto 为 Linear。`d3drenderstate.h:322–343` 的 U/V 非零为断言，`HwRenderStateManager.h:337–362` 按采样器、状态和值判重，等于纹理混合级上限不提交；未命中走 `HwRenderStateManager.cpp:425–448`，按 HRESULT 更新已知状态。随后准备管线、目标与着色器，`Effect.cpp:223–234` 将转置矩阵送 VS c0–c3，再按 F→I→B 逐寄存器提交属性；可选 UV 导数在之后单写 PS 一槽（原版检查 `0 <= index < 32`，`effectparams.h:19`；不是 PS float4 表容量）。失败短路，不执行后续常量、绘制或绘制后的纹理解绑；采样提交助手的局部纹理清理不是设备解绑。另一个正常消费者 `HwShaderPipeline.cpp:83–109` 在 2D/3D 常量及着色器绑定成功后恢复默认坐标索引（`d3drenderstate.h:308–311` → `HwRenderStateManager.cpp:393–414`：按级写回该级索引，全部成功才记默认）；Blur 与 DropShadow 以普通大小／权重／偏移／颜色／不透明度提供常量（`BlurEffect.cpp:1575–1612`、`DropShadowEffect.cpp:1025–1044`），不重复计入 B15。

**E1／E2（仍待证）。** 候选 `Core/Direct3D9Device.cs:2837–2897,2931–2982,3836–3887` 及四个 `Direct3D9*Shader*ConstantState.cs` 可追到缓存与原生提交；槽位文本为 VS F 94、PS F/I/B 109/111/113、采样 69。候选 float4 以 `Vector4` 比较，原版默认 `DIRECTXMATH`（`Graphics.props:5,62–72`、`Factories/factory.hpp:12–20`）走逐分量近似比较（`vector4_xm.hpp:98–105`、`dxlcommon.hpp:213–227`）；普通有限近邻值就可能造成原版跳过而候选重交，设备调用次数及失败可见性需验收。候选 int4 校验长度恰为四，再以首分量命中；BOOL 按整数值。候选返回失败时删除请求范围的缓存项，但委托抛出不走常规 HRESULT 缓存更新。`Core/GeneratedHardwareShaderEffect.cs:95–137,147–178` 候选先绑定 PS，采样链另写坐标索引、变换标志，Min/Mag 在 Clamp 前；也按 F→I→B，导数端文字允许 `<224`，之后走固定顶点格式和 UP 条带绘制，并在 `finally` 解绑已绑定项，保留先前失败。不能据此认定与原版 VS 常量路径或失败后的设备状态等价。H02 持有 E1：另行核实公开入口对导数索引的约束、两路线矩阵/绘制及采样顺序差异、失败后缓存和解绑；可观察判据为普通同值／近邻值、变一行重交整段、一次返回失败后同值重交、2D 窗口相交与相邻不相交时的下一次矩阵提交。H02 持有 E2：核生产路径的委托、槽位、向量布局和 x86/x64 有效配置后再确认。未判生产缺陷、未做机器码或漏洞分析；H02a/H02b **新增方法 0**，三子门和正式门未勾，四格 NotRun。

<a id="h02-b17-next"></a>
<a id="h02-b17"></a>
## H02 / B17：已绑定流的三角图元提交

[组任务](#L13) · [权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅核已绑定流的索引列表、非索引列表和条带，以及共用的计数与错误返回；不纳入 UP、大图元切分或设备销毁链。

- [x] H02-B17/M001 `HRESULT CD3DDeviceLevel1::DrawIndexedTriangleList(UINT uBaseVertexIndex, UINT uMinIndex, UINT cVertices, UINT uStartIndex, UINT cPrimitives)`（H02a:5468–5493；H02b:663–669）：以 `D3DPT_TRIANGLELIST` 将五参交给 `DrawIndexedPrimitive`；非负 HRESULT 才按 `(cVertices, cPrimitives)` 计量，不按索引数重算顶点。
- [x] H02-B17/M002 `HRESULT CD3DDeviceLevel1::DrawTriangleList(UINT uStartVertex, UINT cPrimitives)`（H02a:5504–5523；H02b:671–674）：以 `D3DPT_TRIANGLELIST`、起始顶点和图元数调用 `DrawPrimitive`；非负时计 `(cPrimitives * 3, cPrimitives)`。
- [x] H02-B17/M003 `HRESULT CD3DDeviceLevel1::DrawTriangleStrip(UINT uStartVertex, UINT cPrimitives)`（H02a:5534–5553；H02b:676–679）：以 `D3DPT_TRIANGLESTRIP`、起始顶点和图元数调用 `DrawPrimitive`；非负时计 `(cPrimitives + 2, cPrimitives)`。三个入口均先设对应绘制计量标签，不在本体重绑流或另行切分；`IFC` 失败跳过 `UpdateMetrics`，出口均经 `HandleDIE`。
- [x] H02-B17/M004 `void CD3DDeviceLevel1::UpdateMetrics(UINT uNumVertices, UINT uNumPrimitives)`（H02b:1143–1151；声明 838–840）：仅 `g_pMediaControl` 非空时累加帧顶点数和三角形数；三个调用点不重计。
- [x] H02-B17/M005 `HRESULT CD3DDeviceLevel1::HandleDIE(HRESULT hr)`（H02b:863–875）：仅将驱动内部错误记为 `m_hrDisplayInvalid` 并返回 `WGXERR_DISPLAYSTATEINVALID`，其余 HRESULT 原样通过；本体不拆设备。[B13](#h02-b13) 等此前仅援引该边，未计此定义。

- **候选边界。** `Core/Direct3D9Device.cs:3361–3403,3480–3509,3520–3528`：两种列表均可走注入委托，或走原生回退（索引列表槽 82、基顶点显式转为有符号 `int`；非索引列表槽 81）；条带走同一槽 81 的原生 `Trianglestrip`，在所核入口未见独立条带委托；UP 条带不是此合同。三者均在返回值非负时按相同公式计量，再做错误映射；候选计量门是 `_consumeFrameMetrics` 非空（4138–4147），驱动内部错误记录到 `UnusableReasonHResult` 并映射为显示状态无效（1411–1420）；处置／空设备检查或委托抛出不是该 HRESULT 路径。
- **对账与待证。** 新增静态 Reviewed 5 个物理定义（H02a 3、H02b 2）；声明、既有回链和候选不计。E1 留生产消费者是否进入相同已绑定流入口、计量启用与失败返回／异常合同；E2 留列表委托与原生槽在 x86/x64 的实际绑定。仅证文本，不判等价或缺实现，本批未确认问题；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b18-next"></a>
<a id="h02-b18"></a>
## H02 / B18：普通用户内存（UP）三角图元提交

[组任务](#L13) · [权威账](index.md#h02-local) · [H02a/H02b](../../inventory/m08-device/files-001.md#L16) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。范围：索引列表、非索引列表与条带，以及同一提交共用的缓冲、绑定状态、计量与 HRESULT；调用方、候选及跨组定义只作直接边。已绑定流回链 [B17](#h02-b17)；大图元切分只记分派交界，不展开。

- [x] H02-B18/M001 `HRESULT CD3DDeviceLevel1::DrawIndexedTriangleListUP(UINT uNumVertices, UINT uPrimitiveCount, const WORD* pIndexData, const void* pVertexStreamZeroData, UINT uVertexStreamZeroStride)`（H02a:5285–5457）：先尝试锁顶点缓冲，再锁索引缓冲。双锁成功时复制并解锁，绑定缓冲，以锁返回的顶点和索引偏移提交三角列表；任一锁未取得时，经 `SetStreamSource(0, NULL)` 和 `SetIndices(NULL)` 清绑定，再以 `D3DFMT_INDEX16` 调用原生 `DrawIndexedPrimitiveUP`。清理阶段释放仍标记为已取得的锁，返回经 `HandleDIE`。像素面积计量受 `g_pMediaControl` 控制且发生在提交前；`UpdateMetrics` 仅在提交未失败后调用。
- [x] H02-B18/M002 `HRESULT CD3DDeviceLevel1::DrawPrimitiveUP(D3DPRIMITIVETYPE primitiveType, UINT uPrimitiveCount, const void* pVertexStreamZeroData, UINT uVertexStreamZeroStride)`（H02a:5752–5965）：非索引三角列表按图元数乘 3 算顶点数，条带加 2；同一分派还接受线列表和三角扇，其他类型走 `E_INVALIDARG`。超过设备图元上限，或上限为 `0xffff` 且顶点数超过 `0xffff` 时，交给 `DrawLargePrimitiveUP` 并直接走清理出口，不执行本入口的普通提交计量。普通路径只锁顶点缓冲，成功时复制、解锁并绑定后按锁返回的顶点偏移调用 `DrawPrimitive`；锁失败时经 `SetStreamSource(NULL, 0)` 清流绑定，再调用原生 `DrawPrimitiveUP`，不在该分支清索引绑定。条带及扇的像素面积计量在提交前；两条普通提交路径均在提交未失败后调用 `UpdateMetrics`，清理释放仍标记为已取得的锁，出口经 `HandleDIE`。

- **对账。** 新增静态 Reviewed **2** 个物理定义（H02a 2、H02b 0）。`UpdateMetrics` 与 `HandleDIE` 回链 [B17](#h02-b17)，缓冲与绑定助手及大图元分派仅记直接边，不重复计数；不另计声明或图元分支。
- [ ] **待证（本批未核）。** E1：生产调用方和候选入口映射、回退后的绑定与计量合同；E2：实际配置及 x86/x64 绑定。缓冲／绑定助手本体和大图元切分不在 B18 展开，不据此判候选等价或缺实现。H02 正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b19-next"></a>
<a id="h02-b19"></a>
## H02 / B19：大图元切分与分批提交

[组任务](#L13) · [权威账](index.md#h02-local) · [B18 分派](#h02-b18)。只核大图元这一职责；普通 UP 不重审、不重计，共用助手只记直接边。

- [x] H02-B19/M001 `HRESULT CD3DDeviceLevel1::DrawLargePrimitiveUP(D3DPRIMITIVETYPE primitiveType, UINT uPrimitiveCount, const void* pVertexStreamZeroData, UINT uVertexStreamZeroStride)`（H02a:5566–5698；配对声明 H02b:822–836）。沿用 B18 分派（H02a:5863–5874）：图元数超过设备上限，或上限为 `0xffff` 且顶点数超过 `0xffff` 才切分。通常用设备图元上限；特殊上限下，线列表、三角列表、三角条带的每批上限分别为 `0xffff / 2`、`0xffff / 3`、`0xffff - 2`。切分不支持三角扇，走断言与 `E_NOTIMPL`，不提交。
- **图元顺序与批次。** 各批取剩余图元数与上限的较小值，先经 `SetStreamSource(0, NULL)` 同步流 0 绑定，再直接调用原生 `DrawPrimitiveUP`，不递归回普通 UP。成功后按批计图元，线／三角列表分别前移 `2n`／`3n` 个顶点；条带前移 `n`，复用前批末两个顶点，按 `n + 2` 计顶点（跨批重用也计入）。输入次序不重排；条带以每批独立提交，源码未作奇数批界的绕序补偿，不把顶点连续等同于跨批绕序等价。
- **失败与清理。** 清流或当批绘制失败即停止；不计失败批、不提交后续批，已成功的批次和计量不回滚。出口经 `HandleDIE`（[B17](#h02-b17)），B18 调用方沿既有清理出口返回。切分本体借用输入，无临时分配、缓冲锁或 COM 引用需释放；不还原流 0、不清索引，也不再提交解绑。
- **候选直接边。** `Core/Direct3D9Device.cs:3994–3998,4067–4136,4162–4188` 定位到相同阈值分派及 `DrawLargePrimitiveUp`：三种拓扑的限额、前移与条带重叠相同；每批先清流 0，再走 UP 委托或原生槽 83，负返回经 `HandleDeviceInternalError` 立即结束；已成功批次保留，以一次调用提交该批顶点及图元计量。本体同样不持有临时资源或复原绑定。候选全批成功固定返回成功常量，并对零上限返回 InvalidCall；处置／空设备检查和委托抛出不走批内 HRESULT 分支。
- **对账与待证。** 新增静态 Reviewed **1** 个原定义（H02a 1、H02b 0）；配对声明、分派、绑定与计量助手、候选不计。E1 留条带奇数批界的绕序／剔除、非负返回及中途失败后的绑定与计量观察；E2 留生产能力配置及 x86/x64 实际委托／原生绑定。仅证静态对应，不判运行等价；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b20"></a>
## H02 / B20：整面纹理复制

[组任务](#L13) · [权威账](index.md#h02-local)。只核两张纹理的第 0 级整面复制；通用表面矩形传输及上传另属独立合同。本体与配对声明未见局部条件分支。

- [x] H02-B20/M001 `HRESULT CD3DDeviceLevel1::CopyD3DTexture(IDirect3DTexture9 *pD3DSourceTexture, IDirect3DTexture9 *pD3DDestinationTexture)`（H02a:5710–5737；配对声明 H02b:499–502）。依次取得源、目标的 `GetSurfaceLevel(0)`，再以两个空矩形和 `D3DTEXF_NONE` 直接提交原生 `StretchRect`。覆盖第 0 级的整个源和目标表面，不遍历 mip 链，也不生成 mip；尺寸、格式、资源类型及场景兼容性由底层决定，本体不另做转换、过滤或回退。
- **状态与失败。** 普通复制不主动改绑渲染目标、纹理采样槽或绘制状态，不开关场景，也不经本类的 `StretchRect` 包装或更新其计量。任一表面获取失败即停止，目标获取失败不提交复制；复制失败不重试，也不承诺还原目标内容。出口在清理后调用 `HandleDIE`（H02b:863–875，已计入 [B17](#h02-b17)）：原样传递其他结果；驱动内部错误记录显示失效原因并返回 `WGXERR_DISPLAYSTATEINVALID`，本体不立即拆卸设备。
- **资源归还。** 两个临时表面指针初始为空，成功与失败均进同一清理出口，按源、目标顺序对各非空指针调用 `ReleaseInterfaceNoNULL`（`shared/util/UtilLib/UtilMisc.h:71`）。因此目标获取失败时仍归还已取得的源引用；复制返回后归还两次获取的表面引用。不接管或释放调用方传入的纹理。
- **候选直接边。** `Core/Direct3D9Device.cs:5003–5044` 的 `CopyTexture(IDirect3DTexture9*, IDirect3DTexture9*)` 同样顺序取两张第 0 级表面（槽 18），以空矩形和 `None` 直接提交设备槽 34；负的获取结果短路，`finally` 依次归还两张非空表面（`Core/Direct3D9Factory.cs:165–171`）。候选在进入取面前检查设备处置／空设备并抛出；返回表达式先执行 `HandleDeviceInternalError`（`Core/Direct3D9Device.cs:1411–1420`，记录不可用原因并映射驱动内部错误），随后才执行 `finally`。原版清理先于错误映射，不能把两者时序视为相同。
- **对账与待证。** 新增静态 Reviewed **1** 个原定义（H02a 1、H02b 0）；配对声明、已入账的错误映射、释放助手及候选均不重计。E1 留生产调用可达性、实际表面与场景约束、失败后的目标内容及失效记录与引用归还的可观察时序；E2 留实际生产配置及 x86/x64 原生／候选调用绑定。静态对应不等于运行等价；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b21"></a>
## H02 / B21：表面矩形复制与缩放

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核同一传输合同的提交与内联转发；[B20](#h02-b20) 直接调用 D3D9，不经这两个入口，不重计。

- [x] H02-B21/M001 `HRESULT CD3DDeviceLevel1::StretchRect(CD3DSurface *pSourceSurface, const RECT *pSourceRect, IDirect3DSurface9 *pDestSurface, const RECT *pDestRect, D3DTEXTUREFILTERTYPE Filter)`（H02a:2636–2670；声明 H02b:424–430）。进入设备断言后，若 `g_pMediaControl` 非空，提交前按源矩形面积计量；无源矩形才用目标矩形；两者均空则不计，提交失败也不回滚。一次原生 `StretchRect` 原样传递两个可空矩形、目标指针和过滤值；源经 `ID3DSurface()` 取借用指针（`core/hw/d3dsurface.h:57–61`）。不自行裁剪、转换、切换场景或绑定，不持有临时引用；不重试或回退，表面兼容性由 D3D9 决定，返回经已入账的 [B17 `HandleDIE`](#h02-b17)。
- [x] H02-B21/M002 `HRESULT CD3DDeviceLevel1::StretchRect(CD3DSurface *pSourceSurface, const RECT *pSourceRect, CD3DSurface *pDestSurface, const RECT *pDestRect, D3DTEXTUREFILTERTYPE Filter)`（H02b:407–422）。只从目标包装取借用指针并转发给 M001，保留两个可空矩形和过滤值；不额外计量、增减引用或映射结果。

- **候选及一条直接调用边。** `Core/Direct3D9Device.cs:5093–5119` 的五参版本保留空矩形和过滤值，经 Stdcall 槽 34 提交并走 `HandleDeviceInternalError`；空源包装、处置或空设备检查可先抛出，所核本体未见原版的提交前像素计量。四参包装（5071–5091）要求两矩形有值，走可注入委托或以 `None` 转入五参版本，不等同于原版内联的全参数转发。例：`core/hw/hwsurfrt.cpp:3405–3444` 的 `PopulateDestinationTexture` 从渲染目标复制两个等尺寸矩形（断言），取目标纹理第 0 级，使用 `D3DTEXF_NONE` 调 M001 后归还目标引用；候选同名入口（`Core/Direct3D9SurfaceRenderTarget.cs:4583–4607`）取第 0 级后走四参包装，目标包装由 `using` 归还。调用方不入本批计数。
- **对账与待证。** 新增静态 Reviewed **2** 个原定义（H02a 1、H02b 1）；声明、借用助手、错误映射及候选不重计。E1 留实际复制／缩放的表面、过滤与场景约束，计量及失败返回／异常差异的可观察行为；E2 留生产配置及两架构实际委托／原生绑定。仅静态对应，不判运行等价；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b22"></a>
## H02 / B22：系统内存表面与纹理上传

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。范围为普通系统内存暂存、路径选择和向 `D3DPOOL_DEFAULT` 目标提交；不重开 [B20 整面 GPU 复制](#h02-b20)、[B21 StretchRect](#h02-b21) 或 AV 同名桩。`CreateSysMemReferenceTexture` 在原 `src` 文本检索仅见定义、注释与声明，未见它接入这两条上传链，不因相邻而纳入。

- [x] H02-B22/M001 `HRESULT CD3DDeviceLevel1::UpdateSurface(IDirect3DSurface9 *pD3DSysMemSrcSurface, const RECT *pSourceRect, IDirect3DSurface9 *pD3DPoolDefaultDestSurface, const POINT *pDestPoint)`（H02a:2573–2594；声明 H02b:395–400）。先做设备入口断言，再一次调用原生 `UpdateSurface`，原样转交矩形、目标点及各自的空值；空矩形／空点供整面从目标原点上传，上层不自行展开。源、目标池由调用者和 D3D9 合同保证；本体不校验、不缩放、不做格式转换或提交回退。
- [x] H02-B22/M002 `HRESULT CD3DDeviceLevel1::UpdateTexture(IDirect3DTexture9 *pD3DSysMemSrcTexture, IDirect3DTexture9 *pD3DPoolDefaultDestTexture)`（H02a:2608–2622；声明 H02b:402–405）。一次转发二维纹理对，不传矩形，由原生消费源的脏区；本体不逐级复制或生成 mip，也没有 M001 的显式设备入口断言。两入口均只借用接口，不增减引用、不负责解锁、场景或绑定；不重试、不回滚目标，退出均经已入账 [B17 `HandleDIE`](#h02-b17)：仅驱动内部错误记录显示无效原因并映射为 `WGXERR_DISPLAYSTATEINVALID`，其他结果原样返回，本体不拆卸设备。
- [x] H02-B22/M003 `HRESULT CD3DDeviceLevel1::CreateSysMemUpdateSurface(UINT uWidth, UINT uHeight, D3DFORMAT fmtTexture, void *pvPixels, IDirect3DSurface9 **const ppD3DSysMemSurface)`（H02a:2397–2492；声明 H02b:378–384）。先清输出；非空像素要求 LDDM（断言）。LDDM 走 `CreateOffscreenPlainSurface`、固定系统内存池，有像素则引用调用方像素，否则没有共享参数；分配循环退出后走 `HandleDIE`。非 LDDM 路径按纹理上限断言，用单级、无采样、Usage=0 的系统内存纹理取第 0 级，退出释放临时纹理，成功表面引用留给调用方；`GetSurfaceLevel` 的失败由本层直接返回，不再映射。选定的创建路线失败不转走另一条路线。通用 `CreateTexture` 仅记录委托边。
- [x] H02-B22/M004 `HRESULT CD3DDeviceLevel1::CreateLockableTexture(const D3DSURFACE_DESC *pSurfDesc, CD3DLockableTexture **const ppLockableTexture)`（H02a:2319–2379；声明 H02b:373–376）。这是软件纹理上传冷路径的直接暂存创建边；本体也供其他调用方使用。断言设备入口及 managed/systemmem 池，输出初置空；一般单级，`AUTOGENMIPMAP` 时传 0 级，原生创建不传共享句柄。分配成功才创建受资源管理的锁定包装；包装失败由工厂释放输出（`d3dlockabletexture.cpp:42–71`），无论成功失败，本体归还局部原生纹理引用并经 `HandleDIE` 返回。M003 的离屏分支和本定义的原生分配共用回收循环（H02a:110–115；回收规则回链 [B14](#h02-b14)），它不等于上传重试。

- **表面路线。** `hwbitmapcolorsource.cpp:3040–3111,3216–3348,3664–3934,3944–4008`：有剩余脏区才准备上传。LDDM 且布局／步幅允许时引用位图像素，否则将脏区复制或转换到暂存面；相同位图指针可复用缓存表面并为本次调用取一引用。复制路径先解锁再提交；两条路径都上传至目标第 0 级，目标点相对预过滤范围，复制路径还将源矩形偏移至暂存面坐标。边框触边可展开为整面更新。首次失败停止后续提交；仍标记为锁定时清理尝试解锁，不覆盖首个错误；归还目标引用，外层先归还本次源表面引用再解位图锁。所有提交成功后才继续 mip 与 realization 缓存更新。`d3dglyphbank.cpp:392–405` 同样先解锁再传显式矩形／点；`HwVidMemTextureManager.cpp:314–340` 则传两个空值，成功才继续更新 mip，清理归还第 0 级引用。三处都是直接边，不另计。
- **纹理路线。** `hwdevicebitmapcolorsource.cpp:297–300,588–612,692–750,764–831`：设备作用域内按共享句柄选择；有句柄走共享表面的设备间复制，不经过 M001/M002，失败不切到软件路径。无句柄才按源描述惰建并缓存系统内存纹理（Usage=0、无多重采样）；整面写锁用 `D3DLOCK_NO_DIRTY_UPDATE`，逐脏区读回并显式 `AddDirtyRect`，解锁成功才借用两纹理指针做一次 M002。中间失败停止，仍需解锁时清理尝试且不覆盖主错误；暂存纹理不随一次上传释放，由色源析构归还。
- **候选对照。** 复用 [设备提交读证](../../reviews/m01-av/M01-E01-H200-H238.md)（`Core/Direct3D9Device.cs:4966–5001`，槽 30／31、空矩形／点、错误映射）和[系统内存表面创建读证](../../reviews/m01-av/M01-E01-H748-H790.md)（4426–4514）。这次只把它们对应到 H02 真实上传；不等同 AV 桩。候选设备守卫可先抛出；暂存表面非 WDDM 另有设备丢失守卫，成功空接口会抛出，失败时显式归还非空临时接口；原分配回收循环不能由候选槽位证明。`TryCreateLockableTexture`（4375–4387）按 usage 选 0／1 级并转交通用创建。`Direct3D9BitmapColorSource.cs:1685–1715,1781–1845` 对应引用或复制后的上传；显式解锁失败后已清锁标志，不同于原表面路线尚可能清理解锁。`Direct3D9VideoMemoryTextureManager.cs:144–167` 保留整面上传后才更新 mip，但在更新 mip 前已释放目标表面包装。`Direct3D9DeviceBitmapColorSourceSoftwareUpdater.cs:87–166,169–220` 对应缓存、手动脏区、解锁和清理，仅能证明调用注入的 `_updateTexture`，不能证明生产已绑定到设备 M002 对应入口。
- **对账与待证。** 新增静态 Reviewed **4** 个原定义（H02a 4、H02b 0）；配对声明、跨组直接边、既有错误映射和候选均不重计。E1 留实际平台与位图共享／暂存选路、有效池/格式/脏区、分配回收、失败后目标与解锁／引用归还时序及候选生产调用链；E2 留生产配置、`RECT`／`POINT` 布局及 x86/x64 原生槽／候选委托实际绑定。仅静态对应；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b23"></a>
## H02 / B23：通用纹理创建与兼容路径

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。范围为通用二维纹理创建及决定是否走该入口的直接兼容分流。已审系统内存上传和锁定包装回链 [B22](#h02-b22)，不重复勾证；独立的系统内存像素引用纹理入口不是本方法的分支。

- [x] H02-B23/M001 `HRESULT CD3DDeviceLevel1::CreateTexture(const D3DSURFACE_DESC *pSurfDesc, UINT uLevels, IDirect3DTexture9 **const ppD3DTexture, HANDLE *const pSharedHandle)`（H02a:2218–2271；声明 H02b:333–338，句柄地址缺省 `NULL`）。设备入口断言后，若设备丢失已处理且尚未重建，直接返回 `WGXERR_DISPLAYSTATEINVALID`，不调用底层也不清写输出或句柄。否则把宽、高、调用方指定的级数、Usage、Format、Pool、输出和可空的共享句柄地址原样交给 D3D9；不消费描述的 Type／多重采样字段，也不自行选级数、调整尺寸／格式／池或降级。共享句柄按源码注记是 D3D9.L 特性，由上层选路；本体不检测平台、不打开或关闭句柄、不改成无共享重试。正常成功把原生纹理引用直接交给调用者，不另加引用、包装或注册；本体不在失败出口清空或归还驱动可能已写出的引用。
- **分配与失败。** `Mt(D3DTexture)` 计量标记包住分配（H02a:2247–2268）；宏（110–115）仅在资源管理器同意时以相同参数重新分配。`d3dresource.cpp:1260–1352` 仅对 `D3DERR_OUTOFVIDEOMEMORY` 或软件设备的 `E_OUTOFMEMORY` 尝试清理释放队列、延迟销毁及淘汰当前未用的可淘汰资源；回收器不要求再试即保留本次结果，无固定次数或换池回退。循环外才调用 `DbgInjectDIE`、记录 `MIL_THR`，再走 [B17 `HandleDIE`](#h02-b17)（H02b:863–875），仅把驱动内部错误登记为设备显示失效并映射成 `WGXERR_DISPLAYSTATEINVALID`，不在本体拆卸设备。`DbgInjectDIE` 是共享诊断边：`!DBG` 空实现（H02a:79–83），`DBG` 且诊断标签开启时可把已成功的结果改成驱动内部错误（6528–6557）；在底层已经写出结果之后，不能据上层失败状态推断出参为空。入口断言只检查调用方已满足设备保护（H02b:195–208）；不代为进入设备作用域，不切换场景或绑定。
- **普通创建与所有权。** `d3dglyphbank.cpp:430–477,490–524` 的字形暂存面／字形图集以选定 alpha 格式分别用 `SYSTEMMEM`／`DEFAULT` 单级无共享创建；暂存路径先调尺寸再创建，取第 0 级并归还局部引用。位图色源 `hwbitmapcolorsource.cpp:2591–2621` 传已选格式、级数、Usage 和可淘汰性；纹理渲染目标 `hwtexturert.cpp:94–142,270–328` 则先验证能力、拒绝过大或被调整的尺寸，使用 `RENDERTARGET`、`DEFAULT`、单级、无共享。两者经 `CD3DVidMemOnlyTexture::Create`（`d3dvidmemonlytexture.cpp:29–123`）先取原生引用，创建包装后总归还局部引用；包装成功才移交包装引用，失败归还未交付包装。级数、格式、大小记账及 `AddRef` 属资源包装（`d3dtexture.cpp:63–145`），不是 M001。9Ex 初始化可选择 `D3DPOOL_MANAGED_INTERNAL`（H02a:425–430），M001 不自行替换传入的池。
- **兼容分流。** [B22 暂存面](#h02-b22)的 LDDM 判据是 `Caps2.CANSHARERESOURCE`（H02b:547，`HwCaps.h:31–37`），有则调用离屏表面创建，不经 M001；无则断言尺寸不超过纹理上限，经 M001 创建单级 `SYSTEMMEM` 纹理、取第 0 级后归还临时纹理。B22 锁定纹理是另一原生创建入口，按 `AUTOGENMIPMAP` 决定 0／1 级，不复用 M001 的丢失守卫。共享前缓冲 `InteropDeviceBitmap.cpp:205–235,750–795` 默认软件复制；有从纹理 StretchRect 的能力，再同时满足 9Ex 与可共享资源才选共享；否则仅旧系统且 GetDC／ReleaseDC 成功才选 BitBlt。共享路径把句柄地址经 `HwBitmapCache.cpp:832–861` 传至设备位图色源；软件路径不给句柄，BitBlt 另用无共享纹理加中转表面（`HwBitBltDeviceBitmapColorSource.cpp:166–200`）。`hwdevicebitmapcolorsource.cpp:335–347` 复用已有纹理时加引用而不新建；否则创建后才存储共享值。已选前缓冲创建失败不会在该分派改走另一支。LDDM 能力位、9Ex 接口及是否提供句柄是不同条件，不互相替代。
- **候选直接证据。** `Core/Direct3D9Device.cs:4268–4372,4516–4554` 中，无共享与 `ref nint` 两个通用入口均在已处置时抛出，先清托管输出，已处理丢失则不提交且不改句柄；共享入口固定句柄地址后转发字段。核心的注入分支只转交六个参数（宽、高、级数、Usage、Format、Pool），不写回句柄或生成纹理包装；原生分支调用 Stdcall 槽 23，负 HRESULT 时归还非空接口并映射错误，成功空接口抛出，否则创建持引用的资源包装后归还局部引用（`Core/Direct3D9Texture.cs:92–158`）。此归还不在 `finally`，不能由正常 HRESULT 路径推定包装抛异常时的回收；外层 `CreateTexture` 会把失败 HRESULT 转异常。所核核心无原版分配回收循环或诊断注入。候选渲染目标走无共享单级入口（`Core/Direct3D9TextureRenderTarget.cs:350–385`）；位图 requirements 保留级数和可淘汰标记；锁定纹理及暂存面边回链 B22，其中非 WDDM 暂存面直接调用槽 23，不经通用包装。`Core/Direct3D9BitmapColorSource.cs:568–626` 只证明共享创建设定被传给注入委托；`Core/Direct3D9InteropColorSource.cs:42–82` 有按已有句柄是否为零选择原生参数的独立前缓冲色源，不证明两者已绑定到通用 `ref nint` 入口或沿用原平台分流。
- **对账与待证。** 新增静态 Reviewed **1** 个原定义（H02a 1、H02b 0）；配对声明、共享诊断的两种配置、能力读取、跨组资源包装、既有定义及候选只作直接证据，不重计。E1 待用实际生产入口核对普通、共享、暂存及互操作各分支的有效参数与句柄更新、已处理丢失时输出、资源回收重试和包装失败清理／异常差异；E2 待核诊断配置、`D3DSURFACE_DESC`／`SurfaceDesc`、可选句柄地址及 x86/x64 的实际委托和原生槽绑定。仅静态对应，不判运行等价；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b24"></a>
## H02 / B24：系统内存像素引用创建

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。同批只核用现有像素创建 D3D9 引用对象：纹理本体和相邻表面的非空像素分支。无像素暂存、上传提交和通用共享句柄创建分别回链 [B22](#h02-b22)／[B23](#h02-b23)，不重审。原 `src` 按 `CreateSysMemReferenceTexture` 检索仅见注释、定义和配对声明；相邻范围未见另一同合同定义或内联转发，不把文本命中当作生产可达性证据。

- [x] H02-B24/M001 `HRESULT CD3DDeviceLevel1::CreateSysMemReferenceTexture(const D3DSURFACE_DESC *pSurfDesc, void *pvPixels, IDirect3DTexture9 **const ppD3DSysMemTexture)`（H02a:2510–2557；声明 H02b:386–393）。断言 `SYSTEMMEM` 与 LDDM，先清输出；直接调用原生 `CreateTexture`，固定 1 级，传描述的宽、高、Usage、Format、Pool，最后一参始终为局部像素指针的地址。不是 B23 的通用转发，也不自行选无共享路线。成功将原生纹理引用交给调用方，不复制、接管或释放像素；背后像素存储须由调用方保持有效，直至引用对象不再使用它。分配只按共享回收循环重试（H02a:110–115；规则见 B23），不改参数或回退；循环后记录 `MIL_THR` 并走 [B17 `HandleDIE`](#h02-b17)，仅把驱动内部错误登记并映射为 `WGXERR_DISPLAYSTATEINVALID`。失败出口不再清写输出，也不归还底层可能写出的引用；不承诺失败必为空。旧平台 `E_NOTIMPL` 是源码注记，不是本体显式分支（H02a:2503–2507）。
- **同合同表面边及候选。** 已入账的 `CreateSysMemUpdateSurface`（H02a:2397–2443，H02b:378–384）在 LDDM 且像素非空时，以同样的像素指针地址创建 `SYSTEMMEM` 离屏表面，先清输出，分配后走 `HandleDIE`，创建失败不切换路线。它是独立表面入口，不转发到引用纹理；整定义仍归 B22。候选 `Core/Direct3D9Device.cs:4389–4424` 直接走槽 23，保留单级和像素指针地址，但先检查设备处置／空设备，未见 LDDM／池断言或分配回收循环；负返回先释放非空原生引用再映射，成功空接口抛异常。`Core/Direct3D9SystemMemoryReferenceTexture.cs:9–29` 接管成功的原生引用而不 `AddRef`；属性借出指针，`Dispose` 释放纹理并清空，不保存或释放像素存储。同文件相邻的表面创建入口（`Core/Direct3D9Device.cs:4426–4456`）只并入 WDDM 非空像素分支对照。候选 `Code` 内按 `TryCreateSystemMemoryReferenceTexture` 检索仅见定义；候选包装不是另一原方法，也不另拆批。
- **对账与待证。** 新增静态 Reviewed **1**（H02a 1、H02b 0）。E1 待证实际生产调用、像素存储与 COM 引用的释放顺序、失败出参；E2 待证实际 LDDM/WDDM 能力、描述布局和 x86/x64 槽绑定。仅静态对照，不判运行等价或缺实现。正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b25"></a>
## H02 / B25：渲染目标表面创建与资源登记

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。两个定义同批交付，覆盖从原生创建到包装登记或裸引用移交，再到失败与使用后的归还。格式探测、状态解绑、复制提交及回收器只作直接边证，不另开批、不重计。

- [x] H02-B25/M001 `HRESULT CD3DDeviceLevel1::CreateRenderTarget(UINT, UINT, D3DFORMAT, D3DMULTISAMPLE_TYPE, DWORD, bool, CD3DSurface **const)`（H02a:1838–1868；声明 H02b:278–286）。宽、高、格式、采样类型／质量与可锁定性不变，先经 M002 得一份局部原生引用，再用 `m_resourceManager` 创建 `CD3DSurface`；退出总归还该局部引用。若 M002 失败，尚未进入包装，本方法未清写调用方的包装出参；若包装失败，包装工厂清空出参并归还未交付包装。`GetDesc` 等包装错误直接返回，不再过 `HandleDIE`。
- [x] H02-B25/M002 `HRESULT CD3DDeviceLevel1::CreateRenderTargetUntracked(UINT, UINT, D3DFORMAT, D3DMULTISAMPLE_TYPE, DWORD, bool, IDirect3DSurface9 **const)`（H02a:1882–1931；声明 H02b:288–296）。先清裸出参；调用者须满足设备入口和已通过格式测试的断言（[B04](#h02-b04)），本体不主动探测或降级。`Mt(D3DRenderTarget)` 下按原参数调用 D3D9，共享句柄地址固定 `NULL`。同一分配循环只在回收器要求时以原参数重试（H02a:110–115；回收条件见 [B23](#h02-b23)），无格式、采样或锁定回退。循环后才检查 HRESULT；成功偷取局部引用交付，不 `AddRef`、不登记；失败保持出参为空并归还仍持有的局部引用，最后走 [B17 `HandleDIE`](#h02-b17)。本方法不额外把普通 `D3DERR_DEVICELOST` 改写为显示状态失效。
- **追踪与清理。** `d3dsurface.cpp:29–137`：包装构造对原生面 `AddRef`，先 `GetDesc` 再登记；`SYSTEMMEM` 计零，否则按格式字节数×宽×高×采样数估计（显式 2 样本以上取枚举值，其余按 1）。分配或取描述失败不登记；后者释放包装时由析构归还它的原生引用。`d3dresource.cpp:75–93,254–309`：登记默认进不可淘汰表并加计量，不给包装增加引用。最后一个外部包装引用归还后进入回收队列（`ResourcePool.cpp:43–74`，`d3dresource.cpp:484–523`）；管理器销毁时先回调，按 Usage 通知设备解除使用并释放／清空原生面，再摘链扣减计量（`d3dsurface.cpp:152–173`，`d3dresource.cpp:744–853`）。不追踪的直接边是读回需要不同尺寸或格式时的中转面：调用方先核源格式，沿用源格式和采样参数，要求不可锁定，并在共同退出处释放（`d3dsurface.cpp:379–415,478–482`）。已追踪的直接边包括无焦点窗口时的 128×128 可锁定格式探测（H02a:1071–1099）、BitBlt 可锁定中转及按需创建的 3D 多采样中转（`HwBitBltDeviceBitmapColorSource.cpp:190–208`，`hwsurfrt.cpp:2934–2975`）。
- **候选对照。** `Core/Direct3D9Device.cs:4807–4931`：原生分支经 Stdcall 槽 28 保留六个创建参数及空共享地址；负 HRESULT 先释放非空原生面再作驱动内部错误映射，成功空接口抛异常；未见原回收重试。追踪分支的注入委托只接收宽、高、格式和采样类型，负结果处置并清空返回面；不追踪入口不经该委托。追踪的原生分支接管引用而不另加引用，取描述失败归还该引用；成功后登记估算大小，销毁时先通知设备再释放并清指针（`Direct3D9Surface.cs:101–167,530–566`，`Direct3D9Resource.cs:9–19,70–114`，`Direct3D9ResourceManager.cs:128–158,190–212`）。`Direct3D9UntrackedSurface.cs:7–29` 直接接管引用、不登记，`Dispose` 释放清空；读回调用方在 `finally` 处置中转面（`Direct3D9Surface.cs:353–400,464–466`）。两种包装的构造异常未由上述负 HRESULT 清理路径覆盖。
- **对账与待证。** 新增静态 Reviewed **2**（H02a 2、H02b 0）；配对声明、包装／登记／调用边和候选均不重计。E1 留生产路由与委托参数、回收重试、包装失败／异常及登记到释放时序；E2 留格式断言／能力配置、ABI 布局和 x86/x64 实际槽位／委托绑定。不判运行等价或缺实现；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b26"></a>
## H02 / B26：渲染目标读回提交

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。覆盖普通渲染目标到系统内存及调用方缓冲；复用 [B21 复制](#h02-b21)、[B22 暂存](#h02-b22)、[B25 中转面创建](#h02-b25)。

- [x] H02-B26/M001 `HRESULT CD3DDeviceLevel1::GetRenderTargetData(IDirect3DSurface9 *pSourceSurface, IDirect3DSurface9 *pDestinationSurface)`（H02a:1943–1963；H02b:298–301 仅声明）。借用两个表面指针，按源、目标顺序一次提交；本体不分配、不锁定、不校验尺寸／格式／采样、不重试或直接拆卸设备。普通 `D3DERR_DEVICELOST` 先改为 `WGXERR_DISPLAYSTATEINVALID`，再过 [B17 `HandleDIE`](#h02-b17)；驱动内部错误由该助手记录失效原因并同样映射，其余结果原样返回。
- **直接助手（H14a 边证）。** `CD3DSurface::ReadIntoSysMemBuffer`（`d3dsurface.cpp:277–483`）算整字节行宽并断言设备使用作用域；`MANAGED`／`SYSTEMMEM` 同格式才取原面局部引用，跳过 GPU 读回。其他池按请求尺寸及输出格式建系统内存面；仅 LDDM、输出步幅等于紧排步幅且无裁剪时，引用调用方像素，跳过 CPU 拷贝。尺寸或格式不同先探测源格式，建沿用**源**格式及采样类型／质量的不追踪中转面，再 `StretchRect` 到原点后读回；否则直读原面。同尺寸、同格式及非多采样源是原生提交约束：此处没有显式格式转换或采样消解，不把中转视作两者成功的证据。
- **复制与归还。** CPU 路径只读锁原点矩形（含直接锁原面分支）；无裁剪或空列表按整个请求，否则按交集相对偏移和各自步幅逐行拷贝。锁失败不拷贝；正常路径忽略解锁结果，锁后偏移检查失败直接到统一释放，不另解锁。退出先归还锁定面引用，再归还中转面。`hwdevicebitmapcolorsource.cpp:509–572` 在有效范围内偏移输出并取第 0 级面，退出归还；`d3dswapchainwithswdc.cpp:155–189` 将脏矩形读至缓存 DIB，成功才交 HDC。`HwUtils.cpp:226,277` 为原生旁路，AV 和 ShaderGen 同名入口不归本批。
- **候选对照。** `Core/Direct3D9Device.cs:4933–4949` 先检查处置／空设备，经 Stdcall 槽 32 转交源、目标，先映射普通丢失，再走内部错误处理。`Core/Direct3D9Surface.cs:263–467` 保留直接引用、暂存、中转、读回和裁剪复制分流，增加缓冲及参数检查；中转仍沿用源格式和采样。直接锁原面时用实际源矩形，暂存才锁原点矩形；成功锁定后在 `finally` 解锁并忽略结果，外层 `finally` 先处置系统内存面再处置中转面。[M01 同名接口读证](../../reviews/m01-av/M01-E01-H243-H294.md)仅复用候选锚点，不将 AV 桩当作原合同。
- **对账与待证。** 新增静态 Reviewed **1**（H02a 1、H02b 0）；声明、H14a 助手、其他组调用边、既有定义及候选均不重计。E1 留实际选路、格式／采样约束、裁剪像素以及失败后的解锁和释放时序；E2 留设备配置、锁定描述布局及 x86/x64 原生槽实际绑定。不判运行等价或缺实现；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b27"></a>
## H02 / B27：附加交换链创建

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核附加交换链的创建、包装交付和失败归还。

- [x] H02-B27/M001 `HRESULT CD3DDeviceLevel1::CreateAdditionalSwapChain(const CMILDeviceContext *, D3DPRESENT_PARAMETERS *, CD3DSwapChain **const)`（H02a:1974–2079；H02b:272–276 仅声明）。断言设备入口和格式已通过测试，清包装出参；先检查缓存失效 HRESULT，再以纹理宽高上限拦截超限并返回显存不足，不提交原生创建。原生创建直接传可写参数结构，分配循环只按既有回收规则重试；成功后用调用返回后的 `BackBufferCount` 包装。仅当上下文非空、非 HAL、设备为 Ex 且格式为 A8R8G8B8 或 X8R8G8B8 时保留软件 DC 上下文；否则传空。统一清理归还局部原生引用；创建或包装的驱动内部错误先记入 `m_hrDisplayInvalid`，与普通设备丢失均映射为 `WGXERR_DISPLAYSTATEINVALID` 并在入口保护内标记设备不可用，不走 `HandleDIE`。
- **直接边证。** `d3dswapchain.cpp:41–119,172–259`：工厂清出参；计数为零时查询呈现参数，按上下文选择普通或软件 DC 包装；普通构造持有原生引用并可查询 Ex，初始化登记链资源并包装各后备面；工厂初始化失败归还包装，析构归还已持有的面与交换链接口。`hwhwndrt.cpp:281–322` 先归还旧链，非零尺寸下更新参数并创建，成功后取第 0 个后备面。两处仅作边证。
- **候选及待证。** `Core/Direct3D9Device.cs:5206–5281` 清出参并检查已标记失效及纹理上限；注入且两上限均为零时跳过上限检查。注入分支失败会清理返回的包装；原生分支走 Stdcall 槽 13，参数为本地副本，包装收到调用后的计数；原生失败及包装 HRESULT 路径归还局部原生引用。候选该入口无原版上下文选择或显式分配回收循环。E1 留生产选路、参数有效值、软件回退、包装失败及归还顺序；E2 留实际能力、呈现参数布局及 x86/x64 槽／委托绑定。新增静态 Reviewed **1**（H02a 1、H02b 0），不重计边证或候选；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b28"></a>
## H02 / B28：取得已有交换链

[组任务](#L13) · [权威账](index.md#h02-local) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核已有链的取得与包装；[B27](#h02-b27) 的附加链创建只回链。

- [x] H02-B28/M001 `HRESULT CD3DDeviceLevel1::GetSwapChain(UINT uGroupAdapterOrdinal, CD3DSwapChain **const ppSwapChain)`（H02a:1792–1826；H02b:263–266 仅声明）。断言设备入口，先清包装出参，按传入序号取得已有原生链；每次新建包装，不创建原生链。工厂接收资源管理器、后备缓冲数 `0`（从链的呈现参数取得后备缓冲数）及空呈现上下文（普通 GetDC）；沿用 [B27 工厂边证](#h02-b27)。获取或包装后统一归还局部原生引用，再经已入账的 [B17 `HandleDIE`](#h02-b17) 返回。
- **候选及待证。** `Core/Direct3D9Device.cs:5121–5148` 检查设备有效性、清出参并经 Stdcall 槽 14 按序号获取；获取失败归还临时引用并处理错误，成功却返回空接口则抛异常；以 `0` 包装，返回前归还临时引用，包装 HRESULT 失败经错误处理，其余返回原获取结果。[M01 同名记录](../../reviews/m01-av/M01-E01-H097-H117.md#m01-f014-h112--getswapchain) 只复用候选与工厂读证，AV 桩不是本合同。E1 留生产调用与索引语义、失败出参与归还时序；E2 留生产配置及 x86/x64 实际槽绑定。新增静态 Reviewed **1**（H02a 1、H02b 0），声明、既有直接边与候选均不重计；正式门不勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b29"></a>
## H02 / B29：一次呈现与失败传播

[组任务](#L13) · [模块权威账](index.md#h02-local) · [试点入口](index.md#h02-present-pilot) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核一次 `Present` 的本地直达链，[B27](#h02-b27)／[B28](#h02-b28) 仅作既有前置，不重审。

- [x] H02-B29/M001 `HRESULT CD3DDeviceLevel1::Present(CD3DSwapChain const *pD3DSwapChain, CMILSurfaceRect const *prcSource, CMILSurfaceRect const *prcDest, CMILDeviceContext const *pMILDC, RGNDATA const *pDirtyRegion, DWORD dwD3DPresentFlags)`（H02a:3117–3283；H02b:441–448 仅声明）。入口已有显示失效时调用 `MarkUnusable(false)` 后读取失效值返回，不提交；活跃场景先 `EndScene`（[B07](#h02-b07)），失败直退。`PresentWithHAL()` 二选一，D3D 取包装内原生链并传 D3D flags，GDI 传包装链且无该 flags；分支失败直退，不互相回退。分支成功后才按原场景状态尝试 `BeginScene`。`processed` 且非 LDDM、未禁用 GPU throttling 才在计数递增、取时间戳后调用 `InsertGPUMarker(timestamp)`；仅记此调用和 HRESULT，不展开计量／排队。
- [x] H02-B29/M002 `HRESULT CD3DDeviceLevel1::PresentWithD3D(IDirect3DSwapChain9 *pD3DSwapChain, CMILSurfaceRect const *prcSource, CMILSurfaceRect const *prcDest, CMILDeviceContext const *pMILDC, RGNDATA const *pDirtyRegion, DWORD dwD3DPresentFlags, bool *pfPresentProcessed)`（H02a:3294–3395；H02b:886–894 仅声明）。原生 `Present` 接收源／目标矩形、上下文 HWND 和 flags；源矩形为空时脏区强制为空。按诊断接缝之后的 HRESULT 分流：精确 `S_OK` 才置 processed；模式切换转 `D3DERR_DEVICELOST`；遮挡走该分支本地等待／窗口通知并返回 `S_OK`、保持未 processed；只将失败交共同处理。不审等待节拍或原生槽本体。
- [x] H02-B29/M003 `HRESULT CD3DDeviceLevel1::HandlePresentFailure(CMILDeviceContext const *pMILDC, HRESULT hr)`（H02a:3411–3490；H02b:896–898 仅声明）。仅接收失败；有当前 RT 时清无引用指针、尽力切 dummy RT、解除深度使用（[B09](#h02-b09)），不经会结束场景的常规 RT 解绑。无效 HWND 优先返回对应 Win32 HRESULT；否则 `E_FAIL`／`D3DERR_DRIVERINTERNALERROR` 转设备丢失并通知适配器错误政策；LDDM `E_INVALIDARG` 转 `WGXERR_NEED_RECREATE_AND_PRESENT`。丢失／挂起／移除统一为 `WGXERR_DISPLAYSTATEINVALID` 并调用 `MarkUnusable(false)`；其余保留 HRESULT。
- [x] H02-B29/M004 `HRESULT CD3DDeviceLevel1::PresentWithGDI(CD3DSwapChain const *pD3DSwapChain, CMILSurfaceRect const *prcSource, CMILSurfaceRect const *prcDest, CMILDeviceContext const *pMILDC, RGNDATA const *pDirtyRegion, bool *pfPresentProcessed)`（H02a:3502–3669；H02b:877–884 仅声明）。取 0 号后备面及尺寸，成对等尺寸矩形为断言合同；空矩形分支的源 bottom 实参取宽、目标 bottom 取高。以源区 `GetDC(0, …)` 成功即置 processed，并非 GDI 已绘制；脏区参数不使用。按上下文模式提交 `UpdateLayeredWindowEx`（接收原源矩形，`ERROR_GEN_FAILURE` 对应 HRESULT 归 `S_OK`）或 `BeginRendering` 后以 `SRCCOPY` 做 `BitBlt`，其余 `E_NOTIMPL`。清理先归一主失败，再对非空后备 DC `ReleaseDC(0, …)`，归还后备面引用，最后对非空前台 DC `EndRendering`；只核借还调用，不展开包装。

**可判验收（静态判据，不代表运行通过）。** ① 已失效或 `EndScene` 失败时无提交；D3D 源矩形空时脏区实参为空，遮挡不进 marker，模式切换走设备失效。② GDI 对非空 DC 按上述顺序归还；对非方形全缓冲分别核对借用源区与目标高度，不能把两个参数写成同高。提交失败先归一；`ReleaseDC` 失败仅能替换成功值，不覆盖既有失败，也不回流本函数的失败归一。③ `BeginScene` 的次级失败不直接跳转清理；若进入 marker 分支，时间戳失败直退，若取时成功，`IFC(InsertGPUMarker(...))` 重新赋结果，不能假定保留此前的次级失败（`instrumentationapi.h:73–79,694–707,711–742`）。

**未决。** E1：真实调用方选路、窗口／矩形与 0 号面身份（含非方形）、普通／软件 DC 借还及失败组合的实际可观察结果未证；需调用方到包装边的独立证据，不把源码实参差异当成已证运行差异。E2：生产 HAL／GDI、LDDM、诊断和 marker 门控配置、x86/x64 原生槽及托管实际绑定未证；需各生产配置的路由／绑定证据。H42/H15/H16 仅作待核接缝，不开组。新增静态 Reviewed **4**（H02a 4、H02b 0）；声明、既有定义及下游接缝不计。正式门未勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b30"></a>
## H02 / B30：呈现节拍与栅线

[组任务](#L13) · [模块权威账](index.md#h02-local) · [动态入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)。范围止于能力位、查询／同步等待、缓存和结果；单次呈现／遮挡等待复用 [B29](#h02-b29)，借还与提交边界复用 [H42/H15/H16 共用合同](#h15-h16-dc-contract)，不重审，不将遮挡等待或 GDI/DC 当成此处的节拍回退。目标调度、marker／排队、H03 和外部 API 本体不领取。

- [x] H02-B30/M001 `BOOL CD3DDeviceLevel1::SupportsGetScanLine() const`（H02b:714，内联）。查询的直接能力助手，返回 `m_caps.Caps & D3DCAPS_READ_SCANLINE`；只读缓存能力位，不探测驱动，也不决定 Ex 等待能力。
- [x] H02-B30/M002 `HRESULT CD3DDeviceLevel1::GetRasterStatus(UINT uSwapChain, D3DRASTER_STATUS *pRasterStatus)`（H02b:716–723，内联）。能力检查仅为断言，无本地 HRESULT 拒绝分支；将链索引和原输出指针交给 D3D9，透传 HRESULT，不预清、修正或另写出参，不经 `HandleDIE`，无等待循环或备用查询。失败后的输出不能由本层保证。
- [x] H02-B30/M003 `HRESULT CD3DDeviceLevel1::WaitForVBlank(UINT uSwapChainIndex)`（H02a:6075–6128；H02b:725–727 仅声明）。初始 `Tested=false`、`HWVBlank=true`（H02a:243–244，既有构造边）。无 Ex 不等待、不改标志，返回 `WGXERR_NO_HARDWARE_DEVICE`。有 Ex 首次先置 `Tested=true`，再取 QPF、开始 QPC、同步等待传入索引、结束 QPC；`MIL_THR` 赋等待 HRESULT，不因该调用失败而跳过结束 QPC。整数毫秒 `(end-start)*1000/freq` 严格小于 75 且 HRESULT 非负才缓存支持并保留原返回；否则缓存不支持并返回 `WGXERR_NO_HARDWARE_DEVICE`。源码所注 DX 约 100 ms 超时不是本层保证或主动取消；75 ms 是等待返回后的首测分类，不是等待上限。后续仅在缓存支持时再同步调用 Ex，不重新取时；失败归一为 `WGXERR_NO_HARDWARE_DEVICE`，不撤销支持标志，下次仍可等待。缓存不支持则跳过 Ex，返回同一回退信号；本层不实现软件／定时器回退。

**同合同直接边（不重计）。** `instrumentationapi.h:32–44,597–613,737–742`：QPF／任一 QPC 失败时 `IFCW32` 取 Win32 HRESULT（无失败码则 `WGXERR_WIN32ERROR`）直接跳 `Cleanup`，绕过支持计算和失败归一；`Tested` 保持已置，`HWVBlank` 保持初值，因此后续有 Ex 会走不取时的等待。结束 QPC 失败时 Ex 调用已经发生，计时错误替代此前 Ex 结果。出口统一过 [B17 `HandleDIE`](#h02-b17)，普通 Ex 失败归一后已不再以原驱动错误进入该助手。`hwdisplayrt.cpp:1283–1304` 只核直接入口边：显示有效且设备非空才在设备作用域等待链 0，否则返回无硬件信号；不据此断言生产链始终是目标窗口对应的链。

**托管候选（非等价结论）。** `Core/Direct3D9Device.cs:648–655,1594–1607,1935–1975`：能力属性单独读取；查询先检查处置／空设备、将 `out` 置默认再调 D3D9 槽 19，槽可改写输出，失败不能保证仍是默认值。等待可走注入委托（即使无 Ex）或 Ex 槽 124；首测对非负 ticks 作 75 ms 比较，缓存拒绝时跳过底层；后续负返回归无硬件且不清缓存。计时委托／处置异常非原生 QPF/QPC HRESULT 分支。`Core/Direct3D9SurfaceRenderTarget.cs:808–818` 仅作直接链 0 转发候选，不重开目标组。

**可观察验收判据（仅静态，未执行）。** ① 记录能力位、链索引、底层调用次数、原始与最终 HRESULT、输出调用前后值；成功时核 `InVBlank`／`ScanLine` 由底层写回，失败时只核透传与本层写入策略，不消费未证有效的输出；能力断言不等于发布版回退。② 分别记录无 Ex、首次成功且低于 75 ms、恰达／超过 75 ms、首次底层失败、已支持后的成功／失败、缓存拒绝；核 Ex 次数、进入／返回时间、是否取时及两标志，区分真实同步等待、直接返回和仅发回退信号。③ 分开核 QPF、起始 QPC、结束 QPC 失败：前两种零次 Ex，后一种一次；观察返回与下次仍可等待且不重测的状态。遮挡等待、呈现处理标记与 DC 借还保持既有判据，不作本批新观察。

**未决。** E1 留实际查询消费者、能力前置条件、链索引与显示器身份、有效输出与失败写入、驱动实际阻塞／超时、计时失败后重入及上层是否消费无硬件信号并选回退；下一取证为独立可达性证据和经另行授权的分支记录。E2 留生产 D3D9／Ex 及计时来源、诊断／断言配置、x86/x64 槽与 `D3DRASTER_STATUS` 布局、托管实际绑定；下一取证为各生产配置的路由与 ABI 证据。本包净新增静态 Reviewed **3**（H02a 1、H02b 2）；构造、配对声明、共享助手已记定义、外组边及候选不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门未勾，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b31"></a>
## H02 / B31：GPU marker 插入与同次失败清理

[组任务](#L13) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅普通图形进度诊断：从 marker 插入到局部对象清理、禁用与重置；[B29](#h02-b29) 仅回链，不重审 `Present`。不领取查询消费、排队计量、正常回收、帧推进、设备失效调用方或 H22 本体。

- [x] H02-B31/M001 `HRESULT CD3DDeviceLevel1::InsertGPUMarker(ULONGLONG ullMarkerId)`（H02a:6307–6414；H02b:850 起仅声明）。ID 严格小于缓存值或设备为空时跳至共同清理；相等不因 ID 被拒。首次用空出参探测 EVENT 查询，非负才置 enabled，无论探测结果均置 tested；未启用路径记入传入 ID，不提交。启用时从 free 尾部取出并重置对象，或创建 EVENT 查询及包装；发出 marker 后才尝试加入 active，入列后局部指针清空。本方法的成功入列分支没有直接写 `m_ullLastMarkerId`，不能据此推断消费侧如何更新它。
- [x] H02-B31/M002 `void CD3DDeviceLevel1::ResetMarkers()`（H02a:6139–6157）。`lastConsumed=lastMarker` 是重置记账，不是 GPU 已消费的观察。先逐个删除并清空 free，再逐个删除并清空 active；不复位标志，不返回 HRESULT。
- [x] H02-B31/M003 `void CD3DDeviceLevel1::SetGPUMarkersAsEnabled()`（H02b:905–908）：只置 enabled 位。
- [x] H02-B31/M004 `void CD3DDeviceLevel1::DisableGPUMarkers()`（H02b:910–914）：只清 enabled 位，再调用 M002；不清 tested 或 consumed 位。
- [x] H02-B31/M005 `bool CD3DDeviceLevel1::AreGPUMarkersEnabled() const`（H02b:916–919）：只读取 enabled 位。
- [x] H02-B31/M006 `void CD3DDeviceLevel1::SetGPUMarkersAsTested()`（H02b:921–924）：只置 tested 位。
- [x] H02-B31/M007 `bool CD3DDeviceLevel1::AreGPUMarkersTested() const`（H02b:926–929）：只读取 tested 位；不发起探测。

**同次清理顺序。** 先删除未交给 active 的局部包装（包括已成功发出但入列失败），然后检查 active 是否严格超过 35（H02a:77,6383–6395）；超限即禁用并清表，即使该次先因其他条件跳到清理。`D3DERR_DEVICELOST`／`D3DERR_NOTAVAILABLE` 转 `S_OK`，两者本身不触发失败禁用，但不撤销前一步超限禁用；其他失败转 `S_OK` 并禁用。出口回链 [B17 `HandleDIE`](#h02-b17)，不将原 marker 失败码当成出口值。H22 只作生命周期边（`gpumarker.cpp:33–53,67–72,86–96`）：包装持有查询并在析构时归还，复用重置 ID／对象标志，提交为 `Issue(D3DISSUE_END)`；未持有包装的查询归还不能仅以 `delete pMarker` 证明，查询成功而包装分配失败的归属留 E1 核实。

**候选与验收（仅静态）。** `Core/Direct3D9Device.cs:1682–1755,1881–1933` 可见能力缓存、尾部复用、`finally` 处置未入列包装及禁用清表；托管早退不经过末尾积压检查，异常也不等价于原生 HRESULT 归一，不能判等价。后续判据分开记录首次探测／禁用后再入、复用／新建、提交或入列失败、积压等于与超过阈值；逐次对照原始及最终 HRESULT、tested/enabled、free/active 数与归还责任，区分清表记账与真实 GPU 完成。E1 留生产调用、查询归属与上述状态观察；E2 留各生产配置的启用策略、x86/x64 实际查询绑定与托管路径。新增静态 Reviewed **7**（H02a 2、H02b 5），配对声明、已记助手、H22 边与候选不计；H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b32"></a>
## H02 / B32：呈现排队计量：GPU marker 消费与正常回收

[组任务](#L13) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅普通图形观测，止于返回、计数出参、消费状态及 active/free 归属。[B31](#h02-b31) 仅复用 tested/enabled、禁用与重置记录；不含插入重审、`AdvanceFrame`、设备失效调用方或外组本体。

- [x] H02-B32/M001 `HRESULT CD3DDeviceLevel1::GetNumQueuedPresents(UINT *puNumQueuedPresents)`（H02a:6250–6294）。先将出参置 0；未探测、未启用或 LDDM 均直接返回成功，不查询。自上次 flush 的成功呈现数达到 3 时（H02b:31），首轮带 flush；否则首轮之后若 active 仍严格大于 2，再做一次带 flush 的消费。消费失败经 IFC 返回、出参仍为 0；两轮均未失败时也只有历史 consumed 位为真才输出当前 active 数。零不等于实际排队为空。
- [x] H02-B32/M002 `HRESULT CD3DDeviceLevel1::ConsumePresentMarkers(bool fForceFlush)`（H02a:6170–6214）。从 active 尾向前查；遇到首个报告已消费的项，回收该项及前缀，然后停止；查询及回收的失败经 IFC 出口。只有带 flush 且查询返回未消费、继续扫描时才清本轮 flush 参数及成功呈现计数；空表或首查已消费不走此清零点。带 flush 参数不保证 H22 实际发出 GetData。
- [x] H02-B32/M003 `HRESULT CD3DDeviceLevel1::IsConsumedGPUMarker(UINT uMarkerIndex, bool fFlushMarkers, bool *pfMarkerConsumed)`（H02a:6430–6475）。断言 active 非空、已启用及索引有效，转交查询出参。底层 `D3DERR_DEVICELOST` 本地视为已消费并转 `S_OK`；非负且出参为真才置历史 consumed 位。其他负值转 `S_OK`、回链 B31 禁用／重置，并置出参为真，但该分支本身不置历史位。这两个分支的输出不等同于 GPU 正常完成；禁用清表也不计作正常迁移。仅记查询层返回及状态，不追设备失效调用方。
- [x] H02-B32/M004 `HRESULT CD3DDeviceLevel1::FreeMarkerAndItsPredecessors(UINT uIndex)`（H02a:6489–6518）。先写选中项 ID 到 `m_ullLastConsumedMarkerId`；按原顺序把索引 `0..uIndex` 逐个加入 free，每次成功后将对应 active 槽置空。全部成功后把剩余后缀前移并缩减 active 计数；正常迁移不析构包装。若 free 加入失败，返回该错误，不回滚已转移项或 ID，也不进入后缀搬移和缩表；不可把此时的槽计数当作成功回收后的排队数。
- [x] H02-B32/M005 `bool CD3DDeviceLevel1::IsLDDMDevice() const`（H02b:547）。以缓存 `m_caps` 转发 `HwCaps::IsLDDMDevice`，仅用作本入口旁路条件；外组能力助手不计。
- [x] H02-B32/M006 `void CD3DDeviceLevel1::SetGPUMarkersAsConsumed()`（H02b:931–934）。只置 `GPUMARKER_FLAGS_MARKER_CONSUMED` 位，不移动对象或更新 ID。
- [x] H02-B32/M007 `bool CD3DDeviceLevel1::HaveGPUMarkersBeenConsumed() const`（H02b:936–939）。只读历史 consumed 位，不查询 GPU，不表示当前整列完成。

**直接边与候选（仅静态）。** H22 `gpumarker.cpp:114–141` 仅作边证：已提交且未缓存完成时以 `GetData(NULL, 0, flags)` 查询，flush 控制 `D3DGETDATA_FLUSH`；`S_OK` 记完成，`S_FALSE` 转 `S_OK` 但出参为假；已缓存完成或未发出时不调 GetData。托管 `Core/Direct3D9Device.cs:1653–1680,1788–1845` 有同形的计数门与逆序消费；注入计数委托可绕过本地规则，禁用后消费循环显式返回，正常回收先添加前缀再整体 `RemoveRange`，不是原生逐槽置空及 IFC 失败合同，不判等价。

**普通图形验收与待证（未运行）。** E1 留生产计数路由；按未探测／未启用／LDDM、历史位未置与已置、成功呈现数低于／达到 3、首轮后 active 等于／大于 2、首查完成／未完成记录最终 HRESULT、计数出参、查询顺序、实际 flush 与两表归属；正常完成核前缀顺序、后缀保留和最后消费 ID，单列未完成、状态归一与回收返回，不将它们当作 GPU 完成证据。E2 留各生产配置的能力分类、计数委托与 x86/x64 查询实际绑定。新增静态 Reviewed **7**（H02a 4、H02b 3）；B31、配对声明、阈值常量、H22／能力外组边与托管候选不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b33"></a>
## H02 / B33：普通帧推进与同次资源生命周期

[组任务](#L13) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核显示目标直达设备后的帧号提交与三步资源处理；[B31](#h02-b31)／[B32](#h02-b32) 仅回链，`AdvanceFrame` 不插入或消费 marker，不查询排队、等待 GPU 或更新呈现计数。本包不展开通用清理、设备失效调用方或外组本体。

- [x] H02-B33/M001 `void CD3DDeviceLevel1::AdvanceFrame(UINT uFrameNumber)`（H02a:6226–6237；H02b:733–736 仅配对声明与调用约定）。构造初值为 0（H02a:239，B01 已计），字段见 H02b:1053–1055。相等即不写、不调用资源管理器（含初次传 0）；不同则先写帧号，再依次 `EndFrame()` → `DestroyReleasedResourcesFromLastFrame()` → `DestroyResources(WithDelay)`，各一次。实现只比较相等，不验证递增、不补跑跳过的帧，无本地 HRESULT、析构数量汇总或回滚；头文件要求调用方递增，不等于拒绝回绕或倒退的不同值。

| 同次直接边（不重计） | 所见静态合同 |
|---|---|
| `hwdisplayrt.cpp:1313–1324` · 显示目标转发 | 显示未判无效且设备非空时才在设备作用域传原帧号；不以渲染启用为条件。不展开入口保护或上游目标调度。 |
| `d3dresource.cpp:865–923` · `EndFrame` | 普通路径断言 use context 深度为 0，将当前帧未在用的可驱逐项接到前帧列表尾并清空当前链表头，断言当前在用列表为空；此步不是销毁。`DBG_ANALYSIS` 才做调试排序核查和计数。`DBG_STEP_RENDERING` 且正在步进呈现时只提前退出此步，不撤销设备帧号，也不跳过随后两步；仅记录此边界。 |
| `d3dresource.cpp:937–943,743–779` · 上次延迟批 | 先摘出 `m_psleDelayReleased` 并清空成员，再销毁摘出的批；计数不返回给调用方。这里的延迟链与上一步的可驱逐链不是同一链。 |
| `d3dresource.cpp:961–1000` · 本次释放批 | 在线程保护断言下原子摘取已释放链；`WithDelay` 下需延迟的项移入延迟链，其余当次销毁并删除。因先处理旧延迟批，新延迟项不被本次的旧批销毁步骤消费；重复帧号也不触发这三步。此边不承诺独立清理入口不会另行处理。 |

**托管候选（不判等价）。** `Core/Direct3D9SurfaceRenderTarget.cs:820–828` 先查已处置，再以有关联显示且无显示失败为门，在设备作用域转发。`Core/Direct3D9Device.cs:401,1573–1585` 同为零初值、相等短路、先提交帧号再调用三步。`Core/Direct3D9ResourceManager.cs:280–290,395–484` 以显式异常拒绝在用状态，使用列表快照并在销毁异常时回填仍受管理、未排定销毁、未在补回列表的未处理项；异常会中断本次后续步骤，已提交帧号不回滚，重复同号不会重试。不能把托管异常和回填当成原生断言或原生释放链行为。

**可观察判据与待证（未运行）。** E1：待核生产显示转发与共享设备身份；分别记录初始 0、重复号、不同号（含回绕）及不转发路径的实际帧号、三步顺序和次数。按资源身份区分当前未在用项、旧延迟项及本次立即／延迟项，记录链归属和真正销毁时点；候选异常另记帧号与剩余队列，不据此推断原生行为或 GPU 完成。E2：待核生产显示／资源管理器实际绑定、x86/x64 路由及 `DBG_STEP_RENDERING`／`DBG_ANALYSIS` 配置。下一取证仅留上述独立路由、绑定和生命周期证据。

新增静态 Reviewed **1**（H02a 1、H02b 0）；既有构造、配对声明、字段、直接边和托管候选不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b34"></a>
## H02 / B34：设备不可用状态转换与同次资源寿命

[组任务](#L13) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核设备状态查询、记为无效、待处理到已处理的转换及同次通知和资源清理；入口保护、管理器、资源管理器只取直接边。既有帧和 marker 不重审，`ResetMarkers` 仅回链 [B31](#h02-b31)。

| 可证原定义（H02a） | 静态结果与停止点 |
|---|---|
| [x] H02-B34/M001 `void CD3DDeviceLevel1::MarkUnusable(bool fMayBeMultithreadedCall)`（a:1706–1780；b:268–270 仅声明） | 若当前 `m_hrDisplayInvalid` 为 `D3DERR_DRIVERINTERNALERROR`，先通知适配器政策助手并忽略其 HRESULT（[B06](#h02-b06) 仅回链）；随后无条件写 `WGXERR_DISPLAYSTATEINVALID`。只有尚未处理且 `IsProtected(fMayBeMultithreadedCall)` 成立才继续；`DBG_STEP_RENDERING` 下还要求不在步进呈现。否则仅留无效状态，不在此分支处理资源。通过时调用 `ResetMarkers` → 将 `m_fDeviceLostProcessed` 置真 → 通知管理器 → `DestroyAllResources()`；销毁是最后一次调用，其后不访问设备成员。已处理时不再走这条通知／销毁分支。无本地返回值；不把标志置真当成资源已全部销毁。 |
| [x] H02-B34/M002 `HRESULT CD3DDeviceLevel1::CheckDeviceState(__in_opt HWND hwnd)`（a:6015–6063；b:710–712 仅声明） | 无 Ex 返回 `E_NOTIMPL`，不调用原生查询；有 Ex 则传入原 HWND。`S_PRESENT_MODE_CHANGED` 返回 `WGXERR_DISPLAYSTATEINVALID`，但不标记；`S_PRESENT_OCCLUDED` 归一 `S_OK`；`D3DERR_DEVICELOST/HUNG/REMOVED` 均映射 `WGXERR_DISPLAYSTATEINVALID` 并调 `MarkUnusable(false)`；其余结果（含 `D3DERR_DRIVERINTERNALERROR`）不由本函数重映射或标记。所有分支汇入 `Cleanup`，记录 HWND 与处理后的 HRESULT，再经 `RRETURN1(hr, S_PRESENT_OCCLUDED)` 返回。 |

| 原入口／直接边（不重计） | 可证状态、错误结果或寿命职责 |
|---|---|
| 初值与驱动内部错误（a:267–268；b:865–874,987–992） | 初值分别为未处理和 `S_OK`；[B17 `HandleDIE`](#h02-b17) 仅对内部错误写原始 `D3DERR_DRIVERINTERNALERROR`、对上返回 `WGXERR_DISPLAYSTATEINVALID`，不在此处完成清理。 |
| [B27 附加交换链](#h02-b27)（a:1986–1996,2066–2078）／[B23 纹理](#h02-b23)（a:2225–2241） | 交换链先置空出参，再以无效 HRESULT 提前退出；其收尾对内部错误保留原始原因后落入 DEVICELOST 分支，后者映射显示无效并调 `MarkUnusable(false)`，随后归还局部交换链引用。纹理按**已处理标志**短路返回显示无效（此分支不写纹理出参），不是按无效 HRESULT 短路。 |
| [B29 呈现](#h02-b29)（a:3131–3141,3433–3491） | 入口遇已有失败再调 `MarkUnusable(false)`，可接续待处理的一次清理，返回更新后的失败，不提交呈现。失败分流中无效窗口优先映射 `ERROR_INVALID_WINDOW_HANDLE`；否则 `E_FAIL`／内部错误按设备丢失并走适配器政策，LDDM `E_INVALIDARG` 映射 `WGXERR_NEED_RECREATE_AND_PRESENT` 而不标记；最终 DEVICELOST/HUNG/REMOVED 才映射显示无效并调 `MarkUnusable(false)`。 |
| H03 显示变更及通知（`d3ddevicemanager.cpp:540–570,1206–1242`） | 匹配旧显示集时，硬件设备在设备作用域内传 `false`，软件设备传 `TRUE`；通知命中可用设备时发丢失通知并移出可用区，仍跟踪设备。只记直接通知职责，不展开监听者或设备重建。 |
| 资源管理器（`d3dresource.cpp:578–617,630–640`） | 线程保护断言下，有活动资源才先清旧延迟批，再处理活动资源，待预期的释放项入队后执行 `DestroyResources(WithoutDelay)`。这是设备标记后的资源清理职责，不等于 GPU 完成，也不表示设备对象必然已析构。 |

**托管候选（只记所见，不判等价）。** `Core/Direct3D9Device.cs:27–47,1379–1432,1501–1571`：Ex 通过可选委托或文本上的 Stdcall 槽 128 查询；无 Ex 为 `NotImplemented`，无设备则抛异常。分支 HRESULT 映射相似，但归一后的 `DisplayStateInvalid` 在结构体中属 `Failure`，不能直接推为 `RequiresDeviceRecreation`。候选锁内按 `_displayInvalidSubmitted` 首次记无效；默认调用不要求确认入口，只有 `mayBeMultithreadedCall` 为真才检查保护；所读体没有原生步进条件。已处理前另释放文本像素着色器并失效着色器缓存；通知是可选委托，之后调用资源管理器，不能把异常路径等同原生 HRESULT 流。`PreflightPresent` 以原因 HRESULT 为门；交换链创建按 `IsUnusable`（提交标志）拒绝，纹理按已处理拒绝并先清出参（同文件:1280,4287–4322,5204–5215）。`Core/Direct3D9DeviceManager.cs:450–457,918–938` 的显示变更两条调用均用默认参数；可用列表通知与 `Core/Direct3D9ResourceManager.cs:495–536` 的旧延迟批／活动资源／无延迟清理只作直接旁证，不映射为原生列表等待或实际释放时序。

**可观察判据与待证（未运行）。** E1 保留生产查询、呈现接续和 H03 通知路由：分别核无 Ex、模式变更、遮挡、三类设备丢失及其他错误的原始／返回结果，区分仅返回无效、已记无效但待处理、已处理三种情形，记录首次／延后／重复调用的通知和清理顺序、资源归属，以及纹理／交换链的出参。文本检索所见 `InteropDeviceBitmap.cpp:312` 调用的是另一原生设备接口，不据此证明 H02 查询可达或不可达。E2 保留实际入口保护／步进与跟踪配置、候选委托和通知绑定及 x86/x64 的原生槽绑定；四架构／实现格均 NotRun，不据本文认定运行等价。

新增静态 Reviewed **2**（H02a 2、H02b 0）；配对声明、既有定义、直接边和候选不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，Stage3=GlobalLocked。

<a id="h02-b35"></a>
## H02 / B35：普通图形入口保护、线程归属与配对退出

[组任务](#L13) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核四个登记入口及 Enter/Leave 共用的本地锁有效性助手；止于普通绘图作用域的进入、判定、所有权及退出。资源上下文、守卫、断言宏、初始化、失效和绘制本体只取直接边；不重审既有 90 项，不涉及漏洞利用。

| 可证原定义 | 静态结果与停止点 |
|---|---|
| [x] H02-B35/M001 `void CD3DDeviceLevel1::Enter()`（a:886–906；b:130 仅声明） | 先按锁有效性取得设备临界区，`DBG` 再进入诊断检查；随后递增深度并标记当前 OS 线程，断言深度为正。不返回 HRESULT；未启用本地锁时仍维护标记，调用方负责排他。 |
| [x] H02-B35/M002 `void CD3DDeviceLevel1::Leave()`（a:908–934；b:131 仅声明） | 断言深度为正且是进入线程；递减后仅在归零时清线程标记，随后退出 `DBG` 检查，最后按同一有效性条件归还临界区。配对的内层退出保留外层标记。 |
| [x] H02-B35/M003 `bool CD3DDeviceLevel1::IsProtected(bool fForceEntryConfirmation) const`（a:945–969；b:143–149 仅声明） | 非强制且无 `D3DCREATE_MULTITHREADED` 时返回真，无须入口确认；否则返回当前线程与标记是否相同。返回真时做诊断检查，强制或带多线程位时再断言正深度和线程匹配。只查询，不取锁。 |
| [x] H02-B35/M004 `bool CD3DDeviceLevel1::IsEntered() const`（a:981–1004；b:161 仅声明） | 返回值仅由深度是否大于零决定，线程匹配／零深度时标记清零由断言核对。调用方须已具排他语境；不是任意线程的所有权查询，也不取锁。 |
| [x] H02-B35/M005 `bool CD3DDeviceLevel1::IsEnsuringCorrectMultithreadedRendering() const`（b:163–164 内联定义） | 只返回临界区 `IsValid()`，不读取 `D3DCREATE_MULTITHREADED` 或进入深度；`Locks.h:114–117` 返回初始化标志。初始化中仅 SW 分支初始化该锁（a:399–407），初始深度和线程标记均为零（a:249–250）；原初始化定义不重计。 |

| 直接边／候选（不计） | 静态实证与兼容性边界 |
|---|---|
| 普通原生绘图 `hwsurfrt.cpp:1298–1326,1344–1355,1424–1432` | `DrawPathInternal` 先建 device guard、再建 use-context guard、之后判目标有效性；无效目标保留 `S_OK` 进清理，绘制失败也可经 `IFC` 到清理，最终从同作用域返回。`d3ddevice.h:178–192` 展开为两个局部守卫；`Locks.h:128–151` 同一借用对象进出，显式 `Leave` 清指针以免析构再退出。`d3dresource.cpp:1361–1377` 用原深度退出资源上下文；作用域逆序先退资源上下文再 `Leave` 设备。 |
| 查询边 `d3ddevice.h:206–208,222–224`／[B34](#h02-b34) | 两个断言宏分别取非强制保护与未进入判定，均不取得锁；B34 只回链接受保护判定的既有分流，不重审失效和释放。 |
| 托管候选 `Core/Direct3D9Device.cs:580,1291–1337,5355–5365` | SW 才有 monitor；进入后累加并标记 OS 线程，归零才清标记再退 monitor。保护返回式和深度返回式形状相同；原生的线程与深度诊断断言不能等同于候选的已释放检查、未配对退出异常或 monitor 所有权约束。 |
| 托管普通绘图候选 `Core/Direct3D9SurfaceRenderTarget.cs:2087–2141` | 参数检查和禁用绘制返回在取得 device guard 之前；guard 之后才执行带目标条件的有效性判断及绘制准备，早返经 `using` 逆序处置。`Core/Direct3D9DeviceEntryGuard.cs:7–18` 对同一设备 `Enter/Leave`，释放时先清存储的设备，不重复退出；`Core/Direct3D9UseContextGuard.cs:8–18` 退原深度。只见文本候选，不把不同前置判定或异常路径认作等价。 |

**兼容性判据与待证（未运行）。** E1 保留普通绘图的生产映射与实际观测：核无入口、单层、同线程嵌套及最终退出后的深度/线程标记；区分强制与非强制、有无多线程位以及 SW 锁有效性；核禁用／无效目标、正常和失败退出是否取得守卫、是否先退资源上下文再退同一设备。E2 保留生产设备类型与行为位来源、实际 `DBG`／断言配置、两架构的线程 ID 和锁/monitor 绑定。候选不判等价；四格 NotRun。

实证表回读后一次结转：新增静态 Reviewed **5**（H02a 4、H02b 1），声明、直接边和候选不计；累计见[权威账](index.md#h02-local)。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不动，Stage3=GlobalLocked。

<a id="h02-b36"></a>
## H02 / B36：顶点／索引缓冲创建、所有权交接与失败清理

[组任务](#L13) · [H02a/H02b 原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅审两处设备创建包装及同次所有权直接边，止于出参、重试与失败后的局部清理；不扩至锁定／填充、绑定／提交、状态块、深度缓冲或资源管理遍历。只核普通图形静态兼容性。

| 可证原定义 | 静态结果与停止点 |
|---|---|
| [x] H02-B36/M001 `HRESULT CD3DDeviceLevel1::CreateVertexBuffer(UINT Length, DWORD Usage, DWORD FVF, D3DPOOL Pool, IDirect3DVertexBuffer9 ** const ppVertexBuffer)`（a:2090–2125；b:303–309 仅声明） | 断言设备入口，设置顶点缓冲分配标签；原样传递字节长度、用途、FVF、池及调用方出参，共享句柄为 `NULL`。按下述共享边决定是否重试，循环后才记录最终 HRESULT，并经 `HandleDIE` 返回。包装不自行清空出参、不额外持有或释放引用。 |
| [x] H02-B36/M002 `HRESULT CD3DDeviceLevel1::CreateIndexBuffer(UINT Length, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, IDirect3DIndexBuffer9 ** const ppIndexBuffer)`（a:2127–2162；b:311–317 仅声明） | 同一合同，使用索引缓冲分配标签及 `Format` 而非 FVF；调用方索引缓冲出参直接交给原生调用，共享句柄为 `NULL`。同样不在包装层清空出参或释放引用，不能由包装代码推断所有原生失败均清零。 |

| 直接边／候选（不计） | 静态实证与兼容性边界 |
|---|---|
| 分配及错误边（a:110–115；`d3dresource.cpp:1260–1289`；b:863–875） | 创建至少调用一次；`FreeSomeVideoMemory` 返回真才以同一组实参再试。资源管理入口仅对显存不足或软件设备的 `E_OUTOFMEMORY` 考虑回收；不展开驱逐策略。最终 `D3DERR_DRIVERINTERNALERROR` 由 [B17](#h02-b17) 已记的 `HandleDIE` 写入失效原因并映射为 `WGXERR_DISPLAYSTATEINVALID`；入口断言回链 [B35](#h02-b35)，均不重计。 |
| 3D 包装交接（[H26a](../../inventory/m08-device/files-001.md#L43) `hw3dgeometrystreambuffer.cpp:188–251,263–285,424–485,498–520`） | 两者以容量、`WRITEONLY` 与 `DYNAMIC`（两个标志并用）及默认池调用，顶点 FVF 为 0、索引格式为 `INDEX16`。底层成员初始为空；成功创建后才登记资源。工厂持有包装引用，初始化成功才转给出参并清局部引用；失败走局部释放，析构归还成员引用。顶点工厂先清其包装出参，索引工厂无对应预清；这是 H26 工厂层差异，不外推至 H02 原生出参。 |
| H02 既有调用边（a:553–568、842、6605–6613） | [B01](#h02-b01) 初始化按索引后顶点创建到设备成员；[B14](#h02-b14) 仅在暂存顶点成员为空时创建，参数为四个顶点的字节长度、只写、顶点类型 FVF 与默认池，直接写入成员，由既有设备析构归还。只回链，不重审初始化、析构和效果管线。 |
| 托管候选（`Core/Direct3D9Device.cs:4556–4619`；`Core/Direct3D9Buffers.cs:204–234,337–367`） | 两设备候选文本直调槽 26／27，共享句柄为空；托管出参与临时原生指针先置空，失败释放临时接口并走错误处理，成功但空接口则抛异常，成功接口交给包装；这两处未见本地回收重试。外层硬件候选在其包装构造遇到 `OutOfMemoryException` 时处置已获得的缓冲再重抛；不能把此保护归给内层设备包装，也不判等价。 |

**兼容性判据与待证（未运行）。** E1 保留生产调用映射及同次观察：核普通顶点／索引参数、最终 HRESULT、成功交接、OOM 回收／重试、失败出参和引用归还，以及候选两层包装的异常合同。E2 保留诊断配置、生产委托／原生槽、参数与出参 ABI 的 x86/x64 实际绑定。候选仅作文本对照；四格 NotRun，正式门不变，Stage3=GlobalLocked。

本包实证新增静态 Reviewed **2**（H02a 2、H02b 0）；配对声明、共享助手、既有定义、外组所有权边与托管候选不计。累计见[权威账](index.md#h02-local)；H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b37"></a>
## H02 / B37：状态块创建、同次交接与资源管理器借用

[组任务](#L13) · [H02a/H02b 原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。先按既有职责余包和原定义去重：相邻缓冲、通用纹理及可锁定纹理已归 B36／B23／B22；`ComposeRects` 是提交，`Use`／`EnterUseContext`／`ExitUseContext`／`IsInAUseContext` 是使用期计量或作用域，不是创建期交接；深度缓冲另有多重采样回退及表面包装合同。仅并入同一 `m_resourceManager` 的创建期薄入口 `GetResourceManager`，不扩审调用者或管理器实现。

| 可证原定义 | 静态结果与停止点 |
|---|---|
| [x] H02-B37/M001 `HRESULT CD3DDeviceLevel1::CreateStateBlock(D3DSTATEBLOCKTYPE d3dStateBlockType, IDirect3DStateBlock9 ** const ppStateBlock)`（a:2282–2308；b:319–322 仅声明） | 断言设备入口，使用 `D3DStateBlock` 分配标签；类型与调用方出参原样交给原生 `CreateStateBlock`，回收准许时以同一实参重试。循环后 `MIL_THR` 记录最终结果，再经 `HandleDIE` 返回。成功引用由原生调用直接写给调用方；包装未先清空出参，无局部 COM 持有、`AddRef`、`Release` 或状态块登记，不由此推断原生失败出参或归还行为。止于创建返回，不展开录制、捕获、应用或绘制。 |
| [x] H02-B37/M002 `CD3DResourceManager *CD3DDeviceLevel1::GetResourceManager()`（b:488–491 为内联定义） | 返回同一设备成员 `&m_resourceManager` 的借用地址，不分配、不增加引用、不转移所有权，也不自行登记；与 M001 的回收入口共享管理器，但 M001 不调用此方法。止于借用地址和创建后登记接缝，不展开管理器生命周期或遍历。 |

| 直接边／候选（不计） | 静态实证与兼容性边界 |
|---|---|
| 分配、入口与 HRESULT（a:110–115；`d3dresource.cpp:1260–1289`；b:863–875） | 至少调用一次；仅 `FreeSomeVideoMemory` 返回真才重试；显存不足或软件设备的 `E_OUTOFMEMORY` 才进入回收分支。最终 `D3DERR_DRIVERINTERNALERROR` 记入 `m_hrDisplayInvalid` 并映射为 `WGXERR_DISPLAYSTATEINVALID`。沿用 [B36](#h02-b36) 分配判据，回链 [B17](#h02-b17) 与 [B35](#h02-b35)，不重计。 |
| 创建后登记接缝（`HwShaderEffect.cpp:60–77`、`d3dresource.cpp:74–93`） | 像素着色器对象成功创建后，外组调用者才把借用的管理器传给 `CD3DResource::Init`，由后者调用 `RegisterResource`。此边证说明取管理器与登记是两步，不表示状态块走此路由。 |
| 托管候选（`Core/Direct3D9Device.cs:4679–4701,1411–1420`；`Core/Direct3D9StateBlock.cs:11–29`） | `TryCreateStateBlock` 在设备守卫后清托管出参与临时指针，传类型直调槽 59；失败归还临时接口并经错误映射，成功空接口会抛异常，非空接口直接交给包装且不额外增持，包装 `Dispose` 归还。未见本地回收重试，也未见包装构造抛出时的本地归还。仅对照文本，不判等价；[M01 H387](../../reviews/m01-av/M01-E01-H377-H395.md#m01-f014-h387) 是另一所有者的未实现宏，不是 H02 调用边。 |

**兼容性判据与待证（未运行）。** E1 保留生产路由、状态块类型、最终 HRESULT、回收／重试、成功引用交接和失败出参／归还观察、候选异常合同，以及资源管理器借用的实际生命周期及登记路由；E2 保留诊断配置、类型与出参 ABI、生产委托／槽位及 x86/x64 实际绑定。四格 NotRun，正式门不变，Stage3=GlobalLocked。

本包新增静态 Reviewed **2**（H02a 1、H02b 1）；仅以上原定义计数，声明、回链、外组接缝与托管候选不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b38"></a>
## H02 / B38：深度缓冲创建与同次表面交接

[组任务](#L13) · [原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核正常图形兼容；止于创建结果、同次回退及引用交接。

| 可证原定义 | 静态结果与停止点 |
|---|---|
| [x] H02-B38/M001 `HRESULT CD3DDeviceLevel1::CreateDepthBuffer(UINT uWidth, UINT uHeight, D3DMULTISAMPLE_TYPE MultisampleType, CD3DSurface ** const ppSurface)`（a:4782–4835；b:432–437 仅声明） | `D3DStencilSurface` 分配标签；原样提交宽、高、采样类型，固定 D24S8（a:42）、质量 0、不丢弃、无共享句柄。常规分配循环由 `FreeSomeVideoMemory(hr)` 决定重试（a:110–115，[B36](#h02-b36)）；显存不足且采样非 NONE 时，`break` 同时跳过该轮回收判定和循环后的 `IFC(hr)`，随后仍到 `CD3DSurface::Create`，不能照注释认定此入口直接返回原显存不足码。其它分配失败经 `IFC(hr)` 进清理，未调用包装时本入口不主动写调用者出参。包装接收同一 `m_resourceManager` 与局部原生表面；统一归还局部引用并经 [B17 `HandleDIE`](#h02-b17) 返回。 |

| 直接边／候选（不计） | 静态实证与兼容性边界 |
|---|---|
| 表面交接（`d3dsurface.cpp:30–89,99–138`；`d3dresource.cpp:74–93`） | 工厂先清出参、创建包装、为包装增持一引用；包装构造对原生表面 `AddRef`，读取描述并以池和采样数估算资源量，再由基类向同一管理器登记。初始化失败归还并清空包装出参，包装析构归还其原生引用；设备入口另归还原生局部引用。该工厂文本无空原生表面的入口分流；不能由回退注释推定失败时的出参或稳定 HRESULT。 |
| 原生同次调用侧（`hwsurfrt.cpp:295–349,395–417,2990–3042`） | 深度启用才到 `EnsureDepthState`；按实际目标描述选尺寸与采样，已有表面失效、任一维不足或采样类型不符才释放，空槽才创建，失败尝试解绑并保留原 HRESULT。`Begin3DInternal` 只有收到显存不足且仍请求采样时才清除临时目标、释放多采样中间表面并用 NONE 重试设置；这是调用侧条件，不证明 M001 的特殊分支会到达这里。绑定／解绑回链 [B09](#h02-b09)，不重审绘制。 |
| 托管候选（`Core/Direct3D9Device.cs:4758–4805`；`Core/Direct3D9Surface.cs:101–107,125–167`；`Core/Direct3D9SurfaceRenderTarget.cs:4194–4217,4310–4365`） | 委托失败时处置并清空出参；原生槽 29 路径先清出参，参数形状相近，失败归还局部接口并走错误映射，成功空指针抛异常。`TryCreate` 接收已有引用（不另加引用），描述失败则归还；本入口未见分配回收循环。目标侧收到相应失败码才以 NONE 重试，不能据此判生产等价。 |
| 相邻创建去重 | `CreateRenderTarget`／`CreateRenderTargetUntracked` 复用包装接缝，已在 [B25](#h02-b25)；普通或引用用系统内存表面分支已由 [B22](#h02-b22)／[B24](#h02-b24) 覆盖，按各自池与像素寿命合同处理；状态块与管理器借用已在 [B37](#h02-b37)。未识别同合同且未计的 H02 相邻薄入口；不强合绑定、专用提交或外组工厂。 |

**兼容性判据与待证（未运行）。** E1 保留生产可达性、特殊分支实际原生出参与 HRESULT、回收／回退次序、表面登记与引用归还及候选异常合同；E2 保留格式／采样能力配置、描述与出参 ABI、生产委托／原生槽及 x86/x64 实际绑定。四格 NotRun，正式门不变，Stage3=GlobalLocked。

本包新增静态 Reviewed **1**（H02a 1、H02b 0）；声明、既有定义、跨组边与托管候选不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b39"></a>
## H02 / B39：纹理矩形与同次扇形提交

[组任务](#L13) · [原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核静态正常图形行为、状态与借用、返回和错误；止于同次 UP 提交。

| 可证原定义 | 静态结果与停止点 |
|---|---|
| [x] H02-B39/M001 `HRESULT CD3DDeviceLevel1::RenderTexture(CD3DTexture *, const MilPointAndSizeL &, TextureBlendMode)`（a:4351–4459；b:493–497 仅声明） | 设备入口、场景、目标矩形及纹理尺寸以断言核对；把纹理左上区域按 1:1 绘至当前目标，归一化右／下纹理坐标分别为目标宽／纹理宽、目标高／纹理高。按序绑定阶段 0 纹理、将漫反射和镜面材质来源设为 `COLOR1`，再传入调用方混合模式、`TBA_Diffuse`、最近邻及零遮罩。借用 DUV2 成员缓冲请求四点，按左上→左下→右下→右上写入，白色漫反射、Z 为 0.5，仅写 UV0；用同一成员缓冲结束扇形。各 `IFC` 失败跳过后续步骤，经 `HandleDIE` 返回；本体不显式增减引用、回滚状态或解绑。 |
| [x] H02-B39/M002 `HRESULT CD3DDeviceLevel1::StartPrimitive(CD3DVertexBufferDUV2 **)`（b:617–624） | 先写借用出参 `&m_vbBufferDUV2`，清顶点计数，再设 `CD3DVertexXYZDUV2::Format` 并直接返回其 HRESULT；即使 FVF 失败，出参与清计数已经发生，调用方不继续取点。 |
| [x] H02-B39/M003 `HRESULT CD3DDeviceLevel1::EndPrimitiveFan(CD3DVertexBuffer *)`（b:642–645） | 原样传入借用缓冲并返回 `FlushBufferFan` 的 HRESULT，不清空或释放缓冲。 |
| [x] H02-B39/M004 `HRESULT CD3DDeviceLevel1::FlushBufferFan(CD3DVertexBuffer *)`（a:3830–3868；b:818–820 仅声明） | 场景断言；顶点数不超过 2 则不提交，以 `S_OK` 进返回出口。其余按 `顶点数−2`、原顶点地址及步长提交 `D3DPT_TRIANGLEFAN`，本次四点为两个三角形。成功或失败均不在本体清顶点或归还引用；出口经 `HandleDIE`。 |

| 直接边／候选（不计） | 静态证据与边界 |
|---|---|
| 状态及提交 | 纹理绑定的 `Use`／原生纹理无增持借用回链 [B13](#h02-b13)。零遮罩组合状态直接边（`d3drenderstate.cpp:1450–1564`）清像素／顶点着色器，设置阶段 0 最近邻过滤、混合及纹理阶段操作，关闭纹理变换和后续阶段；不额外设置寻址。FVF 止于继承状态包装。错误映射回链 [B17](#h02-b17)，UP 入口回链 [B18](#h02-b18)；UP 不等于必走原生 UP 槽。 |
| 顶点借用与调用侧 | `d3dgeometry.h:53–58,79–89,115–121`、`d3dgeometry.cpp:72–89`：`Clear` 仅清计数，按需扩容成功后才借出顶点区并增加计数，失败不进写点或提交；`d3dvertex.h:153–161` 的点写入不赋 UV1。`d3dlockabletexture.cpp:280–317` 只证调用侧普通一次主纹理或先辅纹理向量 Alpha、再主纹理加色的两次有序调用；前一次失败则不发后一次，不把调用侧计入本包。 |
| 托管候选 | `Core/Direct3D9Device.cs:3405–3411,3441–3478,4190–4266`：同类状态顺序、DUV2 成员复用和四点的 XY／Z／颜色／UV0；按 Span 长度决定跳过或提交扇形。参数与处置异常、整顶点赋值和最终直接返回 `EndPrimitiveFan`，不能当作原生断言、逐字段写入及统一错误出口的等价证明。 |

**兼容性判据与待证（未运行）。** E1 保留生产路由、正常矩形的像素与两次混合结果、早退后状态／借用观察及错误合同；E2 保留能力／诊断配置、DUV2 布局与步长、生产委托／原生槽及 x86/x64 实际绑定。四格 NotRun，正式门不变，Stage3=GlobalLocked。

本包新增静态 Reviewed **4**（H02a 2、H02b 2）；配对声明、其它 `StartPrimitive` 重载、已审边、跨组边及托管候选不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b40"></a>
## H02 / B40：资源使用、借用与释放

[组任务](#L13) · [原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅审正常资源生命周期：使用期记账与作用域、共享资源借用、当前目标解除、释放队列交接分别取证，不将它们假定为一条调用链。

| 可证原定义（`CD3DDeviceLevel1`） | 静态结果与停止点 |
|---|---|
| [x] H02-B40/M001 `void Use(const CD3DResource &)`（b:738–741） | 原样转交成员管理器，不增减引用。管理器仅记账可逐出资源；首次变为活跃时记录当前深度并移入本帧使用中队尾，已活跃不改深度。 |
| [x] H02-B40/M002 `UINT EnterUseContext()`（b:743–746） | 返回管理器递增后的深度，供同次退出；不是设备入口锁。 |
| [x] H02-B40/M003 `void ExitUseContext(UINT)`（b:748–751） | 原样交回深度。管理器断言深度为当前非零层，把这一层的队尾资源移至本帧未使用表、清活跃深度，再减层；不等于释放引用或销毁。 |
| [x] H02-B40/M004 `bool IsInAUseContext() const`（b:753–756） | 转发管理器的深度非零判断，不进入作用域、不改变状态。 |
| [x] H02-B40/M005 `CHwD3DVertexBuffer *Get3DVertexBuffer()`（b:592–593） | 返回设备持有的硬件顶点缓冲指针，不登记、清空或增持。 |
| [x] H02-B40/M006 `CHwD3DIndexBuffer *Get3DIndexBuffer()`（b:595–596） | 同样借出设备持有的硬件索引缓冲指针，无所有权转移。 |
| [x] H02-B40/M007 `CD3DGlyphBank *GetGlyphBank()`（b:612–615） | 返回设备内嵌字形库地址；止于借用，不审字形缓存本体。 |
| [x] H02-B40/M008 `CHwTVertexBuffer<CD3DVertexXYZDUV2> *GetVB_XYZDUV2()`（b:647–650） | 返回内嵌 `m_vBufferXYZDUV2` 地址，不清顶点、不设 FVF；不是 B39 的 `m_vbBufferDUV2`。 |
| [x] H02-B40/M009 `CHwTVertexBuffer<CD3DVertexXYZDUV8> *GetVB_XYZRHWDUV8()`（b:652–655） | 同样借出内嵌 `m_vBufferXYZRHWDUV8`，不清缓冲或提交。 |
| [x] H02-B40/M010 `void ReleaseUseOfRenderTarget(const CD3DSurface *)`（a:2890–2926；b:259–261 仅声明） | 入口保护断言；包装对象身份不符不改状态。命中则先清当前目标的无引用指针，按场景标志尽力 `EndScene`，再尝试把槽 0 切至占位后缓冲，最后解除关联深度模板使用。前两步的 HRESULT 不向调用方传播，不阻断后续解绑；不重开场景、不直接归还表面的底层引用。`EndScene` 失败不保证场景标志清零，见 B07。 |
| [x] H02-B40/M011 `void CleanupFreedResources()`（a:3069–3074；b:439 仅声明） | 先交接上一帧延迟释放队列，再以 `WithoutDelay` 处理本帧已释放队列；不使用销毁计数，不推进帧，也不是清空全部存活资源。 |

| 直接边／候选（不计） | 静态证据与停止点 |
|---|---|
| 使用期与作用域 | `d3ddevice.h:191–192` 的 `ENTER_USE_CONTEXT_FOR_SCOPE` 只实例化守卫；`d3dresource.cpp:1361–1377` 借设备、保存进入返回的深度、析构传回同一深度。管理器边止于 `d3dresource.h:233–244`、`d3dresource.cpp:1010–1094,1104–1127` 的深度和列表状态；`d3dtexture.cpp:193–206` 在取得纹理表面前记账，[B13](#h02-b13) 纹理绑定同样只回链。 |
| 共享借用 | `d3ddevice.cpp:523,556–568,851–852` 定位字形库初始化、硬件缓冲创建与设备归还；`hw3dgeometrystreambuffer.cpp:1244–1256` 同次取得两种硬件缓冲，`hwvertexbuffer.cpp:421–451` 按输出格式借一个设备内嵌缓冲交构建器，`d3dglyphpainter.cpp:80–84` 用设备字形库取绘制内存。止于所借对象身份，不展开使用方的绘制；[B37 `GetResourceManager`](#h02-b37)、[B36 缓冲创建](#h02-b36)、[B14 析构](#h02-b14) 既有定义不重计。 |
| 当前目标解除 | [B08](#h02-b08) 两入口的失败回滚直接调用 M010；`d3dsurface.cpp:152–173` 按用途通知设备后才归还原生表面引用，不能把通知当成归还。[B07](#h02-b07)、[B09](#h02-b09)、[B35](#h02-b35) 仅回链；[B29](#h02-b29) 呈现失败的特例避开会结束场景的 M010。 |
| 释放队列 | `hwsw3dfallback.cpp:489–498` 先判设备存在并进入设备作用域，再调用 M011。`d3dresource.cpp:937–1000` 表明先摘下旧的延迟链，再摘取已释放队列；只有 `WithDelay` 允许把要求延迟的项留至下帧。本包止于这两次交接及顺序，不展开回收遍历、销毁回调闭包；[B33 帧推进](#h02-b33) 与 [B34 设备不可用](#h02-b34) 不重计。 |
| 托管候选 | `Core/Direct3D9Device.cs:1350–1372,1587–1592,2519–2565,3065–3075,3429–3439` 与 `Direct3D9UseContextGuard.cs:8–19` 对照转发、配对、借用和两次清理顺序。`Direct3D9ResourceManager.cs:214–278,395–416` 可见深度记账、列表迁移及队列快照；托管处置／深度校验可抛异常，硬件缓冲候选可空，目标按底层指针而非包装对象判同一，End 路径不做错误映射且占位绑定有空值判断。`Core/Direct3D9SurfaceRenderTarget.cs:3267–3282` 的 `operations.GlyphBank` 只作使用方候选，不证明与设备内嵌公共借用等同。 |

**兼容性判据与待证（未运行）。** E1：核实际调用路由，按正常嵌套顺序观察同一资源的活跃深度及借用身份；区分不匹配与匹配目标、场景／占位绑定及解绑失败后的状态；确认旧延迟项先交接和本次已释放项不新延迟，以及托管异常／回调时序差异。E2：保留实际入口保护／断言配置、目标和深度提交所用委托／原生槽及 x86/x64 绑定、托管候选的生产接线。未确认运行等价，四格 NotRun，Stage3=GlobalLocked，正式门不变。

本包新增静态 Reviewed **11**（H02a 2、H02b 9）。宏、配对声明、既有 104 项、跨组直接边与托管候选均不计；H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b41"></a>
## H02 / B41：媒体设备与帧交接

[组任务](#L13) · [原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。两条独立入口，共享媒体边界，不假定互相调用。只核正常图形交接，不展开生产、解码、消费者本体或销毁闭包。

| 可证原定义（`CD3DDeviceLevel1`） | 静态合同与停止点 |
|---|---|
| [x] H02-B41/M001 `HRESULT DrawVideoToSurface(IAVSurfaceRenderer *, IWGXBitmapSource ** const)`（a:5981–6004；b:705–708 仅声明） | `Assert(m_pD3DDevice)` 与 `AssertDeviceEntry(*this)` 不获取作用域。将当前包装器 `this` 和原样的可选输出槽传给一次 `BeginRender`，本体不初始化、补写或释放输出，不自行 `EndRender`；不把可选标注当成各实现均接受空槽的保证。`IFC` 捕获返回，成功及失败均到 `RRETURN(HandleDIE(hr))`；复用 [B17](#h02-b17)：仅 `D3DERR_DRIVERINTERNALERROR` 记入 `m_hrDisplayInvalid` 并映射为 `WGXERR_DISPLAYSTATEINVALID`，其余 HRESULT 由助手原样返回；`RRETURN` 没有额外允许的成功码，实际诊断配置留 E2。注释提及的状态保存／恢复或后备面直绘不是本体动作；`BeginRender` 后没有第二项绘制工作。 |
| [x] H02-B41/M002 `void InitializeIMediaDeviceConsumer(IMediaDeviceConsumer *)`（a:6520–6526；b:237–239 仅声明） | 同步调用一次 `SetIDirect3DDevice9(m_pD3DDevice)`，传底层 `IDirect3DDevice9*`（不是包装器、也不另取 9Ex 接口）；本体不判空、不查设备状态、不取锁、不 `AddRef`／`Release`，没有 HRESULT 或出参。交接的是借用指针，保留引用由接收方负责。 |

| 直接边／候选（不计） | 静态证据与停止点 |
|---|---|
| 帧配对与状态／资源复用 | `core/av/internal.h:46–54` 为接口声明。`core/hw/hwsurfrt.cpp:2801–2876` 的硬件调用者复用 [B35 入口保护](#h02-b35) 与 [B40 使用期作用域](#h02-b40)，先查目标有效性。只有设备包装调用成功才置配对标志；成功但位图为空时不绘制，仍 `EndRender`；有位图才禁用预过滤并绘制，即使绘制失败也走同次清理。Begin 失败不 End；直接传入位图则取局部引用，不 Begin/End。清理按顺序忽略 `EndRender` 的 HRESULT、归还局部位图引用、恢复预过滤，再退出作用域。失败输出内容不由 H02 保证；不追入 `DrawBitmap` 或帧生产。 |
| 底层接口身份与引用 | `core/av/internal.h:27–33` 仅声明 setter；复用 [M01 F11](../../reviews/m01-av/M01-F11-M008.md) 与 [R04/C07 引用补证](../../reviews/m01-av/reconciliation-r04-c07-m005-n05.md)：`core/av/util.cpp:137–179` 的栈消费者接收原指针，setter 保留一份引用，getter 写出独立引用，析构归还栈内引用。该结论只描述已定位的接收方，不推广到任意消费者，也不把接收方的引用操作记到 H02。 |
| 托管候选 | `Core/Direct3D9Device.cs:1411–1421,3511–3518` 与 `Core/Direct3D9SurfaceRenderTarget.cs:3609–3680` 支持同型出参、负 HRESULT 不配对、成功后在 `finally` 配对；候选另有参数／处置守卫，`EndRender` 若抛异常，其后的归还和预过滤恢复不保证执行。`Core/Direct3D9Device.cs:50–53,584–597` 对照同步转交底层指针，但额外判空／处置；复用 R04/C07，未证实际接收者或生产接线。 |

**待证（未运行）。** E1：核生产路由、Begin 成功有／无帧及失败输出、绘制失败下的 End／引用／预过滤顺序、驱动错误后的设备状态，以及底层设备身份、消费者保留期及托管异常差异。E2：留实际宏／诊断配置、接口调用约定与 x86/x64 原生槽／托管委托实际绑定。映射仍 NeedsEvidence，不宣称等价；正式门不变，四格 NotRun，Stage3=GlobalLocked。

本包仅新增静态 Reviewed **2**（H02a 2、H02b 0）；既有 115 项、配对声明、共享状态／资源边、跨组直接边及托管候选均不重计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b42"></a>
## H02 / B42：9Ex 字形矩形提交

[组任务](#L13) · [原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。只核正常字形矩形提交和同一 Ex 接口的能力读口；止于参数、状态／资源使用及返回，不审字形生成、描述符填充或其它 9Ex 提交。

| 可证原定义（`CD3DDeviceLevel1`） | 静态合同与停止点 |
|---|---|
| [x] H02-B42/M001 `HRESULT ComposeRects(IDirect3DSurface9 *, IDirect3DSurface9 *, IDirect3DVertexBuffer9 *, UINT, IDirect3DVertexBuffer9 *, D3DCOMPOSERECTSOP)`（a:2173–2203；b:324–331 仅声明） | `AssertDeviceEntry(*this)` 与 `Assert(m_pD3DDeviceEx)` 不是进入作用域或无 Ex 回退。对 Ex 接口提交一次，源表面、原地更新的目标表面、源描述符缓冲、矩形数、目标描述符缓冲和操作原序转交；X/Y 偏移均为零。包装不锁定或填写描述符，不绑定新绘制状态、不执行使用期记账、不增持或归还这四个实参引用，也无本地重试。`MIL_THR` 记录返回，`RRETURN(HandleDIE(hr))` 按 [B17](#h02-b17) 将 `D3DERR_DRIVERINTERNALERROR` 记作失效原因并返回 `WGXERR_DISPLAYSTATEINVALID`，其它 HRESULT 由助手原样转交。目标内容及实际设备状态副作用不从包装本体推断。 |
| [x] H02-B42/M002 `bool IsExtendedDevice() const`（b:608） | 仅比较同一 `m_pD3DDeviceEx` 是否非空，不重新查询能力、不增持、不修改状态；M001 并不调用它。a:425–430 可见既有初始化通过 `QueryInterface` 填入 Ex 接口并用此读口选池，既有析构释放接口（a:845）；只作来源和寿命边证，不重计，不假定存在字形调用方以此作预检。 |

| 直接边／候选（不计） | 静态证据与边界 |
|---|---|
| 入口与归属 | [B35](#h02-b35) 仅回链入口断言，[B40](#h02-b40) 仅回链资源使用期；本体未调用 `Use`。在原 `WpfGfx/core` 按 `ComposeRects` 查得定义、声明、外组 AV 包装及 ShaderGen 假设备所见命中，未确认实际字形生产调用；[M01 H706](../../reviews/m01-av/M01-E01-H690-H717.md#m01-f014-h706) 不是 H02 的调用或定义。 |
| 托管候选 `Core/Direct3D9Device.cs:4645–4677` | 对四个资源包装做空检查，并检查设备处置状态；无 Ex 抛 `InvalidOperationException`。以包装所给原生表面／缓冲指针、同序数量及操作和零偏移调用候选 Ex 槽 120，再转给设备错误处理。只对照文本，既不证生产绑定，也不把运行时守卫等同原断言。 |

**待证（未运行）。** E1 保留字形生产路由、描述符与表面的选取和有效使用期、目标更新／失败后状态及 HRESULT／异常兼容性；E2 保留断言／诊断配置、参数与描述符 ABI 及 x86/x64 原生槽／托管实际绑定。映射 NeedsEvidence；正式门不变，四格 NotRun，Stage3=GlobalLocked。

本包新增静态 Reviewed **2**（H02a 1、H02b 1）；配对声明、既有状态／资源签名、外组边及托管候选均不计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b43"></a>
## H02 / B43：线性调色板建立与选中

[组任务](#L13) · [原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

| 可证原定义（`CD3DDeviceLevel1`） | 静态合同与停止点 |
|---|---|
| [x] H02-B43/M001 `HRESULT SetLinearPalette()`（a:4956–4975；b:463 仅声明） | 堆分配 256 项并逐项写入线性值；分配失败走清理，不提交。先向调色板 0 写入条目，成功才选中 0；选中失败无本地回滚。清理释放非空临时缓冲，以既有 [B17 `HandleDIE`](#h02-b17) 转交返回。 |

**仅作边证，不计。** `d3drenderstate.cpp:1578–1612` 的 `InitAlphaTextures` 先选 A8、再选 L8，只有选中 P8 才调用本定义并传递失败；[B02](#h02-b02) 的格式探测与读口不重计。托管候选 `Core/Direct3D9Device.cs:1624–1651` 用栈缓冲，经所见槽 71／73 按同序提交和选中，首步失败不选中；设备守卫和缓冲分配合同不同，仅作文本对照，不证明等价或生产绑定。

**待证（未运行）。** E1 保留 P8 生产选路、分配与两步提交的失败返回／后续状态；E2 保留条目布局、参数 ABI 及 x86/x64 实际绑定。映射 NeedsEvidence；正式门不动，四格 NotRun，Stage3=GlobalLocked。

本包净增静态 Reviewed **1**（H02a 1、H02b 0）；B02、B17、配对声明、跨组调用边及托管候选均不重计。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b44"></a>
## H02 / B44：设备标识、分级与类型快照读口

[原文件键](../../inventory/m08-device/files-001.md#L16) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。以“读取已初始化设备的身份／分类快照”为共同合同，不按头文件相邻位置纳入其它能力、资源或诊断入口。

**共享证据。** [B01](#h02-b01) 的构造／初始化是数据来源，不重计：a:237 初始 Tier 为 `MIL_TIER(0,0)`；a:335–345 先从传入显示对象复制 LUID，再用 `GetDeviceCaps` 填入 `m_caps`，失败转清理；a:409–416 仅非 SW 类型从显示对象取 Tier。下列四个 `const` 定义只按值返回或分类，无原生设备重新查询、无状态写入、无引用转移、无 HRESULT；不以此承诺初始化失败后的可用性或失效后的快照时效。

| 可证原定义（`CD3DDeviceLevel1`） | 逐签名静态合同 |
|---|---|
| [x] H02-B44/M001 `LUID GetD3DAdapterLUID() const`（b:536–540，定义 540） | 按值返回缓存的 `m_luidD3DAdapter`。`hwdevicebitmapcolorsource.cpp:438–446` 以该值比较调用方传入的 LUID；头注释限定生成式 LUID 可能随显示集重建而变，不据此宣称跨显示集恒定。 |
| [x] H02-B44/M002 `TierType GetTier() const`（b:546） | 返回 `m_Tier`，不从能力位重算；SW 保留构造默认值。b:564–569 的多采样判据同时检查未失败与 Tier 至少 2.0；仅为消费边，不重计 [B03](#h02-b03)。 |
| [x] H02-B44/M003 `bool IsHALDevice() const`（b:548） | 仅当缓存的 `m_caps.DeviceType == D3DDEVTYPE_HAL` 才为真；不是“非 SW”的同义判断。 |
| [x] H02-B44/M004 `bool IsSWDevice() const`（b:549） | 将缓存 `m_caps` 交给 `HwCaps::IsSWDevice`，其判据是 `DeviceType == D3DDEVTYPE_SW`（`HwCaps.h:39–44`）；`d3dresource.cpp:1260–1270` 只在 `E_OUTOFMEMORY` 的额外分支以此判定是否尝试回收。 |

**不计。** `HwCaps` 与跨组调用只作边证；同区 `IsLDDMDevice` 已归 [B32](#h02-b32)，`IsExtendedDevice` 已归 [B42](#h02-b42)；其余能力、条件诊断与绘制不在此合同。未取托管候选证据，不作等价判断。

**待证（未运行）。** E1 留生产调用映射、显示集重建／设备失效后的值与分类消费；E2 留 LUID、Tier 和设备类型的实际 x86/x64 表示与原生／托管绑定。映射 NeedsEvidence；正式门不变，四格 NotRun，Stage3=GlobalLocked。

本包净增静态 Reviewed **4**（H02a 0、H02b 4）。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。

<a id="h02-b45"></a>
## H02 / B45：绘制计量到呈现发布

[物理盘点与七项处置](h02-remainder-inventory.md#h02-next-present-metrics-helper) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#h02-complete-remainder-next)。本包只取计量发布助手和经既审绘制入口向同一计量提供数据的 `DrawBox`；不因物理相邻并入 Shader 或条件诊断。a/b 为 `d3ddevice.cpp`/`.h`。

| 原定义（各计一次） | 静态合同 |
|---|---|
| [x] H02-B45/M001 `static void FillCurrentCumulativeMax(DWORD *, DWORD *, DWORD *, DWORD)`（a:3092–3103，文件局部自由函数） | 调用方提供三个有效的单 `DWORD` 位置。先用 `InterlockedExchange` 写本次值，再用 `InterlockedExchangeAdd` 累加（允许回绕），最后普通读取旧峰值、按 `DWORD` 比较后用 `InterlockedExchange` 写峰值。三次写入不是同一事务；峰值不是原子的比较并更新，不据此承诺并发下单调或三字段一致快照。无返回值、无独立错误分支，不保留指针或移交所有权。 |
| [x] H02-B45/M002 `HRESULT CD3DDeviceLevel1::DrawBox(const MilPointAndSize3F *, const D3DFILLMODE, const DWORD)`（a:5081–5270；b:657–661 仅声明） | 从一个调用方提供的盒体借读原点和三轴长度，构造 8 个局部顶点、36 个 16 位索引（12 个三角形），使用传入颜色、零纹理坐标。两项原状态均读到后才进入修改流程：设置指定填充模式、深度比较 `ALWAYS`、FVF 和 AlphaSolidBrush 状态，再提交到 `DrawIndexedTriangleListUP`。正常路径依次恢复填充模式和深度比较；取得两项原状态后若遇失败，清理尽力恢复这两项且不以恢复结果覆盖原 `hr`，最终交 `HandleDIE`。未见恢复 FVF 或画刷状态；不把两项恢复当作完整状态回滚。定义不在 `DBG_STEP_RENDERING` 内；文本调用边 `hwsurfrt.cpp:770–793` 是网格绘制后、标签启用且取边界成功时的线框绘制，调用者忽略返回值，不证明生产配置可达。 |

**直接消费（[B29/M001 `Present`](checklist-001.md#h02-b29)，不重计）。** a:3131–3142 的显示失效路径在计量前跳至清理。a:3171–3211 在 `g_pMediaControl` 非空时借用 `GetDataPtr()` 的数据（`control.cpp:309–313`）；以下字段为 `control.h:73–83` 的 `DWORD`，顺序均为当前／累计／最大。

| 消费点 | 值、门槛及目标 |
|---|---|
| a:3178–3187 | `m_dwMetricsTrianglesPerFrame > 0` 才以该值更新 `TrianglesPerFrame`、`TrianglesPerFrameCumulative`、`TrianglesPerFrameMax`；零值跳过，不把旧当前值写成零。 |
| a:3191–3194 | 以 `g_dwTextureUpdatesPerFrame` 更新 `TextureUpdatesPerFrame`、`TextureUpdatesPerFrameCumulative`、`TextureUpdatesPerFrameMax`；无额外正值条件。 |
| a:3198–3201 | 以 `g_lPixelsFilledPerFrame` 转入 `DWORD` 更新 `PixelsFilledPerFrame`、`PixelsFilledPerFrameCumulative`、`PixelsFilledPerFrameMax`；无额外正值条件。 |

三处消费均不在邻近 DBG 块内，先发布，再分别将两个全局计数交换清零，随后 `MtSet` 并清零本设备顶点和三角形计数；未启用 MediaControl 时这整段不执行。取值与清零分开，不是一次原子取走计数。计量在 `EndScene` 和 D3D/GDI 呈现分流前，与后续呈现成功无关。

**同合同边证，不重计。** `DrawBox` 固定提交 8 顶点／12 图元（a:5237–5243）；[B18/M001](#h02-b18) 在启用 MediaControl 时先按三角形 XY 面积向上取整累加 `g_lPixelsFilledPerFrame`（a:5311–5328），两条绘制路径都只在设备绘制调用成功后进入 [B17/M004 `UpdateMetrics`](#h02-b17)（a:5386、5444；b:1143–1151），其 MediaControl 分支更新本设备顶点和三角形计数。像素累计发生在提交之前，三角形累计在提交成功之后；二者接入同一 `Present` 发布，不把 `DrawBox` 当纹理更新来源。B17/B18/B29、状态助手、跨文件调用、配对声明、字段和三个消费点均不计新键。

**待证（未运行）。** 限定文本定位：`WpfGfxShape` 下按助手名、两组累计字段名及 `DrawBox` 查找，未定位助手同名或所查字段同名的托管实现，不判缺实现；`Core/Direct3D9Device.cs:3101–3190` 是 `DrawBox` 候选，所见固定几何、状态提交和两项恢复同向，但有 disposed 异常及硬件缓冲缺失分支，不能证明绘制计量或返回等价。E1 留实际调用启用、计量可见性、失败前后计数与状态、候选映射；E2 留有效配置、共享数据布局及 x86/x64 实际绑定。映射仍 NeedsEvidence；不审机器码、漏洞或利用。

净增静态 Reviewed **2**（H02a 2、H02b 0）；H02 仍 PendingExpansion、分母 Unknown / MethodInventoryIncomplete。正式门不变，四格 NotRun，Stage3=GlobalLocked。

<a id="h02-b46"></a>
## H02 / B46：三个条件诊断

[物理盘点](h02-remainder-inventory.md#h02a-window-4501) · [权威账](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#h02-complete-remainder-next)。仅核 a（`d3ddevice.cpp`）的三个定义；b（`d3ddevice.h`）的宏路由、配对声明和成员字段，以及跨文件调用点均为边证，不另计。

| 原定义（各计一次） | 静态合同 |
|---|---|
| [x] H02-B46/M001 `static void CD3DDeviceLevel1::DbgTraceDeviceCreationFailure(UINT, PCSTR, HRESULT)`（a:4761–4770；b:759 配对声明） | a:4760–4771 与 b:758–761 均为 `#if DBG==1`；b:54–59 的 `TRACE_DEVICECREATE_FAILURE` 仅在该条件下转发，否则为空。调用两次 `TraceTag(tagError, …)`：先记录适配器与创建设备失败，再记录适配器、借读消息及十六进制 HRESULT。无返回值，不改变调用方 HRESULT；实际日志可见性未证。 |
| [x] H02-B46/M002 `HRESULT CD3DDeviceLevel1::DbgSaveSurface(CD3DSurface *, const MilPointAndSizeL &)`（a:4979–5030；b:1085–1088 配对声明） | a:4978–5067 与 b:1071–1103 受 `#if DBG_STEP_RENDERING` 包裹。断言原点非负、尺寸为正且暂无快照；借读源表面格式，按矩形尺寸创建同格式、无多重采样的临时渲染目标并存入成员。创建成功才用 `StretchRect` 将指定区域不滤波复制到临时目标原点；创建或复制失败走 `ReleaseInterface(m_pDbgSaveSurface)`。保存在成员中的成功快照供恢复使用；结果经 `HandleDIE` 返回。 |
| [x] H02-B46/M003 `HRESULT CD3DDeviceLevel1::DbgRestoreSurface(CD3DSurface *, const MilPointAndSizeL &)`（a:5033–5066；b:1090–1093 配对声明） | 同一 `DBG_STEP_RENDERING` 条件。断言矩形约束与快照存在；从快照原点向借用的目标表面指定区域提交不滤波复制。无论 `StretchRect` 返回成功或失败，均释放并清空快照成员，再经 `HandleDIE` 返回；不保留快照供重试。 |

**直接边证（不重计）。** `hwdisplayrt.cpp:753–784,953–980` 的条件调用点只说明保存失败会撤销该次恢复标志，恢复调用失败触发诊断断言；不展开调用方或依赖实现。断言不作生产输入校验承诺。

**待证（E1/E2，未运行）。** 对 `WpfGfxShape/Code` 按三方法名作有限文本定位，无同名命中；未核候选行为链，不判等价或缺实现。E1 留诊断调用的实际可达性、日志／快照失败观察及候选映射；E2 留有效 `DBG`／`DBG_STEP_RENDERING`、跟踪及错误宏展开和 x86/x64 实际配置绑定。后续按配置与实际消费者定向取证，不把源码条件当成实际启用。`CompilePipelineVertexShader`、`CompilePipelinePixelShader` 和头文件余项不纳入本批；完整分母仍 Unknown / MethodInventoryIncomplete。
