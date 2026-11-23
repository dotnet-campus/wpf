# M02-S2-Q06：构建与包含支持

[方法与支持账](../../checklists/m02-composition/methods-q06.md#build-include-support-next) · [组门](../../checklists/m02-composition/checklist-001.md#q06) · [权威进度](../m01-av/index.md#stage2-evidence-blocker)

**范围。** 唯一 owner：M02/A/Q06。路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。仅回读已登记包含指令和编译项；定义去重沿用现有方法账，不重审方法或扩查配置组。

| 锚点 | 静态证据 |
| --- | --- |
| `cmdbatch.cpp:24` | `#include "precomp.hpp"` |
| `precomp.hpp:87` | `#include "uce\uce.h"` |
| `uce.h:30` | `#include "cmdbatch.h"`，链末为 F011。 |
| `uce.vcxproj:61` | `<ClCompile Include="cmdbatch.cpp" />`，项目源文本列入 F010；该行不是 F011 的独立编译项。 |

**F011 去重。** 类内定义随头文件引入，但按定义归属而非包含路径或翻译单元次数记账：F011 单计 11 个（F011:41 的 6 个类内宏实例运算符和 5 个类内定义）；共享宏模板按原归属，不按包含者重计。对应 F010 定义的 F011 声明只回连，F010 仍为 5 个。无新增定义、方法 Reviewed、Confirmed 或 NotImplemented。

**实际配置待证。** 指令与项目文本不是实际构建证据。仍缺目标配置和架构下求值后的 `ClCompile` 纳入／排除状态、编译输入的包含路径及预编译头设置、实际预处理结果与宏值，以及实际布局证据。未核计量与堆、未核布局，不绑定二进制或候选。正式支持处置保持 NeedsEvidence。

**状态。** Q06 保持 16/16 Reviewed、0 未审；M02 完整方法分母 Unknown / MethodInventoryIncomplete。Q06、A、M02 及全局正式门均未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。
