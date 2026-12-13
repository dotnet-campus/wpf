# M08 H56／H83／H84 栅格几何、分格与说明：静态整组对账

<a id="h56-h83-h84-static-closure"></a>

按 [H56a/b](../../inventory/m08-device/files-002.md#L36-L37) 与 [H83a/b、H84](../../inventory/m08-device/files-003.md#L16-L18) 分开归属，复用已审职责，不展开累积缓冲或 sink 实现。

| 原组 | 本地完整范围与处置 |
| --- | --- |
| H56 | [对到文件末的旧差集与定义证据](methods-h56-geometry-tail.md#h56-geometry-tail-review)覆盖 a16/b2 手写体。a163–189 的 DBG 块检查两边的坐标及 `ErrorDown`/`ErrorUp` 范围；a1088–1099 只在缩短梯形时保存旧纵向终点并断言非增，不增加正文。b31–32 的 dispenser 宏生成 2 个分配/4 个删除运算符形态，源级归属复用旧证，不算手写体或实际运行选择。 |
| H83 | [线段／三角形](methods-h83-waffler.md)与[线段配置](methods-h83-line-configuration.md#h83-line-configuration-review)覆盖 12 个既计键（a6/b6）。a33–119 另外三条既定位手写共享助手：`Score` 计算仿射评分；`Interpolate` 以互补权重插值 X/Y/alpha 后逐量限于两端；`SplitEdge` 以两段分值距离选较近端（相等走第二端），比例钳位再调用插值。不把倒序对称意图当浮点逐位等价；这三条本批独立核对，保留为本地共享支持。a 的 DBG 四计数、入口增量、`DBG_SEND` 按是否接下个节点增出量/扣入量，非 DBG 展开为空块；`PointXYA` 两条显式实例化不再计实现。b 纯虚 sink 声明不计正文。 |
| H84 | [212 行全文旧证](support-h84-waffling-notes.md#h84-waffling-notes-review)：分格语义、填边/纹理坐标、三角形剖分推导；只是源码注释回链，历史设想不等于生产实现，无可执行定义。 |

三组按本地合同出差。H83 共 15 个源级手写正文（12 个原计数加 3 个有据共享支持），不改普通方法分子；类型实例、有效构建、设备提交和验收不推定。正式门不动。

[H83 共享助手](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffler.cpp#L33-L119) · [H83 DBG 发送支持](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffler.cpp#L348-L362)
