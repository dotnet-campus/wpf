# M08 S01 历史着色器编译入口（静态整组）

<a id="s01-historical-shader-build-review"></a>

[原队列 Q／CA](../../plans/m08-device/queue-002.md#L11) · [唯一物理键 S01](../../inventory/m08-device/files-003.md#L19) · [脚本全文 1–15][script]。只读，未执行。全文件是批处理命令序列，无函数/子程序或 C++/HLSL 定义，静态方法键为 0。

| 行 | 源及入口／profile | 输出（均在相对 `Binary` 下） |
| --- | --- | --- |
| 4–5 | `ShaderEffectsVS.fx`，`VS`／`vs_2_0`、`vs_3_0` | `ShaderEffectVS.vsbin`、`ShaderEffectVS30.vsbin` |
| 6 | `PassThroughShaderEffectPS.fx`，`PS`／`ps_2_0` | `PassThroughShaderEffectPS.psbin` |
| 9–12 | `HorizontalBlur`、`VerticalBlur`、`HorizontalBlurMulti`、`VerticalBlurMulti` 同名 `.fx`，`PS`／`ps_2_0` | 各自同名 `.psbin` |
| 15 | `DropShadow.fx`，`PS`／`ps_2_0` | `DropShadow.psbin` |

脚本直接解析 `fxc`，从相对 `Source` 读入；未见切换目录、创建输出目录、逐步检查错误、或复制/嵌入资源。不能以最终退出状态证明前七步成功。[S02 的历史及现行说明][notes]分别指向该脚本与 H79；[H79 条目和目标][targets]逐项匹配八组源、入口、profile、输出名，但改用 SDK 内的 `fxc.exe` 与中间输出目录、声明建目录及 RC 模板复制，不调用 S01。H79/S02/S03、资源消费与着色器体不重复结转；工具解析、有效目标和真实产物仍待证。静态差集移出 S01，不勾正式门、不新增 Reviewed。

[script]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/compile.cmd#L1-L15
[notes]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/readme.txt#L1-L18
[targets]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L11-L84
