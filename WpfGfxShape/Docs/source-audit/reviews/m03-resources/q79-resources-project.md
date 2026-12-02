# M03/S/Q79 · Resources 工程配置

[物理 F150](../../inventory/m03-resources/files-003.md#L18) · [任务](../../checklists/m03-resources/checklist-004.md#q79-expansion)。全读 `resources.vcxproj:1–154`，0 定义、0 类、1 支持片。

S01：静态库、CLRSupport=false；声明 Debug/Release × Win32/x64/arm64，不把配置声明当执行。33–35、153 为 Cpp 默认/项目 props、WpfCppProps 和 targets，值及有效导入待证。44–51 声明普通编译项 Use `precomp.hpp`、`precomp.cpp` Create，include 追加项目目录，回连 Q70/Q78。55–151 为 ClCompile 列表，明确含 F097 `marshal_generated.cpp`（101）与 F148 `renderdata_generated.cpp`（126）。无本地执行本体或自定义 Target；被编译源码各归原组。实际 toolset、项目图、产物/link/ABI 未验证；正式门未勾，四格 NotRun，Stage3GlobalLocked。
