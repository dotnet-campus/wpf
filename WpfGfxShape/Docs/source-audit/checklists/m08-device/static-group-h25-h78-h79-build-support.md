# M08 H25／H78／H79：硬件项目与本地生成合同

<a id="h25-h78-h79-static-closure"></a>

[H25 旧证](checklist-001.md#h25-shared-config)、[H78 旧证](checklist-004.md#h78-pch-support)、[H79 旧证](checklist-004.md#h79-shader-target-support)按原物理键复核。只读至下列文件末，不启动求值或执行。

| 原组 | 全文件与本地合同 |
| --- | --- |
| H25 | [`hw.vcxproj` 1–136][project]：Debug/Release × Win32/x64/arm64，静态库 `hw`，无 CLR；C++ props 和 WPF props 先于本地声明。42–59 指定 PCH Use/Create、C++ 与 RC 的共享资源包含目录，60–130 是编译项清单，无额外本地编译任务；131–136 声明 `hw.res` 输入，导入 H79 后导入 C++ targets。项目列项不继承编译项里的定义。 |
| H78 | [`precomp.cpp` 1–6][cpp] 只引 [`precomp.hpp` 1–92][header]；后者只有有序包含，由基础／公共类型到 `hw.h`、AV、资源，后段接文字 ID 与 ETW。H25 明文区分创建与消费 PCH；被包含的类型或定义不移组。 |
| H79 | [`ShaderAssemblies.targets` 1–85][targets]：声明初始目标及 BuildDependsOn；ARM64 选择 x64 工具，其他架构沿属性；八条 shader 描述项和模板/中间路径与 [S03/S04](static-group-s02-s03-s04-s09.md#effect-support-static-closure) 逐项匹配。生成目标声明工具不存在报错、建输出目录并调用 FXC；复制目标读单个模板。生成的 `AfterTargets=CopyResourceFile` 与复制的 `DependsOnTargets=GenerateShaderAssemblies` 分别按文本记录，不推断有效调度。 |

H23/H24 已闭的聚合与 RC 包含只回链。本批三个原组四文件没有本地方法或未审本地任务，分别出差；zero 不用于正式方法分母。外部导入、包含/PCH/SDK 解析、实际目标顺序、资源产物和绑定均留原组待证，不把项目声明当作运行结果。

[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj
[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/precomp.cpp
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/precomp.hpp
[targets]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets
