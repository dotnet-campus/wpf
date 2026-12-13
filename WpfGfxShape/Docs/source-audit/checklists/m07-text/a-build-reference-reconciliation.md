# M07 A-build：项目选择与消费对账

<a id="a-build-reconciliation"></a>

[物理 F007](../../inventory/m07-text/files-001.md#L21) ↔ [原组](checklist-001.md#a-build-task) ↔ [已读项目 XML、导入与编译声明](support-a-build-pch.md#a-build-local)。F007 本地零方法在原证据，不重计；本批只核配置选择和消费，外部工程不改 owner。

- **选择声明。** `core/dll/WpfGfx.sln:58,284–295` 以 F007 GUID 对应 glyph 项目，Debug/Release 的 x86 解决方案项映射 Win32，x64 保持 x64，四组分别有 `ActiveCfg`、`Build.0`、`Deploy.0` 文本。该 GUID 的配置命中没有 arm64 项；不抹掉 F007 自己声明的 arm64 配置，也不把 `Deploy.0` 视为已部署。
- **消费声明。** `core/dll/wpfgfx.vcxproj:127–129` 引用 `$(WpfGraphicsPath)core\glyph\glyph.vcxproj`，GUID 与解决方案匹配；此引用体只有 `Project` 元数据，不在此处显式指定链接选项。`src/Microsoft.DotNet.Wpf` 按 `glyph\\glyph\.vcxproj|\{[0-9A-Fa-f-]+\}.*glyph\.vcxproj` 只定位该引用与解决方案登记，不排除间接构建入口或导入改写。以实际属性/项及引用求值、编译与链接记录核实际产物，不能由引用文本推断某符号已链接。
- **候选。** 候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `glyph\.vcxproj|WpfCppProps|PrecompiledHeader|LinkLibraryDependencies|11B3469F` 未命中；沿用 [C0](../../plans/m07-text/mapping.md#L10)，未建立等价项目选择或链接路径，不判缺实现。有效配置与工具链/引用证据由 A-build 留证，包含解析仍归 A-pch。

F007 声明性范围无未展开差集；无新增方法/Reviewed。实际产物与运行未证，正式门不勾。
