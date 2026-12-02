# M02-S2-Q45：UCE 工程配置证据账

[支持清单](../../checklists/m02-composition/methods-q45.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q45。

<a id="q45-s01"></a>
## S01 · 架构、输出与导入

- **F082:1–41、98–99，项目文本。** 第 1 行 `<?xml version="1.0" encoding="utf-8"?>` 是 XML 版本和编码声明，归既有 S01；不是 MSBuild 属性、目标或独立支持片，不新增定义。第 2 行的 `DefaultTargets="Build"`、`ToolsVersion="15.0"` 也是项目声明；Debug/Release 各 Win32、x64、arm64（六组合）、`ConfigurationType=StaticLibrary`、`CLRSupport=false`、`TargetName=uce` 及 `Default.props` → `WpfCppProps` → `Cpp.props` → 末尾 `Cpp.targets` 只证明文本声明和导入顺序。无本地 `Target`、`UsingTask` 或命令体。`core/dll/wpfgfx.vcxproj:151–152` 引用该工程，`core/dll/WpfGfx.sln:72` 列入该工程；两处只证明静态引用。
- **仍需实际配置或产物。** 实际配置需证明目标 `Configuration|Platform` 的选择和项目引用匹配、导入解析、属性继承/覆盖及有效工具集和链接输入；对应原生静态库和最终 DLL 的产物证据才可核实库确被选入链接、产物来源及架构/ABI。六组声明不证明其中任何一组生效，不对应四格执行结果。[Q02/S01](q02-flat-api.md#q02-s01) 的 F003 编译登记（F082:56）及导出声明链也不证明实际导出或 PE 绑定。不求值，不触碰产物；仅关闭第 1 行的文档范围差项。

<a id="q45-s02"></a>
## S02 · PCH 与编译单元

F082:42–97 为 `Use/precomp.hpp` 默认值、追加当前目录及 F052 独立 `Create`；55–96 共 42 个普通编译项，加 PCH 共 43 项，无本地逐配置条件。F026/F081 等头不当作独立编译项；Q15 的生成 `.inl` 经包含消费，Q16 的 `generated_resource_factory.cpp` 直接列入，列出不证明生成器执行或新旧产物一致。候选工程与实际产物 ABI 尚待证；缺二进制不作等价或缺实现结论。待核有效编译项、产物来源、链接/PCH 配对，不执行构建。

<a id="q45-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L45) ↔ [队列](../../plans/m02-composition/queue-002.md#L29) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q45-expansion-next) ↔ [支持清单](../../checklists/m02-composition/methods-q45.md) ↔ 本账。F082 全文两支持片、零本地定义；外部 targets、编译项及生成体不回灌。本组无遗漏、重复或未分派。M02/F/Q45 保留实际配置、PCH、产物来源/ABI 与候选映射待证；四格 NotRun，父门未勾，Stage3GlobalLocked。
