# A13 API 项目有限证据账

Owner `M10-S2-A13` · [队列](../../plans/m10-abi/queue-001.md#L24) · [物理键](../../inventory/m10-abi/files-001.md#L37) · [签名账](checklist-001.md#a13-task) · [权威账](index.md#a13-local)。A13=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api.vcxproj`。

<a id="p01"></a>
## P01 项目文本盘点

[领取](a12-pch.md#p03-next) · [动态](../../reviews/m01-av/index.md#m10-a13-p01-next)。实读 A13:1–70（EOF）。:3–28 穷举 Debug／Release × arm64／Win32／x64 六个 `ProjectConfiguration`，是配置项而非本文件局部 `Condition`；文件未见 `Condition`。:29–32 声明 `StaticLibrary`、`CLRSupport=false`；:36–41 为全局项，目标名 `api`。

:33–35 按序导入 `Microsoft.Cpp.Default.props`、`$(WpfCppProps)`、`Microsoft.Cpp.props`，:69 导入 `Microsoft.Cpp.targets`。:42–48 对 `ClCompile` 给出 `Use`／`precomp.hpp`，在既有 include 目录后接项目目录；:49–54 单列 `precomp.cpp` 并设 `Create`，:55–68 列余下 12 个 `ClCompile`。这是文本顺序与元数据，不证明继承、覆盖、工具链或架构求值结果；PCH 源／头维持 [A12 owner](a12-pch.md#p03)。单一 B 类物理键只作项目支持，不纳 C++ 签名。+0／+0，A13 **0／0**、M10 **289／289**。

<a id="p01-next"></a>
唯一后继 A13-P02：静态定位 `WpfCppProps` 来源及 `api.vcxproj` 项目消费者，核对单一 B 类物理键；有效配置、导入覆盖与链接产物留待证，不执行或求值。

<a id="p02"></a>
## P02 项目支持与有限双向对账

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a13-p02-next)。仓内搜索 `<WpfCppProps` 定位 `eng/WpfArcadeSdk/Sdk/Sdk.props:55`，其文本指向 `Wpf.Cpp.props`。对应 `eng/WpfArcadeSdk/tools/Wpf.Cpp.props:7–12,19–21,50–54` 分别给出工具集／SDK、空配置类型回退、Win32→x86 及空架构回退和 CLR 映射；不推定实际 SDK 路径或工具版本。

在 WpfGfx 子树按 `api.vcxproj` 查得 `core/dll/wpfgfx.vcxproj:94–96` 项目引用及 `core/dll/WpfGfx.sln:26` 解决方案入口，均与 A13:38 GUID 相同。该 GUID 在解决方案 :156–167 只见 x64 与 x86→Win32 的 Debug／Release 映射；这不否定 A13 自列 arm64，更不代表 arm64 在其他入口的取值。DLL 项目和解决方案归 D07／D06；不重计支持键。

回核队列 :24、物理清单 :37 和 P01：单一 B 类键有一条支持处置，双向差集和重复均为零；无签名及缺审查回链。+0／+0，A13 **0／0**、M10 **289／289**。

<a id="a13-ne01"></a>
**A13-NE01**：待验各入口的实际属性优先级、VC 导入／覆盖、PCH 绑定以及静态库到 DLL 的链接产物；后续按六个配置并列对照导入链及 D06／D07 消费证据。A12-NE01 仍开放。A13 `PendingExpansion`，正式分母未知、正式门未勾、四格 `NotRun`、`Stage3=GlobalLocked`。

<a id="p02-next"></a>
唯一后继 A14-P01：按[原队列](../../plans/m10-abi/queue-001.md#L25)及[物理键](../../inventory/m10-abi/files-001.md#L38)，仅盘点 `api_include.h` 直接包含、局部可见性及显式定义，不展开传递头。
