# M07 A-build／A-pch 本地声明与支持边

[组页](checklist-001.md) · [模块汇总](index.md#a-build-pch-local) · [原队列](../../plans/m07-text/queue-001.md#L11) · [物理清册](../../inventory/m07-text/files-001.md#L20) · [唯一调度](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一串行批，先 F007，后紧邻 F012/F013。F012/F013 本体仅有包含指令，符合轻量声明支持合批条件；合批只合记证据，M07 下两个原组与 fileId 独立。未打开 A-export（F006）或本批包含边的目标头；外部工程片段仅作支持边，不纳入本批文件计数。

<a id="a-build-local"></a>

## M07-S2-A-build — F007

| 文本证据 | 声明事实与边界 |
|---|---|
| [glyph.vcxproj L1–41](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/glyph.vcxproj#L1) | `DefaultTargets=Build`，`ToolsVersion`/`VCProjectVersion` 为 `15.0`；列出 Debug/Release × Win32/x64/arm64 六个配置，声明 `StaticLibrary`、`CLRSupport=false`、`TargetName=glyph`。arm64 是项目声明，不是本轮验证范围。 |
| [glyph.vcxproj L33–35、L60](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/glyph.vcxproj#L33) | 文本顺序为 `Microsoft.Cpp.Default.props` → `$(WpfCppProps)` → `Microsoft.Cpp.props`，末尾为 `Microsoft.Cpp.targets`。`VCTargetsPath` 及导入树均未求值。 |
| [glyph.vcxproj L42–59](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/glyph.vcxproj#L42) | `ClCompile` 默认声明 `Use`/`precomp.h`，包含目录保留继承元数据并追加 `$(MsBuildThisFileDirectory)`；`precomp.cpp` 项声明覆盖为 `Create`。其他显式编译项为 `glyphruncore.cpp`、`baseglyphpainter.cpp`、`bitmapdbgio.cpp`、`perf.cpp`；仅记项目中的字面拼写和清单，不解析文件路径或证明任一项实际进入编译。 |
| [Sdk.props L55](../../../../../eng/WpfArcadeSdk/Sdk/Sdk.props#L55)、[Wpf.Cpp.props L2–25](../../../../../eng/WpfArcadeSdk/tools/Wpf.Cpp.props#L2)、[L194–215](../../../../../eng/WpfArcadeSdk/tools/Wpf.Cpp.props#L194)、[L288–308](../../../../../eng/WpfArcadeSdk/tools/Wpf.Cpp.props#L288) | 仓库 SDK 声明 `WpfCppProps` 指向工具目录中的 `Wpf.Cpp.props`；该文件声明 `v143`、Windows SDK `10.0.26100.0`、Win32→x86 条件及架构宏、静态库 `_LIB` 和 Debug/Release 宏分支。仅为属性来源/条件文本，不证明这次导入生效或最终宏值。 |
| [wpfgfx.vcxproj L127–129](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/wpfgfx.vcxproj#L127)、[WpfGfx.sln L58–59](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/WpfGfx.sln#L58) | `wpfgfx` 声明对 glyph 的 `ProjectReference`，GUID 与 F007 一致；本地解决方案另列 glyph 入口。F007 是声明性静态库生产项目，`wpfgfx` 是声明性消费者；不等于实际配置选择、链接或产物归属。 |

F007 全文 L1–61 是项目 XML；本体无 C/C++ 定义、内联定义或自定义 `Target` 体。只证本地零方法，不计入方法分母，不外推导入后的执行内容。

<a id="a-pch-local"></a>

## M07-S2-A-pch — F012/F013

- [F012 `precomp.cpp` L1–6](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/precomp.cpp#L1)：除许可证注释/空行，只有 L6 `#include <precomp.h>`。F007 文本将该翻译单元列为 `Create`；不是已证 PCH 生产结果。
- [F013 `precomp.h` L1–35](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/precomp.h#L1)：本体只有注释/空行及 L11–34 的 14 条直接 include，无本地宏定义、条件指令、方法体或可执行内联。直接边依次为 `wpfsdl.h`、`std.h`、`d2d1.h`、`strsafe.h`、`common\common.h`、`scanop\scanop.h`、`BitmapDbgIO.h`、`glyph.h`、`geometry\geometry.h`、`api\api_include.h`、`targets\targets.h`、`sw\sw.h`、`hw\hw.h`、`resources\resources.h`。仅记拼写与顺序，不解析目标、传递定义、宏或跨模块实现；`glyph.h` 的实体仍归 A-export。
- F012 是 F007 声明的 PCH 创建入口；F013 是本地同名聚合头。项目默认 `Use` 声明是消费者侧证据，未核其他翻译单元的实际使用，也未将 F012 的尖括号 include 推断为已解析到 F013。两个物理文件各有本体零方法证据，不能据此给有效 PCH 或全模块填零。

<a id="acceptance-pending"></a>

## 正式验收待证（owner：M07）

| 待证 | 影响与另派取证动作 |
|---|---|
| A-build：导入和配置/项求值、最终宏、实际项目引用与链接未证 | 不确认各配置编译集合、产物归属或 ABI。另派时核同配置的属性/项求值与引用元数据证据，再对照最终编译与链接记录。 |
| A-pch：include 搜索次序、解析目标、传递宏/条件及 PCH 创建/使用绑定未证 | 不确认共享预编译环境或类型可见性；另派时按配置核 include/PCH 元数据、解析轨迹及传递边的 owner，不重复计方法。 |
| [C0 候选合同](../../plans/m07-text/mapping.md#L10)：既有有界定位未建立 glyph 静态库/PCH/聚合对等入口 | 本轮未扩大到候选树；保留 `mapping=NeedsEvidence`，后续用配置/导入、宏/include、ABI 可见性合同作对照，不以托管默认机制或无同名命中判定等价、缺实现或已确认缺陷。 |

只交付本地支持文本，未新增 methodId 或方法 Reviewed，未改正式组/子域/模块/全局门。`finding=NoneRecorded` 不表示无缺陷；执行四格 NotRun，Stage3GlobalLocked。
