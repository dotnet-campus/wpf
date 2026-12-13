# C09-P07 共享布局与原文件对账

Owner `M10-S2-C09` · [领取](c09-p06-argb-tint.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L21) · [原账](checklist-002.md#c09-task) · [权威账](index.md#c09-local) · [动态](../../reviews/m01-av/index.md#m10-c09-p07-next)。只计支持；路径相对 `core/control/util/`。

- `control.cpp:1–484`、`control.h:1–169`：对照 P01–P06 的方法键，cpp 中 14 个有体定义、头中仅 :40 内联体；配对声明、静态成员定义、注释旧名及宏不计。P01–P06 分批数为 4、2、2、4、2、1，合计 15，无重复键。
- 头 :16 定义版本 3，:18–20 条件性前置声明 `ARGB`，不是类型布局证明。:62–105 的 payload 有 30 槽（9 `BOOL`、21 `DWORD`）；:119–123 在 payload 前置版本，并非托管视图的一部分；:163–166 的句柄和视图指针属于控制对象，不在 payload。声明级字段对照见 C03-P14，不重复计该支持。
- cpp :112–160 按包装结构大小创建、清零和写版本；:203–207、:471–474 比对版本，:310–313 返回 payload 地址。实际编译类型和偏移、版本匹配外的大小保证、字段互操作与同步、跨进程访问和释放行为仍 `NeedsEvidence`，不以源码排布替代检查。

支持 +1、方法 +0／+0；C09 **15／15**，M10 **430／430**，C03 **47／47** 不变。C09 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C10-P01：按[原队列](../../plans/m10-abi/queue-001.md#L44)核 `core/control/util/precomp.cpp`、`precomp.hpp` 的直接包含、宏条件与项目消费，只计支持。
