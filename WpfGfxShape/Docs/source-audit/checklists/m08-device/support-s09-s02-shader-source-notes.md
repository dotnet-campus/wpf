# M08 S09／S02 shader 源目录与生成说明

<a id="shader-source-notes-review"></a>

[S09 任务](checklist-004.md#s09-task) · [S02 任务](checklist-004.md#s02-task) · [唯一结转账](index.md#s09-s02-shader-source-notes-local)

| 原物理键 | 全文证据 | 静态处置 |
| --- | --- | --- |
| [S09 / D](../../inventory/m08-device/files-003.md#L27) | [`ShaderAssemblies/Source/readme.txt` L1][source-note] | 说明本目录存放供预编译的 shader 源码；不把说明文件当作 `.fx`、目标输入或预编译产物。全文无定义，不建 methodId。 |
| [S02 / D](../../inventory/m08-device/files-003.md#L20) | [`ShaderAssemblies/readme.txt` L1–18][parent-note] | L1–15 保留曾存放编译结果、借助 SDK/FXC 与 `compile.cmd`、登记二进制及资源的历史做法；L18 将当前生成与 RC 模板复制归于 `ShaderAssemblies.targets`。历史流程和当前描述分记；全文无定义，不建 methodId。 |

**直接 producer 边界。** [H79 既有目标归属](checklist-004.md#h79-shader-target-support)仅回链、不另结转。其[静态声明][targets] L11–19 指定 `ShaderAssemblies\Source`、二进制中间路径及 S03 RC 模板；L29–74 的八条 `Shader` 条目仅列七个 `.fx`（同一 VS 源有两个 profile），两份说明均不在输入条目中。L76–84 声明 `GenerateShaderAssemblies` 读取 `@(Shader)` 并把编译输出指向 `$(IntermediateOutputPath)\hw\ShaderAssemblies\Binary`；`CopyResourceFile` 把 RC 模板复制到 `$(IntermediateOutputPath)\hw\ShaderAssemblies`，不等于实测生成一份 RC。S02 所称 `hw` 是资源包含路径层级；最终静态目的目录以 H79 属性为准。资源消费只回链 H79 已登记的 H24 include 边，不展开资源 ID 或运行加载。

本批仅结转两组文档支持，分别零定义。S01 历史脚本、S03 模板、S04／H80 声明、其余 shader 与工具均留原组，不另派声明尾项；未验证有效构建配置、目标调度、SDK、实际输出、运行绑定或 CA 候选映射。正式分母及验收仍待证，四格 `NotRun`。

[source-note]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/readme.txt#L1
[parent-note]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/readme.txt#L1-L18
[targets]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L11-L84
