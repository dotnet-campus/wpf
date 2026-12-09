# H75 梯形生成：普通条带与分格三角形

<a id="h75-trapezoid-review"></a>

[组任务](checklist-004.md#h75-task) · [物理键](../../inventory/m08-device/files-002.md#L74-L75) · [权威账](index.md#h75-trapezoid-local) · [串行记录](../../reviews/m01-av/index.md#m08-h75-trapezoid-next)。以下三条均为 `CHwTVertexBuffer<TVertex>::Builder` 的 H75a 模板定义，无外层 `DBG` 门；未定位原 methodId，不另造 ID。参数按值传入，三者参数次序均为上 Y、上左 X、上右 X、下 Y、下左 X、下右 X、左扩张半径、右扩张半径。

- [x] `HRESULT AddTrapezoid(float, float, float, float, float, float, float, float)` — [H75a 1974–2016][dispatch]。按 `AreWaffling()` 的缓存判定把八参原样交一个助手，不在入口重算坐标或实际分格器数；助手失败直接返回，不尝试另一分支。
- [x] `HRESULT AddTrapezoidStandard(float, float, float, float, float, float, float, float)` — [H75a 2025–2070][standard-start]、[2072–2159][standard-write]。先按上下 Y 和未扩张的 `min(上左, 下左)`、`max(上右, 下右)` 调用 `PrepareStratum(..., true, ...)`，再读内／外开关并一次预留本梯形条带。返回首个失败；层准备失败不预留，预留失败不填本梯形，也不撤销已追加补形或已更新的层游标。顶点地址向缓冲短借，仅本次连续填充使用；只写 XY 和 `Diffuse` 覆盖位，不转移所有权。
- [x] `HRESULT AddTrapezoidWaffle(float, float, float, float, float, float, float, float)` — [H75a 2168–2208][waffle-start]、[2209–2238][waffle-write]。栈上按每纹理坐标两轴备分格器，另备八个 `PointXYA`。不准备外层，不加重复点，不读内部开关；外部补形不兼容仅 `Assert(!NeedOutsideGeometry())`，没有运行时错误返回或普通条带回退。用浮点覆盖 0／1，按 `i=0..5` 依次传 `(i+1, i, i+2)`，不另按奇偶交换参数；首错停在当前三角形，不回滚已写片段。栈上分格器和顶点只在同步调用中借用；若没有建出分格器，接线返回缓冲作为终端，仍写非索引三角列表而非条带。

## 坐标、覆盖与条带退化

基本八点按四列、每列顶点后底点：左 X 减左半径（覆盖 0）、左 X 加左半径（1）、右 X 减右半径（1）、右 X 加右半径（0）。普通路径将覆盖写为 `FLOAT_ZERO`／`FLOAT_ONE` 位表示，最终属性扩展另计。无外部几何时首尾各重复一次，退化连接隔开相邻条带；无内部几何时在第二、第三列之间依次重复第二列底点、第三列顶点，中心连接退化，左右覆盖斜坡保留。两者皆启用时 8 点，任一关闭时 10 点；代码各自加 2，但两者皆关不是有效合同。两路径都不在本包重新裁剪、排序或剔除退化输入，不据此推断最终像素结果。

[原生 `CHwRasterizer::OutputTrapezoids`][producer]按边斜率计算左右半径 `0.5 + 0.5 × |逆斜率|`，经几何 sink 发出八参，成功才更新当前成对边数据；后续边更新不能用作失败时回滚的证据。三条定义不直接提交设备。既有[外部补形](methods-h75-outside-scan-closeout.md#h75-outside-scan-closeout-review)、[内侧谓词](methods-h75-complex-scan.md#h75-complex-scan-review)、[预留](methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)、[覆盖三角写入](methods-h75-vertex-buffer-flush.md#h75-ordinary-vertex-write-review)、[分格接线](methods-h75-waffle-mapping-packing.md#h75-waffle-mapping-packing-review)及 [H83 三角分格](methods-h83-waffler.md#h83-triangle-waffler-package)只回链，不重计。[H75b 的入口和两助手][declarations]是声明，基类接口和模板实例也不计。

**C5 待证。** 对候选 `WpfGfxShape/Code` 搜索 `Trapezoid` 只找到 Builder 的[层状态与补形][candidate-stratum]及其重置；进一步从 `BuildTriangle` 定位到[普通三角列表／条带入口][candidate-write]：前者内部关闭时整批略过，有分格坐标时按已输入的三元组分格，负结果转为 `InvalidOperationException`；后者仅追加给定顶点。这些是支持边，不证明存在产生八点、按开关插入退化点或按原生次序发六个三角形的生产调用，也不凭名称缺失判 `NotImplemented`。后续获授权再定位候选几何生产者和有效配置，比较普通 8／10 点、层边界和退化点、分格有／无实际链的六次交付与终端拓扑，以及首错、已写片段和调用方边状态。生产绑定、配置、逐键等价及验收均 `NeedsEvidence`；四格 `NotRun`，`Stage3=GlobalLocked`，正式门不动。

[dispatch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1974-L2016
[standard-start]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2025-L2070
[standard-write]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2072-L2159
[waffle-start]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2168-L2208
[waffle-write]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2209-L2238
[producer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1234-L1282
[declarations]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1006-L1031
[candidate-stratum]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L108-L168
[candidate-write]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L198-L241
