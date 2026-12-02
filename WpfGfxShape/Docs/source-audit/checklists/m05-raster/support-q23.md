# M05 Q23 · `sw.vcxproj` 的编译与配置支持

[组门](checklist-001.md#L116) · [物理清单](../../inventory/m05-raster/files-001.md) · [类进度](class-progress.md)。F043=`core/sw/swlib/sw.vcxproj`，四格 NotRun，Stage3GlobalLocked。

<a id="q23-closeout"></a>
## B01 · 源项、PCH 与架构

- F043:3–35 声明 Debug/Release × arm64/Win32/x64，产物为非 CLR 静态库；导入 C++ props 及 `WpfCppProps`，:79 导入 C++ targets。`eng/WpfArcadeSdk/Sdk/Sdk.props:55` 指向 `Wpf.Cpp.props`，后者 :212–213 按 `TargetArchitecture` 文本设 `_AMD64_`/`_X86_`；不把项目平台名直接等同最终宏集合。
- F043:42–57 普通使用 `precomp.hpp`，F039 明确 Create；保留已有额外包含目录及 4127 抑制文本，PCH 自身见 Q20。`:60–77` 的 18 个普通 `ClCompile` 项依序回连 F001/F003/F007/F009/F011/F015/F017/F019/F021/F027/F031/F033/F035/F037/F025/F023/F013/F029；加 F039 共 19 项。F017/F019 项名大小写与物理枚举不同，按本 Windows 工作区同路径对账，不推断大小写敏感平台绑定；F005 未列直接编译项，不据此断言所有配置均排除。头和包含体不新增编译单元。
- 消费者：`core/dll/wpfgfx.vcxproj:139` 引本项目，`core/dll/WpfGfx.sln:66` 登记本项目。只记项目文本，不运行构建、不检查输出。

**Q23-NE01**：实际属性继承、架构宏、F005 的有效编译归属与候选入口仍须补证；验收对照求值后的源项、PCH 生产/消费及架构选择，不从静态 Include 断言有效编译。文件只有构建项目声明，无本地方法或类型定义：**0 定义、0 类、1 支持片**。正式门不勾，不阻塞 Q24。
