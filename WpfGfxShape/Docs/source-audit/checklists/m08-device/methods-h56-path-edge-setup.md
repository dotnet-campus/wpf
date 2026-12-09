# M08 H56 路径到扫描工作集的准备与清理

<a id="h56-path-edge-setup-review"></a>

[H56 组任务](checklist-003.md#h56-task) · [H56a/H56b 物理键](../../inventory/m08-device/files-002.md#L36-L37) · [局部结转](index.md#h56-path-edge-setup-local) · [唯一后继余项集合](../../reviews/m01-av/index.md#m08-h56-remainder-next)

下列四键仅为原生静态 `Reviewed`。

- [x] <a id="rasterize-path"></a> **H56a `CHwRasterizer::RasterizePath(const MilPoint2F *rgpt, const BYTE *rgTypes, const UINT cPoints, const CMILMatrix *pmatWorldTransform, MilFillMode::Enum fillMode)`** — [cpp 461–615][path] 完整体，[h 121–127][path-decl] 对应声明。活动表由 `X=INT_MIN` 的头连到 `X/StartY=INT_MAX`、`EndY=INT_MIN` 的尾；边上下文借局部 `CEdgeStore` 和裁剪矩形，`MaxY` 从 `INT_MIN` 起、AA 模式取本地常量。少于两点直接返回 `S_OK`，不执行 `Cleanup`，已构造的局部对象仍按作用域析构。其余路径把裁剪矩形缩放到 28.4，复制输入矩阵后追加 16 倍缩放，点、类型、数量、矩阵、裁剪和上下文一并交给定点枚举。`fillMode` 由调用端传入，本体不读取它，扫描驱动使用成员 `m_fillMode`。

  枚举的 `WGXERR_VALUEOVERFLOW` 转为 `S_OK` 且不扫描；其余失败保留原 `hr`。封存边存储后的计数为零时同样不扫描；非零时 `>=2` 和 `<=UINT_MAX-2` 是断言。inactive 表默认用栈，超过 `INACTIVE_LIST_NUMBER-2` 才请求 `nTotalCount+2` 项，分配失败走清理；初始化填入借用边指针及排序键、设置首尾哨兵并返回最上方边的 `StartY`。交给[已审 `RasterizeEdges`](methods-h56-rasterize-edges.md#h56-rasterize-edges-review)的是活动表头、跳过首哨兵的 inactive 游标及扫描 Y 范围：起点取初始化返回值，底界取 `min(MaxY, clipBottom << c_nShift)`，严格先后关系是断言。正常或扫描失败均进入 `Cleanup`：释放单独保存的堆表指针（不释放栈表或已移动的游标），调用覆盖缓冲 `Destroy`，保留 `hr`；局部边存储析构另行释放其扩充分配。

- [x] <a id="rasterizer-constructor"></a> **H56a `CHwRasterizer::CHwRasterizer()`** — [cpp 392–398][ctor] 完整体，[h 34][ctor-decl] 对应声明。构造体只将借用设备指针置空、将世界到设备矩阵设为单位矩阵；覆盖缓冲及其余扫描状态由 `Setup` 准备。未将隐式析构或分配宏记为此键的一部分。

- [x] <a id="rasterizer-setup"></a> **H56a `CHwRasterizer::Setup(CD3DDeviceLevel1 *pD3DDevice, const IShapeData *pShape, DynArray<MilPoint2F> *prgPointsScratch, DynArray<BYTE> *prgTypesScratch, const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *pmatWorldToDevice)`** — [cpp 626–703][setup] 完整体，[h 40–46][setup-decl] 对应声明。借入并重置两份暂存数组，清裁剪和 sink 状态、初始化覆盖缓冲并存无引用计数设备借用。复制可选矩阵或取单位矩阵，设备平移两轴各减 `0.5f`；读设备裁剪后在借入缓冲上转换路径。转换失败原样返回，已准备的状态不回滚；最终矩阵与填充模式只在转换成功后提交给本地状态。

- [x] <a id="rasterizer-send-geometry"></a> **H56a `CHwRasterizer::SendGeometry(IGeometrySink *pIGeometrySink)`** — [cpp 713–754][send] 完整体，[h 83–85][send-decl] 对应声明。仅在本次调用借用 sink，不增加引用；从暂存数组借点和类型缓冲，以点计数、成员矩阵及填充模式进入 `RasterizePath`。失败跳过 `IsEmpty()`；成功后空 sink 返回 `WGXHR_EMPTYFILL`，两路均清空成员 sink 指针。本键只覆盖该借用及失败边界，不展开 sink 提交实现。

**共享合同（不计 H56 键）。** [`CEdgeStore` 构造、析构及枚举][store]、[inactive 表初始化][inactive]、[覆盖缓冲初始化与销毁][coverage]只作局部所有权旁证。覆盖 `Initialize` 设好内建首尾和空扩展链；`Destroy` 遍历释放扩展链而不释放内建块，也不等同于为下一次调用重建状态。裁剪／矩阵、定点枚举、分配释放及宏仅按交接记证；[容量源条件][capacity] 有 `DBG` 与非 `DBG` 分支，不证明实际构建选择。声明、字段、隐式成员、外部支持和既审扫描链均不重计。

[path]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L461-L615
[path-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L121-L127
[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L392-L398
[ctor-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L34
[setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L626-L703
[setup-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L40-L46
[send]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L713-L754
[send-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L83-L85
[store]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/aarasterizer.h#L105-L164
[inactive]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/swlib/aarasterizer.cpp#L2404-L2467
[coverage]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/swlib/aacoverage.cpp#L25-L64
[capacity]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/aarasterizer.h#L25-L39
