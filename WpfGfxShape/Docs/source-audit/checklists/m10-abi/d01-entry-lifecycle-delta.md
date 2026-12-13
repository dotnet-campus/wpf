# M10 D01 — 链接入口桩与生命周期直接静态余差

Owner `M10-S2-D01` · [原组](checklist-001.md#d01-task) · [原转发](d01-p02-entry-forward.md) · [项目](d07-wpfgfx-project-static-closure.md) · [问题账](module-issue-reconciliation-a16-d07.md#d01-d07-issues)。不重审 D01:20，不把下游函数计进本组。

- **原生产和入口接线。** `wpfgfx.vcxproj:61–63,115–117` 区分 Debug/Release 链接入口、`Architecture=x86` 追加 `@12`，并引用 DllUtil。`shared/util/DllUtil/dllmain.cxx:17–43` 按 `defined(DBG)` 选择同名 Debug 或非 Debug 桩，都交 `_DllMainStartupImpl`；不能用项目配置名替代该宏的有效值。`dllmainimpl.cxx:21–109` attach 先建进程堆，失败回 FALSE；随后走 CRT，DBG 有前后钩子。detach 对进程结束可提前跳过（受 `g_fAlwaysDetach` 和保留参数控制）；否则按已 attach 判据走 CRT 和堆销毁。项目链接桩、CRT 和源 `DllMain` 是三个责任。
- **原转发的直接终点。** `dllentry.cpp:20–30` 将句柄/原因交 `core/common/milcoredllentry.cpp:51–164`；后者 attach 初始化 Av、锁、渲染选项和软件/硬件，再注册 ETW；有 `MIL_LOGGER`、`DBG` 分支。失败从 IFC 汇到布尔结果，未在该 attach 清理段见逐步逆序回滚；不据此判外层 CRT 不补偿。detach 中注销 ETW 并释放渲染、Av 和同步/策略状态，不能等同于每次卸载必定完成。
- **候选边界。** `WpfGfxShape.csproj:1–12` 声明 NativeAOT Shared 及程序集名，另有受条件保护的托管验收名；在候选根按 `ModuleInitializer`/进程退出订阅未定位同形生命周期桥。只辨别仓内项目声明和真正生成入口，不根据该负证判 NativeAOT 缺加载/卸载路径。

**正式递延。** 冻结 x86/x64 有效配置并对照实际入口、CRT 和候选生成桩属产物核验；加载顺序、堆/CRT/渲染阶段失败、部分回滚及正常卸载／进程退出属运行观察，后续另获授权再核。D01 原簇保留；本次仅清入口和直接生命周期的仓内静态余差，物理键和方法不增，四格 `NotRun`，`Stage3=GlobalLocked`。
