# M10 D03 — NativeVersion.rc 生产目标与资源消费静态补证

Owner `M10-S2-D03` · [原资源账](checklist-002.md#d03-task) · [P01 ETW 证据](d03-p01-dll-resource.md) · [D07 项目](d07-wpfgfx-project-static-closure.md) · [已有 SDK 导入证据](../../reviews/m02-composition/M02-Q05-build-include-support.md)。本页补原版资源生成责任，不重审 ETW，不把共享目标计作额外原文件。

- `eng/WpfArcadeSdk/Sdk/Sdk.targets:27` 为 `.vcxproj` 导入 `tools/Wpf.Cpp.targets`；仓库内 SDK 的文件/解析器条件见上述 M02 回链。本地 `wpfgfx.vcxproj:29–33,72–74` 声明 DynamicLibrary 与 `ResourceCompile Include="milcore.rc"`，`milcore.rc:6` 消费 `<NativeVersion.rc>`。
- `Wpf.Cpp.targets:2–6,42–44,78–90` 未预设 `NativeVersionFile` 时默认中间输出 `NativeVersion.rc`，将其目录加入 RC include；`CreateNativeVersionFile` 在文件不存在时、ResourceCompile 前调用 `GenerateNativeVersionFile`，并被列入 `BeforeClCompileTargets`。仓内这条生成调用已定位，不再把当前树找不到生成文件当成无生产边；此范围未见被调目标的本地定义，不能伪造外部 SDK 的实现、输入或求值。
- `Wpf.Cpp.targets:92–109,124–155,185–195` 另声明扩展资源：非 Redist 的动态库/应用条件下，依赖汇编版本/源码控制初始化，将基础版本输入复制为 `_version.h`，写扩展 `VERSIONINFO` 并纳入 ResourceCompile。扩展文件与 `milcore.rc` 的基础 include 不是同一个输入。ETW 独立回 P01，不用扩展版本目标替换跟踪资源。C05 的同名 include 只共享生产者线索，未替代其组级审查。

**裁决。** 关闭 D03「仓内生产调用及消费接线」静态余差。仍缺生效 SDK 中的 `GenerateNativeVersionFile` 定义/版本输入、有效 RC 宏/文件、实际生成内容，以及原/候选 DLL 的版本和 ETW 资源；另获授权后冻结配置再核这些产物，不把它们混作运行结果。加载后资源可用性另属运行。现不执行；原正式一簇保留，零新增签名/物理键，四格 `NotRun`，`Stage3=GlobalLocked`。
