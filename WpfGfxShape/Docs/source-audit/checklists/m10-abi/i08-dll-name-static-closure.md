# I08 DLL 名称：定义、生产导入与静态收口

唯一 owner `M10-S2-I08` · [物理键 I08a／I08b](../../inventory/m10-abi/files-002.md#L33) · [队列 K9/P/X](../../plans/m10-abi/queue-001.md#L53) · [原账](checklist-003.md#i08-task) · [权威账](index.md#i08-local) · [唯一动态](../../reviews/m01-av/index.md#m10-i08-next)。源路径下文相对 `src/Microsoft.DotNet.Wpf/src`，另标明者除外。

<a id="i08-definitions"></a>
## NE01：全文件定义与适用分支（静态闭合）

| 物理键／范围 | 完整定义与分支 |
|---|---|
| I08a `WpfGfx/include/wgx_core_dllname.cs:1–24` | `:12–13` 两个 using；`:15–21` 的 `Microsoft.Internal.DllImport` 仅有 `internal const string MilCore = "WpfGfx_v0400.dll"`；无 `#if`、架构或配置特化，无方法。 |
| I08b `WpfGfx/include/wgx_core_dllname.h:1–23` | `:12–21` 一层 `_MILCOREDLLNAME_` 防重入；`MILCORE_VERSION`／`L_MILCORE_VERSION` 分别为窄／宽空串，`MILCORE_DLL`／`L_MILCORE_DLL` 分别为窄／宽 `WgxCore.dll`；四个对象式宏，无函数式宏、显式方法或架构／配置特化。 |

按一个支持包、两个既有物理键结转；0 方法。两个名称文件不是等值的跨语言映射，窄／宽配对也不是两条导入。

<a id="i08-consumers"></a>
## NE02：直接消费、生产编译项与目标名（静态闭合）

- 托管生产边：`PresentationCore/PresentationCore.csproj:2–42` 禁用默认项并显式纳入 `Shared/RefAssemblyAttrs.cs` 及 `Common/Graphics/{exports,wgx_exports}.cs`，未纳入 I08a，亦未纳入 `WpfGfx/include` 同名导入声明。`Shared/RefAssemblyAttrs.cs:6–25,67–71` 在 `PRESENTATION_CORE` 分支使用 `MS.Internal.PresentationCore`，其同名常量由 `_cor3` 得 `wpfgfx_cor3.dll`。`DllImport.MilCore` 名称引用检索在生产项目内落到上面两份 Common 文件及 `PresentationCore/System/Windows` 的 `InterOp/HwndTarget.cs`、`Media/{Composition,EventProxy,MediaContextNotificationWindow,MILUtilities,SafeNativeMethodsMilCoreApi,StreamAsIStream,UnsafeNativeMethodsMilCoreApi}.cs`（项目显式项 `:680,711,731,788,795,831,836,848`）。include 中 `exports.cs`／`wgx_exports.cs` 的同名引用仅为原树声明边，分别回链 [I01](index.md#i01-local)／[I13 原队列](../../plans/m10-abi/queue-001.md#L58)，不以同名常量替代生产编译证据；逐 EntryPoint 差集仍按[ABI 基线](../../../specifications/02-abi-and-managed-callers.md)及原 owner 审核。
- 原生头与直接引用：`WpfGfx/core/{hw,uce}/precomp.hpp:23,33` 分别纳入 I08b；在源树按四个宏名检索，唯一外部语义引用是 `core/hw/hwsurfrt.h:449–461`：`DBG_STEP_RENDERING` 分支把 `TEXT(MILCORE_DLL)` 拼入 `ShowSteppedRendering` 标签，且只在有 parent 时调用；反分支宏为空。`core/common/common.h:6–19` 在未外部定义且 `DBG` 时默认置 0；`hwsurfrt.cpp` 有 10 处宏调用（Clear、End3D、Mesh、两处 FillPath、ShaderFillPath、两处 Glyphs、EndLayer、DrawVideo）。UCE 未见这四个宏的具名使用；宽名与两种版本宏未定位外部具名消费。标签不是加载调用，不作为导入表证据。
- 原生目标：`WpfGfx/core/dll/wpfgfx.vcxproj:4–40,52–63,124,151` 声明六个 Debug/Release × Win32/x64/arm64 组合，目标名统一 `wpfgfx$(WpfVersionSuffix)`；引用 HW/UCE。仓库 `eng/WpfArcadeSdk/Sdk/Sdk.props:34` 导入 `tools/VersionSuffix.props:3`（`_cor3`）。入口桩有 Debug／Release 及 x86 条件，不改变该目标名；链接列出的 `winmm.dll`、`WindowsCodecs.dll` 是外部延迟依赖。`PresentationCore.csproj:11` 列 x86/x64/arm64，`MilCore` 常量没有位宽分支。正式范围仅 x86/x64，arm64 源码组合保留而不计通过。
- 候选 `WpfGfxShape/Code/WpfGfxShape/WpfGfxShape.csproj:7–11` 声明 Native AOT Shared 与 `wpfgfx_cor3`，仅在 managed acceptance 且非 AOT 时改名 `WpfGfxShape.ManagedAcceptance`；该分支不是 DLL 替换。`Shared/MS/Win32/ExternDll.cs:49` 另有 `WpfGfx_cor3.dll` 常量，源树未定位 `ExternDll.WpfGfx` 具名导入；大小写拼写不作第四个物理模块。

<a id="i08-disposition"></a>
## NE03：差集与父项处置（静态闭合）

- 原生产托管请求 ⇄ 原原生目标 ⇄ 候选 AOT 项目名：按声明 basename 三方一致。I08a 独有历史名 `WpfGfx_v0400.dll` 不在当前编译纳入边；原树 ETW 清单另外保留同名资源路径，不是 P/Invoke。I08b 独有 `WgxCore.dll` 是条件诊断文本，`dllsources.inc:14` 的同名仅注释；未定位以两种旧名加载生产主 DLL 的静态边。未把负向检索外推为外部工程、动态装载或 PE 导入表不存在。
- [x] I08 静态父项：NE01–NE03 处置完成；已对账 I08a／I08b 全定义、配置适用边、生产消费者及差集。无签名批；不借消费 owner 重计。
- [ ] NE04（有效编译／链接，`NeedsEvidence`）：后续获授权后按正式架构及适用配置取有效编译/预处理和链接输入，核验版本属性、PCH、调试宏、产物 basename 与 PE 导入／导出表。
- [ ] NE05（真实加载，`NeedsEvidence`）：后续获授权后分别记录原／候选进程的请求名、解析路径、二进制身份与加载/入口绑定收据；不把同名或历史运行收据当本项通过。

I08 正式门、I 域、M10 和全局门不勾；四格 `NotRun`，`Stage3=GlobalLocked`。运行待证留本 owner，不占串行后继。
