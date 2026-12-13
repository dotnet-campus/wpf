# M10 C09 — 控制对象及共享映射静态收口

[原账](checklist-002.md#c09-task) · [物理键](../../inventory/m10-abi/files-002.md#L21-L22) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c09-closeout-next)。

两原键 `control.cpp`／`control.h` 的定义、声明、条件、非方法边界及布局以 [P07 源文件对账](c09-p07-native-layout-reconciliation.md) 为证：14 个 cpp 定义、1 个头内联定义。方法按原职责回链：[计数器](c09-p01-performance-counter.md)、[初始化](c09-p02-control-init.md)、[附着／探查](c09-p03-attach-probe.md)、[工厂／生命周期及借用](c09-p04-control-lifetime.md)、[逐帧计数](c09-p05-per-frame-counters.md)、[着色](c09-p06-argb-tint.md)。托管声明级字段配对回链 [C03-P14](c03-p14-shared-layout.md)；版本字段和控制对象中的句柄／指针不能计作 payload 槽。

消费归属对账：`core/control/dll/exports.cpp:28,47,57,71` 分别连接探查、附着、销毁、借用 payload，导出体仍为 C02；`core/uce/partitionmanager.cpp:243` 连接创建侧；`core/meta/desktoprt.cpp:767` 连接逐帧更新；`core/hw/d3dresource.cpp:328,366` 及 `core/sw/swlib/swhwndrt.cpp:218,247` 为 payload 消费引用。此为生产、控制 DLL 与渲染消费的字面边，不证明这些消费者的实际链接、访问时序或卸载安全；头搜索、静态库与链接证据仍留原 owner。

<a id="c09-disposition"></a>
静态父项可勾：2 原键、15 个既有签名键及声明／消费、附着与释放边界已处置。方法 +0／+0，C09 **15／15**，M10 **562／562**。正式 `NeedsEvidence`：冻结构建的物理类型大小与偏移、映射尺寸／版本、跨进程访问与同步、借用失效／释放、实际 QPC 与 ARGB 行为及候选映射。正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
