# M05 Q44：scanop 项目配置及编译项

[组门](checklist-002.md#L107) · [类进度](class-progress.md)。F074=`common/scanop/scanop.vcxproj:1–74` 全读，零本地类型及函数定义。四格 NotRun，Stage3GlobalLocked。

<a id="q44-closeout"></a>
## B01 · 源项、导入及消费

- F074:3–32 声明 Debug/Release × Win32/x64/arm64 六配置、原生 StaticLibrary、CLRSupport=false；33–35,73 依次包含 C++ 默认 props、`WpfCppProps`、C++ props，末尾接 C++ targets；36–41 的项目 GUID 与 `core/dll/wpfgfx.vcxproj:133–135` 引用一致。这是文本引用边，不是链接、导出或 ABI 证明。
- F074:42–71 写 17 个 `ClCompile`：`precomp.cpp` 覆盖 Create，另 16 个均为源码条目并沿用本地 Use/`precomp.hpp`；本项目目录追加到包含目录。各项无局部配置过滤。F063 `.inc` 不独立编译，由 F062 两次包含；F072/F073 和其他头不另领编译体或定义。Q42、Q43 支持继续各归原组。
- `eng/WpfArcadeSdk/Sdk/Sdk.props:55` 文本定义 `WpfCppProps`，指向 `tools/Wpf.Cpp.props`；后者属性把 Win32 归 x86，212–215 条件追加 `_X86_`/`_AMD64_`/`_ARM64_` 等架构宏。故可把 Q32/Q33/Q36 的 `_X86_` 体回连文本配置，但不把 x64/arm64 的同名体当作运行已选路径，也不从 Debug 项名推出有效 `DBG`/`DBG_ANALYSIS` 条件。
- **Q44-NE01：** 尚未证实际导入求值、最终 PCH/宏和工具链、库产出及链接、原生/托管入口架构绑定。配置原文闭合不等于 Managed 对等，也不从缺同名项目下缺实现结论。

**局部 0 定义、0 类、1 支持片。** 仅有限文档交付，正式项不勾。
