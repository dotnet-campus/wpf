# C08-P01 control util 公共头

Owner `M10-S2-C08` · [领取](c07-p01-control-pch.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L20) · [原账](checklist-002.md#c08-task) · [权威账](index.md#c08-local) · [动态](../../reviews/m01-av/index.md#m10-c08-p01-next)。实读 `core/control/util/common.h:1–21` 全文；仅计支持。

- :15 用 `#pragma once`，:17–18 先取消两项既有宏定义。:19 的 `IFC` 将表达式结果存入调用者 `hr`，失败跳 `Cleanup`；:20 的 `IFCW32` 在条件为假时用 `GetLastError` 转换并跳 `Cleanup`。宏依赖调用现场的状态和标签，不是独立方法；本头无显式平台／配置分支。
- 字面包含搜索限 `core/control`：`dll/precomp.hpp:16`、`util/precomp.hpp:25`。示例使用边为 `dll/exports.cpp:28–32,42–52`（`IFC` 使用点 :44、:47）及 `util/control.cpp:183–197,214–217`（`IFCW32`）。实际头解析、覆盖顺序及生效配置仍 `NeedsEvidence`。
- 物理清单仅将 `common.h` 分给 C08，`control.h` 属于 C09b；上一包提到的后续头文件窗口由 C09 承接，不跨 owner 计数。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C08 `PendingExpansion`；正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C09-P01：按[原队列](../../plans/m10-abi/queue-001.md#L43)核 `control.h:16–53` 的性能计数器声明及其 `control.cpp` 对应体，最多四个定义；共享结构与映射对象另分窗。
