# M08 H56 梯形扫描终点与边界计算

<a id="h56-trapezoid-end-scan-review"></a>

[H56 组任务](checklist-003.md#h56-task) · [H56a/H56b 物理键](../../inventory/m08-device/files-002.md#L36-L37) · [局部结转](index.md#h56-trapezoid-end-scan-local)

- [x] **H56a `INT CHwRasterizer::ComputeTrapezoidsEndScan(const CEdge *, INT, INT)`** — 原生静态 `Reviewed`。[入口与绕向][entry]、[活动边与顶距][top]、[底端试算][projection]、[收紧与出口][exit]；[H56b 146–150][decl] 仅配对。返回值是子像素 Y，只读活动边，不推进边状态或产出几何。

**初值与相邻边。** 当前 Y 整行对齐是断言合同。绕数模式先按不重叠的边对检查方向；同向对直接返回当前 Y。随后从下一 inactive Y 起逐边取 `min(终点, EndY)`，直到 `EndY == INT_MIN` 的尾哨兵；几何检查覆盖每一对相邻实边，而非只检查填充配对。末实边仍贡献其 `EndY`，不与哨兵做距离计算。顶距保守下界扣除两侧扩张后若为负，返回当前 Y；等于零不在此处分流。

**收紧与交接。** 仅对判为收敛的相邻边在当前候选终点试算位置。扣除扩张后底部相接也按重叠处理，不用底端误差细分相等情况；随后利用顶距下界与底部重叠上界保守缩短跨度。缩短后不足一整行，直接返回当前 Y；通常出口则清除终点低位向下对齐，因而未触发提前退出也可能得到当前 Y。`DBG==1` 分支只保存旧终点并断言终点不增。[已审扫描驱动](methods-h56-rasterize-edges.md#h56-rasterize-edges-review)另行检查跨度达到一整行才调用[已审梯形交接](checklist-003.md#h56-trapezoid-handoff)，否则保留普通扫描分流；两条只回链，不重计。

### 同一有界计算链：H56a 本地辅助

- [x] **`MIL_FORCEINLINE BOOL IsFractionGreaterThan(INT, INT, INT, INT)`** — [82–103][gt]。正分母合同下以 64 位交叉积做严格大于比较；仅在两边 `Dx` 相等时用于收敛判定。
- [x] **`MIL_FORCEINLINE BOOL IsFractionLessThan(INT, INT, INT, INT)`** — [115–132][lt]。同一分母合同与交叉积宽度，返回严格小于；供顶距判断使用，相等不触发扣减。
- [x] **`MIL_FORCEINLINE void AdvanceDDAMultipleSteps(const CEdge *, const CEdge *, INT, INT &, INT &, INT &, INT &)`** — [143–190][dda-in]、[191–250][dda-out]。左右边输入只读，分别投影整步 X 并用 64 位累计误差；误差非负时以商加一补步并扣减累计误差。写四个底端 X／误差引用，不更新活动边链；本包调用点只用投影 X 做底端判定。`DBG` 范围断言是源合同旁证，不证明上游或有效配置。
- [x] **`MIL_FORCEINLINE INT ComputeDeltaUpperBound(const CEdge *, INT)`** — [261–322][delta]。`ErrorUp == 0` 直接用整步绝对值；否则把负逆斜率改写成非负的整数和余量表示，取整后加一保守包住余量。两侧各以半行位移求界，再加一整像素宽，组成顶底共用的扩张上界。
- [x] **`MIL_FORCEINLINE INT ComputeDistanceLowerBound(const CEdge *, const CEdge *)`** — [333–383][distance]。初值为右 X 减左 X；比较去偏置后的归一化误差，右小于左才减一。只返回相邻边距离下界，不调整位置或排序。

**差集。** 仅主定义与直接计算链五个本地辅助可计；头文件声明、算术支持和既审回链不另计。路径入口、边初始化、调度与覆盖填边、几何提交及其他 H56a/H56b 定义／支持未审，不勾。全量分母、有效配置、C5 生产绑定、映射及验收仍待证；无动态验证。

[entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L856-L913
[top]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L914-L999
[projection]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1000-L1068
[exit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1069-L1132
[decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L146-L150
[gt]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L82-L103
[lt]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L115-L132
[dda-in]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L143-L190
[dda-out]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L191-L250
[delta]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L261-L322
[distance]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L333-L383
