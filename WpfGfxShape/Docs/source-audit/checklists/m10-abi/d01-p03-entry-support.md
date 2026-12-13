# D01-P03 DLL 入口支持与对账

Owner `M10-S2-D01` · [领取](d01-p02-entry-forward.md#next) · [原账](checklist-001.md#d01-task) · [权威账](index.md#d01-local) · [动态](../../reviews/m01-av/index.md#m10-d01-p03-next)。仅核 `core/dll/dllentry.cpp` 物理键和入口支持边，不复审 `D01:20` 或接管其他 owner。

原 `dllentry.cpp:1–33` 至 EOF：:15 使用 `precomp.hpp`；`precomp.hpp:7–20` 经 `common.h:70` 纳入 `milcoredllentry.h`。`wpfgfx.vcxproj:42–46,66–70` 声明 `precomp.cpp` 负责创建 PCH，`dllentry.cpp` 按默认设置消费；:59–64 声明 Debug `_DllMainStartupDebug`、Release `_DllMainStartup`，x86 条件追加 `@12`。项目链接入口声明不同于 `D01:20` 的源级 `DllMain`；该片未证明有效属性求值、入口桩绑定或二进制加载路径。

[物理 D01](../../inventory/m10-abi/files-001.md#L41) → [队列](../../plans/m10-abi/queue-001.md#L28) → 原账唯一 `D01:20` → [P01](d01-p01-entry-inventory.md)、[P02](d01-p02-entry-forward.md)：无未登记的显式本地键，PCH 和调用边不计方法；+0／+0，累计见权威账。

D01 保留原入口桩到 `DllMain` 的实际绑定、候选 NativeAOT 实际入口以及初始化、部分失败回滚和退出的职责证据；下一取证须将有效 x86/x64 链接配置与原/候选入口和生命周期链对应。PCH 与项目配置分别回归 D04、D07，只记支持边，不代其签收；不把 P02 有边界的候选未定位判为缺实现。D01 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D02-P01：依[队列](../../plans/m10-abi/queue-001.md#L29)核 `core/dll/dllsources.inc` 全文、配置和直接消费边；只交付 D02 支持片，无法定位的实际导入保持待证。
