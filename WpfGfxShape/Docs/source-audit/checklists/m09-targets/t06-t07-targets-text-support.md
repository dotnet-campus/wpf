# M09／A／T06–T07 聚合头与项目文本支持

[原队列](../../plans/m09-targets/queue-001.md#L17-L18) · [组页](checklist-001.md#t06-t07-text-support) · [权威账](index.md#t06-t07-local)

同一串行有限支持包，先核 T07 再核 T06；两个既有物理键各留原组。范围限项目本体、聚合头、直接文本边和既有 T03 PCH 接缝，不递归展开、不重审目标定义。

<a id="t07-project-evidence"></a>
## T07：项目本体

| [targets.vcxproj][project] 行 | 实际声明 |
|---|---|
| 2–28 | `DefaultTargets=Build`、`ToolsVersion=15.0`；Debug／Release 各列 `arm64`、`Win32`、`x64`，仅配置枚举。 |
| 29–41、59 | 声明 `StaticLibrary`、`CLRSupport=false`、`OutputName=targets`；导入依次为 `$(VCTargetsPath)\Microsoft.Cpp.Default.props`、`$(WpfCppProps)`、`$(VCTargetsPath)\Microsoft.Cpp.props`，末尾导入 `Microsoft.Cpp.targets`。 |
| 42–58 | `ClCompile` 默认 `Use` → `precomp.hpp`，包含目录字段保留继承项并追加原文 `$(MsBuildThisFileDirectory)`；`precomp.cpp` 覆盖为 `Create`，其余显式编译项为 `basert.cpp`、`basesurfrt.cpp`、`shapeclipperforfeb.cpp`。`Targets.h` 非显式编译项。 |

本项目正文无 `Condition`、显式 `PreprocessorDefinitions` 或 `ProjectReference`；不从导入名推断有效宏、平台差异或求值结果。外侧文本接缝：[wpfgfx.vcxproj:145–147][dllproj] 直接 `ProjectReference`，[WpfGfx.sln:68][sln] 列项目；两处 GUID 与 T07:38 相同（大小写不计）。引用和 `OutputName` 不是实际链接或产物证据。

<a id="t06-aggregation-evidence"></a>
## T06：聚合头及直接消费者

[Targets.h:22–33][header] 为 `#pragma once` 和六条字面包含，无本地显式方法定义、无条件包含：24–25 `resources\brushcontext.h`、`resources\BrushRealizer.h`；29–33 `BaseRT.h`、`RTLayer.h`、`BaseSurfRT.h`、`ShapeClipperForFEB.h`。31 行明确注明 `BaseSurfRT.h` 需要前两头，保留顺序；被包含头仍各归原 owner。项目的 PCH 默认接到 [T03 的 targets/precomp.hpp:35][pch]，该行直接包含 T06；既有 [T03 文本记录](t03-pch-text-support.md#t03-pch-support)只回链。

WpfGfx 树内按大小写不敏感的直接 `#include` 字面匹配（含带路径和不带路径）命中 10 处：`core/targets/precomp.hpp:35` 用 `targets.h`；`core/meta/precomp.hpp:42` 用 `..\targets\targets.h`；其余八处用 `targets\targets.h`，分别是 `core/` 下 `api/precomp.hpp:50`、`av/precomp.hpp:37`、`dll/precomp.hpp:18`、`glyph/precomp.h:28`、`hw/precomp.hpp:51`、`resources/precomp.hpp:55`、`sw/swlib/precomp.hpp:58`、`uce/precomp.hpp:69`。这是文本可见性，不证明实际包含解析或配置覆盖；消费者不入本包物理分母。

<a id="t06-t07-ne01"></a>
## 待证与计数边界

- `T06-NE01`：有效包含路径、宏分支与各消费者实际可见性待证，归 T06；不递归领用其他头。
- `T07-NE01`：导入后有效配置／宏、编译和生产链接绑定及验收待证，归 T07；不推产物。
- 结转只计 1 个支持包／2 个既有物理键；T07 项目文本不计方法，T06 不计传递定义。已定位／有限静态 Reviewed 与 Confirmed／NotImplemented 均净增 0；21 组／33 文件不变，完整方法分母 `Unknown / MethodInventoryIncomplete`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/targets/targets.vcxproj
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/targets/Targets.h#L22-L33
[pch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/targets/precomp.hpp#L35
[dllproj]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/wpfgfx.vcxproj#L145-L147
[sln]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/WpfGfx.sln#L68
