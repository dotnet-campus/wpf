# M10 D04 — DLL 预编译头静态收口

[原账](checklist-002.md#d04-task) · [权威账](index.md#d04-local) · [动态](../../reviews/m01-av/index.md#m10-d04-closeout-next) · [既有 P01](d04-p01-dll-pch.md)。

`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/precomp.cpp:1–6` 与 `precomp.hpp:1–21` 均实读至 EOF，分别为 D04a/D04b；[物理清单 :44–45](../../inventory/m10-abi/files-001.md#L44-L45)与[原队列 :31](../../plans/m10-abi/queue-001.md#L31)双向无差集。源 :6 使用尖括号包含；头 :7–20 是 12 条直接 include，geometry 在 :14、:17 重复，去重后 11 个文本目标；不推断预处理次数。两文件均无本地定义、宏或条件块，传递定义不计 D04。

`wpfgfx.vcxproj:42–46` 声明默认 `Use`、`precomp.hpp`、本目录及 tracing 资源搜索路径；`:65–70` 对 `precomp.cpp` 单独设置 `Create`，列 `dllentry.cpp` 为另一编译项，后者 :15 以引号直接引用该头。因此静态生产者及显式消费闭合；`ResourceCompile` 和链接入口参数不作为 PCH 条件，项目及实际求值保留 D07，入口方法保留 D01。候选 SDK 项目及 `WpfGfxShape/Code` 的 PCH 引用搜索边界见 [A12](a12-pch-static-closure.md#a12-disposition)：无直接配对的 C++ PCH 文本边，不由此判缺实现或 DLL 等价。

<a id="d04-disposition"></a>
静态父项可勾：两原键、零本地方法及生产／消费边已处置，P01 不重复计算。正式继续 `NeedsEvidence`：冻结 x86/x64 生效项目、预处理宏集与头搜索路径，确认尖括号和引号实际解析、相同 PCH 创建／消费设置、传递声明及产物绑定。本轮不执行。方法 +0／+0，M10 **562／562**；正式父门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
