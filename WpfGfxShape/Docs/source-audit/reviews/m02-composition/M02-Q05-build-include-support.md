# M02-S2-Q05：F008–F009 构建与 PCH 包含链静态补证

[唯一动态索引](../m01-av/index.md#q05-build-include-support-next) · [Q05 组框](../../checklists/m02-composition/checklist-001.md#q05) · [支持待证](../../checklists/m02-composition/methods-q05.md#pending-evidence) · [前次文档对账](M02-Q05-static-evidence-reconciliation.md)

**范围：** 唯一 owner M02/C/Q05。以下 `uce/`、`dll/` 均相对于 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/`；`eng/` 相对于仓库根。只核 F008 编译项、创建/使用 PCH、至 F009 的包含边，以及直接相关的配置文本。revision/hash Unknown，不绑定已发布二进制。

## 编译项与包含链

| 读取锚点 | 静态证据及边界 |
| --- | --- |
| `uce/uce.vcxproj:3–35,36–53,54–60,97–99` | `uce` 文本声明 `StaticLibrary`、`CLRSupport=false`，列出 Debug/Release 各自的 Win32、x64（另列 arm64，非本批目标）。`ClCompile` 默认 `PrecompiledHeader=Use`、`PrecompiledHeaderFile=precomp.hpp`，继承包含路径并追加项目所在目录（42–48）；`precomp.cpp` 单项覆盖为 `Create`（49–53）；F008 `clipstack.cpp`（60）所在 ItemGroup 和该编译项本身无本地 `Condition`，该项未写 PCH 覆盖或排除元数据。以上仅为项目声明，非求值后的项目项。 |
| `uce/precomp.cpp:6`；`uce/clipstack.cpp:14`；`uce/precomp.hpp:20–92`；`uce/uce.h:23–95`；`uce/clipstack.h:10–15` | 创建端写 `<precomp.hpp>`，F008 使用端写 `"precomp.hpp"`；`precomp.hpp:87` 写 `"uce\uce.h"`，`uce.h:61` 写 `"clipstack.h"` 并落到 F009。三条使用端包含指令均不在本地条件块内（`precomp.hpp:78–80` 已闭合）。这是源码文字链；不代表使用端在实际编译时重新展开该头，也不证明 PCH 命中或两端解析到同一个绝对路径。F009 不作为独立翻译单元计数。 |
| `dll/wpfgfx.vcxproj:151–154`；`uce/uce.vcxproj:38` | `wpfgfx` 引用 `$(WpfGraphicsPath)core\uce\uce.vcxproj`，GUID 与 `uce` 项目一致；只证明项目引用文本，不证明实际目标图、静态库链接、裁剪对象或符号进入交付二进制。 |

## 直接配置来源与文本分支

- `uce/uce.vcxproj:33–35,98` 的显式顺序为 `Microsoft.Cpp.Default.props` → `$(WpfCppProps)` → `Microsoft.Cpp.props`，本地编译项之后有 `Microsoft.Cpp.targets`。仓库可见 props 上溯链为 `core/Directory.Build.Props:2` → `WpfGfx/Directory.Build.Props:2–3` → `src/Microsoft.DotNet.Wpf/src/Directory.Build.Props:2` → `src/Microsoft.DotNet.Wpf/Directory.Build.Props:2` → 根 `Directory.Build.props:12–27,40–45`。根文本在指定测试 SDK 路径或仓库内 SDK 的 props/targets 都存在时走文件导入，否则走 SDK 解析器；本批不判实际选择。`eng/WpfArcadeSdk/Sdk/Sdk.props:7–12,55` 给出仓库内 `$(WpfCppProps)` 来源 `tools/Wpf.Cpp.props`。根 `Directory.Build.targets:3–8` 同样区分文件和解析器；仓库内 `eng/WpfArcadeSdk/Sdk/Sdk.targets:27` 为 `.vcxproj` 导入 `tools/Wpf.Cpp.targets`。
- `eng/WpfArcadeSdk/tools/FolderPaths.props:11–13` 提供 `WpfGraphicsPath`，`WpfGfx/Graphics.Paths.props:2–5` 派生头路径；`WpfGfx/Graphics.props:2,14–39` 把 `$(WpfGraphicsPath)core` 等并入 `GraphicsIncludePath`，再追加至 `ClCompile`，为 `uce\uce.h` 提供文本上的搜索根；Debug 文本追加 `PERFMETER=1`，并不证明实际计量绑定。`eng/WpfArcadeSdk/tools/Wpf.Cpp.props:110–113`、`Wpf.Cpp.targets:17–28` 另有可选私有工具导入（文件存在且开关为真）及附加/强制包含设置。`Wpf.Cpp.targets:271–275` 的 `NotUsing` 写在生成的程序集属性编译项上，不是 F008 的覆盖。
- `eng/WpfArcadeSdk/tools/Wpf.Cpp.props:6–21,50–53,288–309`：仓库内文本声明 `v143`、Windows SDK `10.0.26100.0`；`Platform=Win32` 时 `Architecture=x86`，`Platform=x64` 时 `Architecture=x64`。在两种平台声明下，项目本地 `Use/Create` 文本无 Debug/Release 或平台分支；共享 props 的 Debug 段添加 `_DEBUG;DEBUG`，并在 `ManagedCxx=false` 时追加 `DBG=1`；Release 段添加 `NDEBUG`，不据此断言 `DBG` 最终未定义。以上是各输入条件成立时的文本分支，不是任一架构的实际配置证据。

## 实际生效证据仍缺

| 验证格 | 状态与缺口 |
| --- | --- |
| x86 Native（项目文本平台 Win32） | **NotRun**。未绑定目标入口及 Configuration/Platform、导入及工具链实值、F008 最终是否纳入编译、创建/使用端的 PCH 文件路径与编译选项、头解析与宏展开；未证最终链接/ABI。 |
| x64 Native（项目文本平台 x64） | **NotRun**。须独立取得同类证据；不继承 Win32 的结论，也不以相同 XML 推断预处理结果相同。 |
| x86 Managed / x64 Managed | **各 NotRun**。原项目声明 `CLRSupport=false`，上述原生文本无托管候选验收效力。 |

将来另获授权后，分别取得两个原生目标的项目项/元数据、导入及编译器实参（含 `/Yc`、`/Yu`、`/Fp`）、包含或预处理来源；本批不求值、不取构建产物。否则无法确认 F008/F009 的目标构建可达性或诊断宏实际选择。

**状态：** Q05 仍为 15/15 静态 Reviewed、0 未审（F008 5/5、F009 10/10）；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。支持最终处置、候选映射、Q05 正式组门、C 子域、M02 与全局正式门未勾。Stage3GlobalLocked。未重审方法、未核下一支持项、未打开 Q25；未用终端、脚本或再委派，未改源码，未求值、构建、测试、运行或处理 artifacts。下一任务仅由[唯一动态索引](../m01-av/index.md#stage2-evidence-blocker)登记。
