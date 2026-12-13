# C07-P01 control DLL 预编译头直接包含

Owner `M10-S2-C07` · [领取](c06-p01-control-project.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L19) · [原账](checklist-002.md#c07-task) · [权威账](index.md#c07-local) · [动态](../../reviews/m01-av/index.md#m10-c07-p01-next)。只计支持。

`core/control/dll/precomp.hpp:1–18` 至 EOF；:14–17 依次包含 `wpfsdl.h`、`windows.h`、`../util/common.h`、`../util/control.h`。本头无本地宏定义、条件或方法；`src/Shared/inc/WPFSDL.h` 是按名定位的候选，不能据文件名证明选中路径。相对 util 头按原文本顺序，布局由 C08 独立审查。

限定同目录搜索字面包含，`dllentry.cpp:15` 与 `exports.cpp:15` 两处是源码消费者；C06 项目本体只显式列后者。源码包含不等于启用工具链 PCH；实际 SDK／共享头解析、宏展开、PCH 选项及有效编译项仍 `NeedsEvidence`。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C07 `PendingExpansion`；正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C08-P01：按[原队列 C08](../../plans/m10-abi/queue-001.md#L42)先核 `core/control/util/common.h` 公共声明、宏及直接消费边；`control.h` 的定义另分有限窗，不复计 C03 支持或其他 owner 方法。
