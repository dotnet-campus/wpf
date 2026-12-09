# H47／D／C0：硬件启动与设备管理器创建交接

[队列](../../plans/m08-device/queue-001.md#L47) · [物理账](../../inventory/m08-device/files-002.md#L19-L20) · [签名框](checklist-002.md#h47-startup-review) · [权威账](index.md#h47-startup-local) · [动态入口](../../reviews/m01-av/index.md#m08-h47-startup-next)

**调用顺序与结果消费。** [`DllMain`][dll] 原样传递 DLL 句柄及原因，直接返回 `MILCoreDllMain` 的布尔结果。[`DLL_PROCESS_ATTACH`][attach] 先保存实例句柄、调用 `DisableThreadLibraryCalls`（不检查其返回），随后 `AvDllInitialize`，`DBG==1` 时还有默认计量作用域中的矩阵预热；再依序初始化合成锁、图形流锁、`RenderOptions`，调用 `Startup` → `SwStartup` → `HwStartup`。前序受 `IFC` 检查的任一步失败会跳过硬件启动。`HwStartup` 失败则跳过后续 ETW 配置／注册、条件 logger 创建及 DBG 状态恢复，直接由 [`Cleanup`][result] 以 `SUCCEEDED(hr)` 得出 `FALSE`，不把数值 HRESULT 返回给 DLL 调用方。成功只表示此步通过：后续启用的 `CLogger::Create` 仍可令 attach 返回 `FALSE`。attach 的 `Cleanup` 不回滚前序初始化、不调用 `HwShutdown`；单独的 detach 路径只回链[既审关停](checklist-002.md#h47-shutdown-handoff)，不推断加载失败后 OS 是否或何时触发 detach。

**唯一新增 H47a:35 `HRESULT HwStartup()`**（[定义 a:34–43][cpp]／[声明 b:22][header]）。无参数、无出参；`hr` 起始 `S_OK`，`IFC` 只调用一次 `CD3DDeviceManager::Create()` 并保留其 HRESULT；失败跳至 `Cleanup`，成功顺落同一出口，`RRETURN` 返回该值。此层无重试、回退、局部资源归还或额外回滚，不持有、移交或返回管理器引用。共享 `instrumentationapi.h:242–243,304–313,507–515,707` 表明 `IFC` 记录结果并按 `FAILED` 跳转，`RRETURN` 可执行诊断检查但返回原结果；实际诊断配置不在本批证明范围。

**H03 接收侧（只回链，不迁账）。** [`Create`][create] 在既有全局静态对象上检查锁未有效、D3D 未加载的诊断前提，并调用 [`Init`][init]；断言不是运行时拒绝。`Init` 先检查 D3D 已加载，再检查锁已有效，任一命中返回 `E_UNEXPECTED`，不触及锁初始化。其余调用 `CCriticalSection::Init`，`Locks.h:52–79,114–117` 显示锁初始无效，系统临界区初始化成功后才置有效位、返回 `S_OK`；Win32 失败经 `IFCW32` 转失败 HRESULT（若最后错误映射非失败则用 `WGXERR_WIN32ERROR`；`instrumentationapi.h:597–612,737–742`），不会把无效锁标为有效。失败沿 `Init` → `Create` → `HwStartup` 保留 HRESULT，直到 attach 转成布尔值。成功只建立管理锁，不分配管理器、不加载 D3D、不创建设备、不取得显示集或 D3D 引用；也不把后续租期或关停当本次启动回滚。H03 已审 [Create／Init／构析](checklist-001.md#h03-manager-initialization)及 [Delete](checklist-001.md#h03-shutdown-handoff)均净增 0。

**轻量尾对账。** H47a 全文至 61，只有两处普通显式定义 `{35,55}`（旧关停证据按完整定义起点记 54，54／55 是同一 `HwShutdown`）；H47b 全文至 27，仅两条配对声明，普通显式定义为 `∅`。扣除既审关停及本次启动后差集为空，不另拆。无独立原 methodId 可回连，不新造。包含、声明、宏、项目项和调用边均不计方法；`hw.vcxproj:98` 的编译项、`core/common/precomp.hpp:22` 与 `core/hw/hw.h:99` 的包含只作静态接线证据。

**计数与待证。** 本批仅 H47a:35 净增 1，H47 局部 known／原生静态 Reviewed 各 **1 → 2**（H47a 2、H47b 0）；H03、物理账、`Confirmed`、`NotImplemented` 均净增 0。E1：在 `WpfGfxShape/Code` 限定搜索 `HwStartup`／`CD3DDeviceManager`／`MILCoreDllMain` 无同名命中，不据此判缺实现；仍需沿候选生产入口验证顺序、锁状态、失败消费与清理责任。E2：有效 `DBG`／`MIL_LOGGER`／仪器宏配置、x86/x64 原生／托管绑定待证。组仍 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组及三个子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwinit.cpp#L34-L43
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwinit.h#L22
[dll]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/dllentry.cpp#L17-L30
[attach]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/milcoredllentry.cpp#L60-L112
[result]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/milcoredllentry.cpp#L113-L134
[create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevicemanager.cpp#L37-L64
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevicemanager.cpp#L219-L241
