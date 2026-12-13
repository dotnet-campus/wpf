# C03-P19 原文件去重与项目纳入对账

Owner `M10-S2-C03` · [领取](c03-p18-import-export-marshalling.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L15) · [队列](../../plans/m10-abi/queue-001.md#L37) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p19-next)。只计支持。

- `dll/exports.cs:1–609` 对账：P01–P02 各 5 键（含 P02 的 :596），P03–P06 各 4，P07–P11 各 3，P12 为 2，P13 为 4；合计 47 个唯一源码行键。属性外壳不另计；构造重载和 get/set 各按独立定义。:100–117 四个 extern 已在 P01/P18 记录，不重复计；:21–24 抑制属性、:30–74 结构与字段、:120 句柄字段及容器声明无额外方法体。
- 项目纳入边：仅在 `src/Microsoft.DotNet.Wpf` 搜索 `control[/\\]dll[/\\]exports.cs` 及 `Compile` 直接包含 `exports.cs` 的文本。`PresentationCore.csproj:36–37` 的显式路径指向 Common/Graphics，不是 C03；`milctrl.vcxproj:22,33` 是原生 `.def` 和 `exports.cpp`，也不是 C03。未在此范围找到 C03 的直接编译包含项；不排除通配、条件导入、生成或树外工程，不能据此定为死代码。
- 剩余取证由 C03 owner 保留：核生效编译输入与程序集以确认纳入及 checked 配置；核产物／加载证据以确认 DLL 与四项调用及封送；核生产方节名、各统计字段更新／复位和在用布局／映射借用期。P14–P18 的静态关联不关闭这些 `NeedsEvidence`。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。只对齐本文件静态键，不关闭 C03 `PendingExpansion`；正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C04-P01：按[原队列 C04](../../plans/m10-abi/queue-001.md#L38)独立核 `core/control/dll/milctrl.def` 四出口与定义／消费边，限支持；不复计 C02 和 C03 方法，也不代替 C03 待证验收。
