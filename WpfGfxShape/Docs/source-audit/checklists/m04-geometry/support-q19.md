# M04/Q19 支持账：几何 sink 和生成器接口

[任务](checklist-001.md#L78) · [队列](../../plans/m04-geometry/queue-001.md#L29) · [清册](../../inventory/m04-geometry/files-001.md#L44)

<a id="q19-closeout"></a>

F033 `GeometrySink.h`:1–210 全文仅两接口、`CCoverageInterval`/`CHwPipelineBuilder` 前向声明、12 条 `PURE` 方法声明；无本地内联体或可执行宏实例。接口不计为完成类，声明不计 Reviewed。

- **IGeometrySink**（:39–123，8 声明）：普通输出 `AddVertex`（单点输出 WORD 索引）、`AddIndexedVertices`（顶点数/缓冲/步幅/格式和 UINT 索引流）、`SetTransformMapping`（二维映射）、`AddTriangle`（三 DWORD 索引）；AA 输出 `AddComplexScan`（像素行与覆盖片）、`AddTrapezoid`（上下边/扩张半径）、`AddParallelogram`（四点）；`IsEmpty` 查询是否输出。接口未声明实现的复制或持有义务，不能仅由指针类型判定寿命。
- **IGeometryGenerator**（:151–207，4 声明）：`GetPerVertexDataType` 交代生成的顶点字段，`SendGeometry` 按 sink 输出数据，`SendGeometryModifiers` 和 `SendLighting` 面向 pipeline；Q16 派生实际体不重计。
- **输出边**：Q16 `FillTessellator.cpp`:73–78 传四点，`hwrasterizer.cpp`:805 传复杂扫描行，原硬件侧 `hwvertexbuffer.cpp`:1543/1793 有 builder 方法入口；本次只定位，不扩审实现。

**Q19-NE01**：候选 `Direct3D9PathFillPipeline.cs`:3–33 持有发送几何的委托及释放回调，是候选消费入口而非这组虚表、索引宽度或顶点格式证明。需沿具体输出追变换、空输出时点、数据借用及真实 ABI；本批只记零本地定义与接口边。正式门不勾，四格 NotRun，Stage3GlobalLocked。
