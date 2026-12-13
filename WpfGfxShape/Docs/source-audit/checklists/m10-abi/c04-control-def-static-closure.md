# M10 C04 — control DLL 定义文件静态收口

[原账](checklist-002.md#c04-task) · [物理键](../../inventory/m10-abi/files-002.md#L16) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c04-closeout-next)。

单原键 `core/control/dll/milctrl.def:1–14` 核至 EOF。`:7` 的库名与 `:9–13` 的唯一导出块覆盖 Attach、CanAttach、Release、GetDataPtr；无本地方法、序号、别名、转发或配置分支。四条定义／导入逐项对照只回链 [P01](c04-p01-control-def.md)，不重计 [C02](c02-p01-control-exports.md) 方法或 [C03 原账](checklist-002.md#c03-task) 导入。该表没有 `DllMain`；它是出口清单，不是启动入口清单。

项目声明回链 [C06](c06-control-dll-project-static-closure.md)：`:22` 的 `ModuleDefinitionFile` 在 `Lib` 下；同项目 `:33` 点名 `exports.cpp`，但不能据此断定最终 `Link` 消费该 DEF、修饰名已解析或 PE 导出等同文本。

<a id="c04-disposition"></a>
静态父项可勾：1 原键、4 条既有配对、零本地方法。正式 `NeedsEvidence`：冻结 x86/x64 的实际链接输入、PE 导出名及修饰、入口绑定与封送。方法 +0／+0，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
