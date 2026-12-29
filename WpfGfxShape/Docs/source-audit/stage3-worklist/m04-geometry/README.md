# M04 Geometry

选题提示：`fill-rule`（自相交路径按不同填充规则得到的内部区域）、`stroke-bounds`（端帽和连接样式对描边外接边界的影响）。

[阶段二入口](../../plans/m04-geometry/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [x] M04-0011 [差异] 椭圆弧半径为 NaN 时对齐原版的返回与写入范围
  完成（接受已知差异，保留现有实现）：`Abi/GeometryExports.cs` 已显式允许 NaN 半径。通过 `PresentationCore.dll` 的 `PathGeometry.AddGeometry` 对照，x86 单轴 NaN 两例的贝塞尔段数、NaN 位置及有限终点一致，同点两例均不加段；接受本组 NaN 符号位差异，不调整算法。[弧转换](../../checklists/m04-geometry/methods-q37.md#q37-arc) · [导出对照](../../checklists/m04-geometry/methods-q37.md#q37-closeout)
  零半径时原转换体返回 0 片且不写点，导出包装仍读取未初始化的局部点作为直线终点。原版 x64 两次结果不同，未运行候选；x86 原版终点为 (3,4)，候选为 (13,11)。遵循原版 `figure.cpp` 等路径的退化直线语义，保留变换后的指定终点，不模拟未初始化值。此项按功能取舍完成，不代表 ABI 逐位一致；导出为 `void`，无 HRESULT，未写槽哨兵尚未验证。
- [x] M04-0010 [核验] 圆帽和尖斜接的描边界须保留原版四边极值
  原 bounds sink 对圆帽两段三次曲线累极值，对尖部纳入顶点；候选矩形偏移和通用 widen 的结果尚未证明覆盖这些极值。[边界累积](../../checklists/m04-geometry/methods-q35.md#q35-bounds-sink)
  候选：`GeneratedStrokeGeometry.cs` 的描边路径及其 bounds 消费端；用斜线 Flat/Round 端帽和锐角斜接限制两侧的折线，比较原 DLL 的 HRESULT 与四边，圆帽不能少计弧极值，限内尖点不能被截掉。
- [ ] M04-0009 [差异] 启用端点标记的开放路径须输出标记并同步裁剪主笔划
  原版在 `LINE_SHAPES_ENABLED` 下为开放路径配置并描画标记；候选 `NativeStrokeReader` 的此次对照入口不消费非空标记槽，不外推其他入口。[标记描边](../../checklists/m04-geometry/methods-q35.md#q35-widener-aux)
  候选：`Abi/NativeStrokeReader.cs` 及其描边调用方；在标记生效的参考配置下分别设首标记、尾标记及无标记，要求标记侧轮廓、主线裁剪端点、外接界和 HRESULT 与原 DLL 一致。
- [ ] M04-0008 [核验] 路径枚举的非末段停止点须触发该段的末端裁剪
  原 `CFigureData` 返回是否到达已保存段索引，widener 据此使用末端裁剪；候选 `Segment` 返回是否末段，Stop 只存布尔值，实际消费者待验。[段枚举](../../checklists/m04-geometry/methods-q13.md#q13-closure-traversal) · [裁剪消费](../../checklists/m04-geometry/methods-q35.md#q35-widener-figure)
  候选：`Abi/NativeGeneratedPath.cs` 的 `Segment` / Stop；用至少三段的直线与三次曲线混合路径在中段设停并消费裁剪，要求裁剪落在同一段、末点一致，清除 Stop 后不残留裁剪。
- [ ] M04-0007 [核验] 自交且有重合反向边时按原版规则保留内部区域
  原扫描按 junction 链更新内外及冗余状态，候选按子边两侧射线采样和定向接环；同一真值表不能保证自交、共边抵消或孔的拓扑一致。[布尔分类](../../checklists/m04-geometry/methods-q09.md#q09-modes) · [面积对照](../../checklists/m04-geometry/methods-q02.md#q02-closeout)
  候选：`SoftwareBooleanContours` → `GeometryUtility`；对同一自交路径附加同向重边或反向重边，分别用 Alternate/Winding，比较非边界采样点的内外、孔是否保留及面积，与原 DLL 各自对齐。
- [ ] M04-0006 [差异] 布尔结果要求恢复曲线时须保留三次段及平滑接点
  原 `COutline` 在恢复曲线模式下可聚合同一父曲线的片段并输出控制点、smooth 标志；候选布尔结果由点环变换并窄化后输出。[轮廓构建](../../checklists/m04-geometry/methods-q09.md#q09-output)
  候选：`Abi/GeometryExports.cs` 的布尔输出与 `SoftwareBooleanContours`；用矩形截取带三次边的闭合形状，启用曲线恢复，按相同环起点对齐后比较段类型、控制点、平滑接点和闭合状态，纯折线不通过。
- [ ] M04-0005 [差异] 固定点曲线展平须对齐贴裁剪边时的采样与末点
  原 64 位展平按控制点盒与 clip 决定细分且可分批续传，已见栅格消费未补末点；候选在展平后才传 clip 给覆盖层，且显式补末点。[展平及输出边界](../../checklists/m04-geometry/methods-q05.md#q05-closeout)
  候选：`SoftwareFillBezier` → `Abi/NativeShapeReader.cs`；对贴边和跨边的固定点三次曲线比较有效边序列、末点和裁剪边内像素覆盖，原版跨批处不得在候选中出现丢边或重复边。
- [ ] M04-0004 [核验] 奇异变换使面积退化时须对齐零值与不写输出的区别
  原矩形路径按行列式求解析面积，一般轮廓扫描工作区退化则不写结果；候选先按展平点跨度筛退化，未早退的空边界可写零。[退化面积](../../checklists/m04-geometry/methods-q02.md#q02-closeout)
  候选：`Abi/GeometryExports.cs` 的面积入口；将矩形与非矩形分别用秩一、秩零矩阵变换，预置非零输出哨兵；逐例比较 HRESULT 以及输出保留、写零或写非零的状态。
- [ ] M04-0003 [差异] 三次段起点导数为零时须返回精确端点及原版回退切向
  原查询在端点直接复制坐标，并可返回初始化的备选切向；候选固定二分给近端参数、直接归一速度，不复用原切向回退。[段位置与切向](../../checklists/m04-geometry/methods-q01.md#q01-segment-point)
  候选：`SoftwareAnimationPath.TryGetPoint`；取起点与第一控制点重合、第二控制点与终点不共线的有效三次段，查询分数 0 及其邻近正值；比较 HRESULT、精确端点和切向各分量。
- [ ] M04-0002 [差异] 长度分数为 NaN 时须保留原版首次查询的首段方向
  两段均有效时，原 NaN 比较不换段，直线切向可取首段缓存；候选比较不中后落入末段兜底。输入须能到达选段逻辑。[位置与切向](../../checklists/m04-geometry/methods-q01.md#q01-path-point)
  候选：`Abi/GeometryExports.cs` → `SoftwareAnimationPath.TryGetPoint`；新建先水平后垂直的两段路径，传 NaN，比较两端 HRESULT、写入状态、坐标各分量的 NaN 状态及切向，不得把原版首段方向换成末段。
- [ ] M04-0001 [差异] 非零短直线小于 1e−6 时须不提交该段或其终点
  原动画路径丢弃短线且不推进已提交点，只有短线时返回 `E_INVALIDARG`；候选以非零长度入表并推进起点。[路径状态](../../checklists/m04-geometry/methods-q01.md#q01-path-state)
  候选：`Abi/GeometryExports.cs` → `SoftwareAnimationPath.TryGetPoint`；用可表达的短线单独成图，要求错误且点、切向哨兵不改；再接一条异向有效线，要求起点、后段切向及 HRESULT 与原 DLL 一致。
