# I02-P04 C++ 行输出与脚本对账

Owner `M10-S2-I02` · [领取](i02-p03-generator-csharp.md#next) · [物理账](../../inventory/m10-abi/files-002.md#L27) · [队列](../../plans/m10-abi/queue-001.md#L47) · [原账](checklist-003.md#i02-task) · [权威账](index.md#i02-local) · [动态](../../reviews/m01-av/index.md#m10-i02-p04-next)。原 `WpfGfx/include/gencode.pl:360–372`。

`I02:368` `sub ProcessCPPLine($cppfile, $line)`（`@_` 解包）：只 `print` 给定流与原行，无转换、换行补充、宏解释或显式错误分支。末表达式是打印结果；P02 的公共块不检查该返回值，含头文件时也不走此 helper。不能把写几行与成功生成可编译头文件等同。

文本按行首 `sub` 复核现有六个显式定义：`:36`（P03）、`:368`（本包）、`:382,428,464,490`（P02）。入口和环境按 P01 支持处理；项目 `GraphicsInclude.nativeproj:15–29` 为相邻 I03 的边，模板实例和输出另留实体归属。未增加假想方法、无重计；此为本地可见声明的对账，不据文本搜索单独确定正式分母。有效调用路径、输入包含闭包、写出失败与发布产物等仍 `NeedsEvidence`，后续核项目、schema 和消费者。不执行工具链。

方法 +1／+1、支持净增 0；I02 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I03-P01：核 `WpfGfx/include/GraphicsInclude.nativeproj` 的 schema 项、生成目标、Copy 与消费接线；项目文件只读，不触发任何目标。I02 待证留原组。
