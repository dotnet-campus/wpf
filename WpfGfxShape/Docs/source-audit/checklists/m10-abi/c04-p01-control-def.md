# C04-P01 control DLL 定义文件四出口

Owner `M10-S2-C04` · [领取](c03-p19-source-reconciliation.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L16) · [原账](checklist-002.md#c04-task) · [权威账](index.md#c04-local) · [动态](../../reviews/m01-av/index.md#m10-c04-p01-next)。读取 `core/control/dll/milctrl.def:1–14` 全文；以下文件均在该目录。

| `.def` 条目 | 原生定义 | 托管同名导入 |
|---|---|---|
| :10 `MediaControl_Attach` | `exports.cpp:35–53` | `exports.cs:105–108` |
| :11 `MediaControl_CanAttach` | `exports.cpp:17–33` | `exports.cs:100–103` |
| :12 `MediaControl_Release` | `exports.cpp:55–58` | `exports.cs:110–112` |
| :13 `MediaControl_GetDataPtr` | `exports.cpp:60–75` | `exports.cs:114–117` |

`:7` 库名 `milctrl`、`:9` 导出块；四条未显式指定序号、别名或转发。`milctrl.vcxproj:22` 声明该定义文件、`:33` 列入实现源；只证静态链接输入边，配置另归 C06。未验证各目标产物实际 PE 表、符号修饰、调用绑定及封送，仍 `NeedsEvidence`；C02/P18 不复计。

支持 +1、方法 +0／+0；M10 **415／415**，C03 **47／47** 不变。C04 保持 `PendingExpansion`；正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C05-P01：按[原队列 C05](../../plans/m10-abi/queue-001.md#L39)限核同目录 `milctrl.rc` 的版本头与资源编译输入、条件和消费者，只计支持。
