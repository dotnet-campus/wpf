# M08 H83 Waffler 职责证据

<a id="h83-line-waffler-review"></a>

## 线段分格与片段交付（已审首片）

[H83 组任务](checklist-004.md#h83-task) · [H83a／H83b 物理归属](../../inventory/m08-device/files-003.md#L16-L17) · [权威账](index.md#h83-line-waffler-local) · [交付索引](../../reviews/m01-av/index.md#m08-h83-line-waffler-next)。行为证据沿用[既有线段记录][line-evidence]的原生／托管静态结论；本次源码仅定点核实定义签名、配对声明及候选入口位置，不重读实现体或测试。

- [x] `HRESULT LineWaffler<T>::AddLine(const T &v0, const T &v1)` · [H83a L434–442][line-native]（定义签名及入口 DBG 计数）；[H83b L203][line-decl]仅配对声明。定义无外层 DBG 门，入口计数仅 DBG。`SourceLocated / Reviewed`（静态），`mapping=NeedsEvidence`，`finding=NoneRecorded`；未分配新 methodId。

| 合同 | 已核静态证据 |
| --- | --- |
| 评分与同格 | 对两个端点评分；下降时反转两个分值的符号但不交换端点，保持输入方向。NaN 返回 `E_FAIL`，不交付片段。同格直接把原端点交给 sink。 |
| 跨格与失败 | 按相继整数格界分割，沿输入方向依次交付片段，最后抵达原终点；sink 首次失败即保留该 HRESULT 并停止，不发送后续片段，也不回滚此前已交付片段。 |
| 直接支持边 | `Set` 的分区方程保留平移常量的带符号小数部分；`SetSink` 提供下游回调；对称 `SplitEdge` 从较近一侧插值并限制比例、坐标与 alpha。配置、评分／分格及分割助手、sink 声明和 `PointXYA` 模板实例不另计定义；不展开外层缓冲提交。 |

**候选与待证。** [候选 `Direct3D9LineWaffler.AddLine(Direct3D9WafflePoint, Direct3D9WafflePoint)`][line-managed]按值接收顶点，以 `int` 表达 HRESULT；既有记录显示未配置 sink 时抛 `InvalidOperationException`，与已配置路径中数值失败的 `E_FAIL` 和下游失败码的直传不同。不能把这个异常路径视为原生 HRESULT 映射，也不从几何回调推得 COM、设备提交或资源所有权合同。有效配置、实际生产 sink 绑定、边界分格和候选等价仍待证；获独立授权后，比对同格原端点、正／反向跨格的片段顺序及属性、格界与 NaN、注入首错后的 HRESULT 和回调次数，并单独核实未配置 sink 的调用约束。历史测试结果不结转；x86 Managed／x64 Managed／x86 Native／x64 Native 四格均 `NotRun`。

<a id="h83-triangle-waffler-package"></a>

## 三角形分格与分片交付（完整职责）

由[唯一串行入口](../../reviews/m01-av/index.md#m08-h83-triangle-waffler-next)领取 `TriangleWaffler<T>` 整簇；[H83a／H83b](../../inventory/m08-device/files-003.md#L16-L17)保留原物理归属。先记录已核定义和验收判据，再补其余源码证据；本节不单独结转。

- [x] `TriangleWaffler<T>::TriangleWaffler()` · [H83b L65–67][triangle-ctor]：空构造，不配置分区或 sink；候选为隐式构造，字段默认值不是可用配置（[候选 L8–17][triangle-managed]）。
- [x] `void TriangleWaffler<T>::Set(float, float, float, ITriangleSink<T> *)` · [H83b L71–90][triangle-set]：保存 `a/b`、`c` 的带符号小数部分及回调指针；候选 `Set` 用 `c - MathF.Truncate(c)`，先拒绝 null（[候选 L15–23][triangle-managed]）。
- [x] `void TriangleWaffler<T>::SetSink(ITriangleSink<T> *)` · [H83b L92–95][triangle-sink]：只替换借用的回调指针；候选 `SetConsumer` 同样不改分区，但拒绝 null（[候选 L25–29][triangle-managed]）。
- [x] `HRESULT SortByScore<T>(T &, T &, T &, float &, float &, float &)` · [H83a L132–177][triangle-sort]：相邻比较稳定排序，同步交换顶点；无序比较返回 `WGXERR_BADNUMBER`。候选拆成 `SortByScore`、`SwapIfOutOfOrder` 与入口的最终检查（[候选 L39–45][triangle-managed]、[L124–144][triangle-msort]）；NaN 中间交换条件不同，但两边都在回调前拒绝。
- [x] `HRESULT TriangleWaffler<T>::AddTriangle(const T &, const T &, const T &)` · [H83a L187–342][triangle-add]：评分／分格／逐格分派及首错退出见下；候选为 [按值 `AddTriangle` L31–117][triangle-madd]，原生仅入口计数受 DBG 门控。
- [x] `HRESULT TriangleWaffler<T>::SendTriangle(const T &, const T &, const T &)` · [H83a L373–387][triangle-send]：调用一次；对应 [候选 `SendTriangle` L146–153][triangle-msend]。
- [x] `HRESULT TriangleWaffler<T>::SendQuad(const T &, const T &, const T &, const T &)` · [H83a L389–405][triangle-send]：按 `(0,1,2)`、`(0,2,3)` 交付；对应 [候选 `SendQuad` L155–164][triangle-msend]。
- [x] `HRESULT TriangleWaffler<T>::SendPent(const T &, const T &, const T &, const T &, const T &)` · [H83a L407–425][triangle-send]：再追加 `(0,3,4)`；对应 [候选 `SendPentagon` L166–182][triangle-msend]。三条发送路径均为同步调用且即时停止；`DBG_SEND` 不决定交付。

八键均 `SourceLocated / Reviewed`（静态），`mapping=NeedsEvidence`，`finding=NoneRecorded`；未分配新 methodId。以下顺序用排序后顶点编号，`eABo` 表示 AB 边与 `i+o` 格界的交点。逐项对照原生 L268–337 与候选 L63–108：

| 左／右配置 | 边界环顺序（按首点作扇形） | 回调数（无失败） |
| --- | --- | ---: |
| `0x00` | `0, 1, 2` | 1 |
| `0x01` | `0, 1, e121, e021` | 2 |
| `0x02` | `0, e011, e021` | 1 |
| `0x10` | `e010, 1, 2, e200` | 2 |
| `0x11` | `e010, 1, e121, e201, e200` | 3 |
| `0x12` | `e010, e011, e021, e020` | 2 |
| `0x20` | `e120, 2, e200` | 1 |
| `0x21` | `e120, e121, e201, e200` | 2 |

**合同与验收判据（静态，未执行）。**

- **几何／绕序：** 从最小格递增到最大格，包含无原顶点的中间格；`floor` 使整数边界点计入边界右侧的格。分片按排序后的环序，不保输入绕序：同格输入若因评分发生奇数次交换，非退化三角形反向；同分顶点相对顺序保留。普通跨格验收应对照上表的顶点顺序、各格覆盖、相邻格共边及 X/Y/alpha，不能仅比较输出数量。
- **退化：** 原生及候选均不作面积判定或点去重；共线、重复点或恰落整数格界产生的零面积片仍可送达本级 sink，不外推最终绘制是否舍弃。共享 `SplitEdge` 从较近端插值，比例限制在 `[0,1]`，X/Y/alpha 各限于端点范围；候选 [L184–213][triangle-mmath]结构对应，端点和等距舍入的逐位等价不宣称通过。
- **数值与首错：** 评分 NaN 或最高格饱和为 `INT_MAX` 在回调前返回 BadNumber；`GpFloorSat`（`real.h` L345–347、L765）与候选 L215–228 都作饱和下取整，低端不走最高格拒绝分支。默认配置在该有序遍历中不可达：原生 `Assert(false)`，候选返回 BadNumber，不归为普通输入上的差异。有效配置下首个失败 HRESULT 原样返回，当前扇形和后续格均停，不回滚此前回调；回调均返回 `S_OK` 时，原生也返回 `S_OK`。原生 `IFC` 每次更新 `hr`，`RRETURN` 检查后原样返回，因此末次回调若成功但为正值，原生保留末值（检查配置可触发断言）；候选在完整遍历后归一为 `SuccessHResult`（[宏 L242–243、L285–314、L507–516、L707][triangle-hr]）。未来分别核首个、扇形中段及后续格失败的回调前缀和返回码，另核正值成功是否属于实际 sink 合同。
- **配置／寿命：** 原生复制输入，局部交点以 `const T &` 同步传递，sink 指针不转移所有权；候选按值传点并在入口捕获委托，缺 consumer 抛 `InvalidOperationException`，不是数值 HRESULT。直接接线已定位：[原生 caller][triangle-caller]用栈上 waffler 数组，[原生 builder][triangle-builder]连接下一节点与末端 `m_pVB`；[候选 builder][triangle-mbuilder]先设置节点再接委托链及末端，[候选 caller][triangle-mcaller]的末端追加顶点，外层把负返回码转成异常。原生接入使用 `<`，候选用 `>=` 提前退出，NaN 变换系数的接入条件不同；生产中是否可达未证。最终 sink 绑定、有效目标／浮点条件、回调状态及运行验收留 H83；不展开缓冲提交。

**实际去重。** 三角形净八键：H83a 五（独用排序、入口及三条发送），H83b 三（构造及两条配置）。H83b L97–123 的四条声明配对到 H83a；L38–42 的纯虚 sink 是合同，非定义。H83a L33–119 的 `Score`／`Interpolate`／`SplitEdge` 为[线段共享支持](#h83-line-waffler-review)，只回链；`EDGE`／`SWAP`／`DBG_SEND` 与 DBG 计数、L502 的 `TriangleWaffler<PointXYA>` 实例、候选拆分及隐式成员不另键。已审 `AddLine` 不重计，线段配置未纳本批。四格均 `NotRun`；见 [H83 权威账](index.md#h83-triangle-waffler-local)。

[line-native]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffler.cpp#L434-L442
[line-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Waffler.h#L203
[line-managed]: ../../../Code/WpfGfxShape/Core/Direct3D9LineWaffler.cs#L32
[line-evidence]: ../../history/completed-work/handoffs-origin/S-UNDATED-006-LINE-WAFFLER.md#原生证据
[triangle-ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Waffler.h#L65-L67
[triangle-set]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Waffler.h#L71-L90
[triangle-sink]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Waffler.h#L92-L95
[triangle-sort]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffler.cpp#L132-L177
[triangle-add]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffler.cpp#L187-L342
[triangle-send]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/waffler.cpp#L373-L425
[triangle-caller]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1494-L1496
[triangle-builder]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1870-L1940
[triangle-managed]: ../../../Code/WpfGfxShape/Core/Direct3D9TriangleWaffler.cs#L8-L45
[triangle-madd]: ../../../Code/WpfGfxShape/Core/Direct3D9TriangleWaffler.cs#L31-L117
[triangle-msort]: ../../../Code/WpfGfxShape/Core/Direct3D9TriangleWaffler.cs#L124-L144
[triangle-msend]: ../../../Code/WpfGfxShape/Core/Direct3D9TriangleWaffler.cs#L146-L182
[triangle-mmath]: ../../../Code/WpfGfxShape/Core/Direct3D9TriangleWaffler.cs#L184-L228
[triangle-hr]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L507-L516
[triangle-mbuilder]: ../../../Code/WpfGfxShape/Core/Direct3D9WafflePipelineBuilder.cs#L64-L85
[triangle-mcaller]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L218-L234
