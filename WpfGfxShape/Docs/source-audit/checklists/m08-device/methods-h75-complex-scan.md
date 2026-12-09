# H75 复合扫描线生成

<a id="h75-complex-scan-review"></a>

[组任务](checklist-004.md#h75-task) · [物理键](../../inventory/m08-device/files-002.md#L74-L75) · [权威账](index.md#h75-complex-scan-local) · [串行记录](../../reviews/m01-av/index.md#m08-h75-complex-scan-next)。仅核复合扫描线及未结覆盖谓词；三条定义均属 `CHwTVertexBuffer<TVertex>::Builder`，无外层 DBG 门，未定位既有方法 ID，不另造 ID。

- [x] `HRESULT AddComplexScan(INT nPixelY, const CCoverageInterval *pIntervalSpanStart)` — H75a [1541–1613][scan-start]、[1614–1701][scan-end]。先以 `[y, y+1]`、`false` 准备非梯形层；失败不进入扫描线输出。取 `y+0.5`，选择分格链、视口顶行缓冲 sink 或直接线列表；按 `INT_MAX` 尾哨兵终止，头及后继均为同步借用，不保留。分格器在调用栈内，sink 不越过返回；本方法不提交设备、不转移引用。
- [x] `MIL_FORCEINLINE bool NeedCoverageGeometry(INT nCoverage) const` — [H75a 1523–1531][coverage]。仅做两个端值的选择：内部关闭则排除满覆盖，外部关闭则排除零覆盖；部分覆盖不受这两个开关过滤。不钳制覆盖、不写状态、不返回 HRESULT。
- [x] `MIL_FORCEINLINE bool NeedInsideGeometry() const` — [H75b 1226–1230][inside]。直接返回内部几何位；“至少启用内外之一”仅为断言。既有外框设置负责写入或恢复该位；梯形将来复用，不重计。

## 几何状态与退化

| 情形 | 静态合同 |
| --- | --- |
| 覆盖与坐标 | 无外框通常保留部分及满覆盖；外框开启、内部保留时零／部分／满覆盖均可生成；外框开启、内部省略时只跳满覆盖。每个节点覆盖到下个 X，覆盖除以 `c_nShiftSizeSquared`；两端各加半像素，终点在最后点亮像素之后，遵循源码所述 `LASTPIXEL=FALSE` 约定。 |
| 分格、顶行、普通行 | 仅实际建出分格器时保留链入口；否则 `y+0.5 < GetViewportTop()+1` 用缓冲 sink，等于阈值走直接路径。普通行先数入选段，再一次预留 `2×段数` 顶点，按链顺序写 XY 及覆盖的浮点位表示到 `Diffuse`，其余字段留给扩展。sink 路径逐段交 `PointXYA`；缓冲的既有顶行判定对分格后的片段仍适用，顶行写一像素高的六点条带，其他行写二点线列表。 |
| 无段与零宽 | 只有尾哨兵或全部被谓词过滤时，不预留或写扫描线顶点，但前置分层可能已经生成补形。开启外框时，先把左端限制在原区间内，再用更新后的左端限制右端；完全不相交的有效区间坍为同端点，计数在裁剪前完成，输出循环也不剔除零宽。保留的是提交给下游的几何记录，不推断实际栅格覆盖。 |

**失败与留存。** 分层、直接路径整批预留、逐段 sink 首个失败由 `IFC` 直返；预留失败不进入该批填充，sink 失败不处理后段，也不回滚已成功的片段或分层补形。原生前提是有效的有序覆盖链及终止哨兵；后继断言不是输入错误 HRESULT。上游 [rasterizer][native-caller] 成功后才 `Reset` 覆盖缓冲，失败跳过该处重置；不将局部出口视为整次构建清理。前置[外部补形](methods-h75-outside-scan-closeout.md#h75-outside-scan-closeout-review)、[空间预留](methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)、[缓冲线／条带写入](methods-h75-vertex-buffer-flush.md#h75-ordinary-vertex-write-review)、[分格接线](methods-h75-waffle-mapping-packing.md#h75-waffle-mapping-packing-review)、[H83 片段交付](methods-h83-waffler.md#h83-line-waffler-review)及[视口快照](index.md#h75-build-start-reset-local)只作直接支持边。

**C5 静态对照与待证。** [Owner 转发][owner] → [顶点缓冲构建器][builder] → [扫描入口][candidate-start]及[输出分支][candidate-output]已定位。[覆盖列表助手][intervals]复现覆盖谓词、半像素和裁剪次序，要求列表非空且末项为 `INT_MAX`，违反则抛参数异常；原生接受借用链且没有该参数校验。候选普通路径预留后即可逐点扩展，短预留抛 `InvalidOperationException`，扩展也可提前返回失败；原生普通路径在预留成功后只写 XY／覆盖位，随后在既有阶段扩展。候选[预留器][allocation]先登记 pending 数组再由调用方填充，失败后的待提交数据处置不能视为等价。

[候选分流][line-path]优先采用实际分格链，未分格才按顶行阈值选择；但扫描构建器给分格链的终端回调固定为 [`AddLineAsTriangleStrip`][candidate-strip]，原生终端 `m_pVB->AddLine` 仍按视口分流。因此有效分格且非顶行时，候选按六点条带写片段，原生按二点线列表写；这是静态拓扑差异，不等同于像素结果差异。对候选 `Code` 的 `AddComplexScan` 直接调用文本核查只定位到上述两个转发，未建立实际扫描生产者绑定，也不据此判缺实现。

**后续验收边界。** 获另行授权后，先核实际生产者、有效配置与候选绑定，再对照零／部分／满覆盖、空扫、外框不相交、顶行阈值两侧及分格有／无链时的拓扑、顶点顺序与覆盖；核首个失败码、已写前段与待提交数据、调用方覆盖重置。C5 生产绑定、配置、等价与验收均 `NeedsEvidence`。本次只计 H75a 两键、H75b 一键；声明、模板实例、已审支持、候选与梯形不计。四格 `NotRun`，`Stage3=GlobalLocked`，正式门不动。

[scan-start]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1541-L1613
[scan-end]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1614-L1701
[coverage]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1523-L1531
[inside]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1226-L1230
[native-caller]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L795-L811
[owner]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexPipelineOwner.cs#L122-L127
[builder]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L281-L303
[candidate-start]: ../../../Code/WpfGfxShape/Core/Direct3D9ComplexScanBuilder.cs#L83-L136
[candidate-output]: ../../../Code/WpfGfxShape/Core/Direct3D9ComplexScanBuilder.cs#L137-L172
[intervals]: ../../../Code/WpfGfxShape/Core/Direct3D9ComplexScanIntervalBuilder.cs#L29-L104
[allocation]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L562-L578
[line-path]: ../../../Code/WpfGfxShape/Core/Direct3D9ComplexScanLineBuilder.cs#L17-L55
[candidate-strip]: ../../../Code/WpfGfxShape/Core/Direct3D9ComplexScanBuilder.cs#L187-L249
