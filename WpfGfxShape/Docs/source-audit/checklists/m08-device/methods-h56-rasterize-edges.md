# M08 H56 有界扫描边驱动与首错传递

<a id="h56-rasterize-edges-review"></a>

[H56 组任务](checklist-003.md#h56-task) · [H56a/H56b 物理键](../../inventory/m08-device/files-002.md#L36-L37) · [局部结转](index.md#h56-rasterize-edges-local)

- [x] **H56a `HRESULT CHwRasterizer::RasterizeEdges(CEdge *pEdgeActiveList, CInactiveEdge *pInactiveEdgeArray, INT nSubpixelYCurrent, INT nSubpixelYBottom)`** — 原生静态 `Reviewed`。完整体：[cpp 1315–1381][entry]、[1382–1453][scan]、[1454–1481][exit]；[H56b 私有声明 129–134][declaration]只配对，不另计。两个边指针是 in/out；当前 Y、底界 Y 按值传入，不通过参数返回推进后的 Y。首轮插边及后继重插均传本地 inactive 游标的地址，游标递进不回写调用方的指针变量。

**入口与分流。** 先以当前 Y 插边并取得下一 inactive Y，后以 `current < bottom` 为循环入口条件。每轮从活动链表头重新定位并令 `next = current`。未禁用梯形、当前 Y 对齐整扫描线、首活动边不是尾哨兵，且至少一整行后才有 inactive 事件时，才向 `ComputeTrapezoidsEndScan` 询问终点；返回跨度至少一整行才把首活动边和 `[current, next)` 传给[已审梯形交接](checklist-003.md#h56-trapezoid-handoff)。走梯形推进时先更新当前 Y，再摘除 `EndY <= current` 的边直到尾哨兵；驱动不再走扫描分支的 DDA 更新。`bottom` 是循环入口上界：本体没有把梯形终点或空链跳点显式截成 `bottom`，不从此处推定上游端点约束。

**扫描、输出、尾行。** 未推进梯形时，活动链为空则取下一 inactive Y，不填边；否则只步进一个子像素并按 `Alternate` / 其余填充模式分派到 `FillEdgesAlternating` / `FillEdgesWinding`。只有 `next > (current | c_nShiftMask)` 才交接当前 Y 的[已审扫描覆盖输出与重置](checklist-003.md#h56-scan-handoff)，在推进 Y 和调用 `AdvanceDDAAndUpdateActiveEdgeList` 之前。任一路径推进后，仅在当前 Y 等于下一 inactive Y 时再插边；正常离开循环后，只在当前 Y 不对齐整行时额外交接尾部部分扫描线（传当前 Y，而非固定传 `bottom`）。两条已审交接仅作链接；此定义不另作清覆盖操作。

**首错与部分状态。** `hr` 初值为 `S_OK`；梯形输出、两种填边、跨行输出及尾行输出均经 `IFC`。按[源宏合同][ifc]，首个失败 HRESULT 赋予 `hr` 并跳往 `Cleanup` 的 `RRETURN(hr)`：梯形输出失败跳过本轮 Y 推进和过期边摘除；填边失败跳过本轮扫描输出；跨行输出失败跳过本轮 Y/DDA 推进。上述循环内失败也跳过本轮后续插边和正常尾行；尾行失败直接返错。`Cleanup` 不重试、不补清覆盖、不回滚此前状态或已交接输出，不能把返错视为原子失败。源宏仅作控制流旁证，不计局部方法键或认定有效构建配置。

**差集。** 本包仅此一个 H56a 定义；下一条边终点计算、边列表调度与填边实现均未展开，其他定义或支持仍留 H56a/H56b 原位。无候选、提交或验收结论；正式分母仍 `Unknown / MethodInventoryIncomplete`，有效配置和 C5 生产绑定／映射／验收仍 `NeedsEvidence`。

[entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1315-L1381
[scan]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1382-L1453
[exit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.cpp#L1454-L1481
[declaration]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwrasterizer.h#L129-L134
[ifc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L692-L707
