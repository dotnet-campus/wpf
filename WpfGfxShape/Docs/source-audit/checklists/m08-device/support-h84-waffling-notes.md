# M08 H84 分格与打包说明

<a id="h84-waffling-notes-review"></a>

[H84 组任务](checklist-004.md#h84-task) · [物理归属](../../inventory/m08-device/files-003.md#L18) · [权威账](index.md#h84-waffling-notes-local)。

- [x] **H84：文档支持，零定义。** 实读 [`waffling-and-packing.txt` L1–212][notes] 全文：术语、示意图和算法推导均为说明，无可执行方法、声明或宏，无 methodId；仍保留原文件归属。说明的已知源码使用点是 [`waffler.cpp` L12][waffler] 和 [`hwvertexbuffer.cpp` L1197–1204][packed] 的注释回链，不是编译、生成或运行输入的证据；作者与版本未核。

| 说明范围 | 与实际合同的关系 |
| --- | --- |
| L3–57、L60–74：分格与填边 | 分格是在格界切分线段或三角形；打包是在纹理周围填入样本，供双线性钳位取样。Wrap／Mirror／Border 是说明中的示例；Border 的未实现表述只作历史语境，不登记 `NotImplemented`。 |
| L78–147：坐标与多重打包 | 先将视口坐标回绕到基 tile，再换算为带填边纹理的归一化坐标。源码注释仍引用这两步，实际命名在 `CHwTVertexBuffer<TVertex>::Builder`，不把说明中的旧限定名计作定义。多重打包及 `1/N` 缩放标为设想，不当作生产行为；不展开顶点缓冲提交。 |
| L151–209：三角形分格 | 仿射矩阵的两列给出两族格线；顶点评分的整数值是格界，按分值排序后逐格重剖分。回链 [H83 线段](methods-h83-waffler.md#h83-line-waffler-review)与[三角形](methods-h83-waffler.md#h83-triangle-waffler-package)：H84 的十种排列含两种所有顶点均在格外的情况，不能当成 H83 的八种交付配置；绕序、退化和首错由 H83 定义证据判定。 |

本包只交付术语与直接注释边；不合批 H83/H75 或 shader 支持，不判定实际纹理打包、生产绑定或候选等价。验收待证留原组，运行四格 `NotRun`。

[notes]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffling-and-packing.txt#L1-L212
[waffler]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffler.cpp#L12
[packed]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1197-L1204
